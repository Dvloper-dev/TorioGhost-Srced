using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("hitparticles")]
internal sealed class Class748 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class748 class748 = new Class748();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal int int_0 = -1;

	[CompilerGenerated]
	internal int int_1 = 10;

	[CompilerGenerated]
	internal double @double = 1.0;

	[SettingChoice("style", "Style", new string[] { "Stars", "Rings", "Hearts" }, 420)]
	public int property_331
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

	[SettingEnum("glow", "Glow Effect", 423)]
	public bool property_332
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

	[SettingEnum("rainbow", "Rainbow Mode", 426)]
	public bool property_333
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

	[SettingColor("color_hue", "Color", 429)]
	[SettingValues("rainbow", new object[] { false })]
	public int property_334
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

	[SettingRange("count", "Particle Count", 3.0, 25.0, 432)]
	public int property_335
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

	[SettingRange("size", "Particle Size", 0.5, 3.0, 435, Step = 0.1, Format = "F1", Unit = "x")]
	public double property_336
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

	[SpecialName]
	[CompilerGenerated]
	public static Class748 smethod_3597()
	{
		return class748;
	}
}
