using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ns1;

namespace ns3;

internal static class Class801
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct347
	{
		public Vector3 vector3;

		public float @float;

		public float float_0;

		public Vector3 vector3_0;
	}

	internal const float @float = 1.15f;

	internal const float float_0 = 1.5f;

	internal const float float_1 = 0.34906584f;

	internal const float float_2 = 0.17453292f;

	public static Vector3 smethod_3788(in Struct214 proj)
	{
		(double, double, double) tuple = proj.method_1386(proj.@double, proj.double_0, proj.double_1);
		(double, double, double) tuple2 = proj.method_1386(proj.@double, proj.double_0 + 1.0, proj.double_1);
		return new Vector3((float)(tuple2.Item1 - tuple.Item1), (float)(tuple2.Item2 - tuple.Item2), (float)(tuple2.Item3 - tuple.Item3));
	}

	public static Matrix3x2 smethod_3789(in Struct214 proj, double P_1, double P_2, Vector3 P_3, double P_4)
	{
		Vector2 vector = new Vector2((float)P_1, (float)P_2);
		Vector2 vector2 = Vector2.UnitX;
		Vector2 vector3 = Vector2.UnitY;
		Struct347 @struct = default(Struct347);
		@struct.float_0 = (float)proj.double_4;
		@struct.@float = (float)proj.double_5;
		@struct.vector3 = new Vector3((float)((proj.double_6 - P_1) / proj.double_5), (float)((proj.double_7 - P_2) / proj.double_4), 1f);
		@struct.vector3_0 = Vector3.Normalize(@struct.vector3);
		Vector3 value = Vector3.Cross(P_3, @struct.vector3_0);
		if (value.LengthSquared() > 0.0001f)
		{
			value = Vector3.Normalize(value);
			Vector3 vector4 = Vector3.Cross(@struct.vector3_0, value);
			vector2 = smethod_3790(-value, ref @struct);
			vector3 = smethod_3790(-vector4, ref @struct);
		}
		float x = Math.Clamp(MathF.Atan2(vector2.Y, vector2.X), -0.34906584f, 0.34906584f);
		float x2 = Math.Clamp(MathF.Atan2(vector3.X, vector3.Y), -0.17453292f, 0.17453292f);
		Vector2 vector5 = new Vector2(MathF.Cos(x), MathF.Sin(x));
		Vector2 vector6 = new Vector2(MathF.Sin(x2), MathF.Cos(x2));
		Vector2 vector7 = vector - vector6 * ((float)P_4 * Math.Clamp(vector3.Length(), 1f, 1.5f));
		vector5 *= Math.Clamp(vector2.Length(), 1f, 1.15f);
		vector6 *= Math.Clamp(vector3.Length(), 1f, 1.15f);
		return new Matrix3x2(vector5.X, vector5.Y, vector6.X, vector6.Y, vector7.X, vector7.Y);
	}

	[CompilerGenerated]
	internal static Vector2 smethod_3790(Vector3 P_0, ref Struct347 P_1)
	{
		return new Vector2((0f - (P_0.X - P_1.vector3.X * P_0.Z)) * P_1.@float, (0f - (P_0.Y - P_1.vector3.Y * P_0.Z)) * P_1.float_0) / (P_1.vector3_0.Z * P_1.float_0);
	}
}
