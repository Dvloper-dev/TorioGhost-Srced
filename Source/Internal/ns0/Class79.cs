using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

internal static class Class79
{
	public static readonly (string Name, string Keyword, bool On)[] array = new(string, string, bool)[8]
	{
		(StringDecryptor.Decode_395(), StringDecryptor.Decode_237(), true),
		(StringDecryptor.Decode_396(), StringDecryptor.Decode_239(), false),
		(StringDecryptor.Decode_397(), StringDecryptor.Decode_240(), false),
		(StringDecryptor.Decode_398(), StringDecryptor.Decode_242(), false),
		(StringDecryptor.Decode_399(), StringDecryptor.Decode_244(), false),
		(StringDecryptor.Decode_400(), StringDecryptor.Decode_245(), false),
		(StringDecryptor.Decode_401(), StringDecryptor.Decode_247(), false),
		(StringDecryptor.Decode_402(), StringDecryptor.Decode_403(), false)
	};

	public const string @string = "player";

	public static HashSet<string> smethod_64(string? csv)
	{
		return new HashSet<string>((csv ?? StringDecryptor.Decode_0()).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), StringComparer.OrdinalIgnoreCase);
	}
}
