using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns8;

[Class1036("autoblockreset")]
internal sealed class Class316 : Class1029
{
	[CompilerGenerated]
	private static readonly Class316 class316 = new Class316();

	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_308();

	[CompilerGenerated]
	private int @int = 100;

	[Class1041("mode", "Mode", new string[] { "Camera", "Silent" }, 335, Values = new string[] { "camera", "silent" })]
	public string property_87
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

	[Class1039("chance", "Chance", 0.0, 100.0, 338, Unit = "%")]
	public int property_88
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
	public static Class316 smethod_1622()
	{
		return class316;
	}

	[SpecialName]
	public bool method_1085()
	{
		return property_87 == StringDecryptor.Decode_309();
	}
}
