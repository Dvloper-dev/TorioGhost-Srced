using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns3;

internal readonly struct Struct359
{
	private readonly string @string;

	public Struct359(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	private static Class7 smethod_3926()
	{
		return Class7.smethod_1();
	}

	public bool method_2053(string P_0, bool P_1)
	{
		return smethod_3926().method_42(@string, P_0, P_1);
	}

	public double method_2054(string P_0, double P_1)
	{
		return smethod_3926().method_42(@string, P_0, P_1);
	}

	public int method_2055(string P_0, int P_1)
	{
		return (int)Math.Round(smethod_3926().method_42(@string, P_0, (double)P_1));
	}

	public string method_2056(string P_0, string P_1)
	{
		return smethod_3926().method_42(@string, P_0, P_1) ?? P_1;
	}

	public bool[] method_2057(string P_0)
	{
		List<bool> list = smethod_3926().method_42(@string, P_0, new List<bool>()) ?? new List<bool>();
		bool[] array = new bool[9];
		for (int i = 0; i < 9 && i < list.Count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public string[] method_2058(string P_0, string P_1)
	{
		return method_2056(P_0, P_1).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}

	public static string smethod_3927(string P_0)
	{
		return smethod_3926().method_30(P_0, StringDecryptor.Decode_55());
	}
}
