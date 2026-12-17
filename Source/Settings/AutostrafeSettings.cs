using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns8;

[Class1036("autostrafe")]
internal sealed class Class325 : Class1029
{
	[CompilerGenerated]
	private static readonly Class325 class325 = new Class325();

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(250.0, 550.0);

	[CompilerGenerated]
	private bool @bool = true;

	[CompilerGenerated]
	private bool bool_0 = true;

	[Class1045("interval_min", "interval_max", "Switch Interval", 50.0, 1500.0, 289, Unit = " ms")]
	public Struct444 property_91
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

	[Class1038("only_target", "Only on Target", 292)]
	public bool property_92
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

	[Class1038("only_clicking", "Only While Clicking", 295)]
	public bool property_93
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
	public static Class325 smethod_1645()
	{
		return class325;
	}
}
