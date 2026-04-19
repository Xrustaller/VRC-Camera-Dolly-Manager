using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Styling;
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
using Vrcm.ViewModels.Help;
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

        ShowCommand = ReactiveCommand.Create(Show);
        ExitCommand = ReactiveCommand.Create(Exit);
        
        MainSettingsButtonClick = ReactiveCommand.Create(MainSettings);
        ChangeThemeSettingsButtonClick = ReactiveCommand.Create(ToggleTheme);
        WebSettingsButtonClick = ReactiveCommand.Create(WebSettings);
        SerialSettingsButtonClick = ReactiveCommand.Create(SerialSettings);
        OscSettingsButtonClick = ReactiveCommand.Create(OscSettings);

        NewPresetButtonClick = ReactiveCommand.Create(NewPreset);
        EditNamePresetButtonClick = ReactiveCommand.Create(EditNamePreset);
        DeletePresetButtonClick = ReactiveCommand.Create(DeletePreset);
        OpenFolderPresetInExplorerButtonClick = ReactiveCommand.Create(OpenFolderPresetInExplorer);

        CheckUpdatesButtonClick = ReactiveCommand.Create(CheckUpdates);
        AboutButtonClick = ReactiveCommand.Create(About);

        RefreshPresetButtonClick = ReactiveCommand.Create(RefreshPresets);

        QuitButtonClick = ReactiveCommand.Create(Quit);

        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1 ? _configService.Config.Main.Theme : 0);
        Title = "Select Preset - " + WindowManager.AppName;

        RefreshPresets();
        //PresetList.Add(new CameraPresetObject("Пресет 1"));
        //PresetList.Add(new CameraPresetObject("Пресет 2"));
        //PresetList.Add(new CameraPresetObject("Пресет 3"));

        //int count = 0;
        //KeyBindingService _keyService = VrcmServiceLocator.Get<KeyBindingService>();
        //_keyService.Register("Ctrl+Alt+X", () =>
        //{
        //    count++;
        //    Title = $"Ctrl+Alt+X Preset {count}";
        //});

        //_keyService.Register("Ctrl+Alt+S", () => { Dispatcher.UIThread.Post(() =>
        //{
        //    
        //}); });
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
            SelectedPresetChanged(value, _selectedPreset);
            this.RaiseAndSetIfChanged(ref _selectedPreset, value);
        }
    }

    public bool SelectedPresetBool
    {
        get => _selectedPresetBool;
        set => this.RaiseAndSetIfChanged(ref _selectedPresetBool, value);
    }
    
    public ReactiveCommand<Unit, Unit> ShowCommand { get; }
    public ReactiveCommand<Unit, Unit> ExitCommand { get; }

    public ReactiveCommand<Unit, Unit> NewPresetButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> EditNamePresetButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> DeletePresetButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> OpenFolderPresetInExplorerButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> QuitButtonClick { get; } = null!;

    public ReactiveCommand<Unit, Unit> MainSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> ChangeThemeSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> WebSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> SerialSettingsButtonClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> OscSettingsButtonClick { get; } = null!;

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
        IClassicDesktopStyleApplicationLifetime lifetime = (IClassicDesktopStyleApplicationLifetime)Avalonia.Application.Current!.ApplicationLifetime!;
        lifetime.MainWindow!.Show();
        lifetime.MainWindow.WindowState = WindowState.Normal;
        lifetime.MainWindow.Activate();
    }

    private static void Exit()
    {
        IClassicDesktopStyleApplicationLifetime lifetime = (IClassicDesktopStyleApplicationLifetime)Avalonia.Application.Current!.ApplicationLifetime!;
        lifetime.Shutdown();
    }

    private void SelectedPresetChanged(CameraPresetObject? selectedPresetNew, CameraPresetObject? selectedPresetOld)
    {
        //TODO Здесь нужно сохранить старый и проверить

        if (selectedPresetNew == null)
        {
            SelectedPresetBool = false;
            Title = "Select Preset - " + WindowManager.AppName;
            PresetContentControl = null;
            return;
        }

        SelectedPresetBool = true;

        Title = selectedPresetNew.Name + " - " + WindowManager.AppName;
        PresetOpenFolderInExplorerToolTip = "Open preset folder in Explorer\n" + _directoryAndFilesService.GetPresetFolderPath(selectedPresetNew.Id);

        PresetContentControl = new PresetUserControl
        {
            DataContext = new PresetViewModel(selectedPresetNew)
        };
    }

    private async void RefreshPresets()
    {
        Guid? selectedPresetId = SelectedPreset?.Id;
        PresetList.Clear();

        List<string> parseErrors = [];
        foreach (string presetPath in _directoryAndFilesService.Presets)
        {
            CameraPresetObject? presetJson = CameraPresetObject.Load(presetPath);
            if (presetJson != null)
                PresetList.Add(presetJson);
            else
                parseErrors.Add($"The preset file was parsed incorrectly. Check {presetPath} for errors.");
        }

        if (parseErrors.Any()) await WindowManager.ShowPopupDialogError("Error deleting preset", "An error occurred while deleting the preset. Please send the error log to the developer.");

        if (selectedPresetId is not null)
            SelectedPreset = PresetList.FirstOrDefault(p => p.Id == selectedPresetId);
    }

    #region Private

    private readonly ConfigService _configService = null!;
    private readonly DirectoryAndFilesService _directoryAndFilesService = null!;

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

    private void Quit()
    {
        WindowManager.CloseActiveWindow();
    }

    private void MainSettings()
    {
        Window window = new MainSettingsWindow();
        MainSettingsViewModel viewModel = new();
        window.DataContext = viewModel;
        WindowManager.ShowDialog(window);
    }

    private void WebSettings()
    {
        Window window = new WebServerSettingsWindow();
        WebServerSettingsViewModel viewModel = new();
        window.DataContext = viewModel;
        WindowManager.ShowDialog(window);
    }

    private void SerialSettings()
    {
        Window window = new SerialServerSettingWindow();
        SerialSettingsViewModel viewModel = new();
        window.DataContext = viewModel;
        WindowManager.ShowDialog(window);
    }

    private void OscSettings()
    {
        Window window = new OscServerSettingsWindow();
        OscSettingsViewModel viewModel = new();
        window.DataContext = viewModel;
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
        UpdateViewModel viewModel = new();
        window.DataContext = viewModel;
        WindowManager.ShowDialog(window);
    }

    private void About()
    {
        Window window = new AboutWindow();
        AboutViewModel viewModel = new();
        window.DataContext = viewModel;
        WindowManager.ShowDialog(window);
    }

    #endregion Settings
}