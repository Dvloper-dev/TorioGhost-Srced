using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns0;

public class Class176 : EventArgs
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_866()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_867()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_868()
	{
		return int_0;
	}

	[SpecialName]
	public double method_869()
	{
		if (method_868() <= 0)
		{
			return 0.0;
		}
		return (double)method_867() / (double)method_868();
	}

	public Class176(string P_0, int P_1, int P_2)
	{
		Class1057.smethod_4783(121256412L);
		base._002Ector();
		@string = P_0;
		@int = P_1;
		int_0 = P_2;
	}
}
