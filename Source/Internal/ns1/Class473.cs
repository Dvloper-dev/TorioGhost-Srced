using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns4;

namespace ns1;

internal static class Class473
{
	internal static bool @bool;

	[SpecialName]
	public static bool smethod_2207()
	{
		return @bool;
	}

	public static bool smethod_2208(bool P_0)
	{
		@bool = P_0;
		return ClientCore.smethod_552(P_0);
	}

	public static void smethod_2209()
	{
		@bool = false;
		ClientCore.smethod_552(false);
	}

	internal static void smethod_2210()
	{
		smethod_2208(NotificationState.smethod_4609(StringDecryptor.Decode_1241()));
	}
}
