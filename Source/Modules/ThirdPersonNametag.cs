using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns17;
using ns3;
using ns4;

namespace ns20;

internal sealed class ThirdPersonNametag : BaseModule
{
	[CompilerGenerated]
	internal sealed class Class826
	{
		public CancellationTokenSource cancellationTokenSource;

		internal Task? method_2040()
		{
			return smethod_3868(cancellationTokenSource.Token);
		}
	}

	internal const int @int = 30;

	[CompilerGenerated]
	internal static readonly ThirdPersonNametag class825 = new ThirdPersonNametag();

	internal CancellationTokenSource? cancellationTokenSource;

	internal static bool @bool = true;

	internal static long @long;

	[SpecialName]
	[CompilerGenerated]
	public static ThirdPersonNametag smethod_3866()
	{
		return class825;
	}

	internal ThirdPersonNametag()
		: base(StringDecryptor.Decode_2179())
	{
	}

	protected override void method_939()
	{
		if (!ClientCore.smethod_777())
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_3915());
			return;
		}
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		this.cancellationTokenSource = cancellationTokenSource;
		Task.Run(() => smethod_3868(cancellationTokenSource.Token));
	}

	protected override void method_940()
	{
		cancellationTokenSource?.Cancel();
		cancellationTokenSource = null;
		ClientCore.smethod_780(ClientCore.Enum5.enum5);
	}

	internal static bool smethod_3867()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - @long < 1000)
		{
			return @bool;
		}
		@long = tickCount;
		string value;
		return @bool = !Class887.smethod_4177().TryGetValue(StringDecryptor.Decode_3916(), out value) || value != StringDecryptor.Decode_4();
	}

	internal static async Task smethod_3868(CancellationToken P_0)
	{
		try
		{
			while (!P_0.IsCancellationRequested)
			{
				int num = ClientCore.smethod_823();
				bool flag = (uint)(num - 1) <= 1u;
				ClientCore.smethod_780(flag ? (smethod_3867() ? ClientCore.Enum5.enum5_0 : ClientCore.Enum5.enum5_1) : ClientCore.Enum5.enum5);
				await Task.Delay(30, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			ClientCore.smethod_780(ClientCore.Enum5.enum5);
		}
	}

	internal static void smethod_3869()
	{
		if (NotificationState.smethod_4605() != null)
		{
			bool flag = NotificationState.smethod_4609(StringDecryptor.Decode_2178());
			if (flag && smethod_3866().method_2364() && smethod_3866().cancellationTokenSource == null)
			{
				smethod_3866().method_939();
			}
			else
			{
				smethod_3866().method_2373(flag);
			}
		}
	}
}
