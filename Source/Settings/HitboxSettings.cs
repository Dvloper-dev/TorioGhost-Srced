using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns10;

[SettingCategoryAttribute("hitbox")]
internal sealed class Class476 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class476 class476 = new Class476();

	[CompilerGenerated]
	internal double @double = 1.08;

	[CompilerGenerated]
	internal bool @bool;

	[SettingRange("hitbox", "Expand", 1.0, 3.0, 64, Step = 0.01, Format = "F2", Unit = "x")]
	public double property_226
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

	[SettingEnum("stealth_mode", "Shadow Spoof", 67)]
	public bool property_227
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
	public static Class476 smethod_2217()
	{
		return class476;
	}
}
