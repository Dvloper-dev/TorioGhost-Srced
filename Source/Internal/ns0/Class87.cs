using System;
using System.Diagnostics;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

internal static class Class87
{
	[Conditional("NETLOG")]
	public static void smethod_105(string P_0)
	{
	}

	public static string smethod_106(byte[]? b, int P_1 = 32)
	{
		if (b == null)
		{
			return StringDecryptor.Decode_485();
		}
		int num = Math.Min(b.Length, P_1);
		return BitConverter.ToString(b, 0, num).Replace(StringDecryptor.Decode_449(), StringDecryptor.Decode_73()) + ((b.Length > P_1) ? StringDecryptor.Decode_486() : StringDecryptor.Decode_0());
	}
}
