using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns0;

internal static class Class94
{
	internal const int @int = 4000;

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>();

	internal static nint nint;

	internal static int int_0;

	internal const int int_1 = 96;

	public static void smethod_116()
	{
		nint num = ClientCore.smethod_899();
		if (num == IntPtr.Zero)
		{
			return;
		}
		if (num != nint)
		{
			nint = default!;
			int_0 = 0;
		}
		for (int i = 0; i < 16; i++)
		{
			nint num2 = num + (int_0 & 0xF) * 8864;
			byte[] array = ClientCore.smethod_160(num2, 4);
			if (array != null && BitConverter.ToInt32(array, 0) == 1)
			{
				byte[] array2 = ClientCore.smethod_160(num2, 8864);
				ClientCore.smethod_164(num2, new byte[4]);
				int_0++;
				if (array2 != null)
				{
					smethod_117(array2);
				}
				continue;
			}
			break;
		}
	}

	internal static void smethod_117(byte[] P_0)
	{
		int num = BitConverter.ToInt32(P_0, 4);
		int val = Math.Min(BitConverter.ToInt32(P_0, 8), 256);
		int num2 = Math.Min(BitConverter.ToInt32(P_0, 12), 2048);
		int num3 = Math.Min(BitConverter.ToInt32(P_0, 16), 48);
		int num4 = Math.Min(BitConverter.ToInt32(P_0, 20), val);
		SortedDictionary<(int, int), string> sortedDictionary = new SortedDictionary<(int, int), string>();
		smethod_118(P_0, 32, num4, 0, 48, sortedDictionary);
		smethod_118(P_0, 288, num2, 1, 0, sortedDictionary);
		for (int i = 0; i < num3; i++)
		{
			int num5 = 2336 + i * 136;
			int num6 = BitConverter.ToInt32(P_0, num5);
			int num7 = Math.Min(BitConverter.ToInt32(P_0, num5 + 4), 128);
			if (num7 > 0)
			{
				sortedDictionary[(num6 >> 16, num6 & 0xFFFF)] = smethod_119(P_0, num5 + 8, num7);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(smethod_121(num)).Append(':');
		if (num == 108)
		{
			for (int j = 0; j + 96 <= num2; j += 96)
			{
				int num8 = 288 + j;
				long num9 = BitConverter.ToInt64(P_0, num8);
				int value = BitConverter.ToInt32(P_0, num8 + 48);
				sortedDictionary.TryGetValue((1, j + 16), out var value2);
				sortedDictionary.TryGetValue((1, j + 56), out var value3);
				Class85.smethod_98(num9, value2, value3);
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(18, 5, stringBuilder2);
				handler.AppendLiteral(StringDecryptor.Decode_489());
				handler.AppendFormatted(num9);
				handler.AppendLiteral(StringDecryptor.Decode_73());
				handler.AppendFormatted(value2 ?? StringDecryptor.Decode_490());
				handler.AppendLiteral(StringDecryptor.Decode_491());
				handler.AppendFormatted(value);
				handler.AppendLiteral(StringDecryptor.Decode_492());
				handler.AppendFormatted(P_0[num8 + 88]);
				handler.AppendFormatted((value3 != null) ? (StringDecryptor.Decode_493() + smethod_120(value3) + StringDecryptor.Decode_339()) : StringDecryptor.Decode_0());
				handler.AppendLiteral(StringDecryptor.Decode_494());
				stringBuilder2.Append(ref handler);
			}
		}
		else
		{
			string text = null;
			foreach (KeyValuePair<(int, int), string> item in sortedDictionary)
			{
				if (item.Key.Item1 == 0)
				{
					if (text == null)
					{
						text = item.Value;
					}
					stringBuilder.Append(StringDecryptor.Decode_493()).Append(smethod_120(item.Value)).Append('"');
				}
			}
			if (num == 88 && text != null)
			{
				Class85.smethod_96(text);
			}
			else if (num == 106)
			{
				Class85.smethod_99(text);
			}
		}
		string text2 = stringBuilder.ToString();
		lock (hashSet_1)
		{
			if (hashSet_1.Count >= 4000 || !hashSet_1.Add(text2))
			{
				return;
			}
		}
		Class1013.smethod_4697(text2);
	}

	internal static void smethod_118(byte[] P_0, int P_1, int P_2, int P_3, int P_4, SortedDictionary<(int, int), string> found)
	{
		for (int i = P_4; i + 32 <= P_2; i += 8)
		{
			long num = BitConverter.ToInt64(P_0, P_1 + i + 16);
			if (BitConverter.ToInt64(P_0, P_1 + i + 24) == 15 && num > 0 && num <= 15)
			{
				bool flag = true;
				for (int j = 0; j < num && flag; j++)
				{
					flag = P_0[P_1 + i + j] >= 32 || P_0[P_1 + i + j] >= 128;
				}
				if (flag && P_0[P_1 + i + num] == 0)
				{
					found[(P_3, i)] = smethod_119(P_0, P_1 + i, (int)num);
					i += 24;
				}
			}
		}
	}

	internal static string smethod_119(byte[] P_0, int P_1, int P_2)
	{
		return Encoding.UTF8.GetString(P_0, P_1, P_2);
	}

	internal static string smethod_120(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c in P_0)
		{
			if (c < ' ' || (c >= '\ue000' && c <= '\uf8ff') || c == '"')
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral(StringDecryptor.Decode_495());
				handler.AppendFormatted((int)c, StringDecryptor.Decode_496());
				stringBuilder2.Append(ref handler);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string smethod_121(int P_0)
	{
		switch (P_0)
		{
		case 106:
			return StringDecryptor.Decode_497();
		case 107:
			return StringDecryptor.Decode_498();
		case 108:
			return StringDecryptor.Decode_499();
		case 88:
			return StringDecryptor.Decode_500();
		default:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_501());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		}
	}
}
