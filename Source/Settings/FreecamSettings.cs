using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns13;

[Class1036("freecam")]
internal sealed class Class731 : Class1029
{
	[CompilerGenerated]
	private static readonly Class731 class731 = new Class731();

	[CompilerGenerated]
	private double @double = 10.0;

	[Class1039("speed", "Speed", 1.0, 50.0, 335, Unit = " blocks/s")]
	public double property_329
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
	public static Class731 smethod_3535()
	{
		return class731;
	}
}
