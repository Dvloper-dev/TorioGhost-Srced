using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns15;

[SettingCategoryAttribute("trajectories")]
internal sealed class Class833 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class833 class833 = new Class833();

	[CompilerGenerated]
	internal double @double = 96.0;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2 = true;

	[CompilerGenerated]
	internal bool bool_3 = true;

	[SettingRange("max_distance", "Max Distance", 16.0, 256.0, 375, Unit = " m")]
	public double property_427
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

	[SettingEnum("held", "Held Item Preview", 378)]
	public bool property_428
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

	[SettingEnum("pearls", "Ender Pearls", 381)]
	public bool property_429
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

	[SettingEnum("arrows", "Arrows / Tridents", 384)]
	public bool property_430
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	[SettingEnum("others", "Potions / Others", 387)]
	public bool property_431
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	[SettingEnum("path", "Draw Path", 390)]
	public bool property_432
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class833 smethod_3903()
	{
		return class833;
	}
}
