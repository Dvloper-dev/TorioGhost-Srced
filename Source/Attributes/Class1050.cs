using System;
using System.Runtime.CompilerServices;

namespace ns4;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
internal sealed class Class1050(string, params object[] values) : Attribute()
{
	[CompilerGenerated]
	private readonly string @string = P_0;

	[CompilerGenerated]
	private readonly object[] array = values;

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
