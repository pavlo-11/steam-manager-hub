using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace Sam.SteamActivity
{
    // One writer in the hub and one reader in the worker. The worker acknowledges
    // a limit while holding the same mutex used to withdraw a timed-out request.
    public sealed class GameTimeControlChannel : IDisposable
    {
        private const int SecondsOffset = 0, TargetOffset = 4, PendingOffset = 8, RevisionOffset = 12, AckOffset = 16;
        private readonly MemoryMappedFile mapping;
        private readonly MemoryMappedViewAccessor view;
        private readonly Mutex gate;

        private GameTimeControlChannel(string id, bool owner)
        {
            if (!Guid.TryParseExact(id, "N", out _)) throw new ArgumentException(nameof(id));
            string name = @"Local\SamGameTimeControl_" + id;
            MemoryMappedFileSecurity mappingSecurity = null;
            MutexSecurity mutexSecurity = null;
            if (owner)
            {
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    mappingSecurity = new MemoryMappedFileSecurity();
                    mappingSecurity.SetAccessRuleProtection(true, false);
                    mappingSecurity.AddAccessRule(new AccessRule<MemoryMappedFileRights>(identity.User,
                        MemoryMappedFileRights.FullControl, AccessControlType.Allow));
                    mutexSecurity = new MutexSecurity();
                    mutexSecurity.SetAccessRuleProtection(true, false);
                    mutexSecurity.AddAccessRule(new MutexAccessRule(identity.User, MutexRights.FullControl, AccessControlType.Allow));
                }
            }
            mapping = owner ? MemoryMappedFile.CreateNew(name, 20, MemoryMappedFileAccess.ReadWrite,
                MemoryMappedFileOptions.None, mappingSecurity, HandleInheritability.None) : MemoryMappedFile.OpenExisting(name);
            try
            {
                view = mapping.CreateViewAccessor();
                gate = owner ? new Mutex(false, name + "_gate", out _, mutexSecurity) :
                    Mutex.OpenExisting(name + "_gate", MutexRights.Synchronize | MutexRights.Modify);
            }
            catch { view?.Dispose(); mapping.Dispose(); throw; }
        }

        public static GameTimeControlChannel Create(string id) => new GameTimeControlChannel(id, true);
        public static GameTimeControlChannel Open(string id) => new GameTimeControlChannel(id, false);

        public int Publish(int seconds, bool target)
        {
            if (seconds < 0 || seconds > 360000000 || (target && seconds == 0))
                throw new ArgumentOutOfRangeException(nameof(seconds));
            Enter();
            try
            {
                int revision = checked(view.ReadInt32(RevisionOffset) + 1);
                view.Write(SecondsOffset, seconds);
                view.Write(TargetOffset, target ? 1 : 0);
                view.Write(RevisionOffset, revision);
                view.Write(PendingOffset, revision);
                return revision;
            }
            finally { gate.ReleaseMutex(); }
        }

        public bool Consume(ref int seconds, ref bool target)
        {
            Enter();
            try
            {
                int pending = view.ReadInt32(PendingOffset);
                int acknowledged = view.ReadInt32(AckOffset);
                if (pending == 0 || pending == acknowledged) return false;
                int next = view.ReadInt32(SecondsOffset);
                bool isTarget = view.ReadInt32(TargetOffset) == 1;
                if (next < 0 || next > 360000000 || (isTarget && next == 0)) return false;
                seconds = next;
                target = isTarget;
                view.Write(AckOffset, pending);
                return true;
            }
            finally { gate.ReleaseMutex(); }
        }

        public bool IsAcknowledged(int revision, bool withdraw = false)
        {
            Enter();
            try
            {
                if (view.ReadInt32(AckOffset) == revision) return true;
                if (withdraw && view.ReadInt32(PendingOffset) == revision) view.Write(PendingOffset, 0);
                return false;
            }
            finally { gate.ReleaseMutex(); }
        }

        private void Enter()
        {
            try
            {
                if (!gate.WaitOne(100)) throw new TimeoutException("Playtime command channel is busy.");
            }
            catch (AbandonedMutexException) { }
        }

        public void Dispose()
        {
            gate.Dispose();
            view.Dispose();
            mapping.Dispose();
        }
    }
}
