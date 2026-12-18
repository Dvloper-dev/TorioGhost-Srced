using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns11;

[SettingCategoryAttribute("array_list")]
internal sealed class Class558 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class558 class558 = new Class558();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_1322();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal int @int = -1;

	[CompilerGenerated]
	internal bool bool_2;

	[SettingChoice("font", "Font", new string[] { "Poetsen One", "Minecraft Regular", "Minecraft Ten", "Lexend Deca" }, 1106, Values = new string[] { "Poetsen One", "Minecraft Regular", "Minecraft Ten", "Lexend Deca" })]
	public string property_268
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

	[SettingEnum("enable_glow", "Enable Glow", 1110)]
	public bool property_269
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

	[SettingEnum("rainbow", "Rainbow Mode", 1113)]
	public bool property_270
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

	[SettingEnum("gradient", "Gradient", 1116)]
	public bool property_271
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

	[SettingColor("color_hue", "Color", 1119)]
	[SettingValues("rainbow", new object[] { false })]
	public int property_272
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

	[SettingEnum("connect_lines", "Connect Lines", 1122)]
	public bool property_273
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
	public static Class558 smethod_2502()
	{
		return class558;
	}
}
