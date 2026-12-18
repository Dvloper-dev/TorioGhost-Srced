using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns17;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingRange : SettingAttributeBase
{
	[CompilerGenerated]
	internal double @double;

	[CompilerGenerated]
	internal double double_0;

	[CompilerGenerated]
	internal double double_1;

	[CompilerGenerated]
	internal double double_2;

	[CompilerGenerated]
	internal string @string;

	[CompilerGenerated]
	internal string CardId;

	[CompilerGenerated]
	internal string? string_1;

	[CompilerGenerated]
	internal string? string_2;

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
			double_1 = value;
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
			double_2 = value;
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
			@string = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return CardId;
		}
		[CompilerGenerated]
		set
		{
			CardId = value;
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
			string_1 = value;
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
			string_2 = value;
		}
	}

	public SettingRange(string P_0, string P_1, double P_2, double P_3, [CallerLineNumber] int line = 0)
	{
		@double = P_2;
		double_0 = P_3;
		double_1 = 1.0;
		double_2 = 1.0;
		@string = StringDecryptor.Decode_1093();
		CardId = StringDecryptor.Decode_0();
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
