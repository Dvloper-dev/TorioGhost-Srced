using System;
using System.Diagnostics;
using System.Threading;

namespace ns3;

public static class Class876
{
	public static void smethod_4089(double P_0 = 2.0, double P_1 = 0.01, bool P_2 = false)
	{
		if (P_0 <= 0.0 || P_1 <= 0.0)
		{
			return;
		}
		P_0 = Math.Clamp(P_0, 0.1, 10.0);
		double num = 1.0;
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (tuple.HasValue && tuple.Value.Item3 > 0)
		{
			num = Math.Clamp((double)tuple.Value.Item3 / 1920.0, 0.25, 2.0);
		}
		double num2 = (1.5 + P_0 * 1.05) * num;
		double num3 = Math.Max(0.001, 0.007 - (P_0 - 1.0) * 0.00065);
		double num4 = smethod_4091() + P_1;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = smethod_4091();
		while (smethod_4091() < num4)
		{
			double num10 = num9 + num3;
			double num11 = num10 - smethod_4091() - 0.0002;
			if (num11 > 0.0)
			{
				Thread.Sleep(TimeSpan.FromSeconds(num11));
			}
			while (smethod_4091() < num10)
			{
			}
			num9 = smethod_4091();
			double value = Class944.smethod_4511((0.0 - num5) / Math.Max(1.0, num2) * 1.5, P_0 * 0.55 * num);
			value = Math.Clamp(value, 0.0 - num2, num2);
			double value2 = Class944.smethod_4511((0.0 - num6) / Math.Max(1.0, num2) * 1.5, P_0 * 0.4 * num);
			value2 = Math.Clamp(value2, (0.0 - num2) * 0.7, num2 * 0.7);
			num7 += value;
			num8 += value2;
			int num12 = (int)Math.Round(num7);
			int num13 = (int)Math.Round(num8);
			if (num12 == 0 && num13 == 0 && Math.Abs(num7) + Math.Abs(num8) > 0.5 && Random.Shared.NextDouble() < 0.1)
			{
				num12 = ((num7 > 0.0) ? 1 : ((num7 < 0.0) ? (-1) : 0));
			}
			num7 -= (double)num12;
			num8 -= (double)num13;
			if (num12 != 0 || num13 != 0)
			{
				if (P_2)
				{
					MemoryPool.smethod_4013().method_2114(1, num12, num13, Enum41.enum41_1);
				}
				else
				{
					MemoryPool.smethod_4015(1, num12, num13);
				}
				num5 += (double)num12;
				num6 += (double)num13;
			}
		}
	}

	public static void smethod_4090(bool P_0, double P_1 = 2.0, double P_2 = 0.01, bool P_3 = false)
	{
		smethod_4089(P_1, P_2, P_3);
	}

	internal static double smethod_4091()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}
}
