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
	private static class Class365
	{
		public static Action action;

		public static Action action_0;
	}

	private const string @string = "lagswitch";

	private static bool @bool;

	private static string string_0 = StringDecryptor.Decode_554();

	private static bool bool_0;

	private static float @float = 1f;

	private static bool bool_1;

	private static bool bool_2 = false;

	public static void smethod_1798(bool P_0, string P_1)
	{
		string_0 = P_1 ?? StringDecryptor.Decode_554();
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
		smethod_1798(false, string_0);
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

	private static void smethod_1802()
	{
		if (!bool_2)
		{
			Class848.smethod_3990(new Class847(StringDecryptor.Decode_1133(), string_0, smethod_1804, null, smethod_1805));
			bool_2 = true;
		}
	}

	private static void smethod_1803()
	{
		if (bool_2)
		{
			Class848.smethod_3993(StringDecryptor.Decode_1133());
			bool_2 = false;
		}
	}

	private static void smethod_1804()
	{
		if (@bool && !bool_0 && Class900.sproperty_12.method_2244() && Class905.sproperty_14.method_2281() == 1)
		{
			smethod_1806();
		}
	}

	private static void smethod_1805()
	{
		if (bool_0)
		{
			smethod_1807();
		}
	}

	private static void smethod_1806()
	{
		bool_1 = Class382.smethod_1862();
		@float = Class382.smethod_1864();
		if (Class382.smethod_1863())
		{
			Class382.smethod_1865();
		}
		bool_0 = Class103.smethod_1026(true, @float);
		if (bool_0)
		{
			Class988.smethod_4625().method_2471(StringDecryptor.Decode_1134(), true);
			Class946.smethod_4531(true);
			NotificationManager.ShowNotification(StringDecryptor.Decode_1135());
		}
	}

	private static void smethod_1807()
	{
		if (bool_0)
		{
			Class103.smethod_1026(false, @float);
			if (Class382.smethod_1863())
			{
				Class382.smethod_1866();
			}
			Class382.smethod_1867(bool_1 ? @float : 1f);
			bool_0 = false;
			Class988.smethod_4625().method_2471(StringDecryptor.Decode_1134(), false);
			Class946.smethod_4531(false);
			NotificationManager.ShowNotification(StringDecryptor.Decode_1136());
		}
	}

	public static void smethod_1808()
	{
		if (bool_0)
		{
			Class103.smethod_1028(1f);
			bool_0 = false;
		}
	}

	public static void smethod_1809()
	{
		smethod_1807();
	}

	internal static void smethod_1810()
	{
		smethod_1798(Class975.smethod_4609(StringDecryptor.Decode_1133()), Class975.smethod_4610(StringDecryptor.Decode_1133()));
	}
}
