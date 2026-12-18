using System;
using ns3;

namespace ns1;

internal static class Class408
{
	public static (double M, double S) smethod_1940(int P_0, double P_1)
	{
		return (M: (double)P_0 / Math.Max(1.0, P_1), S: 0.25);
	}

	public static Class407 smethod_1941(int P_0, int P_1, double P_2, double P_3, double P_4)
	{
		double num = (double)P_0 / 2560.0;
		double num2 = Math.Clamp(P_3, 0.0, 20.0);
		double num3;
		if (num2 >= 20.0)
		{
			num3 = -1.35;
		}
		else
		{
			double x = (20.0 - num2) / 20.0;
			num3 = -1.35 + 3.1 * Math.Pow(x, 1.5);
		}
		double num4 = smethod_1942(num3);
		double num5 = (double)P_0 / Math.Max(1.0, P_2) * num4 * 2.0 * num;
		num5 *= P_4;
		double double_ = Math.Clamp(0.12 + (1.0 - num3) * 0.45, 0.05, 0.99);
		double double_2 = Math.Clamp(Math.Max(1.0, P_2) / 110.0, 0.1, 1.0);
		return new Class407
		{
			@double = num,
			double_0 = num4,
			double_1 = -42.0 * num,
			double_2 = 47.0 * num,
			double_3 = -67.0 * num,
			double_4 = 47.0 * num,
			double_5 = -50.0 * num,
			double_6 = -30.0 * num,
			double_7 = num5,
			double_8 = double_,
			double_9 = 200.0 * num,
			double_10 = Math.Max(2.0, Math.Round(5.0 * num)),
			double_11 = double_2
		};
	}

	internal static double smethod_1942(double P_0)
	{
		double num = Math.Max(0.0, Math.Min(2.0, P_0));
		double num2 = smethod_1943(0.32);
		double num3 = smethod_1943(num);
		double num4 = num2 / num3;
		double double_ = Class406.double_20;
		double num5 = ((double_ > 0.0) ? Math.Clamp((double_ - num) / double_, 0.0, 1.0) : 0.0);
		double num6 = 1.0 + 49.0 * num5 * num5;
		num4 *= num6;
		return Math.Max(0.01, Math.Min(256.0, num4));
	}

	internal static double smethod_1943(double P_0)
	{
		double num = P_0 * 0.6 + 0.2;
		return num * num * num * 8.0;
	}

	public static (double Cx, double Cy) smethod_1944(double P_0, double P_1, double P_2, double P_3, int P_4, int P_5, double P_6, Class407 sp)
	{
		double num = Math.Max(1.0, P_6 / 80.0);
		double num2 = AimCalculator.smethod_4267(Math.Atan2(0.0 - P_0, P_1));
		if (num2 < 0.0)
		{
			num2 += 360.0;
		}
		(double, double)[] array = new(double, double)[5]
		{
			(0.0, sp.double_1),
			(90.0, sp.double_4),
			(180.0, sp.double_2),
			(270.0, sp.double_3),
			(360.0, sp.double_1)
		};
		double num3 = sp.double_1;
		for (int i = 0; i < array.Length - 1; i++)
		{
			double item = array[i].Item1;
			double item2 = array[i].Item2;
			double item3 = array[i + 1].Item1;
			double item4 = array[i + 1].Item2;
			if (item <= num2 && num2 <= item3)
			{
				double num4 = (num2 - item) / (item3 - item);
				double num5 = (1.0 - Math.Cos(num4 * Math.PI)) / 2.0;
				num3 = item2 + (item4 - item2) * num5;
				break;
			}
		}
		double num6 = (double)P_4 / 2.0;
		double num7 = (P_2 - num6) / num6 * sp.double_5;
		double num8 = (double)P_5 / 2.0;
		double num9 = (P_3 - num8) / num8 * sp.double_6;
		return (Cx: (num3 + num7) * num, Cy: num9 * num);
	}

	public static double smethod_1945(double P_0)
	{
		if (!double.IsFinite(P_0) || P_0 >= 4.25)
		{
			return 1.0;
		}
		if (P_0 <= 1.25)
		{
			return 2.25;
		}
		double num = (4.25 - P_0) / 3.0;
		double num2 = num * num * (3.0 - 2.0 * num);
		return 1.0 + 1.25 * num2;
	}
}
