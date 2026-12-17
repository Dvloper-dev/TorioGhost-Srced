using System;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns0;

public static class Class193
{
	public const string @string = "|";

	public static int smethod_1223(string P_0)
	{
		Class1064.smethod_4800(1405644552L);
		int num = 0;
		string[] array = P_0.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == StringDecryptor.Decode_488())
			{
				return num;
			}
			num++;
		}
		return 0;
	}
}
