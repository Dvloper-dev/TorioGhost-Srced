using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns11;

[Class1036("blockesp")]
internal sealed class Class570 : Class1029
{
	[CompilerGenerated]
	private static readonly Class570 class570 = new Class570();

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_3661();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private double @double = 40.0;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private bool bool_1 = true;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private int @int;

	[Class1049("blocks", "Blocks", ItemFilterPreset.BlockESP, 1407)]
	public string property_274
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

	[Class1038("exposed_only", "Exposed Ores Only", 1411)]
	public bool property_275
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

	[Class1039("max_distance", "Max Distance", 10.0, 64.0, 1414, Unit = " m")]
	public double property_276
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

	[Class1038("labels", "Distance Labels", 1417)]
	public bool property_277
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

	[Class1038("fill", "Fill Block", 1420)]
	public bool property_278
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

	[Class1038("tracers", "Tracer Lines", 1423)]
	public bool property_279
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

	[Class1041("tracer_origin", "Tracer Origin", new string[] { "Bottom", "Center", "Top" }, 1426)]
	[Class1050("tracers", new object[] { true })]
	public int property_280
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
	public static Class570 smethod_2622()
	{
		return class570;
	}
}
