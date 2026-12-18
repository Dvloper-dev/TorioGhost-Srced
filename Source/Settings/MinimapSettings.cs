using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("minimap")]
internal sealed class Class781 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class781 class781 = new Class781();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3273();

	[CompilerGenerated]
	internal double @double = 48.0;

	[CompilerGenerated]
	internal double double_0 = 48.0;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal bool bool_2 = true;

	[CompilerGenerated]
	internal bool bool_3;

	[CompilerGenerated]
	internal double double_1 = 9.0;

	[CompilerGenerated]
	internal int @int = -1;

	[SettingChoice("style", "Style", new string[] { "Map", "Radar" }, 825, Values = new string[] { "map", "radar" })]
	public string property_370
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

	[SettingRange("range", "Range", 16.0, 96.0, 828, Unit = " m")]
	[SettingValues("style", new object[] { "map" })]
	public double property_371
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

	[SettingRange("radar_range", "Range", 8.0, 200.0, 832, Unit = " m")]
	[SettingValues("style", new object[] { "radar" })]
	public double property_372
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

	[SettingEnum("show_players", "Show Players", 835)]
	[SettingValues("style", new object[] { "map" })]
	public bool property_373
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

	[SettingEnum("player_heads", "Player Heads", 839)]
	public bool property_374
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	[SettingEnum("show_names", "Show Names", 842)]
	public bool property_375
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	[SettingEnum("track_friends", "Track Friends", 846)]
	public bool property_376
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	[SettingEnum("cave_mode", "Cave Mode", 849)]
	[SettingValues("style", new object[] { "map" })]
	public bool property_377
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	[SettingRange("roundness", "Roundness", 0.0, 100.0, 853, Unit = " %")]
	public double property_378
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

	[SettingColor("color_hue", "Color", 857)]
	public int property_379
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

	[SpecialName]
	[CompilerGenerated]
	public static Class781 smethod_3707()
	{
		return class781;
	}
}
