using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns7;

[SettingCategoryAttribute("cheststealer")]
internal sealed class Class236 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class236 class236 = new Class236();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3440();

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(60.0, 120.0);

	[CompilerGenerated]
	internal int @int = 150;

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingItems("items", "Take", ItemFilterPreset.ChestStealer, 262)]
	public string property_49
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

	[SettingRange3("delay_min", "delay_max", "Click Delay", 20.0, 300.0, 265, Unit = " ms")]
	public Struct444 property_50
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = value;
		}
	}

	[SettingRange("start_delay", "Start Delay", 0.0, 1000.0, 269, Step = 10.0, Unit = " ms")]
	public int property_51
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

	[SettingEnum("auto_close", "Auto Close", 273)]
	public bool property_52
	{
		[CompilerGenerated]
		get
		{
			return @bool;
		}
		[CompilerGenerated]
		set
		{
			@bool = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class236 smethod_1340()
	{
		return class236;
	}
}
