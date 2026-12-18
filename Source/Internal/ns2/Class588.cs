using System.Collections.Concurrent;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class588
{
	internal static readonly Dictionary<string, bool> dictionary_2 = new Dictionary<string, bool>
	{
		[StringDecryptor.Decode_1410()] = true,
		[StringDecryptor.Decode_1406()] = false,
		[StringDecryptor.Decode_1409()] = false,
		[StringDecryptor.Decode_1407()] = false,
		[StringDecryptor.Decode_1408()] = true
	};

	internal static readonly ConcurrentDictionary<string, bool> concurrentDictionary_2 = new ConcurrentDictionary<string, bool>();

	public static bool smethod_2689(string P_0)
	{
		bool value2;
		if (!concurrentDictionary_2.TryGetValue(P_0, out var value))
		{
			return dictionary_2.TryGetValue(P_0, out value2) && value2;
		}
		return value;
	}

	public static void smethod_2690(string P_0, bool P_1)
	{
		concurrentDictionary_2[P_0] = P_1;
	}

	public static IReadOnlyDictionary<string, bool> smethod_2691()
	{
		return new Dictionary<string, bool>(concurrentDictionary_2);
	}

	public static void smethod_2692()
	{
		concurrentDictionary_2.Clear();
	}
}
