using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns7;

[Class1036("blink")]
internal sealed class Class231 : Class1029
{
	[CompilerGenerated]
	private static readonly Class231 class231 = new Class231();

	[CompilerGenerated]
	private int @int = 5000;

	[CompilerGenerated]
	private bool @bool = true;

	[Class1039("max_hold_time", "Forced Release Time", 1000.0, 10000.0, 186, Step = 1.0, Scale = 0.001, Format = "F1", Unit = " s")]
	public int property_47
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

	[Class1038("visuals", "Visuals", 189)]
	public bool property_48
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

	[SpecialName]
	[CompilerGenerated]
	public static Class231 smethod_1327()
	{
		return class231;
	}
}
