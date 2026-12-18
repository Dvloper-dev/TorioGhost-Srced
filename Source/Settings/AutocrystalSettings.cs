using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns9;

[SettingCategoryAttribute("autocrystal")]
internal sealed class Class437 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class437 class437 = new Class437();

	[CompilerGenerated]
	internal int @int = 16;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0;

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_275();

	[CompilerGenerated]
	internal double @double = 8.0;

	[CompilerGenerated]
	internal double double_0 = 70.0;

	[SettingRange("cps", "CPS", 4.0, 30.0, 802)]
	public int property_168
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

	[SettingEnum("hold_right_click", "Hold Right Click", 805)]
	public bool property_169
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

	[SettingEnum("own_obsidian_only", "Own Obsidian Only", 808)]
	public bool property_170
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

	[SettingChoice("aim", "Aim Mode", new string[] { "Off", "Silent", "Camera" }, 811, Values = new string[] { "off", "silent", "camera" })]
	public string property_171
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

	[SettingRange("aim_smooth", "Aim Smoothness", 1.0, 20.0, 814)]
	[SettingValues("aim", new object[] { "camera" })]
	public double property_172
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

	[SettingRange("aim_fov", "Aim FOV", 15.0, 360.0, 818, Unit = "°")]
	[SettingValues("aim", new object[] { "silent", "camera" })]
	public double property_173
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

	[SpecialName]
	[CompilerGenerated]
	public static Class437 smethod_2093()
	{
		return class437;
	}
}
