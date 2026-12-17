using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns17;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1039 : Class1037
{
	[CompilerGenerated]
	private readonly double @double;

	[CompilerGenerated]
	private readonly double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private string @string;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string? string_1;

	[CompilerGenerated]
	private string? string_2;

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
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = text;
		}
	}

	public string Unit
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

	public string? MinText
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

	public string? MaxText
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = text;
		}
	}

	public Class1039(string P_0, string P_1, double P_2, double P_3, [CallerLineNumber] int line = 0)
	{
		@double = P_2;
		double_0 = P_3;
		double_1 = 1.0;
		double_2 = 1.0;
		@string = StringDecryptor.Decode_1093();
		string_0 = StringDecryptor.Decode_0();
		base._002Ector(P_0, P_1, line);
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2588()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2589()
	{
		return double_0;
	}

	public string? method_2602(double P_0)
	{
		if (MinText == null || !(P_0 <= method_2588() + 1E-06))
		{
			if (MaxText == null || !(P_0 >= method_2589() - 1E-06))
			{
				return null;
			}
			return MaxText;
		}
		return MinText;
	}
}
