using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns10;

[Class1036("silentaura")]
internal sealed class Class504 : Class1029
{
	[CompilerGenerated]
	private static readonly Class504 class504 = new Class504();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private double @double = 5.3;

	[CompilerGenerated]
	private double double_0 = 360.0;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(8.0, 12.0);

	[CompilerGenerated]
	private double double_1 = 47.0;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[Class1038("target_mobs", "Target Mobs", 472)]
	public bool property_238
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

	[Class1039("range", "Range", 1.0, 8.0, 475, Step = 0.1, Format = "F1", Unit = " blocks")]
	public double property_239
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

	[Class1039("fov", "FOV Cone", 15.0, 360.0, 478, Unit = "°")]
	public double property_240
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

	[Class1045("cps_min", "cps_max", "CPS", 1.0, 30.0, 481, Step = 0.1, Format = "F1")]
	public Struct444 property_241
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = @struct;
		}
	}

	[Class1039("smoothing", "Smoothing", 0.0, 100.0, 484, Unit = "%")]
	public double property_242
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = num;
		}
	}

	[Class1038("only_while_attacking", "Only While Attacking", 487)]
	public bool property_243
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

	[Class1038("only_weapon", "Only Weapon", 490)]
	public bool property_244
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = flag;
		}
	}

	[Class1038("through_walls", "Through Walls", 493)]
	public bool property_245
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = flag;
		}
	}

	[Class1038("third_person", "Third Person While Active", 496)]
	public bool property_246
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = flag;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class504 smethod_2299()
	{
		return class504;
	}
}
