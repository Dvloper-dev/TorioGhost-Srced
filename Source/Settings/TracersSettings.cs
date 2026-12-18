using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns15;

[SettingCategoryAttribute("tracers")]
internal sealed class Class829 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class829 class829 = new Class829();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_237();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal int int_0;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal int int_1 = -1;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal double @double = 1.0;

	[CompilerGenerated]
	internal double double_0 = 1.5;

	[SettingItems("targets", "Targets", ItemFilterPreset.ESPTargets, 260)]
	public string property_419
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

	[SettingChoice("target_position", "Target Position", new string[] { "Eye (Head)", "Center (Body)", "Feet" }, 263)]
	public int property_420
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

	[SettingChoice("tracer_origin", "Tracer Origin", new string[] { "Bottom", "Center", "Top" }, 266)]
	public int property_421
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	[SettingEnum("rainbow", "Rainbow Mode", 269)]
	public bool property_422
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

	[SettingColor("color_hue", "Color", 272)]
	[SettingValues("rainbow", new object[] { false })]
	public int property_423
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	[SettingEnum("glow", "Glow", 275)]
	public bool property_424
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

	[SettingRange("glow_strength", "Glow Strength", 0.25, 2.0, 278, Step = 0.05, Scale = 100.0, Unit = "%")]
	[SettingValues("glow", new object[] { true })]
	public double property_425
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

	[SettingRange("line_thickness", "Line Thickness", 0.5, 5.0, 281, Step = 0.1, Format = "F1", Unit = " px")]
	public double property_426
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
	public static Class829 smethod_3884()
	{
		return class829;
	}
}
