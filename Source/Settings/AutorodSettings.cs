using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns9;

[Class1036("autorod")]
internal sealed class Class446 : Class1029
{
	[CompilerGenerated]
	private static readonly Class446 class446 = new Class446();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private int int_0 = 100;

	[CompilerGenerated]
	private double @double = 3.0;

	[CompilerGenerated]
	private int int_1 = 100;

	[CompilerGenerated]
	private int int_2 = 500;

	[Class1038("target_mobs", "Target Mobs", 411)]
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
			@bool = flag;
		}
	}

	[Class1038("predict", "Prediction", 414)]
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
			bool_0 = flag;
		}
	}

	[Class1041("aim_mode", "Aim Mode", new string[] { "Silent", "Camera", "Off" }, 417)]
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
			@int = num;
		}
	}

	[Class1039("chance", "Chance", 0.0, 100.0, 420, Unit = "%")]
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
			int_0 = num;
		}
	}

	[Class1039("min_distance", "Min Distance", 0.0, 6.0, 423, Step = 0.1, Format = "F1", Unit = " m")]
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
			@double = num;
		}
	}

	[Class1039("delay_ms", "Delay After Hit", 0.0, 500.0, 426, Unit = " ms")]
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
			int_1 = num;
		}
	}

	[Class1039("cooldown_ms", "Cooldown", 0.0, 2000.0, 429, Unit = " ms")]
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
			int_2 = num;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class446 smethod_2134()
	{
		return class446;
	}
}
