using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("itemphysics")]
internal sealed class Class756 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class756 class756 = new Class756();

	[CompilerGenerated]
	internal double @double = 360.0;

	[SettingRange("rotation_speed", "Rotation Speed", 0.0, 1080.0, 224, Step = 30.0, Unit = " °/s")]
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
			@double = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class756 smethod_3615()
	{
		return class756;
	}
}
