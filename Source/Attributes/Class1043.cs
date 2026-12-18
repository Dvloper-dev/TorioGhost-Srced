using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingOptions : SettingAttributeBase
{
	[CompilerGenerated]
	internal double @double = double.NegativeInfinity;

	[CompilerGenerated]
	internal double double_0 = double.PositiveInfinity;

	public double Min
	{
		[CompilerGenerated]
		get
		{
			return @double;
		}
		[CompilerGenerated]
		set
		{
			@double = value;
		}
	}

	public double Max
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public SettingOptions(string P_0, [CallerLineNumber] int line = 0)
		: base(P_0, StringDecryptor.Decode_0(), line)
	{
	}
}
