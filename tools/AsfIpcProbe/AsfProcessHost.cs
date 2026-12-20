using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace AsfIpcProbe
{
    internal sealed class AsfProcessHost : IDisposable
    {
        private Process _ownedProcess;

        public bool AlreadyRunning { get; private set; }
        public bool StartedByProbe => _ownedProcess != null;
        public event EventHandler Exited;

        public bool TryStart(string executablePath, out string message)
        {
            Process[] existing = Process.GetProcessesByName("ArchiSteamFarm");
            try
            {
                if (existing.Length > 0)
                {
                    AlreadyRunning = true;
                    message = "ASF process already exists; did not start another instance.";
                    return false;
                }
            }
            finally
            {
                foreach (Process process in existing) process.Dispose();
            }

            if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath))
            {
                message = "ASF executable was not found.";
                return false;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = Path.GetFullPath(executablePath),
                WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(executablePath)),
                UseShellExecute = false,
                CreateNoWindow = false
            };

            try
            {
                _ownedProcess = Process.Start(startInfo);
                if (_ownedProcess == null)
                {
                    message = "Windows did not return an ASF process handle.";
                    return false;
                }
                _ownedProcess.EnableRaisingEvents = true;
                _ownedProcess.Exited += OnExited;
                message = "Started ASF process.";
                return true;
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is Win32Exception || ex is IOException || ex is UnauthorizedAccessException)
            {
                message = "Could not start ASF (" + ex.GetType().Name + ").";
                DisposeOwnedProcess();
                return false;
            }
        }

        private void OnExited(object sender, EventArgs e) { Exited?.Invoke(this, EventArgs.Empty); }

        private void DisposeOwnedProcess()
        {
            if (_ownedProcess == null) return;
            try { _ownedProcess.Exited -= OnExited; } catch { }
            try { _ownedProcess.Dispose(); } catch { }
            _ownedProcess = null;
        }

        public void Dispose() { DisposeOwnedProcess(); }
    }
}
