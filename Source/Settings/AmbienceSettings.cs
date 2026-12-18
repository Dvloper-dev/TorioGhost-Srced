using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns10;

[SettingCategoryAttribute("ambience")]
internal sealed class Class542 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class542 class542 = new Class542();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_2600();

	[CompilerGenerated]
	internal int @int = 1000;

	[CompilerGenerated]
	internal double @double;

	[SettingChoice("preset", "Preset", new string[] { "Day", "Noon", "Sunset", "Night", "Midnight", "Sunrise" }, 136, Values = new string[] { "Day", "Noon", "Sunset", "Night", "Midnight", "Sunrise" })]
	public string property_261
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

	[SettingRange("time", "Time", 0.0, 24000.0, 140, Unit = " ticks")]
	public int property_262
	{
		[CompilerGenerated]
		get
		{
			return @int;
		}
		[CompilerGenerated]
		set
		{
			@int = value;
		}
	}

	[SettingRange("weather_strength", "Rain Weather", 0.0, 1.0, 143, Step = 0.1, Format = "F1")]
	public double property_263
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

	[SpecialName]
	[CompilerGenerated]
	public static Class542 smethod_2427()
	{
		return class542;
	}

	public static int smethod_2428(string P_0)
	{
		if (!(P_0 == StringDecryptor.Decode_3653()))
		{
			if (!(P_0 == StringDecryptor.Decode_3654()))
			{
				if (!(P_0 == StringDecryptor.Decode_2601()))
				{
					if (!(P_0 == StringDecryptor.Decode_3655()))
					{
						if (P_0 == StringDecryptor.Decode_3656())
						{
							return 22000;
						}
						return 1000;
					}
					return 18000;
				}
				return 14000;
			}
			return 12000;
		}
		return 6000;
	}
}
