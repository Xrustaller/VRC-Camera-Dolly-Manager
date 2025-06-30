using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

    public PresetViewModel(CameraPresetObject cameraPreset)
    {
        CameraPreset = cameraPreset;
    }

    public DollySetObject? CameraDollySelected
    {
        get => _cameraDollySelected;
        set
        {
            CameraDollyChanged(value, _cameraDollySelected);
            this.RaiseAndSetIfChanged(ref _cameraDollySelected, value);
        }
    }

    public UserControl? DollyContentControl
    {
        get => _dollyContentControl;
        set => this.RaiseAndSetIfChanged(ref _dollyContentControl, value);
    }

    private void CameraDollyChanged(DollySetObject? dollySetObjectNew, DollySetObject? dollySetObjectOld)
    {

        if (dollySetObjectNew == null)
        {
            DollyContentControl = null;
        }
        
        DollyContentControl = new DollySetUserControl
        {
            DataContext = new DollySetViewModel()
        };
    }

    #region Private

    public CameraPresetObject CameraPreset { get; } = null!;
    private UserControl? _dollyContentControl;
    private DollySetObject? _cameraDollySelected;

    #endregion


}