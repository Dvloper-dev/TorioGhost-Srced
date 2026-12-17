using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("lookingblocks")]
internal sealed class Class775 : Class1029
{
	[CompilerGenerated]
	private static readonly Class775 class775 = new Class775();

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private double @double = 0.25;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private int @int = -1;

	[CompilerGenerated]
	private double double_0 = 1.8;

	[Class1038("fill", "Fill Block Faces", 272)]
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
			@bool = flag;
		}
	}

	[Class1039("fill_opacity", "Fill Opacity", 0.05, 0.9, 275, Step = 0.01, Scale = 100.0, Unit = "%")]
	[Class1050("fill", new object[] { true })]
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
			@double = num;
		}
	}

	[Class1038("rainbow", "Rainbow Mode", 278)]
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
			bool_0 = flag;
		}
	}

	[Class1040("color_hue", "Color", 281)]
	[Class1050("rainbow", new object[] { false })]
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
			@int = num;
		}
	}

	[Class1039("line_thickness", "Line Thickness", 0.5, 5.0, 284, Step = 0.1, Format = "F1", Unit = " px")]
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
			double_0 = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class775 smethod_3681()
	{
		return class775;
	}
}
