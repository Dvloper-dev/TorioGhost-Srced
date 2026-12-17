using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns10;

[Class1036("triggerbot")]
internal sealed class Class523 : Class1029
{
	[CompilerGenerated]
	private static readonly Class523 class523 = new Class523();

	private const double @double = 1.0;

	private const double double_0 = 50.0;

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_1193();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(13.4, 13.4);

	[CompilerGenerated]
	private Class1052 class1052 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	private Class1053 class1053 = new Class1053(false, StringDecryptor.Decode_3605());

	[Class1041("mode", "Mode", new string[] { "Bedrock", "Java" }, 732, Values = new string[] { "bedrock", "java" })]
	public string property_255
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

	[Class1038("first_hit_only", "First Hit Only", 735)]
	[Class1050("mode", new object[] { "bedrock" })]
	public bool property_256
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

	[Class1038("hitselect", "Hit Select", 738)]
	public bool property_257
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

	[Class1045("cps_min", "cps_max", "Auto CPS", 1.0, 50.0, 742, Step = 0.1, Format = "F1")]
	[Class1050("mode", new object[] { "bedrock" })]
	[Class1050("first_hit_only", new object[] { false })]
	public Struct444 property_258
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = @struct;
		}
	}

	[Class1047("slot_check", "slots", "Slot Check", 746)]
	public Class1052 property_259
	{
		[CompilerGenerated]
		get
		{
			return class1052;
		}
		[CompilerGenerated]
		set
		{
			class1052 = @class;
		}
	}

	[Class1048("item_check", "allowed_items", "Item Check", ItemFilterPreset.Weapons, 749)]
	public Class1053 property_260
	{
		[CompilerGenerated]
		get
		{
			return class1053;
		}
		[CompilerGenerated]
		set
		{
			class1053 = @class;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class523 smethod_2359()
	{
		return class523;
	}
}
