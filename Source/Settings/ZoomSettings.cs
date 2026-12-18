using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns15;

[SettingCategoryAttribute("zoom")]
internal sealed class Class839 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class839 class839 = new Class839();

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingEnum("smooth_animation", "Smooth Animation", 311)]
	public bool property_433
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

	[SpecialName]
	[CompilerGenerated]
	public static Class839 smethod_3925()
	{
		return class839;
	}
}
