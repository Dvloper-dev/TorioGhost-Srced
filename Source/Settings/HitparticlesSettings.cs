using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("hitparticles")]
internal sealed class Class748 : Class1029
{
	[CompilerGenerated]
	private static readonly Class748 class748 = new Class748();

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private int int_0 = -1;

	[CompilerGenerated]
	private int int_1 = 10;

	[CompilerGenerated]
	private double @double = 1.0;

	[Class1041("style", "Style", new string[] { "Stars", "Rings", "Hearts" }, 420)]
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
			@int = num;
		}
	}

	[Class1038("glow", "Glow Effect", 423)]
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
			@bool = flag;
		}
	}

	[Class1038("rainbow", "Rainbow Mode", 426)]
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
			bool_0 = flag;
		}
	}

	[Class1040("color_hue", "Color", 429)]
	[Class1050("rainbow", new object[] { false })]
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
			int_0 = num;
		}
	}

	[Class1039("count", "Particle Count", 3.0, 25.0, 432)]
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
			int_1 = num;
		}
	}

	[Class1039("size", "Particle Size", 0.5, 3.0, 435, Step = 0.1, Format = "F1", Unit = "x")]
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
			@double = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class748 smethod_3597()
	{
		return class748;
	}
}
