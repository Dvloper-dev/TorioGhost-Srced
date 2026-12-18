using System;
using System.Collections.Generic;
using System.Text;

namespace ns0;

public static class Class200
{
	internal static readonly Dictionary<string, long> dictionary_2;

	public static bool smethod_1230(string? P_0, out long P_1)
	{
		P_1 = 0L;
		string text = Class198.smethod_1226(P_0);
		if (text != null && dictionary_2.TryGetValue(text, out P_1))
		{
			return P_1 != 0;
		}
		return false;
	}

	static Class200()
	{
		if (false)
		{
			_ = 3352996;
		}
		dictionary_2 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase)
		{
			{
				smethod_1231(new byte[4] { 250, 250, 251, 249 }, 201),
				231804704L
			},
			{
				smethod_1231(new byte[4] { 157, 158, 128, 128 }, 174),
				231804768L
			},
			{
				smethod_1231(new byte[4] { 94, 92, 95, 66 }, 109),
				231804752L
			},
			{
				smethod_1231(new byte[4] { 31, 30, 30, 30 }, 44),
				231804752L
			},
			{
				smethod_1231(new byte[4] { 165, 162, 163, 161 }, 145),
				243584624L
			},
			{
				smethod_1231(new byte[4] { 123, 98, 97, 99 }, 79),
				243305264L
			},
			{
				smethod_1231(new byte[4] { 6, 7, 4, 6 }, 50),
				243395408L
			},
			{
				smethod_1231(new byte[4] { 186, 186, 160, 160 }, 142),
				243395408L
			},
			{
				smethod_1231(new byte[4] { 226, 232, 233, 238 }, 215),
				243503968L
			},
			{
				smethod_1231(new byte[4] { 171, 174, 144, 144 }, 158),
				243508064L
			},
			{
				smethod_1231(new byte[4] { 206, 206, 205, 205 }, 251),
				243508064L
			},
			{
				smethod_1231(new byte[4] { 181, 180, 181, 179 }, 131),
				253146480L
			},
			{
				smethod_1231(new byte[4] { 69, 70, 69, 71 }, 115),
				253150560L
			},
			{
				smethod_1231(new byte[4] { 184, 188, 160, 160 }, 142),
				253150528L
			},
			{
				smethod_1231(new byte[4] { 247, 247, 243, 245 }, 193),
				253154624L
			},
			{
				smethod_1231(new byte[4] { 52, 52, 53, 53 }, 3),
				272801664L
			}
		};
	}

	internal static string smethod_1231(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
