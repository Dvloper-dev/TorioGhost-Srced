using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns10;

[SettingCategoryAttribute("silentaura")]
internal sealed class Class504 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class504 class504 = new Class504();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal double @double = 5.3;

	[CompilerGenerated]
	internal double double_0 = 360.0;

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(8.0, 12.0);

	[CompilerGenerated]
	internal double double_1 = 47.0;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal bool bool_2;

	[CompilerGenerated]
	internal bool bool_3;

	[SettingEnum("target_mobs", "Target Mobs", 472)]
	public bool property_238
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

	[SettingRange("range", "Range", 1.0, 8.0, 475, Step = 0.1, Format = "F1", Unit = " blocks")]
	public double property_239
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

	[SettingRange("fov", "FOV Cone", 15.0, 360.0, 478, Unit = "°")]
	public double property_240
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	[SettingRange3("cps_min", "cps_max", "CPS", 1.0, 30.0, 481, Step = 0.1, Format = "F1")]
	public Struct444 property_241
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

	[SettingRange("smoothing", "Smoothing", 0.0, 100.0, 484, Unit = "%")]
	public double property_242
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	[SettingEnum("only_while_attacking", "Only While Attacking", 487)]
	public bool property_243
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

	[SettingEnum("only_weapon", "Only Weapon", 490)]
	public bool property_244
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

	[SettingEnum("through_walls", "Through Walls", 493)]
	public bool property_245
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

	[SettingEnum("third_person", "Third Person While Active", 496)]
	public bool property_246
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
	public static Class504 smethod_2299()
	{
		return class504;
	}
}
