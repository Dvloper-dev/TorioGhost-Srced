using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns2;
using ns3;

namespace ns4;

internal static class Class964
{
	internal const long @long = 500L;

	internal static readonly Dictionary<string, (bool On, long Ms)> dictionary_2 = new Dictionary<string, (bool, long)>();

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.Ordinal)
	{
		StringDecryptor.Decode_1841(),
		StringDecryptor.Decode_1842(),
		StringDecryptor.Decode_1843(),
		StringDecryptor.Decode_1844(),
		StringDecryptor.Decode_523(),
		StringDecryptor.Decode_525(),
		StringDecryptor.Decode_1845(),
		StringDecryptor.Decode_1846(),
		StringDecryptor.Decode_1847(),
		StringDecryptor.Decode_3192(),
		StringDecryptor.Decode_3193(),
		StringDecryptor.Decode_1861(),
		StringDecryptor.Decode_3194(),
		StringDecryptor.Decode_1432(),
		StringDecryptor.Decode_1849(),
		StringDecryptor.Decode_1848(),
		StringDecryptor.Decode_1850(),
		StringDecryptor.Decode_1860(),
		StringDecryptor.Decode_1859(),
		StringDecryptor.Decode_1862(),
		StringDecryptor.Decode_1853(),
		StringDecryptor.Decode_1869(),
		StringDecryptor.Decode_1858(),
		StringDecryptor.Decode_1870(),
		StringDecryptor.Decode_526(),
		StringDecryptor.Decode_527(),
		StringDecryptor.Decode_529(),
		StringDecryptor.Decode_1871(),
		StringDecryptor.Decode_1851(),
		StringDecryptor.Decode_1852(),
		StringDecryptor.Decode_1863(),
		StringDecryptor.Decode_1864(),
		StringDecryptor.Decode_1865(),
		StringDecryptor.Decode_1866(),
		StringDecryptor.Decode_1867(),
		StringDecryptor.Decode_1868(),
		StringDecryptor.Decode_1872(),
		StringDecryptor.Decode_1855(),
		StringDecryptor.Decode_1856(),
		StringDecryptor.Decode_1857(),
		StringDecryptor.Decode_1840(),
		StringDecryptor.Decode_1873(),
		StringDecryptor.Decode_1854(),
		StringDecryptor.Decode_3195(),
		StringDecryptor.Decode_1874()
	};

	public const double @double = 0.6;

	public const double double_0 = 1.8;

	internal static readonly Dictionary<nint, (double W, double H, long Ms)> dictionary_2_0 = new Dictionary<nint, (double, double, long)>();

	public static bool smethod_4586(nint P_0, string? P_1)
	{
		if (!Class841.smethod_3928().method_2069(P_1))
		{
			return Class513.smethod_2323(P_0);
		}
		return true;
	}

	public static bool smethod_4587()
	{
		if (!Class841.smethod_3928().method_2081())
		{
			return Class513.smethod_2324();
		}
		return true;
	}

	public static bool smethod_4588(string P_0)
	{
		long tickCount = Environment.TickCount64;
		lock (dictionary_2)
		{
			if (dictionary_2.TryGetValue(P_0, out (bool, long) value) && tickCount - value.Item2 < 500)
			{
				return value.Item1;
			}
			bool flag = Class7.smethod_1().method_42(P_0, StringDecryptor.Decode_3191(), false);
			dictionary_2[P_0] = (flag, tickCount);
			return flag;
		}
	}

	public static (int Hit, List<(float X, float Y, float Z, nint Ptr, string Name)> Entities) smethod_4589(nint P_0, string P_1, bool P_2 = true, bool P_3 = false)
	{
		int item;
		List<(float, float, float, nint, string)> list;
		if (P_2)
		{
			(item, list) = ClientCore.smethod_838(P_0);
		}
		else
		{
			List<(float, float, float, nint, string)> list2 = new List<(float, float, float, nint, string)>();
			list = list2;
			item = 0;
		}
		if (!smethod_4588(P_1))
		{
			return (Hit: item, Entities: list);
		}
		List<(float, float, float, nint, string)> list3 = new List<(float, float, float, nint, string)>(list);
		float num = 1.62f;
		long tickCount = Environment.TickCount64;
		foreach (ClientCore.Struct28 item4 in ClientCore.smethod_196())
		{
			ClientCore.Struct28 a = item4;
			Class718.Enum33 @enum = Class718.smethod_3451(a.method_340());
			if (@enum == Class718.Enum33.enum33 || (P_3 && hashSet_1.Contains(a.method_340())))
			{
				list3.Add((a.method_342(), a.method_344() + num, a.method_346(), a.method_338(), Class750.smethod_3604(a.method_340())));
				var (item2, item3) = Class718.smethod_3456(in a, @enum);
				lock (dictionary_2_0)
				{
					dictionary_2_0[a.method_338()] = (item2, item3, tickCount);
				}
			}
		}
		lock (dictionary_2_0)
		{
			if (dictionary_2_0.Count > 512)
			{
				foreach (nint item5 in new List<nint>(dictionary_2_0.Keys))
				{
					if (tickCount - dictionary_2_0[item5].Ms > 5000)
					{
						dictionary_2_0.Remove(item5);
					}
				}
			}
		}
		return (Hit: item, Entities: list3);
	}

	public static (double W, double H) smethod_4590(nint P_0)
	{
		lock (dictionary_2_0)
		{
			(double, double, long) value;
			return dictionary_2_0.TryGetValue(P_0, out value) ? (W: value.Item1, H: value.Item2) : (W: 0.6, H: 1.8);
		}
	}
}
