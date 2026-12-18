using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns17;
using ns4;

namespace ns20;

internal sealed class NoUseDelay : BaseModule
{
	[CompilerGenerated]
	internal static readonly NoUseDelay class477 = new NoUseDelay();

	[SpecialName]
	[CompilerGenerated]
	public static NoUseDelay smethod_2218()
	{
		return class477;
	}

	internal NoUseDelay()
		: base(StringDecryptor.Decode_2294())
	{
	}

	protected override void method_939()
	{
		if (!ClientCore.smethod_773(true))
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_3910());
		}
	}

	protected override void method_940()
	{
		ClientCore.smethod_773(false);
	}

	internal static void smethod_2219()
	{
		if (NotificationState.smethod_4605() != null)
		{
			bool flag = NotificationState.smethod_4609(StringDecryptor.Decode_2293());
			if (flag && smethod_2218().method_2364())
			{
				ClientCore.smethod_773(true);
			}
			else
			{
				smethod_2218().method_2373(flag);
			}
		}
	}
}
