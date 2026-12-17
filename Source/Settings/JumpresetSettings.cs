using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns8;

[Class1036("jumpreset")]
internal sealed class Class362 : Class1029
{
	[CompilerGenerated]
	private static readonly Class362 class362 = new Class362();

	[CompilerGenerated]
	private int @int = 100;

	[CompilerGenerated]
	private double @double = 90.0;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0 = true;

	[Class1039("chance", "Chance", 0.0, 100.0, 311, Unit = "%")]
	public int property_105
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

	[Class1039("fov", "FOV", 30.0, 180.0, 314, Unit = "°")]
	public double property_106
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

	[Class1038("only_looking_at_player", "Looking At Player", 317)]
	public bool property_107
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

	[Class1038("water_check", "Water Check", 320)]
	public bool property_108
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
	public static Class362 smethod_1796()
	{
		return class362;
	}
}
