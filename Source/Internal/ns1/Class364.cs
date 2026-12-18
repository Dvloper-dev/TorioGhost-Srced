using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;
using ns4;

namespace ns1;

internal static class Class364
{
	[CompilerGenerated]
	internal static class Class365
	{
		public static Action action;

		public static Action action_0;
	}

	internal const string @string = "lagswitch";

	internal static bool @bool;

	internal static string CardId = StringDecryptor.Decode_554();

	internal static bool bool_0;

	internal static float @float = 1f;

	internal static bool bool_1;

	internal static bool bool_2 = false;

	public static void smethod_1798(bool P_0, string P_1)
	{
		CardId = P_1 ?? StringDecryptor.Decode_554();
		@bool = P_0;
		if (!P_0)
		{
			if (bool_0)
			{
				smethod_1807();
			}
			smethod_1803();
		}
		else
		{
			smethod_1803();
			smethod_1802();
		}
	}

	public static void smethod_1799()
	{
		smethod_1798(false, CardId);
	}

	[SpecialName]
	public static bool smethod_1800()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_1801()
	{
		return bool_0;
	}

	internal static void smethod_1802()
	{
		if (!bool_2)
		{
			UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1133(), CardId, smethod_1804, null, smethod_1805));
			bool_2 = true;
		}
	}

	internal static void smethod_1803()
	{
		if (bool_2)
		{
			UtilityHelper.smethod_3993(StringDecryptor.Decode_1133());
			bool_2 = false;
		}
	}

	internal static void smethod_1804()
	{
		if (@bool && !bool_0 && WindowManager.sproperty_12.method_2244() && DisposableResource.sproperty_14.method_2281() == 1)
		{
			smethod_1806();
		}
	}

	internal static void smethod_1805()
	{
		if (bool_0)
		{
			smethod_1807();
		}
	}

	internal static void smethod_1806()
	{
		bool_1 = Class382.smethod_1862();
		@float = Class382.smethod_1864();
		if (Class382.smethod_1863())
		{
			Class382.smethod_1865();
		}
		bool_0 = ClientCore.smethod_1026(true, @float);
		if (bool_0)
		{
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1134(), true);
			Class946.smethod_4531(true);
			NotificationManager.ShowNotification(StringDecryptor.Decode_1135());
		}
	}

	internal static void smethod_1807()
	{
		if (bool_0)
		{
			ClientCore.smethod_1026(false, @float);
			if (Class382.smethod_1863())
			{
				Class382.smethod_1866();
			}
			Class382.smethod_1867(bool_1 ? @float : 1f);
			bool_0 = false;
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1134(), false);
			Class946.smethod_4531(false);
			NotificationManager.ShowNotification(StringDecryptor.Decode_1136());
		}
	}

	public static void smethod_1808()
	{
		if (bool_0)
		{
			ClientCore.smethod_1028(1f);
			bool_0 = false;
		}
	}

	public static void smethod_1809()
	{
		smethod_1807();
	}

	internal static void smethod_1810()
	{
		smethod_1798(NotificationState.smethod_4609(StringDecryptor.Decode_1133()), NotificationState.smethod_4610(StringDecryptor.Decode_1133()));
	}
}
