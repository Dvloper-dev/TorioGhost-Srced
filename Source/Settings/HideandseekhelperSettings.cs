using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("hideandseekhelper")]
internal sealed class Class745 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class745 class745 = new Class745();

	[CompilerGenerated]
	internal double @double = 100.0;

	[SettingRange("max_distance", "Max Distance", 10.0, 300.0, 481, Unit = " m")]
	public double property_330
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

	[SpecialName]
	[CompilerGenerated]
	public static Class745 smethod_3573()
	{
		return class745;
	}
}
