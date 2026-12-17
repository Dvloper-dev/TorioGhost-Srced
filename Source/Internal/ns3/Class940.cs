using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using ns0;
using ns2;
using ns4;

namespace ns3;

internal static class Class940
{
	private readonly struct Struct415
	{
		public readonly Vector3 vector3;

		public readonly Vector3 vector3_0;

		public readonly Vector3 vector3_1;

		public readonly Vector3 vector3_2;

		public readonly double @double;

		public readonly double double_0;

		public readonly double double_1;

		public readonly float @float;

		public readonly float float_0;

		public Struct415(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, double P_4, double P_5, double P_6, float P_7, float P_8)
		{
			vector3 = P_0;
			vector3_0 = P_1;
			vector3_1 = P_2;
			vector3_2 = P_3;
			@double = P_4;
			double_0 = P_5;
			double_1 = P_6;
			@float = P_7;
			float_0 = P_8;
		}

		public bool method_2324(double P_0, double P_1)
		{
			if (Math.Abs(P_0 - (double)@float) < 0.001)
			{
				return Math.Abs(P_1 - (double)float_0) < 0.001;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Struct416
	{
		public byte[] array;
	}

	public const double @double = 4.0;

	[ThreadStatic]
	private static Struct415? nullable_1;

	private static long @long;

	[ThreadStatic]
	private static Vector3 vector3;

	[ThreadStatic]
	private static long long_0;

	public static (double X, double Y, double Z, float Yaw, float Pitch) smethod_4489(double P_0, double P_1, double P_2, float P_3, float P_4, int P_5)
	{
		(float Yaw, float Pitch) tuple = smethod_4495(P_3, P_4);
		P_3 = tuple.Yaw;
		P_4 = tuple.Pitch;
		double num = P_0;
		double num2 = P_1;
		double num3 = P_2;
		if (P_5 == 1 || P_5 == 2)
		{
			double num4 = (double)P_3 * (Math.PI / 180.0);
			double num5 = (double)P_4 * (Math.PI / 180.0);
			double num6 = (0.0 - Math.Sin(num4)) * Math.Cos(num5);
			double num7 = 0.0 - Math.Sin(num5);
			double num8 = Math.Cos(num4) * Math.Cos(num5);
			double num9 = ((P_5 == 1) ? (-4.0) : 4.0);
			num += num6 * num9;
			num2 += num7 * num9;
			num3 += num8 * num9;
			if (P_5 == 2)
			{
				P_3 = Class936.smethod_4269(P_3 + 180f);
				P_4 = 0f - P_4;
			}
		}
		Class103.smethod_504(ref num, ref num2, ref num3);
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		Vector3 vector4;
		bool num10 = smethod_4497(smethod_4491(P_3, P_4), out vector, out vector2, out vector3, out vector4);
		nullable_1 = (num10 ? new Struct415?(new Struct415(vector, vector2, vector3, vector4, num, num2, num3, P_3, P_4)) : ((Struct415?)null));
		if (num10)
		{
			smethod_4490(vector4, vector3, P_5);
		}
		return (X: num, Y: num2, Z: num3, Yaw: P_3, Pitch: P_4);
	}

	private static void smethod_4490(Vector3 P_0, Vector3 P_1, int P_2)
	{
		if (Class726.smethod_3517())
		{
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (timestamp - Interlocked.Read(in @long) < Stopwatch.Frequency / 500)
		{
			return;
		}
		Interlocked.Exchange(ref @long, timestamp);
		nint num = Class953.sproperty_16.method_2350();
		if (num != IntPtr.Zero)
		{
			Class103.Struct26? @struct = Class103.smethod_193(num);
			if (@struct.HasValue)
			{
				Class103.Struct26 valueOrDefault = @struct.GetValueOrDefault();
				Class103.Class104.smethod_1158(P_0, valueOrDefault.method_316(), valueOrDefault.method_318(), P_1, P_2 == 0);
			}
		}
	}

	public static Vector3 smethod_4491(float P_0, float P_1)
	{
		double num = (double)P_0 * (Math.PI / 180.0);
		double num2 = (double)P_1 * (Math.PI / 180.0);
		return new Vector3((float)((0.0 - Math.Sin(num)) * Math.Cos(num2)), (float)(0.0 - Math.Sin(num2)), (float)(Math.Cos(num) * Math.Cos(num2)));
	}

	public static (double X, double Y, double Z) smethod_4492(double P_0, double P_1, double P_2, double P_3, double P_4)
	{
		Struct415? @struct = nullable_1;
		if (@struct.HasValue)
		{
			Struct415 valueOrDefault = @struct.GetValueOrDefault();
			if (valueOrDefault.method_2324(P_3, P_4))
			{
				Vector3 vector = new Vector3((float)(P_0 + valueOrDefault.@double - (double)valueOrDefault.vector3_2.X), (float)(P_1 + valueOrDefault.double_0 - (double)valueOrDefault.vector3_2.Y), (float)(P_2 + valueOrDefault.double_1 - (double)valueOrDefault.vector3_2.Z));
				return (X: Vector3.Dot(vector, valueOrDefault.vector3), Y: Vector3.Dot(vector, valueOrDefault.vector3_0), Z: Vector3.Dot(vector, valueOrDefault.vector3_1));
			}
		}
		double num = P_3 * (Math.PI / 180.0);
		double num2 = P_4 * (Math.PI / 180.0);
		double num3 = Math.Sin(num);
		double num4 = Math.Cos(num);
		double num5 = Math.Sin(num2);
		double num6 = Math.Cos(num2);
		return (X: num4 * P_0 + num3 * P_2, Y: (0.0 - num5) * num3 * P_0 + num6 * P_1 + num5 * num4 * P_2, Z: (0.0 - num6) * num3 * P_0 - num5 * P_1 + num6 * num4 * P_2);
	}

	public static (double Sx, double Sy)? smethod_4493(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, int P_9, int P_10)
	{
		(double, double, double)? tuple = smethod_4494(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9, P_10);
		if (tuple.HasValue)
		{
			return (tuple.Value.Item1, tuple.Value.Item2);
		}
		return null;
	}

	public static (double Sx, double Sy, double ViewZ)? smethod_4494(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, int P_9, int P_10)
	{
		var (num, num2, num3) = smethod_4492(P_0 - P_3, P_1 - P_4, P_2 - P_5, P_6, P_7);
		if (num3 <= 0.1)
		{
			return null;
		}
		double num4 = (double)P_10 * 0.5 / Math.Tan(P_8 * (Math.PI / 360.0));
		double num5 = (double)P_9 * 0.5 - num / num3 * num4 * Class103.smethod_492();
		double num6 = (double)P_10 * 0.5 - num2 / num3 * num4;
		if (!double.IsFinite(num5) || !double.IsFinite(num6))
		{
			return null;
		}
		return (num5, num6, num3);
	}

	public static (float Yaw, float Pitch) smethod_4495(float P_0, float P_1)
	{
		if (!Class103.smethod_387() || !Class103.smethod_388())
		{
			return (Yaw: P_0, Pitch: P_1);
		}
		(float, float)? tuple = Class103.smethod_411();
		if (!tuple.HasValue || !float.IsFinite(tuple.Value.Item1) || !float.IsFinite(tuple.Value.Item2))
		{
			return (Yaw: P_0, Pitch: P_1);
		}
		float num = tuple.Value.Item1 * (180f / MathF.PI);
		float num2 = tuple.Value.Item2 * (180f / MathF.PI);
		float num3 = Class936.smethod_4269(num - 180f);
		float num4 = Class936.smethod_4269(180f - num);
		float num5 = ((Math.Abs(Class936.smethod_4269(num3 - P_0)) <= Math.Abs(Class936.smethod_4269(num4 - P_0))) ? num3 : num4);
		float num6 = ((Math.Abs(0f - num2 - P_1) <= Math.Abs(num2 - P_1)) ? (0f - num2) : num2);
		if (Math.Abs(Class936.smethod_4269(num5 - P_0)) > 45f || Math.Abs(num6 - P_1) > 45f)
		{
			return (Yaw: P_0, Pitch: P_1);
		}
		return (Yaw: num5, Pitch: Math.Clamp(num6, -89.9f, 89.9f));
	}

	public static int smethod_4496()
	{
		(float, float, float)? tuple = Class103.smethod_503();
		(float, float, float, nint)? tuple2 = Class103.smethod_690();
		(float, float)? tuple3 = Class103.smethod_691();
		if (!tuple.HasValue || !tuple2.HasValue || !tuple3.HasValue)
		{
			return -1;
		}
		var (num, num2, num3) = tuple.Value;
		if (!float.IsFinite(num) || !float.IsFinite(num2) || !float.IsFinite(num3))
		{
			return -1;
		}
		double num4 = (double)tuple2.Value.Item2 - 1.62 + 1.62;
		Vector3 vector = new Vector3(num - tuple2.Value.Item1, (float)((double)num2 - num4), num3 - tuple2.Value.Item3);
		float num5 = vector.Length();
		if (!float.IsFinite(num5) || num5 > 32f)
		{
			return -1;
		}
		if (num5 < 1f)
		{
			return 0;
		}
		if (!(Vector3.Dot(vector, smethod_4491(tuple3.Value.Item1, tuple3.Value.Item2)) < 0f))
		{
			return 2;
		}
		return 1;
	}

	public static bool smethod_4497(Vector3 P_0, out Vector3 P_1, out Vector3 P_2, out Vector3 P_3, out Vector3 P_4)
	{
		P_1 = (P_2 = (P_3 = (P_4 = default(Vector3))));
		nint num = Class103.smethod_502();
		Struct416 @struct = default(Struct416);
		@struct.array = ((num == IntPtr.Zero) ? null : Class103.smethod_160(num + 416, 64));
		for (int i = 0; i < 3; i++)
		{
			if (@struct.array == null)
			{
				break;
			}
			byte[] array = Class103.smethod_160(num + 416, 64);
			if (array == null)
			{
				@struct.array = null;
				break;
			}
			if (array.AsSpan().SequenceEqual(@struct.array))
			{
				break;
			}
			@struct.array = array;
		}
		if (@struct.array == null)
		{
			return false;
		}
		Vector3 vector = smethod_4498(0, ref @struct);
		Vector3 vector2 = smethod_4498(16, ref @struct);
		Vector3 vector3 = smethod_4498(32, ref @struct);
		P_4 = smethod_4498(48, ref @struct);
		if (!(Math.Abs(vector.Length() - 1f) < 0.01f) || !(Math.Abs(vector2.Length() - 1f) < 0.01f) || !(Math.Abs(vector3.Length() - 1f) < 0.01f) || !(Math.Abs(Vector3.Dot(vector, vector2)) < 0.01f) || !float.IsFinite(P_4.X))
		{
			return false;
		}
		P_1 = -vector;
		P_2 = vector2;
		P_3 = -vector3;
		if (Class726.smethod_3517())
		{
			(float, float, float)? tuple = Class103.smethod_503();
			if (tuple.HasValue)
			{
				(float, float, float) valueOrDefault = tuple.GetValueOrDefault();
				if (float.IsFinite(valueOrDefault.Item1) && float.IsFinite(valueOrDefault.Item2) && float.IsFinite(valueOrDefault.Item3))
				{
					P_4 = new Vector3(valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3);
				}
			}
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (!(Vector3.Dot(P_3, P_0) > 0.85f) && (timestamp - long_0 >= Stopwatch.Frequency / 10 || !(Vector3.Dot(P_3, Class940.vector3) > 0.9f)))
		{
			return false;
		}
		Class940.vector3 = P_3;
		long_0 = timestamp;
		return true;
	}

	[CompilerGenerated]
	internal static Vector3 smethod_4498(int P_0, ref Struct416 P_1)
	{
		return new Vector3(BitConverter.ToSingle(P_1.array, P_0), BitConverter.ToSingle(P_1.array, P_0 + 4), BitConverter.ToSingle(P_1.array, P_0 + 8));
	}
}
