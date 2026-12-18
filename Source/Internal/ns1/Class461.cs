using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class461
{
	[CompilerGenerated]
	internal static class Class462
	{
		public static Action action;

		public static Action action_0;

		public static Action action_1;
	}

	internal static string @string;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static bool bool_4;

	internal static bool bool_5;

	internal static bool bool_6;

	[SpecialName]
	public static bool smethod_2167()
	{
		if (bool_4)
		{
			return bool_1;
		}
		return false;
	}

	static Class461()
	{
		@string = StringDecryptor.Decode_554();
		smethod_2168();
	}

	internal static void smethod_2168()
	{
		if (!bool_6)
		{
			DisposableResource.sproperty_14.method_2285(smethod_2169);
			bool_6 = true;
		}
	}

	internal static void smethod_2169()
	{
		if (bool_0 || bool_1 || bool_2)
		{
			bool_0 = false;
			bool_1 = false;
			bool_2 = false;
			Class89.smethod_107().method_287(false);
			Class89.smethod_107().method_282(false);
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_0());
		}
	}

	public static void smethod_2170(string P_0)
	{
		smethod_2168();
		@string = P_0 ?? StringDecryptor.Decode_554();
		if (bool_3 || bool_4 || bool_5)
		{
			smethod_2175();
		}
	}

	public static void smethod_2171(bool P_0, bool P_1, bool P_2)
	{
		if (bool_4 != P_0 || bool_3 != P_1 || bool_5 != P_2)
		{
			if (bool_0)
			{
				bool_0 = false;
				Class89.smethod_107().method_287(false);
			}
			if (bool_1 || bool_2)
			{
				bool_1 = false;
				bool_2 = false;
				Class89.smethod_107().method_282(false);
			}
		}
		bool_4 = P_0;
		bool_3 = P_1;
		bool_5 = P_2;
	}

	public static void smethod_2172()
	{
		@bool = bool_4 || bool_3 || bool_5;
		if (@bool)
		{
			Class89.smethod_107().method_278();
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1227(), true);
			if (bool_4)
			{
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), bool_1 ? StringDecryptor.Decode_1228() : StringDecryptor.Decode_0());
			}
			else if (bool_3)
			{
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), bool_0 ? StringDecryptor.Decode_1229() : StringDecryptor.Decode_0());
			}
			else if (bool_5)
			{
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), bool_2 ? StringDecryptor.Decode_1230() : StringDecryptor.Decode_0());
			}
		}
		else
		{
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1227(), false);
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_0());
		}
		if (bool_3 || bool_4 || bool_5)
		{
			smethod_2175();
		}
		else
		{
			smethod_2174();
		}
	}

	public static void smethod_2173()
	{
		smethod_2174();
	}

	internal static void smethod_2174()
	{
		bool_3 = false;
		bool_4 = false;
		bool_5 = false;
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1231());
		if (bool_0)
		{
			bool_0 = false;
			Class89.smethod_107().method_287(false);
		}
		if (bool_1 || bool_2)
		{
			bool_1 = false;
			bool_2 = false;
			Class89.smethod_107().method_282(false);
		}
		Class89.smethod_107().method_284(false);
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1227(), false);
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_0());
	}

	internal static void smethod_2175()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1231());
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1231(), @string, smethod_2176, null, bool_3 ? new Action(smethod_2177) : null));
	}

	internal static void smethod_2176()
	{
		if (!ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244())
		{
			if (bool_3)
			{
				bool_0 = true;
				Class946.smethod_4531(true);
				Class89.smethod_107().method_287(true);
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_1229());
				NotificationManager.ShowNotification(StringDecryptor.Decode_1232());
			}
			else if (bool_4)
			{
				bool_1 = !bool_1;
				Class946.smethod_4531(bool_1);
				Class89.smethod_107().method_287(false);
				Class89.smethod_107().method_282(bool_1);
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), bool_1 ? StringDecryptor.Decode_1228() : StringDecryptor.Decode_0());
				NotificationManager.ShowNotification(bool_1 ? StringDecryptor.Decode_1234() : StringDecryptor.Decode_1233(), 2.0);
			}
			else if (bool_5)
			{
				bool_2 = !bool_2;
				Class946.smethod_4531(bool_2);
				Class89.smethod_107().method_287(false);
				Class89.smethod_107().method_282(bool_2);
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), bool_2 ? StringDecryptor.Decode_1230() : StringDecryptor.Decode_0());
				NotificationManager.ShowNotification(bool_2 ? StringDecryptor.Decode_1236() : StringDecryptor.Decode_1235(), 2.0);
			}
		}
	}

	internal static void smethod_2177()
	{
		if (bool_3 && bool_0)
		{
			bool_0 = false;
			Class946.smethod_4531(false);
			Class89.smethod_107().method_287(false);
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_0());
			NotificationManager.ShowNotification(StringDecryptor.Decode_1237());
		}
	}

	public static void smethod_2178()
	{
		if (bool_3 && bool_0)
		{
			bool_0 = false;
			Class946.smethod_4531(false);
			Class89.smethod_107().method_287(false);
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_0());
			NotificationManager.ShowNotification(StringDecryptor.Decode_1238());
		}
	}

	internal static void smethod_2179()
	{
		if (NotificationState.smethod_4605() == null)
		{
			return;
		}
		try
		{
			Class463 @class = Class463.smethod_2180();
			bool flag = NotificationState.smethod_4609(StringDecryptor.Decode_96());
			int property_ = @class.property_200;
			ConcurrentQueue.smethod_4625().method_2472(StringDecryptor.Decode_1227(), flag && property_ != 1);
			bool num = flag && property_ == 0;
			bool flag2 = flag && property_ == 1;
			bool flag3 = flag && property_ == 2;
			Class88 class2 = Class89.smethod_107().method_276();
			class2.method_224(false);
			class2.method_226(property_);
			class2.method_228(@class.property_201);
			class2.method_256(flag2);
			class2.method_230(@class.property_202);
			class2.method_232(@class.property_203);
			class2.method_234(@class.property_204);
			class2.method_260(@class.property_208);
			Class89.smethod_107().method_281(class2);
			smethod_2171(num, flag2, flag3);
			smethod_2170(NotificationState.smethod_4610(StringDecryptor.Decode_1239()));
			Class537.smethod_2395(@class.property_206);
			Class537.smethod_2397(flag && @class.property_205);
			if (flag)
			{
				smethod_2172();
			}
			else
			{
				smethod_2173();
			}
		}
		catch (Exception)
		{
		}
	}
}
