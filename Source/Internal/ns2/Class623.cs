using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;
using ns4;

namespace ns2;

internal static class Class623
{
	internal struct Struct270
	{
		public Vector3 vector3;

		public float @float;

		public bool @bool;

		public double @double;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct271
	{
		public Vector3 vector3;

		public bool @bool;

		public Matrix4x4 matrix4x4;
	}

	internal const float @float = 0.42f;

	internal const float float_0 = 0.12f;

	internal const double @double = 6.0;

	internal const int @int = 48;

	internal static readonly List<Struct270> list_1 = new List<Struct270>(48);

	internal static Vector3 vector3;

	internal static bool @bool;

	internal static bool bool_0;

	internal static float float_1;

	internal static double double_0;

	public static void smethod_2896()
	{
		list_1.Clear();
		@bool = false;
	}

	public static void smethod_2897(Vector3 P_0, float P_1, double P_2)
	{
		for (int num = list_1.Count - 1; num >= 0; num--)
		{
			if (P_2 - list_1[num].@double > 6.0)
			{
				list_1.RemoveAt(num);
			}
		}
		if (MathF.Abs(P_0.Y - float_1) > 0.02f)
		{
			float_1 = P_0.Y;
			double_0 = P_2;
		}
		bool flag = P_2 - double_0 > 0.12;
		if (!@bool)
		{
			Class623.vector3 = P_0;
			@bool = true;
			return;
		}
		Vector2 vector = new Vector2(P_0.X - Class623.vector3.X, P_0.Z - Class623.vector3.Z);
		if (vector.Length() > 3f)
		{
			Class623.vector3 = P_0;
		}
		else
		{
			if (vector.Length() < 0.42f)
			{
				return;
			}
			Class623.vector3 = P_0;
			if (!flag)
			{
				return;
			}
			float num2 = MathF.Atan2(0f - vector.X, vector.Y) * (180f / MathF.PI);
			double num3 = (double)num2 * (Math.PI / 180.0);
			Vector3 vector2 = new Vector3((float)(0.0 - Math.Cos(num3)), 0f, (float)(0.0 - Math.Sin(num3)));
			bool_0 = !bool_0;
			Vector3 vector3 = new Vector3(P_0.X, P_0.Y + 0.012f, P_0.Z) + vector2 * (bool_0 ? (-0.12f) : 0.12f);
			if (smethod_2898(vector3, P_0.Y))
			{
				if (list_1.Count >= 48)
				{
					list_1.RemoveAt(0);
				}
				list_1.Add(new Struct270
				{
					vector3 = vector3,
					@float = num2,
					@bool = bool_0,
					@double = P_2
				});
			}
		}
	}

	internal static bool smethod_2898(Vector3 P_0, float P_1)
	{
		(int, int, int) tuple = ((int)MathF.Floor(P_0.X), (int)MathF.Floor(P_1 - 0.01f), (int)MathF.Floor(P_0.Z));
		try
		{
			if (!ClientCore.smethod_434(new(int, int, int)[1] { tuple }).TryGetValue(tuple, out (string, ulong) value) || string.IsNullOrEmpty(value.Item1))
			{
				return true;
			}
			return (Class960.smethod_4567(value.Item1) & Enum48.enum48_1) == 0;
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1504(), 69, StringDecryptor.Decode_1505());
			return true;
		}
	}

	public static void smethod_2899(List<Struct316> P_0, Enum23 P_1, in RenderHelper.Struct318 place, double P_3)
	{
		foreach (Struct270 item in list_1)
		{
			float num = (float)((P_3 - item.@double) / 6.0);
			float num2 = 0.85f * (1f - num * num);
			if (!(num2 <= 0.02f))
			{
				Vector3 vector = item.vector3 - place.vector3;
				Vector3 vector2 = new Vector3(Vector3.Dot(vector, place.vector3_0), vector.Y, Vector3.Dot(vector, place.vector3_1));
				double num3 = Math.Atan2(0f - place.vector3_1.X, place.vector3_1.Z) * (180.0 / Math.PI);
				Matrix4x4 matrix4x = Matrix4x4.CreateRotationY((float)(((double)item.@float - num3) * (Math.PI / 180.0)));
				smethod_2900(P_0, P_1, vector2, matrix4x, num2, item.@bool);
			}
		}
	}

	public static void smethod_2900(List<Struct316> P_0, Enum23 P_1, Vector3 P_2, Matrix4x4 P_3, float P_4, bool P_5)
	{
		Struct271 @struct = default(Struct271);
		@struct.vector3 = P_2;
		@struct.@bool = P_5;
		@struct.matrix4x4 = P_3;
		switch (P_1)
		{
		case Enum23.enum23_0:
		{
			Vector4 vector2 = new Vector4(1f, 0.62f, 0.12f, P_4);
			Class624.smethod_2902(P_0, new Vector3[8]
			{
				smethod_2901(0f, -0.07f, ref @struct),
				smethod_2901(0.03f, -0.02f, ref @struct),
				smethod_2901(0.085f, 0.075f, ref @struct),
				smethod_2901(0.03f, 0.05f, ref @struct),
				smethod_2901(0f, 0.1f, ref @struct),
				smethod_2901(-0.03f, 0.05f, ref @struct),
				smethod_2901(-0.085f, 0.075f, ref @struct),
				smethod_2901(-0.03f, -0.02f, ref @struct)
			}, vector2);
			break;
		}
		case Enum23.enum23_1:
		{
			Vector4 vector = new Vector4(0.95f, 0.55f, 0.7f, P_4);
			Class624.smethod_2903(P_0, smethod_2901(0f, -0.01f, ref @struct), 0.038f, 0.032f, vector);
			Class624.smethod_2903(P_0, smethod_2901(-0.045f, 0.035f, ref @struct), 0.015f, 0.017f, vector, 8);
			Class624.smethod_2903(P_0, smethod_2901(-0.016f, 0.058f, ref @struct), 0.015f, 0.017f, vector, 8);
			Class624.smethod_2903(P_0, smethod_2901(0.016f, 0.058f, ref @struct), 0.015f, 0.017f, vector, 8);
			Class624.smethod_2903(P_0, smethod_2901(0.045f, 0.035f, ref @struct), 0.015f, 0.017f, vector, 8);
			break;
		}
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2901(float P_0, float P_1, ref Struct271 P_2)
	{
		return P_2.vector3 + Vector3.Transform(new Vector3(P_2.@bool ? (0f - P_0) : P_0, 0f, P_1), P_2.matrix4x4);
	}
}
