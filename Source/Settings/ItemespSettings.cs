using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("itemesp")]
internal sealed class Class751 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class751 class751 = new Class751();

	[CompilerGenerated]
	internal double @double = 32.0;

	[CompilerGenerated]
	internal double double_0 = 12.0;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2 = true;

	[SettingRange("max_distance", "Max Distance", 4.0, 128.0, 181, Unit = " m")]
	public double property_337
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

	[SettingRange("font_size", "Text Size", 8.0, 24.0, 184, Unit = " px")]
	public double property_338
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

	[SettingEnum("count", "Stack Count", 187)]
	public bool property_339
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

	[SettingEnum("distance", "Distance", 190)]
	public bool property_340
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

	[SettingEnum("icons", "Item Icons", 193)]
	public bool property_341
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

	[SettingEnum("background", "Background", 197)]
	public bool property_342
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

	[SpecialName]
	[CompilerGenerated]
	public static Class751 smethod_3607()
	{
		return class751;
	}
}
