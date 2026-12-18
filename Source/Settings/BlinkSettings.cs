using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[SettingCategoryAttribute("blink")]
internal sealed class Class231 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class231 class231 = new Class231();

	[CompilerGenerated]
	internal int @int = 5000;

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingRange("max_hold_time", "Forced Release Time", 1000.0, 10000.0, 186, Step = 1.0, Scale = 0.001, Format = "F1", Unit = " s")]
	public int property_47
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

	[SettingEnum("visuals", "Visuals", 189)]
	public bool property_48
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
	public static Class231 smethod_1327()
	{
		return class231;
	}
}
