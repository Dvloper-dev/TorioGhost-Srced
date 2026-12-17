using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1047 : Class1037
{
	[CompilerGenerated]
	private readonly string @string;

	public Class1047(string P_0, string P_1, string P_2, [CallerLineNumber] int line = 0)
	{
		@string = P_1;
		base._002Ector(P_0, P_2, line);
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2631()
	{
		return @string;
	}
}
