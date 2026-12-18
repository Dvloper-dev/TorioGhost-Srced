using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns10;

[SettingCategoryAttribute("doubleclicker")]
internal sealed class Class471 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class471 class471 = new Class471();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2 = true;

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_313();

	[CompilerGenerated]
	internal Class1052 class1052 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	internal Class1052 class1052_0 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	internal Class1053 class1053 = new Class1053(false, StringDecryptor.Decode_3615());

	[CompilerGenerated]
	internal Class1053 class1053_0 = new Class1053(false, StringDecryptor.Decode_2084());

	[SettingEnum("left_enabled", "Left Click", 269)]
	public bool property_217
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

	[SettingEnum("right_enabled", "Right Click", 272)]
	public bool property_218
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

	[SettingEnum("right_bridge_mode", "Bridge Mode", 275)]
	[SettingValues("right_enabled", new object[] { true })]
	public bool property_219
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

	[SettingEnum("menu_check", "Avoid Menus", 278)]
	public bool property_220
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

	[SettingChoice("break_blocks", "Break Blocks", new string[] { "Off", "Not With Sword", "With Any Item" }, 282, Values = new string[] { "off", "no_sword", "any" })]
	public string property_221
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

	[SettingSlots("left_slot_check", "left_slots", "Left Slot Check", 285)]
	public Class1052 property_222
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

	[SettingSlots("right_slot_check", "right_slots", "Right Slot Check", 288)]
	public Class1052 property_223
	{
		[CompilerGenerated]
		get
		{
			return class1052_0;
		}
		[CompilerGenerated]
		set
		{
			class1052_0 = value;
		}
	}

	[SettingFilter("left_item_check", "left_allowed_items", "Left Item Check", ItemFilterPreset.Weapons, 291)]
	public Class1053 property_224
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

	[SettingFilter("right_item_check", "right_allowed_items", "Right Item Check", ItemFilterPreset.RightClick, 294)]
	public Class1053 property_225
	{
		[CompilerGenerated]
		get
		{
			return class1053_0;
		}
		[CompilerGenerated]
		set
		{
			class1053_0 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class471 smethod_2205()
	{
		return class471;
	}
}
