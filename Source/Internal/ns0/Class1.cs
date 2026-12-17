using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

public class Class1
{
	[CompilerGenerated]
	private string @string = StringDecryptor.Decode_0();

	[CompilerGenerated]
	private string string_0 = StringDecryptor.Decode_0();

	[JsonPropertyName("name")]
	public string property_2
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

	[JsonPropertyName("browser_download_url")]
	public string property_3
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = text;
		}
	}
}
