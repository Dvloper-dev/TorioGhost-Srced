using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns17;
using ns4;

namespace ns20;

internal sealed class Class477 : Class959
{
	[CompilerGenerated]
	private static readonly Class477 class477 = new Class477();

	[SpecialName]
	[CompilerGenerated]
	public static Class477 smethod_2218()
	{
		return class477;
	}

	private Class477()
		: base(StringDecryptor.Decode_2294())
	{
	}

	protected override void method_939()
	{
		if (!Class103.smethod_773(true))
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_3910());
		}
	}

	protected override void method_940()
	{
		Class103.smethod_773(false);
	}

	internal static void smethod_2219()
	{
		if (Class975.smethod_4605() != null)
		{
			bool flag = Class975.smethod_4609(StringDecryptor.Decode_2293());
			if (flag && smethod_2218().method_2364())
			{
				Class103.smethod_773(true);
			}
			else
			{
				smethod_2218().method_2373(flag);
			}
		}
	}
}
