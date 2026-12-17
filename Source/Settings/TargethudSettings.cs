using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns14;

[Class1036("targethud")]
internal sealed class Class824 : Class1029
{
	[CompilerGenerated]
	private static readonly Class824 class824 = new Class824();

	[CompilerGenerated]
	private bool @bool = true;

	public const string @string = "off";

	public new const string string_0 = "plain";

	public const string string_1 = "colors";

	[CompilerGenerated]
	private string string_2 = StringDecryptor.Decode_305();

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private string string_3 = StringDecryptor.Decode_3752();

	[CompilerGenerated]
	private string string_4 = StringDecryptor.Decode_207();

	[CompilerGenerated]
	private int @int = -1;

	[CompilerGenerated]
	private bool bool_1 = true;

	[CompilerGenerated]
	private int int_0 = -1;

	[CompilerGenerated]
	private double @double = 0.85;

	[CompilerGenerated]
	private double double_0 = 7.0;

	[Class1038("show_face", "Show Face", 391)]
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
			@bool = flag;
		}
	}

	[Class1041("distance", "Show Distance", new string[] { "Off", "Plain", "Distance Colors" }, 396, Values = new string[] { "off", "plain", "colors" })]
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
			string_2 = text;
		}
	}

	[Class1038("show_combo", "Show Combo", 399)]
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
			bool_0 = flag;
		}
	}

	[Class1041("hit_effect", "Hit Effect", new string[] { "Red Flash", "Pop", "None" }, 404, Values = new string[] { "flash", "pop", "none" })]
	[Class1050("show_face", new object[] { true })]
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
			string_3 = text;
		}
	}

	[Class1041("color_mode", "Accent Color", new string[] { "Accent", "Rainbow", "Gradient" }, 409, Values = new string[] { "accent", "rainbow", "gradient" })]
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
			string_4 = text;
		}
	}

	[Class1040("color_hue", "Color", 413)]
	[Class1050("color_mode", new object[] { "accent", "gradient" })]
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
			@int = num;
		}
	}

	[Class1038("outline", "Outline", 417)]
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
			bool_1 = flag;
		}
	}

	[Class1040("bg_hue", "Background Color", 420, DefaultHue = 240)]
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
			int_0 = num;
		}
	}

	[Class1039("bg_opacity", "Background Opacity", 0.0, 1.0, 424, Step = 0.05, Scale = 100.0, Unit = "%")]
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
			@double = num;
		}
	}

	[Class1039("radius", "Corner Radius", 0.0, 20.0, 427, Step = 0.5, Format = "F1")]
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
			double_0 = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class824 smethod_3865()
	{
		return class824;
	}
}
