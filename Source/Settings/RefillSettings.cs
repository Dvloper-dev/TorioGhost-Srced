using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns10;

[SettingCategoryAttribute("refill")]
internal sealed class Class498 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class498 class498 = new Class498();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(15.0, 30.0);

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[SettingChoice("mode", "Mode", new string[] { "Potion", "Soup" }, 348)]
	public int property_234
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

	[SettingRange3("delay_min", "delay_max", "Click Delay", 5.0, 150.0, 351, Unit = " ms")]
	public Struct444 property_235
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

	[SettingEnum("inventory_only", "Inventory Only", 354)]
	public bool property_236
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

	[SettingEnum("drop_bowls", "Drop Bowls", 358)]
	[SettingValues("mode", new object[] { 1 })]
	public bool property_237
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
	public static Class498 smethod_2280()
	{
		return class498;
	}
}
