using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("potcounter")]
internal sealed class Class815 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class815 class815 = new Class815();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal double @double = 5.0;

	[CompilerGenerated]
	internal bool @bool;

	[SettingChoice("mode", "Mode", new string[] { "Potion", "Soup" }, 158)]
	public int property_401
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

	[SettingRange("low_count", "Low Count Warning", 0.0, 20.0, 162)]
	public double property_402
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

	[SettingEnum("hide_empty", "Hide When Empty", 165)]
	public bool property_403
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
	public static Class815 smethod_3834()
	{
		return class815;
	}
}
