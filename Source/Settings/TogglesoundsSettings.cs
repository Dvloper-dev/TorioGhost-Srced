using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns16;

[SettingCategoryAttribute("togglesounds")]
internal sealed class Class950 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class950 class950 = new Class950();

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_3115();

	[SettingChoice("sound", "Sound Set", new string[] { }, 254, Source = "sound_sets")]
	public string property_441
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
	public static Class950 smethod_4533()
	{
		return class950;
	}
}
