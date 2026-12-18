using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns4;

internal static class NotificationState
{
	[CompilerGenerated]
	internal static ResourceRegistry? class175;

	[CompilerGenerated]
	internal static string? @string;

	[SpecialName]
	[CompilerGenerated]
	public static ResourceRegistry? smethod_4605()
	{
		return class175;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4606(ResourceRegistry? P_0)
	{
		class175 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string? smethod_4607()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4608(string? P_0)
	{
		@string = P_0;
	}

	public static bool smethod_4609(string P_0)
	{
		return Class7.smethod_1().method_40(P_0);
	}

	public static string smethod_4610(string P_0)
	{
		return Class7.smethod_1().method_30(P_0, StringDecryptor.Decode_55());
	}
}
