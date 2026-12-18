using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("nojumpdelay")]
internal sealed class Class370 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class370 class370 = new Class370();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3602();

	[SettingChoice("mode", "Mode", new string[] { "Memory", "Legit" }, 276, Values = new string[] { "memory", "legit" })]
	public string property_109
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

	[SpecialName]
	[CompilerGenerated]
	public static Class370 smethod_1827()
	{
		return class370;
	}
}
