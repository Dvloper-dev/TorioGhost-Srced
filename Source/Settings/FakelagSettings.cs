using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[SettingCategoryAttribute("fakelag")]
internal sealed class Class253 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class253 class253 = new Class253();

	[CompilerGenerated]
	internal int @int = 150;

	[CompilerGenerated]
	internal int int_0 = 200;

	[CompilerGenerated]
	internal double @double = 1.5;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[SettingRange("active_delay", "Active Delay", 0.0, 2000.0, 192, Unit = " ms")]
	public int property_53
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

	[SettingRange("ghost_delay", "Ghost Delay", 0.0, 2000.0, 195, Unit = " ms")]
	public int property_54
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

	[SettingRange("multiplier_when_hit", "Multiplier When Hit", 0.0, 5.0, 198, Step = 0.01, Format = "F2")]
	public double property_55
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

	[SettingEnum("hardstop_when_hit", "Hardstop When Hit", 201)]
	public bool property_56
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

	[SettingEnum("visuals", "Visuals", 204)]
	public bool property_57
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
	public static Class253 smethod_1392()
	{
		return class253;
	}
}
