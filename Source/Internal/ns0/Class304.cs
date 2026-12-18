using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns19;
using ns4;
using ns7;

namespace ns0;

internal static class Class304
{
	public static bool smethod_1583(bool P_0, float P_1, bool P_2 = false, float P_3 = 1f, float P_4 = 1f, int P_5 = 500)
	{
		return AirAccel.smethod_1582().method_1077(P_0, P_1, P_2, P_3, P_4, P_5);
	}

	[SpecialName]
	public static bool smethod_1584()
	{
		return AirAccel.smethod_1582().method_1080();
	}

	public static float smethod_1585()
	{
		return AirAccel.smethod_1582().method_1081();
	}

	internal static void smethod_1586()
	{
		if (NotificationState.smethod_4605() != null)
		{
			Class305 @class = Class305.smethod_1587();
			smethod_1583(NotificationState.smethod_4609(StringDecryptor.Decode_109()), (float)@class.property_85, @class.property_84, (float)@class.property_86.method_2637(), (float)@class.property_86.method_2639());
		}
	}
}
