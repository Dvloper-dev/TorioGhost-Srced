using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns17;
using ns3;

namespace ns4;

internal static class Class968
{
	[CompilerGenerated]
	internal static class Class969
	{
		public static Action action;
	}

	internal const long @long = 60000L;

	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	internal static readonly Dictionary<string, long> dictionary_2 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	internal static void smethod_4599()
	{
		bool flag = NotificationState.smethod_4609(StringDecryptor.Decode_222()) && Class970.smethod_4601().property_443;
		lock (@object)
		{
			if (flag == @bool)
			{
				return;
			}
			@bool = default!;
			hashSet_1.Clear();
		}
		if (flag)
		{
			Class995.smethod_4630(smethod_4600);
			Class995.smethod_4633();
		}
		else
		{
			Class995.smethod_4631(smethod_4600);
			Class995.smethod_4634();
		}
	}

	internal static void smethod_4600()
	{
		List<string> list = new List<string>();
		long tickCount = Environment.TickCount64;
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (Class994 item in Class995.smethod_4629())
			{
				if (Class841.smethod_3928().method_2069(item.method_2483()))
				{
					hashSet.Add(item.method_2483());
				}
			}
			foreach (string item2 in hashSet)
			{
				if (!hashSet_1.Contains(item2) && (!dictionary_2.TryGetValue(item2, out var value) || tickCount - value >= 60000))
				{
					dictionary_2[item2] = tickCount;
					list.Add(item2);
				}
			}
			hashSet_1.Clear();
			hashSet_1.UnionWith(hashSet);
		}
		foreach (string item3 in list)
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_3216() + Class793.smethod_3748(item3) + StringDecryptor.Decode_3217());
		}
	}
}
