using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns9;

[Class1036("autocritical")]
internal sealed class Class431 : Class1029
{
	[CompilerGenerated]
	private static readonly Class431 class431 = new Class431();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(3.0, 4.5);

	[CompilerGenerated]
	private bool bool_1 = true;

	[CompilerGenerated]
	private int @int = 100;

	[CompilerGenerated]
	private Class1052 class1052 = new Class1052(false, new bool[9]);

	[CompilerGenerated]
	private Class1053 class1053 = new Class1053(false, StringDecryptor.Decode_3605());

	[Class1038("target_mobs", "Target Mobs", 426)]
	public bool property_161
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

	[Class1038("auto_jump", "Auto Jump", 429)]
	public bool property_162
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

	[Class1045("jump_range_min", "jump_range_max", "Jump Range", 2.0, 6.0, 433, Step = 0.1, Format = "F1", Unit = " m")]
	[Class1050("auto_jump", new object[] { true })]
	public Struct444 property_163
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

	[Class1038("only_while_clicking", "Only While Clicking", 436)]
	[Class1050("auto_jump", new object[] { true })]
	public bool property_164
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

	[Class1039("chance", "Chance", 0.0, 100.0, 439, Unit = "%")]
	public int property_165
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

	[Class1047("slot_check", "slots", "Slot Check", 442)]
	public Class1052 property_166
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

	[Class1048("item_check", "allowed_items", "Item Check", ItemFilterPreset.Weapons, 445)]
	public Class1053 property_167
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
	public static Class431 smethod_2050()
	{
		return class431;
	}
}
