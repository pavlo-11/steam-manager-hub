using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        private static void GameTimePreparationTests()
        {
            Run("game-time limit channel works from another process", () =>
            {
                string id = Guid.NewGuid().ToString("N");
                using (var sender = GameTimeControlChannel.Create(id))
                using (var self = Process.GetCurrentProcess())
                {
                    int revision = sender.Publish(86400, true);
                    using (var child = Process.Start(new ProcessStartInfo(self.MainModule.FileName, "playtime-limit " + id)
                        { UseShellExecute = false, CreateNoWindow = true }))
                    {
                        if (!child.WaitForExit(3000))
                        {
                            child.Kill();
                            throw new TimeoutException("Test worker did not exit.");
                        }
                        Assert(child.ExitCode == 0 && sender.IsAcknowledged(revision), "child process did not confirm the duration");
                    }
                }
            });
            Run("game-time worker acknowledges edited limits and ignores withdrawn changes", () =>
            {
                string id = Guid.NewGuid().ToString("N");
                using (var sender = GameTimeControlChannel.Create(id))
                using (var worker = GameTimeControlChannel.Open(id))
                {
                    int seconds = 0;
                    bool target = false;
                    int first = sender.Publish(43200, false);
                    Assert(!sender.IsAcknowledged(first), "update was accepted before worker read it");
                    Assert(worker.Consume(ref seconds, ref target) && seconds == 43200 && !target, "12h initial limit changed");
                    Assert(sender.IsAcknowledged(first), "worker did not acknowledge the initial limit");
                    int update = sender.Publish(86400, true);
                    Assert(worker.Consume(ref seconds, ref target) && target && seconds == 86400, "edited goal did not reach worker");
                    Assert(sender.IsAcknowledged(update, withdraw: true), "withdrawing an accepted command lost its confirmation");
                    int timedOut = sender.Publish(1800, false);
                    Assert(!sender.IsAcknowledged(timedOut, withdraw: true), "withdrawn command was acknowledged");
                    Assert(!worker.Consume(ref seconds, ref target) && seconds == 86400 && target, "timed-out update was applied");
                    Throws<ArgumentOutOfRangeException>(() => sender.Publish(0, true));
                }
            });
            Run("game-time index preserves zero, ignores duplicate gaps and replaces old account data", () =>
            {
                var index = new Dictionary<uint, int?> { [9000] = 123 };
                var library = Enumerable.Range(1, 5000).Select(id => ((uint)id, (int?)(id - 1))).ToArray();
                var timer = Stopwatch.StartNew();
                GameTimePlaytimeIndex.Rebuild(index, new[] { (1u, (int?)null), (0u, (int?)50) }
                    .Concat(library).Concat(new[] { (1u, (int?)12), (5001u, (int?)null) }));
                for (uint id = 1; id <= 5000; id++)
                    Assert(index.TryGetValue(id, out var value) && value == id - 1, "incorrect indexed duration");
                Assert(index[1] == 0 && index[5001] == null && !index.ContainsKey(9000) && !index.ContainsKey(0),
                    "the index confused zero, missing data or previous account data");
                Console.WriteLine("5000 index entries and lookups: " + timer.Elapsed.TotalMilliseconds.ToString("F2") + " ms");
            });
            Run("game-time clock advances monotonically", () =>
            {
                var clock = new GameTimeClock();
                var start = clock.Elapsed;
                Assert(SpinWait.SpinUntil(() => clock.Elapsed > start, 1000), "worker clock did not advance");
                Assert(clock.Elapsed >= start, "worker clock moved backwards");
            });
            Run("game-time batch deduplicates AppIDs and validates explicit modes", () =>
            {
                var batch = new GameTimeBatchRequest();
                batch.Games.Add(new GameTimeGameRequest { AppId = 570, Mode = "duration", DurationSeconds = "3600" });
                batch.Games.Add(new GameTimeGameRequest { AppId = 570, Mode = "target", TargetHours = "15" });
                batch.Games.Add(new GameTimeGameRequest { AppId = 730, Mode = "target", TargetHours = "12.5" });
                batch.Games.Add(new GameTimeGameRequest { AppId = 440, Mode = "unlimited" });
                var unique = batch.UniqueGames().ToArray();
                Assert(unique.Select(game => game.AppId).SequenceEqual(new uint[] { 570, 730, 440 }), "duplicate changed queue order");
                Assert(unique[0].TryGetLimits(out var seconds, out var target) && seconds == 3600 && target == null, "duration was changed");
                Assert(unique[1].TryGetLimits(out seconds, out target) && seconds == null && target == 12.5m, "target was changed");
                Assert(unique[2].TryGetLimits(out seconds, out target) && seconds == null && target == null, "unlimited acquired a limit");
                unique[2].TargetHours = "50";
                unique[0].DurationSeconds = "60.5";
                Assert(!unique[2].TryGetLimits(out _, out _) && !unique[0].TryGetLimits(out _, out _), "conflicting or fractional limits were accepted");
            });
            Run("game-time queue releases slots on readiness, cancellation and individual failure", () =>
            {
                var queue = new GameTimeWorkerQueue();
                using (var cancel = new CancellationTokenSource())
                {
                    var ready = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    var end = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    var fail = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    var thirdStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    var first = queue.RunAsync(async next => { await ready.Task; next(); await end.Task; }, CancellationToken.None);
                    var second = queue.RunAsync(_ => fail.Task, CancellationToken.None);
                    var cancelled = queue.RunAsync(_ => throw new InvalidOperationException("Cancelled game started"), cancel.Token);
                    var third = queue.RunAsync(_ => { thirdStarted.SetResult(true); return Task.CompletedTask; }, CancellationToken.None);
                    Assert(!thirdStarted.Task.IsCompleted, "third game bypassed the two initialization slots");
                    cancel.Cancel();
                    Assert(SpinWait.SpinUntil(() => cancelled.IsCanceled, 2000), "queued game did not cancel");
                    ready.SetResult(true);
                    Assert(third.Wait(2000), "worker readiness did not release a slot");
                    Assert(!first.IsCompleted, "running worker was ended when the next game started");
                    var hold = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    var blocker = queue.RunAsync(_ => hold.Task, CancellationToken.None);
                    var fourth = queue.RunAsync(_ => Task.CompletedTask, CancellationToken.None);
                    Assert(!fourth.IsCompleted, "fourth worker bypassed the occupied slots");
                    fail.SetException(new InvalidOperationException("Simulated worker failure"));
                    Throws<InvalidOperationException>(() => second.GetAwaiter().GetResult());
                    Assert(fourth.Wait(2000), "worker failure blocked the queue");
                    hold.SetResult(true);
                    Assert(blocker.Wait(2000), "blocked worker did not finish");
                    end.SetResult(true);
                    Assert(first.Wait(2000), "running worker did not finish");
                }
            });
            Run("game-time leader refusal or failure releases all dependents", () =>
            {
                using (var preparation = new GameTimePreparation(TimeSpan.FromSeconds(5)))
                {
                    var first = preparation.WaitAsync(CancellationToken.None);
                    var second = preparation.WaitAsync(CancellationToken.None);
                    preparation.Complete(false);
                    Assert(!first.GetAwaiter().GetResult() && !second.GetAwaiter().GetResult(),
                        "dependent worker was allowed to start");
                }
            });
            Run("stopping one pending game does not cancel other games", () =>
            {
                using (var preparation = new GameTimePreparation(TimeSpan.FromSeconds(5)))
                using (var stop = new CancellationTokenSource())
                {
                    var stopped = preparation.WaitAsync(stop.Token);
                    var other = preparation.WaitAsync(CancellationToken.None);
                    stop.Cancel();
                    Assert(SpinWait.SpinUntil(() => stopped.IsCanceled, 2000), "pending game ignored cancellation");
                    Assert(!other.IsCompleted, "another game was affected by individual cancellation");
                    preparation.Complete(true);
                    Assert(other.GetAwaiter().GetResult(), "ready category did not release dependent");
                }
            });
            Run("game-time preparation excludes confirmation time and still expires", () =>
            {
                using (var preparation = new GameTimePreparation(TimeSpan.FromMilliseconds(500)))
                {
                    preparation.Pause();
                    var waiting = preparation.WaitAsync(CancellationToken.None);
                    Assert(!((IAsyncResult)waiting).AsyncWaitHandle.WaitOne(650), "confirmation consumed preparation budget");
                    preparation.Resume();
                    Assert(SpinWait.SpinUntil(() => waiting.IsCanceled, 2000), "preparation did not expire");
                }
            });
        }
    }
}
