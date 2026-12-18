using System;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns2;
using ns3;

namespace ns1;

internal static class Class572
{
	public const int @int = 0;

	public const int int_0 = 1;

	public const int int_1 = 2;

	public const int int_2 = 3;

	public const int int_3 = 4;

	public const int int_4 = 5;

	internal static bool @bool;

	internal static int int_5 = 0;

	internal static double @double = 0.45;

	internal static bool bool_0 = true;

	internal static double double_0 = 1.5;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static bool bool_3;

	[SpecialName]
	public static bool smethod_2624()
	{
		return @bool;
	}

	public static void smethod_2625(int P_0, double P_1, bool P_2, double P_3, bool P_4, bool P_5, bool P_6)
	{
		bool_3 = P_6;
		int_5 = ((P_0 >= 1 && P_0 <= 5) ? P_0 : 0);
		@double = Math.Clamp(P_1, 0.0, 1.0);
		bool_0 = P_2;
		double_0 = Math.Clamp(P_3, 0.5, 5.0);
		bool_1 = P_4;
		bool_2 = P_5;
		Class573.smethod_2631(int_5 != 1);
		Class573.smethod_2633(bool_2);
	}

	public static void smethod_2626(bool P_0)
	{
		if (P_0 != @bool)
		{
			@bool = P_0;
			Class573.smethod_2629(P_0);
			HashHelper.smethod_2389(StringDecryptor.Decode_1288(), P_0);
		}
	}

	public static void smethod_2627(DirectRenderContext P_0)
	{
		if (@bool && !ThreadWorker.sproperty_11.method_2210())
		{
			System.Windows.Media.Color color = (bool_1 ? Class914.smethod_4221(0.0, 0.6) : Class720.smethod_3488());
			Color4 color2 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f);
			bool flag = int_5 == 0;
			int num = int_5 switch
			{
				3 => 1, 
				4 => 2, 
				5 => 3, 
				_ => 0, 
			};
			Color4 color3 = color2;
			float num2 = (float)Math.Max(1.0, double_0);
			float num3 = ((int_5 != 1) ? ((float)@double) : 0f);
			bool flag2 = !flag || bool_0 || @double < 0.01;
			int num4 = int_5;
			bool flag3 = ((num4 >= 3 || num4 == 2) ? true : false);
			Class573.smethod_2634(P_0, color3, num2, num3, flag2, flag3, bool_3, num);
		}
	}
}
