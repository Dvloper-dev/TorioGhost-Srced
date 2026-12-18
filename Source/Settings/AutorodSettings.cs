using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns9;

[SettingCategoryAttribute("autorod")]
internal sealed class Class446 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class446 class446 = new Class446();

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal int int_0 = 100;

	[CompilerGenerated]
	internal double @double = 3.0;

	[CompilerGenerated]
	internal int int_1 = 100;

	[CompilerGenerated]
	internal int int_2 = 500;

	[SettingEnum("target_mobs", "Target Mobs", 411)]
	public bool property_184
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

	[SettingEnum("predict", "Prediction", 414)]
	public bool property_185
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

	[SettingChoice("aim_mode", "Aim Mode", new string[] { "Silent", "Camera", "Off" }, 417)]
	public int property_186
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

	[SettingRange("chance", "Chance", 0.0, 100.0, 420, Unit = "%")]
	public int property_187
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	[SettingRange("min_distance", "Min Distance", 0.0, 6.0, 423, Step = 0.1, Format = "F1", Unit = " m")]
	public double property_188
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

	[SettingRange("delay_ms", "Delay After Hit", 0.0, 500.0, 426, Unit = " ms")]
	public int property_189
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	[SettingRange("cooldown_ms", "Cooldown", 0.0, 2000.0, 429, Unit = " ms")]
	public int property_190
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class446 smethod_2134()
	{
		return class446;
	}
}
