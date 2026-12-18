using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[SettingCategoryAttribute("fastitem")]
internal sealed class Class258 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class258 class258 = new Class258();

	[CompilerGenerated]
	internal bool @bool;

	[SettingEnum("food_only", "Food Only", 144)]
	public bool property_58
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
	public static Class258 smethod_1402()
	{
		return class258;
	}
}
