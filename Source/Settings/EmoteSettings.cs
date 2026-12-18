using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns13;

[SettingCategoryAttribute("emote")]
internal sealed class Class709 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class709 class709 = new Class709();

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingEnum("cancel_on_move", "Cancel When Moving", 580)]
	public bool property_316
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
	public static Class709 smethod_3408()
	{
		return class709;
	}
}
