using System;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace TorioClient.GUI;

internal static class OverlayViewLock
{
	internal const int IntervalMs = 20;

	internal static int _running;

	public static void Start()
	{
		if (Interlocked.Exchange(ref _running, 1) != 1)
		{
			Task.Run((Func<Task?>)LoopAsync);
		}
	}

	internal static async Task LoopAsync()
	{
		bool held = false;
		try
		{
			int num = ClientCore.smethod_823();
			if (num >= 0 && num <= 2)
			{
				ClientCore.smethod_826(StringDecryptor.Decode_3776(), (byte)num);
				held = true;
			}
			while (GuiOverlayManager.Instance.OverlayShown)
			{
				await Task.Delay(20).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (held)
			{
				ClientCore.smethod_827(StringDecryptor.Decode_3776());
			}
			Interlocked.Exchange(ref _running, 0);
		}
	}
}
