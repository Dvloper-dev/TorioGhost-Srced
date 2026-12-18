using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns18;
using ns4;

namespace ns12;

[SettingCategoryAttribute("chinahat")]
internal sealed class Class639 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class639 class639 = new Class639();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_1521();

	[CompilerGenerated]
	internal double @double = 0.65;

	[CompilerGenerated]
	internal double double_0 = 0.3;

	[CompilerGenerated]
	internal double double_1 = 0.4;

	[CompilerGenerated]
	internal double double_2 = 1.7;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0;

	[SettingOptions("type", 355)]
	public string property_303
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

	[SettingOptions("radius", 356, Min = 0.1, Max = 3.0)]
	public double property_304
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

	[SettingOptions("height", 357, Min = 0.0, Max = 3.0)]
	public double property_305
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	[SettingOptions("opacity", 359, Min = 0.0, Max = 100.0)]
	public double property_306
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	[SettingOptions("y_offset", 360, Min = -5.0, Max = 5.0)]
	public double property_307
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	[SettingOptions("rainbow", 361)]
	public bool property_308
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

	[SettingOptions("with_china", 363)]
	public bool property_309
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

	[SpecialName]
	[CompilerGenerated]
	public static Class639 smethod_3032()
	{
		return class639;
	}
}
