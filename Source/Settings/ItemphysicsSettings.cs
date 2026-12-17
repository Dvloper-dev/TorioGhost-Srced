using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("itemphysics")]
internal sealed class Class756 : Class1029
{
	[CompilerGenerated]
	private static readonly Class756 class756 = new Class756();

	[CompilerGenerated]
	private double @double = 360.0;

	[Class1039("rotation_speed", "Rotation Speed", 0.0, 1080.0, 224, Step = 30.0, Unit = " °/s")]
	public double property_343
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
	public static Class756 smethod_3615()
	{
		return class756;
	}
}
