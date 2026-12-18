using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ns4;

internal static class Class979
{
	internal static readonly ConcurrentDictionary<(int X, int Y, int Z), long> concurrentDictionary_2 = new ConcurrentDictionary<(int, int, int), long>();

	public static IEnumerable<((int X, int Y, int Z) Pos, long Until)> sproperty_18
	{
		get
		{
			foreach (KeyValuePair<(int, int, int), long> item in concurrentDictionary_2)
			{
				yield return (Pos: item.Key, Until: item.Value);
			}
		}
	}

	public static void smethod_4618(int P_0, int P_1, int P_2, long P_3)
	{
		concurrentDictionary_2[(P_0, P_1, P_2)] = Environment.TickCount64 + P_3;
	}

	public static bool smethod_4619(int P_0, int P_1, int P_2)
	{
		return concurrentDictionary_2.ContainsKey((P_0, P_1, P_2));
	}

	public static void smethod_4620(int P_0, int P_1, int P_2)
	{
		concurrentDictionary_2.TryRemove((P_0, P_1, P_2), out var _);
	}

	public static void smethod_4621()
	{
		concurrentDictionary_2.Clear();
	}
}
