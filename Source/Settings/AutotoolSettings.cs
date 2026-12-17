using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns6;

[Class1036("autotool")]
internal sealed class Class226 : Class1029
{
	[CompilerGenerated]
	private static readonly Class226 class226 = new Class226();

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0;

	[Class1038("switch_back", "Switch Back", 258)]
	public bool property_45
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

	[Class1038("keep_sword", "Skip Sword", 261)]
	public bool property_46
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

	[SpecialName]
	[CompilerGenerated]
	public static Class226 smethod_1314()
	{
		return class226;
	}
}
