using System;

namespace Vrcm.Services.Base;

[AttributeUsage(AttributeTargets.Class)]
public class VrcmServiceAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}