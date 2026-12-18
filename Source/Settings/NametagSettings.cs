using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns14;

[SettingCategoryAttribute("nametag")]
internal sealed class Class800 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class800 class800 = new Class800();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_237();

	[CompilerGenerated]
	internal bool bool_2 = true;

	[CompilerGenerated]
	internal bool bool_3 = true;

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_1369();

	[CompilerGenerated]
	internal double @double = 12.0;

	[CompilerGenerated]
	internal double double_0 = 100.0;

	[SettingEnum("show_name", "Show Player Name", 544)]
	public bool property_385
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

	[SettingEnum("show_dist", "Show Distance", 547)]
	public bool property_386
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

	[SettingEnum("show_item", "Show Held Item", 550)]
	public bool property_387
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

	[SettingItems("targets", "Targets", ItemFilterPreset.ESPTargets, 554)]
	public string property_388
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

	[SettingEnum("friend_green", "Friend Color", 557)]
	public bool property_389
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

	[SettingEnum("background", "Name Background", 560)]
	public bool property_390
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

	[SettingChoice("font", "Font", new string[] { }, 563, Source = "fonts")]
	public string property_391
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

	[SettingRange("font_size", "Font Size", 8.0, 32.0, 566, Unit = " px")]
	public double property_392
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

	[SettingRange("max_distance", "Max Distance", 10.0, 300.0, 569, Unit = " m")]
	public double property_393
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

	[SpecialName]
	[CompilerGenerated]
	public static Class800 smethod_3787()
	{
		return class800;
	}
}
