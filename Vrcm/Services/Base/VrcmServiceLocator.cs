using System;
using System.Collections.Generic;
using System.Reflection;
using Vrcm.Utility;

namespace Vrcm.Services.Base;

public static class VrcmServiceLocator
{
    private class ServiceEntry(IVrcmService instance)
    {
        public readonly IVrcmService Instance = instance;
        public bool Initialized = false;
    }
    
    private static readonly Dictionary<Type, ServiceEntry> Services = new();
    
    public static void Register<T>(T service) where T : class, IVrcmService
    {
        if (Services.ContainsKey(service.GetType()))
        {
            throw new Exception("Service is already registered");
        }
        
        ServiceEntry entry = new(service);
        Services[typeof(T)] =  entry;
        
        try
        {
            entry.Instance.Init();
            entry.Initialized = true;
        }
        catch (Exception e)
        {
            Services.Remove(typeof(T));
            LogManager.ErrorLog(e, $"Error restart service {typeof(T).Name}");
        }
    }
    
    public static T Get<T>() where T : class, IVrcmService
    {
        Type type = typeof(T);
        if (!Services.TryGetValue(type, out ServiceEntry? entry))
        {
            throw new Exception($"No service found for {type}");
        }

        if (entry.Initialized)
        {
            return (T)entry.Instance;
        }
        
        try
        {
            entry.Instance.Init();
            entry.Initialized = true;
        }
        catch (Exception e)
        {
            LogManager.ErrorLog(e, $"Error initializing service {type.Name}");
        }

        return (T)entry.Instance;
    }
    
    public static void InitAllFromAssembly(Assembly asm)
    {
        foreach (Type type in asm.GetTypes())
        {
            if (!typeof(IVrcmService).IsAssignableFrom(type) || type.IsInterface || type.IsAbstract)
            {
                continue;
            }

            try
            {
                if (Activator.CreateInstance(type) is not IVrcmService instance)
                    continue;

                ServiceEntry entry = new(instance);
                Services[type] = entry;
            }
            catch (Exception e)
            {
                Services.Remove(type);
                LogManager.ErrorLog(e, $"Error add service {type.Name}");
            }
        }

        InitAll();
    }

    public static void InitAll()
    {
        foreach ((Type type, ServiceEntry entry) in Services)
        {
            if (entry.Initialized) continue;
            try
            {
                entry.Instance.Init();
                entry.Initialized = true;
            }
            catch (Exception e)
            {
                Services.Remove(type);
                LogManager.ErrorLog(e, $"Error restart service {type.Name}");
            }
        }
    }
    
    public static void RestartAll()
    {
        foreach ((Type type, ServiceEntry entry) in Services)
        {
            if (!entry.Initialized) continue;
            try
            {
                entry.Instance.Restart();
            }
            catch (Exception e)
            {
                LogManager.ErrorLog(e, $"Error restart service {type.Name}");
            }
        }
    }
    
    public static void ExitAll()
    {
        foreach ((Type type, ServiceEntry entry) in Services)
        {
            if (!entry.Initialized) continue;
            try
            {
                entry.Instance.Exit();
            }
            catch (Exception e)
            {
                LogManager.ErrorLog(e, $"Error exit service {type.Name}");
            }
        }
    }
}