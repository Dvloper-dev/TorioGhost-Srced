using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns13;

[SettingCategoryAttribute("freecam")]
internal sealed class Class731 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class731 class731 = new Class731();

	[CompilerGenerated]
	internal double @double = 10.0;

	[SettingRange("speed", "Speed", 1.0, 50.0, 335, Unit = " blocks/s")]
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
			@double = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class731 smethod_3535()
	{
		return class731;
	}
}
