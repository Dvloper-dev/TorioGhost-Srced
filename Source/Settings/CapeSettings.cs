using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns18;
using ns4;

namespace ns12;

[Class1036("cape")]
internal sealed class Class615 : Class1029
{
	[CompilerGenerated]
	private static readonly Class615 class615 = new Class615();

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_1473();

	[CompilerGenerated]
	private new string string_0 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private string string_1 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private string string_2 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private string string_3 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	private string string_4 = StringDecryptor.Decode_55();

	[CompilerGenerated]
	private bool bool_7;

	[CompilerGenerated]
	private bool bool_8;

	[Class1043("show_cape", 506)]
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
			@bool = flag;
		}
	}

	[Class1043("design", 507)]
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
			@string = text;
		}
	}

	[Class1043("wings", 508)]
	public string property_289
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

	[Class1043("sword", 509)]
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
			bool_0 = flag;
		}
	}

	[Class1043("odachi", 510)]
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
			string_1 = text;
		}
	}

	[Class1043("tail", 511)]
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
			bool_1 = flag;
		}
	}

	[Class1043("jetpack", 512)]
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
			bool_2 = flag;
		}
	}

	[Class1043("buddy", 513)]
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
			bool_3 = flag;
		}
	}

	[Class1043("cube", 514)]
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
			string_2 = text;
		}
	}

	[Class1043("torio_pet", 515)]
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
			bool_4 = flag;
		}
	}

	[Class1043("ground_cat", 516)]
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
			bool_5 = flag;
		}
	}

	[Class1043("dog", 517)]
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
			bool_6 = flag;
		}
	}

	[Class1043("face", 518)]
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
			string_3 = text;
		}
	}

	[Class1043("footprints", 519)]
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
			string_4 = text;
		}
	}

	[Class1043("magic_circle", 520)]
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
			bool_7 = flag;
		}
	}

	[Class1043("emote_props", 521)]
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
			bool_8 = flag;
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
