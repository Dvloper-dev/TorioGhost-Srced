using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns10;

[SettingCategoryAttribute("pearl_aimbot")]
internal sealed class Class484 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class484 class484 = new Class484();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal double @double = 5.0;

	[SettingEnum("target_mobs", "Target Mobs", 435)]
	public bool property_228
	{
		[CompilerGenerated]
		get
		{
			return @bool;
		}
		[CompilerGenerated]
		set
		{
			@bool = value;
		}
	}

	[SettingRange("max_distance", "Max Distance", 1.0, 8.0, 438, Step = 0.1, Format = "F1", Unit = " m")]
	public double property_229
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
	public static Class484 smethod_2239()
	{
		return class484;
	}
}
