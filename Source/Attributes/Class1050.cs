using System;
using System.Runtime.CompilerServices;

namespace ns4;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
internal sealed class SettingValues(string P_0, params object[] values) : Attribute()
{
	[CompilerGenerated]
	internal string @string = P_0;

	[CompilerGenerated]
	internal object[] array = values;

	[SpecialName]
	[CompilerGenerated]
	public string method_2635()
	{
		return P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public object[] method_2636()
	{
		return values;
	}
}
