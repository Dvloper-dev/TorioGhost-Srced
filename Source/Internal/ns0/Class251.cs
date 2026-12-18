using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns19;
using ns3;
using ns4;
using ns7;

namespace ns0;

internal static class Class251
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class252
	{
		public static readonly Class252 class252 = new Class252();

		public static Action action;

		internal void method_994()
		{
			if (!ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244() && @bool)
			{
				bool_0 = !bool_0;
				Class946.smethod_4531(bool_0);
				NotificationManager.ShowNotification(bool_0 ? StringDecryptor.Decode_3446() : StringDecryptor.Decode_3445());
				smethod_1387(bool_0);
			}
		}
	}

	internal static string @string = StringDecryptor.Decode_55();

	internal static bool @bool = false;

	internal static bool bool_0 = false;

	[SpecialName]
	internal static bool smethod_1383()
	{
		if (!string.IsNullOrWhiteSpace(@string))
		{
			return @string.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static void smethod_1384(string P_0)
	{
		@string = P_0 ?? StringDecryptor.Decode_55();
		smethod_1385();
		if (@bool && smethod_1383() && !bool_0)
		{
			bool_0 = true;
			smethod_1387(true);
		}
	}

	internal static void smethod_1385()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_837());
		if (smethod_1383())
		{
			return;
		}
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_837(), @string, delegate
		{
			if (!ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244() && @bool)
			{
				bool_0 = !bool_0;
				Class946.smethod_4531(bool_0);
				NotificationManager.ShowNotification(bool_0 ? StringDecryptor.Decode_3446() : StringDecryptor.Decode_3445());
				smethod_1387(bool_0);
			}
		}));
	}

	public static void smethod_1386(bool P_0)
	{
		bool flag = @bool;
		@bool = P_0;
		if (P_0)
		{
			bool_0 = smethod_1383() || (flag && bool_0);
			smethod_1387(bool_0);
		}
		else
		{
			bool_0 = false;
			smethod_1387(false);
		}
	}

	public static void smethod_1387(bool P_0)
	{
		if (P_0)
		{
			FakeLag.smethod_1382().method_990(true);
		}
		else
		{
			FakeLag.smethod_1382().method_991();
		}
	}

	public static void smethod_1388(bool P_0)
	{
		smethod_1386(P_0);
	}

	public static void smethod_1389()
	{
		smethod_1386(false);
	}

	public static void smethod_1390(bool P_0)
	{
		FakeLag.smethod_1382().method_989(P_0);
	}

	internal static void smethod_1391()
	{
		if (NotificationState.smethod_4605() != null)
		{
			Class253 @class = Class253.smethod_1392();
			Class88 class2 = Class89.smethod_107().method_276();
			class2.method_252(@class.property_56);
			class2.method_246(@class.property_53);
			class2.method_248(@class.property_54);
			class2.method_250((float)@class.property_55);
			Class89.smethod_107().method_281(class2);
			smethod_1390(@class.property_57);
			smethod_1384(NotificationState.smethod_4610(StringDecryptor.Decode_838()));
			if (NotificationState.smethod_4609(StringDecryptor.Decode_838()))
			{
				smethod_1388(true);
			}
			else
			{
				smethod_1389();
			}
		}
	}
}
