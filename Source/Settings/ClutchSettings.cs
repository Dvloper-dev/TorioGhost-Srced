using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[Class1036("clutch")]
internal sealed class Class337 : Class1029
{
	[CompilerGenerated]
	private static readonly Class337 class337 = new Class337();

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private int @int = 16;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[Class1038("switch_back", "Switch Back", 1200)]
	public bool property_94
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

	[Class1038("backwards_only", "Backwards Only", 1203)]
	public bool property_95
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

	[Class1038("fall_damage", "Reduce Fall Damage", 1206)]
	public bool property_96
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

	[Class1038("underside", "Underside Placement", 1209)]
	public bool property_97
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

	[Class1039("void_depth", "Void Depth", 0.0, 64.0, 1212)]
	public int property_98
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

	[Class1038("edge_jump", "Edge Jump", 1216)]
	public bool property_99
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

	[Class1038("flat_telly", "Flat Telly", 1221)]
	public bool property_100
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = flag;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class337 smethod_1697()
	{
		return class337;
	}
}
