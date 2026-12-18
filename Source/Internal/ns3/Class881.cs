using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;

namespace ns3;

public static class Class881
{
	public enum Enum45
	{
		enum45,
		enum45_0,
		enum45_1
	}

	[CompilerGenerated]
	internal static class Class882
	{
		public static Func<string, bool> func_2;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class883
	{
		public static readonly Class883 class883 = new Class883();

		public static Func<string, bool> func_2;

		public static Func<string, bool> func_2_0;

		public static Func<string, bool> func_2_1;

		public static Func<string, bool> func_2_2;

		public static Func<string, bool> func_2_3;

		public static Func<string, bool> func_2_4;

		internal bool method_2157(string P_0)
		{
			return smethod_4134(P_0, StringDecryptor.Decode_730());
		}

		internal bool method_2158(string P_0)
		{
			return smethod_4134(P_0, StringDecryptor.Decode_570());
		}

		internal bool method_2159(string P_0)
		{
			return smethod_4134(P_0, StringDecryptor.Decode_733());
		}

		internal bool method_2160(string P_0)
		{
			return smethod_4134(P_0, StringDecryptor.Decode_764());
		}

		internal bool method_2161(string P_0)
		{
			if (!P_0.Equals(StringDecryptor.Decode_723(), StringComparison.OrdinalIgnoreCase))
			{
				return P_0.EndsWith(StringDecryptor.Decode_3833(), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}

		internal bool method_2162(string P_0)
		{
			return smethod_4134(P_0, StringDecryptor.Decode_573());
		}
	}

	internal const long @long = 150L;

	internal const long long_0 = 3000L;

	internal static readonly object @object = new object();

	internal static Struct77[]? array;

	internal static long long_1;

	internal static long long_2;

	internal const long long_3 = 1000L;

	internal static readonly Dictionary<string, long> dictionary_2 = new Dictionary<string, long>();

	public const int @int = 39;

	public const int int_0 = 40;

	internal static readonly string[] array_0 = new string[28]
	{
		StringDecryptor.Decode_573(),
		StringDecryptor.Decode_574(),
		StringDecryptor.Decode_575(),
		StringDecryptor.Decode_576(),
		StringDecryptor.Decode_578(),
		StringDecryptor.Decode_723(),
		StringDecryptor.Decode_722(),
		StringDecryptor.Decode_719(),
		StringDecryptor.Decode_721(),
		StringDecryptor.Decode_450(),
		StringDecryptor.Decode_454(),
		StringDecryptor.Decode_456(),
		StringDecryptor.Decode_457(),
		StringDecryptor.Decode_455(),
		StringDecryptor.Decode_519(),
		StringDecryptor.Decode_515(),
		StringDecryptor.Decode_1205(),
		StringDecryptor.Decode_244(),
		StringDecryptor.Decode_1226(),
		StringDecryptor.Decode_2969(),
		StringDecryptor.Decode_2970(),
		StringDecryptor.Decode_729(),
		StringDecryptor.Decode_2971(),
		StringDecryptor.Decode_2972(),
		StringDecryptor.Decode_2973(),
		StringDecryptor.Decode_1170(),
		StringDecryptor.Decode_2974(),
		StringDecryptor.Decode_844()
	};

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		StringDecryptor.Decode_588(),
		StringDecryptor.Decode_644(),
		StringDecryptor.Decode_646(),
		StringDecryptor.Decode_647(),
		StringDecryptor.Decode_1547(),
		StringDecryptor.Decode_683(),
		StringDecryptor.Decode_648(),
		StringDecryptor.Decode_649(),
		StringDecryptor.Decode_669(),
		StringDecryptor.Decode_668(),
		StringDecryptor.Decode_2975(),
		StringDecryptor.Decode_1193(),
		StringDecryptor.Decode_1171(),
		StringDecryptor.Decode_1957(),
		StringDecryptor.Decode_673(),
		StringDecryptor.Decode_656(),
		StringDecryptor.Decode_677(),
		StringDecryptor.Decode_667(),
		StringDecryptor.Decode_2976(),
		StringDecryptor.Decode_2977()
	};

	internal static readonly string[] array_1 = new string[32]
	{
		StringDecryptor.Decode_2975(),
		StringDecryptor.Decode_668(),
		StringDecryptor.Decode_669(),
		StringDecryptor.Decode_673(),
		StringDecryptor.Decode_667(),
		StringDecryptor.Decode_677(),
		StringDecryptor.Decode_598(),
		StringDecryptor.Decode_1552(),
		StringDecryptor.Decode_2978(),
		StringDecryptor.Decode_1547(),
		StringDecryptor.Decode_593(),
		StringDecryptor.Decode_671(),
		StringDecryptor.Decode_672(),
		StringDecryptor.Decode_2979(),
		StringDecryptor.Decode_674(),
		StringDecryptor.Decode_675(),
		StringDecryptor.Decode_676(),
		StringDecryptor.Decode_690(),
		StringDecryptor.Decode_689(),
		StringDecryptor.Decode_678(),
		StringDecryptor.Decode_686(),
		StringDecryptor.Decode_688(),
		StringDecryptor.Decode_679(),
		StringDecryptor.Decode_660(),
		StringDecryptor.Decode_691(),
		StringDecryptor.Decode_685(),
		StringDecryptor.Decode_1171(),
		StringDecryptor.Decode_664(),
		StringDecryptor.Decode_605(),
		StringDecryptor.Decode_2980(),
		StringDecryptor.Decode_662(),
		StringDecryptor.Decode_2981()
	};

	public static Struct77[]? smethod_4121()
	{
		long tickCount = Environment.TickCount64;
		lock (@object)
		{
			if (Class881.array == null || tickCount - long_1 >= 150)
			{
				Struct77[] array = ClientCore.smethod_602();
				if (array != null)
				{
					Class881.array = array;
					long_2 = tickCount;
				}
				else if (tickCount - long_2 > 1000)
				{
					Class881.array = null;
				}
				long_1 = tickCount;
			}
			return Class881.array;
		}
	}

	public static int smethod_4122(Func<string, bool> P_0)
	{
		return smethod_4123(P_0, 0, 8);
	}

	public static int smethod_4123(Func<string, bool> P_0, int P_1, int P_2)
	{
		Struct77[] array = smethod_4121();
		if (array == null)
		{
			return -1;
		}
		for (int i = Math.Max(0, P_1); i <= P_2 && i < array.Length; i++)
		{
			if (!array[i].method_817() && P_0(array[i].method_805()))
			{
				return i;
			}
		}
		return -1;
	}

	public static int smethod_4124()
	{
		return smethod_4122((string P_0) => smethod_4134(P_0, StringDecryptor.Decode_730()));
	}

	public static int smethod_4125()
	{
		return smethod_4122((string P_0) => smethod_4134(P_0, StringDecryptor.Decode_570()));
	}

	public static int smethod_4126()
	{
		return smethod_4122((string P_0) => smethod_4134(P_0, StringDecryptor.Decode_733()));
	}

	public static int smethod_4127()
	{
		return smethod_4122((string P_0) => smethod_4134(P_0, StringDecryptor.Decode_764()));
	}

	public static int smethod_4128()
	{
		return smethod_4122((string P_0) => P_0.Equals(StringDecryptor.Decode_723(), StringComparison.OrdinalIgnoreCase) || P_0.EndsWith(StringDecryptor.Decode_3833(), StringComparison.OrdinalIgnoreCase));
	}

	public static int smethod_4129(Enum45 P_0)
	{
		Struct77[] array = smethod_4121();
		if (array == null)
		{
			return -1;
		}
		for (int i = 0; i < 9 && i < array.Length; i++)
		{
			Struct77 @struct = array[i];
			if (!@struct.method_817() && smethod_4134(@struct.method_805(), StringDecryptor.Decode_721()) && (P_0 == Enum45.enum45 || (P_0 == Enum45.enum45_0 && @struct.method_819(39)) || (P_0 == Enum45.enum45_1 && @struct.method_819(40))))
			{
				return i;
			}
		}
		return -1;
	}

	public static int smethod_4130()
	{
		return smethod_4122((string P_0) => smethod_4134(P_0, StringDecryptor.Decode_573()));
	}

	public static int smethod_4131()
	{
		return smethod_4122(smethod_4132);
	}

	public static bool smethod_4132(string P_0)
	{
		string text = P_0.ToLowerInvariant();
		int num = text.IndexOf(':');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		string[] array = array_0;
		foreach (string value in array)
		{
			if (text.Contains(value))
			{
				return false;
			}
		}
		if (hashSet_1.Contains(text))
		{
			return true;
		}
		array = array_1;
		foreach (string value2 in array)
		{
			if (text.Contains(value2))
			{
				return true;
			}
		}
		return false;
	}

	public static void smethod_4133(string P_0, string P_1)
	{
		string key = P_0 + StringDecryptor.Decode_488() + P_1;
		long tickCount = Environment.TickCount64;
		lock (dictionary_2)
		{
			if (dictionary_2.TryGetValue(key, out var value) && tickCount - value < 3000)
			{
				return;
			}
			dictionary_2[key] = tickCount;
		}
		string text = (ClientCore.smethod_593() ? (StringDecryptor.Decode_2967() + P_1 + StringDecryptor.Decode_2968()) : StringDecryptor.Decode_2966());
		NotificationManager.ShowNotification(P_0 + StringDecryptor.Decode_1054() + text, 1.5);
	}

	internal static bool smethod_4134(string P_0, string P_1)
	{
		return P_0.Contains(P_1, StringComparison.OrdinalIgnoreCase);
	}
}
