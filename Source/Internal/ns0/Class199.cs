using System;
using System.Collections.Generic;
using System.Text;
using ns4;

namespace ns0;

public static class Class199
{
	internal static readonly Dictionary<string, long> dictionary_2 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase)
	{
		{
			smethod_1229(new byte[4] { 202, 202, 203, 201 }, 249),
			232424432L
		},
		{
			smethod_1229(new byte[4] { 58, 59, 59, 61 }, 9),
			232424496L
		},
		{
			smethod_1229(new byte[4] { 100, 106, 105, 104 }, 87),
			232424480L
		},
		{
			smethod_1229(new byte[4] { 138, 137, 139, 141 }, 185),
			232424480L
		},
		{
			smethod_1229(new byte[4] { 60, 57, 58, 62 }, 8),
			243593696L
		},
		{
			smethod_1229(new byte[4] { 135, 134, 133, 135 }, 179),
			243314336L
		},
		{
			smethod_1229(new byte[4] { 145, 146, 151, 155 }, 165),
			243404480L
		},
		{
			smethod_1229(new byte[4] { 136, 136, 142, 142 }, 188),
			243404480L
		},
		{
			smethod_1229(new byte[4] { 205, 201, 202, 207 }, 248),
			244190144L
		},
		{
			smethod_1229(new byte[4] { 8, 15, 15, 113 }, 61),
			244194240L
		},
		{
			smethod_1229(new byte[4] { 107, 109, 80, 82 }, 94),
			244194240L
		},
		{
			smethod_1229(new byte[4] { 149, 148, 149, 147 }, 163),
			254668560L
		},
		{
			smethod_1229(new byte[4] { 143, 136, 139, 141 }, 185),
			254672656L
		},
		{
			smethod_1229(new byte[4] { 224, 228, 232, 232 }, 214),
			254672624L
		},
		{
			smethod_1229(new byte[4] { 210, 208, 214, 214 }, 228),
			254676832L
		},
		{
			smethod_1229(new byte[4] { 94, 90, 91, 95 }, 105),
			272796992L
		}
	};

	public static bool smethod_1227(string? P_0, out long P_1)
	{
		P_1 = 0L;
		string text = Class198.smethod_1226(P_0);
		if (text != null && dictionary_2.TryGetValue(text, out P_1))
		{
			return P_1 != 0;
		}
		return false;
	}

	public static void smethod_1228(string P_0, long P_1)
	{
		Class1057.smethod_4784(1183802651L);
		string text = Class198.smethod_1226(P_0);
		if (text != null)
		{
			dictionary_2[text] = P_1;
		}
	}

	internal static string smethod_1229(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
