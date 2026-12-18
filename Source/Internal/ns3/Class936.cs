using System;
using ns0;

namespace ns3;

public static class AimCalculator
{
	public static (float Yaw, float Pitch) smethod_4256(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, int P_6 = 0)
	{
		double num = P_0 - P_3;
		double y = P_4 - P_1;
		double num2 = P_2 - P_5;
		double x = Math.Sqrt(num * num + num2 * num2);
		float num3 = (float)Math.Atan2(num, num2);
		float num4 = (float)Math.Atan2(y, x);
		if (P_6 == 1 || P_6 == 2)
		{
			float num5 = (float)(P_3 - P_0);
			float num6 = (float)(P_4 - P_1);
			float num7 = (float)(P_5 - P_2);
			float num8 = (float)Math.Sqrt(num5 * num5 + num7 * num7);
			num4 = (float)Math.Atan2(num6, num8) + MathF.PI / 2f;
			num3 = (float)Math.Atan2(0f - num7, 0f - num5);
			if (P_6 == 2)
			{
				num3 = smethod_4260(num3 + MathF.PI);
				num4 = MathF.PI - num4;
			}
		}
		return (Yaw: num3, Pitch: num4);
	}

	public static (float Yaw, float Pitch) smethod_4257(float P_0, float P_1, int P_2)
	{
		if (P_2 != 1 && P_2 != 2)
		{
			return (Yaw: P_0, Pitch: P_1);
		}
		float num = smethod_4260(MathF.PI / 2f - P_0);
		float num2 = P_1 + MathF.PI / 2f;
		if (P_2 == 2)
		{
			num = smethod_4260(num + MathF.PI);
			num2 = MathF.PI - num2;
		}
		return (Yaw: num, Pitch: num2);
	}

	public static (float Yaw, float Pitch) smethod_4258(float P_0, float P_1, int P_2)
	{
		if (P_2 != 1 && P_2 != 2)
		{
			return (Yaw: P_0, Pitch: P_1);
		}
		if (P_2 == 2)
		{
			P_0 = smethod_4260(P_0 - MathF.PI);
			P_1 = MathF.PI - P_1;
		}
		return (Yaw: smethod_4260(MathF.PI / 2f - P_0), Pitch: P_1 - MathF.PI / 2f);
	}

	public static (float YawRadian, float PitchRadian) smethod_4259(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6)
	{
		double num = P_4 - P_0;
		double y = P_5 - (P_1 + P_3);
		double num2 = P_6 - P_2;
		double x = Math.Sqrt(num * num + num2 * num2);
		float item = (float)Math.Atan2(num, 0.0 - num2);
		float item2 = (float)Math.Atan2(y, x);
		return (YawRadian: item, PitchRadian: item2);
	}

	public static float smethod_4260(float P_0)
	{
		float num = MathF.PI * 2f;
		float num2 = P_0 % num;
		if ((double)num2 < -Math.PI)
		{
			num2 += num;
		}
		else if ((double)num2 > Math.PI)
		{
			num2 -= num;
		}
		return num2;
	}

	public static float smethod_4261(float P_0)
	{
		return Math.Clamp(P_0, -MathF.PI / 2f, MathF.PI / 2f);
	}

	public static (float Fx, float Fy, float Fz)? smethod_4262(float P_0, float P_1)
	{
		if (P_0 < -180.1f || P_0 > 180.1f || P_1 < -89.5f || P_1 > 89.5f)
		{
			return null;
		}
		double num = (double)P_0 * Math.PI / 180.0;
		double num2 = (double)P_1 * Math.PI / 180.0;
		float item = (float)((0.0 - Math.Sin(num)) * Math.Cos(num2));
		float item2 = (float)(0.0 - Math.Sin(num2));
		float item3 = (float)(Math.Cos(num) * Math.Cos(num2));
		return (item, item2, item3);
	}

	public static bool smethod_4263(float P_0, float P_1, float P_2)
	{
		if (!smethod_4264(P_0) || !smethod_4264(P_1) || !smethod_4264(P_2))
		{
			return false;
		}
		if (Math.Abs(P_0) >= 1000000f || Math.Abs(P_1) >= 1000000f || Math.Abs(P_2) >= 1000000f)
		{
			return false;
		}
		return true;
	}

	public static bool smethod_4264(float P_0)
	{
		if (!float.IsNaN(P_0))
		{
			return !float.IsInfinity(P_0);
		}
		return false;
	}

	public static double smethod_4265(double P_0)
	{
		return P_0 * (Math.PI / 180.0);
	}

	public static float smethod_4266(float P_0)
	{
		return P_0 * (MathF.PI / 180f);
	}

	public static double smethod_4267(double P_0)
	{
		return P_0 * (180.0 / Math.PI);
	}

	public static float smethod_4268(float P_0)
	{
		return P_0 * 57.29578f;
	}

	public static float smethod_4269(float P_0)
	{
		P_0 %= 360f;
		if (P_0 > 180f)
		{
			P_0 -= 360f;
		}
		if (P_0 < -180f)
		{
			P_0 += 360f;
		}
		return P_0;
	}

	public static double smethod_4270(double P_0)
	{
		P_0 %= 360.0;
		if (P_0 > 180.0)
		{
			P_0 -= 360.0;
		}
		if (P_0 < -180.0)
		{
			P_0 += 360.0;
		}
		return P_0;
	}

	public static float smethod_4271(float P_0)
	{
		P_0 %= MathF.PI * 2f;
		if (P_0 > MathF.PI)
		{
			P_0 -= MathF.PI * 2f;
		}
		if (P_0 < -MathF.PI)
		{
			P_0 += MathF.PI * 2f;
		}
		return P_0;
	}

	public static double smethod_4272(double P_0)
	{
		P_0 %= Math.PI * 2.0;
		if (P_0 > Math.PI)
		{
			P_0 -= Math.PI * 2.0;
		}
		if (P_0 < -Math.PI)
		{
			P_0 += Math.PI * 2.0;
		}
		return P_0;
	}

	public static double smethod_4273(double P_0, double P_1, double P_2)
	{
		return Math.Sqrt(P_0 * P_0 + P_1 * P_1 + P_2 * P_2);
	}

	public static float smethod_4274(float P_0, float P_1, float P_2)
	{
		return (float)Math.Sqrt(P_0 * P_0 + P_1 * P_1 + P_2 * P_2);
	}

	public static double smethod_4275(double P_0, double P_1)
	{
		return Math.Sqrt(P_0 * P_0 + P_1 * P_1);
	}

	public static float smethod_4276(float P_0, float P_1)
	{
		return (float)Math.Sqrt(P_0 * P_0 + P_1 * P_1);
	}

	public static (double Sx, double Sy)? smethod_4277(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, int P_9, int P_10, double? P_11 = null)
	{
		(double, double, double)? tuple = smethod_4278(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9, P_10, P_11);
		if (!tuple.HasValue)
		{
			return null;
		}
		return (tuple.Value.Item1, tuple.Value.Item2);
	}

	public static (double Sx, double Sy, double ViewZ)? smethod_4278(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, int P_9, int P_10, double? P_11 = null)
	{
		double num = P_0 - P_3;
		double num2 = P_1 - P_4;
		double num3 = P_2 - P_5;
		double num4 = P_6 * (Math.PI / 180.0);
		double num5 = P_7 * (Math.PI / 180.0);
		double num6 = Math.Sin(num4);
		double num7 = Math.Cos(num4);
		double num8 = Math.Sin(num5);
		double num9 = Math.Cos(num5);
		double num10 = num7 * num + num6 * num3;
		double num11 = (0.0 - num8) * num6 * num + num9 * num2 + num8 * num7 * num3;
		double num12 = (0.0 - num9) * num6 * num - num8 * num2 + num9 * num7 * num3;
		if (num12 <= 0.1)
		{
			return null;
		}
		double num13 = (double)P_10 * 0.5 / Math.Tan(P_8 * (Math.PI / 360.0));
		double num14 = 1.0 / num12;
		double num15 = (double)P_9 * 0.5 - num10 * num14 * num13 * (P_11 ?? ClientCore.smethod_492());
		double num16 = (double)P_10 * 0.5 - num11 * num14 * num13;
		if (!double.IsFinite(num15) || !double.IsFinite(num16))
		{
			return null;
		}
		return (num15, num16, num12);
	}

	public static (double Sx, double Sy)? smethod_4279(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, double P_9, int P_10, int P_11)
	{
		double num = Math.Sqrt(P_6 * P_6 + P_7 * P_7 + P_8 * P_8);
		if (num < 1E-08)
		{
			return null;
		}
		double num2 = P_6 / num;
		double num3 = P_7 / num;
		double x = P_8 / num;
		double num4 = Math.Asin(Math.Clamp(0.0 - num3, -1.0, 1.0));
		double num5 = Math.Atan2(0.0 - num2, x);
		return smethod_4277(P_0, P_1, P_2, P_3, P_4, P_5, num5 * (180.0 / Math.PI), num4 * (180.0 / Math.PI), P_9, P_10, P_11);
	}
}
