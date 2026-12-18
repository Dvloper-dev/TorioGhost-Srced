using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class506
{
	[CompilerGenerated]
	internal static class Class507
	{
		public static Action<bool> action_1;

		public static Action<bool> action_1_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class508
	{
		public static readonly Class508 class508 = new Class508();

		public static Action<Task> action_1;

		internal void method_1333(Task P_0)
		{
			lock (@object)
			{
				if (cancellationTokenSource != null)
				{
					cancellationTokenSource.Dispose();
					cancellationTokenSource = null;
				}
			}
		}
	}

	internal static bool @bool;

	internal static bool bool_0;

	internal static string[] array = Array.Empty<string>();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static readonly object @object = new object();

	internal static double @double = 0.075;

	internal static double double_0 = 0.075;

	public static bool smethod_2301(bool P_0, double P_1, double P_2, bool P_3 = false, string[]? allowedItems = null)
	{
		@double = Math.Clamp(P_1, 0.01, 0.5);
		double_0 = Math.Clamp(P_2, 0.01, 0.5);
		bool_0 = P_3;
		array = allowedItems ?? Array.Empty<string>();
		if (P_0)
		{
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1258(), StringDecryptor.Decode_0());
			return smethod_2302();
		}
		smethod_2303();
		return true;
	}

	public static bool smethod_2302()
	{
		if (@bool)
		{
			return true;
		}
		ClientCore.smethod_998();
		Class891.smethod_4185().method_2189();
		ThreadWorker.sproperty_11.method_2219();
		Class891.smethod_4185().method_2187(smethod_2304);
		ThreadWorker.sproperty_11.method_2214(smethod_2307);
		@bool = true;
		return true;
	}

	public static void smethod_2303()
	{
		if (@bool)
		{
			Class891.smethod_4185().method_2188(smethod_2304);
			ThreadWorker.sproperty_11.method_2215(smethod_2307);
			smethod_2306();
			ClientCore.smethod_1001();
			Class891.smethod_4185().method_2190();
			@bool = false;
		}
	}

	internal static void smethod_2304(bool P_0)
	{
		if (!@bool || ThreadWorker.sproperty_11.method_2210() || GuiOverlayManager.Instance.OverlayShown)
		{
			smethod_2306();
			ClientCore.smethod_1001();
		}
		else if (bool_0 && !Class884.smethod_4135(true, array))
		{
			smethod_2306();
			ClientCore.smethod_1001();
		}
		else if (P_0)
		{
			if (Class964.smethod_4587())
			{
				smethod_2306();
				ClientCore.smethod_1001();
			}
			else
			{
				smethod_2305();
			}
		}
		else
		{
			smethod_2306();
		}
	}

	internal static void smethod_2305()
	{
		lock (@object)
		{
			smethod_2306();
			cancellationTokenSource = new CancellationTokenSource();
			ClientCore.smethod_999(@double + Random.Shared.NextDouble() * Math.Max(0.0, double_0 - @double), cancellationTokenSource.Token).ContinueWith(delegate
			{
				lock (@object)
				{
					if (cancellationTokenSource != null)
					{
						cancellationTokenSource.Dispose();
						cancellationTokenSource = null;
					}
				}
			});
		}
	}

	internal static void smethod_2306()
	{
		lock (@object)
		{
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				cancellationTokenSource.Dispose();
				cancellationTokenSource = null;
			}
		}
	}

	internal static void smethod_2307(bool P_0)
	{
		if (P_0)
		{
			smethod_2306();
			ClientCore.smethod_1001();
		}
	}

	internal static void smethod_2308()
	{
		Class509 @class = Class509.smethod_2309();
		smethod_2301(NotificationState.smethod_4609(StringDecryptor.Decode_221()), @class.property_247.method_2637(), @class.property_247.method_2639(), @class.property_248.method_2651(), @class.property_248.method_2655());
	}
}
