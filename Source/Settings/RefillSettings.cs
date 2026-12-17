using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns10;

[Class1036("refill")]
internal sealed class Class498 : Class1029
{
	[CompilerGenerated]
	private static readonly Class498 class498 = new Class498();

	[CompilerGenerated]
	private int @int;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(15.0, 30.0);

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0 = true;

	[Class1041("mode", "Mode", new string[] { "Potion", "Soup" }, 348)]
	public int property_234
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

	[Class1045("delay_min", "delay_max", "Click Delay", 5.0, 150.0, 351, Unit = " ms")]
	public Struct444 property_235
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

	[Class1038("inventory_only", "Inventory Only", 354)]
	public bool property_236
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

	[Class1038("drop_bowls", "Drop Bowls", 358)]
	[Class1050("mode", new object[] { 1 })]
	public bool property_237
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
	public static Class498 smethod_2280()
	{
		return class498;
	}
}
