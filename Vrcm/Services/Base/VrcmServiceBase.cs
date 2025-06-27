using System.Reflection;

namespace Vrcm.Services.Base;

public abstract class VrcmServiceBase : IVrcmService
{
    public VrcmServiceAttribute? Attribute => GetType().GetCustomAttribute<VrcmServiceAttribute>();
    public abstract void Init();

    public virtual void Restart()
    {
    }

    public virtual void Exit()
    {
    }

    public virtual void Dispose()
    {
    }
}