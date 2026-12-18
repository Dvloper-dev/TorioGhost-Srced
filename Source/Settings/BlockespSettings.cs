using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns18;
using ns4;

namespace ns11;

[SettingCategoryAttribute("blockesp")]
internal sealed class Class570 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class570 class570 = new Class570();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3661();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal double @double = 40.0;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2;

	[CompilerGenerated]
	internal int @int;

	[SettingItems("blocks", "Blocks", ItemFilterPreset.BlockESP, 1407)]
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
			@string = value;
		}
	}

	[SettingEnum("exposed_only", "Exposed Ores Only", 1411)]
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
			@bool = value;
		}
	}

	[SettingRange("max_distance", "Max Distance", 10.0, 64.0, 1414, Unit = " m")]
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
			@double = value;
		}
	}

	[SettingEnum("labels", "Distance Labels", 1417)]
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
			bool_0 = value;
		}
	}

	[SettingEnum("fill", "Fill Block", 1420)]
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
			bool_1 = value;
		}
	}

	[SettingEnum("tracers", "Tracer Lines", 1423)]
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
			bool_2 = value;
		}
	}

	[SettingChoice("tracer_origin", "Tracer Origin", new string[] { "Bottom", "Center", "Top" }, 1426)]
	[SettingValues("tracers", new object[] { true })]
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
			@int = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class570 smethod_2622()
	{
		return class570;
	}
}
