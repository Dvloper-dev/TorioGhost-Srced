using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns14;

[SettingCategoryAttribute("targetaura")]
internal sealed class Class818 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class818 class818 = new Class818();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3751();

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_207();

	[CompilerGenerated]
	internal int @int = -1;

	[CompilerGenerated]
	internal double @double = 1.0;

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingChoice("style", "Style", new string[] { "Ring", "Orbit" }, 268, Values = new string[] { "ring", "orbit" })]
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
			@string = value;
		}
	}

	[SettingChoice("color_mode", "Accent Color", new string[] { "Accent", "Rainbow", "Gradient" }, 271, Values = new string[] { "accent", "rainbow", "gradient" })]
	public string property_405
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

	[SettingColor("color_hue", "Color", 275)]
	[SettingValues("color_mode", new object[] { "accent", "gradient" })]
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
			@int = value;
		}
	}

	[SettingRange("speed", "Speed", 0.25, 3.0, 278, Step = 0.05, Scale = 100.0, Unit = "%")]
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
			@double = value;
		}
	}

	[SettingEnum("glow", "Glow", 281)]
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
			@bool = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class818 smethod_3849()
	{
		return class818;
	}
}
