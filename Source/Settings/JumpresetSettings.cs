using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("jumpreset")]
internal sealed class Class362 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class362 class362 = new Class362();

	[CompilerGenerated]
	internal int @int = 100;

	[CompilerGenerated]
	internal double @double = 90.0;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[SettingRange("chance", "Chance", 0.0, 100.0, 311, Unit = "%")]
	public int property_105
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

	[SettingRange("fov", "FOV", 30.0, 180.0, 314, Unit = "°")]
	public double property_106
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

	[SettingEnum("only_looking_at_player", "Looking At Player", 317)]
	public bool property_107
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

	[SettingEnum("water_check", "Water Check", 320)]
	public bool property_108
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
	public static Class362 smethod_1796()
	{
		return class362;
	}
}
