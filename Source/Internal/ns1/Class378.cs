using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;

namespace ns1;

internal static class Class378
{
	[CompilerGenerated]
	internal static class Class379
	{
		public static Action<bool> action_1;

		public static Action<bool> action_1_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class380
	{
		public static readonly Class380 class380 = new Class380();

		public static Func<Task?> func_1;

		internal Task? method_1178()
		{
			return smethod_1853(cancellationTokenSource.Token);
		}
	}

	internal static string @string = StringDecryptor.Decode_1148();

	internal static string CardId = StringDecryptor.Decode_1146();

	internal static bool @bool;

	internal static bool bool_0;

	internal static Task? task;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static readonly object @object = new object();

	public static void smethod_1846(string P_0)
	{
		lock (@object)
		{
			if (bool_0 && !string.Equals(@string, P_0, StringComparison.OrdinalIgnoreCase))
			{
				smethod_1855();
			}
			@string = P_0;
		}
	}

	public static void smethod_1847(string P_0)
	{
		lock (@object)
		{
			if (bool_0 && !string.Equals(CardId, P_0, StringComparison.OrdinalIgnoreCase))
			{
				smethod_1855();
			}
			CardId = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_1146() : P_0);
		}
	}

	public static void smethod_1848()
	{
		lock (@object)
		{
			if (!@bool)
			{
				@bool = true;
				ThreadWorker.sproperty_11.method_2219();
				WindowManager.sproperty_12.method_2240(smethod_1851);
				ThreadWorker.sproperty_11.method_2214(smethod_1852);
				cancellationTokenSource = new CancellationTokenSource();
				task = Task.Run(() => smethod_1853(cancellationTokenSource.Token));
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1147(), true);
			}
		}
	}

	public static void smethod_1849()
	{
		lock (@object)
		{
			if (@bool)
			{
				@bool = false;
				WindowManager.sproperty_12.method_2241(smethod_1851);
				ThreadWorker.sproperty_11.method_2215(smethod_1852);
				cancellationTokenSource?.Cancel();
				task = null;
				cancellationTokenSource = null;
				smethod_1855();
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1147(), false);
			}
		}
	}

	public static void smethod_1850()
	{
		smethod_1849();
	}

	internal static void smethod_1851(bool P_0)
	{
		if (!P_0)
		{
			lock (@object)
			{
				smethod_1855();
			}
		}
	}

	internal static void smethod_1852(bool P_0)
	{
		if (P_0 && ThreadWorker.sproperty_11.method_2211())
		{
			lock (@object)
			{
				smethod_1855();
			}
		}
	}

	internal static async Task smethod_1853(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			bool flag = WindowManager.sproperty_12.method_2244();
			bool flag2 = ThreadWorker.sproperty_11.method_2211();
			bool num = DisposableResource.sproperty_14.method_2281() == 1;
			bool flag3 = Class879.smethod_4117(CardId) || Class845.smethod_3966();
			bool flag4 = num && flag && !flag2 && flag3;
			lock (@object)
			{
				if (!@bool || P_0.IsCancellationRequested)
				{
					break;
				}
				if (flag4)
				{
					smethod_1854();
				}
				else if (bool_0)
				{
					smethod_1856();
				}
			}
			try
			{
				await Task.Delay(25, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (TaskCanceledException)
			{
				break;
			}
		}
	}

	internal static void smethod_1854()
	{
		short num = UtilityHelper.smethod_4012(@string);
		if (num != 0 && !bool_0)
		{
			MemoryPool.smethod_4017(num, true);
			bool_0 = true;
		}
	}

	internal static void smethod_1855()
	{
		if (bool_0)
		{
			smethod_1856();
		}
	}

	internal static void smethod_1856()
	{
		short num = UtilityHelper.smethod_4012(@string);
		if (num != 0)
		{
			MemoryPool.smethod_4017(num, false);
			switch (num)
			{
			case 17:
			case 162:
			case 163:
				MemoryPool.smethod_4017(17, false);
				MemoryPool.smethod_4017(162, false);
				break;
			case 16:
			case 160:
			case 161:
				MemoryPool.smethod_4017(16, false);
				MemoryPool.smethod_4017(160, false);
				break;
			}
		}
		bool_0 = false;
	}

	internal static void smethod_1857()
	{
		smethod_1846(NotificationState.smethod_4610(StringDecryptor.Decode_80()));
		smethod_1847(NotificationState.smethod_4610(StringDecryptor.Decode_79()));
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1055()))
		{
			smethod_1848();
		}
		else
		{
			smethod_1849();
		}
	}
}
