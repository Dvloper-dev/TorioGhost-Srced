using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns13;

[Class1036("esp")]
internal sealed class Class722 : Class1029
{
	[CompilerGenerated]
	private static readonly Class722 class722 = new Class722();

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private int int_0 = -1;

	[CompilerGenerated]
	private double @double;

	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1 = 1.5;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_237();

	[Class1041("mode", "Mode", new string[] { "2D Box", "3D Box", "Duck", "Chams Fill", "Chams Skeleton", "Chams Outline" }, 780)]
	public int property_318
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

	[Class1038("box", "Outline", 784)]
	[Class1050("mode", new object[] { 0, 1, 3 })]
	public bool property_319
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

	[Class1038("rainbow", "Rainbow Mode", 787)]
	[Class1050("mode", new object[] { 0, 1, 3, 4, 5 })]
	public bool property_320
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

	[Class1040("color_hue", "Color", 790)]
	[Class1050("rainbow", new object[] { false })]
	[Class1050("mode", new object[] { 0, 1, 3, 4, 5 })]
	public int property_321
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

	[Class1039("glow_strength", "Glow", 0.0, 2.0, 795, Step = 0.05, Scale = 100.0, Unit = "%", MinText = "Off")]
	[Class1050("mode", new object[] { 0, 1, 3, 4, 5 })]
	public double property_322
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

	[Class1041("chams_style", "Style", new string[] { "Plain", "Ink", "Ember", "Void" }, 801)]
	[Class1050("mode", new object[] { 5 })]
	public int property_323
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

	[Class1039("fill_opacity", "Fill", 0.0, 1.0, 806, Step = 0.01, Scale = 100.0, Unit = "%", MinText = "Off")]
	[Class1050("mode", new object[] { 0, 1, 3, 5 })]
	public double property_324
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

	[Class1039("line_thickness", "Line Thickness", 0.5, 5.0, 811, Step = 0.1, Format = "F1", Unit = " px")]
	[Class1050("mode", new object[] { 0, 1, 3, 4, 5 })]
	public double property_325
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

	[Class1038("self", "Show Self", 816)]
	[Class1050("mode", new object[] { 3, 4, 5 })]
	public bool property_326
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

	[Class1049("targets", "Targets", ItemFilterPreset.ESPTargets, 820)]
	public string property_327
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

	[SpecialName]
	[CompilerGenerated]
	public static Class722 smethod_3504()
	{
		return class722;
	}

	[SpecialName]
	public bool method_1898()
	{
		return property_322 > 0.0;
	}

	[SpecialName]
	public bool method_1899()
	{
		return property_324 > 0.0;
	}
}
