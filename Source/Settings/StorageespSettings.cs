using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns11;

[Class1036("storageesp")]
internal sealed class Class571 : Class1029
{
	[CompilerGenerated]
	private static readonly Class571 class571 = new Class571();

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_3662();

	[CompilerGenerated]
	private double @double = 64.0;

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private int @int;

	[Class1049("blocks", "Containers", ItemFilterPreset.StorageESP, 1436)]
	public string property_281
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

	[Class1039("max_distance", "Max Distance", 10.0, 128.0, 1439, Unit = " m")]
	public double property_282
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

	[Class1038("labels", "Distance Labels", 1442)]
	public bool property_283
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

	[Class1038("tracers", "Tracer Lines", 1445)]
	public bool property_284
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

	[Class1041("tracer_origin", "Tracer Origin", new string[] { "Bottom", "Center", "Top" }, 1448)]
	[Class1050("tracers", new object[] { true })]
	public int property_285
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
	public static Class571 smethod_2623()
	{
		return class571;
	}
}
