using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("lookingblocks")]
internal sealed class Class775 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class775 class775 = new Class775();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal double @double = 0.25;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal int @int = -1;

	[CompilerGenerated]
	internal double double_0 = 1.8;

	[SettingEnum("fill", "Fill Block Faces", 272)]
	public bool property_365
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

	[SettingRange("fill_opacity", "Fill Opacity", 0.05, 0.9, 275, Step = 0.01, Scale = 100.0, Unit = "%")]
	[SettingValues("fill", new object[] { true })]
	public double property_366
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

	[SettingEnum("rainbow", "Rainbow Mode", 278)]
	public bool property_367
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

	[SettingColor("color_hue", "Color", 281)]
	[SettingValues("rainbow", new object[] { false })]
	public int property_368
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

	[SettingRange("line_thickness", "Line Thickness", 0.5, 5.0, 284, Step = 0.1, Format = "F1", Unit = " px")]
	public double property_369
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
	public static Class775 smethod_3681()
	{
		return class775;
	}
}
