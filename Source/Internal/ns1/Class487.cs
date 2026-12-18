using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class487
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class488
	{
		public static readonly Class488 class488 = new Class488();

		public static Action<double> action_1;

		internal void method_1316(double P_0)
		{
			@float = (float)Math.Clamp(P_0, 3.0, 7.0);
			ClientCore.smethod_897(true, @float);
		}
	}

	internal static readonly Class943 class943 = new Class943();

	internal static bool @bool;

	internal static float @float = 3f;

	internal static float float_0 = 3f;

	internal static float float_1 = 3f;

	internal static int @int = 500;

	[SpecialName]
	public static float smethod_2245()
	{
		return @float;
	}

	[SpecialName]
	public static bool smethod_2246()
	{
		return @bool;
	}

	[SpecialName]
	public static float smethod_2247()
	{
		return float_0;
	}

	[SpecialName]
	public static float smethod_2248()
	{
		return float_1;
	}

	[SpecialName]
	public static int smethod_2249()
	{
		return @int;
	}

	public static bool smethod_2250(bool P_0, float P_1, bool P_2 = false, float P_3 = 3f, float P_4 = 3f, int P_5 = 500)
	{
		@float = Math.Clamp(P_1, 3f, 7f);
		@bool = P_2;
		float_0 = Math.Clamp(P_3, 3f, 7f);
		float_1 = Math.Clamp(P_4, 3f, 7f);
		@int = Math.Max(100, P_5);
		if (P_0)
		{
			if (P_2 && float_0 < float_1)
			{
				ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
				string text = StringDecryptor.Decode_1249();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(float_0, 1));
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1188());
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(float_1, 1));
				@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
				smethod_2252();
				smethod_2251();
				return true;
			}
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1249(), $"{Math.Round(@float, 1)}");
			smethod_2252();
			return ClientCore.smethod_897(true, @float);
		}
		smethod_2252();
		return ClientCore.smethod_897(false, @float);
	}

	internal static void smethod_2251()
	{
		if (@bool && !(float_0 >= float_1))
		{
			class943.method_2330(StringDecryptor.Decode_1249(), float_0, float_1, @int, delegate(double P_0)
			{
				@float = (float)Math.Clamp(P_0, 3.0, 7.0);
				ClientCore.smethod_897(true, @float);
			});
		}
	}

	internal static void smethod_2252()
	{
		class943.method_2333();
	}

	internal static void smethod_2253()
	{
		Class489 @class = Class489.smethod_2254();
		bool num = NotificationState.smethod_4609(StringDecryptor.Decode_232());
		smethod_2250(num, (float)@class.property_231, @class.property_230, (float)@class.property_232.method_2637(), (float)@class.property_232.method_2639());
		float num2 = (float)@class.property_233;
		Class485.smethod_2243(num, Class485.smethod_2242(num2), num2);
	}
}
