using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns7;

[SettingCategoryAttribute("inventorysorter")]
internal sealed class Class267 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class267 class267 = new Class267();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_901();

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_745();

	[CompilerGenerated]
	internal string string_1 = StringDecryptor.Decode_905();

	[CompilerGenerated]
	internal string string_2 = StringDecryptor.Decode_903();

	[CompilerGenerated]
	internal string string_3 = StringDecryptor.Decode_904();

	[CompilerGenerated]
	internal string string_4 = StringDecryptor.Decode_917();

	[CompilerGenerated]
	internal string string_5 = StringDecryptor.Decode_912();

	[CompilerGenerated]
	internal string string_6 = StringDecryptor.Decode_928();

	[CompilerGenerated]
	internal string string_7 = StringDecryptor.Decode_928();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal string string_8 = StringDecryptor.Decode_3464();

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(40.0, 80.0);

	[CompilerGenerated]
	internal int @int = 150;

	[SettingChoice("slot1", "Slot 1", new string[] { }, 430, Source = "sorter_kinds")]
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
			@string = value;
		}
	}

	[SettingChoice("slot2", "Slot 2", new string[] { }, 431, Source = "sorter_kinds")]
	public string property_60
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

	[SettingChoice("slot3", "Slot 3", new string[] { }, 432, Source = "sorter_kinds")]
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
			string_1 = value;
		}
	}

	[SettingChoice("slot4", "Slot 4", new string[] { }, 433, Source = "sorter_kinds")]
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
			string_2 = value;
		}
	}

	[SettingChoice("slot5", "Slot 5", new string[] { }, 434, Source = "sorter_kinds")]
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
			string_3 = value;
		}
	}

	[SettingChoice("slot6", "Slot 6", new string[] { }, 435, Source = "sorter_kinds")]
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
			string_4 = value;
		}
	}

	[SettingChoice("slot7", "Slot 7", new string[] { }, 436, Source = "sorter_kinds")]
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
			string_5 = value;
		}
	}

	[SettingChoice("slot8", "Slot 8", new string[] { }, 437, Source = "sorter_kinds")]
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
			string_6 = value;
		}
	}

	[SettingChoice("slot9", "Slot 9", new string[] { }, 438, Source = "sorter_kinds")]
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
			string_7 = value;
		}
	}

	[SettingEnum("drop_junk", "Drop Junk", 441)]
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
			@bool = value;
		}
	}

	[SettingItems("junk", "Junk", ItemFilterPreset.SorterJunk, 444)]
	[SettingValues("drop_junk", new object[] { true })]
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
			string_8 = value;
		}
	}

	[SettingEnum("sort_inventory", "Sort Inventory", 448)]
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
			bool_0 = value;
		}
	}

	[SettingRange3("delay_min", "delay_max", "Click Delay", 20.0, 300.0, 451, Unit = " ms")]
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
			struct444 = value;
		}
	}

	[SettingRange("start_delay", "Start Delay", 0.0, 1000.0, 455, Step = 10.0, Unit = " ms")]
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
			@int = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class267 smethod_1446()
	{
		return class267;
	}
}
