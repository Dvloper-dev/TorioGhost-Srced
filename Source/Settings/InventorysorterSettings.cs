using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns7;

[Class1036("inventorysorter")]
internal sealed class Class267 : Class1029
{
	[CompilerGenerated]
	private static readonly Class267 class267 = new Class267();

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_901();

	[CompilerGenerated]
	private new string string_0 = StringDecryptor.Decode_745();

	[CompilerGenerated]
	private string string_1 = StringDecryptor.Decode_905();

	[CompilerGenerated]
	private string string_2 = StringDecryptor.Decode_903();

	[CompilerGenerated]
	private string string_3 = StringDecryptor.Decode_904();

	[CompilerGenerated]
	private string string_4 = StringDecryptor.Decode_917();

	[CompilerGenerated]
	private string string_5 = StringDecryptor.Decode_912();

	[CompilerGenerated]
	private string string_6 = StringDecryptor.Decode_928();

	[CompilerGenerated]
	private string string_7 = StringDecryptor.Decode_928();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private string string_8 = StringDecryptor.Decode_3464();

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(40.0, 80.0);

	[CompilerGenerated]
	private int @int = 150;

	[Class1041("slot1", "Slot 1", new string[] { }, 430, Source = "sorter_kinds")]
	public string property_59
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

	[Class1041("slot2", "Slot 2", new string[] { }, 431, Source = "sorter_kinds")]
	public string property_60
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

	[Class1041("slot3", "Slot 3", new string[] { }, 432, Source = "sorter_kinds")]
	public string property_61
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

	[Class1041("slot4", "Slot 4", new string[] { }, 433, Source = "sorter_kinds")]
	public string property_62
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

	[Class1041("slot5", "Slot 5", new string[] { }, 434, Source = "sorter_kinds")]
	public string property_63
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

	[Class1041("slot6", "Slot 6", new string[] { }, 435, Source = "sorter_kinds")]
	public string property_64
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

	[Class1041("slot7", "Slot 7", new string[] { }, 436, Source = "sorter_kinds")]
	public string property_65
	{
		[CompilerGenerated]
		get
		{
			return string_5;
		}
		[CompilerGenerated]
		set
		{
			string_5 = text;
		}
	}

	[Class1041("slot8", "Slot 8", new string[] { }, 437, Source = "sorter_kinds")]
	public string property_66
	{
		[CompilerGenerated]
		get
		{
			return string_6;
		}
		[CompilerGenerated]
		set
		{
			string_6 = text;
		}
	}

	[Class1041("slot9", "Slot 9", new string[] { }, 438, Source = "sorter_kinds")]
	public string property_67
	{
		[CompilerGenerated]
		get
		{
			return string_7;
		}
		[CompilerGenerated]
		set
		{
			string_7 = text;
		}
	}

	[Class1038("drop_junk", "Drop Junk", 441)]
	public bool property_68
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

	[Class1049("junk", "Junk", ItemFilterPreset.SorterJunk, 444)]
	[Class1050("drop_junk", new object[] { true })]
	public string property_69
	{
		[CompilerGenerated]
		get
		{
			return string_8;
		}
		[CompilerGenerated]
		set
		{
			string_8 = text;
		}
	}

	[Class1038("sort_inventory", "Sort Inventory", 448)]
	public bool property_70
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

	[Class1045("delay_min", "delay_max", "Click Delay", 20.0, 300.0, 451, Unit = " ms")]
	public Struct444 property_71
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

	[Class1039("start_delay", "Start Delay", 0.0, 1000.0, 455, Step = 10.0, Unit = " ms")]
	public int property_72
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

	[SpecialName]
	[CompilerGenerated]
	public static Class267 smethod_1446()
	{
		return class267;
	}
}
