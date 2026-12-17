using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns14;

[Class1036("potcounter")]
internal sealed class Class815 : Class1029
{
	[CompilerGenerated]
	private static readonly Class815 class815 = new Class815();

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private double @double = 5.0;

	[CompilerGenerated]
	private bool @bool;

	[Class1041("mode", "Mode", new string[] { "Potion", "Soup" }, 158)]
	public int property_401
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

	[Class1039("low_count", "Low Count Warning", 0.0, 20.0, 162)]
	public double property_402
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

	[Class1038("hide_empty", "Hide When Empty", 165)]
	public bool property_403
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
	public static Class815 smethod_3834()
	{
		return class815;
	}
}
