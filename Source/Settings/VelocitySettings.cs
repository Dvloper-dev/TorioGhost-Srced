using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns8;

[Class1036("velocity")]
internal sealed class Class388 : Class1029
{
	[CompilerGenerated]
	private static readonly Class388 class388 = new Class388();

	private const double @double = 50.0;

	private const double double_0 = 5000.0;

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private double double_1 = 0.99;

	[CompilerGenerated]
	private double double_2 = 0.98;

	[CompilerGenerated]
	private double double_3 = 1.5;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(150.0, 150.0);

	[CompilerGenerated]
	private int int_0 = 100;

	[Class1041("mode", "Mode", new string[] { "Normal", "Timer", "Delay" }, 315)]
	public int property_114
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

	[Class1039("xz", "Horizontal", 0.0, 1.0, 319, Step = 0.01, Scale = 100.0, Unit = "%")]
	[Class1050("mode", new object[] { 0 })]
	public double property_115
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

	[Class1039("y", "Vertical", 0.0, 1.0, 322, Step = 0.01, Scale = 100.0, Unit = "%")]
	[Class1050("mode", new object[] { 0 })]
	public double property_116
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

	[Class1039("knockback_tick_multiplier", "Tick Speed", 0.1, 3.0, 326, Step = 0.1, Format = "F1", Unit = "x")]
	[Class1050("mode", new object[] { 1 })]
	public double property_117
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = num;
		}
	}

	[Class1045("delay_min_ms", "delay_max_ms", "Delay", 50.0, 5000.0, 330, Unit = " ms")]
	[Class1050("mode", new object[] { 2 })]
	public Struct444 property_118
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = @struct;
		}
	}

	[Class1039("delay_chance", "Chance", 0.0, 100.0, 333, Unit = "%")]
	[Class1050("mode", new object[] { 2 })]
	public int property_119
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

	[SpecialName]
	[CompilerGenerated]
	public static Class388 smethod_1888()
	{
		return class388;
	}
}
