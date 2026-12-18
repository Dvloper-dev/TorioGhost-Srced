using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns6;

[SettingCategoryAttribute("autotool")]
internal sealed class Class226 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class226 class226 = new Class226();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[SettingEnum("switch_back", "Switch Back", 258)]
	public bool property_45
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

	[SettingEnum("keep_sword", "Skip Sword", 261)]
	public bool property_46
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
	public static Class226 smethod_1314()
	{
		return class226;
	}
}
