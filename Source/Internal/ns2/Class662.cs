using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns2;

internal static class Class662
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class663
	{
		public static readonly Class663 class663 = new Class663();

		public static Predicate<(nint Bone, string Name)> predicate_1;

		public static Predicate<List<(nint Bone, string Name)>> predicate_1_0;

		internal bool method_1729(List<(nint Bone, string Name)> g)
		{
			return g.Exists(((nint Bone, string Name) b) => b.Name.Equals(StringDecryptor.Decode_1542(), StringComparison.OrdinalIgnoreCase));
		}

		internal bool method_1730((nint Bone, string Name) b)
		{
			return b.Name.Equals(StringDecryptor.Decode_1542(), StringComparison.OrdinalIgnoreCase);
		}
	}

	internal const int @int = 512;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<nint, (float[]? M, long At)> dictionary_2 = new Dictionary<nint, (float[], long)>();

	internal static readonly long @long = Stopwatch.Frequency * 3 / 1000;

	[SpecialName]
	internal static int smethod_3137()
	{
		return 232 + ClientCore.smethod_373();
	}

	[SpecialName]
	internal static int smethod_3138()
	{
		return 56 + ClientCore.smethod_373();
	}

	public static bool smethod_3139(long P_0)
	{
		if (P_0 >= 65536)
		{
			return P_0 <= 140737488355327L;
		}
		return false;
	}

	public static IEnumerable<(nint Bone, string Name)> smethod_3140(nint P_0)
	{
		List<List<(nint, string)>> list = smethod_3141(P_0);
		int num = list.FindIndex((List<(nint Bone, string Name)> g) => g.Exists(((nint Bone, string Name) b) => b.Name.Equals(StringDecryptor.Decode_1542(), StringComparison.OrdinalIgnoreCase)));
		if (num > 0)
		{
			List<List<(nint, string)>> list2 = list;
			int index = default!;
			List<(nint, string)> value = list[num];
			List<(nint, string)> value2 = list[0];
			list[0] = value;
			list2[index] = value2;
		}
		foreach (List<(nint, string)> item in list)
		{
			foreach (var item2 in item)
			{
				yield return item2;
			}
		}
	}

	internal static List<List<(nint Bone, string Name)>> smethod_3141(nint P_0)
	{
		List<List<(nint, string)>> list = new List<List<(nint, string)>>();
		byte[] array = ClientCore.smethod_160(P_0 + 8, 16);
		if (array == null)
		{
			return list;
		}
		long num = BitConverter.ToInt64(array, 0);
		long num2 = BitConverter.ToInt64(array, 8);
		if (!smethod_3139(num) || num2 <= 0 || num2 > 512)
		{
			return list;
		}
		byte[] array2 = ClientCore.smethod_160((nint)num, 8);
		long num3 = ((array2 == null) ? 0 : BitConverter.ToInt64(array2, 0));
		int num4 = 0;
		while (num3 != num && smethod_3139(num3) && num4 <= num2)
		{
			byte[] array3 = ClientCore.smethod_160((nint)num3, 40);
			if (array3 == null)
			{
				break;
			}
			long num5 = BitConverter.ToInt64(array3, 24);
			long num6 = BitConverter.ToInt64(array3, 32);
			if (smethod_3139(num5) && num6 > num5 && (num6 - num5) % smethod_3137() == 0L && (num6 - num5) / smethod_3137() < 256)
			{
				int num7 = (int)((num6 - num5) / smethod_3137());
				List<(nint, string)> list2 = new List<(nint, string)>(num7);
				for (int i = 0; i < num7; i++)
				{
					nint num8 = (nint)(num5 + (long)i * (long)smethod_3137());
					string text = smethod_3143(num8);
					if (text != null)
					{
						list2.Add((num8, text));
					}
				}
				if (list2.Count > 0)
				{
					list.Add(list2);
				}
			}
			num3 = BitConverter.ToInt64(array3, 0);
			num4++;
		}
		return list;
	}

	public static List<string> smethod_3142(nint P_0, int P_1 = 8)
	{
		List<string> list = new List<string>();
		byte[] array = ClientCore.smethod_160(P_0 + 8, 16);
		if (array == null)
		{
			list.Add(StringDecryptor.Decode_1528());
			return list;
		}
		long num = BitConverter.ToInt64(array, 0);
		long value = BitConverter.ToInt64(array, 8);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1529());
		defaultInterpolatedStringHandler.AppendFormatted(num, StringDecryptor.Decode_447());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1530());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!smethod_3139(num))
		{
			return list;
		}
		byte[] array2 = ClientCore.smethod_160((nint)num, 8);
		long num2 = ((array2 == null) ? 0 : BitConverter.ToInt64(array2, 0));
		for (int i = 0; i < P_1; i++)
		{
			if (num2 == num)
			{
				break;
			}
			if (!smethod_3139(num2))
			{
				break;
			}
			byte[] array3 = ClientCore.smethod_160((nint)num2, 48);
			if (array3 == null)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1531());
				defaultInterpolatedStringHandler.AppendFormatted(num2, StringDecryptor.Decode_447());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1532());
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				break;
			}
			int value2 = BitConverter.ToInt32(array3, 16);
			long num3 = BitConverter.ToInt64(array3, 24);
			long num4 = BitConverter.ToInt64(array3, 32);
			long num5 = num4 - num3;
			string value3 = (smethod_3139(num3) ? (smethod_3143((nint)num3) ?? StringDecryptor.Decode_490()) : StringDecryptor.Decode_449());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 8);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1533());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1534());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1535());
			defaultInterpolatedStringHandler.AppendFormatted(num3, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1536());
			defaultInterpolatedStringHandler.AppendFormatted(num4, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1537());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1538());
			defaultInterpolatedStringHandler.AppendFormatted((num5 > 0) ? (num5 / smethod_3137()) : 0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1539());
			defaultInterpolatedStringHandler.AppendFormatted((num5 > 0) ? (num5 % smethod_3137()) : 0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1540());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			num2 = BitConverter.ToInt64(array3, 0);
		}
		return list;
	}

	public static string? smethod_3143(nint P_0)
	{
		byte[] array = ClientCore.smethod_160(P_0 + 16, 8);
		long num = ((array == null) ? 0 : BitConverter.ToInt64(array, 0));
		if (smethod_3139(num))
		{
			byte[] array2 = ClientCore.smethod_160((nint)num, 32);
			if (array2 != null)
			{
				int i;
				for (i = 0; i < array2.Length && array2[i] >= 32 && array2[i] <= 126; i++)
				{
				}
				if (i > 0 && i < array2.Length && array2[i] == 0)
				{
					return Encoding.ASCII.GetString(array2, 0, i);
				}
			}
		}
		return ClientCore.smethod_591(P_0 + 16);
	}

	public static float[]? smethod_3144(nint P_0)
	{
		if (P_0 == IntPtr.Zero)
		{
			return null;
		}
		long timestamp = Stopwatch.GetTimestamp();
		lock (@object)
		{
			if (dictionary_2.TryGetValue(P_0, out (float[], long) value) && timestamp - value.Item2 < @long)
			{
				return (value.Item1 == null) ? null : ((float[])value.Item1.Clone());
			}
		}
		float[] array = smethod_3145(P_0);
		lock (@object)
		{
			if (dictionary_2.Count > 2048)
			{
				dictionary_2.Clear();
			}
			dictionary_2[P_0] = (array, timestamp);
		}
		if (array != null)
		{
			return (float[])array.Clone();
		}
		return null;
	}

	internal static float[]? smethod_3145(nint P_0)
	{
		byte[] array = ClientCore.smethod_160(P_0 + smethod_3138(), 64);
		for (int i = 0; i < 2; i++)
		{
			if (array == null)
			{
				break;
			}
			byte[] array2 = ClientCore.smethod_160(P_0 + smethod_3138(), 64);
			if (array2 == null || array2.AsSpan().SequenceEqual(array))
			{
				break;
			}
			array = array2;
		}
		if (array == null)
		{
			return null;
		}
		float[] array3 = new float[16];
		for (int j = 0; j < 16; j++)
		{
			array3[j] = BitConverter.ToSingle(array, j * 4);
		}
		if (!float.IsFinite(array3[0]) || !float.IsFinite(array3[5]) || !float.IsFinite(array3[12]) || !float.IsFinite(array3[13]))
		{
			return null;
		}
		return array3;
	}
}
