using System;
using System.Windows;

namespace ns1;

internal static class Class530
{
	public const double @double = 0.05;

	public static bool smethod_2373(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, out Point P_6, out Point P_7)
	{
		P_6 = default(Point);
		P_7 = default(Point);
		double num = P_2 - P_0;
		double num2 = P_3 - P_1;
		Span<double> span = stackalloc double[4]
		{
			0.0 - num,
			num,
			0.0 - num2,
			num2
		};
		Span<double> span2 = stackalloc double[4]
		{
			P_0,
			P_4 - P_0,
			P_1,
			P_5 - P_1
		};
		double num3 = 0.0;
		double num4 = 1.0;
		for (int i = 0; i < 4; i++)
		{
			if (Math.Abs(span[i]) < 1E-07)
			{
				if (span2[i] < 0.0)
				{
					return false;
				}
				continue;
			}
			double num5 = span2[i] / span[i];
			if (span[i] < 0.0)
			{
				if (num5 > num4)
				{
					return false;
				}
				if (num5 > num3)
				{
					num3 = num5;
				}
			}
			else
			{
				if (num5 < num3)
				{
					return false;
				}
				if (num5 < num4)
				{
					num4 = num5;
				}
			}
		}
		if (num3 > num4)
		{
			return false;
		}
		P_6 = new Point(P_0 + num3 * num, P_1 + num3 * num2);
		P_7 = new Point(P_0 + num4 * num, P_1 + num4 * num2);
		return true;
	}

	public static bool smethod_2374((double Vx, double Vy, double Vz) p0, (double Vx, double Vy, double Vz) p1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, out Point P_8, out Point P_9)
	{
		P_8 = (P_9 = default(Point));
		if (p0.Vz < 0.05 && p1.Vz < 0.05)
		{
			return false;
		}
		var (num, num2, num3) = p0;
		var (num4, num5, num6) = p1;
		if (num3 < 0.05)
		{
			double num7 = (0.05 - num3) / (num6 - num3);
			num += num7 * (num4 - num);
			num2 += num7 * (num5 - num2);
			num3 = 0.05;
		}
		else if (num6 < 0.05)
		{
			double num8 = (0.05 - num3) / (num6 - num3);
			num4 = num + num8 * (num4 - num);
			num5 = num2 + num8 * (num5 - num2);
			num6 = 0.05;
		}
		double num9 = P_2 - num / num3 * P_4;
		double num10 = P_3 - num2 / num3 * P_5;
		double num11 = P_2 - num4 / num6 * P_4;
		double num12 = P_3 - num5 / num6 * P_5;
		if (!double.IsFinite(num9) || !double.IsFinite(num10) || !double.IsFinite(num11) || !double.IsFinite(num12))
		{
			return false;
		}
		return smethod_2373(num9, num10, num11, num12, P_6, P_7, out P_8, out P_9);
	}
}
