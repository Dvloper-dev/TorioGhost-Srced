using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[SettingCategoryAttribute("media_overlay")]
internal sealed class Class302 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class302 class302 = new Class302();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal double @double = 24.0;

	[SettingEnum("rotate_background", "Rotate Background", 498)]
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
			@bool = value;
		}
	}

	[SettingRange("corner_radius", "Corner Radius", 0.0, 68.0, 502, Unit = " px")]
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
			@double = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class302 smethod_1581()
	{
		return class302;
	}
}
