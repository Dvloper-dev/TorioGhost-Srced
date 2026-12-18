using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns9;

[SettingCategoryAttribute("aimassist")]
internal sealed class Class403 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class403 class403 = new Class403();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_1162();

	[CompilerGenerated]
	internal double @double = 5.0;

	[CompilerGenerated]
	internal double double_0 = 10.0;

	[CompilerGenerated]
	internal double double_1 = 10.0;

	[CompilerGenerated]
	internal double double_2 = 5.3;

	[CompilerGenerated]
	internal double double_3 = 100.0;

	[CompilerGenerated]
	internal double double_4 = 0.8;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_313();

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2 = true;

	[CompilerGenerated]
	internal bool bool_3;

	[CompilerGenerated]
	internal Class1052 class1052 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	internal Class1053 class1053 = new Class1053(false, StringDecryptor.Decode_3605());

	[SettingChoice("aim_mode", "Aim Mode", new string[] { "Mouse Input", "Camera Direct", "Human" }, 912, Values = new string[] { "mouse", "camera", "human" })]
	public string property_123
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

	[SettingRange("sensitivity", "Sensitivity", 0.0, 20.0, 915, Step = 0.1, Format = "F1")]
	[SettingValues("aim_mode", new object[] { "mouse" })]
	public double property_124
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

	[SettingRange("camera_smoothness", "Aim Smoothness", 0.0, 20.0, 918, Step = 0.1, Format = "F1")]
	[SettingValues("aim_mode", new object[] { "camera" })]
	public double property_125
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

	[SettingRange("human_strength", "Strength", 1.0, 30.0, 923, Step = 1.0)]
	[SettingValues("aim_mode", new object[] { "human" })]
	public double property_126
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

	[SettingRange("max_dist", "Max Range", 3.0, 8.0, 926, Step = 0.01, Format = "F2")]
	public double property_127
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

	[SettingRange("fov_percent", "Aim Area", 0.0, 100.0, 929, Unit = "%")]
	public double property_128
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	[SettingRange("y_offset_player", "Player Y Offset", 0.0, 1.0, 932, Step = 0.01, Format = "F2")]
	public double property_129
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	[SettingEnum("aim_only_on_autoclicker", "Left Auto-Click Only", 935)]
	public bool property_130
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

	[SettingChoice("break_blocks", "Break Blocks", new string[] { "Off", "Not With Sword", "With Any Item" }, 938, Values = new string[] { "off", "no_sword", "any" })]
	public string property_131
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

	[SettingEnum("block_holding_check", "Holding Blocks", 941)]
	public bool property_132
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

	[SettingEnum("strafe_increase", "Strafe Increase", 944)]
	public bool property_133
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

	[SettingEnum("aim_vertically", "Aim Vertically", 947)]
	public bool property_134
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

	[SettingEnum("target_mobs", "Target Mobs", 951)]
	public bool property_135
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

	[SettingSlots("slot_check", "slots", "Slot Check", 954)]
	public Class1052 property_136
	{
		[CompilerGenerated]
		get
		{
			return class1052;
		}
		[CompilerGenerated]
		set
		{
			class1052 = value;
		}
	}

	[SettingFilter("item_check", "allowed_items", "Item Check", ItemFilterPreset.Weapons, 957)]
	public Class1053 property_137
	{
		[CompilerGenerated]
		get
		{
			return class1053;
		}
		[CompilerGenerated]
		set
		{
			class1053 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class403 smethod_1936()
	{
		return class403;
	}
}
