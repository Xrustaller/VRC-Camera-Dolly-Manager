using System;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Pages;

public class PresetViewModel : ViewModelBase
{
    public PresetViewModel()
    {
        if (Design.IsDesignMode)
            return;
    }

    public PresetViewModel(CameraPresetJsonObject preset)
    {
        CameraDollyList.Add(new DollySetJsonObject
        {
            Name = "Камера 1", Enabled = true, Id = Guid.NewGuid(), KeyboardEnabled = true,
            Key = "X+Ctrl+Alt"
        });
        CameraDollyList.Add(new DollySetJsonObject { Name = "Камера 2", Enabled = false, Id = Guid.NewGuid() });
        CameraDollyList.Add(new DollySetJsonObject { Name = "Камера 3", Enabled = false, Id = Guid.NewGuid() });
        CameraDollyList.Add(new DollySetJsonObject
        {
            Name = "Камера 4", Enabled = true, Id = Guid.NewGuid(), KeyboardEnabled = true,
            Key = "Num0"
        });
    }

    public ObservableCollection<DollySetJsonObject> CameraDollyList { get; set; } = [];

    public DollySetJsonObject? CameraDollySelected
    {
        get => _cameraDollySelected;
        set
        {
            CameraDollyChanged(value, _cameraDollySelected);
            this.RaiseAndSetIfChanged(ref _cameraDollySelected, value);
        }
    }

    public UserControl DollyContentControl
    {
        get => _dollyContentControl;
        set => this.RaiseAndSetIfChanged(ref _dollyContentControl, value);
    }

    private void CameraDollyChanged(DollySetJsonObject? value, DollySetJsonObject? cameraDollySelected)
    {
        DollyContentControl = new DollySetUserControl
        {
            DataContext = new DollySetViewModel(MainWindowViewModel, this)
        };
    }

    #region Private

    public readonly MainWindowViewModel MainWindowViewModel = null!;
    private UserControl _dollyContentControl = null!;
    private DollySetJsonObject? _cameraDollySelected;

    #endregion
}