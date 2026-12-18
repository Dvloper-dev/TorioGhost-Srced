using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns6;

[SettingCategoryAttribute("autoarmor")]
internal sealed class Class218 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class218 class218 = new Class218();

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(10.0, 30.0);

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[SettingRange3("delay_min", "delay_max", "Delay", 0.0, 300.0, 318, Unit = " ms")]
	public Struct444 property_36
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

	[SettingEnum("inventory_only", "Inventory Only", 322)]
	public bool property_37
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

	[SettingEnum("keep_elytra", "Keep Elytra", 326)]
	public bool property_38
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

	[SettingEnum("use_hotbar", "Use Hotbar", 330)]
	public bool property_39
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

	[SpecialName]
	[CompilerGenerated]
	public static Class218 smethod_1281()
	{
		return class218;
	}
}
