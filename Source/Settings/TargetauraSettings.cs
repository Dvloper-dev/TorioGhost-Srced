using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns14;

[Class1036("targetaura")]
internal sealed class Class818 : Class1029
{
	[CompilerGenerated]
	private static readonly Class818 class818 = new Class818();

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_3751();

	[CompilerGenerated]
	private new string string_0 = StringDecryptor.Decode_207();

	[CompilerGenerated]
	private int @int = -1;

	[CompilerGenerated]
	private double @double = 1.0;

	[CompilerGenerated]
	private bool @bool = true;

	[Class1041("style", "Style", new string[] { "Ring", "Orbit" }, 268, Values = new string[] { "ring", "orbit" })]
	public string property_404
	{
		[CompilerGenerated]
		get
		{
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = text;
		}
	}

	[Class1041("color_mode", "Accent Color", new string[] { "Accent", "Rainbow", "Gradient" }, 271, Values = new string[] { "accent", "rainbow", "gradient" })]
	public string property_405
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = text;
		}
	}

	[Class1040("color_hue", "Color", 275)]
	[Class1050("color_mode", new object[] { "accent", "gradient" })]
	public int property_406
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

	[Class1039("speed", "Speed", 0.25, 3.0, 278, Step = 0.05, Scale = 100.0, Unit = "%")]
	public double property_407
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

	[Class1038("glow", "Glow", 281)]
	public bool property_408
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

	[SpecialName]
	[CompilerGenerated]
	public static Class818 smethod_3849()
	{
		return class818;
	}
}
