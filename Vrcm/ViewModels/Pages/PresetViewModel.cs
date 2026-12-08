using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reactive;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.Msg.Enum;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Pages;

public class PresetViewModel : ViewModelBase
{
    private readonly DirectoryAndFilesService _files;
    private readonly DollyPlaybackService _playback;
    private readonly KeyBindingService _keys;
    private readonly OscCameraDollyService _oscDolly;
    private DollySetObject? _selected;
    private DollySetViewModel? _editor;
    private string? _status;
    private bool _isSaving;

    public PresetViewModel(CameraPresetObject preset)
    {
        CameraPreset = preset;
        _files = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        _playback = VrcmServiceLocator.Get<DollyPlaybackService>();
        _keys = VrcmServiceLocator.Get<KeyBindingService>();
        _oscDolly = VrcmServiceLocator.Get<OscCameraDollyService>();

        AddCommand = ReactiveCommand.Create(Add);
        var hasEditor = this.WhenAnyValue(vm => vm.Editor).Select(editor => editor is not null);
        SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync, hasEditor);
        CancelCommand = ReactiveCommand.Create(Cancel, hasEditor);
        RemoveCommand = ReactiveCommand.CreateFromTask(RemoveAsync,
            this.WhenAnyValue(vm => vm.CameraDollySelected).Select(dolly => dolly is not null));
        PlayCommand = ReactiveCommand.CreateFromTask(PlayAsync,
            this.WhenAnyValue(vm => vm.CameraDollySelected).Select(dolly => dolly is { Enabled: true }));
        StopCommand = ReactiveCommand.Create(_playback.Stop);
        SaveCurrentDollyCommand = ReactiveCommand.CreateFromTask(SaveCurrentDollyAsync);
        OpenFirstDolly();
    }

    public CameraPresetObject CameraPreset { get; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }
    public ReactiveCommand<Unit, Unit> RemoveCommand { get; }
    public ReactiveCommand<Unit, Unit> PlayCommand { get; }
    public ReactiveCommand<Unit, Unit> StopCommand { get; }
    public ReactiveCommand<Unit, Unit> SaveCurrentDollyCommand { get; }

    public DollySetObject? CameraDollySelected
    {
        get => _selected;
        set
        {
            if (ReferenceEquals(_selected, value))
                return;

            this.RaiseAndSetIfChanged(ref _selected, value);
            Editor = value?.Model;
            Status = null;
        }
    }

    public DollySetViewModel? Editor
    {
        get => _editor;
        private set
        {
            _editor?.CancelShortcutRecording();
            this.RaiseAndSetIfChanged(ref _editor, value);
            this.RaisePropertyChanged(nameof(HasEditor));
        }
    }

    public bool HasEditor => Editor is not null;

    public string? Status
    {
        get => _status;
        set => this.RaiseAndSetIfChanged(ref _status, value);
    }

    public bool IsSaving
    {
        get => _isSaving;
        private set => this.RaiseAndSetIfChanged(ref _isSaving, value);
    }

    private void Add()
    {
        CameraDollySelected = null;
        Editor = new DollySetViewModel(new DollySetObject { Id = Guid.NewGuid(), Enabled = true });
        Status = null;
    }

    private void OpenFirstDolly()
    {
        if (CameraPreset.DollySets.Count == 0)
            Add();
        else
            CameraDollySelected = CameraPreset.DollySets[0];
    }

    private void Cancel()
    {
        Editor = CameraDollySelected?.Model;
        Status = null;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        if (Editor is not { } editor)
            return;

        DollySetObject? original = CameraDollySelected;
        DollySetObject candidate = editor.Json;
        candidate.Name = candidate.Name.Trim();
        candidate.Path = candidate.Path.Trim();
        candidate.Key = candidate.Key.Trim();
        candidate.OscCommand = candidate.OscCommand.Trim();
        if (candidate.Id == Guid.Empty || CameraPreset.DollySets.Any(dolly =>
                !ReferenceEquals(dolly, original) && dolly.Id == candidate.Id))
            candidate.Id = Guid.NewGuid();

        try
        {
            if (!Validate(candidate))
                return;

            IsSaving = true;
            using DollyPathFile.PresetCopy? copy = editor.CameraPathToImport is { } source
                ? await PreparePresetCopyAsync(source, original, candidate, cancellationToken)
                : null;

            var savedDollies = new ObservableCollection<DollySetObject>(CameraPreset.DollySets);
            int index = original is null ? -1 : savedDollies.IndexOf(original);
            if (original is not null && index < 0)
                return;

            cancellationToken.ThrowIfCancellationRequested();
            if (index >= 0)
                savedDollies[index] = candidate;
            else
                savedDollies.Add(candidate);

            if (copy is null)
                SaveDollies(savedDollies);
            else
                copy.Commit(() => SaveDollies(savedDollies));
            bool stillEditing = ReferenceEquals(Editor, editor);
            if (index >= 0)
                CameraPreset.DollySets[index] = candidate;
            else
                CameraPreset.DollySets.Add(candidate);

            _playback.RefreshPresetBindings(CameraPreset);
            if (stillEditing)
            {
                CameraDollySelected = candidate;
                Status = "Dolly saved.";
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or
                                          ArgumentException or NotSupportedException or JsonException)
        {
            Status = $"Could not save Dolly: {exception.Message}";
            LogManager.ErrorLog(exception, "DollyPreset");
        }
        finally
        {
            IsSaving = false;
        }
    }

    private Task<DollyPathFile.PresetCopy> PreparePresetCopyAsync(string source, DollySetObject? original,
        DollySetObject candidate, CancellationToken cancellationToken)
    {
        string folder = _files.GetPresetFolderPath(CameraPreset.Id);
        string presetName = Path.GetFileNameWithoutExtension(CameraPreset.FileName);
        candidate.Path = $"{presetName}-{candidate.Id:N}.json";

        if (original is { Path: { Length: > 0 } previousPath } &&
            previousPath == Path.GetFileName(previousPath) &&
            string.Equals(Path.GetExtension(previousPath), ".json", StringComparison.OrdinalIgnoreCase) &&
            System.IO.File.Exists(Path.Combine(folder, previousPath)) &&
            !IsSharedPath(previousPath))
        {
            candidate.Path = previousPath;
        }
        else if (IsSharedPath(candidate.Path))
        {
            candidate.Id = Guid.NewGuid();
            candidate.Path = $"{presetName}-{candidate.Id:N}.json";
        }

        return DollyPathFile.PreparePresetCopyAsync(source, Path.Combine(folder, candidate.Path), cancellationToken);

        bool IsSharedPath(string name)
        {
            string destination = Path.Combine(folder, name);
            return CameraPreset.DollySets.Any(dolly =>
                !ReferenceEquals(dolly, original) && PointsToFile(dolly.Path, destination));
        }
    }

    private bool PointsToFile(string path, string destination)
    {
        try
        {
            return path.Length > 0 && string.Equals(_files.ResolveDollyPath(CameraPreset.Id, path),
                Path.GetFullPath(destination), OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private bool Validate(DollySetObject candidate)
    {
        if (candidate.Name.Length == 0)
        {
            Status = "Enter a Dolly name.";
            return false;
        }

        if (candidate.Enabled &&
            (candidate.Path.Length == 0 ||
             !string.Equals(Path.GetExtension(candidate.Path), ".json", StringComparison.OrdinalIgnoreCase) ||
             !System.IO.File.Exists(_files.ResolveDollyPath(CameraPreset.Id, candidate.Path))))
        {
            Status = "Choose an existing camera path JSON file.";
            return false;
        }

        if (candidate.KeyboardEnabled)
        {
            if (!KeyBindingService.TryParse(candidate.Key, out var shortcut))
            {
                Status = "Enter a valid shortcut, for example Ctrl+Alt+K.";
                return false;
            }

            if (candidate.Enabled && _keys.IsRegistered(shortcut))
            {
                Status = "This shortcut is already registered outside the preset.";
                return false;
            }

            if (candidate.Enabled && CameraPreset.DollySets.Any(dolly =>
                !ReferenceEquals(dolly, CameraDollySelected) && dolly.Enabled && dolly.KeyboardEnabled &&
                KeyBindingService.TryParse(dolly.Key, out var other) && other == shortcut))
            {
                Status = "This shortcut is already assigned in the preset.";
                return false;
            }
        }

        if (candidate.OscEnabled)
        {
            if (!OscControlService.IsCommandAddress(candidate.OscCommand) ||
                candidate.OscCommand == OscControlService.StopAddress)
            {
                Status = "Enter a Dolly OSC address, for example /vrcm/intro.";
                return false;
            }

            if (candidate.Enabled && CameraPreset.DollySets.Any(dolly =>
                !ReferenceEquals(dolly, CameraDollySelected) && dolly.Enabled && dolly.OscEnabled &&
                dolly.OscCommand == candidate.OscCommand))
            {
                Status = "This OSC address is already assigned in the preset.";
                return false;
            }
        }

        return true;
    }

    private async Task RemoveAsync()
    {
        if (CameraDollySelected is not { } selected)
            return;

        if (await WindowManager.ShowPopupDialogQuestions("Delete Dolly", $"Delete '{selected.Name}' from this preset?")
            != MsgButtonResultEnum.Yes)
            return;

        try
        {
            var savedDollies = new ObservableCollection<DollySetObject>(CameraPreset.DollySets);
            if (!savedDollies.Remove(selected))
                return;

            SaveDollies(savedDollies);
            CameraPreset.DollySets.Remove(selected);
            OpenFirstDolly();
            _playback.RefreshPresetBindings(CameraPreset);
            Status = "Dolly deleted.";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Status = $"Could not delete Dolly: {exception.Message}";
            LogManager.ErrorLog(exception, "DollyPreset");
        }
    }

    private Task PlayAsync() => CameraDollySelected is { } dolly ? _playback.PlayAsync(dolly) : Task.CompletedTask;

    private async Task SaveCurrentDollyAsync(CancellationToken cancellationToken)
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } window })
            return;

        try
        {
            using IStorageFile? selected = await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save current Dolly",
                SuggestedFileName = "Camera Dolly.json",
                DefaultExtension = "json",
                FileTypeChoices = [new FilePickerFileType("Camera path JSON") { Patterns = ["*.json"] }],
                ShowOverwritePrompt = true
            });
            if (selected is null)
                return;
            if (selected.TryGetLocalPath() is not { } destinationPath)
                throw new InvalidOperationException("Choose a local folder to save the Dolly file.");

            Status = "Waiting for VRChat to export the current Dolly...";
            await _oscDolly.SaveCurrentAsync(destinationPath, cancellationToken);
            Status = $"Dolly exported to {destinationPath}";
        }
        catch (OperationCanceledException)
        {
            Status = null;
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or
                                          ArgumentException or JsonException or SocketException or InvalidOperationException or
                                          TimeoutException or NotSupportedException)
        {
            Status = $"Could not export Dolly: {exception.Message}";
            LogManager.ErrorLog(exception, "DollyExport");
        }
    }

    private void SaveDollies(ObservableCollection<DollySetObject> dollies)
    {
        new CameraPresetObject
        {
            Id = CameraPreset.Id,
            Name = CameraPreset.Name,
            DollySets = dollies
        }.Save(_files.PresetsFolderPath);
    }
}
