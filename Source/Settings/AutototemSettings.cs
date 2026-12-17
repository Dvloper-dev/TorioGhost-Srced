using System.Runtime.CompilerServices;
using ns17;
using ns18;
using ns4;

namespace ns10;

[Class1036("autototem")]
internal sealed class Class459 : Class1029
{
	[CompilerGenerated]
	private static readonly Class459 class459 = new Class459();

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(10.0, 30.0);

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[Class1045("delay_min", "delay_max", "Delay", 0.0, 300.0, 308, Unit = " ms")]
	public Struct444 property_196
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

	[Class1038("count_notify", "Count Alert", 311)]
	public bool property_197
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

	[Class1038("inventory_only", "Inventory Only", 314)]
	public bool property_198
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

	[Class1038("keep_hotbar", "Keep Hotbar Totems", 317)]
	public bool property_199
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

	[SpecialName]
	[CompilerGenerated]
	public static Class459 smethod_2165()
	{
		return class459;
	}
}
