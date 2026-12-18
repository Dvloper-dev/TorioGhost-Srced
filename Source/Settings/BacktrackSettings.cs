using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns10;

[SettingCategoryAttribute("backtrack")]
internal sealed class Class463 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class463 class463 = new Class463();

	public const int @int = 0;

	public const int int_0 = 1;

	public const int int_1 = 2;

	[CompilerGenerated]
	internal int int_2;

	public const int int_3 = 0;

	public const int int_4 = 1;

	[CompilerGenerated]
	internal int int_5;

	[CompilerGenerated]
	internal int int_6 = 120;

	[CompilerGenerated]
	internal int int_7 = 120;

	[CompilerGenerated]
	internal int int_8 = 80;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal int int_9;

	[CompilerGenerated]
	internal int int_10 = -1;

	[CompilerGenerated]
	internal int int_11 = 5000;

	[SettingChoice("mode", "Mode", new string[] { "Flow Mode", "Hold Mode", "Drop Mode" }, 278)]
	public int property_200
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	[SettingChoice("packet_mode", "Packet Mode", new string[] { "Move Packets", "All" }, 286)]
	public int property_201
	{
		[CompilerGenerated]
		get
		{
			return int_5;
		}
		[CompilerGenerated]
		set
		{
			int_5 = value;
		}
	}

	[SettingRange("delay", "Delay", 0.0, 2000.0, 289, Unit = " ms")]
	[SettingValues("mode", new object[] { 0 })]
	public int property_202
	{
		[CompilerGenerated]
		get
		{
			return int_6;
		}
		[CompilerGenerated]
		set
		{
			int_6 = value;
		}
	}

	[SettingRange("drop_interval", "Drop Interval", 10.0, 1000.0, 292, Unit = " ms")]
	[SettingValues("mode", new object[] { 2 })]
	public int property_203
	{
		[CompilerGenerated]
		get
		{
			return int_7;
		}
		[CompilerGenerated]
		set
		{
			int_7 = value;
		}
	}

	[SettingRange("drop_duration", "Drop Duration", 10.0, 200.0, 295, Unit = " ms")]
	[SettingValues("mode", new object[] { 2 })]
	public int property_204
	{
		[CompilerGenerated]
		get
		{
			return int_8;
		}
		[CompilerGenerated]
		set
		{
			int_8 = value;
		}
	}

	[SettingEnum("show_visual", "Show Real Position", 299)]
	public bool property_205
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

	[SettingChoice("visual_style", "Visual Style", new string[] { "Box", "Chams", "Cropped Box" }, 302)]
	[SettingValues("show_visual", new object[] { true })]
	public int property_206
	{
		[CompilerGenerated]
		get
		{
			return int_9;
		}
		[CompilerGenerated]
		set
		{
			int_9 = value;
		}
	}

	[SettingColor("color_hue", "Color", 306, DefaultHue = 186)]
	[SettingValues("show_visual", new object[] { true })]
	public int property_207
	{
		[CompilerGenerated]
		get
		{
			return int_10;
		}
		[CompilerGenerated]
		set
		{
			int_10 = value;
		}
	}

	[SettingRange("max_hold_time", "Forced Release", 1000.0, 10000.0, 310, Scale = 0.001, Format = "F1", Unit = " s")]
	[SettingValues("mode", new object[] { 1 })]
	public int property_208
	{
		[CompilerGenerated]
		get
		{
			return int_11;
		}
		[CompilerGenerated]
		set
		{
			int_11 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class463 smethod_2180()
	{
		return class463;
	}
}
