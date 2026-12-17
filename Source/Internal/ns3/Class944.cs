using System;

namespace ns3;

public static class Class944
{
	public static double smethod_4509(double P_0, double P_1)
	{
		if (P_0 >= P_1)
		{
			return P_0;
		}
		return Random.Shared.NextDouble() * (P_1 - P_0) + P_0;
	}

	public static int smethod_4510(int P_0, int P_1)
	{
		if (P_0 >= P_1)
		{
			return P_0;
		}
		return Random.Shared.Next(P_0, P_1 + 1);
	}

	public static double smethod_4511(double P_0 = 0.0, double P_1 = 1.0)
	{
		double d = 1.0 - Random.Shared.NextDouble();
		double num = 1.0 - Random.Shared.NextDouble();
		double num2 = Math.Sqrt(-2.0 * Math.Log(d)) * Math.Sin(Math.PI * 2.0 * num);
		return P_0 + P_1 * num2;
	}
}
