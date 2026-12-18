using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns10;
using ns20;
using ns4;

namespace ns1;

internal static class Class541
{
	[SpecialName]
	public static int smethod_2420()
	{
		return Ambience.smethod_2419().method_1428();
	}

	[SpecialName]
	public static float smethod_2421()
	{
		return Ambience.smethod_2419().method_1429();
	}

	public static bool smethod_2422(bool P_0)
	{
		return Ambience.smethod_2419().method_1430(P_0);
	}

	public static bool smethod_2423(float P_0)
	{
		return Ambience.smethod_2419().method_1433(P_0);
	}

	public static bool smethod_2424(int P_0)
	{
		return Ambience.smethod_2419().method_1434(P_0);
	}

	internal static void smethod_2425()
	{
		smethod_2422(NotificationState.smethod_4609(StringDecryptor.Decode_104()));
	}

	internal static void smethod_2426(string P_0)
	{
		Class542 @class = Class542.smethod_2427();
		if (P_0 == StringDecryptor.Decode_204() && @class.property_262 != Class542.smethod_2428(@class.property_261))
		{
			@class.method_2569(StringDecryptor.Decode_203(), Class542.smethod_2428(@class.property_261));
		}
		else
		{
			smethod_2425();
		}
	}
}
