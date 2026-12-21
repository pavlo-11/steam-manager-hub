using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Threading;
using System.Xml.Linq;
using System.Xml.XPath;
using Screen = System.Windows.Forms.Screen;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Win32;
using SAM.API;
using SAM.API.Callbacks;
using Sam.SteamActivity;

namespace SamModernScheduler1111
{
    public class AppSettingsModel
    {
        public string BgTheme { get; set; } = "midnight";
        public string AccentColor { get; set; } = "#3B82F6";
        public string FontFamily { get; set; } = "Segoe UI";
        public string CornerRadius { get; set; } = "14,10";
        public string Density { get; set; } = "normal";
        public string Language { get; set; } = "russian";
        public bool MaskSpoilers { get; set; } = true;
        public string SteamProfileInput { get; set; } = "";
        public string SteamProfile { get; set; } = "";
        public double WindowLeft { get; set; } = -1;
        public double WindowTop { get; set; } = -1;
        public double WindowWidth { get; set; } = 1360;
        public double WindowHeight { get; set; } = 860;
        public bool WindowBoundsSaved { get; set; }
        public bool WindowMaximized { get; set; }
    }

    public class SteamProfileGameStats
    {
        public uint AppId { get; set; }
        public string Name { get; set; } = "";
        public int? PlaytimeMinutes { get; set; }
        public int? Playtime2WeeksMinutes { get; set; }
        public DateTime? LastPlayed { get; set; }
    }

    public class SteamProfileStats
    {
        public string ProfileInput { get; set; } = "";
        public string SteamId { get; set; } = "";
        public string Persona { get; set; } = "";
        public string Avatar { get; set; } = "";
        public bool Ok { get; set; }
        public bool IsPrivate { get; set; }
        public string ErrorMessage { get; set; } = "Введите публичный профиль Steam.";
        public string Status { get; set; } = "idle";
        public int? TotalGames { get; set; }
        public long? TotalMinutes { get; set; }
        public long? Recent2WeeksMinutes { get; set; }
        public bool ApiDataUsed { get; set; }
        public List<SteamProfileGameStats> Games { get; set; } = new List<SteamProfileGameStats>();
    }

    public class LibraryGameEntry
    {
        public uint AppId { get; set; }
        public string Name { get; set; } = "";
        public bool IsInstalled { get; set; }
        public bool IsOwned { get; set; }
        public int? PlaytimeMinutes { get; set; }
        public DateTime? LastPlayed { get; set; }
        public int? AchievementsUnlocked { get; set; }
        public int? AchievementsTotal { get; set; }
        public bool AchievementStatsReliable { get; set; }
        public DateTime? AchievementStatsUpdatedAt { get; set; }
        public Dictionary<string, bool> AchievementStates { get; set; } = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
    }

    public class AchievementItem
    {
        public int SchemaIndex { get; set; }
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string IconNormal { get; set; } = "";
        public string IconLocked { get; set; } = "";
        public bool IsHidden { get; set; }
        public bool SpoilerRevealed { get; set; }
        public bool HasConfirmedState { get; set; }
        public bool IsAlreadyUnlocked { get; set; }
        public bool IsSelected { get; set; }
        public double? GlobalPercent { get; set; }
        public int DelaySeconds { get; set; } = 15;
        public string ExactTimeInput { get; set; } = "";
        public DateTime? TargetExactTime { get; set; }
        public int? QueueOrder { get; set; }
        public string PredictedTimeText { get; set; } = "";
        public string StatusText { get; set; } = "Закрыто";
        public string StatusKind { get; set; } = "locked";

        public Dictionary<string, string> LocalizedNames { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> LocalizedDescs { get; set; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public void ApplyLanguage(string langCode)
        {
            if (LocalizedNames.TryGetValue(langCode, out var n) && !string.IsNullOrEmpty(n))
                Name = n;
            else if (LocalizedNames.TryGetValue("english", out var enN) && !string.IsNullOrEmpty(enN))
                Name = enN;
            else
                Name = LocalizedNames.Values.FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? Id;

            if (LocalizedDescs.TryGetValue(langCode, out var d) && !string.IsNullOrEmpty(d))
                Description = d;
            else if (LocalizedDescs.TryGetValue("english", out var enD) && !string.IsNullOrEmpty(enD))
                Description = enD;
            else
                Description = LocalizedDescs.Values.FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? "";
        }
    }

    public class PlanEntryModel
    {
        public string Id { get; set; } = "";
        public int DelaySeconds { get; set; }
        public string ExactTimeInput { get; set; } = "";
    }

    public class PlanFileModel
    {
        public uint AppId { get; set; }
        public string GameName { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<PlanEntryModel> Items { get; set; } = new List<PlanEntryModel>();
    }

    public class ChainItemModel
    {
        public string FilePath { get; set; } = "";
        public uint AppId { get; set; }
        public string GameName { get; set; } = "";
        public int Count { get; set; }
        public string Status { get; set; } = "pending";
        public string Name { get; set; } = "";
        public int EstimatedSeconds { get; set; }
    }

    public class SchedulerScheduleModel
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Mode { get; set; } = "simple";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public List<ChainItemModel> Items { get; set; } = new List<ChainItemModel>();
    }

    public class SchedulerHistoryModel
    {
        public string ScheduleName { get; set; } = "";
        public string TaskName { get; set; } = "";
        public string FilePath { get; set; } = "";
        public uint AppId { get; set; }
        public string Status { get; set; } = "done";
        public DateTime FinishedAt { get; set; } = DateTime.Now;
        public string Details { get; set; } = "";
    }

    public class BulkGameResultModel
    {
        public uint AppId { get; set; }
        public string GameName { get; set; } = "";
        public string Status { get; set; } = "pending";
        public string Reason { get; set; } = "";
        public DateTime? FinishedAt { get; set; }
        public int? AchievementsUnlocked { get; set; }
        public int? AchievementsTotal { get; set; }
    }

    public class BulkQueueModel
    {
        public string Operation { get; set; } = "unlock";
        public string Status { get; set; } = "idle";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<BulkGameResultModel> Games { get; set; } = new List<BulkGameResultModel>();
        public int CurrentIndex { get; set; } = -1;
        public string WorkerStatus { get; set; } = "idle";
        public bool StopRequested { get; set; }
        public int Total => Games?.Count ?? 0;
        public int Succeeded => (Games ?? new List<BulkGameResultModel>()).Count(x => x.Status == "done");
        public int Skipped => (Games ?? new List<BulkGameResultModel>()).Count(x => x.Status == "skipped");
        public int Errors => (Games ?? new List<BulkGameResultModel>()).Count(x => x.Status == "error");
        public int StatsUnavailable => (Games ?? new List<BulkGameResultModel>()).Count(x => x.Status == "statsUnavailable");
        public int SaveFailed => (Games ?? new List<BulkGameResultModel>()).Count(x => x.Status == "saveFailed");
        public int Remaining => (Games ?? new List<BulkGameResultModel>()).Count(x => x.Status == "pending" || x.Status == "running");
    }

    public class SimpleVdfNode
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public List<SimpleVdfNode> Children { get; } = new List<SimpleVdfNode>();

        public SimpleVdfNode this[string key] =>
            Children.FirstOrDefault(c => string.Equals(c.Name, key, StringComparison.OrdinalIgnoreCase)) ?? new SimpleVdfNode();

        public string AsString(string def = "") => Value?.ToString() ?? def;
        public int AsInt(int def = 0) => Value is int i ? i : (int.TryParse(Value?.ToString(), out int p) ? p : def);

        public static SimpleVdfNode LoadBinary(string path)
        {
            using (var fs = File.OpenRead(path))
            using (var br = new BinaryReader(fs, Encoding.UTF8))
            {
                var root = new SimpleVdfNode { Name = "root" };
                ReadNode(br, root);
                return root;
            }
        }

        private static void ReadNode(BinaryReader br, SimpleVdfNode parent)
        {
            while (br.BaseStream.Position < br.BaseStream.Length)
            {
                byte type = br.ReadByte();
                if (type == 8) break;

                string key = ReadNullTermString(br);
                var child = new SimpleVdfNode { Name = key };

                switch (type)
                {
                    case 0: ReadNode(br, child); break;
                    case 1: child.Value = ReadNullTermString(br); break;
                    case 2:
                    case 4:
                    case 6: child.Value = br.ReadInt32(); break;
                    case 3: child.Value = br.ReadSingle(); break;
                    case 5: child.Value = ReadWideString(br); break;
                    case 7: child.Value = br.ReadUInt64(); break;
                    case 10: child.Value = br.ReadInt64(); break;
                    default: return;
                }
                parent.Children.Add(child);
            }
        }

        private static string ReadNullTermString(BinaryReader br)
        {
            var bytes = new List<byte>();
            byte b;
            while (br.BaseStream.Position < br.BaseStream.Length && (b = br.ReadByte()) != 0)
                bytes.Add(b);
            return Encoding.UTF8.GetString(bytes.ToArray());
        }

        private static string ReadWideString(BinaryReader br)
        {
            var bytes = new List<byte>();
            while (br.BaseStream.Position + 1 < br.BaseStream.Length)
            {
                byte b1 = br.ReadByte();
                byte b2 = br.ReadByte();
                if (b1 == 0 && b2 == 0) break;
                bytes.Add(b1);
                bytes.Add(b2);
            }
            return Encoding.Unicode.GetString(bytes.ToArray());
        }
    }

    public partial class MainWindow : Window
    {
        private const string AppVersion = "1.0.0-beta.4";
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint esFlags);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint { public int X; public int Y; }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(IntPtr monitor, int dpiType, out uint dpiX, out uint dpiY);
        private const uint ES_CONTINUOUS = 0x80000000;
        private const uint ES_SYSTEM_REQUIRED = 0x00000001;

        private readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        private readonly Random _rng = new Random();
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        private readonly string _settingsPath;
        private ulong _dataAccount;
        private ulong _initialLibraryAccount;
        private int _initialLibraryAttempts;
        private string _profileInput = "";
        private string _libraryCachePath => Path.Combine(AccountDataRoot, "library_cache.json");
        private string _backupDir => Path.Combine(AccountDataRoot, "backups");
        private string _scheduleDir => Path.Combine(AccountDataRoot, "schedules");
        private string _schedulePath => Path.Combine(AccountDataRoot, "scheduler.json");
        private string _historyPath => Path.Combine(AccountDataRoot, "scheduler_history.json");
        private string _bulkQueuePath => Path.Combine(AccountDataRoot, "bulk_queue.json");
        private string _bulkLogPath => Path.Combine(AccountDataRoot, "bulk_processing.log");
        private string AccountDataRoot => Path.Combine(App.AppLocalDir, "accounts", _dataAccount.ToString(CultureInfo.InvariantCulture));
        private bool AccountWorkInProgress => _bulkRunnerActive || _chainRunning || _openingGame || _isRunning || _gameTimeStarting || _gameTimeSession != null;
        private bool HasCurrentAccountData => _dataAccount != 0 && _dataAccount == (_isHubWindow ? _steamId : ReadGameAccount());
        private static readonly object BulkLogSync = new object();
        private readonly SemaphoreSlim _syncGate = new SemaphoreSlim(1, 1);

        private WebView2 _webView;
        private bool _webReady;
        private bool _isClosing;
        private readonly AsfIntegration _asfIntegration = new AsfIntegration(App.AppLocalDir, null, null,
            (operation, ex) => App.LogError("ASF " + operation, ex));
        private readonly CancellationTokenSource _asfLifetime = new CancellationTokenSource();
        private Task<Sam.SteamActivity.ActivityResult> _asfOperation;
        private bool _openingGame;
        private ulong? _reservedSteamAccount;
        private bool _allowClose;
        private bool _isHubWindow;
        private string _parentCloseEventName = "";
        private EventWaitHandle _parentCloseSignal;
        private DispatcherTimer _parentCloseMonitor;
        private readonly List<Process> _childGameProcesses = new List<Process>();
        private readonly Dictionary<(int Pid, long Started), string> _childGameProcessAccounts =
            new Dictionary<(int Pid, long Started), string>();

        private AppSettingsModel _settings = new AppSettingsModel();
        private readonly List<LibraryGameEntry> _library = new List<LibraryGameEntry>();
        private readonly List<AchievementItem> _allItems = new List<AchievementItem>();
        private SteamProfileStats _profileStats = new SteamProfileStats();
        private readonly Dictionary<uint, int?> _playtimeIndex = new Dictionary<uint, int?>();
        private bool _gameTimeLibraryDirty = true;
        private string _gameTimeSnapshotAccount;
        private bool _gameTimeLibraryAvailable;
        private readonly Dictionary<uint, (GameTimeStatus Status, DateTime Started, int Revision)> _gameTimeSentSessions =
            new Dictionary<uint, (GameTimeStatus Status, DateTime Started, int Revision)>();
        private object _gameTimeSentSummary;
        private int _gameTimeRecentRevision;
        private GameTimeClock _gameTimeCategoryClock;
        private readonly List<ChainItemModel> _chain = new List<ChainItemModel>();
        private readonly List<SchedulerScheduleModel> _schedules = new List<SchedulerScheduleModel>();
        private readonly List<SchedulerHistoryModel> _history = new List<SchedulerHistoryModel>();
        private BulkQueueModel _bulkQueue = new BulkQueueModel();
        private readonly HashSet<uint> _selectedLibraryGames = new HashSet<uint>();
        private bool _bulkPauseRequested;
        private TaskCompletionSource<bool> _bulkPauseTcs;
        private bool _closeAfterBulkQueue;
        private bool _bulkRunnerActive;
        private bool _bulkPersistenceFailed;
        private bool _bulkWorkerMode;
        private string _bulkWorkerOperation = "";
        private string _bulkWorkerResultPath = "";
        private bool _lastStatsReceived;
        private int _lastSchedulerSetFailures;
        private int _lastSchedulerStoreFailures;

        private Client _steamClient;
        private UserStatsReceived _statsCallback;
        private TaskCompletionSource<bool> _statsTcs;
        private bool _steamConnected;
        private bool _steamOfflineStateSent;
        private int _steamProcessState = -1;
        private readonly CancellationTokenSource _steamMonitorCts = new CancellationTokenSource();
        private Task _steamMonitorTask;
        private CancellationTokenSource _steamProfileRequestCts;
        private CancellationTokenSource _librarySyncCts;
        private CancellationTokenSource _profileStatsCts;
        private CancellationTokenSource _rarityRequestCts;
        private ulong _profileHeaderSteamIdLoading;
        private DateTime _nextProfileHeaderRetryUtc = DateTime.MinValue;
        private ulong _steamId;
        private ulong _startupSteamAccountId;
        private string _persona = "Steam";
        private string _personaAvatar = "";

        private uint _activeAppId;
        private string _activeGameName = "";
        private string _workerPlanPath = "";
        private GameTimeSessionModel _gameTimeSession;
        private readonly Dictionary<uint, GameTimeSessionModel> _gameTimeSessions = new Dictionary<uint, GameTimeSessionModel>();
        private readonly GameTimeWorkerQueue _gameTimeWorkerQueue = new GameTimeWorkerQueue();
        private long _gameTimeBatchSequence;
        private int _gameTimeWebDocument;
        private GameTimeBatchResult _gameTimeLatestResult;
        private readonly List<(ulong Account, GameTimeGameResult Result)> _gameTimeRecent =
            new List<(ulong Account, GameTimeGameResult Result)>();
        private readonly Dictionary<ulong, int> _gameTimeCompleted = new Dictionary<ulong, int>();
        private Process _gameTimeWorkerProcess;
        private Task _gameTimeOperation;
        private bool _gameTimeStarting;
        private DateTime _gameTimeCategoryStartedUtc;
        private GameTimeEndReason _gameTimeCategoryEnd;
        private bool _gameTimeReleaseFailed;
        private Sam.SteamActivity.GameTimePreparation _gameTimePreparation;
        private TaskCompletionSource<bool> _gameTimeReleased;
        private TaskCompletionSource<bool> _gameTimeDrained;
        private string _gameTimeError;
        private CancellationTokenSource _gameTimeSessionCts;

        private sealed class GameTimeSessionModel
        {
            public uint AppId { get; set; }
            public string Name { get; set; }
            public ulong Account { get; set; }
            public DateTime StartedUtc { get; set; }
            public GameTimeClock Clock { get; set; }
            public GameTimeControlChannel Channel { get; set; }
            public bool Editing { get; set; }
            public int Revision { get; set; }
            public double? StoppedElapsedMs { get; set; }
            public decimal? GoalBaseSeconds { get; set; }
            public decimal GoalAnchorSeconds { get; set; }
            public GameTimeStatus Status { get; set; }
            public GameTimeEndReason EndReason { get; set; }
            public string Detail { get; set; }
            public TaskCompletionSource<GameTimeGameResult> LaunchResult { get; } =
                new TaskCompletionSource<GameTimeGameResult>(TaskCreationOptions.RunContinuationsAsynchronously);
            public Process WorkerProcess { get; set; }
            public CancellationTokenSource Lifetime { get; set; }
            public int? DurationSeconds { get; set; }
            public decimal? TargetHours { get; set; }
            public int? ConfirmedMinutesAtStart { get; set; }
        }
        private bool _schemaMissing;
        private bool _showSchemaMissingWarning;
        private bool? _gameAccess;
        private int? _statsCallbackResult;
        private string _schemaPath = "";
        private string _statusText = "Готово к работе";
        private string _planSummaryText = "Выбрано: 0 достижений";

        private bool _isRunning;
        private bool _chainRunning;
        private int _chainActiveIndex = -1;
        private CancellationTokenSource _runCts;
        private CancellationTokenSource _chainCts;
        private Process _activeChainProcess;
        private readonly SemaphoreSlim _chainPauseGate = new SemaphoreSlim(1, 1);
        private bool _chainPaused;
        private bool _chainFarmStopRequested;
        private bool _chainSkipRequested;
        private string _activeScheduleName = "";

        private readonly DispatcherTimer _steamCallbackTimer;

        public MainWindow()
        {
            InitializeComponent();
            _asfIntegration.SetupDiagnostic = stage => App.LogSteamDiagnostic(0, "asf-setup " + stage);

            _settingsPath = Path.Combine(App.AppLocalDir, "settings.json");
            Directory.CreateDirectory(App.AppLocalDir);
            Directory.CreateDirectory(_backupDir);
            Directory.CreateDirectory(_scheduleDir);

            try { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12; } catch { }

            LoadSettings();
            LoadLibraryCache();
            ParseStartupArgs();
            if (_startupSteamAccountId != 0) ActivateAccountData(_startupSteamAccountId);
            if (_activeAppId == 0 && !string.IsNullOrWhiteSpace(_workerPlanPath))
            {
                try
                {
                    var plan = ReadPlan(_workerPlanPath);
                    if (plan != null) _activeAppId = plan.AppId;
                }
                catch (Exception ex) { App.LogError("Read worker plan", ex); }
            }
            if (_bulkWorkerMode)
            {
                WindowState = WindowState.Minimized;
                ShowInTaskbar = false;
                ShowActivated = false;
            }
            LoadSchedulerData();
            LoadBulkQueue();

            _steamCallbackTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            _steamCallbackTimer.Tick += delegate
            {
                try { _steamClient?.RunCallbacks(false); }
                catch (Exception ex) { HandleSteamCallbackFailure(ex); }
            };

            if (!string.IsNullOrWhiteSpace(_parentCloseEventName))
            {
                try
                {
                    _parentCloseSignal = EventWaitHandle.OpenExisting(_parentCloseEventName);
                    _parentCloseMonitor = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
                    _parentCloseMonitor.Tick += delegate
                    {
                        if (_parentCloseSignal == null || !_parentCloseSignal.WaitOne(0)) return;
                        _parentCloseMonitor.Stop();
                        CloseWithoutPrompt();
                    };
                    _parentCloseMonitor.Start();
                }
                catch (WaitHandleCannotBeOpenedException) { }
                catch (Exception ex) { App.LogError("Open parent close signal", ex); }
            }
            else if (_activeAppId == 0 && string.IsNullOrWhiteSpace(_workerPlanPath))
            {
                _isHubWindow = true;
                _parentCloseEventName = "Local\\SamModernScheduler1111-HubClose-" + Process.GetCurrentProcess().Id;
                try { _parentCloseSignal = new EventWaitHandle(false, EventResetMode.ManualReset, _parentCloseEventName); }
                catch (Exception ex) { App.LogError("Create hub close signal", ex); }
            }
            Loaded += OnWindowLoaded;
            Closing += OnWindowClosing;
            Closing += DrainAsfOnClosing;
            Closed += OnWindowClosed;
            SystemEvents.SessionEnding += OnSystemSessionEnding;
        }
private void LogBulkActivity(string category, string message)
        {
            try
            {
                string line = DateTime.Now.ToString("o", CultureInfo.InvariantCulture) + "\t" + category + "\t" + (message ?? "") + Environment.NewLine;
                lock (BulkLogSync) File.AppendAllText(_bulkLogPath, line, Utf8NoBom);
            }
            catch (Exception ex)
            {
                App.LogError("LogBulkActivity", ex);
            }
        }

        private void ParseStartupArgs()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 1; i < args.Length; i++)
            {
                if (string.Equals(args[i], "--worker", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    _workerPlanPath = args[++i];
                }
                else if (string.Equals(args[i], "--parent-close-event", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    _parentCloseEventName = args[++i];
                }
                else if (string.Equals(args[i], "--steam-account", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    ulong.TryParse(args[++i], NumberStyles.None, CultureInfo.InvariantCulture, out _startupSteamAccountId);
                }
                else if (string.Equals(args[i], "--bulk-worker", StringComparison.OrdinalIgnoreCase))
                {
                    _bulkWorkerMode = true;
                }
                else if (string.Equals(args[i], "--bulk-operation", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    _bulkWorkerOperation = args[++i];
                }
                else if (string.Equals(args[i], "--bulk-result", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    _bulkWorkerResultPath = args[++i];
                }
                else if (uint.TryParse(args[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out uint appId) && appId > 0)
                {
                    _activeAppId = appId;
                }
            }

        }

        private async void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            RestoreWindowBounds();
            StartSteamMonitor();
            try
            {
                await InitializeModernWebViewAsync();
            }
            catch (Exception ex)
            {
                App.LogError("InitializeModernWebViewAsync", ex);
                bool english = string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase);
                MessageBox.Show((english ? "Could not initialize WebView2:\n" : "Не удалось инициализировать WebView2:\n") + ex.Message,
                    english ? "WebView2 error" : "Ошибка WebView2",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_allowClose) return;

            bool isGameWindow = _activeAppId > 0 || !string.IsNullOrWhiteSpace(_workerPlanPath);
            bool hasChildWindows = _isHubWindow && GetActiveChildGameProcesses().Count > 0;
            bool hasActiveTasks = _isRunning || _chainRunning || _activeChainProcess != null || _gameTimeStarting || _gameTimeSession != null
                || _bulkQueue.Status == "running" || _bulkQueue.Status == "pausing"
                || !string.IsNullOrWhiteSpace(_workerPlanPath);

            if (!isGameWindow && !hasChildWindows && !hasActiveTasks) return;

            bool english = string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase);
            string message = isGameWindow
                ? (english
                    ? "Closing this window stops its tasks and ends only this game session. The main menu will stay open. Continue?"
                    : "Закрытие этого окна остановит его задачи и завершит только текущую игровую сессию. Главное меню останется открытым. Продолжить?")
                : (english
                    ? "Closing the main menu stops all tasks and closes every open achievements window. Continue?"
                    : "Закрытие главного меню завершит все задачи и закроет открытые окна достижений. Продолжить?");
            var result = MessageBox.Show(message, english ? "Exit" : "Завершение процесса", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            if (!isGameWindow && (_bulkQueue.Status == "running" || _bulkQueue.Status == "pausing"))
            {
                e.Cancel = true;
                _closeAfterBulkQueue = true;
                HandleStopBulkQueue();
                return;
            }

            _allowClose = true;
            if (_isHubWindow && _parentCloseSignal != null)
            {
                try { _parentCloseSignal.Set(); } catch { }
            }
            StopActiveSchedulerAndSession(resetGameState: false);
        }

        private void CloseWithoutPrompt()
        {
            _allowClose = true;
            Close();
        }

        private bool _drainingAsf;

        private async void DrainAsfOnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (e.Cancel || _allowClose) return;
            var gameTimeRelease = _gameTimeSessionCts == null ? null : _gameTimeReleased?.Task;
            bool operationPending = (_asfOperation != null && !_asfOperation.IsCompleted) ||
                (gameTimeRelease != null && !gameTimeRelease.IsCompleted);
            var asfSettings = _asfIntegration.Load();
            bool processOwned = _asfIntegration.GetAsfProcessStatus() == "ASF запущен из SAM";
            bool stopAsf = processOwned && !asfSettings.LeaveRunningOnSamClose;
            if (!operationPending && !stopAsf) return;
            e.Cancel = true;
            if (_drainingAsf) return;
            _drainingAsf = true;
            _allowClose = true;
            RequestGameTimeWorkerExit(GameTimeEndReason.Closing);
            _asfLifetime.Cancel();
            StopActiveSchedulerAndSession(resetGameState: false);
            try { if (_asfOperation != null) await _asfOperation; }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("ASF shutdown: " + ex.GetType().Name); }
            try { if (gameTimeRelease != null) await gameTimeRelease; }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Game-time shutdown: " + ex.GetType().Name); }
            if (stopAsf)
            {
                try { await _asfIntegration.StopAsfProcessAsync(asfSettings, CancellationToken.None); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine("ASF process shutdown: " + ex.GetType().Name); }
            }
            _ = Dispatcher.BeginInvoke(new Action(CloseWithoutPrompt));
        }

        private void OnWindowClosed(object sender, EventArgs e)
        {
            _isClosing = true;
            DisposeGameTimeTray();
            _steamAccountLifetime.Cancel();
            _steamAccountLifetime.Dispose();
            _gameProcessExitMonitor?.Stop();
            _gameProcessTracked?.Dispose();
            _gameProcessTracked = null;
            if (_trackedGameIdentity != null) TryRemoveSteamProcessRecord(_trackedGameIdentity);
            try { SystemEvents.SessionEnding -= OnSystemSessionEnding; } catch { }
            CancelSteamOperations();
            try { StopActiveSchedulerAndSession(resetGameState: true); } catch { }
            _asfLifetime.Cancel();
            var pending = _asfOperation;
            if (pending == null) _asfIntegration.Dispose();
            else pending.ContinueWith(_ => _asfIntegration.Dispose(), TaskScheduler.Default);
            try { _steamMonitorCts.Cancel(); } catch { }
            try { _profileStatsCts?.Cancel(); } catch { }
            try { _rarityRequestCts?.Cancel(); } catch { }
            try { _steamCallbackTimer.Stop(); } catch { }
            try { _parentCloseMonitor?.Stop(); } catch { }
            try { SetThreadExecutionState(ES_CONTINUOUS); } catch { }
            SaveWindowBounds();
            try { SaveSettings(); } catch { }

            var webView = _webView;
            _webView = null;
            if (webView?.CoreWebView2 != null)
                webView.CoreWebView2.WebMessageReceived -= OnWebMessageReceived;
            try { webView?.Dispose(); } catch { }
            try { _parentCloseSignal?.Dispose(); } catch { }
            _parentCloseSignal = null;
            foreach (var child in _childGameProcesses)
                try { child.Dispose(); } catch { }
            _childGameProcesses.Clear();
        }

        private void OnSystemSessionEnding(object sender, SessionEndingEventArgs e)
        {
            _allowClose = true;
        }

        private void RestoreWindowBounds()
        {
            try
            {
                var screens = Screen.AllScreens;
                if (screens == null || screens.Length == 0) return;
                var savedLeft = _settings.WindowLeft;
                var savedTop = _settings.WindowTop;
                var savedWidth = _settings.WindowWidth;
                var savedHeight = _settings.WindowHeight;
                bool hasSavedBounds = _settings.WindowBoundsSaved && savedWidth > 0 && savedHeight > 0;
                var areas = screens.Select(s =>
                {
                    GetScreenWorkingAreaDip(s, out double areaLeft, out double areaTop, out double areaWidth, out double areaHeight);
                    return new { Screen = s, Left = areaLeft, Top = areaTop, Width = areaWidth, Height = areaHeight };
                }).ToList();
                var target = areas.FirstOrDefault(a => hasSavedBounds
                    && savedLeft < a.Left + a.Width && savedTop < a.Top + a.Height
                    && savedLeft + Math.Max(1, savedWidth) > a.Left
                    && savedTop + Math.Max(1, savedHeight) > a.Top)
                    ?? areas.FirstOrDefault(a => a.Screen.Primary) ?? areas[0];
                MinWidth = Math.Min(960, Math.Max(480, target.Width));
                MinHeight = Math.Min(640, Math.Max(360, target.Height));
                double width = hasSavedBounds && savedWidth >= MinWidth ? savedWidth : Math.Min(1360, target.Width * .88);
                double height = hasSavedBounds && savedHeight >= MinHeight ? savedHeight : Math.Min(860, target.Height * .88);
                Width = Math.Min(width, target.Width);
                Height = Math.Min(height, target.Height);
                Left = hasSavedBounds ? Math.Max(target.Left, Math.Min(savedLeft, target.Left + target.Width - Width)) : target.Left + (target.Width - Width) / 2;
                Top = hasSavedBounds ? Math.Max(target.Top, Math.Min(savedTop, target.Top + target.Height - Height)) : target.Top + (target.Height - Height) / 2;
                WindowState = _bulkWorkerMode ? WindowState.Minimized : (_settings.WindowMaximized ? WindowState.Maximized : WindowState.Normal);
            }
            catch (Exception ex) { App.LogError("RestoreWindowBounds", ex); }
        }

        private static void GetScreenWorkingAreaDip(Screen screen, out double left, out double top, out double width, out double height)
        {
            double scaleX = 1, scaleY = 1;
            try
            {
                var bounds = screen.Bounds;
                var point = new NativePoint { X = bounds.Left + bounds.Width / 2, Y = bounds.Top + bounds.Height / 2 };
                IntPtr monitor = MonitorFromPoint(point, 2);
                if (monitor != IntPtr.Zero && GetDpiForMonitor(monitor, 0, out uint dpiX, out uint dpiY) == 0)
                {
                    if (dpiX > 0) scaleX = dpiX / 96.0;
                    if (dpiY > 0) scaleY = dpiY / 96.0;
                }
            }
            catch { }
            var area = screen.WorkingArea;
            left = area.Left / scaleX;
            top = area.Top / scaleY;
            width = area.Width / scaleX;
            height = area.Height / scaleY;
        }

        private void SaveWindowBounds()
        {
            if (!_isHubWindow || WindowState == WindowState.Minimized) return;
            try
            {
                _settings.WindowMaximized = WindowState == WindowState.Maximized;
                if (!_settings.WindowMaximized)
                {
                    _settings.WindowLeft = Left;
                    _settings.WindowTop = Top;
                    _settings.WindowWidth = Width;
                    _settings.WindowHeight = Height;
                    _settings.WindowBoundsSaved = true;
                }
            }
            catch (Exception ex) { App.LogError("SaveWindowBounds", ex); }
        }

        private void StopActiveSchedulerAndSession(bool resetGameState)
        {
            try { _runCts?.Cancel(); } catch { }
            try { _chainCts?.Cancel(); } catch { }
            TerminateActiveChainProcess();
            _runCts = null;
            _chainCts = null;
            _isRunning = false;
            _chainRunning = false;
            _chainActiveIndex = -1;
            SetThreadExecutionState(ES_CONTINUOUS);

            DisposeSteamClient();

            if (resetGameState)
            {
                _activeAppId = 0;
                _activeGameName = "";
                _allItems.Clear();
            }
        }

        private void LaunchSeparateGameWindow(uint appId)
        {
            if (appId == 0) return;
            if (!IsSteamClientRunning())
            {
                SendToast("error", "Для открытия окна достижений запустите клиент Steam.");
                return;
            }

            try
            {
                string exePath = Process.GetCurrentProcess().MainModule?.FileName;
                if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
                {
                    SendToast("error", "Не удалось определить путь к исполняемому файлу.");
                    return;
                }

                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = appId.ToString(CultureInfo.InvariantCulture)
                        + SteamAccountArgument()
                        + (_isHubWindow && !string.IsNullOrWhiteSpace(_parentCloseEventName)
                            ? " --parent-close-event " + QuoteProcessArgument(_parentCloseEventName)
                            : ""),
                    UseShellExecute = false
                };
                Process child = Process.Start(psi);
                if (_isHubWindow && child != null)
                {
                    _childGameProcesses.Add(child);
                    try
                    {
                        ulong account = ReadGameAccount();
                        if (account > 0 && !child.HasExited)
                            _childGameProcessAccounts[(child.Id, child.StartTime.ToUniversalTime().Ticks)] =
                                account.ToString(CultureInfo.InvariantCulture);
                    }
                    catch (InvalidOperationException) { }
                    catch (System.ComponentModel.Win32Exception) { }
                }
                App.LogSteamDiagnostic(appId, "child-launch started=" + (child != null) +
                    " childPid=" + (child?.Id.ToString(CultureInfo.InvariantCulture) ?? "none"));
                SendToast("info", $"Открыто окно игры (AppID {appId}).");
            }
            catch (Exception ex)
            {
                App.LogError("LaunchSeparateGameWindow", ex);
                SendToast("error", "Не удалось открыть окно игры: " + ex.Message);
            }
        }

        private List<Process> GetActiveChildGameProcesses()
        {
            var managedWorkers = new HashSet<Process>(_gameTimeSessions.Values
                .Where(session => session.WorkerProcess != null).Select(session => session.WorkerProcess));
            _childGameProcesses.RemoveAll(process =>
            {
                if (managedWorkers.Contains(process)) return false;
                try
                {
                    if (!process.HasExited) return false;
                    int exitedPid = process.Id;
                    foreach (var identity in _childGameProcessAccounts.Keys.Where(key => key.Pid == exitedPid).ToList())
                        _childGameProcessAccounts.Remove(identity);
                    process.Dispose();
                }
                catch { }
                return true;
            });
            return _childGameProcesses.Where(process =>
            {
                try { return !process.HasExited; }
                catch (InvalidOperationException) { return false; }
            }).ToList();
        }

        private void RestartApplicationWindow()
        {
            try
            {
                SaveWindowBounds();
                SaveSettings();
                string exePath = Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
                {
                    string args = _activeAppId > 0 ? _activeAppId.ToString(CultureInfo.InvariantCulture) : "";
                    args += SteamAccountArgument();
                    if (_activeAppId > 0 && !string.IsNullOrWhiteSpace(_parentCloseEventName))
                        args += " --parent-close-event " + QuoteProcessArgument(_parentCloseEventName);
                    Process.Start(exePath, args);
                }
            }
            catch (Exception ex)
            {
                App.LogError("RestartApplicationWindow", ex);
            }
            finally
            {
                _allowClose = true;
                Application.Current?.Shutdown();
            }
        }

        private async Task InitializeModernWebViewAsync()
        {
            _webView = new WebView2();
            Content = _webView;

            string userDataFolder = Path.Combine(App.AppLocalDir, "WebView2");
            Directory.CreateDirectory(userDataFolder);

            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            if (_isClosing) return;
            await _webView.EnsureCoreWebView2Async(env);
            if (_isClosing) return;

            var core = _webView.CoreWebView2;
            core.Settings.AreDevToolsEnabled = false;
            core.NavigationStarting += (sender, args) =>
            {
                args.Cancel = args.Uri != WebUiAddress;
                if (args.Cancel) return;
                _webReady = false;
                _gameTimeWebDocument++;
                _gameTimeBatchSequence = 0;
                _gameTimeLatestResult = null;
                _gameTimeSnapshotAccount = null;
                _gameTimeSentSessions.Clear();
                _gameTimeSentSummary = null;
            };
            core.NewWindowRequested += (sender, args) => args.Handled = true;
            core.Settings.AreDefaultContextMenusEnabled = true;
            core.WebMessageReceived += OnWebMessageReceived;

            string webUiDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebUI");
            if (!Directory.Exists(webUiDir))
                throw new DirectoryNotFoundException("Папка WebUI не найдена: " + webUiDir);

            core.SetVirtualHostNameToFolderMapping(
                "app.local",
                webUiDir,
                CoreWebView2HostResourceAccessKind.Deny);

            var startupTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
            bool startupFailureShown = false;
            Action<string> showStartupError = reason =>
            {
                if (_webReady || _isClosing || startupFailureShown) return;
                startupFailureShown = true;
                startupTimer.Stop();
                App.LogError("WebView2 startup", new InvalidOperationException(reason));
                MessageBox.Show(AsfPageText(
                    "Встроенный интерфейс SAM не загрузился. Перезапустите приложение. Причина: ",
                    "The SAM interface failed to load. Restart the application. Reason: ") + reason,
                    "SAM / WebView2", MessageBoxButton.OK, MessageBoxImage.Error);
            };
            startupTimer.Tick += (s, e) =>
            {
                startupTimer.Stop();
                showStartupError(AsfPageText("нет ответа от интерфейса", "the interface did not respond"));
            };
            Closed += (s, e) => startupTimer.Stop();
            core.NavigationCompleted += (s, e) =>
            {
                if (!e.IsSuccess) showStartupError(e.WebErrorStatus.ToString());
            };
            startupTimer.Start();
            core.Navigate(WebUiAddress);
        }

        private void PostJson(object payload)
        {
            if (_isClosing || !_webReady || _webView == null || _webView.CoreWebView2 == null)
                return;

            string json;
            try
            {
                json = _json.Serialize(payload);
            }
            catch (Exception ex)
            {
                App.LogError("PostJson Serialize", ex);
                return;
            }

            if (Dispatcher.CheckAccess())
            {
                try { _webView.CoreWebView2.PostWebMessageAsJson(json); } catch { }
            }
            else
            {
                try
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (!_isClosing && _webView != null && _webView.CoreWebView2 != null)
                        {
                            try { _webView.CoreWebView2.PostWebMessageAsJson(json); } catch { }
                        }
                    }));
                }
                catch { }
            }
        }

        private void SendToast(string kind, string text)
        {
            PostJson(new { type = "toast", kind = kind, text = text });
        }

        private void SendProgress(string mode, bool running, int current, int total)
        {
            PostJson(new
            {
                type = "progress",
                mode = mode,
                running = running,
                current = current,
                total = total
            });
        }

        private void SendState()
        {
            int installed = HasCurrentAccountData ? _library.Count(x => x.IsInstalled) : 0;
            int owned = HasCurrentAccountData ? _library.Count(x => x.IsOwned) : 0;
            int totalAch = _allItems.Count;
            int unlockedAch = _allItems.Count(x => x.IsAlreadyUnlocked);
            int hiddenAch = _allItems.Count(x => x.IsHidden);
            bool steamScanning = !_steamConnected && Volatile.Read(ref _steamProcessState) == 1;

            PostJson(new
            {
                type = "state",
                isGameMode = _activeAppId > 0,
                activeAppId = _activeAppId,
                steamConnected = _steamConnected,
                steamScanning = steamScanning,
                steamId = _steamId > 0 ? _steamId.ToString(CultureInfo.InvariantCulture) : "",
                dataAccount = HasCurrentAccountData ? _dataAccount.ToString(CultureInfo.InvariantCulture) : "",
                persona = _persona,
                personaAvatar = _personaAvatar,
                totalGames = HasCurrentAccountData ? _library.Count : 0,
                installedGames = installed,
                ownedGames = owned,
                totalAch = totalAch,
                unlockedAch = unlockedAch,
                hiddenAch = hiddenAch,
                chainIndex = _chainActiveIndex,
                chainTotal = _chain.Count,
                status = _statusText,
                version = AppVersion,
                appLocalDir = App.AppLocalDir,
                settings = new
                {
                    bgTheme = _settings.BgTheme,
                    accentColor = _settings.AccentColor,
                    fontFamily = _settings.FontFamily,
                    cornerRadius = _settings.CornerRadius,
                    density = _settings.Density,
                    language = _settings.Language,
                    maskSpoilers = _settings.MaskSpoilers
                }
            });
        }

        private void SendLibrary()
        {
            var items = (HasCurrentAccountData ? _library : new List<LibraryGameEntry>())
                .OrderByDescending(g => g.IsInstalled)
                .ThenByDescending(g => g.IsOwned)
                .ThenBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
                .Select(g => new
                {
                    appId = g.AppId,
                    name = string.IsNullOrWhiteSpace(g.Name) ? ("AppID " + g.AppId) : g.Name,
                    isInstalled = g.IsInstalled,
                    isOwned = g.IsOwned,
                    playtimeMinutes = g.PlaytimeMinutes,
                    lastPlayed = g.LastPlayed,
                    achievementsUnlocked = g.AchievementStatsReliable ? g.AchievementsUnlocked : null,
                    achievementsTotal = g.AchievementsTotal,
                    achievementStatsUpdatedAt = g.AchievementStatsUpdatedAt,
                    isBulkSelected = _selectedLibraryGames.Contains(g.AppId)
                })
                .ToList();

            PostJson(new
            {
                type = "library",
                account = HasCurrentAccountData ? _dataAccount.ToString(CultureInfo.InvariantCulture) : "",
                items = items
            });
            if (_gameTimeLibraryDirty) SendGameTimeState();
        }

        private void SendBulkState()
        {
            var queue = HasCurrentAccountData ? (_bulkQueue ?? new BulkQueueModel()) : new BulkQueueModel();
            var current = queue.CurrentIndex >= 0 && queue.CurrentIndex < queue.Total ? queue.Games[queue.CurrentIndex] : null;
            PostJson(new
            {
                type = "bulkQueue",
                operation = queue.Operation,
                status = queue.Status,
                workerStatus = queue.WorkerStatus,
                total = queue.Total,
                succeeded = queue.Succeeded,
                skipped = queue.Skipped,
                errors = queue.Errors,
                statsUnavailable = queue.StatsUnavailable,
                saveFailed = queue.SaveFailed,
                remaining = queue.Remaining,
                currentIndex = queue.CurrentIndex,
                appId = current?.AppId ?? 0,
                gameName = current?.GameName ?? "",
                results = queue.Games ?? new List<BulkGameResultModel>()
            });
        }

        private string FormatDelay(int seconds)
        {
            seconds = Math.Max(0, seconds);
            var delay = TimeSpan.FromSeconds(seconds);
            return delay.TotalHours >= 1
                ? $"{(int)delay.TotalHours:00}:{delay.Minutes:00}:{delay.Seconds:00}"
                : $"{(int)delay.TotalMinutes:00}:{delay.Seconds:00}";
        }

        private static bool TryParseDelaySeconds(string raw, out int seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            string[] parts = raw.Trim().Split(':');
            int first;
            int second;
            int third;
            try
            {
                if (parts.Length == 2
                    && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out first)
                    && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out second)
                    && second < 60)
                {
                    seconds = checked(first * 60 + second);
                    return true;
                }

                if (parts.Length == 3
                    && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out first)
                    && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out second)
                    && int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out third)
                    && second < 60 && third < 60)
                {
                    seconds = checked(first * 3600 + second * 60 + third);
                    return true;
                }
            }
            catch (OverflowException)
            {
                seconds = 0;
            }

            return false;
        }

        private void SendAchievements()
        {
            RecalculateTimeline();

            var items = _allItems.Select(a => new
            {
                apiName = a.Id,
                name = a.Name,
                description = a.Description,
                iconUnlockedHash = a.IconNormal,
                iconLockedHash = a.IconLocked,
                isHidden = a.IsHidden,
                isSpoilerRevealed = a.SpoilerRevealed,
                isUnlocked = a.HasConfirmedState ? (bool?)a.IsAlreadyUnlocked : null,
                stateKnown = a.HasConfirmedState,
                isSelected = a.IsSelected,
                globalPercent = a.GlobalPercent,
                delayText = FormatDelay(a.DelaySeconds),
                exactTime = a.ExactTimeInput,
                queueOrder = a.QueueOrder.HasValue ? "#" + a.QueueOrder.Value.ToString(CultureInfo.InvariantCulture) : "—",
                status = a.StatusText,
                statusKind = a.StatusKind
            }).ToList();

            PostJson(new
            {
                type = "achievements",
                appId = _activeAppId,
                gameName = _activeGameName,
                schemaMissing = _schemaMissing && _showSchemaMissingWarning,
                schemaPath = _schemaPath,
                summary = _planSummaryText,
                items = items
            });
        }

        private void SendTimeline()
        {
            RecalculateTimeline();

            var rows = _allItems.Select(a => new
            {
                apiName = a.Id,
                isSelected = a.IsSelected,
                isUnlocked = a.HasConfirmedState ? (bool?)a.IsAlreadyUnlocked : null,
                stateKnown = a.HasConfirmedState,
                queueOrder = a.QueueOrder.HasValue ? "#" + a.QueueOrder.Value.ToString(CultureInfo.InvariantCulture) : "—",
                status = a.StatusText,
                statusKind = a.StatusKind,
                delayText = FormatDelay(a.DelaySeconds),
                exactTime = a.ExactTimeInput
            }).ToList();

            PostJson(new
            {
                type = "timeline",
                summary = _planSummaryText,
                rows = rows
            });
        }

        private void SendRowStatus(AchievementItem a)
        {
            PostJson(new
            {
                type = "rowStatus",
                apiName = a.Id,
                status = a.StatusText,
                statusKind = a.StatusKind,
                isUnlocked = a.HasConfirmedState ? (bool?)a.IsAlreadyUnlocked : null,
                stateKnown = a.HasConfirmedState,
                isSelected = a.IsSelected,
                isSpoilerRevealed = a.SpoilerRevealed
            });
        }

        private void SendChain()
        {
            var items = (HasCurrentAccountData ? _chain : new List<ChainItemModel>()).Select(c => new
            {
                path = c.FilePath,
                fileName = string.IsNullOrWhiteSpace(c.Name) ? Path.GetFileName(c.FilePath) : c.Name,
                appId = c.AppId,
                gameName = c.GameName,
                itemsCount = c.Count,
                status = c.Status,
                estimatedSeconds = c.EstimatedSeconds
            }).ToList();

            var schedules = (HasCurrentAccountData ? _schedules : new List<SchedulerScheduleModel>()).Select(s => new
            {
                id = s.Id,
                name = s.Name,
                mode = s.Mode,
                appIds = string.Join(", ", (s.Items ?? new List<ChainItemModel>()).Where(x => x != null).Select(x => x.AppId).Distinct()),
                createdAt = s.CreatedAt,
                updatedAt = s.UpdatedAt,
                itemCount = s.Items.Count,
                estimatedSeconds = s.Items.Sum(x => x.EstimatedSeconds)
            }).ToList();

            var history = (HasCurrentAccountData ? _history : new List<SchedulerHistoryModel>()).Take(30).Select(h => new
            {
                scheduleName = h.ScheduleName,
                taskName = h.TaskName,
                status = h.Status,
                finishedAt = h.FinishedAt,
                details = h.Details
            }).ToList();

            int remaining = _chain.Skip(Math.Max(0, _chainActiveIndex)).Sum(x => x.EstimatedSeconds);
            string nextTask = _chainActiveIndex >= 0 && _chainActiveIndex < _chain.Count
                ? (_chain[_chainActiveIndex].Name ?? _chain[_chainActiveIndex].GameName)
                : "";

            PostJson(new
            {
                type = "chain",
                running = _chainRunning,
                paused = _chainPaused,
                activeIndex = _chainActiveIndex,
                nextTask = nextTask,
                remainingSeconds = remaining,
                items = items,
                schedules = schedules,
                history = history
            });
        }

        private const string WebUiAddress = "https://app.local/index.html";
        private static readonly bool GameTimeEnabled = true;

        private async void OnWebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                if (e.Source != WebUiAddress) return;
                var msg = _json.Deserialize<Dictionary<string, object>>(e.WebMessageAsJson);
                if (msg == null) return;

                string cmd = GetString(msg, "command");
                if (!GameTimeEnabled && cmd.StartsWith("gameTime", StringComparison.Ordinal)) return;
                if (!HasCurrentAccountData && IsAccountDataCommand(cmd))
                {
                    SendToast("warn", "Не удалось подтвердить текущий аккаунт Steam. Данные не изменены.");
                    return;
                }

                switch (cmd)
                {
                    case "ready":
                        _webReady = true;
                        if (_activeAppId == 0 && !string.IsNullOrWhiteSpace(_workerPlanPath))
                        {
                            _allowClose = true;
                            Application.Current.Shutdown(1);
                            break;
                        }
                        LoadSettings();
                        if (_isHubWindow) EnsureLibrarySession();
                        RefreshSteamAccountStatus();
                        RefreshAccountData();
                        SendState();
                        SendProfileStats();
                        SendLibrary();
                        SendChain();
                        SendBulkState();
                        TryInitialLibrarySync();

                        if (_activeAppId > 0)
                        {
                            if (!IsSteamClientRunning())
                            {
                                SendToast("error", "Для работы окон достижений запустите клиент Steam.");
                                if (_bulkWorkerMode) await HandleBulkWorkerAsync();
                                else if (!string.IsNullOrWhiteSpace(_workerPlanPath))
                                {
                                    _allowClose = true;
                                    Application.Current.Shutdown(1);
                                }
                                break;
                            }
                            bool opened = await OpenGameAsync(_activeAppId);
                            if (!opened && !_bulkWorkerMode && !string.IsNullOrWhiteSpace(_workerPlanPath))
                            {
                                _allowClose = true;
                                Application.Current.Shutdown(1);
                                break;
                            }
                            if (_bulkWorkerMode)
                            {
                                await HandleBulkWorkerAsync(opened);
                            }
                            else if (!string.IsNullOrWhiteSpace(_workerPlanPath))
                            {
                                int exitCode = 1;
                                if (File.Exists(_workerPlanPath))
                                {
                                    if (await RunGameOperationAsync(() =>
                                    {
                                        if (!ApplyPlanFromFile(_workerPlanPath, showToast: false)) return Task.FromResult(false);
                                        return HandleRunSchedulerAsync();
                                    })) exitCode = 0;
                                }
                                _allowClose = true;
                                CancelSteamOperations();
                                DisposeSteamClient();
                                if (_asfOperation != null)
                                {
                                    try { await _asfOperation; }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine("ASF worker shutdown: " + ex.GetType().Name);
                                        exitCode = 1;
                                    }
                                }
                                Application.Current.Shutdown(exitCode);
                            }
                        }
                        break;

                    case "syncLibrary":
                        if (!_isHubWindow) break;
                        if (IsBulkQueueBusy())
                            SendToast("warn", "Дождитесь завершения массовой обработки перед синхронизацией библиотеки.");
                        else if (!IsSteamClientRunning())
                            SendToast("warn", "Для синхронизации библиотеки запустите клиент Steam.");
                        else
                        {
                            await SyncLibraryAsync();
                        }
                        break;

                    case "selectLibraryGame":
                        HandleSelectLibraryGame(GetUInt(msg, "appId"), GetBool(msg, "selected"));
                        break;

                    case "selectAllLibraryGames":
                        _selectedLibraryGames.Clear();
                        foreach (var game in _library.Where(game => game.IsOwned)) _selectedLibraryGames.Add(game.AppId);
                        SendLibrary();
                        break;

                    case "clearLibrarySelection":
                        _selectedLibraryGames.Clear();
                        SendLibrary();
                        break;

                    case "startBulkQueue":
                        if (!GetBool(msg, "confirmed"))
                            SendToast("warn", "Подтвердите предупреждение перед запуском массовой обработки.");
                        else
                            await HandleStartBulkQueueAsync(GetString(msg, "operation"));
                        break;

                    case "pauseBulkQueue":
                        HandlePauseBulkQueue();
                        break;

                    case "resumeBulkQueue":
                        await HandleResumeBulkQueueAsync();
                        break;

                    case "stopBulkQueue":
                        HandleStopBulkQueue();
                        break;

                    case "saveBulkReport":
                        HandleSaveBulkReport();
                        break;

                    case "openGame":
                        uint appId = GetUInt(msg, "appId");
                        App.LogSteamDiagnostic(appId, "webui-openGame hub=" + _isHubWindow +
                            " activeAppId=" + _activeAppId.ToString(CultureInfo.InvariantCulture));
                        if (appId > 0)
                        {
                            if (!IsSteamClientRunning())
                            {
                                SendToast("error", "Откройте клиент Steam перед запуском окна достижений.");
                                break;
                            }
                            if (IsBulkQueueBusy())
                            {
                                SendToast("warn", "Дождитесь завершения массовой обработки перед открытием игры.");
                                break;
                            }
                            if (_activeAppId == 0 || _activeAppId != appId)
                                LaunchSeparateGameWindow(appId);
                            else
                                await OpenGameAsync(appId);
                        }
                        break;

                    case "openHub":
                        if (_activeAppId > 0)
                            SendToast("warn", "Библиотека недоступна в окне игры. Закройте окно, чтобы вернуться в хаб.");
                        else
                        {
                            StopActiveSchedulerAndSession(resetGameState: true);
                            LoadSettings();
                            _statusText = "Библиотека игр";
                            InitializeSteamLibrarySession();
                            SendState();
                            SendLibrary();
                        }
                        break;

                    case "closeGameWindow":
                        CloseWithoutPrompt();
                        break;

                    case "toggleSpoiler":
                        HandleToggleSpoiler(GetString(msg, "apiName"));
                        break;

                    case "moveAchievement":
                        HandleMoveAchievement(GetString(msg, "apiName"), GetInt(msg, "dir"));
                        break;

                    case "applyPreset":
                        HandleApplyPreset(GetString(msg, "preset"), GetString(msg, "timer"));
                        break;

                    case "selectAllLocked":
                        foreach (var a in _allItems)
                        {
                            if (a.HasConfirmedState && !a.IsAlreadyUnlocked)
                                a.IsSelected = true;
                        }
                        SendAchievements();
                        SendTimeline();
                        break;

                    case "unselectAll":
                        foreach (var a in _allItems)
                            a.IsSelected = false;
                        SendAchievements();
                        SendTimeline();
                        break;

                    case "sortAchievements":
                        HandleSortAchievements(GetString(msg, "mode"));
                        break;

                    case "saveJson":
                        HandleSaveJson();
                        break;

                    case "loadJson":
                        HandleLoadJson();
                        break;

                    case "runScheduler":
                        if (_isRunning) _runCts?.Cancel();
                        else await RunGameOperationAsync(HandleRunSchedulerAsync);
                        break;

                    case "lockSelected":
                        var selectedToLock = new HashSet<string>(_allItems.Where(a => a.IsSelected).Select(a => a.Id));
                        await RunGameOperationAsync(() => HandleLockSelected(selectedToLock));
                        break;

                    case "resetAllStats":
                        await RunGameOperationAsync(HandleResetAllStats);
                        break;

                    case "refreshGameStats":
                        await RunGameOperationAsync(() => Task.FromResult(true));
                        break;

                    case "toggleSelect":
                        HandleToggleSelect(GetString(msg, "apiName"), GetBool(msg, "selected"));
                        break;

                    case "setDelay":
                        HandleSetDelay(GetString(msg, "apiName"), GetString(msg, "value"));
                        break;

                    case "setExactTime":
                        HandleSetExactTime(GetString(msg, "apiName"), GetString(msg, "value"));
                        break;

                    case "setMaskSpoilers":
                        _settings.MaskSpoilers = GetBool(msg, "value");
                        SaveSettings();
                        SendState();
                        SendAchievements();
                        break;

                    case "addChainPlans":
                        HandleAddChainPlans();
                        break;

                    case "clearChain":
                        if (!_chainRunning)
                        {
                            _chain.Clear();
                            _chainActiveIndex = -1;
                            SendChain();
                            SendState();
                        }
                        break;

                    case "startChain":
                        await HandleStartChainAsync();
                        break;

                    case "moveChainItem":
                        HandleMoveChainItem(GetInt(msg, "index"), GetInt(msg, "dir"));
                        break;

                    case "removeChainItem":
                        HandleRemoveChainItem(GetInt(msg, "index"));
                        break;

                    case "pauseChain":
                        HandlePauseChain(GetBool(msg, "paused"));
                        break;

                    case "skipChainItem":
                        if (_chainRunning && _chainActiveIndex >= 0 && _chainActiveIndex < _chain.Count)
                        {
                            _chainSkipRequested = true;
                            TerminateActiveChainProcess();
                            SendChain();
                        }
                        break;

                    case "saveSchedule":
                        HandleSaveSchedule(GetString(msg, "name"), GetString(msg, "mode"));
                        break;

                    case "loadSchedule":
                        HandleLoadSchedule(GetString(msg, "id"));
                        break;

                    case "deleteSchedule":
                        HandleDeleteSchedule(GetString(msg, "id"));
                        break;

                    case "retryFailed":
                        HandleRetryFailed();
                        break;

                    case "createSimpleSchedule":
                        HandleCreateSimpleSchedule(GetUInt(msg, "appId"), GetString(msg, "name"), GetString(msg, "delay"));
                        break;

                    case "saveSettings":
                        HandleSaveSettings(msg);
                        break;

                    case "asfSettings":
                        if (_isHubWindow)
                        {
                            new AsfSettingsDialog(_asfIntegration, _steamId,
                                string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase)) { Owner = this }.ShowDialog();
                            await HandleAsfPageAsync("asfLoad", msg);
                        }
                        break;

                    case "asfAuthStatus":
                    case "asfCheck":
                        if (_isHubWindow || (_activeAppId != 0 && !_bulkWorkerMode && string.IsNullOrEmpty(_workerPlanPath)))
                            await SendAsfSnapshotAsync();
                        break;
                    case "gameTimeLoad":
                        if (_isHubWindow)
                        {
                            SendGameTimeState(sync: true);
                            RefreshPreviousSteamProcesses();
                        }
                        break;
                    case "gameTimeSync":
                        if (_isHubWindow) SendGameTimeState(sync: true);
                        break;
                    case "steamRecoveryStop":
                        if (_isHubWindow) await StopPreviousSteamProcessesAsync(GetString(msg, "account"));
                        break;
                    case "gameTimeStartBatch":
                        if (_isHubWindow) await StartGameTimeBatchAsync(ReadGameTimeBatch(msg));
                        break;
                    case "gameTimeStop":
                        if (_isHubWindow)
                        {
                            if (GetString(msg, "account") != AsfAccountKey) break;
                            uint stopAppId = GetUInt(msg, "appId");
                            if (stopAppId != 0) RequestGameTimeWorkerExit(stopAppId);
                        }
                        break;
                    case "gameTimeStopAll":
                        if (_isHubWindow) ConfirmStopAllGameTime(GetString(msg, "account"));
                        break;
                    case "gameTimeStopSelected":
                        if (IsCurrentGameTimeAccount(GetString(msg, "account")))
                        {
                            foreach (uint id in ReadSelectedGameTimeIds(msg).Distinct())
                                RequestGameTimeWorkerExit(id, publish: false);
                            SendGameTimeState();
                        }
                        break;
                    case "gameTimeEdit":
                        await EditRunningGameTimeAsync(msg);
                        break;
                    case "gameTimePresetSave":
                    case "gameTimePresetDelete":
                        ChangeGameTimePreset(msg, cmd == "gameTimePresetDelete");
                        break;
                    case "gameTimeTray":
                        if (_isHubWindow) HideGameTimeTrayWindow();
                        break;
                    case "cancelSteamWait":
                        if (_canCancelSteamSwitch)
                        {
                            _canCancelSteamSwitch = false;
                            _steamSwitchWait?.Cancel();
                        }
                        break;
                    case "asfLoad":
                    case "asfSave":
                    case "asfControl":
                    case "asfCancelWait":
                    case "asfStartProcess":
                    case "asfStopProcess":
                    case "asfCreateBot":
                    case "asfBotInput":
                        if (_isHubWindow) await HandleAsfPageAsync(cmd, msg);
                        break;

                    case "openAsfConfigGuide":
                        if (_isHubWindow)
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = "https://justarchinet.github.io/ASF-WebConfigGenerator/",
                                UseShellExecute = true
                            });
                        }
                        break;

                    case "asfBrowse":
                        if (_isHubWindow)
                        {
                            var picker = new OpenFileDialog { Filter = "ArchiSteamFarm (ArchiSteamFarm.exe)|ArchiSteamFarm.exe", CheckFileExists = true, Title = "Выберите ArchiSteamFarm.exe" };
                            if (picker.ShowDialog(this) == true)
                                PostJson(new { type = "asfBrowse", path = picker.FileName });
                        }
                        break;

                    case "resetSettings":
                        _settings = new AppSettingsModel();
                        SaveSettings();
                        SendState();
                        if (_allItems.Count > 0)
                        {
                            foreach (var a in _allItems) a.ApplyLanguage(_settings.Language);
                            SendAchievements();
                        }
                        SendToast("info", "Настройки сброшены по умолчанию.");
                        break;

                    case "openBackupFolder":
                        try
                        {
                            Directory.CreateDirectory(_backupDir);
                            Process.Start("explorer.exe", _backupDir);
                        }
                        catch (Exception ex)
                        {
                            SendToast("error", "Не удалось открыть папку бэкапов: " + ex.Message);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                App.LogError("OnWebMessageReceived", ex);
                SendToast("error", "Ошибка команды: " + ex.Message);
            }
        }

        private void HandleToggleSpoiler(string apiName)
        {
            var item = _allItems.FirstOrDefault(x => x.Id == apiName);
            if (item == null) return;
            item.SpoilerRevealed = !item.SpoilerRevealed;
            SendAchievements();
        }

        private void HandleMoveAchievement(string apiName, int dir)
        {
            int idx = _allItems.FindIndex(x => x.Id == apiName);
            if (idx < 0) return;
            int target = idx + dir;
            if (target < 0 || target >= _allItems.Count) return;

            var tmp = _allItems[idx];
            _allItems[idx] = _allItems[target];
            _allItems[target] = tmp;

            SendAchievements();
            SendTimeline();
        }

        private void HandleToggleSelect(string apiName, bool selected)
        {
            var item = _allItems.FirstOrDefault(x => x.Id == apiName);
            if (item == null || !item.HasConfirmedState) return;
            item.IsSelected = selected;
            SendTimeline();
        }

        private void HandleSetDelay(string apiName, string raw)
        {
            var item = _allItems.FirstOrDefault(x => x.Id == apiName);
            if (item == null || !item.HasConfirmedState || item.IsAlreadyUnlocked) return;
            if (!TryParseDelaySeconds(raw, out int seconds))
            {
                SendToast("warn", "Введите паузу в формате мм:сс или чч:мм:сс.");
                SendTimeline();
                return;
            }

            item.TargetExactTime = null;
            item.ExactTimeInput = "";
            item.DelaySeconds = seconds;
            SendTimeline();
        }

        private void HandleSetExactTime(string apiName, string value)
        {
            var item = _allItems.FirstOrDefault(x => x.Id == apiName);
            if (item == null || !item.HasConfirmedState || item.IsAlreadyUnlocked) return;

            string input = (value ?? "").Trim();
            if (input.Length == 0)
            {
                item.ExactTimeInput = "";
                item.TargetExactTime = null;
                SendTimeline();
                return;
            }

            string[] parts = input.Split(':');
            int hours = 0;
            int minutes = 0;
            int seconds = 0;
            bool validTime = (parts.Length == 2 || parts.Length == 3)
                && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out hours)
                && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out minutes)
                && (parts.Length == 2 || int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out seconds))
                && hours < 24 && minutes < 60 && seconds < 60;
            if (!validTime)
            {
                SendToast("warn", "Введите точное время в формате чч:мм или чч:мм:сс.");
                SendTimeline();
                return;
            }

            var timeOfDay = new TimeSpan(hours, minutes, seconds);
            item.ExactTimeInput = input;
            DateTime target = DateTime.Today.Add(timeOfDay);
            if (target <= DateTime.Now) target = target.AddDays(1);
            item.TargetExactTime = target;
            item.IsSelected = true;
            SendTimeline();
        }

        private void HandleApplyPreset(string preset, string customTimer)
        {
            var selected = _allItems.Where(x => x.IsSelected && x.HasConfirmedState && !x.IsAlreadyUnlocked).ToList();
            if (selected.Count == 0)
            {
                SendToast("warn", "Сначала отметьте галочками нужные закрытые достижения.");
                return;
            }

            int customDelaySeconds = 0;
            if (preset == "custom" && !TryParseDelaySeconds(customTimer, out customDelaySeconds))
            {
                SendToast("warn", "Введите паузу в формате мм:сс или чч:мм:сс.");
                return;
            }

            bool first = true;
            foreach (var a in selected)
            {
                a.TargetExactTime = null;
                a.ExactTimeInput = "";
                switch (preset)
                {
                    case "all":
                        a.DelaySeconds = 0;
                        break;
                    case "story":
                        a.DelaySeconds = first ? _rng.Next(30, 180) : _rng.Next(25 * 60, 55 * 60 + 1);
                        break;
                    case "side":
                        a.DelaySeconds = first ? _rng.Next(30, 180) : _rng.Next(8 * 60, 20 * 60 + 1);
                        break;
                    case "fast":
                        a.DelaySeconds = _rng.Next(4, 8);
                        break;
                    case "custom":
                        a.DelaySeconds = customDelaySeconds;
                        break;
                }
                first = false;
            }

            SendTimeline();
            SendToast("success", "Пресет применён (" + selected.Count + ").");
        }

        private void HandleSortAchievements(string mode)
        {
            if (_allItems.Count == 0) return;

            if (mode == "rarity")
            {
                bool hasRarity = _allItems.Any(x => x.GlobalPercent.HasValue);
                if (hasRarity)
                {
                    _allItems.Sort((a, b) =>
                    {
                        if (a.IsAlreadyUnlocked != b.IsAlreadyUnlocked)
                            return a.IsAlreadyUnlocked ? -1 : 1;
                        double pa = a.GlobalPercent ?? -1.0;
                        double pb = b.GlobalPercent ?? -1.0;
                        int cmp = pb.CompareTo(pa);
                        return cmp != 0 ? cmp : a.SchemaIndex.CompareTo(b.SchemaIndex);
                    });
                    SendToast("info", "Отсортировано по проценту игроков Steam.");
                }
                else
                {
                    _allItems.Sort((a, b) =>
                    {
                        int ra = a.IsAlreadyUnlocked ? 0 : (a.IsHidden ? 2 : 1);
                        int rb = b.IsAlreadyUnlocked ? 0 : (b.IsHidden ? 2 : 1);
                        int cmp = ra.CompareTo(rb);
                        return cmp != 0 ? cmp : a.SchemaIndex.CompareTo(b.SchemaIndex);
                    });
                    SendToast("info", "Глобальная редкость недоступна — сортировка по типу.");
                }
            }
            else
            {
                _allItems.Sort((a, b) => a.SchemaIndex.CompareTo(b.SchemaIndex));
                SendToast("info", "Возвращён порядок из базы схемы.");
            }

            SendAchievements();
            SendTimeline();
        }

        private void RecalculateTimeline()
        {
            DateTime cursor = DateTime.Now;
            int q = 1;
            int selectedCount = 0;
            int totalSecs = 0;

            foreach (var a in _allItems)
            {
                if (a.IsAlreadyUnlocked)
                {
                    a.QueueOrder = null;
                    a.PredictedTimeText = "";
                    a.StatusText = "Открыто";
                    a.StatusKind = "unlocked";
                    continue;
                }

                if (!a.IsSelected)
                {
                    a.QueueOrder = null;
                    a.PredictedTimeText = "";
                    if (!string.Equals(a.StatusKind, "error", StringComparison.OrdinalIgnoreCase))
                    {
                        a.StatusText = "Закрыто";
                        a.StatusKind = "locked";
                    }
                    continue;
                }

                int effectiveDelay = Math.Max(0, a.DelaySeconds);
                if (a.TargetExactTime.HasValue)
                {
                    DateTime target = a.TargetExactTime.Value;
                    while (target <= cursor)
                        target = target.AddDays(1);
                    effectiveDelay = Math.Max(0, (int)Math.Round((target - cursor).TotalSeconds));
                }

                cursor = cursor.AddSeconds(effectiveDelay);
                totalSecs += effectiveDelay;
                selectedCount++;
                a.QueueOrder = q++;

                if (!string.Equals(a.StatusKind, "countdown", StringComparison.OrdinalIgnoreCase))
                {
                    string dayPrefix = cursor.Date == DateTime.Today ? "Сегодня" : "Завтра";
                    string timeFmt = (totalSecs < 3600 || a.TargetExactTime.HasValue) ? $"{cursor:HH:mm:ss}" : $"{cursor:HH:mm}";
                    a.PredictedTimeText = $"{dayPrefix} в {timeFmt}";
                    a.StatusText = effectiveDelay == 0 && !a.TargetExactTime.HasValue
                        ? "В очереди • Сразу"
                        : $"В очереди • {dayPrefix} в {timeFmt}";
                    a.StatusKind = "queued";
                }
            }

            if (selectedCount == 0)
            {
                _planSummaryText = "Выбрано: 0 достижений";
            }
            else if (totalSecs == 0)
            {
                _planSummaryText = $"Выбрано: {selectedCount} • Мгновенно";
            }
            else
            {
                var ts = TimeSpan.FromSeconds(totalSecs);
                string dur = totalSecs < 60
                    ? $"~{totalSecs} сек (финиш {cursor:HH:mm:ss})"
                    : totalSecs < 3600
                        ? $"~{ts.Minutes} мин {ts.Seconds} сек (финиш {cursor:HH:mm:ss})"
                        : $"~{(int)ts.TotalHours} ч {ts.Minutes} мин (финиш {cursor:HH:mm})";
                _planSummaryText = $"Выбрано: {selectedCount} • {dur}";
            }
        }

        private void HandleSaveSettings(Dictionary<string, object> msg)
        {
            bool langChanged = false;
            bool maskSpoilersChanged = false;
            object settingsObj;
            var s = msg.TryGetValue("settings", out settingsObj) ? settingsObj as Dictionary<string, object> : msg;
            if (s != null)
            {
                string bg = GetString(s, "bgTheme");
                if (!string.IsNullOrEmpty(bg)) _settings.BgTheme = bg;

                string accent = GetString(s, "accentColor");
                if (!string.IsNullOrEmpty(accent)) _settings.AccentColor = accent;

                string font = GetString(s, "fontFamily");
                if (!string.IsNullOrEmpty(font)) _settings.FontFamily = font;

                string radius = GetString(s, "cornerRadius");
                if (!string.IsNullOrEmpty(radius)) _settings.CornerRadius = radius;

                string density = GetString(s, "density");
                if (!string.IsNullOrEmpty(density)) _settings.Density = density;

                string lang = GetString(s, "language");
                if (!string.IsNullOrEmpty(lang) && !string.Equals(lang, _settings.Language, StringComparison.OrdinalIgnoreCase))
                {
                    _settings.Language = lang;
                    langChanged = true;
                }

                if (s.ContainsKey("maskSpoilers"))
                {
                    bool maskSpoilers = GetBool(s, "maskSpoilers");
                    maskSpoilersChanged = _settings.MaskSpoilers != maskSpoilers;
                    _settings.MaskSpoilers = maskSpoilers;
                }
            }

            if (!SaveSettings()) return;
            SendState();
            if (maskSpoilersChanged && _allItems.Count > 0)
                SendAchievements();

            if (langChanged)
            {
                RestartApplicationWindow();
            }
        }

        private void HandleSaveJson()
        {
            if (_activeAppId == 0)
            {
                SendToast("warn", "Сначала откройте игру.");
                return;
            }

            var selected = _allItems.Where(x => x.IsSelected && x.HasConfirmedState && !x.IsAlreadyUnlocked).ToList();
            if (selected.Count == 0)
            {
                SendToast("warn", "Нет выбранных достижений для сохранения.");
                return;
            }

            var dlg = new SaveFileDialog
            {
                Filter = "JSON Plan (*.json)|*.json",
                FileName = $"plan_{_activeAppId}.json"
            };
            if (dlg.ShowDialog(this) != true) return;

            var model = new PlanFileModel
            {
                AppId = _activeAppId,
                GameName = _activeGameName,
                CreatedAt = DateTime.Now,
                Items = selected.Select(x => new PlanEntryModel
                {
                    Id = x.Id,
                    DelaySeconds = x.DelaySeconds,
                    ExactTimeInput = x.ExactTimeInput
                }).ToList()
            };

            File.WriteAllText(dlg.FileName, _json.Serialize(model), Encoding.UTF8);
            SendToast("success", "План сохранён: " + Path.GetFileName(dlg.FileName));
        }

        private void HandleLoadJson()
        {
            var dlg = new OpenFileDialog { Filter = "JSON Plan (*.json)|*.json" };
            if (dlg.ShowDialog(this) != true) return;
            ApplyPlanFromFile(dlg.FileName, showToast: true);
        }

        private PlanFileModel ReadPlan(string path, uint expectedAppId = 0)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = new StreamReader(stream, Encoding.UTF8, true))
            {
                if (stream.Length > 4 * 1024 * 1024)
                    throw new InvalidDataException(AsfPageText("План превышает 4 МБ.", "Plan exceeds 4 MB."));
                PlanFileModel plan;
                try { plan = _json.Deserialize<PlanFileModel>(reader.ReadToEnd()); }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException || ex is OverflowException)
                {
                    throw new InvalidDataException(AsfPageText("Повреждённый JSON.", "Invalid JSON."));
                }
                if (plan == null || plan.AppId == 0 || plan.Items == null || plan.Items.Count == 0 ||
                    plan.Items.Any(x => x == null || string.IsNullOrWhiteSpace(x.Id) || x.DelaySeconds < 0) ||
                    plan.Items.Select(x => x.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() != plan.Items.Count)
                    throw new InvalidDataException(AsfPageText("Пустой или некорректный план.", "Empty or invalid plan."));
                if (expectedAppId != 0 && plan.AppId != expectedAppId)
                    throw new InvalidDataException(AsfPageText("План другой игры. AppID ", "Plan belongs to another game. AppID ") + plan.AppId);
                return plan;
            }
        }

        private bool ApplyPlanFromFile(string filePath, bool showToast)
        {
            PlanFileModel model = null;
            try
            {
                model = ReadPlan(filePath, _activeAppId);
            }
            catch (Exception ex)
            {
                App.LogError("ApplyPlanFromFile", ex);
                if (showToast) SendToast("error", Path.GetFileName(filePath) + " — " + ex.Message);
                return false;
            }

            int applied = 0;
            int targetPos = 0;
            foreach (var entry in model.Items)
            {
                int idx = _allItems.FindIndex(x => string.Equals(x.Id, entry.Id, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0 && _allItems[idx].HasConfirmedState && !_allItems[idx].IsAlreadyUnlocked)
                {
                    var item = _allItems[idx];
                    if (idx != targetPos && targetPos < _allItems.Count)
                    {
                        _allItems.RemoveAt(idx);
                        _allItems.Insert(targetPos, item);
                    }
                    targetPos++;
                    item.IsSelected = true;
                    item.DelaySeconds = Math.Max(0, entry.DelaySeconds);
                    item.ExactTimeInput = entry.ExactTimeInput ?? "";
                    applied++;
                }
            }

            SendAchievements();
            SendTimeline();
            if (showToast) SendToast("success", "Загружено достижений: " + applied);
            return applied > 0;
        }

        private async Task<bool> HandleRunSchedulerAsync()
        {
            if (_isRunning)
            {
                _runCts?.Cancel();
                return false;
            }

            var queue = _allItems.Where(x => x.IsSelected && x.HasConfirmedState && !x.IsAlreadyUnlocked).ToList();
            if (queue.Count == 0 || !CanWriteSteamStats())
            {
                SendToast("warn", "Отметьте закрытые достижения и убедитесь, что игра подключена.");
                return false;
            }

            _isRunning = true;
            _lastSchedulerSetFailures = 0;
            _lastSchedulerStoreFailures = 0;
            var runCts = CancellationTokenSource.CreateLinkedTokenSource(_gameToken);
            _runCts = runCts;
            var token = runCts.Token;

            SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED);
            SendProgress("run", true, 0, queue.Count);

            try
            {
                int done = 0;
                foreach (var a in queue)
                {
                    token.ThrowIfCancellationRequested();

                    DateTime deadlineUtc;
                    if (a.TargetExactTime.HasValue)
                    {
                        DateTime target = a.TargetExactTime.Value;
                        while (target <= DateTime.Now) target = target.AddDays(1);
                        deadlineUtc = target.ToUniversalTime();
                    }
                    else
                    {
                        int waitSeconds = Math.Max(0, a.DelaySeconds);
                        if (waitSeconds >= 300) waitSeconds += _rng.Next(-20, 21);
                        deadlineUtc = DateTime.UtcNow.AddSeconds(Math.Max(0, waitSeconds));
                    }

                    while (true)
                    {
                        token.ThrowIfCancellationRequested();
                        TimeSpan rem = deadlineUtc - DateTime.UtcNow;
                        if (rem <= TimeSpan.Zero) break;

                        a.StatusText = $"⏱ {rem:hh\\:mm\\:ss}";
                        a.StatusKind = "countdown";
                        _statusText = $"В работе: {a.Name} — через {rem:hh\\:mm\\:ss}";
                        SendRowStatus(a);
                        SendState();

                        int sleepMs = rem.TotalMilliseconds > 1000 ? 500 : Math.Max(50, (int)rem.TotalMilliseconds);
                        await Task.Delay(sleepMs, token);
                    }

                    await EnsureGameWriteAsync();
                    token.ThrowIfCancellationRequested();
                    bool setOk = _steamClient.SteamUserStats.SetAchievement(a.Id, true);
                    bool storeOk = setOk && _steamClient.SteamUserStats.StoreStats();
                    if (!setOk) _lastSchedulerSetFailures++;
                    if (setOk && !storeOk) _lastSchedulerStoreFailures++;
                    _steamClient.RunCallbacks(false);

                    if (setOk && storeOk)
                    {
                        a.IsAlreadyUnlocked = true;
                        a.IsSelected = false;
                        a.TargetExactTime = null;
                        a.QueueOrder = null;
                        a.StatusText = "Открыто";
                        a.StatusKind = "unlocked";
                    }
                    else
                    {
                        a.IsSelected = false;
                        a.StatusText = "Ошибка Steam";
                        a.StatusKind = "error";
                    }

                    SendRowStatus(a);
                    done++;
                    SendProgress("run", true, done, queue.Count);
                    SendState();
                }

                int succeeded = queue.Count(x => x.IsAlreadyUnlocked);
                if (succeeded > 0) UpdateLibraryAchievementSnapshot(_activeAppId);
                int errors = _lastSchedulerSetFailures + _lastSchedulerStoreFailures;
                _statusText = errors == 0 ? "Очередь выполнена." : "Очередь завершена с ошибками.";
                SendToast(errors == 0 ? "success" : "warn",
                    "Очередь: успешно " + succeeded + ", ошибок " + errors + ".");
                return _lastSchedulerSetFailures == 0 && _lastSchedulerStoreFailures == 0;
            }
            catch (OperationCanceledException)
            {
                _statusText = "Остановлено пользователем.";
                SendToast("warn", "Планировщик остановлен.");
                return false;
            }
            catch (Exception ex)
            {
                App.LogError("HandleRunSchedulerAsync", ex);
                SendToast("error", "Ошибка выполнения: " + ex.Message);
                return false;
            }
            finally
            {
                _isRunning = false;
                SetThreadExecutionState(ES_CONTINUOUS);
                SendProgress("run", false, 0, queue.Count);
                SendTimeline();
                SendState();
                if (ReferenceEquals(_runCts, runCts)) _runCts = null;
                runCts.Dispose();
            }
        }

        private async Task<bool> HandleLockSelected(HashSet<string> selection)
        {
            await EnsureGameWriteAsync();
            return LockSelected(selection);
        }

        private async Task<bool> RunVerifiedWriteAsync(Action action)
        {
            await EnsureGameWriteAsync();
            action();
            return true;
        }

        private bool LockSelected(HashSet<string> selection)
        {
            var selected = _allItems.Where(x => selection.Contains(x.Id) && x.HasConfirmedState && x.IsAlreadyUnlocked).ToList();
            if (selected.Count == 0)
            {
                SendToast("warn", "Отметьте открытые достижения.");
                return false;
            }

            if (!CanWriteSteamStats())
            {
                SendToast("error", "Нет подключения к игре.");
                return false;
            }

            var changed = new List<AchievementItem>();
            foreach (var a in selected)
            {
                if (_steamClient.SteamUserStats.SetAchievement(a.Id, false))
                    changed.Add(a);
            }

            bool stored = changed.Count > 0 && _steamClient.SteamUserStats.StoreStats();
            _steamClient.RunCallbacks(false);

            if (stored)
            {
                foreach (var a in changed)
                {
                    a.IsAlreadyUnlocked = false;
                    a.IsSelected = false;
                    a.TargetExactTime = null;
                    a.ExactTimeInput = "";
                    a.StatusText = "Закрыто";
                    a.StatusKind = "locked";
                }
            }
            else
            {
                foreach (var a in selected) { a.StatusText = "Ошибка Steam"; a.StatusKind = "error"; }
            }

            SendAchievements();
            SendTimeline();
            SendState();
            if (!stored)
            {
                SendToast("error", "Steam не сохранил закрытие достижений. Проверьте подключение и повторите позже.");
                return false;
            }
            UpdateLibraryAchievementSnapshot(_activeAppId);
            SendToast(changed.Count == selected.Count ? "success" : "warn", "Закрыто достижений: " + changed.Count + " из " + selected.Count);
            return true;
        }

        private Task<bool> HandleResetAllStats() => RunVerifiedWriteAsync(ResetAllStats);

        private bool ClearConfirmedAchievements()
        {
            if (!CanWriteSteamStats() || _allItems.Any(a => !a.HasConfirmedState)) return false;
            var unlocked = _allItems.Where(a => a.IsAlreadyUnlocked).ToList();
            if (unlocked.Count == 0) return true;
            foreach (var item in unlocked)
                if (!_steamClient.SteamUserStats.SetAchievement(item.Id, false))
                {
                    RefreshUnlockedStatesFromSteam();
                    SendAchievements();
                    return false;
                }
            return _steamClient.SteamUserStats.StoreStats();
        }

        private void ResetAllStats()
        {
            if (!CanWriteSteamStats())
            {
                SendToast("error", "Нет подключения к игре.");
                return;
            }

            if (!CreateBackupBeforeReset())
            {
                SendToast("error", "Не удалось создать обязательную резервную копию. Сброс отменён.");
                return;
            }
            if (!ClearConfirmedAchievements())
            {
                SendToast("error", "Steam отклонил сброс достижений.");
                return;
            }
            _steamClient.RunCallbacks(false);

            foreach (var a in _allItems)
            {
                a.IsAlreadyUnlocked = false;
                a.IsSelected = false;
                a.TargetExactTime = null;
                a.ExactTimeInput = "";
                a.QueueOrder = null;
                a.StatusText = "Закрыто";
                a.StatusKind = "locked";
            }

            SendAchievements();
            SendTimeline();
            SendState();
            UpdateLibraryAchievementSnapshot(_activeAppId);
            SendToast("success", AsfPageText("Достижения сброшены. План восстановления сохранён.", "Achievements cleared. Recovery plan saved."));
        }

        private bool CreateBackupBeforeReset()
        {
            if (_schemaMissing || _allItems.Count == 0)
            {
                App.LogError("CreateBackupBeforeReset", new InvalidOperationException("Achievement state is unavailable for a complete backup."));
                return false;
            }
            return CreateAchievementBackup(_activeAppId, _activeGameName, _allItems);
        }

        private bool CreateAchievementBackup(uint appId, string gameName, IEnumerable<AchievementItem> achievements)
        {
            if (achievements.Any(item => !item.HasConfirmedState)) return false;
            try
            {
                Directory.CreateDirectory(_backupDir);
                string file = Path.Combine(_backupDir, $"backup_{appId}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.json");
                var model = new PlanFileModel
                {
                    AppId = appId,
                    GameName = gameName,
                    Items = achievements.Where(x => x.IsAlreadyUnlocked)
                        .Select(x => new PlanEntryModel { Id = x.Id, DelaySeconds = 0 }).ToList()
                };
                File.WriteAllText(file, _json.Serialize(model), Utf8NoBom);
                if (!File.Exists(file) || new FileInfo(file).Length == 0) return false;
                var check = _json.Deserialize<PlanFileModel>(File.ReadAllText(file, Encoding.UTF8));
                return check != null && check.AppId == appId && check.Items != null && check.Items.Count == model.Items.Count
                    && check.Items.Select(x => x.Id).SequenceEqual(model.Items.Select(x => x.Id), StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                App.LogError("CreateAchievementBackup " + appId, ex);
                return false;
            }
        }

        private void HandleSelectLibraryGame(uint appId, bool selected)
        {
            if (_library.All(x => x.AppId != appId)) return;
            if (selected) _selectedLibraryGames.Add(appId);
            else _selectedLibraryGames.Remove(appId);
            SendLibrary();
        }

        private bool IsBulkQueueBusy()
        {
            return _bulkQueue.Status == "running" || _bulkQueue.Status == "pausing"
                || (_bulkQueue.Status == "paused" && _bulkQueue.Remaining > 0);
        }

        private void LoadBulkQueue()
        {
            if (_activeAppId > 0 || _bulkWorkerMode) return;
            _bulkQueue = new BulkQueueModel();
            _selectedLibraryGames.Clear();
            SaveBulkQueue();
        }

        private bool SaveBulkQueue()
        {
            bool saved = TryPersistBulkQueue();
            _bulkPersistenceFailed = !saved;
            if (!saved)
            {
                App.LogError("SaveBulkQueue", new IOException("Could not persist the bulk queue."));
                LogBulkActivity("ERROR", "Не удалось сохранить состояние очереди.");
            }
            return saved;
        }

        private bool TryPersistBulkQueue()
        {
            string tempPath = _bulkQueuePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(tempPath, _json.Serialize(_bulkQueue), Utf8NoBom);
                if (File.Exists(_bulkQueuePath)) File.Replace(tempPath, _bulkQueuePath, null);
                else File.Move(tempPath, _bulkQueuePath);
                return true;
            }
            catch (Exception ex)
            {
                App.LogError("TryPersistBulkQueue", ex);
                return false;
            }
            finally
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            }
        }

        private async Task HandleStartBulkQueueAsync(string operation)
        {
            if (!HasCurrentAccountData)
            {
                SendToast("warn", "Не удалось подтвердить текущий аккаунт Steam.");
                return;
            }
            if (!IsSteamClientRunning())
            {
                SendToast("error", "Для массовой обработки необходимо запустить клиент Steam.");
                return;
            }
            if (_bulkQueue.Status == "paused" && _bulkQueue.Operation == operation && _bulkQueue.Remaining > 0)
            {
                if (_activeAppId != 0 || _chainRunning || _isRunning || GetActiveChildGameProcesses().Any(child => !_gameTimeSessions.Values.Any(game => ReferenceEquals(game.WorkerProcess, child))))
                {
                    SendToast("warn", "Сначала остановите активную обработку и вернитесь в главное меню.");
                    return;
                }
                await HandleResumeBulkQueueAsync();
                return;
            }
            if (_bulkQueue.Status == "running" || _bulkQueue.Status == "pausing") return;
            if (_bulkQueue.Status == "paused" && _bulkQueue.Operation != operation)
            {
                SendToast("warn", "Сначала продолжите или остановите сохранённую очередь.");
                return;
            }
            if (_activeAppId != 0 || _chainRunning || _isRunning || GetActiveChildGameProcesses().Any(child => !_gameTimeSessions.Values.Any(game => ReferenceEquals(game.WorkerProcess, child))))
            {
                SendToast("warn", "Сначала остановите активную обработку и вернитесь в главное меню.");
                return;
            }
            if (operation != "unlock" && operation != "reset") return;

            var selected = _library.Where(x => _selectedLibraryGames.Contains(x.AppId)).OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();
            if (selected.Count == 0)
            {
                SendToast("warn", "Выберите игры для массовой обработки.");
                return;
            }

            if (!await PreparePlannerSteamAsync()) return;
            _bulkQueue = new BulkQueueModel
            {
                Operation = operation,
                Status = "running",
                CreatedAt = DateTime.Now,
                WorkerStatus = "starting",
                Games = selected.Select(g => new BulkGameResultModel { AppId = g.AppId, GameName = g.Name, Status = "pending" }).ToList()
            };
            _bulkPauseRequested = false;
            _bulkQueue.StopRequested = false;
            SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED);
            if (!SaveBulkQueue())
            {
                _bulkQueue.Status = "idle";
                _bulkQueue.WorkerStatus = "persistenceFailed";
                SetThreadExecutionState(ES_CONTINUOUS);
                SendBulkState();
                SendToast("error", "Не удалось сохранить очередь на диск. Обработка не запущена.");
                return;
            }
            SendBulkState();
            await RunBulkQueueAsync();
        }

        private async Task RunBulkQueueAsync()
        {
            if (_bulkRunnerActive) return;
            _bulkRunnerActive = true;
            bool interrupted = false;
            bool farmSwitchRequested = false;
            try
            {
                for (int i = 0; i < _bulkQueue.Games.Count; i++)
                {
                    if (IsAsfFarmSelectedForCurrentAccount()) { farmSwitchRequested = true; _bulkQueue.StopRequested = true; break; }
                    if (_bulkQueue.StopRequested) break;
                    await WaitForBulkResumeAsync();
                    if (_bulkQueue.StopRequested) break;

                var item = _bulkQueue.Games[i];
                if (item.Status != "pending") continue;
                _bulkQueue.CurrentIndex = i;
                item.Status = "running";
                _bulkQueue.WorkerStatus = "connecting";
                if (!SaveBulkQueue())
                {
                    item.Status = "pending";
                    _bulkQueue.Status = "paused";
                    _bulkQueue.WorkerStatus = "persistenceFailed";
                    SendBulkState();
                    break;
                }
                SendBulkState();
                LogBulkActivity("START", $"Operation={_bulkQueue.Operation}; AppID={item.AppId}; Game={item.GameName}");

                try
                {
                    item.Status = await ProcessBulkGameAsync(item, _bulkQueue.Operation);
                    item.FinishedAt = DateTime.Now;
                    UpdateLibraryBulkSnapshot(item);
                    LogBulkActivity(item.Status.ToUpperInvariant(), $"AppID={item.AppId}; Game={item.GameName}; {item.Reason}");
                }
                catch (Exception ex)
                {
                    item.Status = "error";
                    item.Reason = ex.Message;
                    item.FinishedAt = DateTime.Now;
                    App.LogError("ProcessBulkGame " + item.AppId, ex);
                    LogBulkActivity("ERROR", $"Bulk AppID={item.AppId}: {ex}");
                }
                finally
                {
                    SendState();
                    SendLibrary();
                }

                if (!SaveBulkQueue())
                {
                    _bulkQueue.Status = "paused";
                    _bulkQueue.WorkerStatus = "persistenceFailed";
                    SendToast("error", "Не удалось сохранить состояние очереди. Она приостановлена.");
                    SendBulkState();
                    break;
                }
                SendBulkState();
                if (IsAsfFarmSelectedForCurrentAccount()) { farmSwitchRequested = true; _bulkQueue.StopRequested = true; }
                if (_bulkPauseRequested)
                {
                    _bulkQueue.Status = "paused";
                    _bulkQueue.WorkerStatus = "pausedBetweenGames";
                    SaveBulkQueue();
                    SendBulkState();
                    await WaitForBulkResumeAsync();
                }
                    if (_bulkQueue.StopRequested) break;
                }
            }
            catch (Exception ex)
            {
                interrupted = true;
                App.LogError("RunBulkQueueAsync", ex);
                LogBulkActivity("ERROR", "RunBulkQueueAsync: " + ex);
                foreach (var active in _bulkQueue.Games.Where(x => x.Status == "running")) active.Status = "pending";
                _bulkQueue.Status = "paused";
                _bulkQueue.WorkerStatus = "paused";
                SendToast("error", "Ошибка массовой очереди: " + ex.Message);
            }

            if (_bulkQueue.StopRequested)
            {
                foreach (var pending in _bulkQueue.Games.Where(x => x.Status == "pending"))
                {
                    pending.Status = "skipped";
                    pending.Reason = farmSwitchRequested
                        ? "Пропущено при переключении с SAM на фарм ASF."
                        : "Остановлено пользователем до начала этой игры.";
                }
                _bulkQueue.Status = "stopped";
                _bulkQueue.WorkerStatus = "stopped";
            }
            else if (_bulkQueue.Remaining > 0)
            {
                interrupted = true;
                _bulkQueue.Status = "paused";
                _bulkQueue.WorkerStatus = _bulkPersistenceFailed ? "persistenceFailed" : "paused";
            }
            else
            {
                _bulkQueue.Status = "completed";
                _bulkQueue.WorkerStatus = "completed";
            }
            _bulkRunnerActive = false;
            _bulkQueue.CurrentIndex = -1;
            SaveBulkQueue();
            LogBulkActivity("QUEUE_FINISHED", $"Status={_bulkQueue.Status}; Total={_bulkQueue.Total}; Succeeded={_bulkQueue.Succeeded}; Skipped={_bulkQueue.Skipped}; Errors={_bulkQueue.Errors}; StatsUnavailable={_bulkQueue.StatsUnavailable}; SaveFailed={_bulkQueue.SaveFailed}");
            SetThreadExecutionState(ES_CONTINUOUS);
            SendBulkState();
            if (!interrupted && _bulkQueue.Status == "completed")
            {
                string summary = "Массовая обработка: успешно " + _bulkQueue.Succeeded + ", ошибок " + _bulkQueue.Errors + ".";
                SendToast(_bulkQueue.Errors == 0 ? "success" : "warn", summary);
            }
            else if (_bulkQueue.Status == "stopped")
                SendToast("info", farmSwitchRequested
                    ? "Очередь завершена после текущей игры для переключения на фарм ASF."
                    : "Очередь остановлена после завершения текущей игры.");
            if (_closeAfterBulkQueue)
            {
                _closeAfterBulkQueue = false;
                CloseWithoutPrompt();
            }
        }

        private async Task WaitForBulkResumeAsync()
        {
            while (_bulkPauseRequested && !_bulkQueue.StopRequested)
            {
                _bulkQueue.Status = "paused";
                _bulkQueue.WorkerStatus = "paused";
                SaveBulkQueue();
                SendBulkState();
                _bulkPauseTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                await _bulkPauseTcs.Task;
            }
        }

        private void HandlePauseBulkQueue()
        {
            if (_bulkQueue.Status != "running") return;
            _bulkPauseRequested = true;
            LogBulkActivity("PAUSE_REQUESTED", "Очередь будет приостановлена после текущей игры.");
            _bulkQueue.Status = "pausing";
            _bulkQueue.WorkerStatus = "finishingCurrentGame";
            SaveBulkQueue();
            SendBulkState();
        }

        private async Task HandleResumeBulkQueueAsync()
        {
            if (_bulkQueue.Status != "paused") return;
            if (!_bulkRunnerActive && !await PreparePlannerSteamAsync()) return;
            _bulkPauseRequested = false;
            _bulkQueue.Status = "running";
            _bulkQueue.WorkerStatus = "resuming";
            _bulkPauseTcs?.TrySetResult(true);
            LogBulkActivity("RESUME", "Продолжение массовой очереди.");
            if (!_bulkRunnerActive) _ = RunBulkQueueAsync();
            SaveBulkQueue();
            SendBulkState();
        }

        private void HandleStopBulkQueue()
        {
            if (_bulkQueue.Status != "running" && _bulkQueue.Status != "pausing" && _bulkQueue.Status != "paused") return;
            _bulkQueue.StopRequested = true;
            LogBulkActivity("STOP_REQUESTED", "Очередь остановится после текущего AppID.");
            _bulkPauseRequested = false;
            _bulkPauseTcs?.TrySetResult(true);
            if (!_bulkRunnerActive)
            {
                foreach (var pending in _bulkQueue.Games.Where(x => x.Status == "pending"))
                {
                    pending.Status = "skipped";
                    pending.Reason = "Остановлено пользователем до начала этой игры.";
                    pending.FinishedAt = DateTime.Now;
                }
                _bulkQueue.Status = "stopped";
                _bulkQueue.WorkerStatus = "stopped";
                _bulkQueue.CurrentIndex = -1;
                SaveBulkQueue();
                SendBulkState();
                return;
            }
            _bulkQueue.WorkerStatus = "stoppingAfterCurrentGame";
            SaveBulkQueue();
            SendBulkState();
        }

        private bool IsAsfFarmSelectedForCurrentAccount()
        {
            try
            {
                ulong account = _steamId > 0 ? _steamId : _startupSteamAccountId;
                return account > 0 && _asfIntegration.IsFarmModeSelected(account.ToString(CultureInfo.InvariantCulture));
            }
            catch { return false; }
        }

        private string AsfFarmSwitchSkippedReason => string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase)
            ? "Skipped to switch from SAM to ASF farming."
            : "Пропущено при переключении с SAM на фарм ASF.";

        private string AsfFarmSwitchStoppedReason => string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase)
            ? "Stopped after the current operation to switch to ASF farming."
            : "Завершено после текущей операции для переключения на фарм ASF.";

        private async Task<string> ProcessBulkGameAsync(BulkGameResultModel result, string operation)
        {
            if (!IsSteamClientRunning())
                throw new InvalidOperationException("Клиент Steam был закрыт до запуска окна достижений.");
            string exePath = Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrWhiteSpace(exePath) || !File.Exists(exePath))
                throw new InvalidOperationException("Не удалось определить путь к исполняемому файлу SAM.");

            string workerDir = Path.Combine(App.AppLocalDir, "bulk_workers");
            Directory.CreateDirectory(workerDir);
            string resultPath = Path.Combine(workerDir, "result_" + Guid.NewGuid().ToString("N") + ".json");
            string args = result.AppId.ToString(CultureInfo.InvariantCulture)
                + " --bulk-worker --bulk-operation " + operation
                + " --bulk-result " + QuoteProcessArgument(resultPath)
                + SteamAccountArgument()
                + (!string.IsNullOrWhiteSpace(_parentCloseEventName)
                    ? " --parent-close-event " + QuoteProcessArgument(_parentCloseEventName)
                    : "");
            var psi = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = args,
                WorkingDirectory = Path.GetDirectoryName(exePath),
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Minimized
            };

            _bulkQueue.WorkerStatus = "startingWorker";
            SendBulkState();

            try
            {
                using (var process = Process.Start(psi))
                {
                    if (process == null) throw new InvalidOperationException("Не удалось запустить окно SAM для AppID " + result.AppId + ".");
                    _bulkQueue.WorkerStatus = "workerRunning";
                    SendBulkState();
                    await Task.Run(delegate { process.WaitForExit(); });
                    result.FinishedAt = DateTime.Now;
                    if (!File.Exists(resultPath))
                    {
                        result.Status = "error";
                        result.Reason = "Окно SAM завершилось без итогового отчёта. Код процесса: " + process.ExitCode;
                    }
                    else
                    {
                        var workerResult = _json.Deserialize<BulkGameResultModel>(File.ReadAllText(resultPath, Encoding.UTF8));
                        if (workerResult == null || workerResult.AppId != result.AppId)
                        {
                            result.Status = "error";
                            result.Reason = "Окно SAM создало некорректный отчёт о работе.";
                        }
                        else
                        {
                            result.Status = workerResult.Status;
                        if (!string.IsNullOrWhiteSpace(workerResult.GameName)) result.GameName = workerResult.GameName;
                            result.Reason = workerResult.Reason;
                            result.FinishedAt = workerResult.FinishedAt ?? result.FinishedAt;
                            result.AchievementsUnlocked = workerResult.AchievementsUnlocked;
                            result.AchievementsTotal = workerResult.AchievementsTotal;
                        }
                    }
                }
            }
            finally
            {
                try { if (File.Exists(resultPath)) File.Delete(resultPath); } catch { }
            }
            return result.Status;
        }

        private void UpdateLibraryBulkSnapshot(BulkGameResultModel result)
        {
            if (!result.AchievementsTotal.HasValue || !result.AchievementsUnlocked.HasValue) return;
            var game = _library.FirstOrDefault(x => x.AppId == result.AppId);
            if (game == null) return;
            game.AchievementsTotal = result.AchievementsTotal;
            game.AchievementsUnlocked = result.AchievementsUnlocked;
            game.AchievementStatsReliable = true;
            game.AchievementStatsUpdatedAt = result.FinishedAt ?? DateTime.UtcNow;
            var snapshot = TryReadJson<List<LibraryGameEntry>>(_libraryCachePath)?.FirstOrDefault(x => x.AppId == result.AppId);
            if (snapshot != null && snapshot.AchievementsUnlocked == result.AchievementsUnlocked)
                game.AchievementStates = snapshot.AchievementStates;
            else game.AchievementStates = new Dictionary<string, bool>();
            SaveLibraryCache(result.AppId);
        }

        private static string QuoteProcessArgument(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\\\"") + "\"";
        }

        private string SteamAccountArgument()
        {
            ulong account = _steamId > 0 ? _steamId : _startupSteamAccountId;
            return account > 0 ? " --steam-account " + account.ToString(CultureInfo.InvariantCulture) : "";
        }

        private async Task HandleBulkWorkerAsync(bool opened = false)
        {
            var result = new BulkGameResultModel
            {
                AppId = _activeAppId,
                GameName = _activeGameName,
                Status = "error"
            };
            try
            {
                if (string.IsNullOrWhiteSpace(_bulkWorkerResultPath))
                    throw new InvalidOperationException("Не указан файл результата worker-процесса.");
                if (_bulkWorkerOperation != "unlock" && _bulkWorkerOperation != "reset")
                    throw new InvalidOperationException("Неизвестный тип массовой операции.");
                bool executed = opened && await RunGameOperationAsync(async () =>
                {
                    await EnsureGameWriteAsync();
                    if (_schemaMissing || _allItems.Count == 0 || _allItems.Any(a => !a.HasConfirmedState))
                    {
                        result.Status = "statsUnavailable";
                        result.Reason = "Не удалось подтвердить все достижения игры.";
                    }
                    else if (!CreateAchievementBackup(_activeAppId, _activeGameName, _allItems))
                    {
                        result.Status = "skipped";
                        result.Reason = "Не удалось создать JSON-бэкап; изменения не выполнялись.";
                    }
                    else if (_bulkWorkerOperation == "unlock")
                    {
                        var locked = _allItems.Where(x => x.HasConfirmedState && !x.IsAlreadyUnlocked).ToList();
                        if (locked.Count == 0)
                        {
                            result.Status = "done";
                            result.Reason = "Все достижения уже открыты; изменения не требовались.";
                        }
                        else
                        {
                            foreach (var achievement in locked)
                            {
                                achievement.IsSelected = true;
                                achievement.DelaySeconds = 0;
                                achievement.TargetExactTime = null;
                                achievement.ExactTimeInput = "";
                            }
                            SendAchievements();
                            bool completed = await HandleRunSchedulerAsync();
                            if (_lastSchedulerStoreFailures > 0)
                            {
                                result.Status = "saveFailed";
                                result.Reason = "Steamworks не принял сохранение изменений для части достижений.";
                            }
                            else if (!completed || _lastSchedulerSetFailures > 0 || locked.Any(x => !x.IsAlreadyUnlocked))
                            {
                                result.Status = "error";
                                result.Reason = $"Не удалось обработать {locked.Count(x => !x.IsAlreadyUnlocked)} достижений.";
                            }
                            else
                            {
                                result.Status = "done";
                                result.Reason = $"Успешно обработано достижений: {locked.Count}. Steamworks принял изменения к сохранению.";
                            }
                        }
                    }
                    else if (!ClearConfirmedAchievements())
                    {
                        result.Status = "saveFailed";
                        result.Reason = "Steamworks не принял сброс достижений.";
                    }
                    else
                    {
                        _steamClient.RunCallbacks(false);
                        foreach (var achievement in _allItems)
                        {
                            achievement.IsAlreadyUnlocked = false;
                            achievement.IsSelected = false;
                            achievement.TargetExactTime = null;
                            achievement.ExactTimeInput = "";
                            achievement.QueueOrder = null;
                            achievement.StatusText = "Закрыто";
                            achievement.StatusKind = "locked";
                        }
                        UpdateLibraryAchievementSnapshot(_activeAppId);
                        SendAchievements();
                        result.Status = "done";
                        result.Reason = "Steamworks принял сброс к сохранению.";
                    }
                    return true;
                });
                if (!executed)
                {
                    result.Status = "error";
                    result.Reason = "Сессия Steam или резервирование ASF недоступны.";
                }
            }
            catch (Exception ex)
            {
                result.Status = "error";
                result.Reason = ex.Message;
                App.LogError("HandleBulkWorkerAsync " + _activeAppId, ex);
            }
            finally
            {
                result.FinishedAt = DateTime.Now;
                if (_lastStatsReceived && !_schemaMissing)
                {
                    result.AchievementsTotal = _allItems.Count;
                    result.AchievementsUnlocked = _allItems.Count(x => x.IsAlreadyUnlocked);
                }
                try
                {
                    string resultDir = Path.GetDirectoryName(_bulkWorkerResultPath);
                    if (string.IsNullOrWhiteSpace(resultDir)) throw new InvalidOperationException("Некорректный путь отчёта worker-процесса.");
                    Directory.CreateDirectory(resultDir);
                    string tempPath = _bulkWorkerResultPath + ".tmp";
                    File.WriteAllText(tempPath, _json.Serialize(result), Utf8NoBom);
                    File.Move(tempPath, _bulkWorkerResultPath);
                }
                catch (Exception ex)
                {
                    App.LogError("Write bulk worker report", ex);
                    Environment.ExitCode = 2;
                }
                await Dispatcher.InvokeAsync(new Action(CloseWithoutPrompt), DispatcherPriority.Background).Task;
            }
        }

        private void HandleSaveBulkReport()
        {
            if (_bulkQueue == null || _bulkQueue.Total == 0) return;
            var dlg = new SaveFileDialog { Filter = "JSON Report (*.json)|*.json", FileName = "sam_bulk_report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json" };
            if (dlg.ShowDialog(this) != true) return;
            if (!TryWriteJson(dlg.FileName, _bulkQueue)) SendToast("error", "Не удалось сохранить отчёт JSON.");
            else SendToast("success", "Отчёт массовой обработки сохранён.");
        }

        private void HandleAddChainPlans()
        {
            var dlg = new OpenFileDialog { Filter = "JSON Plan (*.json)|*.json", Multiselect = true };
            if (dlg.ShowDialog(this) != true) return;

            var failures = new List<string>();
            foreach (var file in dlg.FileNames)
            {
                try
                {
                    var model = ReadPlan(file);
                    int count = model.Items != null ? model.Items.Count(x => x != null) : 0;
                    int plannedDelay = model.Items != null ? model.Items.Where(x => x != null).Sum(x => Math.Max(0, x.DelaySeconds)) : 0;
                    int estimate = checked(count * 30 + plannedDelay + 60);
                    _chain.Add(new ChainItemModel
                    {
                        FilePath = file,
                        AppId = model.AppId,
                        GameName = string.IsNullOrWhiteSpace(model.GameName) ? ("AppID " + model.AppId) : model.GameName,
                        Count = count,
                        Status = "pending",
                        Name = Path.GetFileNameWithoutExtension(file),
                        EstimatedSeconds = estimate
                    });
                }
                catch (Exception ex)
                {
                    failures.Add(Path.GetFileName(file) + " — " + ex.Message);
                    App.LogError("HandleAddChainPlans", ex);
                }
            }

            SendChain();
            SendState();
            if (failures.Count > 0)
                MessageBox.Show(this, string.Join(Environment.NewLine, failures), AsfPageText("Ошибки импорта", "Import errors"));
        }

        private void HandleMoveChainItem(int index, int dir)
        {
            if (_chainRunning || index < 0 || index >= _chain.Count) return;
            int target = index + dir;
            if (target < 0 || target >= _chain.Count) return;

            var tmp = _chain[index];
            _chain[index] = _chain[target];
            _chain[target] = tmp;
            SendChain();
        }

        private void HandleRemoveChainItem(int index)
        {
            if (_chainRunning || index < 0 || index >= _chain.Count) return;
            _chain.RemoveAt(index);
            SendChain();
            SendState();
        }

        private void LoadSchedulerData()
        {
            var schedules = TryReadJson<List<SchedulerScheduleModel>>(_schedulePath);
            if (schedules != null)
            {
                foreach (var schedule in schedules.Where(x => x != null && !string.IsNullOrWhiteSpace(x.Id)))
                {
                    if (schedule.Items == null) schedule.Items = new List<ChainItemModel>();
                    schedule.Items = schedule.Items.Where(x => x != null).ToList();
                    _schedules.Add(schedule);
                }
            }

            var history = TryReadJson<List<SchedulerHistoryModel>>(_historyPath);
            if (history != null)
                _history.AddRange(history.Where(x => x != null).Take(100));
        }

        private bool SaveSchedulerData()
        {
            if (!HasCurrentAccountData) return false;
            if (!TryWriteJson(_schedulePath, _schedules))
            {
                SendToast("error", AsfPageText("Не удалось сохранить расписание.", "Could not save schedule."));
                return false;
            }
            if (!TryWriteJson(_historyPath, _history.Take(100).ToList()))
                SendToast("warn", AsfPageText("История не сохранена.", "History could not be saved."));
            return true;
        }

        private void HandleSaveSchedule(string name, string mode)
        {
            name = string.IsNullOrWhiteSpace(name) ? "Расписание " + (_schedules.Count + 1) : name.Trim();
            if (_chain.Count == 0)
            {
                SendToast("warn", "Добавьте задачи в список расписания.");
                return;
            }

            var schedule = new SchedulerScheduleModel
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = name,
                Mode = mode == "advanced" ? "advanced" : "simple",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Items = _chain.Select(x => new ChainItemModel
                {
                    FilePath = x.FilePath,
                    AppId = x.AppId,
                    GameName = x.GameName,
                    Count = x.Count,
                    Status = "pending",
                    Name = x.Name,
                    EstimatedSeconds = x.EstimatedSeconds
                }).ToList()
            };

            _schedules.Insert(0, schedule);
            if (!SaveSchedulerData()) { _schedules.Remove(schedule); return; }
            _activeScheduleName = schedule.Name;
            SendChain();
            SendToast("success", "Расписание сохранено: " + name);
        }

        private void HandleLoadSchedule(string id)
        {
            if (_chainRunning) return;
            var schedule = _schedules.FirstOrDefault(x => x.Id == id);
            if (schedule == null)
            {
                SendToast("error", "Расписание не найдено.");
                return;
            }

            _chain.Clear();
            _activeScheduleName = schedule.Name;
            _chain.AddRange((schedule.Items ?? new List<ChainItemModel>()).Where(x => x != null).Select(x => new ChainItemModel
            {
                FilePath = x.FilePath,
                AppId = x.AppId,
                GameName = x.GameName,
                Count = x.Count,
                Status = "pending",
                Name = x.Name,
                EstimatedSeconds = x.EstimatedSeconds
            }));
            _chainActiveIndex = -1;
            SendChain();
            SendToast("success", "Расписание загружено: " + schedule.Name);
        }

        private void HandleDeleteSchedule(string id)
        {
            if (_chainRunning) return;
            var schedule = _schedules.FirstOrDefault(x => x.Id == id);
            if (schedule == null) return;
            int index = _schedules.IndexOf(schedule);
            _schedules.RemoveAt(index);
            if (!SaveSchedulerData()) { _schedules.Insert(index, schedule); return; }
            SendChain();
            SendToast("info", "Расписание удалено: " + schedule.Name);
        }

        private void HandlePauseChain(bool paused)
        {
            if (!_chainRunning) return;

            if (paused && !_chainPaused)
            {
                if (_chainPauseGate.Wait(0))
                {
                    _chainPaused = true;
                    SendChain();
                }
            }
            else if (!paused && _chainPaused)
            {
                _chainPaused = false;
                _chainPauseGate.Release();
                SendChain();
            }
        }

        private void TerminateActiveChainProcess()
        {
            var process = _activeChainProcess;
            if (process == null) return;

            try
            {
                if (!process.HasExited) process.Kill();
                process.WaitForExit();
            }
            catch (Exception ex)
            {
                App.LogError("TerminateActiveChainProcess", ex);
            }
        }

        private void AddChainHistoryEntry(ChainItemModel item, string status, string details)
        {
            _history.Insert(0, new SchedulerHistoryModel
            {
                ScheduleName = string.IsNullOrWhiteSpace(_activeScheduleName) ? "Цепочка планов" : _activeScheduleName,
                TaskName = string.IsNullOrWhiteSpace(item.Name) ? item.GameName : item.Name,
                FilePath = item.FilePath,
                AppId = item.AppId,
                Status = status,
                FinishedAt = DateTime.Now,
                Details = details ?? ""
            });

            while (_history.Count > 100) _history.RemoveAt(_history.Count - 1);
            SaveSchedulerData();
        }

        private void HandleRetryFailed()
        {
            var failed = _history.FirstOrDefault(x => x.Status == "error");
            if (failed == null)
            {
                SendToast("info", "Неудачных задач для повторения нет.");
                return;
            }

            if (string.IsNullOrWhiteSpace(failed.FilePath) || !File.Exists(failed.FilePath))
            {
                SendToast("error", "Файл задачи для повтора не найден.");
                return;
            }

            _chain.Clear();
            _chain.Add(new ChainItemModel
            {
                FilePath = failed.FilePath,
                AppId = failed.AppId,
                GameName = failed.TaskName,
                Name = failed.TaskName,
                Count = 1,
                EstimatedSeconds = 60,
                Status = "pending"
            });
            _activeScheduleName = failed.ScheduleName;
            SendChain();
            _ = HandleStartChainAsync();
        }

        private void HandleCreateSimpleSchedule(uint appId, string name, string delay)
        {
            if (appId == 0 || _activeAppId == 0 || appId != _activeAppId)
            {
                SendToast("warn", "Откройте игру, выберите её в быстром расписании и отметьте достижения.");
                return;
            }

            if (!TryParseDelaySeconds(delay, out int delaySeconds))
            {
                SendToast("warn", "Введите паузу в формате мм:сс или чч:мм:сс.");
                return;
            }

            var selected = _allItems.Where(x => x.IsSelected && x.HasConfirmedState && !x.IsAlreadyUnlocked).ToList();
            if (selected.Count == 0)
            {
                SendToast("warn", "В открытой игре отметьте галочками достижения.");
                return;
            }

            var model = new PlanFileModel
            {
                AppId = appId,
                GameName = _activeGameName,
                Items = selected.Select(x => new PlanEntryModel
                {
                    Id = x.Id,
                    DelaySeconds = delaySeconds,
                    ExactTimeInput = ""
                }).ToList()
            };

            string file = Path.Combine(_scheduleDir, "simple_" + appId + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json");
            if (!TryWriteJson(file, model))
            {
                SendToast("error", "Не удалось создать файл расписания.");
                return;
            }

            _chain.Add(new ChainItemModel
            {
                FilePath = file,
                AppId = appId,
                GameName = _activeGameName,
                Count = model.Items.Count,
                Status = "pending",
                Name = string.IsNullOrWhiteSpace(name) ? _activeGameName : name.Trim(),
                EstimatedSeconds = model.Items.Count * (30 + delaySeconds)
            });

            SendChain();
            SendToast("success", "Задача добавлена в расписание.");
        }

        private async Task<bool> PreparePlannerSteamAsync()
        {
            if (_plannerAdmission || _asfPageBusy || !HasCurrentAccountData) return false;
            _plannerAdmission = true;
            string account = _steamId.ToString(CultureInfo.InvariantCulture);
            var token = _steamAccountLifetime.Token;
            try
            {
                var workers = FindGameTimeWorkerProcesses(account);
                if (SteamSessionPolicy.Evaluate(_gameTimeSessionCts != null || workers.Count > 0
                    ? SteamActivityKind.GameTime : SteamActivityKind.None, SteamActivityKind.Scheduler) == SteamAdmission.ConfirmRelease)
                {
                    if (!ConfirmSteamSwitch()) return false;
                    token.ThrowIfCancellationRequested();
                    var owned = new HashSet<int>(_gameTimeSessions.Values.Where(item => item.WorkerProcess != null)
                        .Select(item => item.WorkerProcess.Id));
                    var release = _gameTimeSessionCts == null ? null : _gameTimeReleased?.Task;
                    if (release != null) RequestGameTimeWorkerExit(GameTimeEndReason.CoordinatorStopped);
                    var exits = await Task.WhenAll(workers.Where(item => !owned.Contains(item.Pid))
                        .Select(process => WaitForSteamGameProcessExitAsync(account, process, token, signalOnly: true)));
                    if (exits.Any(exited => !exited) || (release != null &&
                        (await Task.WhenAny(release, Task.Delay(20000, token)) != release || !await release)))
                        throw new SteamSessionReleaseException();
                }
                token.ThrowIfCancellationRequested();

                Task<ActivityResult> Check(bool approved) => _asfIntegration.RunCoordinatedSamAsync(account,
                    (_, ct) => { ct.ThrowIfCancellationRequested(); return Task.CompletedTask; }, approved, token);
                var result = await Check(false);
                if (result == ActivityResult.ConfirmationRequired)
                {
                    if (!ConfirmSteamSwitch()) return false;
                    token.ThrowIfCancellationRequested();
                    result = await Check(true);
                }
                token.ThrowIfCancellationRequested();
                if (result != ActivityResult.Completed)
                {
                    SendToast("warn", AsfGameError(result));
                    return false;
                }
                return account == AsfAccountKey && HasCurrentAccountData;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { return false; }
            catch (Exception ex)
            {
                App.LogError("PreparePlannerSteam", ex);
                if (!_isClosing) SendToast("error", AsfPageText("Не удалось подготовить Steam для планировщика.",
                    "Could not prepare Steam for the scheduler."));
                return false;
            }
            finally { _plannerAdmission = false; }
        }

        private async Task HandleStartChainAsync()
        {
            if (!HasCurrentAccountData)
            {
                SendToast("warn", "Не удалось подтвердить текущий аккаунт Steam.");
                return;
            }
            if (!IsSteamClientRunning())
            {
                SendToast("error", "Для запуска цепочки необходимо запустить клиент Steam.");
                return;
            }
            if (IsBulkQueueBusy())
            {
                SendToast("warn", "Остановите массовую обработку перед запуском цепочки.");
                return;
            }
            if (_chainRunning)
            {
                _chainCts?.Cancel();
                return;
            }

            if (_chain.Count == 0)
            {
                SendToast("warn", "Список цепочки пуст.");
                return;
            }

            if (!await PreparePlannerSteamAsync()) return;
            _chainRunning = true;
            _chainPaused = false;
            _chainFarmStopRequested = false;
            _chainSkipRequested = false;
            var chainCts = new CancellationTokenSource();
            _chainCts = chainCts;
            var token = chainCts.Token;
            int completed = 0;
            int failedCount = 0;
            bool farmSwitchRequested = false;
            SendProgress("chain", true, 0, _chain.Count);

            try
            {
                string exePath = Process.GetCurrentProcess().MainModule?.FileName;
                if (string.IsNullOrEmpty(exePath))
                    throw new InvalidOperationException("Не удалось определить путь к исполняемому файлу.");

                for (int i = 0; i < _chain.Count; i++)
                {
                    if (_chainFarmStopRequested || IsAsfFarmSelectedForCurrentAccount())
                    {
                        farmSwitchRequested = true;
                        foreach (var pending in _chain.Skip(i).Where(x => x.Status == "pending"))
                        {
                            pending.Status = "skipped";
                            AddChainHistoryEntry(pending, "skipped", "Остановлено для переключения на фарм ASF.");
                            completed++;
                        }
                        SendProgress("chain", true, completed, _chain.Count);
                        SendChain();
                        break;
                    }
                    token.ThrowIfCancellationRequested();
                    await _chainPauseGate.WaitAsync(token);
                    _chainPauseGate.Release();
                    token.ThrowIfCancellationRequested();
                    if (_chainFarmStopRequested || IsAsfFarmSelectedForCurrentAccount())
                    {
                        farmSwitchRequested = true;
                        foreach (var pending in _chain.Skip(i).Where(x => x.Status == "pending"))
                        {
                            pending.Status = "skipped";
                            AddChainHistoryEntry(pending, "skipped", "Остановлено для переключения на фарм ASF.");
                            completed++;
                        }
                        SendProgress("chain", true, completed, _chain.Count);
                        SendChain();
                        break;
                    }

                    var item = _chain[i];
                    _chainActiveIndex = i;
                    if (_chainSkipRequested)
                    {
                        _chainSkipRequested = false;
                        item.Status = "skipped";
                        AddChainHistoryEntry(item, "skipped", "Пропущено пользователем.");
                        completed++;
                        SendProgress("chain", true, completed, _chain.Count);
                        SendChain();
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(item.FilePath) || !File.Exists(item.FilePath))
                    {
                        item.Status = "error";
                        AddChainHistoryEntry(item, "error", "Файл плана не найден.");
                        failedCount++;
                        completed++;
                        SendProgress("chain", true, completed, _chain.Count);
                        SendChain();
                        continue;
                    }

                    item.Status = "running";
                    SendChain();
                    SendState();

                    try
                    {
                        if (!IsSteamClientRunning())
                            throw new InvalidOperationException("Клиент Steam закрыт. Запуск следующего окна отменён.");
                        string args = item.AppId > 0
                            ? item.AppId.ToString(CultureInfo.InvariantCulture) + " --worker " + QuoteProcessArgument(item.FilePath)
                            : "--worker " + QuoteProcessArgument(item.FilePath);
                        args += SteamAccountArgument();
                        var psi = new ProcessStartInfo
                        {
                            FileName = exePath,
                            Arguments = args,
                            UseShellExecute = false
                        };

                        using (var process = Process.Start(psi))
                        {
                            if (process == null)
                                throw new InvalidOperationException("Не удалось запустить задачу " + item.Name);

                            _activeChainProcess = process;
                            using (token.Register(TerminateActiveChainProcess))
                                await Task.Run(delegate { process.WaitForExit(); });

                            _activeChainProcess = null;
                            token.ThrowIfCancellationRequested();

                            if (IsAsfFarmSelectedForCurrentAccount())
                            {
                                farmSwitchRequested = true;
                                item.Status = "stopped";
                                AddChainHistoryEntry(item, "stopped", "Операция завершена при переключении на фарм ASF.");
                            }
                            else if (_chainSkipRequested)
                            {
                                _chainSkipRequested = false;
                                item.Status = "skipped";
                                AddChainHistoryEntry(item, "skipped", "Пропущено пользователем.");
                            }
                            else if (process.ExitCode != 0)
                            {
                                item.Status = "error";
                                failedCount++;
                                AddChainHistoryEntry(item, "error", "Процесс завершился с кодом " + process.ExitCode);
                            }
                            else
                            {
                                item.Status = "done";
                                AddChainHistoryEntry(item, "done", "AppID " + item.AppId);
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        _activeChainProcess = null;
                        App.LogError("HandleStartChainAsync task " + item.AppId, ex);
                        item.Status = "error";
                        failedCount++;
                        AddChainHistoryEntry(item, "error", ex.Message);
                    }

                    completed++;
                    SendProgress("chain", true, completed, _chain.Count);
                    SendChain();
                }

                if (failedCount > 0)
                    SendToast("warn", "Цепочка: успешно " + _chain.Count(x => x.Status == "done") +
                        ", ошибок " + failedCount + ". Можно повторить неудачную задачу.");
                else if (farmSwitchRequested)
                    SendToast("warn", "Цепочка завершена для переключения на фарм ASF.");
                else
                    SendToast("success", "Вся цепочка игр завершена.");
            }
            catch (OperationCanceledException)
            {
                if (_chainActiveIndex >= 0 && _chainActiveIndex < _chain.Count && _chain[_chainActiveIndex].Status == "running")
                {
                    _chain[_chainActiveIndex].Status = "stopped";
                    AddChainHistoryEntry(_chain[_chainActiveIndex], "stopped", "Остановлено пользователем.");
                }
                SendToast("warn", "Цепочка остановлена.");
            }
            catch (Exception ex)
            {
                App.LogError("HandleStartChainAsync", ex);
                if (_chainActiveIndex >= 0 && _chainActiveIndex < _chain.Count)
                {
                    var item = _chain[_chainActiveIndex];
                    item.Status = "error";
                    AddChainHistoryEntry(item, "error", ex.Message);
                }
                SendToast("error", "Ошибка цепочки: " + ex.Message);
            }
            finally
            {
                _activeChainProcess = null;
                _chainRunning = false;
                _chainPaused = false;
                _chainFarmStopRequested = false;
                if (_chainPauseGate.CurrentCount == 0) _chainPauseGate.Release();
                _chainActiveIndex = -1;
                SendProgress("chain", false, completed, _chain.Count);
                SendChain();
                SendState();
                if (ReferenceEquals(_chainCts, chainCts)) _chainCts = null;
                chainCts.Dispose();
            }
        }

        private static bool IsSteamClientRunning()
        {
            Process[] processes;
            try
            {
                processes = Process.GetProcessesByName("steam");
            }
            catch
            {
                return false;
            }

            bool running = false;
            foreach (Process process in processes)
            {
                using (process)
                {
                    try
                    {
                        if (!process.HasExited) running = true;
                    }
                    catch
                    {
                    }
                }
            }

            return running;
        }

        private void RefreshSteamAccountStatus()
        {
            if (!IsSteamClientRunning())
            {
                ClearDetectedSteamAccount("Steam не запущен");
                return;
            }

            if (_steamClient?.SteamUser != null)
            {
                try
                {
                    ulong steamId = _steamClient.SteamUser.GetSteamId();
                    if (steamId > 0)
                    {
                        SetSteamAccount(steamId);
                        return;
                    }
                }
                catch
                {
                }
            }

            ClearDetectedSteamAccount("Steam запущен, аккаунт не обнаружен");
        }

        private void ClearDetectedSteamAccount(string message)
        {
            bool hadAccount = _steamId != 0;
            if (hadAccount)
            {
                RequestGameTimeWorkerExit(GameTimeEndReason.SteamDisconnected);
                InvalidateSteamAccountWork();
                CancelSteamOperations();
                if (_bulkRunnerActive) HandleStopBulkQueue();
                _playtimeIndex.Clear();
            }
            _steamId = 0;
            _steamConnected = false;
            _persona = "Steam";
            _personaAvatar = "";
            _statusText = message;
            if (hadAccount && _isHubWindow) SendGameTimeState();
        }

        private void SetSteamAccount(ulong steamId)
        {
            bool changed = _steamId != steamId;
            if (changed)
            {
                if (_gameTimeSessions.Count != 0)
                    RequestGameTimeWorkerExit(steamId == 0 ? GameTimeEndReason.SteamDisconnected : GameTimeEndReason.AccountChanged);
                InvalidateSteamAccountWork();
                try { _steamProfileRequestCts?.Cancel(); } catch { }
                try { _librarySyncCts?.Cancel(); } catch { }
                try { _profileStatsCts?.Cancel(); } catch { }
                _persona = "Steam";
                _personaAvatar = "";
                _playtimeIndex.Clear();
                _gameTimeLibraryDirty = true;
                _profileStats = new SteamProfileStats();
                if (_isHubWindow && AccountWorkInProgress)
                {
                    CancelSteamOperations();
                    if (_bulkRunnerActive) HandleStopBulkQueue();
                }
            }
            _steamId = steamId;
            _steamConnected = true;
            RefreshAccountData();
            if (string.IsNullOrWhiteSpace(_persona) || _persona == "Steam")
                _persona = "Аккаунт Steam";
            _statusText = "Steam подключён • " + _steamId;
            if (changed && _isHubWindow) SendProfileStats();
            if (changed && _isHubWindow) { SendGameTimeState(); RefreshPreviousSteamProcesses(); }
            if (changed || (string.IsNullOrWhiteSpace(_personaAvatar) && DateTime.UtcNow >= _nextProfileHeaderRetryUtc))
                _ = LoadSteamProfileHeaderAsync(_steamId);
        }

        private void ActivateAccountData(ulong account)
        {
            if (_dataAccount == account) return;
            _libraryPartial = false;
            _dataAccount = account;
            _gameTimeLibraryDirty = true;
            _playtimeIndex.Clear();
            _library.Clear();
            _chain.Clear();
            _schedules.Clear();
            _history.Clear();
            _selectedLibraryGames.Clear();
            _bulkQueue = new BulkQueueModel();
            _profileInput = "";
            _profileStats = new SteamProfileStats();
            if (account == 0) return;
            Directory.CreateDirectory(AccountDataRoot);
            Directory.CreateDirectory(_backupDir);
            Directory.CreateDirectory(_scheduleDir);
            _profileInput = TryReadJson<string>(Path.Combine(AccountDataRoot, "profile_input.json")) ??
                (_settings.SteamProfileInput ?? _settings.SteamProfile ?? "");
            _profileStats.ProfileInput = _profileInput;
            LoadLibraryCache();
            LoadSchedulerData();
            LoadBulkQueue();
        }

        private void RefreshAccountData()
        {
            if (_isHubWindow && !AccountWorkInProgress && _dataAccount != _steamId)
            {
                ActivateAccountData(_steamId);
                SendState();
                SendLibrary();
                SendChain();
                SendBulkState();
            }
        }


        private async Task LoadSteamProfileHeaderAsync(ulong steamId)
        {
            if (steamId == 0 || _profileHeaderSteamIdLoading == steamId) return;
            _profileHeaderSteamIdLoading = steamId;
            _nextProfileHeaderRetryUtc = DateTime.UtcNow.AddSeconds(30);
            var requestCts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            _steamProfileRequestCts = requestCts;
            try
            {
                using (var response = await _http.GetAsync($"https://steamcommunity.com/profiles/{steamId}?l=english", HttpCompletionOption.ResponseContentRead, requestCts.Token))
                {
                    response.EnsureSuccessStatusCode();
                    string html = await response.Content.ReadAsStringAsync();
                    if (_isClosing || _steamId != steamId || requestCts.IsCancellationRequested) return;

                    var titleMatch = Regex.Match(html, @"<meta\s+property=['""]og:title['""]\s+content=['""]([^'""]+)", RegexOptions.IgnoreCase);
                    var imageMatch = Regex.Match(html, @"<meta\s+property=['""]og:image['""]\s+content=['""]([^'""]+)", RegexOptions.IgnoreCase);
                    string persona = titleMatch.Success ? WebUtility.HtmlDecode(titleMatch.Groups[1].Value).Trim() : "Аккаунт Steam";
                    persona = Regex.Replace(persona, @"^Steam Community\s*::\s*", "", RegexOptions.IgnoreCase).Trim();
                    string avatar = imageMatch.Success ? WebUtility.HtmlDecode(imageMatch.Groups[1].Value).Trim() : "";

                    if (!_isClosing && Dispatcher != null)
                    {
                        await Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (_isClosing || _steamId != steamId || requestCts.IsCancellationRequested) return;
                            if (!string.IsNullOrWhiteSpace(persona)) _persona = persona;
                            if (!string.IsNullOrWhiteSpace(avatar)) _personaAvatar = avatar;
                            SendState();
                        }));
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { App.LogError("LoadSteamProfileHeaderAsync", ex); }
            finally
            {
                if (_profileHeaderSteamIdLoading == steamId) _profileHeaderSteamIdLoading = 0;
                if (ReferenceEquals(_steamProfileRequestCts, requestCts)) _steamProfileRequestCts = null;
                requestCts.Dispose();
            }
        }

        private void StartSteamMonitor()
        {
            if (_steamMonitorTask != null) return;
            _steamMonitorTask = MonitorSteamProcessAsync(_steamMonitorCts.Token);
        }

        private async Task MonitorSteamProcessAsync(CancellationToken token)
        {
            bool firstCheck = true;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    using (var checkCts = CancellationTokenSource.CreateLinkedTokenSource(token))
                    {
                        checkCts.CancelAfter(TimeSpan.FromSeconds(4));
                        Task<bool> checkTask = Task.Run(() => IsSteamClientRunning(), checkCts.Token);
                        Task timeoutTask = Task.Delay(TimeSpan.FromSeconds(4), token);
                        if (await Task.WhenAny(checkTask, timeoutTask) == checkTask)
                        {
                            bool running = await checkTask;
                            int previous = Interlocked.Exchange(ref _steamProcessState, running ? 1 : 0);
                            if (firstCheck || previous != (running ? 1 : 0) || (running && _isHubWindow))
                            {
                                if (previous == 1 && !running) CancelSteamOperations();
                                await Dispatcher.InvokeAsync(() => HandleSteamProcessTransition(running), DispatcherPriority.Background).Task;
                            }
                        }
                        else
                        {
                            checkCts.Cancel();
                            _ = checkTask.ContinueWith(t => { var ignored = t.Exception; }, CancellationToken.None,
                                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
                        }
                    }
                    firstCheck = false;
                    await Task.Delay(TimeSpan.FromSeconds(20), token);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested) App.LogError("MonitorSteamProcessAsync", ex);
            }
            finally
            {
                if (token.IsCancellationRequested)
                    try { _steamMonitorCts.Dispose(); } catch { }
            }
        }

        private void InvalidateSteamAccountWork()
        {
            var previous = _steamAccountLifetime;
            _steamAccountLifetime = new CancellationTokenSource();
            previous.Cancel();
            previous.Dispose();
            _gameExitConsent = null;
            _asfPageRevision++;
            _activityView = null;
            _gameTimeError = null;
            _gameTimeFinishedElapsedMs = 0;
            _gameTimePreferences = null;
            _previousSteamProcesses.Clear();
            _steamSwitchWait?.Cancel();
        }

        private void CancelSteamOperations()
        {
            try { _steamProfileRequestCts?.Cancel(); } catch { }
            try { _profileStatsCts?.Cancel(); } catch { }
            try { _rarityRequestCts?.Cancel(); } catch { }
            try { _librarySyncCts?.Cancel(); } catch { }
            try { _statsTcs?.TrySetCanceled(); } catch { }
            try { _runCts?.Cancel(); } catch { }
            try { _chainCts?.Cancel(); } catch { }
        }

        private void HandleSteamProcessTransition(bool running)
        {
            if (_isClosing) return;
            if (running)
            {
                _steamOfflineStateSent = false;
                if (_isHubWindow && _activeAppId == 0) EnsureLibrarySession();
                else RefreshSteamAccountStatus();
            }
            else
            {
                RequestGameTimeWorkerExit(GameTimeEndReason.SteamDisconnected);
                InvalidateSteamAccountWork();
                _steamCallbackTimer.Stop();
                DisposeSteamClient();
                _steamId = 0;
                _steamConnected = false;
                _persona = "Steam";
                _personaAvatar = "";
                _statusText = "Steam не запущен";
                if (_bulkRunnerActive) HandleStopBulkQueue();
            }
            RefreshAccountData();
            if (running) TryInitialLibrarySync();
            else _initialLibraryAccount = 0;
            if (running || !_steamOfflineStateSent)
            {
                SendState();
                SendGameTimeState();
                if (!running) _steamOfflineStateSent = true;
            }
        }

        private void HandleSteamCallbackFailure(Exception ex)
        {
            RequestGameTimeWorkerExit(GameTimeEndReason.SteamDisconnected);
            InvalidateSteamAccountWork();
            _steamCallbackTimer.Stop();
            if (_isClosing) return;
            CancelSteamOperations();
            DisposeSteamClient();
            _steamId = 0;
            _steamConnected = false;
            _persona = "Steam";
            _personaAvatar = "";
            _statusText = IsSteamClientRunning() ? "Steam запущен, подключение недоступно" : "Steam не запущен";
            if (_bulkRunnerActive) HandleStopBulkQueue();
            App.LogError("Steam callbacks disconnected", ex);
            if (!_steamOfflineStateSent)
            {
                SendState();
                SendGameTimeState();
                _steamOfflineStateSent = true;
            }
        }

        private void InitializeSteamLibrarySession(bool identityOnly = false)
        {
            if (_gameScope || (!identityOnly && !_isHubWindow)) return;
            Client client = null;
            try
            {
                DisposeSteamClient();
                Environment.SetEnvironmentVariable("SteamAppId", null, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("SteamGameId", null, EnvironmentVariableTarget.Process);

                client = new Client();
                client.Initialize(0);
                _steamClient = client;
                client = null;
                RefreshSteamAccountStatus();
            }
            catch (Exception ex)
            {
                try { client?.Dispose(); } catch { }
                App.LogError("InitializeSteamLibrarySession", ex);
                RefreshSteamAccountStatus();
            }
            finally
            {
                if (_steamClient != null) _steamCallbackTimer.Start();
                else _steamCallbackTimer.Stop();
            }
        }

        private void EnsureLibrarySession()
        {
            if (!_isHubWindow || _isClosing) return;
            if (_steamClient?.SteamApps008 != null)
            {
                RefreshSteamAccountStatus();
                if (_steamId != 0 || _librarySyncCts != null) return;
            }
            if (IsSteamClientRunning()) InitializeSteamLibrarySession();
            else RefreshSteamAccountStatus();
        }

        private bool _libraryPartial;

        private void TryInitialLibrarySync()
        {
            if (!_isHubWindow || !_webReady || _isClosing || !HasCurrentAccountData || AccountWorkInProgress ||
                _syncGate.CurrentCount == 0 || (!_libraryPartial && _library.Any(g => g.IsOwned))) return;
            if (_initialLibraryAccount != _dataAccount)
            {
                _initialLibraryAccount = _dataAccount;
                _initialLibraryAttempts = 0;
            }
            if (_initialLibraryAttempts < 2)
            {
                _initialLibraryAttempts++;
                _ = SyncLibraryAsync();
            }
        }

        private void InitializeSteamForGame(uint appId)
        {
            if (!_gameScope || _gameToken.IsCancellationRequested || _steamClient != null ||
                appId == 0 || appId != _activeAppId)
                throw new InvalidOperationException("No active game scope.");
            if (!IsSteamClientRunning()) throw new InvalidOperationException("Клиент Steam не запущен.");

            string id = appId.ToString(CultureInfo.InvariantCulture);
            Environment.SetEnvironmentVariable("SteamAppId", id, EnvironmentVariableTarget.Process);
            Environment.SetEnvironmentVariable("SteamGameId", id, EnvironmentVariableTarget.Process);

            Client client = null;
            try
            {
                client = new Client();
                try { client.Initialize(appId); }
                finally { RegisterSteamGameProcess(); }
                _steamClient = client;
                client = null;
                RefreshSteamAccountStatus();
                RegisterSteamGameProcess();
                if (_trackedGameIdentity != null && _steamId == _trackedGameIdentity.Account)
                {
                    try { _steamProcessJournal.Record(_trackedGameIdentity); }
                    catch (Exception ex) { App.LogError("SteamProcessJournalRecord", ex); }
                }

                _statsTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                _statsCallback = _steamClient.CreateAndRegisterCallback<UserStatsReceived>();
                _statsCallback.OnRun += OnUserStatsReceived;
            }
            catch
            {
                try { client?.Dispose(); } catch { }
                DisposeSteamClient();
                throw;
            }
            finally
            {
                if (_steamClient != null) _steamCallbackTimer.Start();
                else _steamCallbackTimer.Stop();
            }
        }

        private void DisposeSteamClient()
        {
            _steamCallbackTimer?.Stop();
            try { if (_statsCallback != null) _statsCallback.OnRun -= OnUserStatsReceived; } catch { }
            try
            {
                _steamClient?.Dispose();
            }
            catch { if (_gameScope) _gameDisposalFailed = true; }
            finally
            {
                _steamClient = null;
                _statsCallback = null;
                _statsTcs = null;
                _reservedSteamAccount = null;
            }
        }

        private void OnUserStatsReceived(SAM.API.Types.UserStatsReceived param)
        {
            bool gameMatches = param.GameId == _activeAppId;
            bool accountMatches = param.SteamIdUser == _steamId;
            App.LogSteamDiagnostic(_activeAppId, $"user-stats-callback callbackAppId={param.GameId} gameMatches={gameMatches} accountMatches={accountMatches} result={param.Result} inGameScope={_gameScope}");
            if (!gameMatches || !accountMatches) return;

            _statsCallbackResult = param.Result;
            if (_gameScope && param.Result == 1 && _schemaMissing)
            {
                try
                {
                    LoadAchievementsFromSchema((uint)param.GameId);
                    _showSchemaMissingWarning = _schemaMissing;
                    App.LogSteamDiagnostic(_activeAppId, "schema-after-callback exists=" +
                        (!string.IsNullOrEmpty(_schemaPath) && File.Exists(_schemaPath)) +
                        " missing=" + _schemaMissing + " achievementCount=" + _allItems.Count);
                }
                catch (Exception ex)
                {
                    App.LogError("SteamSchemaCallback", ex);
                    App.LogSteamDiagnostic(_activeAppId, "schema-callback-failed type=" + ex.GetType().Name);
                }
            }

            try { _statsTcs?.TrySetResult(param.Result == 1); } catch { }

            if (_isClosing || _gameScope) return;
            try
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (_isClosing || _activeAppId != param.GameId) return;
                    RefreshUnlockedStatesFromSteam();
                    if (param.Result == 1) UpdateLibraryAchievementSnapshot((uint)param.GameId);
                    SendAchievements();
                    SendTimeline();
                    SendState();
                }));
            }
            catch { }
        }

        private void RefreshUnlockedStatesFromSteam()
        {
            if (_steamClient?.SteamUserStats == null) return;

            foreach (var a in _allItems)
            {
                bool achieved = false;
                a.HasConfirmedState = false;
                a.IsAlreadyUnlocked = false;
                a.StatusKind = "unknown";
                a.StatusText = "Состояние недоступно";
                if (_steamClient.SteamUserStats.GetAchievement(a.Id, out achieved))
                {
                    a.HasConfirmedState = true;
                    a.IsAlreadyUnlocked = achieved;
                    if (achieved)
                    {
                        a.IsSelected = false;
                        a.QueueOrder = null;
                        a.StatusText = "Открыто";
                        a.StatusKind = "unlocked";
                    }
                    else if (!a.IsSelected && !string.Equals(a.StatusKind, "error", StringComparison.OrdinalIgnoreCase))
                    {
                        a.StatusText = "Закрыто";
                        a.StatusKind = "locked";
                    }
                }
            }
        }

        private bool _asfPageBusy;
        private bool _asfSnapshotPending;
        private bool _asfSnapshotRefreshRequested;
        private long _asfPageRevision;
        private AsfIntegration.ActivityView _activityView;
        private CancellationTokenSource _steamSwitchWait;
        private bool _canCancelSteamSwitch;
        private sealed class GameExitConsent
        {
            public string Ticket, Account, Action;
            public object Playtime, Chain, Bulk;
            public HashSet<(int Pid, long Started)> Processes;
        }
        private GameExitConsent _gameExitConsent;
        private static EventWaitHandle _gameProcessTracked;
        private DispatcherTimer _gameProcessExitMonitor;

        private HashSet<(int Pid, long Started)> FindSteamGameProcesses(string account)
        {
            var result = new HashSet<(int Pid, long Started)>();
            using (var self = Process.GetCurrentProcess())
            {
                string executable = self.MainModule.FileName;
                foreach (var candidate in Process.GetProcessesByName(self.ProcessName))
                using (candidate)
                {
                    if (candidate.Id == self.Id) continue;
                    try
                    {
                        if (candidate.HasExited || !string.Equals(candidate.MainModule?.FileName, executable,
                            StringComparison.OrdinalIgnoreCase)) continue;
                        long start = candidate.StartTime.ToUniversalTime().Ticks;
                        var identity = (candidate.Id, start);
                        bool ownedChild = _childGameProcessAccounts.TryGetValue(identity, out string childAccount) &&
                            string.Equals(childAccount, account, StringComparison.Ordinal);
                        if (ownedChild || Sam.SteamActivity.SteamActivitySwitchSignal.HasGameProcess(account, candidate.Id, start))
                            result.Add((candidate.Id, start));
                    }
                    catch (InvalidOperationException) { }
                    catch (System.ComponentModel.Win32Exception) { }
                }
            }
            return result;
        }

        private HashSet<(int Pid, long Started)> FindGameTimeWorkerProcesses(string account)
        {
            var result = new HashSet<(int Pid, long Started)>();
            using (var self = Process.GetCurrentProcess())
            {
                string executable = self.MainModule.FileName;
                foreach (var candidate in Process.GetProcessesByName("SAM.GameTime.Worker").Concat(Process.GetProcessesByName(self.ProcessName)))
                using (candidate)
                {
                    if (candidate.Id == self.Id) continue;
                    try
                    {
                        if (candidate.HasExited) continue;
                        string path = candidate.MainModule?.FileName;
                        if (!string.Equals(path, GameTimeWorkerPath, StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(path, executable, StringComparison.OrdinalIgnoreCase)) continue;
                        long started = candidate.StartTime.ToUniversalTime().Ticks;
                        if (Sam.SteamActivity.SteamActivitySwitchSignal.HasGameTimeProcess(account, candidate.Id, started))
                            result.Add((candidate.Id, started));
                    }
                    catch (InvalidOperationException) { }
                    catch (System.ComponentModel.Win32Exception) { }
                }
            }
            return result;
        }

        private async Task<bool> WaitForSteamGameProcessExitAsync(string account,
            (int Pid, long Started) identity, CancellationToken token, bool signalOnly = false)
        {
            token.ThrowIfCancellationRequested();
            Process process;
            try { process = Process.GetProcessById(identity.Pid); }
            catch (ArgumentException) { return true; }
            using (process)
            {
                try
                {
                    if (process.HasExited || process.StartTime.ToUniversalTime().Ticks != identity.Started) return true;
                    bool signaled = Sam.SteamActivity.SteamActivitySwitchSignal.RequestGameProcessExit(
                        account, identity.Pid, identity.Started);
                    if (!signaled && !signalOnly) process.CloseMainWindow();
                    bool exited = await Task.Run(() => process.WaitForExit(10000), token).ConfigureAwait(false);
                    token.ThrowIfCancellationRequested();
                    return exited;
                }
                catch (InvalidOperationException) { return false; }
                catch (System.ComponentModel.Win32Exception) { return false; }
            }
        }

        private void RegisterSteamGameProcess()
        {
            // Interactive achievement windows are separate processes. Once Steam tracks this PID,
            // releasing the pipe alone does not remove its game status.
            if (_gameProcessTracked != null || _isHubWindow) return;
            ulong account = ReadGameAccount();
            if (account == 0) return;
            using (var self = Process.GetCurrentProcess())
            {
                _gameProcessTracked = Sam.SteamActivity.SteamActivitySwitchSignal.TrackGameProcess(
                    account.ToString(CultureInfo.InvariantCulture), self.Id, self.StartTime.ToUniversalTime().Ticks);
                _trackedGameIdentity = new SteamProcessIdentity
                {
                    Account = account, Pid = self.Id, StartedTicks = self.StartTime.ToUniversalTime().Ticks,
                    Kind = _bulkWorkerMode || !string.IsNullOrEmpty(_workerPlanPath)
                        ? SteamActivityKind.Scheduler : SteamActivityKind.Achievements
                };
            }
            _gameProcessExitMonitor = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _gameProcessExitMonitor.Tick += async (sender, args) =>
            {
                if (_isClosing || !_gameProcessTracked.WaitOne(0)) return;
                _gameProcessExitMonitor.Stop();
                _drainingAsf = true;
                _runCts?.Cancel();
                var pending = _asfOperation;
                if (pending != null)
                {
                    try { await pending; }
                    catch (Exception ex) { System.Diagnostics.Debug.WriteLine("SAM game process exit: " + ex.GetType().Name); }
                }
                if (!_isClosing) CloseWithoutPrompt();
            };
            _gameProcessExitMonitor.Start();
        }

        private void TryRemoveSteamProcessRecord(SteamProcessIdentity entry)
        {
            try { _steamProcessJournal.Remove(entry); }
            catch (Exception ex) { App.LogError("SteamProcessJournalRemove", ex); }
        }

        private bool IsTrustedSteamProcessImage(SteamActivityKind kind, string path)
        {
            string expected = kind == SteamActivityKind.GameTime ? GameTimeWorkerPath :
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SMH.exe");
            return string.Equals(path, expected, StringComparison.OrdinalIgnoreCase);
        }

        private async void RefreshPreviousSteamProcesses()
        {
            if (!_isHubWindow || !_webReady || _isClosing) return;
            ulong account = _steamId;
            var token = _steamAccountLifetime.Token;
            try
            {
                string key = account.ToString(CultureInfo.InvariantCulture);
                bool needsAsfReview = await _asfIntegration.HasInterruptedTransitionAsync(key, token);
                if (_isClosing || token.IsCancellationRequested || account != _steamId) return;
                var owned = new HashSet<int>(_childGameProcessAccounts.Keys.Select(x => x.Item1));
                _previousSteamProcesses = account == 0 ? new List<SteamProcessIdentity>() :
                    _steamProcessJournal.Recover(account, IsTrustedSteamProcessImage)
                        .Where(entry => !owned.Contains(entry.Pid)).ToList();
                PostJson(new { type = "steamRecovery", account = key, needsAsfReview,
                    processes = _previousSteamProcesses.Select(entry => entry.Kind.ToString()).ToArray() });
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex) { App.LogError("SteamProcessRecovery", ex); }
        }

        private async Task StopPreviousSteamProcessesAsync(string key)
        {
            if (_steamRecoveryBusy || !_steamConnected || key != _steamId.ToString(CultureInfo.InvariantCulture)) return;
            var approved = _previousSteamProcesses.ToArray();
            var token = _steamAccountLifetime.Token;
            if (approved.Length == 0) return;
            _steamRecoveryBusy = true;
            try
            {
                if (!ConfirmSteamSwitch() || token.IsCancellationRequested) return;
                foreach (var entry in approved)
                {
                    if (token.IsCancellationRequested || entry.Account != _steamId) return;
                    if (!SteamProcessJournal.IsLive(entry, IsTrustedSteamProcessImage)) continue;
                    if (await WaitForSteamGameProcessExitAsync(key, (entry.Pid, entry.StartedTicks), token, signalOnly: true))
                        TryRemoveSteamProcessRecord(entry);
                    else
                        SendToast("warn", AsfPageText("Не удалось подтвердить остановку процесса SAM.", "Could not confirm that the SAM process stopped."));
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            finally { _steamRecoveryBusy = false; RefreshPreviousSteamProcesses(); }
        }


        private static bool? ReadWindowsInternetStatus()
        {
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable()) return false;
            object manager = null;
            try
            {
                var type = Type.GetTypeFromCLSID(new Guid("DCB00C01-570F-4A9B-8D69-199FDBA5723B"));
                manager = Activator.CreateInstance(type);
                return type.InvokeMember("IsConnectedToInternet", System.Reflection.BindingFlags.GetProperty,
                    null, manager, null) as bool?;
            }
            catch (Exception ex) when (ex is COMException || ex is System.Reflection.TargetInvocationException ||
                ex is MissingMemberException || ex is InvalidCastException) { return null; }
            finally { if (manager != null && Marshal.IsComObject(manager)) Marshal.ReleaseComObject(manager); }
        }

        private void PostActivity(AsfIntegration.ActivityView activity)
        {
            PostJson(new { type = "steamActivity", activity, canCancel = _isHubWindow
                ? activity.FarmWaitSince.HasValue && !_asfPageBusy
                : activity.Kind == "toSam" && _canCancelSteamSwitch });
        }

        private int? GetConfirmedSteamPlaytimeMinutes(uint appId)
        {
            if (_dataAccount != _steamId || _steamId == 0) return null;
            return _playtimeIndex.TryGetValue(appId, out var minutes) ? minutes : null;
        }

        private object GameTimeSessionSnapshot(GameTimeSessionModel item) => new
        {
            appId = item.AppId,
            name = item.Name,
            elapsedMs = item.StoppedElapsedMs ?? item.Clock?.Elapsed.TotalMilliseconds ?? 0,
            durationSeconds = item.DurationSeconds,
            targetHours = item.TargetHours,
            goalBaseSeconds = item.GoalBaseSeconds,
            goalAnchorSeconds = item.GoalAnchorSeconds,
            editing = item.Editing,
            confirmedMinutesAtStart = item.ConfirmedMinutesAtStart,
            status = item.Status.ToString()
        };

        private void SendGameTimeState(bool sync = false)
        {
            if (!GameTimeEnabled || !_isHubWindow || !_webReady || _isClosing) return;
            string account = _steamId.ToString(CultureInfo.InvariantCulture);
            bool accountChanged = _gameTimeSnapshotAccount != account;
            bool available = HasCurrentAccountData;
            bool availabilityChanged = available != _gameTimeLibraryAvailable;
            if (accountChanged || _gameTimeLibraryDirty || available != _gameTimeLibraryAvailable)
            {
                var games = (available ? _library : Enumerable.Empty<LibraryGameEntry>())
                    .Where(game => game.IsOwned)
                    .Select(game => new
                    {
                        appId = game.AppId,
                        name = string.IsNullOrWhiteSpace(game.Name) ? "AppID " + game.AppId : game.Name,
                        playtimeMinutes = GetConfirmedSteamPlaytimeMinutes(game.AppId),
                        lastLibraryMinutes = game.PlaytimeMinutes
                    }).ToList();
                PostJson(new { type = "gameTimeLibrary", account, games });
                _gameTimeLibraryDirty = false;
                _gameTimeLibraryAvailable = available;
                _gameTimeSnapshotAccount = account;
                if (accountChanged || availabilityChanged) SendGameTimePreferences();
            }

            var sessions = _gameTimeSessions.Values.Where(item => item.Account == _steamId).ToArray();
            var sessionIds = new HashSet<uint>(sessions.Select(item => item.AppId));
            var removed = _gameTimeSentSessions.Keys.Where(id => !sessionIds.Contains(id)).ToArray();
            var changed = sessions.Where(item => !_gameTimeSentSessions.TryGetValue(item.AppId, out var previous) ||
                previous.Status != item.Status || previous.Started != item.StartedUtc || previous.Revision != item.Revision).ToArray();
            if (accountChanged || sync || removed.Length + changed.Length > 1)
            {
                PostJson(new { type = "gameTimeSessions", account, sessions = sessions.Select(GameTimeSessionSnapshot).ToArray() });
                _gameTimeSentSessions.Clear();
                foreach (var item in sessions) _gameTimeSentSessions[item.AppId] = (item.Status, item.StartedUtc, item.Revision);
            }
            else if (changed.Length == 1)
            {
                var item = changed[0];
                _gameTimeSentSessions[item.AppId] = (item.Status, item.StartedUtc, item.Revision);
                PostJson(new { type = "gameTimeSessionUpdate", account, appId = item.AppId, session = GameTimeSessionSnapshot(item) });
            }
            else if (removed.Length == 1)
            {
                _gameTimeSentSessions.Remove(removed[0]);
                PostJson(new { type = "gameTimeSessionUpdate", account, appId = removed[0], session = (object)null });
            }

            var session = sessions.FirstOrDefault(item => item.Status == GameTimeStatus.Running);
            var summary = new
            {
                account,
                steamConnected = _steamConnected && _steamId != 0,
                completedCount = _gameTimeCompleted.TryGetValue(_steamId, out int completed) ? completed : 0,
                stoppingAll = _gameTimeSessionCts?.IsCancellationRequested == true,
                categoryRunning = sessions.Length > 0 && _gameTimeCategoryClock != null,
                finishedElapsedMs = _gameTimeFinishedElapsedMs,
                busy = _gameTimeStarting || _gameTimeSessionCts?.IsCancellationRequested == true ||
                    (_gameTimeSessions.Count == 0 && (_gameTimeSessionCts != null ||
                        (_asfOperation != null && !_asfOperation.IsCompleted))),
                recentRevision = _gameTimeRecentRevision
            };
            if (sync || !summary.Equals(_gameTimeSentSummary))
            {
                PostJson(new { type = "gameTimeSummary", account, summary, categoryElapsedMs =
                    sessions.Length > 0 ? _gameTimeCategoryClock?.Elapsed.TotalMilliseconds ?? 0 : 0,
                    recent = _gameTimeRecent.Where(item => item.Account == _steamId).Select(item => item.Result).ToArray() });
                _gameTimeSentSummary = summary;
            }
            if (sync) return;

            if ((_gameTimeSessions.Count != 0 || _gameTimeStarting) && _activityView?.Kind != "toAsf" &&
                (_activityView?.Kind != "toSam" || session != null))
            {
                int activeCount = _gameTimeSessions.Count;
                var view = new AsfIntegration.ActivityView
                {
                    Account = account, Kind = activeCount == 0 ? "gameTimeStarting" : "gameTime",
                    GameName = string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase)
                        ? activeCount.ToString(CultureInfo.InvariantCulture) + (activeCount == 1 ? " game" : " games")
                        : activeCount.ToString(CultureInfo.InvariantCulture) + (activeCount == 1 ? " игра" : " игр"),
                    Since = _gameTimeCategoryStartedUtc == default(DateTime) ? null :
                        (long?)new DateTimeOffset(_gameTimeCategoryStartedUtc).ToUnixTimeMilliseconds(),
                    Observed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };
                _activityView = view;
                _asfIntegration.PublishActivity(view);
                PostActivity(view);
            }
            else if (_activityView?.Kind != "toAsf" && (_activityView?.Kind == "gameTime" || _activityView?.Kind == "gameTimeStarting" || _gameTimeError != null))
            {
                var view = new AsfIntegration.ActivityView { Account = account,
                    Kind = _gameTimeError != null ? "gameTimeError" : _steamConnected ? "idle" : "disconnected", Detail = _gameTimeError, Observed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() };
                _activityView = view;
                _asfIntegration.PublishActivity(view);
                PostActivity(view);
            }
        }

        private static GameTimeBatchRequest ReadGameTimeBatch(Dictionary<string, object> message)
        {
            var batch = new GameTimeBatchRequest { RequestId = GetString(message, "requestId"), Account = GetString(message, "account") };
            if (long.TryParse(GetString(message, "sequence"), NumberStyles.None, CultureInfo.InvariantCulture, out long sequence))
                batch.Sequence = sequence;
            if (message.TryGetValue("games", out var items) && items is IEnumerable entries)
            {
                foreach (var entry in entries)
                {
                    if (!(entry is Dictionary<string, object> game)) continue;
                    batch.Games.Add(new GameTimeGameRequest
                    {
                        AppId = GetUInt(game, "appId"),
                        Mode = GetString(game, "mode"),
                        DurationSeconds = ReadBatchNumber(game, "durationSeconds"),
                        TargetHours = ReadBatchNumber(game, "targetHours")
                    });
                }
            }
            return batch;
        }

        private static string ReadBatchNumber(Dictionary<string, object> game, string key) =>
            game.TryGetValue(key, out var value) ? Convert.ToString(value, CultureInfo.InvariantCulture) : null;

        private async Task StartGameTimeBatchAsync(GameTimeBatchRequest batch)
        {
            if (string.IsNullOrWhiteSpace(batch.RequestId) || batch.RequestId.Length > 128) return;
            if (batch.Sequence <= _gameTimeBatchSequence)
            {
                if (batch.Sequence == _gameTimeBatchSequence && _gameTimeLatestResult?.RequestId == batch.RequestId &&
                    _gameTimeLatestResult.Account == batch.Account)
                    PostJson(new { type = "gameTimeBatchResult", result = _gameTimeLatestResult });
                return;
            }
            _gameTimeBatchSequence = batch.Sequence;
            _gameTimeLatestResult = null;
            int document = _gameTimeWebDocument;

            var launchResults = new List<Task<GameTimeGameResult>>();
            var accepted = new List<GameTimeSessionModel>();
            var settingsToRemember = new List<GameTimeGameRequest>();
            bool existing = _gameTimeSessionCts != null;
            bool validAccount = _steamConnected && _steamId != 0 && HasCurrentAccountData && batch.Account == AsfAccountKey;
            bool busy = _asfPageBusy || _plannerAdmission || (existing && (_gameTimeSessions.Count == 0 || _gameTimeSessionCts.IsCancellationRequested)) ||
                (!existing && ((_asfOperation != null && !_asfOperation.IsCompleted) ||
                    (validAccount && FindGameTimeWorkerProcesses(batch.Account).Count != 0)));

            // Validate the entire selection before publishing any sessions or starting a worker.
            foreach (var game in batch.UniqueGames())
            {
                var libraryGame = validAccount ? _library.FirstOrDefault(item => item.AppId == game.AppId && item.IsOwned) : null;
                var session = new GameTimeSessionModel { AppId = game.AppId, Account = _steamId,
                    Name = libraryGame?.Name, Status = GameTimeStatus.Pending };
                launchResults.Add(session.LaunchResult.Task);

                string error;
                if (!validAccount) error = AsfPageText("Не удалось подтвердить текущий аккаунт Steam.", "Could not verify the current Steam account.");
                else if (libraryGame == null) error = AsfPageText("Игра не подтверждена в библиотеке.", "The game is not verified in the library.");
                else if (busy) error = AsfPageText("Дождитесь завершения переключения Steam.", "Wait for the Steam switch to finish.");
                else if (_gameTimeSessions.ContainsKey(game.AppId)) error = AsfPageText("Сессия этой игры уже запущена или стоит в очереди.", "This game is running or already queued.");
                else if (!game.TryGetLimits(out var duration, out var target)) error = AsfPageText("Некорректные параметры сессии.", "Invalid session settings.");
                else
                {
                    session.ConfirmedMinutesAtStart = GetConfirmedSteamPlaytimeMinutes(game.AppId);
                    session.TargetHours = target;
                    session.GoalBaseSeconds = target.HasValue ? session.ConfirmedMinutesAtStart * 60m : null;
                    session.DurationSeconds = duration;
                    decimal? remaining = target * 3600m - session.ConfirmedMinutesAtStart * 60m;
                    if (target.HasValue && !remaining.HasValue)
                        error = AsfPageText("Нет подтверждённого времени Steam.", "Confirmed Steam playtime is unavailable.");
                    else if (remaining <= 0)
                        error = AsfPageText("Цель уже достигнута.", "The goal has already been reached.");
                    else
                    {
                        if (remaining.HasValue) session.DurationSeconds = (int)Math.Ceiling(remaining.Value);
                        accepted.Add(session);
                        settingsToRemember.Add(game);
                        continue;
                    }
                }

                session.Status = GameTimeStatus.Failed;
                session.Detail = error;
                session.LaunchResult.TrySetResult(GameTimeResult(session));
            }

            if (accepted.Count != 0)
            {
                SaveLastGameTimeSettings(settingsToRemember);
                if (!existing)
                {
                    _gameTimeError = null;
                    _gameTimeCategoryEnd = GameTimeEndReason.None;
                    _gameTimeFinishedElapsedMs = 0;
                    _gameTimeReleaseFailed = false;
                    _gameTimePreparation = new GameTimePreparation(TimeSpan.FromSeconds(45));
                    _gameTimeReleased = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    _gameTimeDrained = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    _gameTimeSessionCts = CancellationTokenSource.CreateLinkedTokenSource(_asfLifetime.Token, _steamAccountLifetime.Token, _gameTimePreparation.TimeoutToken);
                    accepted[0].Status = GameTimeStatus.Preparing;
                }
                foreach (var session in accepted)
                {
                    session.Lifetime = CancellationTokenSource.CreateLinkedTokenSource(_gameTimeSessionCts.Token);
                    _gameTimeSessions.Add(session.AppId, session);
                }
                CompleteGameTimeSessionState();
                foreach (var session in accepted)
                    _ = RunQueuedGameTimeSessionAsync(session, _gameTimePreparation);
                if (!existing)
                    _gameTimeOperation = RunGameTimeCategoryAsync(batch.Account, _gameTimePreparation, _gameTimeSessionCts);
            }

            int resolved = 0;
            int lastReported = 0;
            var games = await Task.WhenAll(launchResults.Select(async task =>
            {
                var game = await task;
                resolved++;
                if (document == _gameTimeWebDocument && batch.Account == AsfAccountKey &&
                    (resolved - lastReported >= 5 || resolved == launchResults.Count))
                {
                    lastReported = resolved;
                    PostJson(new { type = "gameTimeBatchProgress", account = batch.Account,
                        requestId = batch.RequestId, resolved, total = launchResults.Count });
                }
                return game;
            }));
            var result = new GameTimeBatchResult { RequestId = batch.RequestId, Account = batch.Account, Games = games };
            if (document != _gameTimeWebDocument) return;
            if (batch.Sequence == _gameTimeBatchSequence) _gameTimeLatestResult = result;
            PostJson(new { type = "gameTimeBatchResult", result });
        }

        private async Task RunGameTimeCategoryAsync(string account, GameTimePreparation preparation, CancellationTokenSource lifetime)
        {
            await Task.Yield();
            var token = lifetime.Token;
            async Task RunPreparedAsync(Func<CancellationToken, Task> verify, CancellationToken readyToken)
            {
                if (verify != null) await verify(readyToken);
                readyToken.ThrowIfCancellationRequested();
                if (!_steamConnected || AsfAccountKey != account || !HasCurrentAccountData)
                    throw new InvalidOperationException(AsfPageText("Аккаунт Steam изменился.", "The Steam account changed."));
                if (FindSteamGameProcesses(account).Count != 0 || FindGameTimeWorkerProcesses(account).Count != 0)
                    throw new InvalidOperationException(AsfPageText("Открылось другое игровое окно SAM.", "Another SAM game window opened."));
                using (readyToken.Register(() =>
                {
                    if (!lifetime.IsCancellationRequested)
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (ReferenceEquals(_gameTimeSessionCts, lifetime))
                                RequestGameTimeWorkerExit(GameTimeEndReason.CoordinatorStopped);
                        }));
                }))
                {
                    foreach (var session in _gameTimeSessions.Values)
                        if (session.Status == GameTimeStatus.Preparing) session.Status = GameTimeStatus.Pending;
                    preparation.Complete(true);
                    CompleteGameTimeSessionState();
                    await _gameTimeDrained.Task;
                    if (_gameTimeReleaseFailed) throw new SteamSessionReleaseException();
                }
            }

            try
            {
                token.ThrowIfCancellationRequested();
                var currentSamProcesses = FindSteamGameProcesses(account);
                var existing = _chainRunning || _bulkRunnerActive ? SteamActivityKind.Scheduler :
                    currentSamProcesses.Count > 0 ? SteamActivityKind.Achievements : SteamActivityKind.None;
                if (SteamSessionPolicy.Evaluate(existing, SteamActivityKind.GameTime) == SteamAdmission.ConfirmRelease)
                {
                    if (!ConfirmGameTimeSwitch(preparation))
                    {
                        RequestGameTimeWorkerExit(GameTimeEndReason.SwitchDeclined);
                        return;
                    }
                    token.ThrowIfCancellationRequested();
                    _chainCts?.Cancel();
                    if (_bulkRunnerActive) HandleStopBulkQueue();
                    var releases = await Task.WhenAll(currentSamProcesses.Select(process =>
                        WaitForSteamGameProcessExitAsync(account, process, token)));
                    if (releases.Any(released => !released))
                        throw new SteamSessionReleaseException();
                    while (_chainRunning || _bulkRunnerActive) await Task.Delay(150, token);
                }
                token.ThrowIfCancellationRequested();
                Task<ActivityResult> Run(bool consent) => _asfIntegration.RunCoordinatedSamAsync(account,
                    (verify, ct) => Dispatcher.InvokeAsync(() => RunPreparedAsync(verify, ct)).Task.Unwrap(), consent, token);
                var result = await Run(false);
                token.ThrowIfCancellationRequested();
                if (result == ActivityResult.ConfirmationRequired)
                {
                    if (!ConfirmGameTimeSwitch(preparation))
                    {
                        RequestGameTimeWorkerExit(GameTimeEndReason.SwitchDeclined);
                        return;
                    }
                    token.ThrowIfCancellationRequested();
                    result = await Run(true);
                }
                if (result != ActivityResult.Completed)
                    throw new InvalidOperationException(AsfGameError(result));
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex)
            {
                _gameTimeError = ex.Message;
                RequestGameTimeWorkerExit(GameTimeEndReason.PreparationFailed, ex.Message);
                App.LogError("GameTimeCategory", ex);
            }
            finally
            {
                preparation.Complete(false);
                // The category owns the coordinator reservation and waits only for game tasks.
                await _gameTimeDrained.Task;
                _gameTimePreparation = null;
                _gameTimeSessionCts = null;
                lifetime.Dispose();
                preparation.Dispose();
                _gameTimeOperation = null;
                _gameTimeDrained = null;
                _gameTimeReleased?.TrySetResult(!_gameTimeReleaseFailed);
                CompleteGameTimeSessionState();
            }
        }

        private static GameTimeGameResult GameTimeResult(GameTimeSessionModel session) => new GameTimeGameResult
        {
            AppId = session.AppId, Name = session.Name, Status = session.Status.ToString(),
            Reason = session.EndReason.ToString(), Detail = session.Detail
        };

        private async Task RunQueuedGameTimeSessionAsync(GameTimeSessionModel session, GameTimePreparation preparation)
        {
            var token = session.Lifetime.Token;
            try
            {
                if (!await preparation.WaitAsync(token))
                    throw new OperationCanceledException();
                await _gameTimeWorkerQueue.RunAsync(async readyForNext =>
                {
                    if (!_steamConnected || _steamId != session.Account || !HasCurrentAccountData)
                    {
                        RequestGameTimeWorkerExit(_steamConnected ? GameTimeEndReason.AccountChanged : GameTimeEndReason.SteamDisconnected);
                        token.ThrowIfCancellationRequested();
                    }
                    session.Status = GameTimeStatus.Starting;
                    CompleteGameTimeSessionState();
                    await RunGameTimeWorkerProcessAsync(session, token, readyForNext);
                }, token);
            }
            catch (OperationCanceledException)
            {
                if (preparation.TimeoutToken.IsCancellationRequested)
                {
                    session.Status = GameTimeStatus.TimedOut;
                    session.EndReason = GameTimeEndReason.PreparationFailed;
                }
                else
                {
                    if (session.EndReason == GameTimeEndReason.None)
                        session.EndReason = _gameTimeCategoryEnd != GameTimeEndReason.None ? _gameTimeCategoryEnd : GameTimeEndReason.Closing;
                    session.Status = session.EndReason == GameTimeEndReason.PreparationFailed ? GameTimeStatus.Failed : GameTimeStatus.Cancelled;
                }
            }
            catch (TimeoutException ex)
            {
                session.Status = GameTimeStatus.TimedOut;
                session.EndReason = GameTimeEndReason.WorkerFailed;
                session.Detail = ex.Message;
            }
            catch (Exception ex)
            {
                session.Status = GameTimeStatus.Failed;
                session.EndReason = GameTimeEndReason.WorkerFailed;
                session.Detail = ex.Message;
                App.LogError("GameTimeSession", ex);
            }
            finally
            {
                var result = GameTimeResult(session);
                session.LaunchResult.TrySetResult(result);
                _gameTimeRecentRevision++;
                _gameTimeRecent.Insert(0, (session.Account, result));
                if (_gameTimeRecent.Count > 30) _gameTimeRecent.RemoveAt(30);
                if (session.Account == _steamId && session.Clock != null)
                    _gameTimeFinishedElapsedMs += session.StoppedElapsedMs ?? session.Clock.Elapsed.TotalMilliseconds;
                if (session.Status == GameTimeStatus.Completed && session.Account == _steamId)
                    NotifyCompletedGameTime();
                if (session.Status == GameTimeStatus.Completed)
                    _gameTimeCompleted[session.Account] = (_gameTimeCompleted.TryGetValue(session.Account, out int count) ? count : 0) + 1;
                RemoveGameTimeSession(session);
                session.Lifetime.Dispose();
                if (_gameTimeSessions.Count == 0)
                {
                    if (!preparation.IsReady) _gameTimeSessionCts.Cancel();
                    _gameTimeDrained.TrySetResult(true);
                }
                CompleteGameTimeSessionState();
            }
        }

        private bool ConfirmGameTimeSwitch(Sam.SteamActivity.GameTimePreparation preparation)
        {
            preparation.Pause();
            try { return ConfirmSteamSwitch(); }
            finally { preparation.Resume(); }
        }

        private void RemoveGameTimeSession(GameTimeSessionModel session)
        {
            if (_gameTimeSessions.TryGetValue(session.AppId, out var current) && ReferenceEquals(current, session))
                _gameTimeSessions.Remove(session.AppId);
        }

        private static string GameTimeWorkerPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SAM.GameTime.Worker.exe");

        private async Task RunGameTimeWorkerProcessAsync(GameTimeSessionModel session, CancellationToken token, Action readyForNext)
        {
            token.ThrowIfCancellationRequested();
            uint appId = session.AppId;
            ulong account = session.Account;
            string executable = GameTimeWorkerPath;
            if (string.IsNullOrWhiteSpace(executable) || !File.Exists(executable))
                throw new InvalidOperationException("Не найден SAM.GameTime.Worker.exe рядом с SMH.exe.");
            string readyId = Guid.NewGuid().ToString("N");
            string eventName = "Local\\SamGameTimeReady_" + readyId;
            using (var channel = GameTimeControlChannel.Create(readyId))
            using (var ready = new EventWaitHandle(false, EventResetMode.ManualReset, eventName))
            {
                channel.Publish(session.DurationSeconds ?? 0, session.TargetHours.HasValue);
                string args;
                using (var parent = Process.GetCurrentProcess())
                    args = appId.ToString(CultureInfo.InvariantCulture) + " " +
                        account.ToString(CultureInfo.InvariantCulture) + " " + (session.DurationSeconds ?? 0).ToString(CultureInfo.InvariantCulture) +
                        " " + parent.Id.ToString(CultureInfo.InvariantCulture) + " " +
                        parent.StartTime.ToUniversalTime().Ticks.ToString(CultureInfo.InvariantCulture) +
                        " " + readyId;
                token.ThrowIfCancellationRequested();
                var child = Process.Start(new ProcessStartInfo { FileName = executable, Arguments = args, UseShellExecute = false,
                    CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
                if (child == null) throw new InvalidOperationException("Не удалось запустить процесс SAM для игровой сессии.");
                _gameTimeWorkerProcess = child;
                session.WorkerProcess = child;
                _childGameProcesses.Add(child);
                long started = 0;
                CancellationTokenRegistration cancellation = default;
                try
                {
                    started = child.StartTime.ToUniversalTime().Ticks;
                    _childGameProcessAccounts[(child.Id, started)] = account.ToString(CultureInfo.InvariantCulture);
                    cancellation = token.Register(() =>
                    {
                        try { Sam.SteamActivity.SteamActivitySwitchSignal.RequestGameProcessExit(
                            account.ToString(CultureInfo.InvariantCulture), child.Id, started); }
                        catch (Exception ex) { App.LogError("Signal game-time cancellation", ex); }
                    });
                    DateTime readyDeadline = DateTime.UtcNow.AddSeconds(30);
                    while (!ready.WaitOne(0))
                    {
                        token.ThrowIfCancellationRequested();
                        if (child.HasExited)
                        {
                            FinishGameTimeWorker(session, child.ExitCode, false);
                            return;
                        }
                        if (DateTime.UtcNow >= readyDeadline) throw new TimeoutException("Процесс SAM не подтвердил готовность игровой сессии.");
                        await Task.Delay(100, token).ConfigureAwait(true);
                    }
                    token.ThrowIfCancellationRequested();
                    if (child.HasExited)
                    {
                        FinishGameTimeWorker(session, child.ExitCode, true);
                        return;
                    }
                    session.StartedUtc = DateTime.UtcNow;
                    session.Clock = new GameTimeClock();
                    if (_gameTimeCategoryClock == null)
                    {
                        _gameTimeCategoryStartedUtc = session.StartedUtc;
                        _gameTimeCategoryClock = new GameTimeClock();
                    }
                    session.Channel = channel;
                    session.Status = GameTimeStatus.Running;
                    session.LaunchResult.TrySetResult(GameTimeResult(session));
                    readyForNext();
                    CompleteGameTimeSessionState();
                    await ObserveGameTimeWorkerExitAsync(child, token);
                    session.StoppedElapsedMs = session.Clock.Elapsed.TotalMilliseconds;
                    token.ThrowIfCancellationRequested();
                    FinishGameTimeWorker(session, child.ExitCode, true);
                }
                finally
                {
                    session.Channel = null;
                    cancellation.Dispose();
                    if (!child.HasExited)
                    {
                        try { if (started != 0) Sam.SteamActivity.SteamActivitySwitchSignal.RequestGameProcessExit(
                            account.ToString(CultureInfo.InvariantCulture), child.Id, started); }
                        catch (Exception ex) { App.LogError("Signal game-time worker stop", ex); }
                        bool exited = await Task.Run(() => child.WaitForExit(12000)).ConfigureAwait(true);
                        if (!exited)
                        {
                            try { child.Kill(); await Task.Run(() => child.WaitForExit(5000)).ConfigureAwait(true); }
                            catch (Exception ex) { App.LogError("Stop owned game-time worker", ex); }
                        }
                    }
                    bool releaseConfirmed = child.HasExited;
                    session.WorkerProcess = null;
                    _childGameProcessAccounts.Remove((child.Id, started));
                    _childGameProcesses.Remove(child);
                    try { child.Dispose(); } catch { }
                    if (ReferenceEquals(_gameTimeWorkerProcess, child))
                        _gameTimeWorkerProcess = _gameTimeSessions.Values.Select(item => item.WorkerProcess).FirstOrDefault(process => process != null && !process.HasExited);
                    if (!releaseConfirmed)
                    {
                        _gameTimeReleaseFailed = true;
                        throw new InvalidOperationException("Не удалось подтвердить завершение процесса игрового времени.");
                    }
                }
            }
        }

        private static async Task ObserveGameTimeWorkerExitAsync(Process child, CancellationToken token)
        {
            var finished = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            EventHandler onExit = (_, __) => finished.TrySetResult(true);
            child.Exited += onExit;
            try
            {
                child.EnableRaisingEvents = true;
                if (child.HasExited) finished.TrySetResult(true);
                using (token.Register(() => finished.TrySetCanceled()))
                    await finished.Task;
            }
            finally
            {
                child.Exited -= onExit;
                child.EnableRaisingEvents = false;
            }
        }

        private void FinishGameTimeWorker(GameTimeSessionModel session, int exitCode, bool wasReady)
        {
            if ((exitCode == 10 || exitCode == 15) && wasReady)
            {
                session.Status = GameTimeStatus.Completed;
                session.EndReason = exitCode == 15 ? GameTimeEndReason.EstimatedTargetReached : GameTimeEndReason.DurationReached;
                return;
            }
            switch (exitCode)
            {
                case 11:
                    RequestGameTimeWorkerExit(GameTimeEndReason.CoordinatorStopped);
                    break;
                case 12:
                    RequestGameTimeWorkerExit(GameTimeEndReason.SteamDisconnected);
                    break;
                case 13:
                    RequestGameTimeWorkerExit(GameTimeEndReason.AccountChanged);
                    break;
                case 14:
                    RequestGameTimeWorkerExit(GameTimeEndReason.Closing);
                    break;
                default:
                    throw new InvalidOperationException(AsfPageText("Неожиданный код завершения Worker: ",
                        "Unexpected worker exit code: ") + exitCode.ToString(CultureInfo.InvariantCulture));
            }
            session.Status = GameTimeStatus.Cancelled;
        }

        private void RequestGameTimeWorkerExit(GameTimeEndReason reason = GameTimeEndReason.UserStopped, string detail = null)
        {
            if (_gameTimeSessionCts == null || _gameTimeSessionCts.IsCancellationRequested) return;
            _gameTimeCategoryEnd = reason;
            foreach (var session in _gameTimeSessions.Values)
            {
                if (session.EndReason != GameTimeEndReason.None) continue;
                session.EndReason = reason;
                session.Detail = detail;
                session.Status = GameTimeStatus.Stopping;
                session.StoppedElapsedMs = session.Clock?.Elapsed.TotalMilliseconds;
            }
            _gameTimeSessionCts.Cancel();
            SendGameTimeState();
        }

        private void RequestGameTimeWorkerExit(uint appId, bool publish = true)
        {
            if (!_gameTimeSessions.TryGetValue(appId, out var session) || session.Lifetime.IsCancellationRequested) return;
            session.EndReason = GameTimeEndReason.UserStopped;
            session.Status = GameTimeStatus.Stopping;
            session.StoppedElapsedMs = session.Clock?.Elapsed.TotalMilliseconds;
            session.Lifetime.Cancel();
            if (publish) SendGameTimeState();
        }

        private void CompleteGameTimeSessionState()
        {
            _gameTimeSession = _gameTimeSessions.Values.FirstOrDefault(item => item.Status == GameTimeStatus.Running);
            _gameTimeStarting = _gameTimeSessions.Values.Any(item => item.Status == GameTimeStatus.Preparing || item.Status == GameTimeStatus.Starting || item.Status == GameTimeStatus.Pending);
            if (_gameTimeSessions.Count == 0)
            {
                _gameTimeCategoryClock = null;
                _gameTimeCategoryStartedUtc = default(DateTime);
            }

            SendGameTimeState();
        }


        private string AsfAccountKey => _steamId > 0 ? _steamId.ToString(CultureInfo.InvariantCulture) :
            _startupSteamAccountId > 0 ? _startupSteamAccountId.ToString(CultureInfo.InvariantCulture) : "";

        private async Task SendAsfSnapshotAsync()
        {
            if (_isClosing) return;
            if (_asfSnapshotPending)
            {
                _asfSnapshotRefreshRequested = true;
                return;
            }
            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            if (!_isHubWindow)
            {
                var shared = _asfIntegration.ReadActivity(AsfAccountKey, now);
                if (_canCancelSteamSwitch &&
                    (shared == null || shared.Kind != "toSam"))
                    shared = AsfIntegration.BuildActivity(AsfAccountKey, new AsfIntegration.AuthPrompt(), false, _steamConnected,
                        null, false, "toSam", now, _activityView);
                var view = shared ?? AsfIntegration.BuildActivity(AsfAccountKey, new AsfIntegration.AuthPrompt(), false,
                    _steamConnected, null, _gameScope, null, now, null);
                if (shared == null && !string.IsNullOrEmpty(AsfAccountKey) && !_gameScope) view.Kind = "checking";
                _activityView = view;
                PostActivity(view);
                return;
            }
            if (_asfPageBusy)
            {
                if (_activityView?.Kind == "toAsf" && _activityView.Account == AsfAccountKey)
                {
                    _activityView.Observed = now;
                    _asfIntegration.PublishActivity(_activityView);
                    PostActivity(_activityView);
                }
                return;
            }
            _asfSnapshotPending = true;
            try
            {
                string key = AsfAccountKey;
                long revision = _asfPageRevision;
                var saved = _asfIntegration.Load();
                bool IsCurrent() => !_isClosing && !_asfPageBusy && revision == _asfPageRevision && key == AsfAccountKey;
                var snapshot = await _asfIntegration.GetAuthPromptAsync(saved, key, _asfLifetime.Token, IsCurrent);
                if (snapshot == null || !IsCurrent()) return;

                string process = _asfIntegration.GetAsfProcessStatus();
                string launch = _asfIntegration.GetLaunchStatus(saved);
                var launchProgress = _asfIntegration.GetLaunchProgress(saved);
                const string ipcReady = "ASF запущен. IPC доступен.";
                if (snapshot.Available && (launch == null || launch == ipcReady || launch == "Связь с IPC потеряна."))
                    launch = snapshot.CanStart ? "ASF запущен. IPC доступен. Можно запускать бота." : ipcReady;
                else if (snapshot.Ipc != null && !snapshot.Available && launch == ipcReady)
                    launch = null;
                saved.Bindings.TryGetValue(key, out string bot);
                bool samActive = _gameScope || _bulkRunnerActive || _chainRunning ||
                    (!string.IsNullOrEmpty(bot) && HasAsfSwitchConflict(bot));
                long? samSince = string.IsNullOrEmpty(bot) ? null : await _asfIntegration.GetSamSwitchStartedAsync(key, _asfLifetime.Token);
                string switching = !string.IsNullOrEmpty(bot) && Sam.SteamActivity.SteamActivitySwitchSignal.HasPendingFarmSwitch(bot)
                    ? "toAsf" : samSince.HasValue ? "toSam" : null;
                if (!IsCurrent()) return;
                bool runningAsf = process == "ASF запущен из SAM" || process == "ASF уже запущен";
                _activityView = AsfIntegration.BuildActivity(key, snapshot, runningAsf,
                    _steamConnected, ReadWindowsInternetStatus(), samActive, switching,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), _activityView);
                if (switching == "toSam") _activityView.Since = samSince;
                if (_gameTimeStarting && _gameTimeSessions.Count == 0 && switching == null)
                    _activityView.Kind = "gameTimeStarting";
                if (switching == null && (_gameTimeSessions.Count != 0 || _gameTimeError != null && _activityView.Kind != "farm"))
                {
                    if (_gameTimeSessions.Count != 0)
                    {
                        _activityView.Kind = "gameTime";
                        _activityView.GameName = string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase)
                            ? _gameTimeSessions.Count.ToString(CultureInfo.InvariantCulture) + (_gameTimeSessions.Count == 1 ? " game" : " games")
                            : _gameTimeSessions.Count.ToString(CultureInfo.InvariantCulture) + (_gameTimeSessions.Count == 1 ? " игра" : " игр");
                        _activityView.Since = _gameTimeCategoryStartedUtc == default(DateTime) ? null :
                            (long?)new DateTimeOffset(_gameTimeCategoryStartedUtc).ToUnixTimeMilliseconds();
                    }
                    else
                    {
                        _activityView.Kind = "gameTimeError";
                        _activityView.Detail = _gameTimeError;
                    }
                }
                _asfIntegration.PublishActivity(_activityView);
                PostActivity(_activityView);
                PostJson(new { type = "asfSnapshot", revision, key, bot = bot ?? "", saved.Enabled, process, launch, launchProgress, snapshot });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ASF status: " + ex.GetType().Name);
                if (!_isClosing && !_asfPageBusy)
                {
                    _activityView = new AsfIntegration.ActivityView { Account = AsfAccountKey, Kind = "checking",
                        Observed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() };
                    _asfIntegration.PublishActivity(_activityView);
                    PostActivity(_activityView);
                }
            }
            finally
            {
                _asfSnapshotPending = false;
                if (_asfSnapshotRefreshRequested && !_isClosing)
                {
                    _asfSnapshotRefreshRequested = false;
                    await SendAsfSnapshotAsync();
                }
            }
        }

        private bool HasAsfSwitchConflict(string bot)
        {
            return _bulkRunnerActive || _chainRunning || _gameTimeStarting || _gameTimeSessions.Count != 0 ||
                (_gameTimeOperation != null && !_gameTimeOperation.IsCompleted) || (_asfOperation != null && !_asfOperation.IsCompleted) ||
                Sam.SteamActivity.SteamActivitySwitchSignal.HasActiveSam(bot);
        }

        private async Task HandleAsfPageAsync(string command, Dictionary<string, object> message)
        {
            string requestId = GetString(message, "requestId");
            string flowOperation = command == "asfControl" ? GetString(message, "action") :
                command == "asfBotInput" ? "submit" : command == "asfCreateBot" ? "create" :
                command == "asfSave" ? "save" : command == "asfCheck" ? "check" :
                command == "asfStartProcess" ? "start" : command == "asfStopProcess" ? "stop" :
                command == "asfCancelWait" ? "cancel" : "load";
            App.LogAsfFlow("request-received", flowOperation, "started");
            if (_asfPageBusy)
            {
                App.LogAsfFlow("request-finished", flowOperation, "busy");
                PostJson(new { type = "asfPage", requestId, data = new { error = AsfPageText(
                    "Предыдущая команда ASF ещё выполняется.",
                    "The previous ASF command is still running.") } });
                return;
            }
            _asfPageBusy = true;
            var flowElapsed = Stopwatch.StartNew();
            string flowOutcome = "completed";
            long revision = ++_asfPageRevision;
            CancellationTokenSource accountRequest = null;
            try
            {
                if (command == "asfLoad" && _steamId == 0 && _steamClient == null &&
                    (_asfOperation == null || _asfOperation.IsCompleted) && IsSteamClientRunning())
                    InitializeSteamLibrarySession();
                string key = AsfAccountKey;
                accountRequest = CancellationTokenSource.CreateLinkedTokenSource(_asfLifetime.Token, _steamAccountLifetime.Token);
                var saved = _asfIntegration.Load();
                if (command == "asfLoad") saved = _asfIntegration.PrepareBundledFirstRun(saved);
                string status = command == "asfLoad" ? "" : _asfIntegration.GetAsfProcessStatus();
                if (command == "asfSave")
                {
                    string bot = GetString(message, "bot").Trim();
                    string requestedAccount = GetString(message, "account");
                    if ((requestedAccount.Length != 0 && key != requestedAccount) || (bot.Length != 0 && key.Length == 0))
                    {
                        PostJson(new { type = "asfPage", requestId, data = new { error = AsfPageText(
                            "Откройте Steam, войдите в нужный аккаунт и заново откройте вкладку, чтобы сохранить привязку бота.",
                            "Sign in to the intended Steam account and reopen the tab to save the bot binding.") } });
                        return;
                    }
                    var next = _asfIntegration.Load();
                    next.Enabled = GetBool(message, "enabled");
                    next.Address = GetString(message, "address").Trim();
                    next.ExecutablePath = AsfIntegration.ResolveExecutablePath(GetString(message, "executablePath"));
                    next.LeaveRunningOnSamClose = GetBool(message, "leaveRunningOnSamClose");
                    if (key.Length != 0 && requestedAccount == key)
                    {
                        if (bot.Length == 0) next.Bindings.Remove(key);
                        else next.Bindings[key] = bot;
                    }
                    else if (bot.Length != 0)
                    {
                        PostJson(new { type = "asfPage", requestId, data = new { error = AsfPageText(
                            "Аккаунт Steam определён. Заново откройте вкладку и сохраните привязку.",
                            "Steam account detected. Reopen this tab and save the binding.") } });
                        return;
                    }
                    var password = GetString(message, "password");
                    if (password.Length != 0) next.SetPassword(password);
                    _asfIntegration.Save(next, saved);
                    saved = next;
                    status = "Настройки сохранены. " + _asfIntegration.GetAsfProcessStatus();
                }
                else if (command == "asfControl")
                {
                    accountRequest.Token.ThrowIfCancellationRequested();
                    if (!_steamConnected || key != _steamId.ToString(CultureInfo.InvariantCulture) ||
                        key != GetString(message, "account")) throw new InvalidOperationException();
                    string action = GetString(message, "action");
                    bool startFarm = (action == "start" || action == "resume") && saved.Enabled &&
                        saved.Bindings.TryGetValue(key, out _);
                    string boundBot = startFarm ? saved.Bindings[key] : null;
                    bool gameTimeActive = startFarm && (_gameTimeStarting || _gameTimeSessions.Count != 0 || _gameTimeSession != null ||
                        _gameTimeWorkerProcess != null && !_gameTimeWorkerProcess.HasExited ||
                        _gameTimeOperation != null && !_gameTimeOperation.IsCompleted);
                    bool activeSam = startFarm && HasAsfSwitchConflict(boundBot);
                    var currentProcesses = startFarm ? FindSteamGameProcesses(key) : new HashSet<(int Pid, long Started)>();
                    var timeWorkers = startFarm ? FindGameTimeWorkerProcesses(key) : new HashSet<(int Pid, long Started)>();
                    var conflicts = new HashSet<(int Pid, long Started)>(currentProcesses);
                    conflicts.UnionWith(timeWorkers);
                    var previousConsent = _gameExitConsent;
                    _gameExitConsent = null;
                    bool consent = GetBool(message, "stopCurrentSam") && previousConsent != null &&
                        previousConsent.Account == key && previousConsent.Action == action &&
                        previousConsent.Ticket == GetString(message, "switchTicket") &&
                        (_gameTimeSessionCts == null || ReferenceEquals(previousConsent.Playtime, _gameTimeSessionCts)) &&
                        (!_chainRunning || ReferenceEquals(previousConsent.Chain, _chainCts)) &&
                        (!_bulkRunnerActive || ReferenceEquals(previousConsent.Bulk, _bulkQueue));
                    var allowed = consent ? previousConsent.Processes : new HashSet<(int Pid, long Started)>();
                    void RequestSwitchConfirmation(HashSet<(int Pid, long Started)> processes)
                    {
                        _gameExitConsent = new GameExitConsent { Ticket = Guid.NewGuid().ToString("N"),
                            Account = key, Action = action, Processes = processes,
                            Playtime = _gameTimeSessionCts, Chain = _chainCts, Bulk = _bulkRunnerActive ? _bulkQueue : null };
                        PostJson(new { type = "asfPage", requestId, revision, data = new { needsSwitchConfirmation = true,
                            action, key, switchTicket = _gameExitConsent.Ticket, closeGameWindows = processes.Count(pid => !timeWorkers.Contains(pid)) } });
                    }
                    if (Sam.SteamActivity.SteamSwitchPreflight.RequiresConfirmation(startFarm, gameTimeActive, activeSam && !gameTimeActive, !conflicts.IsSubsetOf(allowed), consent))
                    {
                        RequestSwitchConfirmation(conflicts);
                        return;
                    }
                    bool switchingToFarm = startFarm && consent && (activeSam || conflicts.Count != 0);
                    HashSet<(int Pid, long Started)> needsConsent = null;
                    async Task<string> ReleaseGameProcesses(CancellationToken token)
                    {
                        // This callback runs with both existing reservations held. Recheck the approved PIDs
                        // before signaling any window, and wait on process exit rather than the SAM event.
                        var live = FindSteamGameProcesses(key);
                        live.UnionWith(FindGameTimeWorkerProcesses(key));
                        if (!live.IsSubsetOf(allowed))
                        {
                            needsConsent = live;
                            return "Game process release needs consent.";
                        }
                        var liveTimeWorkers = FindGameTimeWorkerProcesses(key);
                        var exits = await Task.WhenAll(live.Select(pid => WaitForSteamGameProcessExitAsync(key, pid, token,
                            signalOnly: liveTimeWorkers.Contains(pid))))
                            .ConfigureAwait(false);
                        return exits.All(exited => exited) ? null : "Game process release not confirmed.";
                    }
                    if (startFarm && _plannerAdmission)
                    {
                        PostJson(new { type = "asfPage", requestId, revision, data = new { error = AsfPageText(
                            "Планировщик готовит Steam-сессию. Повторите запуск после завершения проверки.",
                            "The scheduler is preparing a Steam session. Retry after its check finishes.") } });
                        return;
                    }
                    if (startFarm)
                    {
                        _activityView = AsfIntegration.BuildActivity(key, new AsfIntegration.AuthPrompt(), true,
                            _steamConnected, null, false, "toAsf", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), _activityView);
                        _asfIntegration.PublishActivity(_activityView);
                        PostActivity(_activityView);
                    }
                    if (switchingToFarm && (_gameTimeStarting || _gameTimeSessions.Count != 0 || _gameTimeSession != null || timeWorkers.Count != 0))
                    {
                        // The playtime coordinator can still hold the bot and account reservations
                        // after the worker exits. Release its entire operation before asking ASF to acquire them.
                        var release = _gameTimeReleased;
                        var managedPids = new HashSet<int>(_gameTimeSessions.Values.Where(item => item.WorkerProcess != null)
                            .Select(item => item.WorkerProcess.Id));
                        var otherWorkers = timeWorkers.Where(pid => !managedPids.Contains(pid.Pid)).ToArray();
                        if (_gameTimeSessionCts != null) RequestGameTimeWorkerExit(GameTimeEndReason.CoordinatorStopped);
                        else release = null;
                        var exits = await Task.WhenAll(otherWorkers.Select(pid =>
                            WaitForSteamGameProcessExitAsync(key, pid, accountRequest.Token, signalOnly: true)));
                        bool released = release == null ||
                            (await Task.WhenAny(release.Task, Task.Delay(20000, accountRequest.Token)) == release.Task && await release.Task);
                        if (!released || exits.Any(exited => !exited) || key != AsfAccountKey)
                            {
                            PostJson(new { type = "asfPage", requestId, revision, data = new { error = AsfPageText(
                                "Не удалось подтвердить освобождение сессии игрового времени.",
                                "Could not confirm release of the playtime session.") } });
                            return;
                        }
                        _gameTimeError = null;
                    }
                    if (switchingToFarm)
                    {
                        if (_bulkRunnerActive) HandleStopBulkQueue();
                        if (_chainRunning)
                        {
                            _chainFarmStopRequested = true;
                            _chainCts?.Cancel();
                        }
                        var released = await Task.WhenAll(currentProcesses.Where(pid => !timeWorkers.Contains(pid))
                            .Select(pid => WaitForSteamGameProcessExitAsync(key, pid, accountRequest.Token)));
                        if (released.Any(exited => !exited))
                        {
                            PostJson(new { type = "asfPage", requestId, revision, data = new { error = AsfPageText(
                                "Не удалось подтвердить остановку текущей операции SAM.",
                                "Could not confirm that the current SAM operation stopped.") } });
                            return;
                        }
                    }
                    status = (await _asfIntegration.ControlAsync(key, action, switchingToFarm, accountRequest.Token,
                        startFarm ? (Func<CancellationToken, Task<string>>)ReleaseGameProcesses : null)).Split('\n')[0];
                    if (needsConsent != null)
                    {
                        RequestSwitchConfirmation(needsConsent);
                        return;
                    }
                    if (startFarm && (status.StartsWith("Бот подключён.", StringComparison.Ordinal) || status == "Фарм карточек идёт.")) status = "";
                }
                else if (command == "asfCancelWait")
                {
                    if (_activityView?.Account == key && _activityView.FarmWaitSince.HasValue &&
                        long.TryParse(GetString(message, "since"), out long since) && _activityView.FarmWaitSince == since)
                    {
                        var currentBot = await _asfIntegration.GetAuthPromptAsync(saved, key, accountRequest.Token);
                        bool alreadyStopped = currentBot != null && currentBot.Available && currentBot.Steam == "Disconnected" &&
                            currentBot.KeepRunning == false;
                        if (!alreadyStopped)
                            status = (await _asfIntegration.ControlAsync(key, "stop", accountRequest.Token)).Split('\n')[0];
                        else
                            status = AsfPageText("Бот уже остановлен. Ожидание отменено.", "The bot is already stopped. Wait cancelled.");

                        if (status == "Команда подтверждена." || alreadyStopped)
                        {
                            var stoppedBot = alreadyStopped ? currentBot : new AsfIntegration.AuthPrompt
                            {
                                Available = true,
                                Steam = "Disconnected",
                                Farm = "Idle",
                                KeepRunning = false
                            };
                            if (!alreadyStopped)
                                status = AsfPageText("Ожидание отменено. Бот ASF остановлен.", "Wait cancelled. The ASF bot has stopped.");
                            string processStatus = _asfIntegration.GetAsfProcessStatus();
                            _activityView = AsfIntegration.BuildActivity(key, stoppedBot, processStatus == "ASF запущен из SAM" ||
                                processStatus == "ASF уже запущен",
                                _steamConnected, ReadWindowsInternetStatus(), false, null,
                                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), null);
                            _asfIntegration.PublishActivity(_activityView);
                            PostActivity(_activityView);
                            SendToast("info", status);
                        }
                        else SendToast("error", status);
                    }
                    else status = AsfPageText("Ожидание уже завершилось. Проверьте текущее состояние ASF.",
                        "The wait has already ended. Check the current ASF state.");
                }
                else if (command == "asfCreateBot")
                {
                    if (key.Length == 0 || key != GetString(message, "account") || !GetBool(message, "confirmedAccount"))
                        throw new InvalidOperationException("Steam account confirmation is required.");
                    string steamLogin = GetString(message, "steamLogin");
                    string steamPassword = GetString(message, "steamPassword");
                    App.LogSteamDiagnostic(0, "asf-create-bot-payload loginPresent=" + !string.IsNullOrWhiteSpace(steamLogin) +
                        " passwordPresent=" + !string.IsNullOrEmpty(steamPassword));
                    status = await _asfIntegration.CreateBotAsync(saved, key, GetString(message, "bot"),
                        steamLogin, steamPassword, accountRequest.Token);
                    saved = _asfIntegration.Load();
                }
                else if (command == "asfBotInput")
                {
                    if (key == "") throw new InvalidOperationException();
                    if (!saved.Bindings.TryGetValue(key, out string inputBot) ||
                        !string.Equals(inputBot, GetString(message, "bot"), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("No matching ASF bot binding.");
                    int type = 0;
                    int.TryParse(GetString(message, "inputType"), NumberStyles.Integer, CultureInfo.InvariantCulture, out type);
                    status = await _asfIntegration.SubmitBotInputAsync(saved, inputBot, type,
                        GetString(message, "value"), accountRequest.Token);
                }
                else if (command == "asfStartProcess")
                {
                    status = _asfIntegration.QueueLaunch(saved, _asfLifetime.Token);
                }
                else if (command == "asfStopProcess")
                    status = await _asfIntegration.StopAsfProcessAsync(saved, accountRequest.Token);
                accountRequest.Token.ThrowIfCancellationRequested();
                saved.Bindings.TryGetValue(key, out string binding);
                PostJson(new { type = "asfPage", requestId, revision, data = new { key, saved.Enabled, saved.Address, saved.ExecutablePath,
                    saved.LeaveRunningOnSamClose, bot = binding ?? "", status } });
            }
            catch (OperationCanceledException) when (accountRequest?.IsCancellationRequested == true)
            {
                flowOutcome = "cancelled";
                PostJson(new { type = "asfPage", requestId, revision, data = new { error = AsfPageText(
                    "Аккаунт Steam изменился. Команда отменена.", "The Steam account changed. The command was cancelled.") } });
            }
            catch (Exception ex)
            {
                flowOutcome = "failed";
                System.Diagnostics.Debug.WriteLine("ASF page: " + command + ", " + ex.GetType().Name);
                string error;
                App.LogError("AsfPage", ex);
                if (command == "asfStartProcess" && ex is FileNotFoundException)
                    error = AsfPageText("Не найден ArchiSteamFarm.exe. Очистите поле пути, чтобы использовать встроенный ASF, и сохраните настройки.",
                        "ArchiSteamFarm.exe was not found. Clear the path to use bundled ASF, then save the settings.");
                else if (command == "asfSave" && ex is IOException)
                    error = AsfPageText("Не удалось записать настройки ASF. Если открыта операция с достижениями, завершите её и повторите сохранение.",
                        "Could not write ASF settings. If an achievement operation is running, finish it and save again.");
                else if (command == "asfSave" && (ex is ArgumentException || ex is FormatException || ex is InvalidOperationException))
                    error = AsfPageText("Проверьте локальный адрес IPC и имя бота. Для имени используйте буквы, цифры, дефис или подчёркивание.",
                        "Check the local IPC address and bot name. Use letters, digits, hyphens or underscores for the name.");
                else
                    error = AsfPageText("Действие ASF не выполнено (" + ex.GetType().Name + "). Закройте другие процессы SAM или фарма и повторите.",
                        "ASF action failed (" + ex.GetType().Name + "). Close other SAM or farming processes and try again.");
                PostJson(new { type = "asfPage", requestId, revision, data = new { error } });
            }
            finally
            {
                App.LogAsfFlow("request-finished", flowOperation, flowOutcome,
                    elapsedMilliseconds: flowElapsed.ElapsedMilliseconds);
                accountRequest?.Dispose();
                _asfPageBusy = false;
                if (command == "asfControl" && !_isClosing)
                {
                    if (_activityView?.Kind == "toAsf" && _gameTimeSession != null) SendGameTimeStateAfterFarmAttempt();
                    await SendAsfSnapshotAsync();
                }
            }
        }

        private void SendGameTimeStateAfterFarmAttempt()
        {
            _activityView = null;
            SendGameTimeState();
        }

        private string AsfPageText(string russian, string english) =>
            string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase) ? english : russian;

        private readonly SteamProcessJournal _steamProcessJournal = new SteamProcessJournal(App.AppLocalDir);
        private SteamProcessIdentity _trackedGameIdentity;
        private List<SteamProcessIdentity> _previousSteamProcesses = new List<SteamProcessIdentity>();
        private bool _steamRecoveryBusy;
        private CancellationTokenSource _steamAccountLifetime = new CancellationTokenSource();
        private bool _plannerAdmission;
        private bool _gameScope;
        private bool _gameDisposalFailed;
        private CancellationToken _gameToken;
        private Func<CancellationToken, Task> _verifyGameScope;

        private bool CanWriteSteamStats()
        {
            if (!_gameScope || _gameToken.IsCancellationRequested || _isClosing ||
                _activeAppId == 0 || _steamClient?.SteamUserStats == null) return false;
            if (!_reservedSteamAccount.HasValue) return true;
            try { return _steamClient.SteamUser.GetSteamId() == _reservedSteamAccount.Value; }
            catch { return false; }
        }

        private async Task EnsureGameWriteAsync()
        {
            if (!CanWriteSteamStats()) throw new InvalidOperationException("Steam session unavailable.");
            if (_verifyGameScope != null) await _verifyGameScope(_gameToken);
            if (!CanWriteSteamStats()) throw new InvalidOperationException("Steam session unavailable.");
        }

        private async Task<bool> OpenGameAsync(uint appId)
        {
            App.LogSteamDiagnostic(appId, $"open-game-enter hub={_isHubWindow} busy={_openingGame} closing={_isClosing} draining={_drainingAsf}");
            if (appId == 0 || _isHubWindow || _openingGame || _isClosing || _drainingAsf) return false;
            _activeAppId = appId;
            _lastStatsReceived = false;
            _gameAccess = null;
            _showSchemaMissingWarning = false;
            _activeGameName = _library.FirstOrDefault(x => x.AppId == appId)?.Name ?? ("AppID " + appId);
            LoadAchievementsFromSchema(appId);
            _statusText = "AppID " + appId + " • " + _activeGameName;
            SendState();
            SendAchievements();
            SendTimeline();
            if (!_bulkWorkerMode && string.IsNullOrWhiteSpace(_workerPlanPath)) _ = LoadGlobalRarityAsync(appId);
            // The workers fetch live stats inside their write operation.
            if (_bulkWorkerMode || !string.IsNullOrWhiteSpace(_workerPlanPath)) return true;

            App.LogSteamDiagnostic(appId, "open-game-route-live-stats");
            bool opened = await RunGameOperationAsync(() => Task.FromResult(true), interactiveConsent: false);
            if (!opened && !_isClosing && _activeAppId == appId)
            {
                _statusText = $"AppID {appId} • {_activeGameName} • Статистика Steam недоступна. Нажмите «Steam ↻», чтобы повторить запрос.";
                SendState();
                SendAchievements();
                SendTimeline();
            }
            return opened;
        }

        private async Task<bool> RunGameOperationAsync(Func<Task<bool>> operation, bool interactiveConsent = true)
        {
            if (_isHubWindow || _activeAppId == 0 || _openingGame || _isClosing || _drainingAsf) return false;
            _openingGame = true;
            bool result = false;
            try
            {
                ulong account = ReadGameAccount();
                if (account == 0) return false;
                string accountKey = account.ToString(CultureInfo.InvariantCulture);
                using (var lifetime = CancellationTokenSource.CreateLinkedTokenSource(_asfLifetime.Token,
                    _steamId == 0 ? CancellationToken.None : _steamAccountLifetime.Token))
                {
                    bool mayPrompt = interactiveConsent && !_bulkWorkerMode && string.IsNullOrEmpty(_workerPlanPath);
                    var workers = FindGameTimeWorkerProcesses(accountKey);
                    if (SteamSessionPolicy.Evaluate(workers.Count == 0 ? SteamActivityKind.None : SteamActivityKind.GameTime,
                        mayPrompt ? SteamActivityKind.Achievements : SteamActivityKind.Scheduler) == SteamAdmission.ConfirmRelease)
                    {
                        if (!mayPrompt || !ConfirmSteamSwitch()) return false;
                        var exits = await Task.WhenAll(workers.Select(process =>
                            WaitForSteamGameProcessExitAsync(accountKey, process, lifetime.Token, signalOnly: true)));
                        if (exits.Any(exited => !exited)) throw new SteamSessionReleaseException();
                    }

                    Task<ActivityResult> Run(bool approved, CancellationToken token) =>
                        _asfIntegration.RunCoordinatedSamAsync(accountKey, (verify, operationToken) =>
                            Dispatcher.InvokeAsync(async () =>
                            {
                                if (account != ReadGameAccount() || FindGameTimeWorkerProcesses(accountKey).Count != 0)
                                    throw new SteamSessionReleaseException();
                                result = await RunGameClientAsync(account, verify, operationToken, operation);
                            }).Task.Unwrap(), approved, token);

                    _asfOperation = Run(false, lifetime.Token);
                    var status = await _asfOperation;
                    if (status == ActivityResult.ConfirmationRequired)
                    {
                        if (!mayPrompt || !ConfirmSteamSwitch()) return false;
                        using (var wait = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token))
                        {
                            _steamSwitchWait = wait;
                            _canCancelSteamSwitch = true;
                            PostActivity(AsfIntegration.BuildActivity(accountKey, new AsfIntegration.AuthPrompt(),
                                true, _steamConnected, null, false, "toSam", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), null));
                            try
                            {
                                _asfOperation = Run(true, wait.Token);
                                status = await _asfOperation;
                            }
                            catch (OperationCanceledException) when (wait.IsCancellationRequested) { return false; }
                            finally { _canCancelSteamSwitch = false; _steamSwitchWait = null; }
                        }
                    }
                    if (status != ActivityResult.Completed && interactiveConsent)
                        SendToast("error", AsfGameError(status));
                    return status == ActivityResult.Completed && result;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Steam / ASF: " + ex.GetType().Name);
                if (!_isClosing && !_drainingAsf)
                {
                    if (ex is OperationCanceledException && _asfIntegration.IsFarmModeSelected(AsfAccountKey))
                        SendToast("info", "Операция SAM завершена для переключения на ASF.");
                    else SendToast("error", ex is Sam.SteamActivity.SteamSessionReleaseException
                        ? "Не удалось освободить Steam после операции SAM." :
                          "Операция Steam прервана. Проверьте соединение и состояние ASF.");
                }
                return false;
            }
            finally
            {
                _asfOperation = null;
                _openingGame = false;
            }

        }

        private bool ConfirmSteamSwitch()
        {
            var dialog = new Window
            {
                Owner = this, Title = "Steam", Width = 430, SizeToContent = SizeToContent.Height,
                ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false
            };
            var content = new System.Windows.Controls.StackPanel { Margin = new Thickness(20) };
            content.Children.Add(new System.Windows.Controls.TextBlock
            {
                Text = AsfPageText("Сейчас выполняется другая операция Steam. Одновременное выполнение этих операций недоступно. Продолжение приведёт к остановке текущей операции.",
                    "Another Steam operation is running. Continuing will stop the current operation."),
                TextWrapping = TextWrapping.Wrap
            });
            var buttons = new System.Windows.Controls.StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 16, 0, 0)
            };
            buttons.Children.Add(new System.Windows.Controls.Button
            {
                Content = AsfPageText("Отмена", "Cancel"), IsCancel = true, MinWidth = 92, Margin = new Thickness(0, 0, 8, 0)
            });
            var confirm = new System.Windows.Controls.Button { Content = AsfPageText("Переключиться", "Switch"), MinWidth = 110 };
            confirm.Click += (sender, args) => dialog.DialogResult = true;
            buttons.Children.Add(confirm);
            content.Children.Add(buttons);
            dialog.Content = content;
            return dialog.ShowDialog() == true;
        }

        private ulong ReadGameAccount()
        {
            // The hub passes its already-verified Steam64 ID to child windows.
            // Initializing a second Client with AppID 0 here poisons the game
            // process's Steamworks AppID context and causes appID mismatch.
            return _steamId > 0 ? _steamId : _startupSteamAccountId;
        }

        private async Task<bool> RunGameClientAsync(ulong? account, Func<CancellationToken, Task> verify,
            CancellationToken token, Func<Task<bool>> operation)
        {
            token.ThrowIfCancellationRequested();
            if (verify != null) await verify(token);
            token.ThrowIfCancellationRequested();
            string previousAppId = Environment.GetEnvironmentVariable("SteamAppId", EnvironmentVariableTarget.Process);
            string previousGameId = Environment.GetEnvironmentVariable("SteamGameId", EnvironmentVariableTarget.Process);
            _canCancelSteamSwitch = false;
            _gameScope = true;
            PostActivity(AsfIntegration.BuildActivity(AsfAccountKey, new AsfIntegration.AuthPrompt(), false,
                _steamConnected, null, true, null, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), null));
            _gameDisposalFailed = false;
            _gameToken = token;
            _verifyGameScope = verify;
            try
            {
                await OpenGameCoreAsync(_activeAppId, account);
                token.ThrowIfCancellationRequested();
                return CanWriteSteamStats() && _lastStatsReceived && await operation();
            }
            finally
            {
                DisposeSteamClient();
                _gameScope = false;
                _verifyGameScope = null;
                Environment.SetEnvironmentVariable("SteamAppId", previousAppId, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("SteamGameId", previousGameId, EnvironmentVariableTarget.Process);
                if (_gameDisposalFailed) throw new Sam.SteamActivity.SteamSessionReleaseException();
            }
        }
        private string AsfGameError(Sam.SteamActivity.ActivityResult status)
        {
            bool english = string.Equals(_settings.Language, "english", StringComparison.OrdinalIgnoreCase);
            switch (status)
            {
                case Sam.SteamActivity.ActivityResult.Unbound:
                    return english ? "Bind this Steam account to an ASF bot in Settings." : "Привяжите текущий аккаунт Steam к боту ASF в настройках.";
                case Sam.SteamActivity.ActivityResult.Busy:
                    return english ? "The Steam session or ASF bot is busy." : "Сессия Steam или бот ASF заняты.";
                case Sam.SteamActivity.ActivityResult.StopFailed:
                    return english ? "ASF rejected the stop command." : "ASF отклонил команду остановки. Операция SAM не началась.";
                case Sam.SteamActivity.ActivityResult.RecoveryRequired:
                    return english ? "A Steam session was interrupted. Check recovery and ASF diagnostics before retrying." :
                        "Сессия Steam была прервана. Проверьте восстановление и диагностику ASF перед повтором.";
                case Sam.SteamActivity.ActivityResult.Completed:
                    return english ? "The Steam session did not open." : "Сессия Steam не открылась.";
                default:
                    return english ? "ASF disconnection could not be confirmed." : "Не удалось подтвердить отключение бота ASF.";
            }
        }

        private async Task OpenGameCoreAsync(uint appId, ulong? expectedAccount)
        {
            App.LogSteamDiagnostic(appId, $"steam-core-enter process={Process.GetCurrentProcess().ProcessName}");
            if (!IsSteamClientRunning())
            {
                _steamConnected = false;
                _steamId = 0;
                _statusText = "Steam не запущен";
                SendState();
                SendToast("error", "Для открытия окна достижений запустите клиент Steam.");
                return;
            }
            _activeAppId = appId;
            _lastStatsReceived = false;
            _gameAccess = null;
            _statsCallbackResult = null;
            bool achievementStatsReceived = false;

            var libEntry = _library.FirstOrDefault(x => x.AppId == appId);
            _activeGameName = (libEntry != null && !string.IsNullOrWhiteSpace(libEntry.Name) && !libEntry.Name.StartsWith("App "))
                ? libEntry.Name
                : ("AppID " + appId);
            _statusText = $"Подключение к игре (AppID {appId})...";

            try
            {
                InitializeSteamForGame(appId);
                App.LogSteamDiagnostic(appId, "steam-client-initialized accountMatched=" +
                    (!expectedAccount.HasValue || _steamId == expectedAccount.Value));
                if (expectedAccount.HasValue && _steamId != expectedAccount.Value)
                {
                    DisposeSteamClient();
                    throw new InvalidOperationException("Steam account changed.");
                }
                _reservedSteamAccount = expectedAccount;
                if (_steamId == 0 || _steamClient?.SteamApps008 == null)
                    throw new InvalidOperationException("Steam не подтвердил текущий аккаунт.");
                _gameAccess = _steamClient.SteamApps008.IsSubscribedApp(appId);
                App.LogSteamDiagnostic(appId, "subscription-check access=" + _gameAccess);
                if (_gameAccess != true)
                {
                    _showSchemaMissingWarning = false;
                    SendToast("warn", "У текущего аккаунта нет действующего права доступа к этой игре.");
                    SendState();
                    return;
                }
                if (string.IsNullOrEmpty(_activeGameName) || _activeGameName.StartsWith("AppID "))
                {
                    try
                    {
                        string appName = _steamClient.SteamApps001.GetAppData(appId, "name");
                        if (!string.IsNullOrWhiteSpace(appName)) _activeGameName = appName;
                    }
                    catch { }
                }


                if (_steamClient?.SteamUserStats != null && _steamId > 0)
                {
                    try
                    {
                        if (_statsTcs == null) throw new InvalidOperationException("Steam callback не зарегистрирован.");
                        var request = _steamClient.SteamUserStats.RequestUserStats(_steamId);
                        App.LogSteamDiagnostic(appId, "request-user-stats handle=" + request +
                            " schemaExists=" + (!string.IsNullOrEmpty(_schemaPath) && File.Exists(_schemaPath)));
                        if (request == CallHandle.Invalid) throw new InvalidOperationException("Steam отклонил RequestUserStats.");
                        Task<bool> received = _statsTcs.Task;
                        Task timeout = Task.Delay(_schemaMissing ? 15000 : 4000, _gameToken);
                        if (await Task.WhenAny(received, timeout) != received)
                        {
                            _gameToken.ThrowIfCancellationRequested();
                            App.LogSteamDiagnostic(appId, "request-user-stats-no-callback");
                            throw new TimeoutException("Steam не подтвердил запрос статистики игры.");
                        }
                        achievementStatsReceived = await received && CanWriteSteamStats();
                        App.LogSteamDiagnostic(appId, "request-user-stats-completed accepted=" + achievementStatsReceived);
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (TimeoutException ex)
                    {
                        App.LogError("SteamRequestUserStats", ex);
                        App.LogSteamDiagnostic(appId, "request-user-stats-timeout");
                        SendToast("error", "Steam не подтвердил открытие сессии для этой игры. Схема достижений пока не проверена.");
                    }
                    catch (Exception ex)
                    {
                        App.LogError("SteamRequestUserStats", ex);
                        App.LogSteamDiagnostic(appId, "request-user-stats-failed type=" + ex.GetType().Name);
                    }
                }

                _showSchemaMissingWarning = _gameAccess == true && _schemaMissing && _statsCallbackResult == 1;
                if (achievementStatsReceived && !_schemaMissing) RefreshUnlockedStatesFromSteam();
                else if (!achievementStatsReceived && _statsCallbackResult.HasValue)
                    SendToast("error", "Steam не вернул статистику игры (код " + _statsCallbackResult.Value + ").");
            }
            catch (Exception ex)
            {
                App.LogError("OpenGameAsync", ex);
                if (expectedAccount.HasValue) DisposeSteamClient();
                SendToast("error", "Ошибка подключения к AppID " + appId + ": " + ex.Message);
            }

            _lastStatsReceived = achievementStatsReceived;
            App.LogSteamDiagnostic(appId, "open-game-finished statsReceived=" + achievementStatsReceived +
                " callbackResult=" + (_statsCallbackResult.HasValue ? _statsCallbackResult.Value.ToString(CultureInfo.InvariantCulture) : "none") +
                " schemaMissing=" + _schemaMissing + " achievementCount=" + _allItems.Count +
                " unlockedCount=" + _allItems.Count(item => item.IsAlreadyUnlocked));
            if (achievementStatsReceived) UpdateLibraryAchievementSnapshot(appId);
            _statusText = $"AppID {_activeAppId} • {_activeGameName}";
            SendState();
            SendAchievements();
            SendTimeline();

        }

        private Dictionary<uint, int> ReadLocalSchemaAchievementCounts(IEnumerable<uint> appIds)
        {
            var counts = new Dictionary<uint, int>();
            string steamPath = GetSteamInstallPath();
            if (string.IsNullOrEmpty(steamPath)) return counts;
            string statsPath = Path.Combine(steamPath, "appcache", "stats");
            if (!Directory.Exists(statsPath)) return counts;

            foreach (uint appId in appIds.Distinct())
            {
                string path = Path.Combine(statsPath, $"UserGameStatsSchema_{appId}.bin");
                if (!File.Exists(path)) continue;
                try
                {
                    var parsed = new List<AchievementItem>();
                    CollectAchievementsRecursive(SimpleVdfNode.LoadBinary(path), parsed);
                    counts[appId] = parsed.Count;
                }
                catch (Exception ex)
                {
                    App.LogError("ReadLocalSchemaAchievementCounts " + appId, ex);
                }
            }
            return counts;
        }

        private void LoadAchievementsFromSchema(uint appId)
        {
            _allItems.Clear();
            _schemaMissing = true;
            _schemaPath = "";

            string steamPath = GetSteamInstallPath();
            if (string.IsNullOrEmpty(steamPath)) return;

            string path = Path.Combine(steamPath, "appcache", "stats", $"UserGameStatsSchema_{appId}.bin");
            _schemaPath = path;
            if (!File.Exists(path)) return;

            try
            {
                var root = SimpleVdfNode.LoadBinary(path);
                var parsed = new List<AchievementItem>();
                CollectAchievementsRecursive(root, parsed);

                int idx = 0;
                foreach (var item in parsed)
                {
                    item.SchemaIndex = idx++;
                    item.ApplyLanguage(_settings.Language);

                    if (item.Name == item.Id && _steamClient?.SteamUserStats != null)
                    {
                        try
                        {
                            string attrName = _steamClient.SteamUserStats.GetAchievementDisplayAttribute(item.Id, "name");
                            if (!string.IsNullOrEmpty(attrName)) item.Name = attrName;
                        }
                        catch { }
                    }
                    if (string.IsNullOrEmpty(item.Description) && _steamClient?.SteamUserStats != null)
                    {
                        try
                        {
                            string attrDesc = _steamClient.SteamUserStats.GetAchievementDisplayAttribute(item.Id, "desc");
                            if (!string.IsNullOrEmpty(attrDesc)) item.Description = attrDesc;
                        }
                        catch { }
                    }

                    item.HasConfirmedState = false;
                    item.IsAlreadyUnlocked = false;
                    item.StatusText = "Состояние недоступно";
                    item.StatusKind = "unknown";
                    _allItems.Add(item);
                }
                _schemaMissing = parsed.Count == 0;
                ApplyCachedAchievementStates(appId);
            }
            catch (Exception ex)
            {
                App.LogError("LoadAchievementsFromSchema", ex);
            }
        }

        private void ApplyCachedAchievementStates(uint appId)
        {
            var game = _library.FirstOrDefault(entry => entry.AppId == appId);
            if (game?.AchievementStates == null || game.AchievementStates.Count == 0)
                return;

            foreach (var item in _allItems)
            {
                bool unlocked;
                if (!game.AchievementStates.TryGetValue(item.Id, out unlocked))
                {
                    var state = game.AchievementStates.FirstOrDefault(pair =>
                        string.Equals(pair.Key, item.Id, StringComparison.OrdinalIgnoreCase));
                    if (state.Key == null) continue;
                    unlocked = state.Value;
                }
                item.HasConfirmedState = true;
                item.IsAlreadyUnlocked = unlocked;
                item.StatusText = unlocked ? "Открыто" : "Закрыто";
                item.StatusKind = unlocked ? "unlocked" : "locked";
            }
        }

        private void CollectAchievementsRecursive(SimpleVdfNode node, List<AchievementItem> list)
        {
            if (node == null) return;

            var bitsNode = node["bits"];
            if (bitsNode.Children.Count > 0)
            {
                foreach (var ach in bitsNode.Children)
                {
                    string apiName = ach["name"].AsString("");
                    if (string.IsNullOrEmpty(apiName) || list.Any(x => x.Id.Equals(apiName, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    var display = ach["display"];
                    list.Add(new AchievementItem
                    {
                        Id = apiName,
                        IsHidden = display["hidden"].AsInt(0) == 1,
                        IconNormal = display["icon"].AsString(""),
                        IconLocked = display["icon_gray"].AsString(""),
                        LocalizedNames = ExtractLangMap(display["name"]),
                        LocalizedDescs = ExtractLangMap(display["desc"])
                    });
                }
            }

            foreach (var child in node.Children)
                CollectAchievementsRecursive(child, list);
        }

        private Dictionary<string, string> ExtractLangMap(SimpleVdfNode node)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (node == null) return dict;

            if (node.Children.Count == 0)
            {
                string val = node.AsString("");
                if (!string.IsNullOrEmpty(val)) dict["english"] = val;
                return dict;
            }

            foreach (var child in node.Children)
            {
                string val = child.AsString("");
                if (!string.IsNullOrEmpty(val))
                    dict[child.Name] = val;
            }
            return dict;
        }

        private async Task LoadGlobalRarityAsync(uint appId)
        {
            var requestCts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            try { _rarityRequestCts?.Cancel(); } catch { }
            _rarityRequestCts = requestCts;
            try
            {
                string url = $"https://api.steampowered.com/ISteamUserStats/GetGlobalAchievementPercentagesForApp/v0002/?gameid={appId}";
                using (var response = await _http.GetAsync(url, HttpCompletionOption.ResponseContentRead, requestCts.Token))
                {
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                var root = _json.Deserialize<Dictionary<string, object>>(json);

                object apObj;
                object listObj;
                Dictionary<string, object> apDict = null;
                ArrayList list = null;

                if (root != null &&
                    root.TryGetValue("achievementpercentages", out apObj) &&
                    (apDict = apObj as Dictionary<string, object>) != null &&
                    apDict.TryGetValue("achievements", out listObj) &&
                    (list = listObj as ArrayList) != null)
                {
                    foreach (object entryObj in list)
                    {
                        requestCts.Token.ThrowIfCancellationRequested();
                        var entry = entryObj as Dictionary<string, object>;
                        if (entry == null) continue;
                        string name = GetString(entry, "name");
                        if (double.TryParse(GetString(entry, "percent"), NumberStyles.Any, CultureInfo.InvariantCulture, out double pct))
                        {
                            var item = _allItems.FirstOrDefault(x => string.Equals(x.Id, name, StringComparison.OrdinalIgnoreCase));
                            if (item != null) item.GlobalPercent = pct;
                        }
                    }
                }
            }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { App.LogError("LoadGlobalRarityAsync", ex); }
            finally
            {
                if (!_isClosing && _activeAppId == appId && !requestCts.IsCancellationRequested)
                    SendAchievements();
                if (ReferenceEquals(_rarityRequestCts, requestCts)) _rarityRequestCts = null;
                requestCts.Dispose();
            }
        }

        private List<uint> ScanLocalConfigAppIds(Dictionary<uint, LibraryGameEntry> localGames)
        {
            var ids = new HashSet<uint>();
            try
            {
                string steamPath = GetSteamInstallPath();
                if (string.IsNullOrEmpty(steamPath)) return ids.ToList();

                string userdataDir = Path.Combine(steamPath, "userdata");
                if (!Directory.Exists(userdataDir)) return ids.ToList();

                var userDirs = new List<string>();
                if (_steamId > 0)
                {
                    uint acc32 = (uint)(_steamId - 76561197960265728UL);
                    string exactDir = Path.Combine(userdataDir, acc32.ToString(CultureInfo.InvariantCulture));
                    if (Directory.Exists(exactDir)) userDirs.Add(exactDir);
                }
                if (userDirs.Count == 0) return ids.ToList();

                foreach (string udir in userDirs)
                {
                    uint currentAccountId = _steamId > 76561197960265728UL ? (uint)(_steamId - 76561197960265728UL) : 0;
                    bool isCurrentUserConfig = currentAccountId > 0 && string.Equals(Path.GetFileName(udir), currentAccountId.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase);
                    string localCfg = Path.Combine(udir, "config", "localconfig.vdf");
                    if (!File.Exists(localCfg)) continue;

                    string text = File.ReadAllText(localCfg);
                    int appsIdx = text.IndexOf("\"Apps\"", StringComparison.OrdinalIgnoreCase);
                    if (appsIdx < 0) continue;

                    int braceStart = text.IndexOf('{', appsIdx);
                    if (braceStart < 0) continue;

                    int depth = 0;
                    int pos = braceStart;
                    while (pos < text.Length)
                    {
                        char c = text[pos];
                        if (c == '{') depth++;
                        else if (c == '}')
                        {
                            depth--;
                            if (depth == 0) break;
                        }
                        else if (depth == 1 && c == '"')
                        {
                            int endQuote = text.IndexOf('"', pos + 1);
                            if (endQuote > pos + 1)
                            {
                                string key = text.Substring(pos + 1, endQuote - pos - 1);
                                if (uint.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint id) && id > 0)
                                {
                                    ids.Add(id);
                                    int blockStart = text.IndexOf('{', endQuote + 1);
                                    if (blockStart > endQuote)
                                    {
                                        int blockEnd = FindMatchingVdfBrace(text, blockStart);
                                        if (blockEnd > blockStart)
                                        {
                                            string appBlock = text.Substring(blockStart + 1, blockEnd - blockStart - 1);
                                            var localGame = new LibraryGameEntry { AppId = id };
                                            var playtimeMatch = Regex.Match(appBlock, "\\\"Playtime\\\"\\s+\\\"(?<value>\\d+)\\\"", RegexOptions.IgnoreCase);
                                            if (playtimeMatch.Success && int.TryParse(playtimeMatch.Groups["value"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int minutes))
                                                localGame.PlaytimeMinutes = minutes;
                                            var lastPlayedMatch = Regex.Match(appBlock, "\\\"LastPlayed\\\"\\s+\\\"(?<value>\\d+)\\\"", RegexOptions.IgnoreCase);
                                            if (lastPlayedMatch.Success && long.TryParse(lastPlayedMatch.Groups["value"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long unixSeconds) && unixSeconds > 0)
                                            {
                                                try
                                                {
                                                    DateTime lastPlayed = DateTimeOffset.FromUnixTimeSeconds(unixSeconds).UtcDateTime;
                                                    if (lastPlayed.Year >= 2000 && lastPlayed <= DateTime.UtcNow.AddDays(1))
                                                        localGame.LastPlayed = lastPlayed;
                                                }
                                                catch (ArgumentOutOfRangeException) { }
                                            }
                                            if (isCurrentUserConfig && (localGame.PlaytimeMinutes.HasValue || localGame.LastPlayed.HasValue))
                                                localGames[id] = localGame;
                                        }
                                    }
                                }
                                pos = endQuote;
                            }
                        }
                        pos++;
                    }
                }
            }
            catch (Exception ex)
            {
                App.LogError("ScanLocalConfigAppIds", ex);
            }
            return ids.ToList();
        }

        private static int FindMatchingVdfBrace(string text, int openBrace)
        {
            int depth = 0;
            bool quoted = false;
            bool escaped = false;
            for (int i = openBrace; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (escaped) escaped = false;
                    else if (c == '\\') escaped = true;
                    else if (c == '\"') quoted = false;
                    continue;
                }
                if (c == '\"') quoted = true;
                else if (c == '{') depth++;
                else if (c == '}' && --depth == 0) return i;
            }
            return -1;
        }

        private async Task SyncLibraryAsync()
        {
            if (_syncGate.CurrentCount == 0) return;
            EnsureLibrarySession();
            if (!HasCurrentAccountData || _steamClient?.SteamApps008 == null)
            {
                App.LogSteamDiagnostic(0, "library-unavailable account=" + HasCurrentAccountData + " apps=" + (_steamClient?.SteamApps008 != null));
                SendToast("warn", "Не удалось определить текущий аккаунт Steam.");
                return;
            }
            if (!await _syncGate.WaitAsync(0)) return;
            var requestCts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            _librarySyncCts = requestCts;
            PostJson(new { type = "libraryBusy", busy = true });
            ulong account = _dataAccount;
            Client steamClient = _steamClient;
            try
            {
                _statusText = "Синхронизация библиотеки...";
                SendState();

                var byAppId = new Dictionary<uint, LibraryGameEntry>();
                foreach (var g in TryReadJson<List<LibraryGameEntry>>(_libraryCachePath) ?? _library)
                {
                    if (g == null || g.AppId == 0) continue;
                    byAppId[g.AppId] = g;
                }
                requestCts.Token.ThrowIfCancellationRequested();

                var localConfigGames = new Dictionary<uint, LibraryGameEntry>();
                var candidateIds = new HashSet<uint>(await Task.Run(() => ScanLocalConfigAppIds(localConfigGames), requestCts.Token));
                requestCts.Token.ThrowIfCancellationRequested();
                candidateIds.UnionWith(byAppId.Keys);
                App.LogSteamDiagnostic(0, "library-start local=" + candidateIds.Count);
                bool catalogLoaded = false;

                try
                {
                    using (var response = await _http.GetAsync("https://gib.me/sam/games.xml", HttpCompletionOption.ResponseContentRead, requestCts.Token))
                    {
                        response.EnsureSuccessStatusCode();
                        string xml = await response.Content.ReadAsStringAsync();
                        var ids = await Task.Run(() => XDocument.Parse(xml).XPathSelectElements("/games/game")
                            .Select(el => uint.TryParse(el.Value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint id) ? id : 0)
                            .Where(id => id > 0).ToArray(), requestCts.Token);
                        candidateIds.UnionWith(ids);
                        catalogLoaded = ids.Length > 0;
                    }
                }
                catch (OperationCanceledException) when (requestCts.IsCancellationRequested) { throw; }
                catch (OperationCanceledException)
                {
                    App.LogSteamDiagnostic(0, "library-catalog-timeout using-local-candidates");
                }
                catch (Exception ex)
                {
                    App.LogError("SyncLibraryAsync games.xml", ex);
                    App.LogSteamDiagnostic(0, "library-catalog-unavailable error=" + ex.GetType().Name);
                }

                if (_activeAppId == 0)
                {
                    try
                    {
                        if (steamClient?.SteamApps008 != null && candidateIds.Count > 0)
                        {
                            int checkedCount = 0;
                            var progressClock = Stopwatch.StartNew();
                            var slice = Stopwatch.StartNew();
                            foreach (uint id in candidateIds.OrderBy(x => x))
                            {
                                requestCts.Token.ThrowIfCancellationRequested();
                                bool sub = false;
                                if (_steamClient != steamClient || _steamId != account) throw new OperationCanceledException();
                                sub = steamClient.SteamApps008.IsSubscribedApp(id);
                                if (!sub) byAppId.Remove(id);
                                if (sub)
                                {
                                    string name = null;
                                    try { name = steamClient.SteamApps001?.GetAppData(id, "name"); } catch { }
                                    if (byAppId.TryGetValue(id, out var existing))
                                    {
                                        existing.IsOwned = true;
                                        if (!string.IsNullOrWhiteSpace(name) && !name.StartsWith("App ")) existing.Name = name;
                                    }
                                    else
                                    {
                                        byAppId[id] = new LibraryGameEntry
                                        {
                                            AppId = id,
                                            Name = string.IsNullOrWhiteSpace(name) ? ("AppID " + id) : name,
                                            IsOwned = true
                                        };
                                    }
                                }

                                checkedCount++;
                                if (progressClock.ElapsedMilliseconds >= 250)
                                {
                                    progressClock.Restart();
                                    _statusText = $"Проверка игр Steam: {checkedCount}/{candidateIds.Count}...";
                                    SendState();
                                }
                                if (slice.ElapsedMilliseconds >= 25)
                                {
                                    await Dispatcher.Yield(DispatcherPriority.Background);
                                    slice.Restart();
                                }
                            }
                        }
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        App.LogError("SyncLibraryAsync IsSubscribedApp", ex);
                        throw;
                    }
                }

                foreach (var entry in byAppId.Values) entry.IsInstalled = false;
                string steamPath = GetSteamInstallPath();
                if (!string.IsNullOrEmpty(steamPath))
                {
                    var appsDirs = new List<string>();
                    string mainApps = Path.Combine(steamPath, "steamapps");
                    if (Directory.Exists(mainApps)) appsDirs.Add(mainApps);

                    string libVdf = Path.Combine(mainApps, "libraryfolders.vdf");
                    if (File.Exists(libVdf))
                    {
                        try
                        {
                            string vdfText = File.ReadAllText(libVdf);
                            foreach (Match m in Regex.Matches(vdfText, @"""path""\s+""([^""]+)"""))
                            {
                                string folder = m.Groups[1].Value.Replace("\\\\", "\\").Replace('/', '\\');
                                string dir = Path.Combine(folder, "steamapps");
                                if (Directory.Exists(dir) && !appsDirs.Contains(dir, StringComparer.OrdinalIgnoreCase))
                                    appsDirs.Add(dir);
                            }
                        }
                        catch { }
                    }

                    foreach (string appsDir in appsDirs)
                    {
                        requestCts.Token.ThrowIfCancellationRequested();
                        foreach (string acf in Directory.GetFiles(appsDir, "appmanifest_*.acf"))
                        {
                            requestCts.Token.ThrowIfCancellationRequested();
                            try
                            {
                                string txt = File.ReadAllText(acf, Encoding.UTF8);
                                var idMatch = Regex.Match(txt, "\"appid\"\\s+\"(\\d+)\"");
                                var nameMatch = Regex.Match(txt, "\"name\"\\s+\"([^\"]+)\"");
                                if (idMatch.Success && uint.TryParse(idMatch.Groups[1].Value, out uint id) && id > 0)
                                {
                                    if (!byAppId.TryGetValue(id, out var entry))
                                    {
                                        if (!steamClient.SteamApps008.IsSubscribedApp(id)) continue;
                                        entry = new LibraryGameEntry { AppId = id };
                                        byAppId[id] = entry;
                                    }
                                    entry.IsInstalled = true;
                                    entry.IsOwned = true;
                                    if (nameMatch.Success && !string.IsNullOrWhiteSpace(nameMatch.Groups[1].Value))
                                        entry.Name = nameMatch.Groups[1].Value.Trim();
                                }
                            }
                            catch { }
                        }
                    }
                }

                foreach (var localGame in localConfigGames)
                {
                    requestCts.Token.ThrowIfCancellationRequested();
                    if (!byAppId.TryGetValue(localGame.Key, out var entry)) continue;
                    if (localGame.Value.PlaytimeMinutes.HasValue) entry.PlaytimeMinutes = localGame.Value.PlaytimeMinutes;
                    if (localGame.Value.LastPlayed.HasValue) entry.LastPlayed = localGame.Value.LastPlayed;
                }

                var schemaAchievementCounts = await Task.Run(() => ReadLocalSchemaAchievementCounts(byAppId.Keys), requestCts.Token);
                foreach (var entry in byAppId.Values)
                {
                    if (schemaAchievementCounts.TryGetValue(entry.AppId, out int achievementTotal))
                        entry.AchievementsTotal = achievementTotal;
                }

                requestCts.Token.ThrowIfCancellationRequested();
                if (!IsSteamClientRunning() || _dataAccount != account || _steamId != account || _steamClient != steamClient || steamClient.SteamUser.GetSteamId() != account)
                    throw new OperationCanceledException(requestCts.Token);

                _gameTimeLibraryDirty = true;
                _library.Clear();
                _library.AddRange(byAppId.Values);
                _libraryPartial = !catalogLoaded;
                App.LogSteamDiagnostic(0, "library-finish catalog=" + catalogLoaded + " candidates=" + candidateIds.Count + " owned=" + _library.Count);
                SaveLibraryCache();

                _statusText = catalogLoaded
                    ? $"Библиотека обновлена ({_library.Count} игр)"
                    : AsfPageText(
                        $"Загружены локальные данные Steam ({_library.Count} игр). Каталог недоступен. Повторите синхронизацию позже.",
                        $"Loaded local Steam data ({_library.Count} games). The catalog is unavailable. Try syncing again later.");
                SendLibrary();
                SendState();
                if (catalogLoaded) SendToast("success", "Синхронизировано игр: " + _library.Count);
                else SendToast("warn", _statusText);
            }
            catch (OperationCanceledException)
            {
                App.LogSteamDiagnostic(0, "library-cancelled accountChanged=" + (_steamId != account) + " contextChanged=" + (_steamClient != steamClient));
                if (!_isClosing && IsSteamClientRunning())
                {
                    _statusText = "Синхронизация отменена";
                    SendState();
                }
            }
            catch (Exception ex)
            {
                App.LogError("SyncLibraryAsync", ex);
                if (!_isClosing)
                {
                    _statusText = "Не удалось синхронизировать библиотеку Steam";
                    SendState();
                }
            }
            finally
            {
                if (ReferenceEquals(_librarySyncCts, requestCts)) _librarySyncCts = null;
                requestCts.Dispose();
                _syncGate.Release();
                PostJson(new { type = "libraryBusy", busy = false });
            }
        }

        private static string GetSteamInstallPath()
        {
            string p = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string
                     ?? Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", null) as string
                     ?? Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam", "InstallPath", null) as string;
            return p?.Replace('/', '\\');
        }

        private T TryReadJson<T>(string path)
        {
            if (!File.Exists(path)) return default(T);

            try
            {
                return _json.Deserialize<T>(File.ReadAllText(path, Encoding.UTF8));
            }
            catch (Exception ex)
            {
                App.LogError("ReadJson " + Path.GetFileName(path), ex);
                return default(T);
            }
        }

        private bool TryWriteJson(string path, object value)
        {
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

                string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    File.WriteAllText(temporary, _json.Serialize(value), Utf8NoBom);
                    if (File.Exists(path)) File.Replace(temporary, path, null);
                    else File.Move(temporary, path);
                }
                finally { if (File.Exists(temporary)) File.Delete(temporary); }
                return true;
            }
            catch (Exception ex)
            {
                App.LogError("WriteJson " + Path.GetFileName(path), ex);
                return false;
            }
        }

        private void LoadSettings()
        {
            var loaded = TryReadJson<AppSettingsModel>(_settingsPath);
            if (loaded != null) _settings = loaded;
            if (string.IsNullOrWhiteSpace(_settings.SteamProfileInput) && !string.IsNullOrWhiteSpace(_settings.SteamProfile))
                _settings.SteamProfileInput = _settings.SteamProfile;
            if (_settings.SteamProfileInput == null) _settings.SteamProfileInput = "";
            if (_settings.SteamProfile == null) _settings.SteamProfile = _settings.SteamProfileInput;
            if (_profileStats != null && _profileStats.Status == "idle")
                _profileStats.ProfileInput = _settings.SteamProfileInput;
        }

        private bool SaveSettings()
        {
            if (TryWriteJson(_settingsPath, _settings)) return true;
            if (!_isClosing) SendToast("error", AsfPageText("Настройки не сохранены.", "Settings could not be saved."));
            return false;
        }

        private void LoadLibraryCache()
        {
            _libraryPartial = File.Exists(_libraryCachePath + ".partial");
            var loaded = TryReadJson<List<LibraryGameEntry>>(_libraryCachePath);
            if (loaded != null)
            {
                _gameTimeLibraryDirty = true;
                _library.Clear();
                _library.AddRange(loaded.Where(x => x != null && x.AppId > 0));
            }
        }

        private void SaveLibraryCache(uint changedAppId = 0)
        {
            if (!HasCurrentAccountData) return;
            using (var gate = new Mutex(false, @"Local\SamLibraryCache_" + _dataAccount))
            {
                try
                {
                    try { if (!gate.WaitOne(1500)) throw new TimeoutException(); }
                    catch (AbandonedMutexException) { }
                    try
                    {
                        var disk = TryReadJson<List<LibraryGameEntry>>(_libraryCachePath);
                        if (disk == null && File.Exists(_libraryCachePath) && changedAppId != 0) return;
                        var output = changedAppId == 0 ? _library : disk ?? new List<LibraryGameEntry>();
                        if (changedAppId != 0)
                        {
                            var updated = _library.First(x => x.AppId == changedAppId);
                            var target = output.FirstOrDefault(x => x.AppId == changedAppId);
                            if (target == null) return;
                            if (target.AchievementStatsUpdatedAt > updated.AchievementStatsUpdatedAt) return;
                            CopyAchievementSnapshot(updated, target);
                        }
                        else if (disk != null)
                        {
                            var current = _library.ToDictionary(x => x.AppId);
                            foreach (var prior in disk)
                                if (prior != null && current.TryGetValue(prior.AppId, out var item) &&
                                    prior.AchievementStatsUpdatedAt > (item.AchievementStatsUpdatedAt ?? DateTime.MinValue))
                                    CopyAchievementSnapshot(prior, item);
                        }
                        if (!TryWriteJson(_libraryCachePath, output)) throw new IOException();
                        if (changedAppId == 0)
                        {
                            string marker = _libraryCachePath + ".partial";
                            if (_libraryPartial) File.WriteAllText(marker, "1");
                            else if (File.Exists(marker)) File.Delete(marker);
                        }
                    }
                    finally { gate.ReleaseMutex(); }
                }
                catch (Exception ex)
                {
                    App.LogError("SaveLibraryCache", ex);
                    SendToast("warn", AsfPageText("Кэш библиотеки не сохранён.", "Library cache could not be saved."));
                }
            }
        }

        private static void CopyAchievementSnapshot(LibraryGameEntry source, LibraryGameEntry target)
        {
            target.AchievementStatsUpdatedAt = source.AchievementStatsUpdatedAt;
            target.AchievementStatsReliable = source.AchievementStatsReliable;
            target.AchievementsTotal = source.AchievementsTotal;
            target.AchievementsUnlocked = source.AchievementsUnlocked;
            target.AchievementStates = source.AchievementStates;
        }

        private void UpdateLibraryAchievementSnapshot(uint appId)
        {
            var game = _library.FirstOrDefault(entry => entry.AppId == appId);
            if (game == null || _schemaMissing) return;
            game.AchievementsTotal = _allItems.Count;
            var known = _allItems.Where(item => item.HasConfirmedState).ToList();
            game.AchievementsUnlocked = known.Count(item => item.IsAlreadyUnlocked);
            game.AchievementStatsReliable = known.Count == _allItems.Count;
            game.AchievementStates = known.ToDictionary(item => item.Id, item => item.IsAlreadyUnlocked,
                StringComparer.OrdinalIgnoreCase);
            game.AchievementStatsUpdatedAt = DateTime.UtcNow;
            SaveLibraryCache(appId);
            SendLibrary();
        }

        private async Task LoadProfileStatsAsync(string input)
        {
            if (!HasCurrentAccountData) return;
            string profileInput = (input ?? "").Trim();
            _profileInput = profileInput;
            TryWriteJson(Path.Combine(AccountDataRoot, "profile_input.json"), profileInput);

            try { _profileStatsCts?.Cancel(); } catch { }
            _profileStatsCts = null;
            _profileStats = new SteamProfileStats
            {
                ProfileInput = profileInput,
                Status = "loading",
                ErrorMessage = "Загружаем профиль Steam и список игр…"
            };
            SendProfileStats();
            SendState();

            if (profileInput.Length == 0)
            {
                SetProfileStatsStatus("input", "Введите SteamID64, ссылку на профиль Steam или имя профиля.");
                return;
            }

            var requestCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            _profileStatsCts = requestCts;
            try
            {
                string steamId = await ResolveSteamId64Async(profileInput, requestCts.Token);
                requestCts.Token.ThrowIfCancellationRequested();
                if (string.IsNullOrEmpty(steamId))
                {
                    SetProfileStatsStatus("notFound", "Не удалось разрешить профиль Steam по этому значению.");
                    return;
                }
                _profileStats.SteamId = steamId;

                bool apiLoaded = false;
                if (!string.IsNullOrEmpty(GetSteamApiKey()))
                {
                    try
                    {
                        apiLoaded = await TryLoadProfileStatsFromApiAsync(steamId, requestCts.Token);
                    }
                    catch (Exception)
                    {
                        apiLoaded = false;
                    }
                }
                requestCts.Token.ThrowIfCancellationRequested();
                if (apiLoaded)
                {
                    FinalizeProfileStats();
                    return;
                }

                string profileXml = await GetCommunityXmlAsync("https://steamcommunity.com/profiles/" + steamId + "/?xml=1", requestCts.Token);
                requestCts.Token.ThrowIfCancellationRequested();
                if (IsHtmlResponse(profileXml))
                {
                    SetProfileStatsStatus("private", "Steam вернул HTML вместо XML профиля. Профиль закрыт или данные XML недоступны.");
                    return;
                }

                XDocument profileDocument = XDocument.Parse(profileXml);
                string privacyState = GetXmlValue(profileDocument, "privacyState");
                _profileStats.Persona = GetXmlValue(profileDocument, "steamID");
                _profileStats.Avatar = GetXmlValue(profileDocument, "avatarFull");

                if (!string.Equals(privacyState, "public", StringComparison.OrdinalIgnoreCase))
                {
                    SetProfileStatsStatus("private", "Профиль закрыт настройками приватности Steam или данные профиля недоступны.");
                    return;
                }

                string gamesXml = await GetCommunityXmlAsync("https://steamcommunity.com/profiles/" + steamId + "/games/?tab=all&xml=1", requestCts.Token);
                requestCts.Token.ThrowIfCancellationRequested();
                if (IsHtmlResponse(gamesXml))
                {
                    SetProfileStatsStatus("private", "Список игр скрыт настройками приватности Steam или Steam вернул HTML вместо списка.");
                    return;
                }
                XDocument gamesDocument = XDocument.Parse(gamesXml);
                List<XElement> gameNodes = gamesDocument.Descendants()
                    .Where(node => string.Equals(node.Name.LocalName, "game", StringComparison.OrdinalIgnoreCase)).ToList();
                if (gameNodes.Count == 0)
                {
                    SetProfileStatsStatus("private", "Steam не вернул список игр. Он может быть скрыт настройками приватности или пуст.");
                    return;
                }

                _profileStats.Games = new List<SteamProfileGameStats>();
                foreach (XElement node in gameNodes)
                {
                    uint appId;
                    if (!uint.TryParse(GetXmlValue(node, "appID"), NumberStyles.Integer, CultureInfo.InvariantCulture, out appId) || appId == 0)
                        continue;
                    double hours;
                    int? minutes = null;
                    string hoursText = GetXmlValue(node, "hoursOnRecord");
                    if (double.TryParse(hoursText, NumberStyles.Float, CultureInfo.InvariantCulture, out hours) && hours >= 0 && !double.IsNaN(hours) && !double.IsInfinity(hours))
                        minutes = (int)Math.Round(hours * 60.0, MidpointRounding.AwayFromZero);
                    double recentHours;
                    int? recentMinutes = null;
                    string recentText = GetXmlValue(node, "hoursPlayed2Weeks");
                    if (double.TryParse(recentText, NumberStyles.Float, CultureInfo.InvariantCulture, out recentHours) && recentHours >= 0 && !double.IsNaN(recentHours) && !double.IsInfinity(recentHours))
                        recentMinutes = (int)Math.Round(recentHours * 60.0, MidpointRounding.AwayFromZero);
                    _profileStats.Games.Add(new SteamProfileGameStats
                    {
                        AppId = appId,
                        Name = GetXmlValue(node, "name"),
                        PlaytimeMinutes = minutes,
                        Playtime2WeeksMinutes = recentMinutes
                    });
                }

                if (_profileStats.Games.Count == 0)
                {
                    SetProfileStatsStatus("private", "Steam вернул пустой или недоступный список игр.");
                    return;
                }
                FinalizeProfileStats();
            }
            catch (OperationCanceledException)
            {
                if (!_isClosing)
                    SetProfileStatsStatus("unavailable", Volatile.Read(ref _steamProcessState) == 1
                        ? "Загрузка статистики отменена."
                        : "Клиент Steam закрыт; загрузка статистики остановлена.",
                        sendState: Volatile.Read(ref _steamProcessState) != 0);
            }
            catch (HttpRequestException ex)
            {
                App.LogError("LoadProfileStatsAsync HTTP", ex);
                bool privateResponse = ex.Message.IndexOf("403", StringComparison.OrdinalIgnoreCase) >= 0;
                bool notFound = ex.Message.IndexOf("404", StringComparison.OrdinalIgnoreCase) >= 0;
                SetProfileStatsStatus(privateResponse ? "private" : "unavailable", privateResponse
                    ? "Профиль или список игр закрыт настройками приватности Steam."
                    : notFound ? "Профиль Steam не найден." : "Не удалось получить данные Steam. Проверьте подключение и повторите попытку.");
            }
            catch (System.Xml.XmlException ex)
            {
                App.LogError("LoadProfileStatsAsync XML", ex);
                SetProfileStatsStatus("private", "Steam вернул пустой ответ или HTML вместо XML. Профиль или список игр скрыт либо недоступен.");
            }
            catch (Exception ex)
            {
                App.LogError("LoadProfileStatsAsync", ex);
                SetProfileStatsStatus("error", "Не удалось загрузить данные профиля Steam.");
            }
            finally
            {
                if (ReferenceEquals(_profileStatsCts, requestCts)) _profileStatsCts = null;
                requestCts.Dispose();
            }
        }

        private async Task<string> ResolveSteamId64Async(string input, CancellationToken cancellationToken)
        {
            string value = input.Trim();
            if (value.StartsWith("steamcommunity.com/", StringComparison.OrdinalIgnoreCase)
                || value.StartsWith("www.steamcommunity.com/", StringComparison.OrdinalIgnoreCase))
                value = "https://" + value;
            string numericProfileId = NormalizeSteamId64(value);
            if (numericProfileId != null) return numericProfileId;

            string vanity = value;
            if (Uri.TryCreate(value, UriKind.Absolute, out Uri uri))
            {
                if (!string.Equals(uri.Host, "steamcommunity.com", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(uri.Host, "www.steamcommunity.com", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Укажите профиль на steamcommunity.com.");
                string[] segments = uri.AbsolutePath.Trim('/').Split('/');
                if (segments.Length >= 2 && string.Equals(segments[0], "profiles", StringComparison.OrdinalIgnoreCase))
                {
                    numericProfileId = NormalizeSteamId64(segments[1]);
                    if (numericProfileId != null) return numericProfileId;
                }
                if (segments.Length >= 2 && string.Equals(segments[0], "id", StringComparison.OrdinalIgnoreCase))
                    vanity = Uri.UnescapeDataString(segments[1]);
                else
                    throw new ArgumentException("Ссылка должна иметь формат /profiles/SteamID64 или /id/имя.");
            }
            else if (value.StartsWith("/profiles/", StringComparison.OrdinalIgnoreCase))
            {
                string[] segments = value.Trim('/').Split('/');
                if (segments.Length == 2 && NormalizeSteamId64(segments[1]) != null)
                    return NormalizeSteamId64(segments[1]);
                throw new ArgumentException("В адресе /profiles/ укажите корректный SteamID64.");
            }
            else if (value.StartsWith("/id/", StringComparison.OrdinalIgnoreCase))
            {
                vanity = value.Substring(4).Trim('/');
            }

            vanity = vanity.Trim().Trim('/');
            if (string.IsNullOrWhiteSpace(vanity))
                throw new ArgumentException("Введите SteamID64, ссылку на профиль или имя профиля Steam.");

            string apiResolved = await ResolveSteamId64WithApiAsync(vanity, cancellationToken);
            if (apiResolved != null) return apiResolved;
            string vanityXml = await GetCommunityXmlAsync("https://steamcommunity.com/id/" + Uri.EscapeDataString(vanity) + "/?xml=1", cancellationToken);
            if (IsHtmlResponse(vanityXml)) return ExtractSteamId64FromHtml(vanityXml);
            XDocument document = XDocument.Parse(vanityXml);
            string resolved = GetXmlValue(document, "steamID64");
            return NormalizeSteamId64(resolved);
        }

        private static string NormalizeSteamId64(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 17
                || !ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out ulong numericId)) return null;
            const ulong steamId64Base = 76561197960265728UL;
            return numericId >= steamId64Base ? numericId.ToString(CultureInfo.InvariantCulture) : null;
        }

        private static async Task<string> GetCommunityXmlAsync(string url, CancellationToken cancellationToken)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.UserAgent.ParseAdd("SamModernScheduler/2.0 (+Steam community profile stats)");
                using (HttpResponseMessage response = await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationToken))
                {
                    if (!response.IsSuccessStatusCode)
                        throw new HttpRequestException("Steam returned HTTP " + ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
                    return await response.Content.ReadAsStringAsync();
                }
            }
        }

        private static bool IsHtmlResponse(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return false;
            string trimmed = content.TrimStart();
            return trimmed.StartsWith("<!DOCTYPE html", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("<html", StringComparison.OrdinalIgnoreCase)
                || trimmed.IndexOf("<html", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string ExtractSteamId64FromHtml(string html)
        {
            if (string.IsNullOrWhiteSpace(html)) return null;
            string[] patterns =
            {
                "[\\\"']steamid[\\\"']\\s*[:=]\\s*[\\\"'](?<id>\\d{17})[\\\"']",
                "[\\\"']steamID64[\\\"']\\s*[:=]\\s*[\\\"'](?<id>\\d{17})[\\\"']",
                "g_steamID\\s*=\\s*[\\\"'](?<id>\\d{17})[\\\"']",
                "data-steamid=[\\\"'](?<id>\\d{17})[\\\"']"
            };
            foreach (string pattern in patterns)
            {
                Match match = Regex.Match(html, pattern, RegexOptions.IgnoreCase);
                if (match.Success) return NormalizeSteamId64(match.Groups["id"].Value);
            }
            return null;
        }

        private static string GetXmlValue(XDocument document, string elementName)
        {
            return document == null ? "" : GetXmlValue(document.Root, elementName);
        }

        private static string GetXmlValue(XElement parent, string elementName)
        {
            if (parent == null) return "";
            XElement element = parent.DescendantsAndSelf().FirstOrDefault(node =>
                string.Equals(node.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase));
            return element == null ? "" : (element.Value ?? "").Trim();
        }

        private static string GetSteamApiKey()
        {
            string key = Environment.GetEnvironmentVariable("SAM_STEAM_API_KEY");
            if (string.IsNullOrWhiteSpace(key)) key = Environment.GetEnvironmentVariable("STEAM_WEB_API_KEY");
            return (key ?? "").Trim();
        }

        private async Task<string> ResolveSteamId64WithApiAsync(string vanity, CancellationToken cancellationToken)
        {
            string key = GetSteamApiKey();
            if (string.IsNullOrEmpty(key)) return null;
            string url = "https://api.steampowered.com/ISteamUser/ResolveVanityURL/v1/?key="
                + Uri.EscapeDataString(key) + "&vanityurl=" + Uri.EscapeDataString(vanity);
            try
            {
                Dictionary<string, object> root = await GetSteamApiObjectAsync(url, cancellationToken);
                Dictionary<string, object> response;
                object value;
                if (TryGetObject(root, "response", out response)
                    && GetInt(response, "success") == 1
                    && response.TryGetValue("steamid", out value) && value != null)
                    return NormalizeSteamId64(value.ToString());
            }
            catch (Exception)
            {
                return null;
            }
            return null;
        }

        private async Task<bool> TryLoadProfileStatsFromApiAsync(string steamId64, CancellationToken cancellationToken)
        {
            string key = GetSteamApiKey();
            if (string.IsNullOrEmpty(key)) return false;
            string encodedKey = Uri.EscapeDataString(key);
            string playerUrl = "https://api.steampowered.com/ISteamUser/GetPlayerSummaries/v2/?key="
                + encodedKey + "&steamids=" + Uri.EscapeDataString(steamId64);
            Dictionary<string, object> playerRoot = await GetSteamApiObjectAsync(playerUrl, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Dictionary<string, object> playerResponse;
            object rawPlayers;
            if (!TryGetObject(playerRoot, "response", out playerResponse)
                || !playerResponse.TryGetValue("players", out rawPlayers)) return false;
            IList players = rawPlayers as IList;
            if (players == null || players.Count == 0) return false;
            Dictionary<string, object> player = players[0] as Dictionary<string, object>;
            if (player == null) return false;

            _profileStats.Persona = GetString(player, "personaname");
            _profileStats.Avatar = GetString(player, "avatarfull");
            int visibility = GetInt(player, "communityvisibilitystate");
            if (visibility != 3)
            {
                _profileStats.IsPrivate = true;
                return false;
            }

            string gamesUrl = "https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/?key=" + encodedKey
                + "&steamid=" + Uri.EscapeDataString(steamId64)
                + "&include_appinfo=1&include_played_free_games=1";
            Dictionary<string, object> gamesRoot = await GetSteamApiObjectAsync(gamesUrl, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Dictionary<string, object> gamesResponse;
            if (!TryGetObject(gamesRoot, "response", out gamesResponse)) return false;
            object rawGames;
            if (!gamesResponse.TryGetValue("games", out rawGames) || !(rawGames is IList)) return false;
            IList apiGames = (IList)rawGames;
            _profileStats.Games = new List<SteamProfileGameStats>();
            foreach (object rawGame in apiGames)
            {
                Dictionary<string, object> item = rawGame as Dictionary<string, object>;
                if (item == null) continue;
                uint appId = GetUInt(item, "appid");
                if (appId == 0) continue;
                var game = new SteamProfileGameStats
                {
                    AppId = appId,
                    Name = GetString(item, "name")
                };
                if (string.IsNullOrWhiteSpace(game.Name)) game.Name = "AppID " + appId.ToString(CultureInfo.InvariantCulture);
                object minutes;
                int parsedMinutes;
                if (item.TryGetValue("playtime_forever", out minutes) && minutes != null
                    && int.TryParse(minutes.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedMinutes) && parsedMinutes >= 0)
                    game.PlaytimeMinutes = parsedMinutes;
                if (item.TryGetValue("playtime_2weeks", out minutes) && minutes != null
                    && int.TryParse(minutes.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedMinutes) && parsedMinutes >= 0)
                    game.Playtime2WeeksMinutes = parsedMinutes;
                object lastPlayed;
                if (item.TryGetValue("rtime_last_played", out lastPlayed) && lastPlayed != null
                    && long.TryParse(lastPlayed.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long lastUnix) && lastUnix > 0)
                    game.LastPlayed = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(lastUnix).ToLocalTime();
                _profileStats.Games.Add(game);
            }
            if (_profileStats.Games.Count == 0) return false;
            _profileStats.ApiDataUsed = true;
            return true;
        }

        private async Task<Dictionary<string, object>> GetSteamApiObjectAsync(string url, CancellationToken cancellationToken)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.UserAgent.ParseAdd("SamModernScheduler/2.0 (+Steam profile stats)");
                using (HttpResponseMessage response = await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationToken))
                {
                    if (!response.IsSuccessStatusCode)
                        throw new HttpRequestException("Steam Web API returned HTTP " + ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
                    string json = await response.Content.ReadAsStringAsync();
                    object parsed = _json.DeserializeObject(json);
                    Dictionary<string, object> result = parsed as Dictionary<string, object>;
                    if (result == null) throw new InvalidOperationException("Steam Web API вернул JSON неизвестного формата.");
                    return result;
                }
            }
        }

        private static bool TryGetObject(Dictionary<string, object> source, string key, out Dictionary<string, object> value)
        {
            object raw;
            value = null;
            if (source == null || !source.TryGetValue(key, out raw) || raw == null) return false;
            value = raw as Dictionary<string, object>;
            return value != null;
        }

        private void FinalizeProfileStats()
        {
            if (_profileStats.Games.Count == 0)
            {
                SetProfileStatsStatus("private", "Steam не вернул доступных данных об играх для этого профиля.");
                return;
            }

            _profileStats.TotalGames = _profileStats.Games.Count;
            bool allPlaytimeKnown = _profileStats.Games.All(game => game.PlaytimeMinutes.HasValue);
            if (allPlaytimeKnown)
                _profileStats.TotalMinutes = _profileStats.Games.Sum(game => (long)game.PlaytimeMinutes.Value);
            if (_profileStats.ApiDataUsed)
            {
                _profileStats.Recent2WeeksMinutes = _profileStats.Games.Sum(game => (long)game.Playtime2WeeksMinutes.GetValueOrDefault());
            }
            else if (_profileStats.Games.All(game => game.Playtime2WeeksMinutes.HasValue))
            {
                _profileStats.Recent2WeeksMinutes = _profileStats.Games.Sum(game => (long)game.Playtime2WeeksMinutes.Value);
            }

            _profileStats.Ok = true;
            _profileStats.IsPrivate = false;
            _profileStats.ErrorMessage = "";
            _profileStats.Status = "success";
            if (_dataAccount == _steamId && _steamId != 0 &&
                _profileStats.SteamId == _steamId.ToString(CultureInfo.InvariantCulture))
            {
                GameTimePlaytimeIndex.Rebuild(_playtimeIndex, _profileStats.Games.Select(game => (game.AppId, game.PlaytimeMinutes)));
                _gameTimeLibraryDirty = true;
            }
            SendProfileStats();
            SendState();
            SendGameTimeState();
        }

        private void SetProfileStatsStatus(string status, string message, bool sendState = true)
        {
            _profileStats.Status = status;
            _profileStats.Ok = false;
            _profileStats.IsPrivate = status == "private";
            _profileStats.ErrorMessage = message;
            _profileStats.Persona = "";
            _profileStats.Avatar = "";
            _profileStats.TotalGames = null;
            _profileStats.TotalMinutes = null;
            _profileStats.Recent2WeeksMinutes = null;
            _profileStats.Games = new List<SteamProfileGameStats>();
            SendProfileStats();
            if (sendState) SendState();
        }

        private void SendProfileStats()
        {
            var profile = HasCurrentAccountData ? _profileStats : new SteamProfileStats();
            PostJson(new
            {
                type = "profileStats",
                ok = profile.Ok,
                isPrivate = profile.IsPrivate,
                errorMessage = profile.ErrorMessage,
                profileInput = profile.ProfileInput,
                status = profile.Status,
                profile = new
                {
                    persona = profile.Persona,
                    avatar = profile.Avatar
                },
                summary = new
                {
                    totalGames = profile.TotalGames,
                    totalMinutes = profile.TotalMinutes,
                    recent2WeeksMinutes = profile.Recent2WeeksMinutes
                },
                games = profile.Games.Select(game => new
                {
                    appId = game.AppId,
                    name = game.Name,
                    playtimeMinutes = game.PlaytimeMinutes,
                    playtime2WeeksMinutes = game.Playtime2WeeksMinutes,
                    lastPlayed = game.LastPlayed
                }).ToList()
            });
        }

        private static bool IsAccountDataCommand(string command)
        {
            switch (command)
            {
                case "syncLibrary": case "selectLibraryGame": case "selectAllLibraryGames": case "clearLibrarySelection":
                case "startBulkQueue": case "pauseBulkQueue": case "resumeBulkQueue": case "stopBulkQueue": case "saveBulkReport":
                case "openGame": case "refreshGameStats": case "lockSelected": case "resetAllStats": case "runScheduler":
                case "selectAllLocked": case "unselectAll": case "toggleSelect": case "setDelay": case "setExactTime":
                case "applyPreset": case "sortAchievements": case "saveJson": case "loadJson":
                case "addChainPlans": case "clearChain": case "startChain": case "moveChainItem": case "removeChainItem":
                case "pauseChain": case "skipChainItem": case "saveSchedule": case "loadSchedule": case "deleteSchedule":
                case "retryFailed": case "createSimpleSchedule":
                    return true;
                default:
                    return false;
            }
        }

        private static string GetString(Dictionary<string, object> dict, string key)
        {
            object v;
            return dict.TryGetValue(key, out v) && v != null ? v.ToString() : "";
        }

        private static int GetInt(Dictionary<string, object> dict, string key)
        {
            object v;
            if (!dict.TryGetValue(key, out v) || v == null) return 0;
            return int.TryParse(v.ToString(), out int n) ? n : 0;
        }

        private static uint GetUInt(Dictionary<string, object> dict, string key)
        {
            object v;
            if (!dict.TryGetValue(key, out v) || v == null) return 0;
            return uint.TryParse(v.ToString(), out uint n) ? n : 0;
        }

        private static bool GetBool(Dictionary<string, object> dict, string key)
        {
            object v;
            if (!dict.TryGetValue(key, out v) || v == null) return false;
            return bool.TryParse(v.ToString(), out bool b) && b;
        }
    }
}
