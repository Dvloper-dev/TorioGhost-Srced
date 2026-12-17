using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns18;
using ns4;

namespace ns7;

[Class1036("oreminer")]
internal sealed class Class276 : Class1029
{
	[CompilerGenerated]
	private static readonly Class276 class276 = new Class276();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_960();

	[CompilerGenerated]
	private double @double = 4.5;

	[CompilerGenerated]
	private bool bool_0;

	public const int @int = 730;

	[CompilerGenerated]
	private int int_0 = 730;

	[CompilerGenerated]
	private bool bool_1 = true;

	[CompilerGenerated]
	private bool bool_2 = true;

	[CompilerGenerated]
	private int int_1 = 360;

	[CompilerGenerated]
	private int int_2;

	[Class1044("assist", "Mode", "Assist", "Regen", 962)]
	public bool property_73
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

	[Class1041("target_ore", "Target Ore", new string[] { "Redstone", "Diamond", "Ancient Debris", "Emerald", "Gold", "Iron", "Coal", "Lapis", "Copper", "All Ores" }, 965, Values = new string[] { "Redstone", "Diamond", "Ancient Debris", "Emerald", "Gold", "Iron", "Coal", "Lapis", "Copper", "All Ores" })]
	public string property_74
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

	[Class1039("reach_distance", "Reach Distance", 2.0, 6.0, 969, Step = 0.1, Format = "F1", Unit = " m")]
	public double property_75
	{
		[CompilerGenerated]
		get
		{
			return @double;
		}
		[CompilerGenerated]
		set
		{
			@double = num;
		}
	}

	[Class1044("silent", "Rotation", "Silent", "Camera", 972)]
	[Class1050("assist", new object[] { false })]
	public bool property_76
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

	[Class1039("aim_speed", "Aim Speed", 60.0, 730.0, 977, Step = 10.0, Unit = "°/s", MaxText = "Instant")]
	[Class1050("assist", new object[] { false })]
	public int property_77
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = num;
		}
	}

	[Class1038("switch_back", "Switch Back", 980)]
	[Class1050("assist", new object[] { false })]
	public bool property_78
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

	[Class1038("restore_aim", "Restore Aim", 983)]
	[Class1050("assist", new object[] { false })]
	public bool property_79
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

	[Class1039("assist_speed", "Assist Speed", 60.0, 1440.0, 986, Step = 10.0, Unit = "°/s")]
	[Class1050("assist", new object[] { true })]
	public int property_80
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = num;
		}
	}

	[Class1043("pickaxe_slot", 989, Min = 0.0, Max = 8.0)]
	public int property_81
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class276 smethod_1502()
	{
		return class276;
	}
}
