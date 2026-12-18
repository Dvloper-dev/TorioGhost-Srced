using System;
using System.Windows.Media;

namespace ns3;

public static class Class914
{
	public const double @double = 4000.0;

	public static Color smethod_4220(float P_0, float P_1, float P_2)
	{
		while (P_0 < 0f)
		{
			P_0 += 360f;
		}
		while (P_0 >= 360f)
		{
			P_0 -= 360f;
		}
		float num = P_2 * P_1;
		float num2 = num * (1f - Math.Abs(P_0 / 60f % 2f - 1f));
		float num3 = P_2 - num;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		if (P_0 < 60f)
		{
			num4 = default!;
			num5 = num2;
			num6 = 0f;
		}
		else if (P_0 < 120f)
		{
			num4 = num2;
			num5 = default!;
			num6 = 0f;
		}
		else if (P_0 < 180f)
		{
			num4 = 0f;
			num5 = default!;
			num6 = num2;
		}
		else if (P_0 < 240f)
		{
			num4 = 0f;
			num5 = num2;
			num6 = default!;
		}
		else if (P_0 < 300f)
		{
			num4 = num2;
			num5 = 0f;
			num6 = default!;
		}
		else
		{
			num4 = default!;
			num5 = 0f;
			num6 = num2;
		}
		return Color.FromRgb((byte)((num4 + num3) * 255f), (byte)((num5 + num3) * 255f), (byte)((num6 + num3) * 255f));
	}

	public static Color smethod_4221(double P_0 = 0.0, double P_1 = 0.62)
	{
		return smethod_4222((double)Environment.TickCount64 / 4000.0 + P_0, 0.9, P_1);
	}

	public static Color smethod_4222(double P_0, double P_1, double P_2)
	{
		P_0 = (P_0 % 1.0 + 1.0) % 1.0;
		P_1 = Math.Clamp(P_1, 0.0, 1.0);
		P_2 = Math.Clamp(P_2, 0.0, 1.0);
		double num;
		double num2;
		double num3;
		if (P_1 == 0.0)
		{
			num = (num2 = (num3 = P_2));
		}
		else
		{
			double num4 = ((P_2 < 0.5) ? (P_2 * (1.0 + P_1)) : (P_2 + P_1 - P_2 * P_1));
			double num5 = 2.0 * P_2 - num4;
			num = smethod_4224(num5, num4, P_0 + 1.0 / 3.0);
			num2 = smethod_4224(num5, num4, P_0);
			num3 = smethod_4224(num5, num4, P_0 - 1.0 / 3.0);
		}
		return Color.FromRgb((byte)Math.Round(num * 255.0), (byte)Math.Round(num2 * 255.0), (byte)Math.Round(num3 * 255.0));
	}

	public static (double H, double S, double L) smethod_4223(Color P_0)
	{
		double num = (double)(int)P_0.R / 255.0;
		double num2 = (double)(int)P_0.G / 255.0;
		double num3 = (double)(int)P_0.B / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = 0.0;
		double num7 = (num4 + num5) / 2.0;
		double num8 = num4 - num5;
		if (num8 == 0.0)
		{
			return (H: 0.0, S: 0.0, L: num7);
		}
		double item = ((num7 > 0.5) ? (num8 / (2.0 - num4 - num5)) : (num8 / (num4 + num5)));
		num6 = ((num4 == num) ? ((num2 - num3) / num8 + (double)((num2 < num3) ? 6 : 0)) : ((num4 != num2) ? ((num - num2) / num8 + 4.0) : ((num3 - num) / num8 + 2.0)));
		num6 /= 6.0;
		return (H: num6, S: item, L: num7);
	}

	internal static double smethod_4224(double P_0, double P_1, double P_2)
	{
		if (P_2 < 0.0)
		{
			P_2 += 1.0;
		}
		if (P_2 > 1.0)
		{
			P_2 -= 1.0;
		}
		if (P_2 < 1.0 / 6.0)
		{
			return P_0 + (P_1 - P_0) * 6.0 * P_2;
		}
		if (P_2 < 0.5)
		{
			return P_1;
		}
		if (P_2 < 2.0 / 3.0)
		{
			return P_0 + (P_1 - P_0) * (2.0 / 3.0 - P_2) * 6.0;
		}
		return P_0;
	}
}
