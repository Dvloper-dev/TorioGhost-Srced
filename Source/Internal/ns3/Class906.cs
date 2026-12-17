using System;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class906
{
	public const string @string = "Regcky";

	public static bool smethod_4198(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		if (string.Equals(Class841.smethod_3929(P_0), StringDecryptor.Decode_3056(), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string.Equals(Class841.smethod_3929(Class793.smethod_3748(P_0)), StringDecryptor.Decode_3056(), StringComparison.OrdinalIgnoreCase);
	}
}
