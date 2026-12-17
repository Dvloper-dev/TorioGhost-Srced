using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("keybindlist")]
internal sealed class Class766 : Class1029
{
	[CompilerGenerated]
	private static readonly Class766 class766 = new Class766();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private int @int = -1;

	[Class1038("active_only", "Active Only", 191)]
	public bool property_349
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

	[Class1040("color_hue", "Color", 194)]
	public int property_350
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

	[SpecialName]
	[CompilerGenerated]
	public static Class766 smethod_3637()
	{
		return class766;
	}
}
