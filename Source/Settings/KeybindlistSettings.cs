using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("keybindlist")]
internal sealed class Class766 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class766 class766 = new Class766();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal int @int = -1;

	[SettingEnum("active_only", "Active Only", 191)]
	public bool property_349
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

	[SettingColor("color_hue", "Color", 194)]
	public int property_350
	{
		[CompilerGenerated]
		get
		{
			return @int;
		}
		[CompilerGenerated]
		set
		{
			@int = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class766 smethod_3637()
	{
		return class766;
	}
}
