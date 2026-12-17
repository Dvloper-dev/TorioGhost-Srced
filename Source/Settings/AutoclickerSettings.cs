using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns9;

[Class1036("autoclicker")]
internal sealed class Class424 : Class1029
{
	[CompilerGenerated]
	private static readonly Class424 class424 = new Class424();

	private const double @double = 1.0;

	private const double double_0 = 50.0;

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(13.4, 13.4);

	[CompilerGenerated]
	private Struct444 struct444_0 = new Struct444(20.0, 20.0);

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private bool bool_1 = true;

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_313();

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private Class1052 class1052 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	private Class1052 class1052_0 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	private Class1053 class1053 = new Class1053(false, StringDecryptor.Decode_3615());

	[CompilerGenerated]
	private Class1053 class1053_0 = new Class1053(false, StringDecryptor.Decode_2084());

	[Class1038("left_enabled", "Left Click", 1153)]
	public bool property_148
	{
		[CompilerGenerated]
		get
		{
			return @bool;
		}
		[CompilerGenerated]
		set
		{
			@bool = flag;
		}
	}

	[Class1038("right_enabled", "Right Click", 1156)]
	public bool property_149
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = flag;
		}
	}

	[Class1045("left_cps_min", "left_cps_max", "Left CPS", 1.0, 50.0, 1160, Step = 0.1, Format = "F1")]
	public Struct444 property_150
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = @struct;
		}
	}

	[Class1045("right_cps_min", "right_cps_max", "Right CPS", 1.0, 50.0, 1163, Step = 0.1, Format = "F1")]
	public Struct444 property_151
	{
		[CompilerGenerated]
		get
		{
			return struct444_0;
		}
		[CompilerGenerated]
		set
		{
			struct444_0 = @struct;
		}
	}

	[Class1039("jitter_strength", "Jitter", 0.0, 10.0, 1167, Step = 0.1, Format = "F1", MinText = "Off")]
	public double property_152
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

	[Class1038("menu_check", "Avoid Menus", 1171)]
	public bool property_153
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = flag;
		}
	}

	[Class1041("break_blocks", "Break Blocks", new string[] { "Off", "Not With Sword", "With Any Item" }, 1175, Values = new string[] { "off", "no_sword", "any" })]
	public string property_154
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

	[Class1038("priming", "Priming", 1179)]
	public bool property_155
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = flag;
		}
	}

	[Class1038("hit_select", "Hit Select", 1182)]
	public bool property_156
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = flag;
		}
	}

	[Class1047("left_slot_check", "left_slots", "Left Slot Check", 1185)]
	public Class1052 property_157
	{
		[CompilerGenerated]
		get
		{
			return class1052;
		}
		[CompilerGenerated]
		set
		{
			class1052 = @class;
		}
	}

	[Class1047("right_slot_check", "right_slots", "Right Slot Check", 1188)]
	public Class1052 property_158
	{
		[CompilerGenerated]
		get
		{
			return class1052_0;
		}
		[CompilerGenerated]
		set
		{
			class1052_0 = @class;
		}
	}

	[Class1048("left_item_check", "left_allowed_items", "Left Item Check", ItemFilterPreset.Weapons, 1191)]
	public Class1053 property_159
	{
		[CompilerGenerated]
		get
		{
			return class1053;
		}
		[CompilerGenerated]
		set
		{
			class1053 = @class;
		}
	}

	[Class1048("right_item_check", "right_allowed_items", "Right Item Check", ItemFilterPreset.RightClick, 1194)]
	public Class1053 property_160
	{
		[CompilerGenerated]
		get
		{
			return class1053_0;
		}
		[CompilerGenerated]
		set
		{
			class1053_0 = @class;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class424 smethod_2030()
	{
		return class424;
	}

	[SpecialName]
	public bool method_1275()
	{
		return property_152 > 0.0;
	}
}
