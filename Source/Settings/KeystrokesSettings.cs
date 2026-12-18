using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("keystrokes")]
internal sealed class Class772 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class772 class772 = new Class772();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_212();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2;

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_207();

	[CompilerGenerated]
	internal int @int = -1;

	[CompilerGenerated]
	internal double @double = 0.45;

	[CompilerGenerated]
	internal double double_0 = 3.0;

	[CompilerGenerated]
	internal bool bool_3;

	[CompilerGenerated]
	internal double double_1 = 1.0;

	[CompilerGenerated]
	internal string string_1 = StringDecryptor.Decode_201();

	[CompilerGenerated]
	internal double double_2 = 12.0;

	[SettingChoice("labels", "Key Labels", new string[] { "Bound Key", "Arrows" }, 415, Values = new string[] { "bound", "arrows" })]
	public string property_352
	{
		[CompilerGenerated]
		get
		{
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = value;
		}
	}

	[SettingEnum("mouse", "Mouse Buttons", 418)]
	public bool property_353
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

	[SettingEnum("show_cps", "Show CPS", 422)]
	public bool property_354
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

	[SettingEnum("space", "Space Bar", 425)]
	public bool property_355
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

	[SettingEnum("sneak_sprint", "Sneak + Sprint", 428)]
	public bool property_356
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

	[SettingChoice("color_mode", "Pressed Color", new string[] { "Accent", "Rainbow", "Gradient" }, 434, Values = new string[] { "accent", "rainbow", "gradient" })]
	public string property_357
	{
		[CompilerGenerated]
		get
		{
			return CardId;
		}
		[CompilerGenerated]
		set
		{
			CardId = value;
		}
	}

	[SettingColor("color_hue", "Color", 438)]
	[SettingValues("color_mode", new object[] { "accent", "gradient" })]
	public int property_358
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

	[SettingRange("bg_opacity", "Background Opacity", 0.0, 1.0, 441, Step = 0.05, Scale = 100.0, Unit = "%")]
	public double property_359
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

	[SettingRange("radius", "Corner Radius", 0.0, 13.0, 444, Step = 0.5, Format = "F1")]
	public double property_360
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

	[SettingEnum("outline", "Outline", 447)]
	public bool property_361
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

	[SettingRange("outline_width", "Outline Width", 0.5, 3.0, 450, Step = 0.25, Format = "F2")]
	[SettingValues("outline", new object[] { true })]
	public double property_362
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

	[SettingChoice("press_effect", "Press Effect", new string[] { "Fill", "Shrink", "Ripple" }, 453, Values = new string[] { "fill", "shrink", "ripple" })]
	public string property_363
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	[SettingRange("fade_speed", "Fade Speed", 2.0, 30.0, 456, Step = 1.0)]
	public double property_364
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class772 smethod_3663()
	{
		return class772;
	}
}
