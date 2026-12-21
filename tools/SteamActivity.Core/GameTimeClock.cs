using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Sam.SteamActivity
{
    // The Windows unbiased counter excludes time spent suspended. Stopwatch
    // supplies the monotonic timer and bounds the result on systems that expose both clocks.
    public sealed class GameTimeClock
    {
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
        private readonly bool _hasUnbiasedClock;
        private readonly ulong _start;

        public GameTimeClock()
        {
            try { _hasUnbiasedClock = QueryUnbiasedInterruptTime(out _start); }
            catch (EntryPointNotFoundException) { }
        }

        public TimeSpan Elapsed
        {
            get
            {
                var elapsed = _stopwatch.Elapsed;
                if (_hasUnbiasedClock && QueryUnbiasedInterruptTime(out ulong current) && current >= _start)
                    return TimeSpan.FromTicks(Math.Min(elapsed.Ticks, (long)(current - _start)));
                return elapsed;
            }
        }

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool QueryUnbiasedInterruptTime(out ulong time);
    }
}
