using System;
using System.Threading;
using System.Threading.Tasks;

namespace Sam.SteamActivity.Tests
{
    internal static partial class Program
    {
        private static void GameTimePreparationTests()
        {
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
