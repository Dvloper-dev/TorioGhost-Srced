using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns10;

[Class1036("armorhud")]
internal sealed class Class548 : Class1029
{
	[CompilerGenerated]
	private static readonly Class548 class548 = new Class548();

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_3660();

	[CompilerGenerated]
	private bool bool_0 = true;

	[Class1038("horizontal", "Horizontal", 259)]
	public bool property_265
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

	[Class1041("durability", "Durability", new string[] { "Number", "Percent", "Bar Only" }, 263, Values = new string[] { "number", "percent", "bar" })]
	public string property_266
	{
		[CompilerGenerated]
		get
		{
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = text;
		}
	}

	[Class1038("hands", "Held Item + Offhand", 266)]
	public bool property_267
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
	public static Class548 smethod_2443()
	{
		return class548;
	}
}
