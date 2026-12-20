using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsfIpcProbe
{
    internal interface ISteamSessionLockLease : IDisposable
    {
        bool WasAbandoned { get; }
        int OwnerThreadId { get; }
    }

    internal interface ISteamSessionLockProvider
    {
        Task<ISteamSessionLockLease> AcquireAsync(string accountKey, CancellationToken token);
    }

    internal sealed class InProcessSteamSessionLockProvider : ISteamSessionLockProvider
    {
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks =
            new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);

        public async Task<ISteamSessionLockLease> AcquireAsync(string accountKey, CancellationToken token)
        {
            ValidateAccountKey(accountKey);
            SemaphoreSlim gate = _locks.GetOrAdd(accountKey, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync(token).ConfigureAwait(false);
            return new SimpleLease(gate, abandoned: false);
        }

        internal static void ValidateAccountKey(string accountKey)
        {
            if (string.IsNullOrWhiteSpace(accountKey)) throw new ArgumentException("Stable account key is required.", nameof(accountKey));
        }

        private sealed class SimpleLease : ISteamSessionLockLease
        {
            private SemaphoreSlim _gate;
            public bool WasAbandoned { get; private set; }
            public int OwnerThreadId => 0;
            public SimpleLease(SemaphoreSlim gate, bool abandoned) { _gate = gate; WasAbandoned = abandoned; }
            public void Dispose() { Interlocked.Exchange(ref _gate, null)?.Release(); }
        }
    }

    // Windows named mutexes are thread-affine. A dedicated owner thread holds and
    // releases the mutex, while callers receive an async-friendly lease handle.
    internal sealed class WindowsNamedMutexSteamSessionLockProvider : ISteamSessionLockProvider
    {
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _processGates =
            new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);
        private readonly TimeSpan _waitSlice;

        public WindowsNamedMutexSteamSessionLockProvider(TimeSpan? waitSlice = null)
        {
            _waitSlice = waitSlice ?? TimeSpan.FromMilliseconds(100);
            if (_waitSlice <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(waitSlice));
        }

        public async Task<ISteamSessionLockLease> AcquireAsync(string accountKey, CancellationToken token)
        {
            InProcessSteamSessionLockProvider.ValidateAccountKey(accountKey);
            string key = NormalizeKey(accountKey);
            SemaphoreSlim processGate = _processGates.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
            await processGate.WaitAsync(token).ConfigureAwait(false);
            bool ownerStarted = false;
            try
            {
                var ready = new TaskCompletionSource<NamedMutexLease>(TaskCreationOptions.RunContinuationsAsynchronously);
                string mutexName = GetMutexName(key);
                var owner = new Thread(() => OwnMutex(mutexName, processGate, token, ready))
                { IsBackground = true, Name = "SAM Steam session mutex owner" };
                owner.Start();
                ownerStarted = true;
                // Once the owner thread starts, it owns releasing the process gate,
                // even if acquisition faults or is cancelled.
                return await ready.Task.ConfigureAwait(false);
            }
            catch
            {
                if (!ownerStarted) processGate.Release();
                throw;
            }
        }

        private void OwnMutex(string name, SemaphoreSlim processGate, CancellationToken token, TaskCompletionSource<NamedMutexLease> ready)
        {
            Mutex mutex = null;
            bool ownsMutex = false;
            try
            {
                mutex = new Mutex(false, name);
                bool abandoned = false;
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (mutex.WaitOne(_waitSlice)) { ownsMutex = true; break; }
                    }
                    catch (AbandonedMutexException)
                    {
                        // Windows grants ownership to this thread while throwing.
                        ownsMutex = true;
                        abandoned = true;
                        break;
                    }
                }

                if (!ownsMutex || token.IsCancellationRequested)
                {
                    ready.TrySetCanceled();
                    return;
                }

                var lease = new NamedMutexLease(mutex, abandoned, Thread.CurrentThread.ManagedThreadId);
                mutex = null; // owner thread retains the handle until release
                ready.TrySetResult(lease);
                lease.WaitForRelease();
                lease.ReleaseOwnedMutex();
            }
            catch (Exception ex)
            {
                if (!ready.TrySetException(ex))
                {
                    // If the caller already received a lease, an owner failure can
                    // no longer be delivered through acquisition; fail closed by
                    // ending this thread and letting Windows mark the mutex abandoned.
                }
            }
            finally
            {
                if (ownsMutex && mutex != null)
                {
                    try { mutex.ReleaseMutex(); } catch { }
                }
                try { mutex?.Dispose(); } catch { }
                processGate.Release();
            }
        }

        private static string NormalizeKey(string accountKey)
        { return accountKey.Trim().ToUpperInvariant(); }

        private static string GetMutexName(string normalizedAccountKey)
        {
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(normalizedAccountKey));
            var hex = new StringBuilder(hash.Length * 2);
            foreach (byte value in hash) hex.Append(value.ToString("x2"));
            return "Local\\SamSteamSession_" + hex;
        }

        internal static string GetMutexNameForTest(string accountKey)
        { return GetMutexName(NormalizeKey(accountKey)); }

        private sealed class NamedMutexLease : ISteamSessionLockLease
        {
            private readonly ManualResetEventSlim _released = new ManualResetEventSlim(false);
            private Mutex _mutex;
            private int _disposed;
            public bool WasAbandoned { get; private set; }
            public int OwnerThreadId { get; private set; }

            public NamedMutexLease(Mutex mutex, bool abandoned, int ownerThreadId) { _mutex = mutex; WasAbandoned = abandoned; OwnerThreadId = ownerThreadId; }
            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 0) _released.Set();
            }
            public void WaitForRelease() { _released.Wait(); }
            public void ReleaseOwnedMutex()
            {
                Mutex mutex = Interlocked.Exchange(ref _mutex, null);
                try { mutex?.ReleaseMutex(); }
                finally
                {
                    try { mutex?.Dispose(); } catch { }
                    _released.Dispose();
                }
            }
        }
    }
}
