using System.Runtime.CompilerServices;
using ns4;

namespace ns17;

[SettingCategoryAttribute("friends")]
internal sealed class Class970 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class970 class970 = new Class970();

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingEnum("notify_nearby", "Nearby Alert", 78)]
	public bool property_443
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
	public static Class970 smethod_4601()
	{
		return class970;
	}
}
