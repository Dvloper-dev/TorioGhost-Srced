using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns0;

internal static class Class278
{
	internal static float @float = 3f;

	[SpecialName]
	public static float smethod_1504()
	{
		return @float;
	}

	public static bool smethod_1505(bool P_0, float P_1 = 3f)
	{
		@float = Math.Clamp(P_1, 1f, 7f);
		if (P_0)
		{
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_979(), $"{Math.Round(@float, 1)}");
			return ClientCore.smethod_883(true, @float);
		}
		return ClientCore.smethod_883(false, @float);
	}

	internal static void smethod_1506()
	{
		smethod_1505(NotificationState.smethod_4609(StringDecryptor.Decode_980()));
	}
}
