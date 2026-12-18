using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns9;

[SettingCategoryAttribute("wtap")]
internal sealed class Class394 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class394 class394 = new Class394();

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(55.0, 85.0);

	[CompilerGenerated]
	internal double @double = 100.0;

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingRange3("hold_min", "hold_max", "Hold", 20.0, 200.0, 290, Unit = " ms")]
	public Struct444 property_120
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = value;
		}
	}

	[SettingRange("chance", "Chance", 1.0, 100.0, 293, Unit = "%")]
	public double property_121
	{
		[CompilerGenerated]
		get
		{
			return @double;
		}
		[CompilerGenerated]
		set
		{
			@double = value;
		}
	}

	[SettingEnum("only_target", "Only on Target", 296)]
	public bool property_122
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
	public static Class394 smethod_1899()
	{
		return class394;
	}
}
