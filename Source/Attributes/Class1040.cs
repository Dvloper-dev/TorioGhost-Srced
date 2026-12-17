using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns17;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1040 : Class1037
{
	public const int @int = -1;

	[CompilerGenerated]
	private int int_0 = -1;

	public int DefaultHue
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = num;
		}
	}

	public Class1040(string P_0, string P_1, [CallerLineNumber] int line = 0)
		: base(P_0, P_1, line)
	{
	}
}
