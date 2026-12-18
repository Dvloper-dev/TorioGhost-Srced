using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("mongraal_resolution")]
internal sealed class Class784 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class784 class784 = new Class784();

	[CompilerGenerated]
	internal double @double = 1.0;

	[CompilerGenerated]
	internal double double_0 = 1.0;

	[SettingRange("fov_x", "FovX Multiplier", 0.5, 2.0, 70, Step = 0.01, Format = "F2", Unit = "x")]
	public double property_380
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

	[SettingRange("fov_y", "FovY Multiplier", 0.5, 2.0, 73, Step = 0.01, Format = "F2", Unit = "x")]
	public double property_381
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
	public static Class784 smethod_3718()
	{
		return class784;
	}
}
