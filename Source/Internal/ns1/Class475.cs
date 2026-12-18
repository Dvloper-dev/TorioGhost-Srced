using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns10;
using ns4;

namespace ns1;

internal static class Class475
{
	internal static float @float = 1f;

	internal static bool @bool = false;

	[SpecialName]
	public static float smethod_2212()
	{
		return @float;
	}

	[SpecialName]
	public static bool smethod_2213()
	{
		return @bool;
	}

	public static bool smethod_2214(bool P_0, float P_1, bool P_2 = false)
	{
		@float = Math.Clamp(P_1, 1f, 3f);
		@bool = P_2;
		if (P_0)
		{
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1242(), $"{Math.Round(@float, 2)}");
		}
		return ClientCore.smethod_566(P_0, @float, @bool);
	}

	public static nint smethod_2215()
	{
		return ClientCore.smethod_568();
	}

	internal static void smethod_2216()
	{
		Class476 @class = Class476.smethod_2217();
		smethod_2214(NotificationState.smethod_4609(StringDecryptor.Decode_1243()), (float)@class.property_226, @class.property_227);
	}
}
