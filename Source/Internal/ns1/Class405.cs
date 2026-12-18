using System;
using ns3;

namespace ns1;

internal static class Class405
{
	internal const int @int = 24;

	public static void smethod_1938(int P_0, int P_1)
	{
		if (P_0 == 0 && P_1 == 0)
		{
			return;
		}
		int num = Math.Max(Math.Max((Math.Abs(P_0) + 24 - 1) / 24, (Math.Abs(P_1) + 24 - 1) / 24), 1);
		if (num > 1)
		{
			int num2 = 0;
			int num3 = 0;
			for (int i = 1; i <= num; i++)
			{
				int num4 = (int)Math.Round((double)P_0 * (double)i / (double)num);
				int num5 = (int)Math.Round((double)P_1 * (double)i / (double)num);
				smethod_1939(num4 - num2, num5 - num3);
				num2 = num4;
				num3 = num5;
			}
		}
		else
		{
			smethod_1939(P_0, P_1);
		}
	}

	internal static void smethod_1939(int P_0, int P_1)
	{
		if (P_0 != 0 || P_1 != 0)
		{
			MemoryPool.smethod_4015(1, P_0, P_1);
		}
	}
}
