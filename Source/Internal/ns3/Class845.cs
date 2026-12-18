using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class845
{
	internal const long @long = 2000L;

	internal static readonly Dictionary<string, short> dictionary_2 = new Dictionary<string, short>();

	internal static long long_0 = -4611686018427387904L;

	internal static readonly Dictionary<int, (string Pad, uint Flag)> dictionary_2_0 = new Dictionary<int, (string, uint)>
	{
		[1] = (StringDecryptor.Decode_2045(), 4u),
		[2] = (StringDecryptor.Decode_2044(), 8u),
		[3] = (StringDecryptor.Decode_2046(), 16u),
		[4] = (StringDecryptor.Decode_2047(), 32u),
		[5] = (StringDecryptor.Decode_2051(), 64u),
		[6] = (StringDecryptor.Decode_2052(), 128u),
		[7] = (StringDecryptor.Decode_1712(), 256u),
		[8] = (StringDecryptor.Decode_1710(), 512u),
		[9] = (StringDecryptor.Decode_2050(), 4096u),
		[10] = (StringDecryptor.Decode_2823(), 8192u),
		[11] = (StringDecryptor.Decode_1711(), 1024u),
		[12] = (StringDecryptor.Decode_1709(), 2048u),
		[-99] = (StringDecryptor.Decode_2824(), 0u),
		[-100] = (StringDecryptor.Decode_2049(), 0u)
	};

	internal static readonly Dictionary<string, (string Pad, uint Flag)?> dictionary_2_1 = new Dictionary<string, (string, uint)?>();

	internal static long long_1 = -4611686018427387904L;

	public static short smethod_3960(string P_0, short P_1)
	{
		long tickCount = Environment.TickCount64;
		lock (dictionary_2)
		{
			if (tickCount - long_0 > 2000)
			{
				dictionary_2.Clear();
				long_0 = tickCount;
			}
			if (dictionary_2.TryGetValue(P_0, out var value))
			{
				return value;
			}
			short num = P_1;
			if (Class887.smethod_4177().TryGetValue(StringDecryptor.Decode_2821() + P_0, out string value2) && int.TryParse(value2.Split(',')[0].Trim(), out var result) && result > 0 && result < 256)
			{
				num = (short)result;
			}
			dictionary_2[P_0] = value;
			return num;
		}
	}

	public static bool smethod_3961(string P_0)
	{
		return Class887.smethod_4177().ContainsKey(StringDecryptor.Decode_2821() + P_0);
	}

	public static string? smethod_3962(uint P_0)
	{
		foreach (var (result, num) in dictionary_2_0.Values)
		{
			if (num == P_0 && num != 0)
			{
				return result;
			}
		}
		return null;
	}

	public static (string Pad, uint Flag)? smethod_3963(string P_0, int P_1)
	{
		long tickCount = Environment.TickCount64;
		lock (dictionary_2_1)
		{
			if (tickCount - long_1 > 2000)
			{
				dictionary_2_1.Clear();
				long_1 = tickCount;
			}
			if (dictionary_2_1.TryGetValue(P_0, out (string, uint)? value))
			{
				return value;
			}
			int key = P_1;
			if (Class887.smethod_4177().TryGetValue(StringDecryptor.Decode_2822() + P_0, out string value2) && int.TryParse(value2.Split(',')[0].Trim(), out var result))
			{
				key = result;
			}
			(string, uint) value3;
			(string, uint)? tuple = (dictionary_2_0.TryGetValue(key, out value3) ? new(string, uint)?(value3) : (((string, uint)?)null));
			dictionary_2_1[P_0] = tuple;
			return tuple;
		}
	}

	public static bool smethod_3964(string P_0, int P_1)
	{
		(string, uint)? tuple = smethod_3963(P_0, P_1);
		if (tuple.HasValue)
		{
			return Class846.smethod_3974(tuple.GetValueOrDefault().Item1);
		}
		return false;
	}

	public static uint smethod_3965(string P_0, int P_1)
	{
		return smethod_3963(P_0, P_1)?.Flag ?? 0;
	}

	public static bool smethod_3966()
	{
		var (x, num, _, _) = Class846.smethod_3970();
		if (num > 0.3f)
		{
			return num >= MathF.Abs(x) * 0.5f;
		}
		return false;
	}
}
