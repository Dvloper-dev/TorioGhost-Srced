using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns14;
using ns4;

namespace ns3;

internal static class Class783
{
	public const double @double = 0.5;

	public const double double_0 = 2.0;

	[CompilerGenerated]
	internal static bool @bool;

	[CompilerGenerated]
	internal static double double_1 = 1.0;

	[CompilerGenerated]
	internal static double double_2 = 1.0;

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3709()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3710(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_3711()
	{
		return double_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3712(double P_0)
	{
		double_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_3713()
	{
		return double_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3714(double P_0)
	{
		double_2 = P_0;
	}

	public static void smethod_3715(bool P_0, double P_1, double P_2, bool P_3 = true)
	{
		smethod_3712(Math.Clamp(P_1, 0.5, 2.0));
		smethod_3714(Math.Clamp(P_2, 0.5, 2.0));
		smethod_3716(P_0, P_3);
	}

	public static void smethod_3716(bool P_0, bool P_1 = true)
	{
		smethod_3710(P_0);
		if (P_0 && P_1 && !ClientCore.smethod_485())
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_1961(), 2.0);
		}
		ClientCore.smethod_486(P_0 ? ((float)smethod_3711()) : 1f, P_0 ? ((float)smethod_3713()) : 1f);
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1962(), P_0);
		if (P_0)
		{
			ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
			string text = StringDecryptor.Decode_1962();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendFormatted(smethod_3711(), StringDecryptor.Decode_1963());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1964());
			defaultInterpolatedStringHandler.AppendFormatted(smethod_3713(), StringDecryptor.Decode_1963());
			@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	internal static void smethod_3717(bool P_0 = true)
	{
		Class784 @class = Class784.smethod_3718();
		smethod_3715(NotificationState.smethod_4609(StringDecryptor.Decode_1965()), @class.property_380, @class.property_381, P_0);
	}
}
