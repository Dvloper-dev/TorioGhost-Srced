using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns10;

[SettingCategoryAttribute("bowaimbot")]
internal sealed class Class467 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class467 class467 = new Class467();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal double @double = 6.0;

	[CompilerGenerated]
	internal double double_0 = 90.0;

	[CompilerGenerated]
	internal double double_1 = 60.0;

	[CompilerGenerated]
	internal double double_2 = 20.0;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1;

	[SettingEnum("target_mobs", "Target Mobs", 327)]
	public bool property_209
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

	[SettingChoice("aim_mode", "Aim Mode", new string[] { "Silent", "Camera" }, 331)]
	public int property_210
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

	[SettingRange("smooth", "Smoothness", 1.0, 20.0, 334)]
	[SettingValues("aim_mode", new object[] { 1 })]
	public double property_211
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

	[SettingRange("fov", "FOV", 15.0, 360.0, 338, Unit = "°")]
	public double property_212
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

	[SettingRange("max_distance", "Max Distance", 10.0, 100.0, 341, Unit = " m")]
	public double property_213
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

	[SettingRange("recent_seconds", "Prioritize Recent Opponent", 0.0, 60.0, 346, Unit = " s", MinText = "Off")]
	public double property_214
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

	[SettingEnum("predict", "Predict Movement", 350)]
	public bool property_215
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

	[SettingEnum("auto_release", "Auto Release", 354)]
	public bool property_216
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

	[SpecialName]
	[CompilerGenerated]
	public static Class467 smethod_2196()
	{
		return class467;
	}
}
