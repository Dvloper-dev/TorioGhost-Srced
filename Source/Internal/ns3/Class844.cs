using System;

namespace ns3;

internal static class Class844
{
	public const double @double = 50.0;

	public static double smethod_3957(double P_0)
	{
		return 1.0 / Math.Clamp(P_0, 1.0, 50.0);
	}

	public static double smethod_3958(double P_0)
	{
		return Math.Min(Math.Max(0.012, P_0 * 0.3), P_0 * 0.6);
	}

	public static void smethod_3959(double P_0)
	{
		Class941.smethod_4505(Class941.smethod_4503() + P_0);
	}
}
