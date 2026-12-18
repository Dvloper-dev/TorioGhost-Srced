using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns1;
using ns3;
using ns4;
using ns7;

namespace ns0;

internal static class Class228
{
	[CompilerGenerated]
	internal static class Class229
	{
		public static Action<Struct389> action_1;

		public static Action action;

		public static Action action_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class230
	{
		public static readonly Class230 class230 = new Class230();

		public static Action<Task> action_1;

		internal void method_960(Task P_0)
		{
			Class89.smethod_107().method_286(false);
		}
	}

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static string @string = StringDecryptor.Decode_713();

	public static void smethod_1316(string P_0)
	{
		@string = P_0 ?? StringDecryptor.Decode_713();
		if (@bool)
		{
			smethod_1321();
		}
	}

	public static void smethod_1317(bool P_0)
	{
		Class539.smethod_2412(P_0);
	}

	public static void smethod_1318()
	{
		Class88 @class = Class89.smethod_107().method_276();
		@bool = true;
		bool_0 = @class.method_251();
		@class.method_240(true);
		Class89.smethod_107().method_281(@class);
		Class89.smethod_107().method_278();
		if (!bool_1)
		{
			Class902.sproperty_13.method_2260(smethod_1325);
			bool_1 = true;
		}
		smethod_1321();
	}

	public static void smethod_1319()
	{
		@bool = false;
		bool_0 = false;
		bool_2 = false;
		Class539.smethod_2415();
		if (bool_1)
		{
			Class902.sproperty_13.method_2261(smethod_1325);
			bool_1 = false;
		}
		smethod_1320();
		Class89.smethod_107().method_286(false);
		Class89.smethod_107().method_290(false);
		Class88 @class = Class89.smethod_107().method_276();
		@class.method_240(false);
		Class89.smethod_107().method_281(@class);
	}

	internal static void smethod_1320()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_714());
		if (bool_2)
		{
			bool_2 = false;
			Class539.smethod_2415();
			Class89.smethod_107().method_290(false);
		}
	}

	internal static void smethod_1321()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_714());
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_714(), @string, smethod_1322, null, smethod_1323));
	}

	internal static void smethod_1322()
	{
		if (!ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244())
		{
			bool_2 = true;
			Class946.smethod_4531(true);
			ClientCore.smethod_906();
			Class89.smethod_107().method_290(true);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_715(), true);
			NotificationManager.ShowNotification(StringDecryptor.Decode_716());
			Class539.smethod_2414();
		}
	}

	internal static void smethod_1323()
	{
		if (bool_2)
		{
			bool_2 = false;
			Class946.smethod_4531(false);
			Class89.smethod_107().method_290(false);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_715(), false);
			NotificationManager.ShowNotification(StringDecryptor.Decode_717());
			Class539.smethod_2415();
		}
	}

	public static void smethod_1324()
	{
		if (bool_2)
		{
			bool_2 = false;
			Class946.smethod_4531(false);
			Class89.smethod_107().method_290(false);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_715(), false);
			NotificationManager.ShowNotification(StringDecryptor.Decode_717());
			Class539.smethod_2415();
		}
	}

	internal static void smethod_1325(Struct389 P_0)
	{
		if (@bool && bool_0)
		{
			Class89.smethod_107().method_286(true);
			Task.Delay(500).ContinueWith(delegate
			{
				Class89.smethod_107().method_286(false);
			});
		}
	}

	internal static void smethod_1326()
	{
		if (NotificationState.smethod_4605() != null)
		{
			bool flag = NotificationState.smethod_4609(StringDecryptor.Decode_50());
			Class231 @class = Class231.smethod_1327();
			Class88 class2 = Class89.smethod_107().method_276();
			class2.method_240(flag);
			class2.method_244(@class.property_47);
			Class89.smethod_107().method_281(class2);
			smethod_1316(NotificationState.smethod_4610(StringDecryptor.Decode_50()));
			smethod_1317(@class.property_48);
			if (flag)
			{
				smethod_1318();
			}
			else
			{
				smethod_1319();
			}
		}
	}
}
