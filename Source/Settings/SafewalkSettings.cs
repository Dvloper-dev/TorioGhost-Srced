using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("safewalk")]
internal sealed class Class376 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class376 class376 = new Class376();

	[CompilerGenerated]
	internal bool @bool;

	[SettingEnum("sneak", "Sneak", 314)]
	public bool property_110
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
	public static Class376 smethod_1844()
	{
		return class376;
	}
}
