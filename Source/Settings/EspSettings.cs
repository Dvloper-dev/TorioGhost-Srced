using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns13;

[SettingCategoryAttribute("esp")]
internal sealed class Class722 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class722 class722 = new Class722();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal int int_0 = -1;

	[CompilerGenerated]
	internal double @double;

	[CompilerGenerated]
	internal int int_1;

	[CompilerGenerated]
	internal double double_0;

	[CompilerGenerated]
	internal double double_1 = 1.5;

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_237();

	[SettingChoice("mode", "Mode", new string[] { "2D Box", "3D Box", "Duck", "Chams Fill", "Chams Skeleton", "Chams Outline" }, 780)]
	public int property_318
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

	[SettingEnum("box", "Outline", 784)]
	[SettingValues("mode", new object[] { 0, 1, 3 })]
	public bool property_319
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

	[SettingEnum("rainbow", "Rainbow Mode", 787)]
	[SettingValues("mode", new object[] { 0, 1, 3, 4, 5 })]
	public bool property_320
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

	[SettingColor("color_hue", "Color", 790)]
	[SettingValues("rainbow", new object[] { false })]
	[SettingValues("mode", new object[] { 0, 1, 3, 4, 5 })]
	public int property_321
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

	[SettingRange("glow_strength", "Glow", 0.0, 2.0, 795, Step = 0.05, Scale = 100.0, Unit = "%", MinText = "Off")]
	[SettingValues("mode", new object[] { 0, 1, 3, 4, 5 })]
	public double property_322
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

	[SettingChoice("chams_style", "Style", new string[] { "Plain", "Ink", "Ember", "Void" }, 801)]
	[SettingValues("mode", new object[] { 5 })]
	public int property_323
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

	[SettingRange("fill_opacity", "Fill", 0.0, 1.0, 806, Step = 0.01, Scale = 100.0, Unit = "%", MinText = "Off")]
	[SettingValues("mode", new object[] { 0, 1, 3, 5 })]
	public double property_324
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

	[SettingRange("line_thickness", "Line Thickness", 0.5, 5.0, 811, Step = 0.1, Format = "F1", Unit = " px")]
	[SettingValues("mode", new object[] { 0, 1, 3, 4, 5 })]
	public double property_325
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

	[SettingEnum("self", "Show Self", 816)]
	[SettingValues("mode", new object[] { 3, 4, 5 })]
	public bool property_326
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

	[SettingItems("targets", "Targets", ItemFilterPreset.ESPTargets, 820)]
	public string property_327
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

	[SpecialName]
	[CompilerGenerated]
	public static Class722 smethod_3504()
	{
		return class722;
	}

	[SpecialName]
	public bool method_1898()
	{
		return property_322 > 0.0;
	}

	[SpecialName]
	public bool method_1899()
	{
		return property_324 > 0.0;
	}
}
