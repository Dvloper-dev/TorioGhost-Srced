using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;

namespace ns0;

internal static class Class307
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class308
	{
		public static readonly Class308 class308 = new Class308();

		public static Action action;

		internal void method_1083()
		{
			if (!UtilityHelper.smethod_3984() && !ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244())
			{
				bool flag = !@bool;
				Class946.smethod_4531(flag);
				NotificationManager.ShowNotification(flag ? StringDecryptor.Decode_3481() : StringDecryptor.Decode_3480());
				action_1?.Invoke(flag);
			}
		}
	}

	internal static string @string = StringDecryptor.Decode_55();

	internal static bool @bool = false;

	public static Action<bool>? action_1;

	public static void smethod_1589(string P_0)
	{
		@string = P_0 ?? StringDecryptor.Decode_55();
		smethod_1590();
	}

	internal static void smethod_1590()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1005());
		if (string.IsNullOrWhiteSpace(@string) || @string.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1005(), @string, delegate
		{
			if (!UtilityHelper.smethod_3984() && !ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244())
			{
				bool flag = !@bool;
				Class946.smethod_4531(flag);
				NotificationManager.ShowNotification(flag ? StringDecryptor.Decode_3481() : StringDecryptor.Decode_3480());
				action_1?.Invoke(flag);
			}
		}));
	}

	public static bool smethod_1591(bool P_0)
	{
		@bool = P_0;
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1006(), P_0);
		return ClientCore.smethod_230(P_0);
	}

	public static void smethod_1592(bool P_0)
	{
		smethod_1591(P_0);
	}

	[SpecialName]
	public static bool smethod_1593()
	{
		return @bool;
	}

	internal static void smethod_1594()
	{
		smethod_1589(NotificationState.smethod_4610(StringDecryptor.Decode_1007()));
		smethod_1591(NotificationState.smethod_4609(StringDecryptor.Decode_1007()));
	}
}
