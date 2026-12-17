using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[Class1036("media_overlay")]
internal sealed class Class302 : Class1029
{
	[CompilerGenerated]
	private static readonly Class302 class302 = new Class302();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private double @double = 24.0;

	[Class1038("rotate_background", "Rotate Background", 498)]
	public bool property_82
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

	[Class1039("corner_radius", "Corner Radius", 0.0, 68.0, 502, Unit = " px")]
	public double property_83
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
	public static Class302 smethod_1581()
	{
		return class302;
	}
}
