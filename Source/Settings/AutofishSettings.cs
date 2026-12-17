using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns6;

[Class1036("autofish")]
internal sealed class Class222 : Class1029
{
	[CompilerGenerated]
	private static readonly Class222 class222 = new Class222();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private double @double = 0.1;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(100.0, 300.0);

	[CompilerGenerated]
	private Struct444 struct444_0 = new Struct444(300.0, 800.0);

	[CompilerGenerated]
	private bool bool_0 = true;

	[Class1038("auto_switch", "Auto Switch", 278)]
	public bool property_40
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

	[Class1039("bite_depth", "Bite Depth", 0.05, 0.5, 282, Step = 0.01, Format = "F2", Unit = " m")]
	public double property_41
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

	[Class1045("reel_delay_min", "reel_delay_max", "Reel Delay", 0.0, 1000.0, 285, Step = 10.0, Format = "F0", Unit = " ms")]
	public Struct444 property_42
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

	[Class1045("recast_delay_min", "recast_delay_max", "Recast Delay", 100.0, 3000.0, 288, Step = 50.0, Format = "F0", Unit = " ms")]
	public Struct444 property_43
	{
		[CompilerGenerated]
		get
		{
			return struct444_0;
		}
		[CompilerGenerated]
		set
		{
			struct444_0 = @struct;
		}
	}

	[Class1038("stop_low_durability", "Stop On Low Durability", 292)]
	public bool property_44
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

	[SpecialName]
	[CompilerGenerated]
	public static Class222 smethod_1298()
	{
		return class222;
	}
}
