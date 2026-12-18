using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns7;

[SettingCategoryAttribute("airacceleration")]
internal sealed class Class305 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class305 class305 = new Class305();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal double @double = 1.0;

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(1.0, 1.2);

	[SettingEnum("randomizer", "Randomizer", 126)]
	public bool property_84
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

	[SettingRange("multiplier", "Multiplier", 1.0, 5.0, 129, Step = 0.01, Format = "F2", Unit = "x")]
	[SettingValues("randomizer", new object[] { false })]
	public double property_85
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

	[SettingRange3("min", "max", "Multiplier", 1.0, 5.0, 132, Step = 0.01, Format = "F2", Unit = "x")]
	[SettingValues("randomizer", new object[] { true })]
	public Struct444 property_86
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
	public static Class305 smethod_1587()
	{
		return class305;
	}
}
