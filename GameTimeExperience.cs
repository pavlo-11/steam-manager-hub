using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Sam.SteamActivity;
using Forms = System.Windows.Forms;

namespace SamModernScheduler1111
{
    public partial class MainWindow
    {
        private double _gameTimeFinishedElapsedMs;
        private ulong _gameTimePreferencesAccount;
        private GameTimePreferences _gameTimePreferences;
        private Forms.NotifyIcon _gameTimeTrayIcon;
        private Forms.ContextMenuStrip _gameTimeTrayMenu;
        private DispatcherTimer _gameTimeNotificationTimer;
        private int _gameTimeNotifications;
        private bool _gameTimeStopAllPrompt;

        public sealed class GameTimePreferences
        {
            public List<GameTimeGameRequest> Last { get; set; } = new List<GameTimeGameRequest>();
            public List<GameTimePreset> Presets { get; set; } = new List<GameTimePreset>();
        }

        public sealed class GameTimePreset
        {
            public string Name { get; set; }
            public List<GameTimeGameRequest> Games { get; set; }
        }

        private bool IsCurrentGameTimeAccount(string account) =>
            _isHubWindow && _steamConnected && _steamId != 0 && HasCurrentAccountData && account ==
                _steamId.ToString(CultureInfo.InvariantCulture);

        private string GameTimePreferencesPath => Path.Combine(AccountDataRoot, "game-time-presets.json");

        private GameTimePreferences ReadGameTimePreferences()
        {
            if (_gameTimePreferencesAccount == _steamId && _gameTimePreferences != null) return _gameTimePreferences;
            _gameTimePreferencesAccount = _steamId;
            _gameTimePreferences = new GameTimePreferences();
            if (!HasCurrentAccountData) return _gameTimePreferences;
            try
            {
                var file = new FileInfo(GameTimePreferencesPath);
                if (file.Exists && file.Length <= 4 * 1024 * 1024)
                {
                    var saved = TryReadJson<GameTimePreferences>(file.FullName);
                    if (saved?.Presets != null && saved.Last != null) _gameTimePreferences = saved;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { App.LogError("ReadGameTimePreferences", ex); }
            return _gameTimePreferences;
        }

        private void SendGameTimePreferences()
        {
            string account = _steamId.ToString(CultureInfo.InvariantCulture);
            var saved = IsCurrentGameTimeAccount(account) ? ReadGameTimePreferences() : new GameTimePreferences();
            PostJson(new { type = "gameTimePreferences", account, saved });
        }

        private void SaveGameTimePreferences(GameTimePreferences proposed)
        {
            if (!TryWriteJson(GameTimePreferencesPath, proposed))
            {
                SendToast("error", AsfPageText("Не удалось сохранить параметры игрового времени.", "Could not save playtime settings."));
                return;
            }
            _gameTimePreferences = proposed;
            SendGameTimePreferences();
        }

        private void SaveLastGameTimeSettings(IEnumerable<GameTimeGameRequest> games)
        {
            var changes = games.ToDictionary(game => game.AppId);
            if (changes.Count == 0) return;
            var saved = ReadGameTimePreferences();
            SaveGameTimePreferences(new GameTimePreferences
            {
                Last = saved.Last.Where(game => game != null && !changes.ContainsKey(game.AppId))
                    .Concat(changes.Values).ToList(),
                Presets = saved.Presets
            });
        }

        private void ChangeGameTimePreset(Dictionary<string, object> message, bool remove)
        {
            var batch = ReadGameTimeBatch(message);
            if (!IsCurrentGameTimeAccount(batch.Account)) return;
            string name = GetString(message, "name").Trim();
            if (name.Length == 0 || name.Length > 64 || name.Any(char.IsControl)) return;
            var saved = ReadGameTimePreferences();
            var presets = saved.Presets.Where(item => item != null &&
                !string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!remove)
            {
                var games = batch.UniqueGames().ToList();
                var owned = new HashSet<uint>(_library.Where(game => game.IsOwned).Select(game => game.AppId));
                if (games.Count == 0 || games.Count > 5000 || presets.Count >= 32 ||
                    games.Any(game => !owned.Contains(game.AppId) || !game.TryGetLimits(out _, out _)))
                {
                    SendToast("warn", AsfPageText("Проверьте выбранные игры и параметры. Доступно до 32 наборов.",
                        "Check the selected games and settings. Up to 32 presets are supported."));
                    return;
                }
                presets.Add(new GameTimePreset { Name = name, Games = games });
            }
            SaveGameTimePreferences(new GameTimePreferences { Last = saved.Last, Presets = presets });
        }

        private static IEnumerable<uint> ReadSelectedGameTimeIds(Dictionary<string, object> message)
        {
            if (!message.TryGetValue("appIds", out var value) || !(value is IEnumerable items)) yield break;
            foreach (var item in items)
                if (uint.TryParse(Convert.ToString(item, CultureInfo.InvariantCulture), NumberStyles.None,
                    CultureInfo.InvariantCulture, out uint id) && id != 0) yield return id;
        }

        private void ConfirmStopAllGameTime(string account)
        {
            if (_gameTimeStopAllPrompt) return;
            var lifetime = _gameTimeSessionCts;
            _gameTimeStopAllPrompt = true;
            try
            {
                if (!IsCurrentGameTimeAccount(account) || lifetime == null || lifetime.IsCancellationRequested) return;
                if (MessageBox.Show(this, AsfPageText("Остановить все активные и ожидающие игровые сессии?",
                        "Stop all running and queued playtime sessions?"), "SAM", MessageBoxButton.YesNo,
                        MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes &&
                    ReferenceEquals(lifetime, _gameTimeSessionCts) && IsCurrentGameTimeAccount(account))
                    RequestGameTimeWorkerExit();
            }
            finally
            {
                _gameTimeStopAllPrompt = false;
                PostJson(new { type = "gameTimeStopAllResult" });
            }
        }

        private async Task EditRunningGameTimeAsync(Dictionary<string, object> message)
        {
            string account = GetString(message, "account");
            uint id = GetUInt(message, "appId");
            if (!IsCurrentGameTimeAccount(account) || !_gameTimeSessions.TryGetValue(id, out var session) ||
                session.Status != GameTimeStatus.Running || session.Channel == null || session.Editing) return;

            var channel = session.Channel;
            var elapsed = (decimal)session.Clock.Elapsed.TotalSeconds;
            int seconds;
            decimal? goal = null;
            decimal? goalBase = null;
            if (GetString(message, "mode") == "extend")
            {
                if (session.TargetHours.HasValue || !session.DurationSeconds.HasValue ||
                    !int.TryParse(GetString(message, "minutes"), NumberStyles.None, CultureInfo.InvariantCulture, out int minutes) ||
                    minutes <= 0 || minutes > 43200 || session.DurationSeconds.Value + minutes * 60 > 2592000)
                {
                    SendToast("warn", AsfPageText("Продлить можно сеанс с таймером, до 30 суток всего.",
                        "Only timed sessions can be extended, up to 30 days total."));
                    return;
                }
                seconds = session.DurationSeconds.Value + minutes * 60;
            }
            else
            {
                var entry = new GameTimeGameRequest { Mode = GetString(message, "mode"), TargetHours = ReadBatchNumber(message, "targetHours") };
                int? verified = GetConfirmedSteamPlaytimeMinutes(id) ?? session.ConfirmedMinutesAtStart;
                if (!entry.TryGetLimits(out _, out goal) || !goal.HasValue || !verified.HasValue)
                {
                    SendToast("warn", AsfPageText("Укажите допустимую цель и подтвердите игровое время Steam.",
                        "Enter a valid goal and load confirmed Steam playtime."));
                    return;
                }
                decimal estimate = session.GoalBaseSeconds.HasValue
                    ? session.GoalBaseSeconds.Value + Math.Max(0, elapsed - session.GoalAnchorSeconds)
                    : session.ConfirmedMinutesAtStart.HasValue ? session.ConfirmedMinutesAtStart.Value * 60m + elapsed : 0;
                goalBase = Math.Max(verified.Value * 60m, estimate);
                decimal remaining = goal.Value * 3600m - goalBase.Value;
                if (remaining <= 0 || elapsed + remaining > 360000000)
                {
                    SendToast("warn", AsfPageText("Цель должна быть выше текущего расчётного времени.",
                        "The goal must exceed the current estimated playtime."));
                    return;
                }
                seconds = (int)Math.Ceiling(elapsed + remaining);
            }

            session.Editing = true;
            session.Revision++;
            SendGameTimeState();
            var token = session.Lifetime.Token;
            try
            {
                int revision = channel.Publish(seconds, goal.HasValue);
                bool applied = false;
                for (int attempt = 0; attempt < 12 && ReferenceEquals(channel, session.Channel); attempt++)
                {
                    if (token.IsCancellationRequested) break;
                    if (channel.IsAcknowledged(revision)) { applied = true; break; }
                    await Task.Delay(100);
                }
                if (!applied && ReferenceEquals(channel, session.Channel))
                    applied = channel.IsAcknowledged(revision, withdraw: true);
                if (!applied || !ReferenceEquals(channel, session.Channel) || !IsCurrentGameTimeAccount(account))
                {
                    if (!token.IsCancellationRequested)
                        SendToast("warn", AsfPageText("Worker не подтвердил изменение лимита.", "The worker did not confirm the new limit."));
                    return;
                }
                session.DurationSeconds = seconds;
                session.TargetHours = goal;
                session.GoalBaseSeconds = goalBase;
                session.GoalAnchorSeconds = elapsed;
                SaveLastGameTimeSettings(new[] { new GameTimeGameRequest { AppId = id,
                    Mode = goal.HasValue ? "target" : "duration",
                    TargetHours = goal?.ToString(CultureInfo.InvariantCulture),
                    DurationSeconds = goal.HasValue ? null : seconds.ToString(CultureInfo.InvariantCulture) } });
            }
            catch (Exception ex)
            {
                App.LogError("GameTimeLimit", ex);
                if (!token.IsCancellationRequested) SendToast("error",
                    AsfPageText("Не удалось передать лимит процессу.", "Could not send the limit to the worker."));
            }
            finally { session.Editing = false; session.Revision++; SendGameTimeState(); }
        }

        private void EnsureGameTimeTray()
        {
            if (_gameTimeTrayIcon != null) return;
            _gameTimeTrayMenu = new Forms.ContextMenuStrip();
            _gameTimeTrayMenu.Items.Add(AsfPageText("Открыть SAM", "Open SAM"), null, (_, __) =>
                Dispatcher.BeginInvoke(new Action(RestoreGameTimeTrayWindow)));
            _gameTimeTrayMenu.Items.Add(AsfPageText("Выход", "Exit"), null, (_, __) =>
                Dispatcher.BeginInvoke(new Action(() => { RestoreGameTimeTrayWindow(); Close(); })));
            _gameTimeTrayIcon = new Forms.NotifyIcon { Icon = SystemIcons.Application, Text = "SMH — Steam Manager Hub",
                ContextMenuStrip = _gameTimeTrayMenu, Visible = true };
            _gameTimeTrayIcon.DoubleClick += (_, __) => Dispatcher.BeginInvoke(new Action(RestoreGameTimeTrayWindow));
            _gameTimeTrayIcon.BalloonTipClicked += (_, __) => Dispatcher.BeginInvoke(new Action(RestoreGameTimeTrayWindow));
        }

        private void HideGameTimeTrayWindow()
        {
            EnsureGameTimeTray();
            Hide();
        }

        private void RestoreGameTimeTrayWindow()
        {
            if (_isClosing) return;
            Show();
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Activate();
        }

        private void NotifyCompletedGameTime()
        {
            if (_isClosing || _drainingAsf) return;
            _gameTimeNotifications++;
            if (_gameTimeNotificationTimer == null)
            {
                _gameTimeNotificationTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
                _gameTimeNotificationTimer.Tick += (_, __) =>
                {
                    _gameTimeNotificationTimer.Stop();
                    int count = _gameTimeNotifications;
                    _gameTimeNotifications = 0;
                    EnsureGameTimeTray();
                    _gameTimeTrayIcon.ShowBalloonTip(4000, "SMH — Steam Manager Hub",
                        AsfPageText("Завершено игровых сессий: ", "Playtime sessions completed: ") + count,
                        Forms.ToolTipIcon.Info);
                };
            }
            if (!_gameTimeNotificationTimer.IsEnabled) _gameTimeNotificationTimer.Start();
        }

        private void DisposeGameTimeTray()
        {
            _gameTimeNotificationTimer?.Stop();
            _gameTimeNotifications = 0;
            _gameTimeTrayIcon?.Dispose();
            _gameTimeTrayMenu?.Dispose();
        }
    }
}
