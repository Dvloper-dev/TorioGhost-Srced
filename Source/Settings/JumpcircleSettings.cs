using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("jumpcircle")]
internal sealed class Class761 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class761 class761 = new Class761();

	[CompilerGenerated]
	internal double @double = 1.2;

	[CompilerGenerated]
	internal double double_0 = 1.0;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal int @int = -1;

	[SettingRange("radius", "Radius", 0.5, 3.0, 211, Step = 0.1, Format = "F1")]
	public double property_344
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

	[SettingRange("duration", "Duration", 0.3, 3.0, 214, Step = 0.1, Format = "F1", Unit = " s")]
	public double property_345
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

	[SettingEnum("rainbow", "Rainbow Mode", 217)]
	public bool property_346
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

	[SettingColor("color_hue", "Color", 220)]
	[SettingValues("rainbow", new object[] { false })]
	public int property_347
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

	[SpecialName]
	[CompilerGenerated]
	public static Class761 smethod_3627()
	{
		return class761;
	}
}
