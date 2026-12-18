using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("autoblockreset")]
internal sealed class Class316 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class316 class316 = new Class316();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_308();

	[CompilerGenerated]
	internal int @int = 100;

	[SettingChoice("mode", "Mode", new string[] { "Camera", "Silent" }, 335, Values = new string[] { "camera", "silent" })]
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
			@string = value;
		}
	}

	[SettingRange("chance", "Chance", 0.0, 100.0, 338, Unit = "%")]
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
			@int = value;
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
