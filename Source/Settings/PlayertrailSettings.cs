using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("playertrail")]
internal sealed class Class811 : Class1029
{
	[CompilerGenerated]
	private static readonly Class811 class811 = new Class811();

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private int int_0 = -1;

	[CompilerGenerated]
	private double @double = 3.0;

	[CompilerGenerated]
	private double double_0 = 2.0;

	[Class1041("mode", "Mode", new string[] { "Line", "Breadcrumbs", "Poop" }, 365)]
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
			@int = num;
		}
	}

	[Class1038("glow", "Glow Effect", 368)]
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
			@bool = flag;
		}
	}

	[Class1038("rainbow", "Rainbow Mode", 371)]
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
			bool_0 = flag;
		}
	}

	[Class1040("color_hue", "Color", 374)]
	[Class1050("rainbow", new object[] { false })]
	[Class1050("mode", new object[] { 0, 1 })]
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
			int_0 = num;
		}
	}

	[Class1039("length", "Trail Length", 1.0, 8.0, 377, Step = 0.1, Format = "F1", Unit = " s")]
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
			@double = num;
		}
	}

	[Class1039("thickness", "Line Thickness", 0.5, 5.0, 380, Step = 0.1, Format = "F1", Unit = " px")]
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
			double_0 = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class811 smethod_3825()
	{
		return class811;
	}
}
