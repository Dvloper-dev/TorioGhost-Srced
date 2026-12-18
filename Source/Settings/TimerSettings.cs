using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns8;

[SettingCategoryAttribute("timer")]
internal sealed class Class384 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class384 class384 = new Class384();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal double @double = 1.1;

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(1.0, 1.25);

	[SettingEnum("randomizer_enabled", "Randomizer", 145)]
	public bool property_111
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

	[SettingRange("multiplier", "Multiplier", 1.0, 2.0, 148, Step = 0.01, Format = "F2", Unit = "x")]
	[SettingValues("randomizer_enabled", new object[] { false })]
	public double property_112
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

	[SettingRange3("min", "max", "Multiplier", 1.0, 2.0, 151, Step = 0.01, Format = "F2", Unit = "x")]
	[SettingValues("randomizer_enabled", new object[] { true })]
	public Struct444 property_113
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

	[SpecialName]
	[CompilerGenerated]
	public static Class384 smethod_1869()
	{
		return class384;
	}
}
