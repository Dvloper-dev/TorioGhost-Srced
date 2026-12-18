using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("targethud")]
internal sealed class Class824 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class824 class824 = new Class824();

	[CompilerGenerated]
	internal bool @bool = true;

	public const string @string = "off";

	public new const string CardId = "plain";

	public const string string_1 = "colors";

	[CompilerGenerated]
	internal string string_2 = StringDecryptor.Decode_305();

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal string string_3 = StringDecryptor.Decode_3752();

	[CompilerGenerated]
	internal string string_4 = StringDecryptor.Decode_207();

	[CompilerGenerated]
	internal int @int = -1;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal int int_0 = -1;

	[CompilerGenerated]
	internal double @double = 0.85;

	[CompilerGenerated]
	internal double double_0 = 7.0;

	[SettingEnum("show_face", "Show Face", 391)]
	public bool property_409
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

	[SettingChoice("distance", "Show Distance", new string[] { "Off", "Plain", "Distance Colors" }, 396, Values = new string[] { "off", "plain", "colors" })]
	public string property_410
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	[SettingEnum("show_combo", "Show Combo", 399)]
	public bool property_411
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

	[SettingChoice("hit_effect", "Hit Effect", new string[] { "Red Flash", "Pop", "None" }, 404, Values = new string[] { "flash", "pop", "none" })]
	[SettingValues("show_face", new object[] { true })]
	public string property_412
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
		[CompilerGenerated]
		set
		{
			string_3 = value;
		}
	}

	[SettingChoice("color_mode", "Accent Color", new string[] { "Accent", "Rainbow", "Gradient" }, 409, Values = new string[] { "accent", "rainbow", "gradient" })]
	public string property_413
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	[SettingColor("color_hue", "Color", 413)]
	[SettingValues("color_mode", new object[] { "accent", "gradient" })]
	public int property_414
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

	[SettingEnum("outline", "Outline", 417)]
	public bool property_415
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

	[SettingColor("bg_hue", "Background Color", 420, DefaultHue = 240)]
	public int property_416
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

	[SettingRange("bg_opacity", "Background Opacity", 0.0, 1.0, 424, Step = 0.05, Scale = 100.0, Unit = "%")]
	public double property_417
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

	[SettingRange("radius", "Corner Radius", 0.0, 20.0, 427, Step = 0.5, Format = "F1")]
	public double property_418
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

	[SpecialName]
	[CompilerGenerated]
	public static Class824 smethod_3865()
	{
		return class824;
	}
}
