using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns11;

[SettingCategoryAttribute("storageesp")]
internal sealed class Class571 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class571 class571 = new Class571();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3662();

	[CompilerGenerated]
	internal double @double = 64.0;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal int @int;

	[SettingItems("blocks", "Containers", ItemFilterPreset.StorageESP, 1436)]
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
			@string = value;
		}
	}

	[SettingRange("max_distance", "Max Distance", 10.0, 128.0, 1439, Unit = " m")]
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
			@double = value;
		}
	}

	[SettingEnum("labels", "Distance Labels", 1442)]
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
			@bool = value;
		}
	}

	[SettingEnum("tracers", "Tracer Lines", 1445)]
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
			bool_0 = value;
		}
	}

	[SettingChoice("tracer_origin", "Tracer Origin", new string[] { "Bottom", "Center", "Top" }, 1448)]
	[SettingValues("tracers", new object[] { true })]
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
			@int = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class571 smethod_2623()
	{
		return class571;
	}
}
