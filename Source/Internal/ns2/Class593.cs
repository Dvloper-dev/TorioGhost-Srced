using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class593
{
	internal struct Struct232
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;

		public float float_1;
	}

	internal struct Struct233
	{
		public float @float;

		public Vector2 vector2;

		public Vector2 vector2_0;

		public float float_0;

		public Struct233(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
		{
			@float = P_0;
			vector2 = new Vector2(P_1, P_2);
			vector2_0 = new Vector2(P_3, P_4);
			float_0 = P_5;
		}
	}

	[CompilerGenerated]
	internal sealed class Class594
	{
		public float @float;

		public float float_0;

		public float float_1;

		public float float_2;

		public int @int;

		public Vector3 vector3;

		public Vector3 vector3_0;

		public Matrix4x4 matrix4x4;

		internal (Vector3 U, Vector3 V) method_1513(float P_0)
		{
			float num = Math.Clamp(P_0 / 1.04f, 0f, 1f);
			float num2 = num * num;
			float x = (@float - float_0 * num2) * (MathF.PI / 180f);
			float x2 = (float_1 + float_2 * num2) * (MathF.PI / 180f);
			return (U: new Vector3((float)@int * MathF.Cos(x) * MathF.Cos(x2), MathF.Sin(x2), (0f - MathF.Sin(x)) * MathF.Cos(x2)), V: new Vector3((float)(-@int) * MathF.Cos(x) * MathF.Sin(x2), MathF.Cos(x2), MathF.Sin(x) * MathF.Sin(x2)));
		}

		internal Vector3 method_1514(Vector2 P_0, float P_1 = 0f)
		{
			var (vector, vector2) = method_1513(P_0.X);
			return vector3 + Vector3.TransformNormal(vector3_0 + (vector * P_0.X + vector2 * P_0.Y) * 1.2f - Vector3.UnitZ * P_1, matrix4x4);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct234
	{
		public Vector3[,] array;

		public Vector3[,] array_0;

		public Vector4[,] array_1;

		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct235
	{
		public float @float;
	}

	internal static readonly Vector2 vector2 = new Vector2(0f, 0f);

	internal static readonly Vector2 vector2_0 = new Vector2(0.17f, 0.09f);

	internal static readonly Vector2 vector2_1 = new Vector2(0.37f, 0.4f);

	internal static readonly Struct233[] array = new Struct233[6]
	{
		new Struct233(1f, 0.74f, 0.64f, 1.04f, 0.3f, 0.017f),
		new Struct233(1f, 0.8f, 0.36f, 0.95f, -0.12f, 0.014f),
		new Struct233(1f, 0.64f, 0.12f, 0.72f, -0.42f, 0.013f),
		new Struct233(1f, 0.44f, 0.02f, 0.45f, -0.56f, 0.012f),
		new Struct233(0.5f, 0.22f, -0.16f, 0.21f, -0.5f, 0.007f),
		new Struct233(0f, 0.02f, -0.14f, 0.02f, -0.32f, 0f)
	};

	internal const float @float = 1.2f;

	internal const int @int = 8;

	internal const int int_0 = 9;

	internal const float float_0 = 0.17f;

	internal const float float_1 = 0.055f;

	internal static readonly Vector3 vector3 = new Vector3(0.03f, -0.15f, -0.125f);

	internal static readonly Vector4 vector4 = new Vector4(0.34f, 0.035f, 0.075f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.86f, 0.17f, 0.07f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.27f, 0.095f, 0.11f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.86f, 0.78f, 0.66f, 1f);

	internal static readonly List<Struct232> list_1 = new List<Struct232>(96);

	internal static readonly Random random = new Random();

	internal static double @double;

	internal static double double_0 = -1.0;

	internal static double double_1;

	internal const float float_2 = 22f;

	internal const float float_3 = 0.3f;

	internal const float float_4 = -10f;

	internal const float float_5 = 1.8f;

	internal const double double_2 = 0.75;

	internal static bool @bool;

	internal static float float_6 = 0.6f;

	internal static float float_7 = 22f;

	[ThreadStatic]
	internal static Vector3[,]? array_0;

	[ThreadStatic]
	internal static Vector3[,]? array_1;

	[ThreadStatic]
	internal static Vector4[,]? array_2;

	public static void smethod_2713(List<Struct316> P_0, List<Struct228> P_1, double P_2, float P_3, bool P_4, Vector3 P_5, Matrix4x4 P_6, Func<Vector3, Vector3> P_7, bool P_8 = true)
	{
		double num = ((!P_8 || double_0 < 0.0) ? 0.0 : Math.Clamp(P_2 - double_0, 0.0, 0.1));
		if (P_8)
		{
			double_0 = P_2;
		}
		@bool = !P_8;
		float num2 = (P_4 ? 1.4f : ((P_3 > 0.8f) ? 0.9f : 0.6f));
		float num3 = (P_4 ? 40f : ((P_3 > 0.8f) ? 30f : 22f));
		float num4 = (float)(1.0 - Math.Exp((0.0 - num) * 4.0));
		float_6 += (num2 - float_6) * num4;
		float_7 += (num3 - float_7) * num4;
		@double += num * (double)float_6 * 2.0 * Math.PI;
		double num5 = (P_8 ? @double : (P_2 * 2.0 * Math.PI * 0.6));
		float num6 = smethod_2723(num5);
		float num7 = smethod_2723(num5 - 0.75);
		float num8 = (P_8 ? float_7 : 22f);
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_2714(P_0, i, 22f + 0.3f * num8 * num6, -10f + 1.8f * num8 * num7, 6f + 4f * num6, (float)num5, num8, P_2, P_5, P_6, P_7, num);
		}
		int num9 = list_1.Count - 1;
		while (P_8 && num9 >= 0)
		{
			Struct232 value = list_1[num9];
			value.@float += (float)num;
			if (value.@float >= value.float_0)
			{
				list_1.RemoveAt(num9);
			}
			else
			{
				value.vector3_0.Y += 0.25f * (float)num;
				value.vector3 += value.vector3_0 * (float)num;
				list_1[num9] = value;
			}
			num9--;
		}
	}

	internal static void smethod_2714(List<Struct316> P_0, int P_1, float P_2, float P_3, float P_4, float P_5, float P_6, double P_7, Vector3 P_8, Matrix4x4 P_9, Func<Vector3, Vector3> P_10, double P_11)
	{
		Class594 CS_0024_003C_003E8__locals23 = new Class594();
		CS_0024_003C_003E8__locals23.@float = P_2;
		CS_0024_003C_003E8__locals23.float_1 = P_4;
		CS_0024_003C_003E8__locals23.@int = P_1;
		CS_0024_003C_003E8__locals23.vector3 = P_8;
		CS_0024_003C_003E8__locals23.matrix4x4 = P_9;
		CS_0024_003C_003E8__locals23.vector3_0 = vector3 * new Vector3(CS_0024_003C_003E8__locals23.@int, 1f, 1f);
		float num = P_6 / 22f;
		CS_0024_003C_003E8__locals23.float_0 = CS_0024_003C_003E8__locals23.@float - P_3;
		CS_0024_003C_003E8__locals23.float_2 = 10f * num * MathF.Sin(P_5 - 1.7f);
		List<List<Vector3>> list = new List<List<Vector3>>();
		for (int i = 0; i + 1 < Class593.array.Length; i++)
		{
			list.Add(smethod_2718(P_0, i, num, P_5, delegate(Vector2 vector2, float num8)
			{
				var (vector3, vector4) = CS_0024_003C_003E8__locals23.method_1513(vector2.X);
				return CS_0024_003C_003E8__locals23.vector3 + Vector3.TransformNormal(CS_0024_003C_003E8__locals23.vector3_0 + (vector3 * vector2.X + vector4 * vector2.Y) * 1.2f - Vector3.UnitZ * num8, CS_0024_003C_003E8__locals23.matrix4x4);
			}));
		}
		Vector3[] array = new Vector3[9];
		float[] array2 = new float[9];
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			float num3 = (float)num2 / ((float)array.Length - 1f);
			array[num2] = CS_0024_003C_003E8__locals23.method_1514(smethod_2716(num3));
			array2[num2] = 0.036f - 0.016f * num3 + 0.005f * MathF.Exp(-60f * (num3 - 0.5f) * (num3 - 0.5f));
		}
		MathHelper.smethod_2966(P_0, array, array2, vector4_1, 8);
		MathHelper.smethod_2951(P_0, array[0], new Vector3(0.04f, 0.05f, 0.03f), vector4_1, 6, 10);
		MathHelper.smethod_2951(P_0, array[^1], new Vector3(0.027f), vector4_1, 6, 10);
		Struct233[] array3 = Class593.array;
		for (int num4 = 0; num4 < array3.Length; num4++)
		{
			Struct233 rib = array3[num4];
			if (!(rib.float_0 <= 0f))
			{
				Vector3[] array4 = new Vector3[10];
				float[] array5 = new float[10];
				for (int num5 = 0; num5 <= 9; num5++)
				{
					float num6 = (float)num5 / 9f;
					array4[num5] = CS_0024_003C_003E8__locals23.method_1514(smethod_2717(in rib, num6));
					float num7 = ((rib.@float == 1f) ? (0.0035f * MathF.Exp(-220f * (num6 - 0.42f) * (num6 - 0.42f))) : 0f);
					array5[num5] = rib.float_0 * (1f - 0.62f * num6) + num7;
				}
				MathHelper.smethod_2966(P_0, array4, array5, vector4_1, 6);
				if (rib.@float == 1f)
				{
					Vector2 vector = Vector2.Normalize(rib.vector2_0 - rib.vector2);
					smethod_2719(P_0, CS_0024_003C_003E8__locals23.method_1514(rib.vector2_0 - vector * 0.03f), CS_0024_003C_003E8__locals23.method_1514(rib.vector2_0 + vector * 0.015f), CS_0024_003C_003E8__locals23.method_1514(rib.vector2_0 + vector * 0.032f - new Vector2(0.016f, 0f)), rib.float_0 * 0.8f);
				}
			}
		}
		smethod_2719(P_0, CS_0024_003C_003E8__locals23.method_1514(vector2_1), CS_0024_003C_003E8__locals23.method_1514(vector2_1 + new Vector2(-0.015f, 0.085f)), CS_0024_003C_003E8__locals23.method_1514(vector2_1 + new Vector2(0.045f, 0.135f)), 0.019f);
		if (@bool)
		{
			smethod_2720(P_0, list, P_7, CS_0024_003C_003E8__locals23.@int);
		}
		double_1 += P_11 * 3.0;
		while (P_11 > 0.0 && double_1 >= 1.0 && list_1.Count < 48)
		{
			double_1 -= 1.0;
			List<Vector3> list2 = list[random.Next(list.Count)];
			list_1.Add(new Struct232
			{
				vector3 = P_10(list2[random.Next(list2.Count)]),
				vector3_0 = new Vector3((float)(random.NextDouble() - 0.5) * 0.25f, 0.2f + (float)random.NextDouble() * 0.25f, (float)(random.NextDouble() - 0.5) * 0.25f),
				float_0 = 0.9f + (float)random.NextDouble() * 0.9f,
				float_1 = (float)random.NextDouble() * 10f
			});
		}
		if (double_1 > 3.0)
		{
			double_1 = 3.0;
		}
	}

	internal static Vector2 smethod_2715(Vector2 P_0, Vector2 P_1, Vector2 P_2, float P_3)
	{
		return P_0 * ((1f - P_3) * (1f - P_3)) + P_1 * (2f * P_3 * (1f - P_3)) + P_2 * (P_3 * P_3);
	}

	internal static Vector2 smethod_2716(float P_0)
	{
		return smethod_2715(vector2, vector2_0 * 2f - (vector2 + vector2_1) * 0.5f, vector2_1, P_0);
	}

	internal static Vector2 smethod_2717(in Struct233 rib, float P_1)
	{
		return smethod_2715(smethod_2716(rib.@float), rib.vector2, rib.vector2_0, P_1);
	}

	internal static List<Vector3> smethod_2718(List<Struct316> P_0, int P_1, float P_2, float P_3, Func<Vector2, float, Vector3> P_4)
	{
		Struct234 @struct = default(Struct234);
		@struct.list_1 = P_0;
		@struct.array = array_0 ?? (array_0 = new Vector3[9, 10]);
		@struct.array_0 = array_1 ?? (array_1 = new Vector3[9, 10]);
		@struct.array_1 = array_2 ?? (array_2 = new Vector4[9, 10]);
		Struct233 rib = array[P_1];
		Struct233 rib2 = array[P_1 + 1];
		Vector2 vector = smethod_2716(rib.@float);
		Vector2 vector2 = smethod_2716(rib2.@float);
		float num = 0.055f * (0.75f + 0.35f * MathF.Min(1.6f, P_2) * MathF.Sin(P_3 - 0.5f));
		for (int i = 0; i <= 8; i++)
		{
			float num2 = (float)i / 8f;
			float num3 = MathF.Max(0f, MathF.Sin(MathF.PI * num2));
			Vector2 vector3 = smethod_2716(rib.@float + (rib2.@float - rib.@float) * num2);
			for (int j = 0; j <= 9; j++)
			{
				float num4 = (float)j / 9f;
				float num5 = num4 * (1f - 0.17f * MathF.Pow(num3, 0.8f) * num4);
				Vector2 arg = vector3 + Vector2.Lerp(smethod_2717(in rib, num5) - vector, smethod_2717(in rib2, num5) - vector2, num2);
				@struct.array[i, j] = P_4(arg, num * num3 * MathF.Sin(MathF.PI * MathF.Pow(num4, 0.8f) * 0.85f));
				float num6 = MathF.Pow(num3, 0.6f);
				float num7 = 0.06f * MathF.Cos(num2 * MathF.PI * 6f) * num4 * num3;
				float num8 = 0.72f + 0.36f * num6 + num7;
				if (j == 9)
				{
					num8 *= 0.62f;
				}
				Vector4 vector4 = Vector4.Lerp(Class593.vector4, vector4_0, MathF.Pow(num4, 1.5f) * (0.45f + 0.55f * num6)) * num8;
				Vector4[,] obj = @struct.array_1;
				int num9 = i;
				int num10 = j;
				Vector4 vector5 = vector4;
				vector5.W = 1f;
				obj[num9, num10] = vector5;
			}
		}
		for (int k = 0; k <= 8; k++)
		{
			for (int l = 0; l <= 9; l++)
			{
				int num11 = Math.Max(l, 1);
				Vector3 vector6 = @struct.array[Math.Min(k + 1, 8), num11] - @struct.array[Math.Max(k - 1, 0), num11];
				Vector3 vector7 = @struct.array[k, Math.Min(l + 1, 9)] - @struct.array[k, Math.Max(l - 1, 0)];
				Vector3 value = Vector3.Cross(vector6, vector7);
				@struct.array_0[k, l] = ((value.LengthSquared() > 1E-12f) ? Vector3.Normalize(value) : Vector3.UnitZ);
			}
		}
		for (int m = 0; m < 8; m++)
		{
			for (int n = 0; n < 9; n++)
			{
				smethod_2724(m, n, m + 1, n + 1, m, n + 1, ref @struct);
				smethod_2724(m, n, m + 1, n, m + 1, n + 1, ref @struct);
			}
		}
		List<Vector3> list = new List<Vector3>(9);
		for (int num12 = 0; num12 <= 8; num12++)
		{
			list.Add(@struct.array[num12, 9]);
		}
		return list;
	}

	internal static void smethod_2719(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, float P_4)
	{
		Vector3[] array = new Vector3[6];
		float[] array2 = new float[6];
		for (int i = 0; i <= 5; i++)
		{
			float num = (float)i / 5f;
			array[i] = P_1 * ((1f - num) * (1f - num)) + P_2 * (2f * num * (1f - num)) + P_3 * (num * num);
			array2[i] = MathF.Max(0.0008f, P_4 * (1f - num));
		}
		MathHelper.smethod_2966(P_0, array, array2, vector4_2, 6);
	}

	internal static void smethod_2720(List<Struct316> P_0, List<List<Vector3>> P_1, double P_2, int P_3)
	{
		Struct235 @struct = default(Struct235);
		for (int i = 0; i < 8; i++)
		{
			@struct.@float = (float)i * 12.9898f + ((P_3 > 0) ? 78.233f : 0f);
			float num = 0.9f + 0.7f * smethod_2726(1f, ref @struct);
			float num2 = (float)((P_2 + (double)(smethod_2726(2f, ref @struct) * num)) % (double)num);
			float num3 = num2 / num;
			List<Vector3> list = P_1[(int)(smethod_2726(3f, ref @struct) * (float)P_1.Count) % P_1.Count];
			Vector3 vector = list[(int)(smethod_2726(4f, ref @struct) * (float)list.Count) % list.Count] + new Vector3((smethod_2726(5f, ref @struct) - 0.5f) * 0.15f * num2, (0.08f + 0.12f * smethod_2726(6f, ref @struct)) * num2 + 0.12f * num2 * num2, (smethod_2726(7f, ref @struct) - 0.5f) * 0.15f * num2);
			float w = (1f - num3) * 0.95f;
			Vector4 vector2 = Vector4.Lerp(new Vector4(1f, 0.85f, 0.35f, w), new Vector4(1f, 0.25f, 0.05f, w), num3);
			float num4 = 0.012f + 0.008f * (1f - num3);
			Vector3 vector3 = new Vector3(num4, 0f, 0f);
			Vector3 vector4 = new Vector3(0f, num4, 0f);
			Vector3 vector5 = new Vector3(0f, 0f, num4);
			Class591.smethod_2704(P_0, vector + vector4, vector + vector3, vector - vector4, Vector3.UnitZ, vector2, false);
			Class591.smethod_2704(P_0, vector + vector4, vector - vector3, vector - vector4, Vector3.UnitZ, vector2, false);
			Class591.smethod_2704(P_0, vector + vector4, vector + vector5, vector - vector4, Vector3.UnitX, vector2, false);
			Class591.smethod_2704(P_0, vector + vector4, vector - vector5, vector - vector4, Vector3.UnitX, vector2, false);
		}
	}

	public static void smethod_2721(List<Struct229> P_0)
	{
		foreach (Struct232 item in list_1)
		{
			float num = item.@float / item.float_0;
			float num2 = (1f - num) * (0.6f + 0.4f * (float)Math.Sin(item.@float * 20f + item.float_1));
			if (!(num2 <= 0.02f))
			{
				Vector4 vector = Vector4.Lerp(new Vector4(1f, 0.85f, 0.35f, num2), new Vector4(1f, 0.25f, 0.05f, num2), num);
				P_0.Add(new Struct229(item.vector3, vector, 1.4f + 2.4f * num2, false));
			}
		}
	}

	public static void smethod_2722()
	{
		list_1.Clear();
	}

	[CompilerGenerated]
	internal static float smethod_2723(double P_0)
	{
		float x = (float)Math.Sin(P_0);
		return 0.5f + 0.5f * (float)MathF.Sign(x) * MathF.Pow(MathF.Abs(x), 0.7f);
	}

	[CompilerGenerated]
	internal static void smethod_2724(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5, ref Struct234 P_6)
	{
		Vector3 vector = P_6.array[P_0, P_1];
		Vector3 vector2 = P_6.array[P_2, P_3];
		Vector3 vector3 = P_6.array[P_4, P_5];
		if (!(Vector3.Cross(vector2 - vector, vector3 - vector).LengthSquared() < 1E-14f))
		{
			Vector3 vector4 = P_6.array_0[P_0, P_1];
			Vector3 vector5 = P_6.array_0[P_2, P_3];
			Vector3 vector6 = P_6.array_0[P_4, P_5];
			Vector3 vector7 = Vector3.Normalize(vector4 + vector5 + vector6);
			Vector4 vector8 = (P_6.array_1[P_0, P_1] + P_6.array_1[P_2, P_3] + P_6.array_1[P_4, P_5]) / 3f;
			Vector3 vector3_ = new Vector3(smethod_2725(P_6.array_1[P_0, P_1]), smethod_2725(P_6.array_1[P_2, P_3]), smethod_2725(P_6.array_1[P_4, P_5])) / smethod_2725(vector8);
			Vector3 vector9 = (vector + vector2 + vector3) / 3f;
			P_6.list_1.Add(new Struct316
			{
				vector3 = vector,
				vector3_0 = vector2,
				vector3_1 = vector3,
				vector3_2 = vector9 - vector7 * 0.05f,
				vector3_3 = vector7,
				vector3_4 = vector4,
				vector3_5 = vector5,
				vector3_6 = vector6,
				vector3_7 = vector3_,
				vector4 = vector8,
				bool_1 = true,
				@float = 0.6f
			});
			P_6.list_1.Add(new Struct316
			{
				vector3 = vector,
				vector3_0 = vector3,
				vector3_1 = vector2,
				vector3_2 = vector9 + vector7 * 0.05f,
				vector3_3 = -vector7,
				vector3_4 = -vector4,
				vector3_5 = -vector6,
				vector3_6 = -vector5,
				vector3_7 = new Vector3(vector3_.X, vector3_.Z, vector3_.Y),
				vector4 = vector8,
				bool_1 = true,
				@float = 0.6f
			});
		}
	}

	[CompilerGenerated]
	internal static float smethod_2725(Vector4 P_0)
	{
		return P_0.X + P_0.Y + P_0.Z;
	}

	[CompilerGenerated]
	internal static float smethod_2726(float P_0, ref Struct235 P_1)
	{
		return MathF.Abs(MathF.Sin(P_1.@float + P_0) * 43758.547f) % 1f;
	}
}
