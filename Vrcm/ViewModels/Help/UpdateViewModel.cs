using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Help;

public class UpdateViewModel : ViewModelBase
{
    private readonly Uri? _source;
    private string? _error;

    public UpdateViewModel()
    {
        OpenSourceCommand = ReactiveCommand.Create(OpenSource);
        if (Design.IsDesignMode)
            return;

        var main = VrcmServiceLocator.Get<ConfigService>().Config.Main;
        Theme = (ThemeVariant)(PlatformThemeVariant)(main.Theme is 0 or 1 ? main.Theme : 0);
        if (Uri.TryCreate(main.UpdateJsonUrl, UriKind.Absolute, out Uri? uri) &&
            (uri.Scheme is "http" or "https") && !string.IsNullOrEmpty(uri.Host))
        {
            _source = uri;
            SourceStatus = uri.IdnHost;
        }
        else if (!string.IsNullOrWhiteSpace(main.UpdateJsonUrl))
        {
            SourceStatus = "The configured address is invalid.";
        }
    }

    public ThemeVariant Theme { get; } = ThemeVariant.Default;
    public string Version => WindowManager.AppVersion;
    public string SourceStatus { get; } = "No update source is configured.";
    public bool HasSource => _source is not null;
    public string? Error => _error;
    public bool HasError => _error is not null;
    public ReactiveCommand<Unit, Unit> OpenSourceCommand { get; }

    private void OpenSource()
    {
        if (_source is null)
            return;

        try
        {
            using var browser = Process.Start(new ProcessStartInfo(_source.AbsoluteUri) { UseShellExecute = true });
            _error = null;
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            _error = "Could not open the update source.";
            LogManager.ErrorLog(exception, "Updates");
        }

        this.RaisePropertyChanged(nameof(Error));
        this.RaisePropertyChanged(nameof(HasError));
    }
}
