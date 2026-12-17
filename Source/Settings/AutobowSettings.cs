using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns9;

[Class1036("autobow")]
internal sealed class Class417 : Class1029
{
	[CompilerGenerated]
	private static readonly Class417 class417 = new Class417();

	[CompilerGenerated]
	private int @int = 150;

	[CompilerGenerated]
	private int int_0 = 650;

	[CompilerGenerated]
	private bool @bool = true;

	[Class1039("delay_ms", "Use Delay", 50.0, 500.0, 240, Unit = " ms")]
	public int property_145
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

	[Class1039("bow_hold_ms", "Bow Hold", 80.0, 2000.0, 243, Unit = " ms")]
	public int property_146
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

	[Class1038("switch_back", "Switch Back", 246)]
	public bool property_147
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
	public static Class417 smethod_2002()
	{
		return class417;
	}
}
