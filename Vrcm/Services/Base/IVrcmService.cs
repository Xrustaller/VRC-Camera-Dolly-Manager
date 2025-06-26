using System;

namespace Vrcm.Services.Base;

public interface IVrcmService : IDisposable
{
    void Init();
    void Restart();
    void Exit();
}