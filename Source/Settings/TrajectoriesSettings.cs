using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns15;

[Class1036("trajectories")]
internal sealed class Class833 : Class1029
{
	[CompilerGenerated]
	private static readonly Class833 class833 = new Class833();

	[CompilerGenerated]
	private double @double = 96.0;

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private bool bool_1 = true;

	[CompilerGenerated]
	private bool bool_2 = true;

	[CompilerGenerated]
	private bool bool_3 = true;

	[Class1039("max_distance", "Max Distance", 16.0, 256.0, 375, Unit = " m")]
	public double property_427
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

	[Class1038("held", "Held Item Preview", 378)]
	public bool property_428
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

	[Class1038("pearls", "Ender Pearls", 381)]
	public bool property_429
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

	[Class1038("arrows", "Arrows / Tridents", 384)]
	public bool property_430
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

	[Class1038("others", "Potions / Others", 387)]
	public bool property_431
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

	[Class1038("path", "Draw Path", 390)]
	public bool property_432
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
	public static Class833 smethod_3903()
	{
		return class833;
	}
}
