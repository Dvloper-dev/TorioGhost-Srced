using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns10;

[Class1036("bowaimbot")]
internal sealed class Class467 : Class1029
{
	[CompilerGenerated]
	private static readonly Class467 class467 = new Class467();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private double @double = 6.0;

	[CompilerGenerated]
	private double double_0 = 90.0;

	[CompilerGenerated]
	private double double_1 = 60.0;

	[CompilerGenerated]
	private double double_2 = 20.0;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private bool bool_1;

	[Class1038("target_mobs", "Target Mobs", 327)]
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
			@bool = flag;
		}
	}

	[Class1041("aim_mode", "Aim Mode", new string[] { "Silent", "Camera" }, 331)]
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
			@int = num;
		}
	}

	[Class1039("smooth", "Smoothness", 1.0, 20.0, 334)]
	[Class1050("aim_mode", new object[] { 1 })]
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
			@double = num;
		}
	}

	[Class1039("fov", "FOV", 15.0, 360.0, 338, Unit = "°")]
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
			double_0 = num;
		}
	}

	[Class1039("max_distance", "Max Distance", 10.0, 100.0, 341, Unit = " m")]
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
			double_1 = num;
		}
	}

	[Class1039("recent_seconds", "Prioritize Recent Opponent", 0.0, 60.0, 346, Unit = " s", MinText = "Off")]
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
			double_2 = num;
		}
	}

	[Class1038("predict", "Predict Movement", 350)]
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
			bool_0 = flag;
		}
	}

	[Class1038("auto_release", "Auto Release", 354)]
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
			bool_1 = flag;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class467 smethod_2196()
	{
		return class467;
	}
}
