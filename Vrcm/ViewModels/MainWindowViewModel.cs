using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.Msg.Enum;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.View.File;
using Vrcm.View.Help;
using Vrcm.View.Pages;
using Vrcm.View.Settings;
using Vrcm.ViewModels.Base;
using Vrcm.ViewModels.File;
using Vrcm.ViewModels.Pages;
using Vrcm.ViewModels.Settings;

namespace Vrcm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        if (Design.IsDesignMode)
            return;

        _configService = VrcmServiceLocator.Get<ConfigService>();
        _directoryAndFilesService = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        _playback = VrcmServiceLocator.Get<DollyPlaybackService>();
        _playback.StatusChanged += OnPlaybackStatusChanged;

        ShowCommand = ReactiveCommand.Create(Show);
        ExitCommand = ReactiveCommand.Create(Exit);
        
        MainSettingsButtonClick = ReactiveCommand.Create(MainSettings);
        ChangeThemeSettingsButtonClick = ReactiveCommand.Create(ToggleTheme);
        WebSettingsButtonClick = ReactiveCommand.Create(WebSettings);
        SerialSettingsButtonClick = ReactiveCommand.Create(SerialSettings);
        OscSettingsButtonClick = ReactiveCommand.Create(OscSettings);
        VrChatConnection = new OscSettingsViewModel();
        VrChatConnectionCommand = ReactiveCommand.Create(OpenVrChatConnection);

        NewPresetButtonClick = ReactiveCommand.Create(NewPreset);
        EditNamePresetButtonClick = ReactiveCommand.Create(EditNamePreset);
        DeletePresetButtonClick = ReactiveCommand.Create(DeletePreset);
        OpenFolderPresetInExplorerButtonClick = ReactiveCommand.Create(OpenFolderPresetInExplorer);

        CheckUpdatesButtonClick = ReactiveCommand.Create(CheckUpdates);
        AboutButtonClick = ReactiveCommand.Create(About);

        RefreshPresetButtonClick = ReactiveCommand.Create(RefreshPresets);

        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1 ? _configService.Config.Main.Theme : 0);
        Title = "Select Preset - " + WindowManager.AppName;

        RefreshPresets();
    }

    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public ObservableCollection<CameraPresetObject> PresetList { get; set; } = [];

    public CameraPresetObject? SelectedPreset
    {
        get => _selectedPreset;
        set
        {
            if (ReferenceEquals(value, _selectedPreset))
                return;

            this.RaiseAndSetIfChanged(ref _selectedPreset, value);
            SelectedPresetChanged(value);
        }
    }

    public bool SelectedPresetBool
    {
        get => _selectedPresetBool;
        set => this.RaiseAndSetIfChanged(ref _selectedPresetBool, value);
    }
    
    public ReactiveCommand<Unit, Unit> ShowCommand { get; } = null!;
    public ReactiveCommand<Unit, Unit> ExitCommand { get; } = null!;

    public ReactiveCommand<Unit, Unit> NewPresetButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> EditNamePresetButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> DeletePresetButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> OpenFolderPresetInExplorerButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> QuitButtonClick => ExitCommand;

    public ReactiveCommand<Unit, Unit> MainSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> ChangeThemeSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> WebSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> SerialSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> OscSettingsButtonClick { get; } = null!;
    public OscSettingsViewModel VrChatConnection { get; } = null!;
    public ReactiveCommand<Unit, Unit> VrChatConnectionCommand { get; } = null!;

    public ReactiveCommand<Unit, Unit> CheckUpdatesButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> AboutButtonClick { get; } = null!;

    public ReactiveCommand<Unit, Unit> RefreshPresetButtonClick { get; } = null!;

    public UserControl? PresetContentControl
    {
        get => _presetContentControl;
        set => this.RaiseAndSetIfChanged(ref _presetContentControl, value);
    }

    public string PresetOpenFolderInExplorerToolTip
    {
        get => _presetOpenFolderInExplorerInExplorerToolTip;
        set => this.RaiseAndSetIfChanged(ref _presetOpenFolderInExplorerInExplorerToolTip, value);
    }

    private static void Show()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
            return;

        if (window.WindowState == WindowState.Minimized)
            window.WindowState = WindowState.Normal;
        window.Show();
        window.Activate();
    }

    private static void Exit()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
            lifetime.Shutdown();
    }

    private void SelectedPresetChanged(CameraPresetObject? selectedPreset)
    {
        _presetEditor = null;
        _playback.ActivatePreset(selectedPreset);

        if (selectedPreset == null)
        {
            SelectedPresetBool = false;
            Title = "Select Preset - " + WindowManager.AppName;
            PresetContentControl = null;
            return;
        }

        SelectedPresetBool = true;

        Title = selectedPreset.Name + " - " + WindowManager.AppName;
        PresetOpenFolderInExplorerToolTip = "Open preset folder in Explorer\n" + _directoryAndFilesService.GetPresetFolderPath(selectedPreset.Id);

        _presetEditor = new PresetViewModel(selectedPreset);
        PresetContentControl = new PresetUserControl
        {
            DataContext = _presetEditor
        };
    }

    private void OnPlaybackStatusChanged(string status)
    {
        PresetViewModel? editor = _presetEditor;
        Dispatcher.UIThread.Post(() =>
        {
            if (editor is not null && ReferenceEquals(editor, _presetEditor))
                editor.Status = status;
        });
    }

    private void RefreshPresets()
    {
        Guid? selectedPresetId = SelectedPreset?.Id;
        PresetList.Clear();

        List<string> parseErrors = [];
        foreach (string presetPath in _directoryAndFilesService.Presets)
        {
            try
            {
                CameraPresetObject? preset = CameraPresetObject.Load(presetPath);
                if (preset is not null)
                    PresetList.Add(preset);
                else
                    parseErrors.Add(presetPath);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                parseErrors.Add($"{presetPath} ({exception.Message})");
            }
        }

        if (selectedPresetId is not null)
            SelectedPreset = PresetList.FirstOrDefault(p => p.Id == selectedPresetId);

        if (parseErrors.Count > 0)
        {
            string message = "Could not load these preset files:\n\n" + string.Join("\n", parseErrors);
            Dispatcher.UIThread.Post(ShowWhenMainWindowIsVisible);

            async void ShowWhenMainWindowIsVisible()
            {
                if (Avalonia.Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
                    return;

                if (!window.IsVisible)
                {
                    window.Opened += OnOpened;
                    return;
                }

                await WindowManager.ShowPopupDialogError("Error loading presets", message);

                void OnOpened(object? sender, EventArgs args)
                {
                    window.Opened -= OnOpened;
                    Dispatcher.UIThread.Post(ShowWhenMainWindowIsVisible);
                }
            }
        }
    }

    #region Private

    private readonly ConfigService _configService = null!;
    private readonly DirectoryAndFilesService _directoryAndFilesService = null!;
    private readonly DollyPlaybackService _playback = null!;
    private volatile PresetViewModel? _presetEditor;

    private string _title = "";
    private ThemeVariant _theme = ThemeVariant.Default;
    private CameraPresetObject? _selectedPreset;
    private bool _selectedPresetBool;

    private UserControl? _presetContentControl;

    private string _presetOpenFolderInExplorerInExplorerToolTip = "Open preset folder in Explorer";

    #endregion

    #region Menu

    private async void NewPreset()
    {
        try
        {
            CreateNewPresetWindow window = new();
            CreateNewPresetViewModel viewModel = new();
            window.DataContext = viewModel;
            string name = await WindowManager.ShowDialog<string>(window);
            if (string.IsNullOrEmpty(name)) return;
            CameraPresetObject preset = CameraPresetObject.CreateAndSave(_directoryAndFilesService.PresetsFolderPath, name);
            RefreshPresets();
            SelectedPreset = PresetList.FirstOrDefault(p => p.Id == preset?.Id);
        }
        catch (Exception e)
        {
            LogManager.ErrorLog(e);
            await WindowManager.ShowPopupDialogError("Error creating new preset", "An error occurred while creating a new preset. Please send the error log to the developer.", e);
        }
    }

    private async void EditNamePreset()
    {
        try
        {
            if (SelectedPreset == null) return;
            CameraPresetObject preset = SelectedPreset;
            EditNamePresetWindow window = new();
            EditNamePresetViewModel viewModel = new()
            {
                PresetName = preset.Name
            };
            window.DataContext = viewModel;
            string name = await WindowManager.ShowDialog<string>(window);
            if (string.IsNullOrEmpty(name)) return;
            preset.Name = name;
            preset.Save(_directoryAndFilesService.PresetsFolderPath);
            RefreshPresets();
        }
        catch (Exception e)
        {
            LogManager.ErrorLog(e);
            await WindowManager.ShowPopupDialogError("Error editing preset", "An error occurred while changing the preset name. Please send the error log to the developer.", e);
        }
    }

    private async void DeletePreset()
    {
        try
        {
            if (SelectedPreset == null) return;
            CameraPresetObject preset = SelectedPreset;
            MsgButtonResultEnum buttonResult = await WindowManager.ShowPopupDialogQuestions("Delete preset", "Are you sure you want to delete this preset?\n" + preset.Name);
            if (buttonResult != MsgButtonResultEnum.Yes) return;
            preset.Delete(_directoryAndFilesService.PresetsFolderPath);
            SelectedPreset = null;
            RefreshPresets();
        }
        catch (Exception e)
        {
            LogManager.ErrorLog(e);
            await WindowManager.ShowPopupDialogError("Error deleting preset", "An error occurred while deleting the preset. Please send the error log to the developer.", e);
        }
    }

    private void OpenFolderPresetInExplorer()
    {
        if (SelectedPreset == null) return;
        Process.Start(new ProcessStartInfo
        {
            FileName = _directoryAndFilesService.GetPresetFolderPath(SelectedPreset.Id),
            UseShellExecute = true,
            Verb = "open"
        });
    }

    private void MainSettings()
    {
        Window window = new MainSettingsWindow();
        WindowManager.ShowDialog(window);
    }

    private void WebSettings()
    {
        Window window = new WebServerSettingsWindow();
        WindowManager.ShowDialog(window);
    }

    private void SerialSettings()
    {
        Window window = new SerialServerSettingWindow();
        WindowManager.ShowDialog(window);
    }

    private void OscSettings()
    {
        Window window = new OscServerSettingsWindow();
        window.DataContext = new OscServerSettingsViewModel();
        WindowManager.ShowDialog(window);
    }

    private void OpenVrChatConnection()
    {
        Window window = new VrChatConnectionWindow
        {
            DataContext = VrChatConnection,
            RequestedThemeVariant = Theme
        };
        WindowManager.ShowDialog(window);
    }

    private void ToggleTheme()
    {
        Theme = Theme == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
        PlatformThemeVariant platformTheme = (PlatformThemeVariant)Theme!;
        _configService.Config.Main.Theme = (int)platformTheme;
        _configService.Save();
    }

    private void CheckUpdates()
    {
        Window window = new UpdateWindow();
        WindowManager.ShowDialog(window);
    }

    private void About()
    {
        Window window = new AboutWindow();
        WindowManager.ShowDialog(window);
    }

    #endregion Settings
}
