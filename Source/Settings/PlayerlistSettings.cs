using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("playerlist")]
internal sealed class Class808 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class808 class808 = new Class808();

	[CompilerGenerated]
	internal int @int = 12;

	[SettingRange("rows_per_column", "Rows per Column", 4.0, 40.0, 248)]
	public int property_394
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
	public static Class808 smethod_3805()
	{
		return class808;
	}
}
