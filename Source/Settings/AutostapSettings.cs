using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[Class1036("autostap")]
internal sealed class Class320 : Class1029
{
	[CompilerGenerated]
	private static readonly Class320 class320 = new Class320();

	[CompilerGenerated]
	private double @double = 3.0;

	[CompilerGenerated]
	private double double_0 = 90.0;

	[Class1039("distance", "Distance", 1.5, 6.0, 252, Step = 0.01, Format = "F2", Unit = " m")]
	public double property_89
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

	[Class1039("fov", "FOV", 20.0, 180.0, 255, Unit = "°")]
	public double property_90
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
	public static Class320 smethod_1630()
	{
		return class320;
	}
}
