using System;
using System.Collections.Generic;
using ns4;

namespace ns0;

internal static class BitHelper
{
	internal static readonly Dictionary<string, Action> dictionary_2 = new Dictionary<string, Action>();

	internal static readonly object @object = new object();

	public static void smethod_1201(string P_0, Action P_1)
	{
		Class1070.smethod_4815(1408514591L);
		if (string.IsNullOrWhiteSpace(P_0) || P_1 == null)
		{
			return;
		}
		lock (@object)
		{
			dictionary_2[P_0] = P_1;
		}
	}

	public static void smethod_1202(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return;
		}
		lock (@object)
		{
			dictionary_2.Remove(P_0);
		}
	}

	public static void smethod_1203()
	{
		Class1071.smethod_4817(1633916702L);
		List<Action> list;
		lock (@object)
		{
			list = new List<Action>(dictionary_2.Values);
			dictionary_2.Clear();
		}
		foreach (Action item in list)
		{
			try
			{
				item();
			}
			catch
			{
			}
		}
	}
}
