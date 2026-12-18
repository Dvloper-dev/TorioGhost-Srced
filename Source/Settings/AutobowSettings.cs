using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns9;

[SettingCategoryAttribute("autobow")]
internal sealed class Class417 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class417 class417 = new Class417();

	[CompilerGenerated]
	internal int @int = 150;

	[CompilerGenerated]
	internal int int_0 = 650;

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingRange("delay_ms", "Use Delay", 50.0, 500.0, 240, Unit = " ms")]
	public int property_145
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

	[SettingRange("bow_hold_ms", "Bow Hold", 80.0, 2000.0, 243, Unit = " ms")]
	public int property_146
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	[SettingEnum("switch_back", "Switch Back", 246)]
	public bool property_147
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
	public static Class417 smethod_2002()
	{
		return class417;
	}
}
