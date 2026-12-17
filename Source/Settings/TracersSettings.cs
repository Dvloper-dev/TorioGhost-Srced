using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns15;

[Class1036("tracers")]
internal sealed class Class829 : Class1029
{
	[CompilerGenerated]
	private static readonly Class829 class829 = new Class829();

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_237();

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private int int_1 = -1;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private double @double = 1.0;

	[CompilerGenerated]
	private double double_0 = 1.5;

	[Class1049("targets", "Targets", ItemFilterPreset.ESPTargets, 260)]
	public string property_419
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

	[Class1041("target_position", "Target Position", new string[] { "Eye (Head)", "Center (Body)", "Feet" }, 263)]
	public int property_420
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

	[Class1041("tracer_origin", "Tracer Origin", new string[] { "Bottom", "Center", "Top" }, 266)]
	public int property_421
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = num;
		}
	}

	[Class1038("rainbow", "Rainbow Mode", 269)]
	public bool property_422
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

	[Class1040("color_hue", "Color", 272)]
	[Class1050("rainbow", new object[] { false })]
	public int property_423
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = num;
		}
	}

	[Class1038("glow", "Glow", 275)]
	public bool property_424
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

	[Class1039("glow_strength", "Glow Strength", 0.25, 2.0, 278, Step = 0.05, Scale = 100.0, Unit = "%")]
	[Class1050("glow", new object[] { true })]
	public double property_425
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

	[Class1039("line_thickness", "Line Thickness", 0.5, 5.0, 281, Step = 0.1, Format = "F1", Unit = " px")]
	public double property_426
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

	[SpecialName]
	[CompilerGenerated]
	public static Class829 smethod_3884()
	{
		return class829;
	}
}
