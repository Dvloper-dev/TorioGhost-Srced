using System;
using System.Runtime.CompilerServices;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns3;

namespace ns1;

internal readonly struct Struct214
{
	[CompilerGenerated]
	private sealed class Class531
	{
		public float @float;

		public float float_0;

		internal (double X, double Y, double Z) method_1388(double P_0, double P_1, double P_2)
		{
			return Class940.smethod_4492(P_0, P_1, P_2, @float, float_0);
		}
	}

	public readonly double @double;

	public readonly double double_0;

	public readonly double double_1;

	public readonly double double_2;

	public readonly double double_3;

	public readonly int @int;

	public readonly float @float;

	public readonly float float_0;

	public readonly double double_4;

	public readonly double double_5;

	public readonly double double_6;

	public readonly double double_7;

	private Struct214(double P_0, double P_1, double P_2, float P_3, float P_4, double P_5, double P_6, double P_7, double P_8, int P_9)
	{
		@double = P_0;
		double_0 = P_1;
		double_1 = P_2;
		@float = P_3;
		float_0 = P_4;
		double_4 = P_5;
		double_5 = P_6;
		double_6 = P_7 * 0.5;
		double_7 = P_8 * 0.5;
		double_2 = P_7;
		double_3 = P_8;
		@int = P_9;
	}

	public static Struct214? smethod_2375()
	{
		(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return null;
		}
		(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
		double num = (double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0);
		double num2 = (double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0);
		(float, float, float, nint)? tuple3 = Class103.smethod_690();
		(float, float)? tuple4 = Class103.smethod_691();
		if (!tuple3.HasValue || !tuple4.HasValue)
		{
			return null;
		}
		float num3 = Class936.smethod_4269(tuple4.Value.Item1);
		float num4 = Math.Clamp(tuple4.Value.Item2, -89.5f, 89.5f);
		float num5 = Class103.smethod_507() ?? 110f;
		double num6 = 1.62;
		double num7 = (double)tuple3.Value.Item2 - num6 + 1.62;
		int num8 = Class103.smethod_823();
		(double X, double Y, double Z, float Yaw, float Pitch) tuple5 = Class940.smethod_4489(tuple3.Value.Item1, num7, tuple3.Value.Item3, num3, num4, num8);
		double item = tuple5.X;
		double item2 = tuple5.Y;
		double item3 = tuple5.Z;
		float item4 = tuple5.Yaw;
		float item5 = tuple5.Pitch;
		double num9 = num2 * 0.5 / Math.Tan((double)num5 * (Math.PI / 360.0));
		return new Struct214(item, item2, item3, item4, item5, num9, num9 * Class103.smethod_492(), num, num2, num8);
	}

	public OverlayGpu.Camera method_1382()
	{
		float @float = this.@float;
		float float_0 = this.float_0;
		return OverlayGpu.Camera.FromView((double P_0, double P_1, double P_2) => Class940.smethod_4492(P_0, P_1, P_2, @float, float_0), (float)double_6, (float)double_7, (float)double_5, (float)double_4);
	}

	public double method_1383(double P_0, double P_1, double P_2)
	{
		double num = P_0 - @double;
		double num2 = P_1 - double_0;
		double num3 = P_2 - double_1;
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public bool method_1384(double P_0, double P_1, double P_2, out float P_3, out float P_4)
	{
		(double X, double Y, double Z) tuple = Class940.smethod_4492(P_0 - @double, P_1 - double_0, P_2 - double_1, @float, float_0);
		double item = tuple.X;
		double item2 = tuple.Y;
		double item3 = tuple.Z;
		P_3 = (P_4 = 0f);
		if (item3 < 0.05)
		{
			return false;
		}
		double num = double_6 - item / item3 * double_5;
		double num2 = double_7 - item2 / item3 * double_4;
		if (!double.IsFinite(num) || !double.IsFinite(num2))
		{
			return false;
		}
		P_3 = (float)num;
		P_4 = (float)num2;
		return true;
	}

	public (double Sx, double Sy, double ViewZ)? method_1385(double P_0, double P_1, double P_2)
	{
		var (num, num2, num3) = Class940.smethod_4492(P_0 - @double, P_1 - double_0, P_2 - double_1, @float, float_0);
		if (num3 <= 0.1)
		{
			return null;
		}
		double num4 = double_6 - num / num3 * double_5;
		double num5 = double_7 - num2 / num3 * double_4;
		if (!double.IsFinite(num4) || !double.IsFinite(num5))
		{
			return null;
		}
		return (num4, num5, num3);
	}

	public (double Vx, double Vy, double Vz) method_1386(double P_0, double P_1, double P_2)
	{
		return Class940.smethod_4492(P_0 - @double, P_1 - double_0, P_2 - double_1, @float, float_0);
	}

	public bool method_1387(double P_0, double P_1, double P_2, double P_3, double P_4, out float P_5, out float P_6, out float P_7, out float P_8)
	{
		P_5 = (P_6 = float.MaxValue);
		P_7 = (P_8 = float.MinValue);
		double num = P_3 * 0.5;
		for (int i = 0; i < 8; i++)
		{
			double num2 = P_0 + (((i & 1) == 0) ? (0.0 - num) : num);
			double num3 = P_1 + (((i & 2) == 0) ? 0.0 : P_4);
			double num4 = P_2 + (((i & 4) == 0) ? (0.0 - num) : num);
			if (!method_1384(num2, num3, num4, out var val, out var val2))
			{
				return false;
			}
			P_5 = Math.Min(P_5, val);
			P_7 = Math.Max(P_7, val);
			P_6 = Math.Min(P_6, val2);
			P_8 = Math.Max(P_8, val2);
		}
		return true;
	}
}
