using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("autostap")]
internal sealed class Class320 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class320 class320 = new Class320();

	[CompilerGenerated]
	internal double @double = 3.0;

	[CompilerGenerated]
	internal double double_0 = 90.0;

	[SettingRange("distance", "Distance", 1.5, 6.0, 252, Step = 0.01, Format = "F2", Unit = " m")]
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
			@double = value;
		}
	}

	[SettingRange("fov", "FOV", 20.0, 180.0, 255, Unit = "°")]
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
			double_0 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class320 smethod_1630()
	{
		return class320;
	}
}
