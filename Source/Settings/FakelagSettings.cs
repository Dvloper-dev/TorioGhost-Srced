using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[Class1036("fakelag")]
internal sealed class Class253 : Class1029
{
	[CompilerGenerated]
	private static readonly Class253 class253 = new Class253();

	[CompilerGenerated]
	private int @int = 150;

	[CompilerGenerated]
	private int int_0 = 200;

	[CompilerGenerated]
	private double @double = 1.5;

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0 = true;

	[Class1039("active_delay", "Active Delay", 0.0, 2000.0, 192, Unit = " ms")]
	public int property_53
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

	[Class1039("ghost_delay", "Ghost Delay", 0.0, 2000.0, 195, Unit = " ms")]
	public int property_54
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

	[Class1039("multiplier_when_hit", "Multiplier When Hit", 0.0, 5.0, 198, Step = 0.01, Format = "F2")]
	public double property_55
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

	[Class1038("hardstop_when_hit", "Hardstop When Hit", 201)]
	public bool property_56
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

	[Class1038("visuals", "Visuals", 204)]
	public bool property_57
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
	public static Class253 smethod_1392()
	{
		return class253;
	}
}
