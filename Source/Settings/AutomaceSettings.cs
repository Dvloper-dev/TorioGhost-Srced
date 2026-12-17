using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns18;
using ns4;

namespace ns9;

[Class1036("automace")]
internal sealed class Class442 : Class1029
{
	[CompilerGenerated]
	private static readonly Class442 class442 = new Class442();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private double @double = 1.5;

	[CompilerGenerated]
	private int @int = 100;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(12.0, 12.0);

	public const string @string = "off";

	public new const string string_0 = "any";

	public const string string_1 = "density";

	public const string string_2 = "breach";

	[CompilerGenerated]
	private string string_3 = StringDecryptor.Decode_281();

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private string string_4 = StringDecryptor.Decode_275();

	[CompilerGenerated]
	private double double_0 = 8.0;

	[CompilerGenerated]
	private double double_1 = 4.5;

	[CompilerGenerated]
	private double double_2 = 90.0;

	[Class1038("target_mobs", "Target Mobs", 697)]
	public bool property_174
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

	[Class1039("min_fall", "Min Fall", 0.5, 10.0, 700, Step = 0.1, Format = "F1", Unit = " m")]
	public double property_175
	{
		[CompilerGenerated]
		get
		{
			return @double;
		}
		[CompilerGenerated]
		set
		{
			@double = num;
		}
	}

	[Class1039("chance", "Chance", 0.0, 100.0, 703, Unit = "%")]
	public int property_176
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

	[Class1045("cps_min", "cps_max", "Auto CPS", 1.0, 30.0, 706, Step = 0.1, Format = "F1")]
	public Struct444 property_177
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

	[Class1041("swap", "Auto Swap", new string[] { "Off", "Any Mace", "Density", "Breach" }, 711, Values = new string[] { "off", "any", "density", "breach" })]
	public string property_178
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

	[Class1038("switch_back", "Switch Back", 714)]
	[Class1050("swap", new object[] { "any", "density", "breach" })]
	public bool property_179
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

	[Class1041("aim", "Aim Mode", new string[] { "Off", "Silent", "Camera" }, 717, Values = new string[] { "off", "silent", "camera" })]
	public string property_180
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

	[Class1039("aim_smooth", "Aim Smoothness", 1.0, 20.0, 720)]
	[Class1050("aim", new object[] { "camera" })]
	public double property_181
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = num;
		}
	}

	[Class1039("aim_distance", "Max Distance", 1.0, 6.0, 723, Step = 0.1, Format = "F1", Unit = " m")]
	[Class1050("aim", new object[] { "silent", "camera" })]
	public double property_182
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = num;
		}
	}

	[Class1039("aim_fov", "Aim FOV", 15.0, 360.0, 727, Unit = "°")]
	[Class1050("aim", new object[] { "silent", "camera" })]
	public double property_183
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class442 smethod_2116()
	{
		return class442;
	}
}
