using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity
{
    public sealed class GameTimePreparation : IDisposable
    {
        private readonly CancellationTokenSource _deadline = new CancellationTokenSource();
        private readonly Stopwatch _elapsed = new Stopwatch();
        private readonly TimeSpan _timeout;
        private readonly TaskCompletionSource<bool> _ready =
            new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        public GameTimePreparation(TimeSpan timeout)
        {
            _timeout = timeout;
            Resume();
        }

        public CancellationToken TimeoutToken => _deadline.Token;
        public bool IsReady => _ready.Task.Status == TaskStatus.RanToCompletion && _ready.Task.Result;

        public void Pause()
        {
            _elapsed.Stop();
            _deadline.CancelAfter(Timeout.Infinite);
        }

        public void Resume()
        {
            _elapsed.Start();
            var remaining = _timeout - _elapsed.Elapsed;
            if (remaining <= TimeSpan.Zero) _deadline.Cancel();
            else _deadline.CancelAfter(remaining);
        }

        public void Complete(bool ready)
        {
            Pause();
            _ready.TrySetResult(ready);
        }

        public async Task<bool> WaitAsync(CancellationToken token)
        {
            using (var lifetime = CancellationTokenSource.CreateLinkedTokenSource(token, TimeoutToken))
            {
                var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                using (lifetime.Token.Register(() => cancelled.TrySetCanceled()))
                {
                    var completed = await Task.WhenAny(_ready.Task, cancelled.Task).ConfigureAwait(false);
                    lifetime.Token.ThrowIfCancellationRequested();
                    return await completed.ConfigureAwait(false);
                }
            }
        }

        public void Dispose()
        {
            Complete(false);
            _deadline.Dispose();
        }
    }
}
