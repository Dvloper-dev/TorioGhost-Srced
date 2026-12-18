using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("murdermystery")]
internal sealed class Class791 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class791 class791 = new Class791();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[SettingEnum("mark_detective", "Mark Detective", 485)]
	public bool property_383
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

	[SettingEnum("notify", "Notify", 488)]
	public bool property_384
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class791 smethod_3743()
	{
		return class791;
	}
}
