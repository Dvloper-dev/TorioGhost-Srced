using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1045 : Class1037
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly double @double;

	[CompilerGenerated]
	private readonly double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	public double Step
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = num;
		}
	}

	public double Scale
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = num;
		}
	}

	public string Format
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = text;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = text;
		}
	}

	public Class1045(string P_0, string P_1, string P_2, double P_3, double P_4, [CallerLineNumber] int line = 0)
	{
		@string = P_1;
		@double = P_3;
		double_0 = P_4;
		double_1 = 1.0;
		double_2 = 1.0;
		string_0 = StringDecryptor.Decode_1093();
		string_1 = StringDecryptor.Decode_0();
		base._002Ector(P_0, P_2, line);
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2620()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2621()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2622()
	{
		return double_0;
	}
}
