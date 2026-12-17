using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns18;
using ns4;

namespace ns6;

[Class1036("auto360")]
internal sealed class Class209 : Class1029
{
	[CompilerGenerated]
	private static readonly Class209 class209 = new Class209();

	[CompilerGenerated]
	private int @int = 20;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(0.085, 0.085);

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_2654();

	[Class1039("sensitivity", "Sensitivity", 1.0, 20.0, 212)]
	public int property_33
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

	[Class1045("min_pulse", "max_pulse", "Sticky Aim Pulse", 0.01, 0.5, 216, Step = 0.001, Scale = 1000.0, Unit = " ms")]
	public Struct444 property_34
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

	[Class1041("direction", "Direction", new string[] { "Right", "Left", "Alternate", "Random" }, 219, Values = new string[] { "Right", "Left", "Alternate", "Random" })]
	public string property_35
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

	[SpecialName]
	[CompilerGenerated]
	public static Class209 smethod_1260()
	{
		return class209;
	}
}
