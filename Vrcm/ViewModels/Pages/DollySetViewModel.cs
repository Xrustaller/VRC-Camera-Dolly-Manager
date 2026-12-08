using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Pages;

public class DollySetViewModel : ViewModelBase
{
    private static readonly CameraPathChoice BrowseChoice = new("Open from path…", null);
    private static readonly StringComparer PathComparer = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    public DollySetViewModel()
    {
        if (Design.IsDesignMode)
            return;
    }

    public DollySetViewModel(DollySetObject dollySetObject)
    {
        _configService = VrcmServiceLocator.Get<ConfigService>();
        _files = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        
        Id = dollySetObject.Id;
        Enabled = dollySetObject.Enabled;
        Name = dollySetObject.Name;
        FilePath = dollySetObject.Path;
        if (!string.IsNullOrWhiteSpace(FilePath))
            SelectedCameraPath = new CameraPathChoice(Path.GetFileName(FilePath), FilePath);
        CameraPaths = SelectedCameraPath is { } current ? [current, BrowseChoice] : [BrowseChoice];
        KeyboardEnabled = dollySetObject.KeyboardEnabled;
        Key = dollySetObject.Key;
        SerialEnabled = dollySetObject.SerialEnabled;
        SerialCommand = dollySetObject.SerialCommand;
        OscEnabled = dollySetObject.OscEnabled;
        OscCommand = dollySetObject.OscCommand;
        RefreshCameraPaths();
    }

    public IReadOnlyList<CameraPathChoice> CameraPaths
    {
        get => _cameraPaths;
        private set => this.RaiseAndSetIfChanged(ref _cameraPaths, value);
    }

    public CameraPathChoice? SelectedCameraPath
    {
        get => _selectedCameraPath;
        private set => this.RaiseAndSetIfChanged(ref _selectedCameraPath, value);
    }

    public string? CameraPathToImport { get; private set; }

    public string ShortcutRecordButtonText => _shortcutRecording is null ? "Record" : "Press keys…";

    public string? ShortcutRecordingError
    {
        get => _shortcutRecordingError;
        private set => this.RaiseAndSetIfChanged(ref _shortcutRecordingError, value);
    }

    public void CancelShortcutRecording() => _shortcutRecording?.Cancel();

    public bool Enabled
    {
        get => _enabled;
        set => this.RaiseAndSetIfChanged(ref _enabled, value);
    }

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    public string FilePath
    {
        get => _filePath;
        set => this.RaiseAndSetIfChanged(ref _filePath, value);
    }

    public bool KeyboardEnabled
    {
        get => _keyboardEnabled;
        set => this.RaiseAndSetIfChanged(ref _keyboardEnabled, value);
    }

    public string Key
    {
        get => _key;
        set => this.RaiseAndSetIfChanged(ref _key, value);
    }

    public bool SerialEnabled
    {
        get => _serialEnabled;
        set => this.RaiseAndSetIfChanged(ref _serialEnabled, value);
    }
    public string SerialCommand
    {
        get => _serialCommand;
        set => this.RaiseAndSetIfChanged(ref _serialCommand, value);
    }

    public bool OscEnabled
    {
        get => _oscEnabled;
        set => this.RaiseAndSetIfChanged(ref _oscEnabled, value);
    }

    public string OscCommand
    {
        get => _oscCommand;
        set => this.RaiseAndSetIfChanged(ref _oscCommand, value);
    }

    public IBrush EnabledColor => Enabled ? Brushes.DarkGreen : Brushes.DarkRed;
    public string KeyBind => KeyboardEnabled ? Key : string.Empty;

    public bool SerialIsEnabled => _configService.Config.SerialServer.Enabled;

    public DollySetObject Json => new(this);

    public void ToggleShortcutRecording()
    {
        if (_shortcutRecording is not null)
        {
            CancelShortcutRecording();
            return;
        }

        CancellationTokenSource recording = new();
        _shortcutRecording = recording;
        ShortcutRecordingError = null;
        this.RaisePropertyChanged(nameof(ShortcutRecordButtonText));
        _ = RecordShortcutAsync(recording);
    }

    private async Task RecordShortcutAsync(CancellationTokenSource recording)
    {
        try
        {
            KeyBindingService keyboard = VrcmServiceLocator.Get<KeyBindingService>();
            string? shortcut = await keyboard.CaptureShortcutAsync(recording.Token);
            if (shortcut is not null && !recording.IsCancellationRequested)
            {
                Key = shortcut;
                KeyboardEnabled = true;
            }
        }
        catch (OperationCanceledException) when (recording.IsCancellationRequested)
        {
        }
        catch (InvalidOperationException exception)
        {
            ShortcutRecordingError = exception.Message;
        }
        finally
        {
            _shortcutRecording = null;
            recording.Dispose();
            this.RaisePropertyChanged(nameof(ShortcutRecordButtonText));
        }
    }

    public void RefreshCameraPaths()
    {
        try
        {
            var choices = _files.GetCameraPaths().Select(path =>
                new CameraPathChoice(Path.GetFileName(path), path)).ToList();
            if (SelectedCameraPath is { } previous)
            {
                int index = choices.FindIndex(choice => PathComparer.Equals(choice.Path, previous.Path));
                if (index >= 0)
                    choices[index] = previous;
                else
                    choices.Insert(0, previous);
            }

            choices.Add(BrowseChoice);
            CameraPaths = choices;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            LogManager.ErrorLog(exception, "DollyPreset");
        }
    }

    public async Task SelectCameraPathAsync(CameraPathChoice choice)
    {
        if (ReferenceEquals(choice, SelectedCameraPath))
            return;

        if (choice.Path is not null)
        {
            SetCameraPath(choice);
            return;
        }

        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
            return;

        try
        {
            var picked = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Select a Camera Dolly path",
                FileTypeFilter = [new FilePickerFileType("Camera path JSON") { Patterns = ["*.json"] }]
            });
            if (picked.Count == 0)
                return;

            using IStorageFile file = picked[0];
            if (file.TryGetLocalPath() is { } path)
            {
                var existing = CameraPaths.FirstOrDefault(item => PathComparer.Equals(item.Path, path));
                var selection = existing ?? new CameraPathChoice(Path.GetFileName(path), path);
                if (existing is null)
                    CameraPaths = [selection, .. CameraPaths];
                SetCameraPath(selection);
            }
        }
        catch (Exception exception)
        {
            LogManager.ErrorLog(exception, "DollyPreset");
            await WindowManager.ShowPopupDialogError("Error opening file picker", exception.Message);
        }
    }

    private void SetCameraPath(CameraPathChoice choice)
    {
        FilePath = choice.Path!;
        CameraPathToImport = choice.Path;
        SelectedCameraPath = choice;
        if (string.IsNullOrWhiteSpace(Name))
            Name = Path.GetFileNameWithoutExtension(FilePath);
    }

    #region Private

    private readonly ConfigService _configService = null!;
    private readonly DirectoryAndFilesService _files = null!;
    private IReadOnlyList<CameraPathChoice> _cameraPaths = [BrowseChoice];
    private CameraPathChoice? _selectedCameraPath;
    private CancellationTokenSource? _shortcutRecording;
    private string? _shortcutRecordingError;
    
    public readonly Guid Id = Guid.Empty;
    private bool _enabled;
    private string _name = string.Empty;
    private string _filePath = string.Empty;
    private bool _keyboardEnabled;
    private string _key = string.Empty;
    private bool _serialEnabled;
    private string _serialCommand = string.Empty;
    private bool _oscEnabled;
    private string _oscCommand = string.Empty;

    #endregion
}

public sealed record CameraPathChoice(string Label, string? Path);
