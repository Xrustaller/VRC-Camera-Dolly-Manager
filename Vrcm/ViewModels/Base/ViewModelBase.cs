using ReactiveUI;

namespace Vrcm.ViewModels.Base;

public class ViewModelBase : ReactiveObject
{
    public virtual void OnDestroy()
    {
    }
}