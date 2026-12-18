using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns18;
using ns4;

namespace ns9;

[SettingCategoryAttribute("AutoThrow")]
internal sealed class Class452 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class452 class452 = new Class452();

	public const string @string = "pearl_wind";

	[CompilerGenerated]
	internal new string CardId = StringDecryptor.Decode_1205();

	[CompilerGenerated]
	internal Struct444 struct444 = new Struct444(150.0, 150.0);

	[CompilerGenerated]
	internal int @int = 120;

	[CompilerGenerated]
	internal int int_0;

	[CompilerGenerated]
	internal bool @bool = true;

	[SettingChoice("allowed_items", "Item", new string[] { "Ender Pearls", "Wind Charges", "Ender Pearl + Wind Charge", "Splash Potions", "Snowballs", "Eggs", "Experience Bottles" }, 353, Values = new string[] { "pearl", "wind_charge", "pearl_wind", "potion", "snowball", "egg", "bottle" })]
	public string property_191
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

	[SettingRange3("min", "max", "Use Delay", 50.0, 500.0, 357, Unit = " ms")]
	[SettingValues("allowed_items", new object[] { "pearl", "wind_charge", "potion", "snowball", "egg", "bottle" })]
	public Struct444 property_192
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

	[SettingRange("combo_delay_ms", "Pearl -> Wind Delay", 50.0, 500.0, 361, Unit = " ms")]
	[SettingValues("allowed_items", new object[] { "pearl_wind" })]
	public int property_193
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

	[SettingChoice("look_up_mode", "Look Up", new string[] { "None", "Silent", "Camera" }, 364)]
	[SettingValues("allowed_items", new object[] { "pearl_wind" })]
	public int property_194
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	[SettingEnum("switch_back", "Switch Back", 367)]
	public bool property_195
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
	public static Class452 smethod_2146()
	{
		return class452;
	}
}
