using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns18;
using ns4;

namespace ns12;

[SettingCategoryAttribute("cape")]
internal sealed class Class615 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class615 class615 = new Class615();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_1473();

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_55();

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal string string_1 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	internal bool bool_1;

	[CompilerGenerated]
	internal bool bool_2;

	[CompilerGenerated]
	internal bool bool_3;

	[CompilerGenerated]
	internal string string_2 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	internal bool bool_4;

	[CompilerGenerated]
	internal bool bool_5;

	[CompilerGenerated]
	internal bool bool_6;

	[CompilerGenerated]
	internal string string_3 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	internal string string_4 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	internal bool bool_7;

	[CompilerGenerated]
	internal bool bool_8;

	[SettingOptions("show_cape", 506)]
	public bool property_287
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

	[SettingOptions("design", 507)]
	public string property_288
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

	[SettingOptions("wings", 508)]
	public string property_289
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

	[SettingOptions("sword", 509)]
	public bool property_290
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

	[SettingOptions("odachi", 510)]
	public string property_291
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

	[SettingOptions("tail", 511)]
	public bool property_292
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

	[SettingOptions("jetpack", 512)]
	public bool property_293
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

	[SettingOptions("buddy", 513)]
	public bool property_294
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

	[SettingOptions("cube", 514)]
	public string property_295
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

	[SettingOptions("torio_pet", 515)]
	public bool property_296
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	[SettingOptions("ground_cat", 516)]
	public bool property_297
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	[SettingOptions("dog", 517)]
	public bool property_298
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	[SettingOptions("face", 518)]
	public string property_299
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

	[SettingOptions("footprints", 519)]
	public string property_300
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

	[SettingOptions("magic_circle", 520)]
	public bool property_301
	{
		[CompilerGenerated]
		get
		{
			return bool_7;
		}
		[CompilerGenerated]
		set
		{
			bool_7 = value;
		}
	}

	[SettingOptions("emote_props", 521)]
	public bool property_302
	{
		[CompilerGenerated]
		get
		{
			return bool_8;
		}
		[CompilerGenerated]
		set
		{
			bool_8 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class615 smethod_2875()
	{
		return class615;
	}

	public bool method_1610(string P_0)
	{
		object obj = method_2567(P_0);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}

	public string method_1611(string P_0)
	{
		return (method_2567(P_0) as string) ?? StringDecryptor.Decode_55();
	}
}
