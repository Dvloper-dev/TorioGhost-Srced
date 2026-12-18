using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

public class Class0
{
	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_0();

	[CompilerGenerated]
	internal List<Class1> list_1 = new List<Class1>();

	[JsonPropertyName("tag_name")]
	public string property_0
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

	[JsonPropertyName("assets")]
	public List<Class1> property_1
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = default!;
		}
	}
}
