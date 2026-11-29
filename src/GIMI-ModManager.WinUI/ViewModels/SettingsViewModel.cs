using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Windows.Storage.Pickers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GIMI_ModManager.Core.Contracts.Entities;
using GIMI_ModManager.Core.Contracts.Services;
using GIMI_ModManager.Core.Entities.Mods.Helpers;
using GIMI_ModManager.Core.Entities.Mods.InGameMenu;
using GIMI_ModManager.Core.GamesService;
using GIMI_ModManager.Core.GamesService.Interfaces;
using GIMI_ModManager.Core.Helpers;
using GIMI_ModManager.Core.Services;
using GIMI_ModManager.Core.Services.GameBanana;
using GIMI_ModManager.WinUI.Contracts.Services;
using GIMI_ModManager.WinUI.Contracts.ViewModels;
using GIMI_ModManager.WinUI.Helpers;
using GIMI_ModManager.WinUI.Models.Options;
using GIMI_ModManager.WinUI.Models.Settings;
using GIMI_ModManager.WinUI.Services;
using GIMI_ModManager.WinUI.Services.AppManagement;
using GIMI_ModManager.WinUI.Services.GameDataSync;
using GIMI_ModManager.WinUI.Services.ModEnv;
using GIMI_ModManager.WinUI.Services.ModHandling;
using GIMI_ModManager.WinUI.Services.Notifications;
using GIMI_ModManager.WinUI.Services.Overlay;
using GIMI_ModManager.WinUI.Validators.PreConfigured;
using GIMI_ModManager.WinUI.ViewModels.Messages;
using GIMI_ModManager.WinUI.ViewModels.SettingsViewModels;
using GIMI_ModManager.WinUI.Views;
using GIMI_ModManager.WinUI.ViewModels.SubVms;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Serilog;
using Windows.System;
using Windows.UI.Core;

namespace GIMI_ModManager.WinUI.ViewModels;

public partial class SettingsViewModel : ObservableRecipient, INavigationAware,
    IRecipient<InGameMenuAutoGenerateChangedMessage>
{
    private readonly IThemeSelectorService _themeSelectorService;
    private readonly ILogger _logger;
    private readonly ILocalSettingsService _localSettingsService;
    private readonly INavigationViewService _navigationViewService;
    private readonly IWindowManagerService _windowManagerService;
    private readonly ISkinManagerService _skinManagerService;
    private readonly IGameService _gameService;
    private readonly ILanguageLocalizer _localizer;
    private readonly SelectedGameService _selectedGameService;
    private readonly ModUpdateAvailableChecker _modUpdateAvailableChecker;
    private readonly LifeCycleService _lifeCycleService;
    private readonly INavigationService _navigationService;
    private readonly ModArchiveRepository _modArchiveRepository;
    private readonly ModEnvSetupFacade _modEnvSetupFacade;
    private readonly InGameMenuService _inGameMenuService;

    [ObservableProperty] private string _inGameMenuKeyDisplay = "F7";
    [ObservableProperty] private string _inGameMenuKeyInput = "F7";

    /// <summary>内置菜单皮肤。</summary>
    public IReadOnlyList<MenuTheme> InGameMenuThemes => MenuThemes.All;

    [ObservableProperty] private string _selectedInGameMenuTheme = MenuThemes.DefaultId;

    /// <summary>初始化时写入设置值不应触发重建。</summary>
    private bool _suppressThemeChange;

    partial void OnSelectedInGameMenuThemeChanged(string value)
    {
        if (_suppressThemeChange)
            return;

        _ = ApplyInGameMenuThemeAsync(value);
    }

    private async Task ApplyInGameMenuThemeAsync(string themeId)
    {
        try
        {
            var settings = await _inGameMenuService.ReadSettingsAsync();
            settings.MenuTheme = themeId;
            await _inGameMenuService.SaveSettingsAsync(settings);

            HasInGameMenuStatus = true;
            InGameMenuStatusMessage = $"菜单主题已切换为 {MenuThemes.Get(themeId).DisplayName}，正在重建…";

            var result = await Task.Run(() => _inGameMenuService.GenerateForAllAsync(regenerate: true));
            InGameMenuStatusMessage = $"菜单主题已切换，已重建 {result.Generated} 个菜单";
        }
        catch (Exception e)
        {
            _logger.Warning(e, "[InGameMenu] 切换菜单主题失败");
            InGameMenuStatusMessage = "切换主题失败：" + e.Message;
        }
    }
    /// <summary>安装后是否立刻给新装的 Mod 生成菜单（含刚装进来还是 DISABLED_ 的状态）。</summary>
    [ObservableProperty] private bool _autoGenerateInGameMenuOnInstall = true;

    /// <summary>收到浮窗同步过来的值时，避免再反向落盘一次。</summary>
    private bool _suppressAutoGenerateSave;

    partial void OnAutoGenerateInGameMenuOnInstallChanged(bool value)
    {
        if (_suppressAutoGenerateSave)
            return;

        _ = SaveAutoGenerateInGameMenuOnInstallAsync(value);
    }

    /// <summary>浮窗里改了同一个开关：同步设置页上的显示（不反向落盘）。</summary>
    public void Receive(InGameMenuAutoGenerateChangedMessage message)
    {
        if (ReferenceEquals(message.Sender, this))
            return;

        if (App.MainWindow?.DispatcherQueue is not { } dispatcher)
            return;

        dispatcher.TryEnqueue(() =>
        {
            if (AutoGenerateInGameMenuOnInstall == message.Value)
                return;

            _suppressAutoGenerateSave = true;
            AutoGenerateInGameMenuOnInstall = message.Value;
            _suppressAutoGenerateSave = false;

            HasInGameMenuStatus = true;
            InGameMenuStatusMessage = message.Value
                ? "已开启：以后每安装一个 Mod 就自动生成它的菜单"
                : "已关闭：安装时不再自动生成，只给当前启用的 Mod 生成";
        });
    }

    private async Task SaveAutoGenerateInGameMenuOnInstallAsync(bool value)
    {
        try
        {
            var settings = await _inGameMenuService.ReadSettingsAsync();
            if (settings.AutoGenerateOnInstall == value)
                return;

            settings.AutoGenerateOnInstall = value;
            await _inGameMenuService.SaveSettingsAsync(settings);

            // 浮窗里那个开关同步显示成同一个状态
            Messenger.Send(new InGameMenuAutoGenerateChangedMessage(this, value));

            HasInGameMenuStatus = true;
            InGameMenuStatusMessage = value
                ? "已开启：以后每安装一个 Mod 就自动生成它的菜单"
                : "已关闭：安装时不再自动生成，只给当前启用的 Mod 生成";
        }
        catch (Exception e)
        {
            _logger.Warning(e, "[InGameMenu] 保存「安装后自动生成」设置失败");
        }
    }

    [ObservableProperty] private string _inGameMenuStatusMessage = string.Empty;
    [ObservableProperty] private bool _hasInGameMenuStatus;
    [ObservableProperty] private bool _isInGameMenuGenerating;


    private readonly NotificationManager _notificationManager;
    private readonly GameDataSyncService _gameDataSyncService;
    public ElevatorService ElevatorService;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ResetGenshinExePathCommand))]
    public GenshinProcessManager _genshinProcessManager;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(Reset3DmigotoPathCommand))]
    public ThreeDMigtoProcessManager _threeDMigtoProcessManager;


    [ObservableProperty] private ElementTheme _elementTheme;

    [ObservableProperty] private string _versionDescription;

    /// <summary>
    /// 「有新版本 / 开始更新」的状态与动作全在这里（<see cref="AppUpdateViewModel"/>，单例）——
    /// 设置页与角色概览页共用同一份，两个入口的下载进度也就是同一个。
    /// </summary>
    public AppUpdateViewModel AppUpdate { get; }

    [ObservableProperty] private ObservableCollection<string> _languages = new();
    [ObservableProperty] private string _selectedLanguage = string.Empty;

    [ObservableProperty]
    private ObservableCollection<string> _games = new()
    {
        SupportedGames.Genshin.ToString(),
        SupportedGames.Honkai.ToString(),
        SupportedGames.WuWa.ToString(),
        SupportedGames.ZZZ.ToString()
    };

    [ObservableProperty] private string _selectedGame = string.Empty;

    [ObservableProperty] private string _modCheckerStatus = ModUpdateAvailableChecker.RunningState.Waiting.ToString();

    [ObservableProperty] private bool _isModUpdateCheckerEnabled = false;

    [ObservableProperty] private DateTime? _nextModCheckTime = null;

    [ObservableProperty] private bool _characterAsSkinsCheckbox = false;

    [ObservableProperty] private int _maxCacheLimit;

    [ObservableProperty] private Uri _archiveCacheFolderPath;

    [ObservableProperty] private bool _persistWindowSize = false;

    [ObservableProperty] private bool _persistWindowPosition = false;

    // Game data sync
    // 三个文本初值在构造函数里用 localizer 赋（字段初始化器执行时 _localizer 还没赋值），见 ctor
    [ObservableProperty] private string _gameDataLastSyncTime = string.Empty;
    [ObservableProperty] private string _gameDataCurrentVersion = string.Empty;
    [ObservableProperty] private string _gameDataSyncStatus = string.Empty;
    [ObservableProperty] private bool _isGameDataSyncEnabled = true;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGameDataSyncNotRunning))]
    private bool _isGameDataSyncRunning = false;
    public bool IsGameDataSyncNotRunning => !IsGameDataSyncRunning;

    [ObservableProperty] private double _gameDataSyncProgress;
    [ObservableProperty] private bool _isGameDataSyncProgressIndeterminate;
    [ObservableProperty] private bool _isGameDataSyncProgressVisible;

    // Mod 商店
    /// <summary>
    /// 「Mod 商店」里隐藏成人内容。默认 true（PRD 的硬性决定：默认不看到）。
    /// 与商店页顶部那个内容筛选下拉是**同一个设置**（<see cref="ModStoreSettings"/>，App 级）。
    /// </summary>
    [ObservableProperty] private bool _hideAdultContentInModStore = true;

    private Dictionary<string, string> _nameToLangCode = new();

    public PathPicker PathToGIMIFolderPicker { get; }
    public PathPicker PathToModsFolderPicker { get; }

    /// <summary>
    /// 浮窗截图的输出目录。与浮窗里那个快捷入口读写的是**同一份设置**
    /// （<see cref="OverlaySettings.ScreenshotOutputFolder"/>），不另外存一份。
    /// </summary>
    public PathPicker OverlayScreenshotFolderPicker { get; }

    /// <summary>「参考素材」主题使用的 PNG 目录（参考 Mod 的 GUI\res）。</summary>
    public PathPicker InGameMenuReferenceAssetsPicker { get; }

    [ObservableProperty] private bool _legacyCharacterDetails;

    /// <summary>Whether the selected game supports one-click Mod environment setup (e.g. WuWa).</summary>
    [ObservableProperty] private bool _showModEnvSetupButton;


    private static bool _showElevatorStartDialog = true;

    private ModManagerOptions? _modManagerOptions = null!;

    [ObservableProperty] private string _modCacheSizeGB = string.Empty;

    public SettingsViewModel(
        IThemeSelectorService themeSelectorService, ILocalSettingsService localSettingsService,
        ElevatorService elevatorService, ILogger logger, NotificationManager notificationManager,
        INavigationViewService navigationViewService, IWindowManagerService windowManagerService,
        ISkinManagerService skinManagerService, AppUpdateViewModel appUpdateViewModel,
        GenshinProcessManager genshinProcessManager, ThreeDMigtoProcessManager threeDMigtoProcessManager,
        IGameService gameService, ILanguageLocalizer localizer,
        SelectedGameService selectedGameService, ModUpdateAvailableChecker modUpdateAvailableChecker,
        LifeCycleService lifeCycleService, INavigationService navigationService,
        ModArchiveRepository modArchiveRepository,
        GameDataSyncService gameDataSyncService, ModEnvSetupFacade modEnvSetupFacade,
        InGameMenuService inGameMenuService)
    {
        _themeSelectorService = themeSelectorService;
        _localSettingsService = localSettingsService;
        ElevatorService = elevatorService;
        _notificationManager = notificationManager;
        _navigationViewService = navigationViewService;
        _windowManagerService = windowManagerService;
        _skinManagerService = skinManagerService;
        AppUpdate = appUpdateViewModel;
        _gameService = gameService;
        _localizer = localizer;

        // 游戏数据同步的三个显示文本初值。前两个会被 OnNavigatedTo → RefreshSyncDisplay 覆写，
        // 「状态」的初值则是稳态显示值（只有点同步才会变），所以不能留在字段初始化器里写死英文
        GameDataSyncStatus = _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncIdle", defaultValue: "Idle");
        GameDataCurrentVersion = _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncNone", defaultValue: "None");
        GameDataLastSyncTime = _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncNever", defaultValue: "Never");
        _selectedGameService = selectedGameService;
        _modUpdateAvailableChecker = modUpdateAvailableChecker;
        _lifeCycleService = lifeCycleService;
        _navigationService = navigationService;
        _modArchiveRepository = modArchiveRepository;
        _gameDataSyncService = gameDataSyncService;
        _modEnvSetupFacade = modEnvSetupFacade;
        _inGameMenuService = inGameMenuService;

        var inGameMenuSettings =
            localSettingsService.ReadSetting<InGameMenuSettings>(InGameMenuSettings.Key, SettingScope.App)
            ?? new InGameMenuSettings();
        InGameMenuKeyDisplay = string.IsNullOrWhiteSpace(inGameMenuSettings.OpenKeyDisplay)
            ? "F7"
            : inGameMenuSettings.OpenKeyDisplay;
        InGameMenuKeyInput = string.IsNullOrWhiteSpace(inGameMenuSettings.OpenKeyTokens)
            ? "F7"
            : inGameMenuSettings.OpenKeyTokens;

        _suppressThemeChange = true;
        SelectedInGameMenuTheme = string.IsNullOrWhiteSpace(inGameMenuSettings.MenuTheme)
            ? MenuThemes.DefaultId
            : inGameMenuSettings.MenuTheme;
        _suppressThemeChange = false;

        // 直接写字段：走属性会触发 OnChanged 再保存一次（此时值相同，但没必要多一次 IO）
        _autoGenerateInGameMenuOnInstall = inGameMenuSettings.AutoGenerateOnInstall;

        // ObservableRecipient 只有 IsActive=true 才会注册 IRecipient；
        // 「安装后自动生成菜单」需要与浮窗实时同步。
        IsActive = true;

        GenshinProcessManager = genshinProcessManager;
        ThreeDMigtoProcessManager = threeDMigtoProcessManager;
        _logger = logger.ForContext<SettingsViewModel>();
        _elementTheme = _themeSelectorService.Theme;
        _versionDescription = GetVersionDescription();

        ArchiveCacheFolderPath = _modArchiveRepository.ArchiveDirectory;

        _modManagerOptions = localSettingsService.ReadSetting<ModManagerOptions>(ModManagerOptions.Section);
        PathToGIMIFolderPicker = new PathPicker();
        PathToModsFolderPicker = new PathPicker(ModsFolderValidator.Validators);

        OverlayScreenshotFolderPicker = new PathPicker();
        InGameMenuReferenceAssetsPicker = new PathPicker();
        // 必须在构造完 PathPicker 之后再写入路径（之前放在设置读取处会空引用）
        InGameMenuReferenceAssetsPicker.Path = inGameMenuSettings.ReferenceAssetsDirectory;

        var overlaySettings = localSettingsService.ReadSetting<OverlaySettings>(OverlaySettings.Key,
            SettingScope.App);
        OverlayScreenshotFolderPicker.Path = string.IsNullOrWhiteSpace(overlaySettings?.ScreenshotOutputFolder)
            ? OverlayScreenshotService.GetDefaultOutputFolder()
            : overlaySettings!.ScreenshotOutputFolder;

        RefreshOverlayHotkeyDisplay(overlaySettings);

        CharacterAsSkinsCheckbox = _modManagerOptions?.CharacterSkinsAsCharacters ?? false;

        PathToGIMIFolderPicker.Path = _modManagerOptions?.GimiRootFolderPath;
        PathToModsFolderPicker.Path = _modManagerOptions?.ModsFolderPath;


        PathToGIMIFolderPicker.IsValidChanged += (sender, args) => SaveSettingsCommand.NotifyCanExecuteChanged();
        PathToModsFolderPicker.IsValidChanged +=
            (sender, args) => SaveSettingsCommand.NotifyCanExecuteChanged();


        PathToGIMIFolderPicker.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(PathPicker.Path))
                SaveSettingsCommand.NotifyCanExecuteChanged();
        };

        PathToModsFolderPicker.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(PathPicker.Path))
                SaveSettingsCommand.NotifyCanExecuteChanged();
        };
        ElevatorService.CheckStatus();

        MaxCacheLimit = localSettingsService.ReadSetting<ModArchiveSettings>(ModArchiveSettings.Key)
            ?.MaxLocalArchiveCacheSizeGb ?? new ModArchiveSettings().MaxLocalArchiveCacheSizeGb;
        SetCacheString(MaxCacheLimit);

        var cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);
        cultures = cultures.Append(new CultureInfo("zh-cn")).ToArray();


        var supportedCultures = _localizer.AvailableLanguages.Select(l => l.LanguageCode).ToArray();

        foreach (var culture in cultures)
        {
            if (!supportedCultures.Contains(culture.Name.ToLower())) continue;

            Languages.Add(culture.NativeName);
            _nameToLangCode.Add(culture.NativeName, culture.Name.ToLower());

            if (_localizer.CurrentLanguage.Equals(culture))
                SelectedLanguage = culture.NativeName;
        }

        ModCheckerStatus = _localizer.GetLocalizedStringOrDefault(_modUpdateAvailableChecker.Status.ToString(),
            _modUpdateAvailableChecker.Status.ToString());
        NextModCheckTime = _modUpdateAvailableChecker.NextRunAt;
        _modUpdateAvailableChecker.OnUpdateCheckerEvent += (sender, args) =>
        {
            App.MainWindow.DispatcherQueue.TryEnqueue(() =>
            {
                ModCheckerStatus = _localizer.GetLocalizedStringOrDefault(_modUpdateAvailableChecker.Status.ToString(),
                    _modUpdateAvailableChecker.Status.ToString());
                NextModCheckTime = args.NextRunAt;
            });
        };
    }


    [RelayCommand]
    private async Task SwitchThemeAsync(ElementTheme param)
    {
        if (ElementTheme != param)
        {
            var result = await _windowManagerService.ShowDialogAsync(new ContentDialog()
            {
                Title = _localizer.GetLocalizedStringOrDefault("SettingsVM_RestartRequiredTitle", defaultValue: "Restart required"),
                Content = new TextBlock()
                {
                    Text =
                        _localizer.GetLocalizedStringOrDefault("SettingsVM_SwitchThemeText", defaultValue: "You'll need to restart the application for the theme to take effect or else the application will become unstable. " +
                        "This is most likely me not configuring the theming correctly. Dark Mode is the recommended theme.\n\n" +
                        "Sorry for the inconvenience."),
                    TextWrapping = TextWrapping.Wrap
                },
                PrimaryButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_RestartBtn", defaultValue: "Restart"),
                CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel"),
                DefaultButton = ContentDialogButton.Primary
            });

            if (result != ContentDialogResult.Primary) return;

            ElementTheme = param;
            await _themeSelectorService.SetThemeAsync(param);
            _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_RestartingTitle", defaultValue: "Restarting..."), _localizer.GetLocalizedStringOrDefault("SettingsVM_RestartingMessage", defaultValue: "The application will restart now."),
                null);
            await RestartAppAsync();
        }
    }

    [RelayCommand]
    private async Task WindowSizePositionToggle(string? type)
    {
        if (type != "size" && type != "position") return;

        var windowSettings =
            await _localSettingsService.ReadOrCreateSettingAsync<ScreenSizeSettings>(ScreenSizeSettings.Key);

        if (type == "size")
        {
            PersistWindowSize = !PersistWindowSize;
            windowSettings.PersistWindowSize = PersistWindowSize;
        }
        else
        {
            PersistWindowPosition = !PersistWindowPosition;
            windowSettings.PersistWindowPosition = PersistWindowPosition;
        }

        await _localSettingsService.SaveSettingAsync(ScreenSizeSettings.Key, windowSettings).ConfigureAwait(false);
    }

    private static string GetVersionDescription()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version!;

        // 组装版本号有第四段（Revision），这里只显示 主.次.修订 三段。
        return
            $"{"AppDisplayName".GetLocalized()} - v{version.Major}.{version.Minor}.{version.Build}";
    }


    private bool ValidFolderSettings()
    {
        return PathToGIMIFolderPicker.IsValid && PathToModsFolderPicker.IsValid &&
               PathToGIMIFolderPicker.Path != PathToModsFolderPicker.Path &&
               (PathToGIMIFolderPicker.Path != _modManagerOptions?.GimiRootFolderPath ||
                PathToModsFolderPicker.Path != _modManagerOptions?.ModsFolderPath);
    }


    [RelayCommand(CanExecute = nameof(ValidFolderSettings))]
    private async Task SaveSettings()
    {
        var dialog = new ContentDialog();
        dialog.XamlRoot = App.MainWindow.Content.XamlRoot;
        dialog.Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style;
        dialog.Title = _localizer.GetLocalizedStringOrDefault("SettingsVM_UpdateFolderPathsTitle", defaultValue: "Update Folder Paths?");
        dialog.CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel");
        dialog.PrimaryButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_SaveBtn", defaultValue: "Save");
        dialog.DefaultButton = ContentDialogButton.Primary;
        dialog.Content = _localizer.GetLocalizedStringOrDefault("SettingsVM_UpdateFolderPathsContent", defaultValue: "Do you want to save the new folder paths? The App will restart afterwards.");

        var result = await dialog.ShowAsync();

        if (result == ContentDialogResult.Primary)
        {
            var modManagerOptions = await _localSettingsService.ReadSettingAsync<ModManagerOptions>(
                ModManagerOptions.Section) ?? new ModManagerOptions();

            modManagerOptions.GimiRootFolderPath = PathToGIMIFolderPicker.Path;
            modManagerOptions.ModsFolderPath = PathToModsFolderPicker.Path;

            await _localSettingsService.SaveSettingAsync(ModManagerOptions.Section,
                modManagerOptions);
            _logger.Information("Saved startup settings: {@ModManagerOptions}", modManagerOptions);
            _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_SettingsSavedRestartingTitle", defaultValue: "Settings saved. Restarting App..."), "", TimeSpan.FromSeconds(2));


            await RestartAppAsync();
        }
    }

    [RelayCommand]
    private async Task BrowseGimiFolderAsync()
    {
        await PathToGIMIFolderPicker.BrowseFolderPathAsync(App.MainWindow);
        if (PathToGIMIFolderPicker.PathHasValue &&
            !PathToModsFolderPicker.PathHasValue)
            PathToModsFolderPicker.Path = Path.Combine(PathToGIMIFolderPicker.Path!, "Mods");
    }


    [RelayCommand]
    private async Task BrowseModsFolderAsync()
    {
        await PathToModsFolderPicker.BrowseFolderPathAsync(App.MainWindow);
    }

    /// <summary>浮窗唤出键的当前生效值（可能是默认候选、自定义键，或被占用后的默认兜底）。</summary>
    [ObservableProperty] private string _overlayHotkeyDisplay = "Ctrl+Alt+J";

    /// <summary>改键结果/冲突提示。</summary>
    [ObservableProperty] private string? _overlayHotkeyStatusMessage;

    public bool HasOverlayHotkeyStatus => !string.IsNullOrWhiteSpace(OverlayHotkeyStatusMessage);

    partial void OnOverlayHotkeyStatusMessageChanged(string? value) =>
        OnPropertyChanged(nameof(HasOverlayHotkeyStatus));

    private void RefreshOverlayHotkeyDisplay(OverlaySettings? settings)
    {
        var service = App.GetService<OverlayWindowService>();

        if (service.IsOverlayWindowCreated && !service.IsToggleHotkeyRegistered)
            OverlayHotkeyStatusMessage = "浮窗热键当前未注册（可能被其它程序占用），可录制一个新组合。";

        if (service.IsInitializedForSupportedGame)
        {
            OverlayHotkeyDisplay = service.ToggleHotkeyDescription;
            if (service.IsToggleHotkeyFallback)
            {
                OverlayHotkeyStatusMessage =
                    $"自定义快捷键被占用，当前临时使用 {OverlayHotkeyDisplay}，请换一个组合。";
            }

            return;
        }

        if (settings?.OverlayHotkeyModifiers is { } modifiers
            && settings.OverlayHotkeyVirtualKey is { } virtualKey
            && modifiers != 0
            && virtualKey > 0)
        {
            var keyName = string.IsNullOrWhiteSpace(settings.OverlayHotkeyKeyName)
                ? $"VK{virtualKey:X2}"
                : settings.OverlayHotkeyKeyName;
            OverlayHotkeyDisplay = OverlayHotkeyCandidates.Describe(
                (HotkeyModifiers)(uint)modifiers, keyName);
        }
    }

    /// <summary>
    /// 录制新的浮窗唤出键。必须带至少一个修饰键；先探测注册、成功后才落盘，
    /// 被占用时旧键保持不动（与热键独占的语义一致）。
    /// </summary>
    [RelayCommand]
    private async Task RecordOverlayHotkeyAsync()
    {
        var capturedModifiers = HotkeyModifiers.None;
        var capturedKey = 0;
        string? capturedKeyName = null;

        var hint = new TextBlock
        {
            Text = "请按下新的组合键。至少按住 Ctrl / Alt / Shift / Win 之一；Esc 取消。",
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12
        };

        var textBox = new TextBox
        {
            IsReadOnly = true,
            Text = "等待按键…",
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var dialog = new ContentDialog
        {
            Title = "设置浮窗快捷键",
            Content = new StackPanel { Spacing = 8, Children = { textBox, hint } },
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Close
        };

        dialog.Opened += (_, _) => textBox.Focus(FocusState.Programmatic);
        textBox.KeyDown += (_, e) =>
        {
            e.Handled = true;

            if (e.Key == VirtualKey.Escape)
            {
                dialog.Hide();
                return;
            }

            if (IsModifierKey(e.Key))
            {
                textBox.Text = "已按下修饰键，请再按主键…";
                return;
            }

            var modifiers = ReadModifiers();
            if (modifiers == HotkeyModifiers.None)
            {
                textBox.Text = "至少需要 Ctrl / Alt / Shift / Win 之一";
                return;
            }

            capturedModifiers = modifiers;
            capturedKey = (ushort)e.Key;
            capturedKeyName = FormatKeyName(e.Key);
            dialog.Hide();
        };

        await _windowManagerService.ShowDialogAsync(dialog);

        if (capturedKey == 0)
            return;

        var candidate = new OverlayHotkeyCandidate(
            capturedModifiers, (ushort)capturedKey, capturedKeyName ?? $"VK{capturedKey:X2}");

        var overlayService = App.GetService<OverlayWindowService>();
        var result = await overlayService.TryChangeToggleHotkeyAsync(candidate);

        if (!result.Success)
        {
            OverlayHotkeyStatusMessage = result.Error ?? "快捷键设置失败";
            return;
        }

        var settings = await _localSettingsService.ReadOrCreateSettingAsync<OverlaySettings>(
            OverlaySettings.Key, SettingScope.App);
        settings.OverlayHotkeyModifiers = (int)capturedModifiers;
        settings.OverlayHotkeyVirtualKey = capturedKey;
        settings.OverlayHotkeyKeyName = candidate.KeyDisplayName;
        await _localSettingsService.SaveSettingAsync(OverlaySettings.Key, settings, SettingScope.App);

        OverlayHotkeyDisplay = result.EffectiveHotkey ?? candidate.FriendlyName;
        OverlayHotkeyStatusMessage = overlayService.IsInitializedForSupportedGame
            ? $"快捷键已更新为 {OverlayHotkeyDisplay}"
            : "已保存；切换到鸣潮后生效";
    }

    /// <summary>
    /// 设置页的「为所有 Mod 补齐游戏内菜单」。
    /// 只给每个列表里「当前生效」且还没有菜单的 Mod 生成；已有菜单 / 多件启用会跳过。
    /// </summary>
    [RelayCommand]
    private async Task GenerateModMenusAsync()
    {
        if (IsInGameMenuGenerating)
            return;

        IsInGameMenuGenerating = true;
        HasInGameMenuStatus = true;
        InGameMenuStatusMessage = "正在扫描已安装 Mod…";

        try
        {
            var progress = new Progress<InGameMenuBatchProgress>(p =>
                InGameMenuStatusMessage = p.ModName is null
                    ? $"正在处理 {p.CharacterName}（{p.Done}/{p.Total}）…"
                    : $"正在处理 {p.CharacterName} · {p.ModName}（{p.Done}/{p.Total}）…");

            // 「为所有 Mod 补齐」：连 DISABLED_ 的一起生成，启用时无需再等菜单生成
            var result = await Task.Run(() =>
                _inGameMenuService.GenerateForAllAsync(progress, includeDisabledMods: true));

            InGameMenuStatusMessage = result.Failed > 0
                ? $"完成：生成 {result.Generated}，跳过 {result.Skipped}，失败 {result.Failed}（详见日志）"
                : $"完成：生成 {result.Generated}，跳过 {result.Skipped}";
        }
        catch (Exception e)
        {
            _logger.Warning(e, "[InGameMenu] 批量补齐失败");
            InGameMenuStatusMessage = "生成失败：" + e.Message;
        }
        finally
        {
            IsInGameMenuGenerating = false;
            HasInGameMenuStatus = true;
        }
    }

    /// <summary>3DMigoto / WWMI 已经占用的键，录制时直接拒绝，避免按键冲突。</summary>
    /// <summary>选择「参考素材」主题要拷贝的 PNG 目录（参考 Mod 的 GUI\res）。</summary>
    [RelayCommand]
    private async Task BrowseInGameMenuReferenceAssetsAsync()
    {
        await InGameMenuReferenceAssetsPicker.BrowseFolderPathAsync(App.MainWindow);
        if (!InGameMenuReferenceAssetsPicker.PathHasValue)
            return;

        var settings = await _inGameMenuService.ReadSettingsAsync();
        settings.ReferenceAssetsDirectory = InGameMenuReferenceAssetsPicker.Path!;
        await _inGameMenuService.SaveSettingsAsync(settings);

        HasInGameMenuStatus = true;
        InGameMenuStatusMessage =
            "参考素材目录已保存；选择「参考素材（直接拷贝 PNG）」主题后会使用它";
    }

    private static readonly HashSet<string> ReservedMenuKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "F6",  // WWMI: toggle mods
        "F8",  // 3DMigoto: analyse_frame
        "F9",  // 3DMigoto: show_original
        "F10", // 3DMigoto: reload config / first-run notification
        "F12", // WWMI: user guide
    };

    /// <summary>
    /// 录制游戏内菜单呼出键：弹窗里按一个键即可，不用手输。
    /// 拒绝修饰键、鼠标键，以及 3DMigoto / WWMI 已占用的 F6 / F8 / F9 / F10 / F12。
    /// </summary>
    [RelayCommand]
    private async Task RecordInGameMenuKeyAsync()
    {
        if (IsInGameMenuGenerating)
            return;

        var capturedToken = string.Empty;

        var keyText = new TextBox
        {
            IsReadOnly = true,
            Text = "等待按键…",
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        var hint = new TextBlock
        {
            Text = "请按下要用的呼出键；Esc 取消。\n" +
                   "支持 F1–F24、字母/数字、小键盘、Insert/Delete/Home/End/PgUp/PgDn 等；" +
                   "鼠标键和单独的 Ctrl/Alt/Shift/Win（含左右 Alt）不能作为呼出键。\n" +
                   "F6 / F8 / F9 / F10 / F12 已被 3DMigoto / WWMI 占用，会被拒绝。",
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12
        };
        var dialog = new ContentDialog
        {
            Title = "录制游戏内菜单呼出键",
            Content = new StackPanel { Spacing = 8, Children = { keyText, hint } },
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Close
        };

        dialog.Opened += (_, _) => keyText.Focus(FocusState.Programmatic);

        // 用 dialog 级的 AddHandler(handledEventsToo: true)：菜单键（右 Alt 右边的
        // Application/VK_APPS）在 TextBox 上可能被当成上下文菜单事件，普通 KeyDown 收不到。
        void HandleKeyDown(object sender, KeyRoutedEventArgs e)
        {
            e.Handled = true;

            if (e.Key == VirtualKey.Escape)
            {
                dialog.Hide();
                return;
            }

            if (IsModifierKey(e.Key))
            {
                keyText.Text = "这是修饰键，请按一个普通键…";
                return;
            }

            var token = ToIniKeyToken(e.Key);
            if (string.IsNullOrWhiteSpace(token))
            {
                keyText.Text = "这个键不支持，请换一个";
                return;
            }

            if (ReservedMenuKeys.Contains(token))
            {
                keyText.Text = $"{token} 已被 3DMigoto / WWMI 占用，请换一个";
                return;
            }

            capturedToken = token;
            dialog.Hide();
        }

        dialog.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(HandleKeyDown), handledEventsToo: true);

        await _windowManagerService.ShowDialogAsync(dialog);

        if (capturedToken.Length == 0)
            return;

        try
        {
            var settings = await _inGameMenuService.ReadSettingsAsync();
            settings.OpenKeyTokens = capturedToken;
            settings.OpenKeyDisplay = VirtualKeyMap.Resolve(capturedToken).Display;
            await _inGameMenuService.SaveSettingsAsync(settings);

            InGameMenuKeyDisplay = settings.OpenKeyDisplay;
            InGameMenuKeyInput = settings.OpenKeyTokens;
            HasInGameMenuStatus = true;
            InGameMenuStatusMessage = $"呼出键已改为 {settings.OpenKeyDisplay}，正在重建已有菜单…";

            var result = await Task.Run(() => _inGameMenuService.GenerateForAllAsync(regenerate: true));
            InGameMenuStatusMessage = $"呼出键已改为 {settings.OpenKeyDisplay}，已重建 {result.Generated} 个菜单";
        }
        catch (Exception e)
        {
            _logger.Warning(e, "[InGameMenu] 录制呼出键失败");
            InGameMenuStatusMessage = "更新失败：" + e.Message;
        }
    }

    /// <summary>把 WinUI 虚拟键转换成 3DMigoto 的 <c>[Key*]</c> 写法；不支持的键返回 null。</summary>
    private static string? ToIniKeyToken(VirtualKey key)
        => VirtualKeyMap.TryGetIniName((ushort)key, out var name) ? name : null;

    /// <summary>
    /// 修改呼出键并重建所有已有菜单。
    /// 键是写进 ini 的，改键不会自动生效；重建是唯一让旧菜单也用新键的办法。
    /// </summary>
    [RelayCommand]
    private async Task SaveInGameMenuKeyAsync()
    {
        var key = InGameMenuKeyInput?.Trim();

        if (string.IsNullOrWhiteSpace(key))
        {
            HasInGameMenuStatus = true;
            InGameMenuStatusMessage = "呼出键不能为空";
            return;
        }

        try
        {
            var settings = await _inGameMenuService.ReadSettingsAsync();
            settings.OpenKeyTokens = key;
            settings.OpenKeyDisplay = key;
            await _inGameMenuService.SaveSettingsAsync(settings);

            InGameMenuKeyDisplay = key;
            HasInGameMenuStatus = true;
            InGameMenuStatusMessage = $"呼出键已改为 {key}，正在重建已有菜单…";

            var result = await Task.Run(() => _inGameMenuService.GenerateForAllAsync(regenerate: true));
            InGameMenuStatusMessage = $"呼出键已改为 {key}，已重建 {result.Generated} 个菜单";
        }
        catch (Exception e)
        {
            _logger.Warning(e, "[InGameMenu] 更新呼出键失败");
            InGameMenuStatusMessage = "更新失败：" + e.Message;
        }
    }

    private static bool IsModifierKey(VirtualKey key) =>
        key is VirtualKey.Control or VirtualKey.Shift or VirtualKey.Menu
            or VirtualKey.LeftControl or VirtualKey.RightControl
            or VirtualKey.LeftShift or VirtualKey.RightShift
            or VirtualKey.LeftMenu or VirtualKey.RightMenu
            or VirtualKey.LeftWindows or VirtualKey.RightWindows;

    private static HotkeyModifiers ReadModifiers()
    {
        var modifiers = HotkeyModifiers.None;

        if (IsDown(VirtualKey.Control))
            modifiers |= HotkeyModifiers.Control;
        if (IsDown(VirtualKey.Menu))
            modifiers |= HotkeyModifiers.Alt;
        if (IsDown(VirtualKey.Shift))
            modifiers |= HotkeyModifiers.Shift;
        if (IsDown(VirtualKey.LeftWindows) || IsDown(VirtualKey.RightWindows))
            modifiers |= HotkeyModifiers.Win;

        return modifiers;
    }

    private static bool IsDown(VirtualKey key) =>
        InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(CoreVirtualKeyStates.Down);

    private static string FormatKeyName(VirtualKey key)
    {
        var code = (int)key;

        if (key >= VirtualKey.A && key <= VirtualKey.Z)
            return ((char)('A' + code - (int)VirtualKey.A)).ToString();
        if (key >= VirtualKey.Number0 && key <= VirtualKey.Number9)
            return ((char)('0' + code - (int)VirtualKey.Number0)).ToString();
        if (key >= VirtualKey.F1 && key <= VirtualKey.F24)
            return "F" + (code - (int)VirtualKey.F1 + 1);

        return key switch
        {
            VirtualKey.Space => "Space",
            VirtualKey.Tab => "Tab",
            VirtualKey.Enter => "Enter",
            VirtualKey.Left => "Left",
            VirtualKey.Right => "Right",
            VirtualKey.Up => "Up",
            VirtualKey.Down => "Down",
            _ => key.ToString()
        };
    }

    /// <summary>选浮窗截图的输出目录。选完立刻落盘 —— 它是个独立的小设置，不值得再让用户点一次「更新」。</summary>
    [RelayCommand]
    private async Task BrowseOverlayScreenshotFolderAsync()
    {
        await OverlayScreenshotFolderPicker.BrowseFolderPathAsync(App.MainWindow);

        if (OverlayScreenshotFolderPicker.PathHasValue)
            await SaveOverlayScreenshotFolderAsync();
    }

    [RelayCommand]
    private async Task SaveOverlayScreenshotFolderAsync()
    {
        var settings = await _localSettingsService.ReadOrCreateSettingAsync<OverlaySettings>(
            OverlaySettings.Key, SettingScope.App);

        settings.ScreenshotOutputFolder = OverlayScreenshotFolderPicker.Path;

        await _localSettingsService.SaveSettingAsync(OverlaySettings.Key, settings, SettingScope.App);

        _notificationManager.ShowNotification("浮窗截图", "截图输出目录已保存。",
            TimeSpan.FromSeconds(4));
    }

    /// <summary>清除「按上次区域截图」记住的矩形，下次会重新框选。</summary>
    [RelayCommand]
    private async Task ClearOverlayCaptureRegionAsync()
    {
        var settings = await _localSettingsService.ReadOrCreateSettingAsync<OverlaySettings>(
            OverlaySettings.Key, SettingScope.App);

        settings.ClearCaptureRegion();

        await _localSettingsService.SaveSettingAsync(OverlaySettings.Key, settings, SettingScope.App);

        _notificationManager.ShowNotification("浮窗截图", "已清除记忆的截图区域，下次需要重新框选。",
            TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// Opens the one-click Mod environment setup wizard; on success fills both path pickers and
    /// triggers the existing save flow (which restarts the app to apply the new paths).
    /// </summary>
    [RelayCommand]
    private async Task OneClickSetupAsync()
    {
        var dialog = App.GetService<ModEnvSetupDialog>();
        dialog.XamlRoot = App.MainWindow.Content.XamlRoot;

        // Reuse the XXMI root picked earlier; ignoring the saved value here would quietly install a
        // second copy at the default location.
        var modManagerOptions = await _localSettingsService.ReadOrCreateSettingAsync<ModManagerOptions>(
            ModManagerOptions.Section);
        dialog.ViewModel.CustomRootFolder = modManagerOptions.XxmiRootFolderPath;

        await dialog.ShowAsync();

        // The wizard's "安装位置" row may have moved the target. Saved here rather than by SaveSettings,
        // which only writes the two folder paths and needs them to have changed first.
        if (!string.Equals(modManagerOptions.XxmiRootFolderPath, dialog.CustomRootFolder,
                StringComparison.OrdinalIgnoreCase))
        {
            modManagerOptions.XxmiRootFolderPath = dialog.CustomRootFolder;
            await _localSettingsService.SaveSettingAsync(ModManagerOptions.Section, modManagerOptions);
            _logger.Information("Saved XXMI root folder: {XxmiRootFolder}", dialog.CustomRootFolder);
        }

        if (dialog.MiFolder is null || dialog.ModsFolder is null)
        {
            if (dialog.Result is { Success: false } && dialog.Result is { Cancelled: false })
                _notificationManager.ShowNotification(
                    _localizer.GetLocalizedStringOrDefault("SettingsVM_ModEnvSetupFailedTitle", defaultValue: "Mod environment setup failed"),
                    string.Join("；", dialog.Result.Issues),
                    TimeSpan.FromSeconds(5));
            return;
        }

        PathToGIMIFolderPicker.Path = dialog.MiFolder;
        PathToGIMIFolderPicker.Validate();
        PathToModsFolderPicker.Path = dialog.ModsFolder;
        PathToModsFolderPicker.Validate();

        if (ValidFolderSettings())
        {
            await SaveSettingsCommand.ExecuteAsync(null);
        }
        else
        {
            _notificationManager.ShowNotification(
                _localizer.GetLocalizedStringOrDefault("SettingsVM_ModEnvSetupDoneTitle", defaultValue: "Mod environment setup finished"),
                _localizer.GetLocalizedStringOrDefault("SettingsVM_ModEnvSetupDoneText", defaultValue: "Paths were filled in, path settings were unchanged."),
                TimeSpan.FromSeconds(3));
        }
    }

    [RelayCommand]
    private async Task ReorganizeModsAsync()
    {
        var result = await _windowManagerService.ShowDialogAsync(new ContentDialog()
        {
            Title = _localizer.GetLocalizedStringOrDefault("SettingsVM_ReorganizeModsTitle", defaultValue: "Reorganize Mods?"),
            Content = new TextBlock()
            {
                Text =
                    _localizer.GetLocalizedStringOrDefault("SettingsVM_ReorganizeModsText", defaultValue: "Do you want to reorganize the Mods folder?\n" +
                    "This will prompt the application to sort existing mods that are directly in the Mods folder and Others folder, into folders assigned to their respective characters.\n\n" +
                    "Any mods that can't be reasonably matched will be placed in an 'Others' folder. While the mods already in 'Others' folder will remain there."),
                TextWrapping = TextWrapping.WrapWholeWords,
                IsTextSelectionEnabled = true
            },
            PrimaryButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_YesBtn", defaultValue: "Yes"),
            DefaultButton = ContentDialogButton.Primary,
            CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel"),
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style
        });

        if (result == ContentDialogResult.Primary)
        {
            _navigationViewService.IsEnabled = false;

            try
            {
                var movedModsCount = await Task.Run(() =>
                    _skinManagerService.ReorganizeModsAsync()); // Mods folder

                movedModsCount += await Task.Run(() =>
                    _skinManagerService.ReorganizeModsAsync(
                        _gameService.GetCharacterByIdentifier(_gameService.OtherCharacterInternalName)!
                            .InternalName)); // Others folder

                await _skinManagerService.RefreshModsAsync();

                if (movedModsCount == -1)
                    _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_ReorgFailedTitle", defaultValue: "Mods reorganization failed."),
                        _localizer.GetLocalizedStringOrDefault("SettingsVM_ReorgFailedMessage", defaultValue: "See logs for more details."), TimeSpan.FromSeconds(5));

                else
                    _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_ReorganizedTitle", defaultValue: "Mods reorganized."),
                        string.Format(_localizer.GetLocalizedStringOrDefault("SettingsVM_ReorganizedMessage", defaultValue: "Moved {0} mods to character folders"), movedModsCount), TimeSpan.FromSeconds(5));
            }
            finally
            {
                _navigationViewService.IsEnabled = true;
            }
        }
    }


    private async Task RestartAppAsync(int delay = 2)
    {
        _navigationViewService.IsEnabled = false;

        await Task.Delay(TimeSpan.FromSeconds(delay));

        await _lifeCycleService.RestartAsync(notifyOnError: true);
    }

    private bool CanStartElevator()
    {
        return ElevatorService.ElevatorStatus == ElevatorStatus.NotRunning;
    }

    [RelayCommand(CanExecute = nameof(CanStartElevator))]
    private async Task StartElevator()
    {
        var text = new TextBlock
        {
            TextWrapping = TextWrapping.WrapWholeWords,
            Text = _localizer.GetLocalizedStringOrDefault("/Settings/StartElevatorDialogText") ??
                   "Press Start to launch the Elevator. The Elevator is an elevated (admin) process that is used for communication with the Genshin game process.\n\n" +
                   "While the Elevator is active, you can press F10 within this App to refresh active mods in Genshin.\n\n" +
                   "Enabling and disabling mods will also automatically refresh active mods in Genshin " +
                   "The Elevator process should automatically close when this program is closed.\n\n" +
                   "After pressing Start, a User Account Control (UAC) prompt will appear to confirm the elevation.\n\n" +
                   "(This requires that Genshin and that 3Dmigoto is running, when pressing F10\n\n" +
                   "Check the FAQ on the JASM github to download it separately as it gets flagged as malware.",
            Margin = new Thickness(0, 0, 0, 12),
            IsTextSelectionEnabled = true
        };


        var doNotShowAgainCheckBox = new CheckBox
        {
            Content = _localizer.GetLocalizedStringOrDefault("/Settings/StartElevatorDialogDontShowContent") ??
                      "Don't Show this Again",
            IsChecked = false
        };

        var stackPanel = new StackPanel
        {
            Children =
            {
                text,
                doNotShowAgainCheckBox
            }
        };


        var dialog = new ContentDialog
        {
            Title = _localizer.GetLocalizedStringOrDefault("/Settings/StartElevatorDialogTitle") ??
                    "Start Elevator Process?",
            Content = stackPanel,
            DefaultButton = ContentDialogButton.Primary,
            CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel"),
            PrimaryButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_StartBtn", defaultValue: "Start"),
            XamlRoot = App.MainWindow.Content.XamlRoot
        };

        var start = true;

        if (_showElevatorStartDialog)
        {
            var result = await dialog.ShowAsync();
            start = result == ContentDialogResult.Primary;
            if (start)
                _showElevatorStartDialog = !doNotShowAgainCheckBox.IsChecked == true;
        }

        if (start && ElevatorService.ElevatorStatus == ElevatorStatus.NotRunning)
            try
            {
                ElevatorService.StartElevator();
            }
            catch (Win32Exception e)
            {
                _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_UnableStartElevatorTitle", defaultValue: "Unable to start Elevator"), e.Message, TimeSpan.FromSeconds(10));
                _showElevatorStartDialog = true;
            }
    }

    private bool CanResetGenshinExePath()
    {
        return GenshinProcessManager.ProcessStatus != ProcessStatus.NotInitialized;
    }

    [RelayCommand(CanExecute = nameof(CanResetGenshinExePath))]
    private async Task ResetGenshinExePath()
    {
        await GenshinProcessManager.ResetProcessOptions();
    }

    private bool CanReset3DmigotoPath()
    {
        return ThreeDMigtoProcessManager.ProcessStatus != ProcessStatus.NotInitialized;
    }

    [RelayCommand(CanExecute = nameof(CanReset3DmigotoPath))]
    private async Task Reset3DmigotoPath()
    {
        await ThreeDMigtoProcessManager.ResetProcessOptions();
    }

    [ObservableProperty] private bool _exportingMods = false;
    [ObservableProperty] private int _exportProgress = 0;
    [ObservableProperty] private string _exportProgressText = string.Empty;
    [ObservableProperty] private string? _currentModName;

    [RelayCommand]
    private async Task ExportMods(ContentDialog contentDialog)
    {
        var dialog = new ContentDialog()
        {
            PrimaryButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_ExportBtn", defaultValue: "Export"),
            IsPrimaryButtonEnabled = true,
            CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel"),
            DefaultButton = ContentDialogButton.Primary
        };

        dialog.Title = _localizer.GetLocalizedStringOrDefault("SettingsVM_ExportModsTitle", defaultValue: "Export Mods");

        dialog.ContentTemplate = contentDialog.ContentTemplate;

        var model = new ExportModsDialogModel(_gameService.GetAllModdableObjects());
        dialog.DataContext = model;
        var result = await _windowManagerService.ShowDialogAsync(dialog);

        if (result != ContentDialogResult.Primary)
            return;

        var folderPicker = new FolderPicker();
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
        WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);
        folderPicker.FileTypeFilter.Add("*");
        var folder = await folderPicker.PickSingleFolderAsync();
        if (folder == null)
            return;

        ExportingMods = true;
        _navigationViewService.IsEnabled = false;

        var charactersToExport =
            model.CharacterModsToBackup.Where(modList => modList.IsChecked).Select(ch => ch.Character);
        var modsList = new List<ICharacterModList>();
        foreach (var character in charactersToExport)
            modsList.Add(_skinManagerService.GetCharacterModList(character.InternalName));

        try
        {
            _skinManagerService.ModExportProgress += HandleProgressEvent;
            await Task.Run(() =>
            {
                _skinManagerService.ExportMods(modsList, folder.Path,
                    removeLocalJasmSettings: model.RemoveJasmSettings, zip: false,
                    keepCharacterFolderStructure: model.KeepFolderStructure, setModStatus: model.SetModStatus);
            });
            _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_ModsExportedTitle", defaultValue: "Mods exported"), string.Format(_localizer.GetLocalizedStringOrDefault("SettingsVM_ModsExportedMessage", defaultValue: "Mods exported to {0}"), folder.Path),
                TimeSpan.FromSeconds(5));
        }
        catch (Exception e)
        {
            _logger.Error(e, "Error exporting mods");
            _notificationManager.ShowNotification(_localizer.GetLocalizedStringOrDefault("SettingsVM_ErrorExportingModsTitle", defaultValue: "Error exporting mods"), e.Message, TimeSpan.FromSeconds(10));
        }
        finally
        {
            _skinManagerService.ModExportProgress -= HandleProgressEvent;
            ExportingMods = false;
            _navigationViewService.IsEnabled = true;
        }
    }

    private void HandleProgressEvent(object? sender, ExportProgress args)
    {
        App.MainWindow.DispatcherQueue.TryEnqueue(() =>
        {
            ExportProgress = args.Progress;
            ExportProgressText = args.Operation;
            CurrentModName = args.ModName;
        });
    }


    [RelayCommand]
    private async Task SelectLanguage(string selectedLanguageName)
    {
        if (_nameToLangCode.TryGetValue(selectedLanguageName, out var langCode))
        {
            if (langCode == _localizer.CurrentLanguage.LanguageCode)
                return;

            var restartDialog = new ContentDialog()
            {
                Title = _localizer.GetLocalizedStringOrDefault("SettingsVM_LanguageRestartRequiredTitle", defaultValue: "Restart Required"),
                Content = new TextBlock()
                {
                    Text = _localizer.GetLocalizedStringOrDefault("/Settings/ChangeLanguageDialogText",
                        defaultValue:
                        "Changing the language requires a restart of the application.\n" +
                        "This is required to ensure that the application is configured correctly for the selected language.\n\n" +
                        "Do you want to change the language?"),
                    TextWrapping = TextWrapping.WrapWholeWords,
                    IsTextSelectionEnabled = true
                },
                PrimaryButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_ChangeLanguageRestartBtn", defaultValue: "Change Language and restart"),
                CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel"),
                DefaultButton = ContentDialogButton.Primary
            };

            var result = await _windowManagerService.ShowDialogAsync(restartDialog);

            var currentLanguage = _localizer.CurrentLanguage.LanguageName;
            if (result != ContentDialogResult.Primary)
            {
                SelectedLanguage = currentLanguage;
                return;
            }

            await _localizer.SetLanguageAsync(langCode);

            var appSettings = await _localSettingsService.ReadOrCreateSettingAsync<AppSettings>(AppSettings.Key);
            appSettings.Language = langCode;
            await _localSettingsService.SaveSettingAsync(AppSettings.Key, appSettings);
            currentLanguage = _localizer.CurrentLanguage.LanguageName;
            SelectedLanguage = currentLanguage;

            await RestartAppAsync();
        }
    }

    [RelayCommand]
    private async Task SelectGameAsync(string? game)
    {
        var jasmSelectedGame = await _selectedGameService.GetSelectedGameAsync();

        if (game.IsNullOrEmpty() || game == jasmSelectedGame)
            return;

        var switchGameDialog = new ContentDialog()
        {
            Title = _localizer.GetLocalizedStringOrDefault("SettingsVM_SwitchGameTitle", defaultValue: "Switch Game"),
            Content = new TextBlock()
            {
                Text =
                    _localizer.GetLocalizedStringOrDefault("SettingsVM_SwitchGameText", defaultValue: "Switching games will restart the application. " +
                    "This is required to ensure that the application is configured correctly for the selected game.\n\n" +
                    "Do you want to switch games?"),
                TextWrapping = TextWrapping.WrapWholeWords
            },

            PrimaryButtonText = string.Format(_localizer.GetLocalizedStringOrDefault("SettingsVM_SwitchToGameBtn", defaultValue: "Switch to {0}"), game),
            CloseButtonText = _localizer.GetLocalizedStringOrDefault("SettingsVM_CancelBtn", defaultValue: "Cancel"),
            DefaultButton = ContentDialogButton.Primary
        };

        var result = await _windowManagerService.ShowDialogAsync(switchGameDialog);

        if (result != ContentDialogResult.Primary)
        {
            SelectedGame = game;
            return;
        }

        await _selectedGameService.SetSelectedGame(game);
        await RestartAppAsync(0).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task ToggleCharacterSkinsAsCharacters()
    {
        var modManagerOptions =
            await _localSettingsService.ReadOrCreateSettingAsync<ModManagerOptions>(ModManagerOptions.Section);

        var result = await new CharacterSkinsDialog().ShowDialogAsync(modManagerOptions.CharacterSkinsAsCharacters);

        if (result != ContentDialogResult.Primary)
        {
            CharacterAsSkinsCheckbox = modManagerOptions.CharacterSkinsAsCharacters;
            return;
        }


        modManagerOptions.CharacterSkinsAsCharacters = !modManagerOptions.CharacterSkinsAsCharacters;

        await _localSettingsService.SaveSettingAsync(ModManagerOptions.Section, modManagerOptions);

        CharacterAsSkinsCheckbox = modManagerOptions.CharacterSkinsAsCharacters;

        await RestartAppAsync().ConfigureAwait(false);
    }

    [RelayCommand]
    private Task NavigateToCommandsSettings()
    {
        _navigationService.NavigateTo(typeof(CommandsSettingsViewModel).FullName!,
            transitionInfo: new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight });
        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ToggleModUpdateChecker()
    {
        var modUpdateCheckerSettings =
            await _localSettingsService.ReadOrCreateSettingAsync<BackGroundModCheckerSettings>(
                BackGroundModCheckerSettings.Key);

        await Task.Run(async () =>
        {
            if (modUpdateCheckerSettings.Enabled)
                await _modUpdateAvailableChecker.DisableAutoCheckerAsync();
            else
                await _modUpdateAvailableChecker.EnableAutoCheckerAsync();

            await Task.Delay(1000).ConfigureAwait(false);
        });

        modUpdateCheckerSettings = await _localSettingsService.ReadOrCreateSettingAsync<BackGroundModCheckerSettings>(
            BackGroundModCheckerSettings.Key);

        IsModUpdateCheckerEnabled = modUpdateCheckerSettings.Enabled;
    }

    [RelayCommand]
    private async Task CheckAndSyncGameDataAsync()
    {
        if (IsGameDataSyncRunning) return;
        IsGameDataSyncRunning = true;
        GameDataSyncStatus = _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncChecking", defaultValue: "Checking...");
        GameDataSyncProgress = 0;
        IsGameDataSyncProgressIndeterminate = true;
        IsGameDataSyncProgressVisible = true;

        try
        {
            var progress = new Progress<GameDataSyncProgress>(p =>
            {
                IsGameDataSyncProgressIndeterminate = p.IsIndeterminate;
                GameDataSyncProgress = p.Percentage;
            });

            var result = await _gameDataSyncService.CheckAndSyncAsync(
                Enum.Parse<SupportedGames>(SelectedGame), isManual: true, progress: progress);

            GameDataSyncStatus = result switch
            {
                SyncResult.Success => _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncOK", defaultValue: "Sync successful"),
                SyncResult.AlreadyUpToDate => _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncUpToDate", defaultValue: "Already up to date"),
                SyncResult.Failed => _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncFailed", defaultValue: "Sync failed"),
                SyncResult.NoReleaseFound => _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncNoRelease", defaultValue: "No data release found"),
                _ => ""
            };

            // 数据已经替换到磁盘。虽然 GameDataSyncService 会就地重载 GameService，
            // 但用户预期的是「同步完 JASM 自己重启」；而且部分角色图/本地化需要新进程才会刷新。
            // 这里复用统一的重启流程（RestartAsync 现在带交接凭条，不会退出了起不来）。
            if (result == SyncResult.Success)
            {
                await Task.Delay(800);
                await RestartAppAsync(0);
            }
        }
        finally
        {
            IsGameDataSyncRunning = false;
            IsGameDataSyncProgressVisible = false;
            RefreshSyncDisplay();
        }
    }

    [RelayCommand]
    private async Task ToggleGameDataAutoSyncAsync()
    {
        var settings = await _localSettingsService
            .ReadOrCreateSettingAsync<GameDataSyncSettings>(GameDataSyncSettings.Key);
        settings.AutoSyncOnStartup = IsGameDataSyncEnabled;
        await _localSettingsService.SaveSettingAsync(GameDataSyncSettings.Key, settings);
    }

    /// <summary>
    /// 「Mod 商店」的隐藏成人内容开关。与商店页顶部那个下拉写的是同一份设置，
    /// 所以这里改完回到商店页立刻生效（那边每次导航都会重读）。
    ///
    /// 属性**必须先翻转再落盘**：复选框的 <c>IsChecked</c> 是 OneWay 绑定，不翻转的话
    /// 界面停在用户点出来的样子、存的却还是旧值（下次进设置页就又跳回去了）。
    /// </summary>
    [RelayCommand]
    private async Task ToggleModStoreAdultContentAsync()
    {
        HideAdultContentInModStore = !HideAdultContentInModStore;

        var settings = await _localSettingsService
            .ReadOrCreateSettingAsync<ModStoreSettings>(ModStoreSettings.Key, SettingScope.App);

        settings.HideAdultContent = HideAdultContentInModStore;
        await _localSettingsService.SaveSettingAsync(ModStoreSettings.Key, settings, SettingScope.App);
    }

    private void RefreshSyncDisplay()
    {
        var game = Enum.Parse<SupportedGames>(SelectedGame);
        GameDataCurrentVersion = _gameDataSyncService.GetCurrentDataVersion(game) ??
                                 _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncNone", defaultValue: "None");
        var lastSync = _gameDataSyncService.GetLastSyncTime(game);
        GameDataLastSyncTime = lastSync?.ToLocalTime().ToString("yyyy-MM-dd HH:mm") ??
                               _localizer.GetLocalizedStringOrDefault("SettingsVM_GameDataSyncNever", defaultValue: "Never");
    }

    public async void OnNavigatedTo(object parameter)
    {
        SelectedGame = await _selectedGameService.GetSelectedGameAsync();
        var modUpdateCheckerOptions =
            await _localSettingsService.ReadOrCreateSettingAsync<BackGroundModCheckerSettings>(
                BackGroundModCheckerSettings.Key);

        IsModUpdateCheckerEnabled = modUpdateCheckerOptions.Enabled;
        var gameInfo = await GameService.GetGameInfoAsync(Enum.Parse<SupportedGames>(SelectedGame));

        if (gameInfo is not null)
        {
            PathToGIMIFolderPicker.SetValidators(GimiFolderRootValidators.Validators(gameInfo.GameModelImporterExeNames));
            ShowModEnvSetupButton = gameInfo.ModEnv is not null;
        }
        else
        {
            ShowModEnvSetupButton = false;
        }

        var windowSettings =
            await _localSettingsService.ReadOrCreateSettingAsync<ScreenSizeSettings>(ScreenSizeSettings.Key);

        var characterDetailsSettings = await _localSettingsService.ReadCharacterDetailsSettingsAsync(SettingScope.App);

        PersistWindowSize = windowSettings.PersistWindowSize;
        PersistWindowPosition = windowSettings.PersistWindowPosition;
        await GenshinProcessManager.TryInitialize();
        await ThreeDMigtoProcessManager.TryInitialize();
        ModCacheSizeGB = _modArchiveRepository.GetTotalCacheSizeInGB().ToString("F");

        // Game data sync initialization
        var syncSettings = await _localSettingsService
            .ReadOrCreateSettingAsync<GameDataSyncSettings>(GameDataSyncSettings.Key);
        IsGameDataSyncEnabled = syncSettings.AutoSyncOnStartup;
        RefreshSyncDisplay();

        // Mod 商店（App 级：这是个跨游戏都成立的偏好）
        var modStoreSettings = await _localSettingsService
            .ReadOrCreateSettingAsync<ModStoreSettings>(ModStoreSettings.Key, SettingScope.App);
        HideAdultContentInModStore = modStoreSettings.HideAdultContent;

        if (IsGameDataSyncEnabled)
        {
            _ = Task.Run(async () =>
            {
                await _gameDataSyncService.CheckAndSyncAsync(
                    Enum.Parse<SupportedGames>(SelectedGame), isManual: false);
            });
        }
    }

    [ObservableProperty] private string _maxCacheSizeString = string.Empty;

    private void SetCacheString(int value)
    {
        MaxCacheSizeString = $"{value} GB";
    }

    [RelayCommand]
    private async Task SetCacheLimit(int maxValue)
    {
        var modArchiveSettings =
            await _localSettingsService.ReadOrCreateSettingAsync<ModArchiveSettings>(ModArchiveSettings.Key);

        modArchiveSettings.MaxLocalArchiveCacheSizeGb = maxValue;

        await _localSettingsService.SaveSettingAsync(ModArchiveSettings.Key, modArchiveSettings);

        MaxCacheLimit = maxValue;
        SetCacheString(maxValue);
    }


    [RelayCommand]
    private static Task ShowCleanModsFolderDialogAsync()
    {
        var dialog = new ClearEmptyFoldersDialog();
        return dialog.ShowDialogAsync();
    }


    [RelayCommand]
    private Task ShowDisableAllModsDialogAsync()
    {
        var dialog = new DisableAllModsDialog();
        return dialog.ShowDialogAsync();
    }

    public void OnNavigatedFrom()
    {
    }
}

public partial class ExportModsDialogModel : ObservableObject
{
    [ObservableProperty] private bool _zipMods = false;
    [ObservableProperty] private bool _keepFolderStructure = true;

    [ObservableProperty] private bool _removeJasmSettings = false;

    public ObservableCollection<CharacterCheckboxModel> CharacterModsToBackup { get; set; } = new();

    public ObservableCollection<SetModStatus> SetModStatuses { get; set; } = new()
    {
        SetModStatus.KeepCurrent,
        SetModStatus.EnableAllMods,
        SetModStatus.DisableAllMods
    };

    [ObservableProperty] private SetModStatus _setModStatus = SetModStatus.KeepCurrent;

    public ExportModsDialogModel(IEnumerable<IModdableObject> characters)
    {
        SetModStatus = SetModStatus.KeepCurrent;
        foreach (var character in characters) CharacterModsToBackup.Add(new CharacterCheckboxModel(character));
    }
}

public partial class CharacterCheckboxModel : ObservableObject
{
    [ObservableProperty] private bool _isChecked = true;
    [ObservableProperty] private IModdableObject _character;

    public CharacterCheckboxModel(IModdableObject character)
    {
        _character = character;
    }
}