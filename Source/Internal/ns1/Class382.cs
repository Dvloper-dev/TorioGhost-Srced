using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;
using ns4;
using ns8;

namespace ns1;

internal static class Class382
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class383
	{
		public static readonly Class383 class383 = new Class383();

		public static Action<double> action_1;

		internal void method_1179(double P_0)
		{
			@float = (float)Math.Clamp(P_0, 0.10000000149011612, 3.0);
			ClientCore.smethod_1025(true, @float);
		}
	}

	internal static readonly Class943 class943 = new Class943();

	internal static bool @bool;

	internal static float @float = 1f;

	internal static float float_0 = 1f;

	internal static float float_1 = 1f;

	internal static int @int = 500;

	internal static bool bool_0;

	public static bool smethod_1859(bool P_0, float P_1, bool P_2 = false, float P_3 = 1f, float P_4 = 1f, int P_5 = 500)
	{
		@float = Math.Clamp(P_1, 0.1f, 3f);
		@bool = P_2;
		float_0 = Math.Clamp(P_3, 0.1f, 3f);
		float_1 = Math.Clamp(P_4, 0.1f, 3f);
		@int = Math.Max(100, P_5);
		if (Class364.smethod_1801())
		{
			Class364.smethod_1809();
		}
		if (P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (P_2 && float_0 < float_1)
			{
				ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
				string text = StringDecryptor.Decode_1149();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(float_0, 2));
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1150());
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(float_1, 2));
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
				@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
				smethod_1861();
				smethod_1860();
				return true;
			}
			ConcurrentQueue class2 = ConcurrentQueue.smethod_4625();
			string text2 = StringDecryptor.Decode_1149();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(@float, 2));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
			class2.method_2473(text2, defaultInterpolatedStringHandler.ToStringAndClear());
			smethod_1861();
			return ClientCore.smethod_1025(true, @float);
		}
		smethod_1861();
		bool num = ClientCore.smethod_1025(false, @float);
		if (!num || !ClientCore.smethod_1030())
		{
			Class364.smethod_1808();
		}
		return num;
	}

	internal static void smethod_1860()
	{
		if (@bool && !(float_0 >= float_1))
		{
			class943.method_2330(StringDecryptor.Decode_1149(), float_0, float_1, @int, delegate(double P_0)
			{
				@float = (float)Math.Clamp(P_0, 0.10000000149011612, 3.0);
				ClientCore.smethod_1025(true, @float);
			});
		}
	}

	internal static void smethod_1861()
	{
		class943.method_2333();
	}

	[SpecialName]
	public static bool smethod_1862()
	{
		return ClientCore.smethod_1030();
	}

	[SpecialName]
	public static bool smethod_1863()
	{
		return @bool;
	}

	public static float smethod_1864()
	{
		return @float;
	}

	public static void smethod_1865()
	{
		if (@bool)
		{
			bool_0 = true;
			class943.method_2333();
		}
	}

	public static void smethod_1866()
	{
		if (bool_0 && @bool && float_0 < float_1)
		{
			bool_0 = false;
			smethod_1860();
		}
	}

	public static void smethod_1867(float P_0)
	{
		@float = P_0;
		if (@bool && !bool_0)
		{
			smethod_1866();
		}
	}

	internal static void smethod_1868()
	{
		if (NotificationState.smethod_4605() != null)
		{
			Class384 @class = Class384.smethod_1869();
			smethod_1859(NotificationState.smethod_4609(StringDecryptor.Decode_1151()), (float)@class.property_112, @class.property_111, (float)@class.property_113.method_2637(), (float)@class.property_113.method_2639());
		}
	}
}
