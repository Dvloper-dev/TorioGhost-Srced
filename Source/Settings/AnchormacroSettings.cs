using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns9;

[Class1036("anchormacro")]
internal sealed class Class413 : Class1029
{
	[CompilerGenerated]
	private static readonly Class413 class413 = new Class413();

	[CompilerGenerated]
	private int @int = 1;

	[CompilerGenerated]
	private int int_0 = 50;

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0 = true;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[Class1039("charges", "Charges", 1.0, 4.0, 810)]
	public int property_138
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

	[Class1039("delay_ms", "Delay", 20.0, 250.0, 813, Unit = " ms")]
	public int property_139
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

	[Class1038("explode", "Explode", 816)]
	public bool property_140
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

	[Class1038("switch_back", "Switch Back", 819)]
	public bool property_141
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

	[Class1038("safe_own", "Anchor Safe (Own)", 822)]
	public bool property_142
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

	[Class1038("safe_others", "Anchor Safe (Others)", 825)]
	public bool property_143
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = flag;
		}
	}

	[Class1044("aim_silent", "Aim Mode", "Silent", "Camera", 830)]
	public bool property_144
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = flag;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class413 smethod_1993()
	{
		return class413;
	}
}
