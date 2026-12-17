using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("jumpcircle")]
internal sealed class Class761 : Class1029
{
	[CompilerGenerated]
	private static readonly Class761 class761 = new Class761();

	[CompilerGenerated]
	private double @double = 1.2;

	[CompilerGenerated]
	private double double_0 = 1.0;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private int @int = -1;

	[Class1039("radius", "Radius", 0.5, 3.0, 211, Step = 0.1, Format = "F1")]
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
			@double = num;
		}
	}

	[Class1039("duration", "Duration", 0.3, 3.0, 214, Step = 0.1, Format = "F1", Unit = " s")]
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
			double_0 = num;
		}
	}

	[Class1038("rainbow", "Rainbow Mode", 217)]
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
			@bool = flag;
		}
	}

	[Class1040("color_hue", "Color", 220)]
	[Class1050("rainbow", new object[] { false })]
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
			@int = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class761 smethod_3627()
	{
		return class761;
	}
}
