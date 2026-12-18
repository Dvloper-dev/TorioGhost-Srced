using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("playertrail")]
internal sealed class Class811 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class811 class811 = new Class811();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal int int_0 = -1;

	[CompilerGenerated]
	internal double @double = 3.0;

	[CompilerGenerated]
	internal double double_0 = 2.0;

	[SettingChoice("mode", "Mode", new string[] { "Line", "Breadcrumbs", "Poop" }, 365)]
	public int property_395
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

	[SettingEnum("glow", "Glow Effect", 368)]
	public bool property_396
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

	[SettingEnum("rainbow", "Rainbow Mode", 371)]
	public bool property_397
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

	[SettingColor("color_hue", "Color", 374)]
	[SettingValues("rainbow", new object[] { false })]
	[SettingValues("mode", new object[] { 0, 1 })]
	public int property_398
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

	[SettingRange("length", "Trail Length", 1.0, 8.0, 377, Step = 0.1, Format = "F1", Unit = " s")]
	public double property_399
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

	[SettingRange("thickness", "Line Thickness", 0.5, 5.0, 380, Step = 0.1, Format = "F1", Unit = " px")]
	public double property_400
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
	public static Class811 smethod_3825()
	{
		return class811;
	}
}
