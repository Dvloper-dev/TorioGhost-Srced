using System.Collections.Generic;
using System.Numerics;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class640
{
	public static Enum26 smethod_3033(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (!(text == StringDecryptor.Decode_1524()))
		{
			if (text == StringDecryptor.Decode_1525())
			{
				return Enum26.enum26_1;
			}
			return Enum26.enum26;
		}
		return Enum26.enum26_0;
	}

	public static string smethod_3034(Enum26 P_0)
	{
		return P_0 switch
		{
			Enum26.enum26_0 => StringDecryptor.Decode_1524(), 
			Enum26.enum26_1 => StringDecryptor.Decode_1525(), 
			_ => StringDecryptor.Decode_55(), 
		};
	}

	public static void smethod_3035(List<Struct316> P_0, Enum26 P_1, double P_2, Vector3 P_3)
	{
		switch (P_1)
		{
		case Enum26.enum26_0:
			Class641.smethod_3036(P_0, P_2);
			break;
		case Enum26.enum26_1:
			Class644.smethod_3055(P_0, P_2, P_3);
			break;
		}
	}
}
