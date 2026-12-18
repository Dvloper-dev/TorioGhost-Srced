using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;
using ns4;

namespace ns2;

internal static class Class739
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class740
	{
		public static readonly Class740 class740 = new Class740();

		public static Action action;

		public static Func<Task?> func_1;

		internal void method_1925()
		{
			if (!GuiOverlayManager.Instance.OverlayShown && bool_0)
			{
				bool_1 = !bool_1;
				Class946.smethod_4531(bool_1);
				NotificationManager.ShowNotification(bool_1 ? StringDecryptor.Decode_3735() : StringDecryptor.Decode_3734());
				smethod_3553(bool_1);
			}
		}

		internal Task? method_1926()
		{
			return smethod_3556(cancellationTokenSource.Token);
		}
	}

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static string @string = StringDecryptor.Decode_55();

	internal static CancellationTokenSource? cancellationTokenSource;

	public static void smethod_3550(string P_0)
	{
		@string = P_0 ?? StringDecryptor.Decode_55();
		smethod_3551();
	}

	internal static void smethod_3551()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1884());
		if (string.IsNullOrWhiteSpace(@string) || @string.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1884(), @string, delegate
		{
			if (!GuiOverlayManager.Instance.OverlayShown && bool_0)
			{
				bool_1 = !bool_1;
				Class946.smethod_4531(bool_1);
				NotificationManager.ShowNotification(bool_1 ? StringDecryptor.Decode_3735() : StringDecryptor.Decode_3734());
				smethod_3553(bool_1);
			}
		}));
	}

	public static void smethod_3552(bool P_0)
	{
		bool_0 = P_0;
		bool_1 = P_0;
		smethod_3553(P_0);
	}

	public static void smethod_3553(bool P_0)
	{
		if (P_0)
		{
			smethod_3554();
		}
		else
		{
			smethod_3555();
		}
	}

	public static void smethod_3554()
	{
		if (!@bool)
		{
			@bool = true;
			ClientCore.smethod_524();
			ClientCore.smethod_525();
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1328(), true);
			cancellationTokenSource = new CancellationTokenSource();
			Task.Run(() => smethod_3556(cancellationTokenSource.Token));
		}
	}

	public static void smethod_3555()
	{
		if (@bool)
		{
			@bool = false;
			cancellationTokenSource?.Cancel();
			ClientCore.smethod_527();
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1328(), false);
		}
	}

	internal static async Task smethod_3556(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				if (WindowManager.sproperty_12.method_2244() && DisposableResource.sproperty_14.method_2281() == 1)
				{
					ClientCore.smethod_526();
				}
				await Task.Delay(100, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3736(), 116, StringDecryptor.Decode_3737());
			}
		}
	}

	internal static void smethod_3557()
	{
		smethod_3550(NotificationState.smethod_4610(StringDecryptor.Decode_117()));
		smethod_3552(NotificationState.smethod_4609(StringDecryptor.Decode_117()));
	}
}
