using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns10;

[Class1036("reach")]
internal sealed class Class489 : Class1029
{
	[CompilerGenerated]
	private static readonly Class489 class489 = new Class489();

	private const double @double = 3.0;

	private const double double_0 = 7.0;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private double double_1 = 3.12;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(3.0, 3.6);

	[CompilerGenerated]
	private double double_2 = 5.7;

	[Class1038("randomizer_enabled", "Randomizer", 122)]
	public bool property_230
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

	[Class1039("reach", "Reach", 3.0, 7.0, 125, Step = 0.01, Format = "F2")]
	[Class1050("randomizer_enabled", new object[] { false })]
	public double property_231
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

	[Class1045("min", "max", "Reach", 3.0, 7.0, 128, Step = 0.01, Format = "F2")]
	[Class1050("randomizer_enabled", new object[] { true })]
	public Struct444 property_232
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

	[Class1039("block_reach", "Block Reach", 5.699999809265137, 12.0, 132, Step = 0.01, Format = "F2")]
	public double property_233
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

	[SpecialName]
	[CompilerGenerated]
	public static Class489 smethod_2254()
	{
		return class489;
	}
}
