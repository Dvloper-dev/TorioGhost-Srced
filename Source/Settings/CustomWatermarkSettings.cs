using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns18;
using ns4;

namespace ns13;

[SettingCategoryAttribute("custom_watermark")]
internal sealed class Class697 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class697 class697 = new Class697();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_371();

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_2499();

	[CompilerGenerated]
	internal double @double = 72.0;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal int @int = -1;

	[SettingSimple("text", "Watermark Text", 568)]
	public string property_310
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

	[SettingChoice("font", "Font", new string[] { "Poetsen One", "Minecraft Regular", "Minecraft Ten", "Lexend Deca" }, 572, Values = new string[] { "Poetsen One", "Minecraft Regular", "Minecraft Ten", "Lexend Deca" })]
	public string property_311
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

	[SettingRange("size", "Size", 12.0, 120.0, 576)]
	public double property_312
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

	[SettingEnum("rainbow", "Rainbow Mode", 579)]
	public bool property_313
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

	[SettingEnum("gradient", "Gradient", 582)]
	public bool property_314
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

	[SettingColor("color_hue", "Color", 585)]
	[SettingValues("rainbow", new object[] { false })]
	public int property_315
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

	[SpecialName]
	[CompilerGenerated]
	public static Class697 smethod_3350()
	{
		return class697;
	}
}
