using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns4;

internal static class Class1008
{
	[CompilerGenerated]
	internal static class Class1009
	{
		public static Action<string> action_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class1010
	{
		public static readonly Class1010 class1010 = new Class1010();

		public static Func<char, bool> func_2;

		public static Func<(string Id, string Name, string[] Domains), string> func_2_0;

		public static Func<string, string> func_2_1;

		public static Func<KeyValuePair<string, string>, string> func_2_2;

		internal bool method_2521(char P_0)
		{
			if (!char.IsWhiteSpace(P_0))
			{
				return !char.IsControl(P_0);
			}
			return false;
		}

		internal string method_2522((string Id, string Name, string[] Domains) k)
		{
			return k.Id;
		}

		internal string method_2523(string P_0)
		{
			return P_0;
		}

		internal string method_2524(KeyValuePair<string, string> P_0)
		{
			return P_0.Key;
		}
	}

	[CompilerGenerated]
	internal sealed class Class1011
	{
		public Dictionary<string, string> dictionary_2;

		public string @string;

		internal bool method_2525(string P_0)
		{
			if (dictionary_2.TryGetValue(P_0, out string value))
			{
				return smethod_4687(value, @string);
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class1012
	{
		public string @string;

		internal bool method_2526(KeyValuePair<string, string> P_0)
		{
			return smethod_4687(P_0.Value, @string);
		}
	}

	internal const string @string = "server_profiles";

	internal const string CardId = "map";

	public const string string_1 = "*";

	public static readonly (string Id, string Name, string[] Domains)[] array = new(string, string, string[])[8]
	{
		(StringDecryptor.Decode_812(), StringDecryptor.Decode_3274(), new string[3]
		{
			StringDecryptor.Decode_3275(),
			StringDecryptor.Decode_3276(),
			StringDecryptor.Decode_3277()
		}),
		(StringDecryptor.Decode_828(), StringDecryptor.Decode_3278(), new string[1] { StringDecryptor.Decode_3279() }),
		(StringDecryptor.Decode_820(), StringDecryptor.Decode_3280(), new string[1] { StringDecryptor.Decode_3281() }),
		(StringDecryptor.Decode_826(), StringDecryptor.Decode_3282(), new string[1] { StringDecryptor.Decode_3283() }),
		(StringDecryptor.Decode_818(), StringDecryptor.Decode_3284(), new string[1] { StringDecryptor.Decode_3285() }),
		(StringDecryptor.Decode_822(), StringDecryptor.Decode_3286(), new string[1] { StringDecryptor.Decode_821() }),
		(StringDecryptor.Decode_3287(), StringDecryptor.Decode_3288(), new string[1] { StringDecryptor.Decode_823() }),
		(StringDecryptor.Decode_3289(), StringDecryptor.Decode_3290(), new string[1] { StringDecryptor.Decode_824() })
	};

	internal static readonly object @object = new object();

	[CompilerGenerated]
	internal static Action? action;

	[CompilerGenerated]
	internal static Action? action_0;

	[CompilerGenerated]
	internal static Action<string, string>? action_2;

	internal const long @long = 120000L;

	internal static string? string_2;

	internal static string? string_3;

	internal static long long_0;

	internal static bool @bool;

	public static string? sproperty_19
	{
		get
		{
			lock (@object)
			{
				return string_2;
			}
		}
	}

	public static string smethod_4675(string P_0)
	{
		string text = P_0.Trim().TrimEnd('.').ToLowerInvariant();
		(string, string, string[])[] array = Class1008.array;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string[]) tuple = array[i];
			string[] item = tuple.Item3;
			foreach (string text2 in item)
			{
				if (text == text2 || text.EndsWith(StringDecryptor.Decode_3() + text2, StringComparison.Ordinal))
				{
					return tuple.Item1;
				}
			}
		}
		return text;
	}

	public static string? smethod_4676(string P_0)
	{
		string text = string.Concat(from c in P_0.Normalize(NormalizationForm.FormKC)
			where !char.IsWhiteSpace(c) && !char.IsControl(c)
			select c);
		int num = text.IndexOf(StringDecryptor.Decode_782(), StringComparison.Ordinal);
		if (num >= 0)
		{
			string text2 = default!;
			int num2 = num + 3;
			text = text2.Substring(num2, text2.Length - num2);
		}
		int num3 = text.IndexOfAny(new char[4] { ':', '/', '?', '#' });
		if (num3 >= 0)
		{
			text = text.Substring(0, num3);
		}
		text = text.Trim('.').ToLowerInvariant();
		if (!text.Contains('.') || text.Length > 253)
		{
			return null;
		}
		UriHostNameType uriHostNameType = Uri.CheckHostName(text);
		if ((uint)(uriHostNameType - 2) > 1u)
		{
			return null;
		}
		return smethod_4675(text);
	}

	internal static string? smethod_4677(Dictionary<string, string> P_0, string P_1)
	{
		if (P_0.ContainsKey(P_1))
		{
			return P_1;
		}
		if (Uri.CheckHostName(P_1) != UriHostNameType.Dns)
		{
			return null;
		}
		for (int num = P_1.IndexOf('.'); num >= 0; num = P_1.IndexOf('.', num + 1))
		{
			string text = P_1;
			int num2 = num + 1;
			if (P_0.ContainsKey(text.Substring(num2, text.Length - num2)))
			{
				text = P_1;
				num2 = num + 1;
				return text.Substring(num2, text.Length - num2);
			}
		}
		return null;
	}

	public static bool smethod_4678(string P_0, string P_1)
	{
		Dictionary<string, string> dictionary = smethod_4680();
		string text = smethod_4677(dictionary, P_1);
		if (text != null)
		{
			return smethod_4687(dictionary[text], P_0);
		}
		return false;
	}

	public static string smethod_4679(string P_0)
	{
		if (P_0 == StringDecryptor.Decode_514())
		{
			return VectorHelper.smethod_4148(StringDecryptor.Decode_3271());
		}
		(string, string, string[])[] array = Class1008.array;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string[]) tuple = array[i];
			if (tuple.Item1 == P_0)
			{
				return tuple.Item2;
			}
		}
		return P_0;
	}

	internal static Dictionary<string, string> smethod_4680()
	{
		return Class7.smethod_1().method_19(StringDecryptor.Decode_3272(), StringDecryptor.Decode_3273(), new Dictionary<string, string>());
	}

	public static IReadOnlyList<string> smethod_4681(string P_0)
	{
		Dictionary<string, string> dictionary_2 = smethod_4680();
		string value;
		return (from key in smethod_4683(dictionary_2)
			where dictionary_2.TryGetValue(key, out value) && smethod_4687(value, P_0)
			select key).ToList();
	}

	public static IReadOnlyList<string> smethod_4682()
	{
		return smethod_4683(smethod_4680());
	}

	internal static List<string> smethod_4683(Dictionary<string, string> P_0)
	{
		List<string> list = array.Select(((string Id, string Name, string[] Domains) k) => k.Id).ToList();
		foreach (string item in P_0.Keys.OrderBy<string, string>((string result) => result, StringComparer.Ordinal))
		{
			if (item != StringDecryptor.Decode_514() && !list.Contains(item))
			{
				list.Add(item);
			}
		}
		list.Add(StringDecryptor.Decode_514());
		return list;
	}

	public static void smethod_4684(string P_0, string P_1, bool P_2)
	{
		Dictionary<string, string> dictionary = smethod_4680();
		string value;
		if (P_2)
		{
			dictionary[P_0] = P_1;
		}
		else if (dictionary.TryGetValue(P_0, out value) && smethod_4687(value, P_1))
		{
			dictionary.Remove(P_0);
		}
		smethod_4686(dictionary);
	}

	public static void smethod_4685(string P_0)
	{
		Dictionary<string, string> dictionary = smethod_4680();
		List<string> list = (from keyValuePair in dictionary
			where smethod_4687(keyValuePair.Value, P_0)
			select keyValuePair.Key).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (string item in list)
		{
			dictionary.Remove(item);
		}
		smethod_4686(dictionary);
	}

	internal static void smethod_4686(Dictionary<string, string> P_0)
	{
		Class7.smethod_1().method_20(StringDecryptor.Decode_3272(), StringDecryptor.Decode_3273(), P_0);
		lock (@object)
		{
			string_3 = null;
		}
		action?.Invoke();
	}

	internal static bool smethod_4687(string P_0, string P_1)
	{
		return string.Equals(P_0, P_1, StringComparison.OrdinalIgnoreCase);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4688(Action? P_0)
	{
		Action action = Class1008.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Class1008.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4689(Action? P_0)
	{
		Action action = Class1008.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Class1008.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4690(Action? P_0)
	{
		Action action = action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4691(Action? P_0)
	{
		Action action = action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4692(Action<string, string>? value)
	{
		Action<string, string> action = action_2;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4693(Action<string, string>? value)
	{
		Action<string, string> action = action_2;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2, value2, action2);
		}
		while ((object)action != action2);
	}

	public static void smethod_4694()
	{
		if (!@bool)
		{
			@bool = true;
			Class1007.smethod_4670(smethod_4695);
			if (Class1007.smethod_4672().Length > 0)
			{
				smethod_4695(Class1007.smethod_4672());
			}
		}
	}

	internal static void smethod_4695(string P_0)
	{
		string text = null;
		bool flag = true;
		Dictionary<string, string> dictionary = smethod_4680();
		long tickCount = Environment.TickCount64;
		string text2;
		lock (@object)
		{
			text2 = string_2;
			if (string.IsNullOrWhiteSpace(P_0))
			{
				if (string_2 != null)
				{
					long_0 = tickCount;
				}
			}
			else
			{
				text = smethod_4675(P_0);
				string? obj = smethod_4677(dictionary, text) ?? text;
				flag = obj == string_3 && (string_2 != null || tickCount - long_0 < 120000);
				string_3 = obj;
			}
			string_2 = default!;
		}
		if (text != text2)
		{
			action_0?.Invoke();
		}
		if (!(text == null || flag) && dictionary.TryGetValue(smethod_4677(dictionary, text) ?? StringDecryptor.Decode_514(), out var value))
		{
			action_2?.Invoke(text, value);
		}
	}
}
