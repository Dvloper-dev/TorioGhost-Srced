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
	private static class Class379
	{
		public static Action<bool> action_1;

		public static Action<bool> action_1_0;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class380
	{
		public static readonly Class380 class380 = new Class380();

		public static Func<Task?> func_1;

		internal Task? method_1178()
		{
			return smethod_1853(cancellationTokenSource.Token);
		}
	}

	private static string @string = StringDecryptor.Decode_1148();

	private static string string_0 = StringDecryptor.Decode_1146();

	private static bool @bool;

	private static bool bool_0;

	private static Task? task;

	private static CancellationTokenSource? cancellationTokenSource;

	private static readonly object @object = new object();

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
			if (bool_0 && !string.Equals(string_0, P_0, StringComparison.OrdinalIgnoreCase))
			{
				smethod_1855();
			}
			string_0 = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_1146() : P_0);
		}
	}

	public static void smethod_1848()
	{
		lock (@object)
		{
			if (!@bool)
			{
				@bool = true;
				Class896.sproperty_11.method_2219();
				Class900.sproperty_12.method_2240(smethod_1851);
				Class896.sproperty_11.method_2214(smethod_1852);
				cancellationTokenSource = new CancellationTokenSource();
				task = Task.Run(() => smethod_1853(cancellationTokenSource.Token));
				Class988.smethod_4625().method_2471(StringDecryptor.Decode_1147(), true);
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
				Class900.sproperty_12.method_2241(smethod_1851);
				Class896.sproperty_11.method_2215(smethod_1852);
				cancellationTokenSource?.Cancel();
				task = null;
				cancellationTokenSource = null;
				smethod_1855();
				Class988.smethod_4625().method_2471(StringDecryptor.Decode_1147(), false);
			}
		}
	}

	public static void smethod_1850()
	{
		smethod_1849();
	}

	private static void smethod_1851(bool P_0)
	{
		if (!P_0)
		{
			lock (@object)
			{
				smethod_1855();
			}
		}
	}

	private static void smethod_1852(bool P_0)
	{
		if (P_0 && Class896.sproperty_11.method_2211())
		{
			lock (@object)
			{
				smethod_1855();
			}
		}
	}

	private static async Task smethod_1853(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			bool flag = Class900.sproperty_12.method_2244();
			bool flag2 = Class896.sproperty_11.method_2211();
			bool num = Class905.sproperty_14.method_2281() == 1;
			bool flag3 = Class879.smethod_4117(string_0) || Class845.smethod_3966();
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

	private static void smethod_1854()
	{
		short num = Class848.smethod_4012(@string);
		if (num != 0 && !bool_0)
		{
			Class856.smethod_4017(num, true);
			bool_0 = true;
		}
	}

	private static void smethod_1855()
	{
		if (bool_0)
		{
			smethod_1856();
		}
	}

	private static void smethod_1856()
	{
		short num = Class848.smethod_4012(@string);
		if (num != 0)
		{
			Class856.smethod_4017(num, false);
			switch (num)
			{
			case 17:
			case 162:
			case 163:
				Class856.smethod_4017(17, false);
				Class856.smethod_4017(162, false);
				break;
			case 16:
			case 160:
			case 161:
				Class856.smethod_4017(16, false);
				Class856.smethod_4017(160, false);
				break;
			}
		}
		bool_0 = false;
	}

	internal static void smethod_1857()
	{
		smethod_1846(Class975.smethod_4610(StringDecryptor.Decode_80()));
		smethod_1847(Class975.smethod_4610(StringDecryptor.Decode_79()));
		if (Class975.smethod_4609(StringDecryptor.Decode_1055()))
		{
			smethod_1848();
		}
		else
		{
			smethod_1849();
		}
	}
}
