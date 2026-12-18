using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("clutch")]
internal sealed class Class337 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class337 class337 = new Class337();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal bool bool_2;

	[CompilerGenerated]
	internal int @int = 16;

	[CompilerGenerated]
	internal bool bool_3;

	[CompilerGenerated]
	internal bool bool_4;

	[SettingEnum("switch_back", "Switch Back", 1200)]
	public bool property_94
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

	[SettingEnum("backwards_only", "Backwards Only", 1203)]
	public bool property_95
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

	[SettingEnum("fall_damage", "Reduce Fall Damage", 1206)]
	public bool property_96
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

	[SettingEnum("underside", "Underside Placement", 1209)]
	public bool property_97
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

	[SettingRange("void_depth", "Void Depth", 0.0, 64.0, 1212)]
	public int property_98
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

	[SettingEnum("edge_jump", "Edge Jump", 1216)]
	public bool property_99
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

	[SettingEnum("flat_telly", "Flat Telly", 1221)]
	public bool property_100
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class337 smethod_1697()
	{
		return class337;
	}
}
