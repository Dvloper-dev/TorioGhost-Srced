using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns8;

[SettingCategoryAttribute("autostrafe")]
internal sealed class Class325 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class325 class325 = new Class325();

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(250.0, 550.0);

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[SettingRange3("interval_min", "interval_max", "Switch Interval", 50.0, 1500.0, 289, Unit = " ms")]
	public Struct444 property_91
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

	[SettingEnum("only_target", "Only on Target", 292)]
	public bool property_92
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

	[SettingEnum("only_clicking", "Only While Clicking", 295)]
	public bool property_93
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
	public static Class325 smethod_1645()
	{
		return class325;
	}
}
