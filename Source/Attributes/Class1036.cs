using System;
using System.Runtime.CompilerServices;

namespace ns4;

[AttributeUsage(AttributeTargets.Class)]
internal sealed class SettingCategoryAttribute(string name) : Attribute()
{
    [CompilerGenerated]
    internal string @string = name;

    [SpecialName]
    [CompilerGenerated]
    public string method_2584()
    {
        return name;
    }
}
