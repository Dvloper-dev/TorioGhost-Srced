using System;
using System.Diagnostics;
using ns0;

namespace ns1;

internal sealed class Class404
{
	internal double @double;

	internal double double_0;

	internal double double_1;

	internal double double_2;

	internal double double_3;

	internal double double_4;

	internal int @int;

	internal (double Sx, double Sy, double Dist)? nullable_1;

	internal double double_5;

	internal double? nullable_1_0;

	internal double? nullable_1_1;

	internal double double_6;

	internal double double_7;

	internal int int_0;

	internal int int_1;

	internal const int int_2 = 8;

	internal Func<bool>? func_1;

	internal bool @bool;

	internal double double_8;

	internal double double_9;

	internal double double_10;

	internal double double_11;

	internal double double_12;

	public void method_1197(Func<bool>? P_0, bool P_1)
	{
		func_1 = P_0;
		@bool = P_1;
	}

	public void method_1198()
	{
		@double = (double_0 = 0.0);
		double_1 = (double_2 = 0.0);
		double_3 = (double_4 = 0.0);
		double_6 = (double_7 = 0.0);
		nullable_1_0 = null;
		nullable_1_1 = null;
		int_0 = 0;
		int_1 = 0;
		double_8 = 0.0;
		double_9 = (double_10 = 0.0);
		double_11 = (double_12 = 0.0);
	}

	public void method_1199((double Sx, double Sy, double Dist)? aimTarget, int P_1, int P_2, bool P_3, bool P_4, Class407 sp, double P_6, bool P_7, bool P_8, bool P_9)
	{
		if (!(!P_3 || P_4))
		{
			if (@bool && !P_7)
			{
				Func<bool>? func = func_1;
				if (func != null && !func())
				{
					goto IL_002a;
				}
			}
			double num = smethod_1937();
			(double, double, double)? tuple = aimTarget;
			if (!tuple.HasValue)
			{
				if (!nullable_1.HasValue || !(num - double_5 < 0.025))
				{
					method_1198();
					@int = 0;
					return;
				}
				tuple = nullable_1;
			}
			else
			{
				nullable_1 = tuple;
				double_5 = default!;
			}
			double item = tuple.Value.Item1;
			double item2 = tuple.Value.Item2;
			if (nullable_1_0.HasValue && Math.Sqrt(Math.Pow(item - nullable_1_0.Value, 2.0) + Math.Pow(item2 - nullable_1_1.Value, 2.0)) > sp.double_9)
			{
				double_6 = double_3;
				double_7 = double_4;
				@double = 0.0;
				double_0 = 0.0;
				int_0 = 6;
				int_1 = 0;
			}
			nullable_1_0 = item;
			nullable_1_1 = item2;
			double num2 = (double)P_1 / 2.0;
			double num3 = (double)P_2 / 2.0;
			double num4 = item - num2;
			double num5 = item2 - num3;
			if (ClientCore.smethod_823() == 2)
			{
				num4 = 0.0 - num4;
				num5 = 0.0 - num5;
			}
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			double num7 = (double)Math.Min(P_1, P_2) * 0.035;
			if (num6 <= num7)
			{
				if (@int > 0)
				{
					@int--;
					@double *= 0.25;
					double_0 *= 0.25;
					double_1 = (double_2 = 0.0);
					if (Math.Abs(@double) < 0.8 && Math.Abs(double_0) < 0.8)
					{
						@double = (double_0 = 0.0);
					}
				}
				else
				{
					method_1198();
				}
				return;
			}
			@int = 8;
			double num8;
			double num9;
			if (int_0 > 0)
			{
				num8 = double_6;
				num9 = double_7;
				int_0--;
			}
			else
			{
				num8 = double_3;
				num9 = double_4;
			}
			if (num8 * num4 < 0.0)
			{
				@double *= 0.18;
				double_1 = 0.0;
			}
			if (num9 * num5 < 0.0)
			{
				double_0 *= 0.18;
				double_2 = 0.0;
			}
			double_3 = num4;
			double_4 = num5;
			if (num6 != 0.0)
			{
				double num10 = num4 / num6;
				double num11 = num5 / num6;
				double num12 = Math.Max(num6 - num7, 0.0);
				double num13 = Class408.smethod_1945(tuple.Value.Item3);
				double val = sp.double_7 * num13;
				double num14 = Math.Clamp((num13 - 1.0) / Math.Max(1.25, 1E-06), 0.0, 1.0);
				double num15 = 0.58 + 0.10000000000000009 * num14;
				double num16 = Math.Min(val, num12 * num15);
				num16 *= sp.double_11 * sp.double_11;
				double num17 = num10 * num16;
				double num18 = (P_9 ? (num11 * num16) : 0.0);
				double num19 = ((double_8 > 0.0) ? (num - double_8) : (1.0 / 240.0));
				double_8 = default!;
				if (num19 <= 0.0)
				{
					num19 = 1.0 / 240.0;
				}
				double num20 = (num17 - double_9) / num19;
				double num21 = (num18 - double_10) / num19;
				double_9 = num17;
				double_10 = num18;
				double num22 = 1.0;
				double num23 = 1.0 / (1.0 + 1.0 / (Math.PI * 2.0 * num22 * num19));
				double_11 += num23 * (num20 - double_11);
				double_12 += num23 * (num21 - double_12);
				double num24 = Math.Clamp(num6 / Math.Max(1.0, (double)Math.Min(P_1, P_2) * 0.15), 0.0, 1.0);
				double num25 = 0.4 + 9.6 * num24;
				double num26 = (P_8 ? 0.012 : 0.0);
				double num27 = num25 + num26 * Math.Abs(double_11);
				double num28 = num25 + num26 * Math.Abs(double_12);
				double num29 = 1.0 / (1.0 + 1.0 / (Math.PI * 2.0 * num27 * num19));
				double num30 = 1.0 / (1.0 + 1.0 / (Math.PI * 2.0 * num28 * num19));
				double num31 = Math.Min(Math.Min(num - P_6, 0.05) / 0.001, 1.0) * 0.1;
				double num32 = sp.double_8 + num31;
				if (P_7)
				{
					num32 *= 1.3;
				}
				if (num13 > 1.0)
				{
					num32 *= 1.0 + (num13 - 1.0) * 0.08;
				}
				double num33 = 1.0 + Math.Clamp((tuple.Value.Item3 - 2.0) / 6.0, 0.0, 1.6);
				num32 *= num33;
				num29 = Math.Clamp(num29 * num32, 0.01, 0.99);
				num30 = Math.Clamp(num30 * num32 * 0.35, 0.01, 0.99);
				if (int_1 < 8)
				{
					double num34 = Math.Sin((double)int_1 / 8.0 * Math.PI / 2.0);
					num29 *= 0.12 + 0.88 * num34;
					num30 *= 0.12 + 0.88 * num34;
					int_1++;
				}
				@double = @double * (1.0 - num29) + num17 * num29;
				double_0 = double_0 * (1.0 - num30) + num18 * num30;
				if (!P_9)
				{
					double_0 = 0.0;
					double_2 = 0.0;
				}
				double num35 = Math.Sqrt(@double * @double + double_0 * double_0);
				if (num35 > num16 && num35 > 1E-06)
				{
					double num36 = num16 / num35;
					@double *= num36;
					double_0 *= num36;
				}
				if (!P_9)
				{
					double_0 = 0.0;
					double_2 = 0.0;
				}
				method_1200(@double, double_0);
			}
			return;
		}
		goto IL_002a;
		IL_002a:
		method_1198();
		@int = 0;
		nullable_1 = null;
	}

	internal void method_1200(double P_0, double P_1)
	{
		double_1 += P_0;
		double_2 += P_1;
		int num = ((double_1 >= 0.0) ? ((int)Math.Floor(double_1)) : ((int)Math.Ceiling(double_1)));
		int num2 = ((double_2 >= 0.0) ? ((int)Math.Floor(double_2)) : ((int)Math.Ceiling(double_2)));
		if (num != 0 || num2 != 0)
		{
			double_1 -= num;
			double_2 -= num2;
			Class405.smethod_1938(num, num2);
		}
	}

	internal static double smethod_1937()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}
}
