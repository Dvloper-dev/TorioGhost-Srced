using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using ns4;

namespace ns1;

[DefaultMember("Item")]
internal sealed class Class338
{
	public const int @int = -64;

	public const int int_0 = 320;

	private readonly Func<List<Struct125>, Dictionary<Struct125, Enum48>> func_2;

	private readonly Dictionary<Struct125, Enum48> dictionary_2;

	private readonly Dictionary<Struct125, Enum48> dictionary_2_0;

	public int int_1;

	public int int_2;

	public long @long;

	public Class338(Func<List<Struct125>, Dictionary<Struct125, Enum48>> P_0, Dictionary<Struct125, Enum48> P_1, Dictionary<Struct125, Enum48>? cache = null)
	{
		func_2 = P_0;
		dictionary_2_0 = P_1;
		dictionary_2 = cache ?? new Dictionary<Struct125, Enum48>();
	}

	[SpecialName]
	public Enum48 method_1124(Struct125 P_0)
	{
		if (dictionary_2_0.TryGetValue(P_0, out var value))
		{
			return value;
		}
		if (P_0.method_1099() < -128 || P_0.method_1099() > 320)
		{
			return Enum48.enum48_0 | Enum48.enum48_1;
		}
		if (dictionary_2.TryGetValue(P_0, out var value2))
		{
			return value2;
		}
		method_1127(P_0.method_1097() - 1, P_0.method_1099() - 3, P_0.method_1101() - 1, P_0.method_1097() + 1, P_0.method_1099() + 1, P_0.method_1101() + 1);
		if (!dictionary_2.TryGetValue(P_0, out value2))
		{
			return Enum48.enum48;
		}
		return value2;
	}

	[SpecialName]
	public Enum48 method_1125(int P_0, int P_1, int P_2)
	{
		return method_1124(new Struct125(P_0, P_1, P_2));
	}

	public void method_1126(List<Struct125> P_0)
	{
		List<Struct125> list = new List<Struct125>();
		foreach (Struct125 item in P_0)
		{
			if (!dictionary_2.ContainsKey(item) && !dictionary_2_0.ContainsKey(item) && item.method_1099() >= -128 && item.method_1099() <= 320)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		if (dictionary_2.Count > 16384)
		{
			dictionary_2.Clear();
		}
		long timestamp = Stopwatch.GetTimestamp();
		Dictionary<Struct125, Enum48> dictionary = func_2(list);
		int_1++;
		int_2 += list.Count;
		@long += Stopwatch.GetTimestamp() - timestamp;
		foreach (Struct125 item2 in list)
		{
			dictionary_2[item2] = (dictionary.TryGetValue(item2, out var value) ? value : Enum48.enum48);
		}
	}

	public void method_1127(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5)
	{
		List<Struct125> list = new List<Struct125>();
		for (int i = P_0; i <= P_3; i++)
		{
			for (int j = P_1; j <= P_4; j++)
			{
				for (int k = P_2; k <= P_5; k++)
				{
					list.Add(new Struct125(i, j, k));
				}
			}
		}
		method_1126(list);
	}

	public bool method_1128(Struct125 P_0)
	{
		return dictionary_2_0.ContainsKey(P_0);
	}

	[SpecialName]
	public double method_1129()
	{
		return (double)@long * 1000.0 / (double)Stopwatch.Frequency;
	}
}
