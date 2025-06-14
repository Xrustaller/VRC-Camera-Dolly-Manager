using System;
using System.Collections.Generic;
using System.Reflection;
using Vrcm.Utility;

namespace Vrcm.Services.Base;

public static class VrcmServiceLocator
{
    private static readonly Dictionary<Type, IVrcmService> Services = new();

    public static void Register<T>(T service) where T : class, IVrcmService
    {
        Services[typeof(T)] = service;
    }

    public static T Get<T>() where T : class, IVrcmService
    {
        return (Services.TryGetValue(typeof(T), out IVrcmService? service) ? service as T : null) ?? throw new Exception($"No service found for {typeof(T)}");
    }

    public static void InitAllFromAssembly(Assembly asm)
    {
        foreach (Type type in asm.GetTypes())
        {
            if (!typeof(IVrcmService).IsAssignableFrom(type) || type.IsInterface || type.IsAbstract)
                continue;

            if (Activator.CreateInstance(type) is not IVrcmService instance)
            {
                continue;
            }
            
            Services[type] = instance;
            try
            {
                instance.Init();
            }
            catch (Exception e)
            {
                Services.Remove(type);
                LogManager.ErrorLog(e, $"Error initializing service {type.Name}");
            }
        }
    }
    
    public static void RestartAll()
    {
        foreach (KeyValuePair<Type, IVrcmService> service in Services)
        {
            try
            {
                service.Value.Restart();
            }
            catch (Exception e)
            {
                LogManager.ErrorLog(e, $"Error restart service {service.Key.Name}");
            }
        }
    }

    public static void ExitAll()
    {
        foreach (KeyValuePair<Type, IVrcmService> service in Services)
        {
            try
            {
                service.Value.Exit();
            }
            catch (Exception e)
            {
                LogManager.ErrorLog(e, $"Error exit service {service.Key.Name}");
            }
        }
    }
}