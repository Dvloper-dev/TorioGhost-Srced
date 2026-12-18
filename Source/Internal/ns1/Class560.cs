using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns20;
using ns3;
using ns4;

namespace ns1;

internal static class Class560
{
	[CompilerGenerated]
	internal static class Class561
	{
		public static Action action;

		public static Action action_0;

		public static Action action_1;
	}

	internal static bool @bool;

	internal static string @string = StringDecryptor.Decode_55();

	internal static volatile bool bool_0;

	internal static byte @byte = 0;

	internal static readonly object @object = new object();

	[SpecialName]
	public static bool smethod_2504()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_2505()
	{
		return bool_0;
	}

	public static void smethod_2506(string P_0)
	{
		@string = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_55() : P_0);
		if (@bool)
		{
			smethod_2511();
		}
	}

	public static void smethod_2507()
	{
		if (!@bool)
		{
			@bool = true;
			BehindYou.smethod_2503().method_2370();
			smethod_2511();
		}
	}

	public static void smethod_2508()
	{
		if (@bool)
		{
			@bool = false;
			BehindYou.smethod_2503().method_2371();
			smethod_2512();
			if (bool_0)
			{
				bool_0 = false;
				smethod_2517();
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1347(), false);
		}
	}

	internal static void smethod_2509(bool P_0)
	{
		@bool = P_0;
		if (P_0)
		{
			smethod_2511();
			return;
		}
		smethod_2512();
		if (bool_0)
		{
			bool_0 = false;
			smethod_2517();
		}
	}

	internal static void smethod_2510()
	{
		if (!string.IsNullOrWhiteSpace(@string) && !@string.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1347(), @string, smethod_2513, smethod_2514, smethod_2516));
		}
	}

	internal static void smethod_2511()
	{
		smethod_2512();
		smethod_2510();
	}

	internal static void smethod_2512()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1347());
	}

	internal static void smethod_2513()
	{
		if (!@bool || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		lock (@object)
		{
			if (!bool_0)
			{
				int num = ClientCore.smethod_823();
				@byte = (byte)((num >= 0 && num <= 2) ? ((uint)num) : 0u);
				bool_0 = true;
			}
			Class946.smethod_4531(true);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1347(), true);
			ClientCore.smethod_826(StringDecryptor.Decode_1348(), 2);
			ClientCore.smethod_825(2);
		}
	}

	internal static void smethod_2514()
	{
		if (@bool && bool_0 && (GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210()))
		{
			smethod_2516();
		}
	}

	public static void smethod_2515()
	{
		smethod_2516();
	}

	internal static void smethod_2516()
	{
		if (!bool_0)
		{
			return;
		}
		lock (@object)
		{
			bool_0 = false;
			Class946.smethod_4531(false);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1347(), false);
			smethod_2517();
		}
	}

	internal static void smethod_2517()
	{
		ClientCore.smethod_827(StringDecryptor.Decode_1348());
		if (!ClientCore.smethod_828())
		{
			ClientCore.smethod_825(@byte);
		}
	}

	internal static void smethod_2518()
	{
		smethod_2506(NotificationState.smethod_4610(StringDecryptor.Decode_1348()));
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1348()))
		{
			smethod_2507();
		}
		else
		{
			smethod_2508();
		}
	}
}
