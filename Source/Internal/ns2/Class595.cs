using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class595
{
	internal struct Struct236
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;

		public float float_1;
	}

	internal sealed class Class596
	{
		public Vector2[] array;

		public float[] array_0;

		public float @float;

		public Class596(Vector2[] P_0, float[] P_1)
		{
			this.array = smethod_2740(P_0, 3);
			array_0 = P_1;
			Vector2[] array = this.array;
			foreach (Vector2 vector in array)
			{
				@float = MathF.Max(@float, vector.Length());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class597
	{
		public Class596 class596;

		public float @float;

		public float float_0;

		public Vector3 vector3;

		public int @int;

		public Vector3 vector3_0;

		public Matrix4x4 matrix4x4;

		public double @double;

		public Vector2[] array;

		public int int_0;

		internal Vector3 method_1515(Vector2 P_0)
		{
			float num = Math.Clamp(P_0.Length() / class596.@float, 0f, 1.1f);
			float x = (@float + (float_0 - @float) * num * num) * (MathF.PI / 180f);
			float num2 = 0.035f * MathF.Sin(MathF.PI * MathF.Min(1f, num));
			Vector3 normal = vector3 + new Vector3((float)@int * MathF.Cos(x), 0f, 0f - MathF.Sin(x)) * (P_0.X * 1f) + Vector3.UnitY * (P_0.Y * 1f) + Vector3.UnitZ * num2;
			return vector3_0 + Vector3.TransformNormal(normal, matrix4x4);
		}

		internal Vector3 method_1516(Vector2 P_0, float P_1)
		{
			Vector3 value = ((P_1 < 0.5f) ? Vector3.Lerp(Class595.vector3_0, vector3_1, P_1 * 2f) : Vector3.Lerp(vector3_1, vector3_2, P_1 * 2f - 1f));
			float num = MathF.Max(0f, (float)Math.Sin((double)P_0.X * 5.0 + (double)P_0.Y * 7.0 - @double * 1.4));
			return Vector3.Lerp(value, Vector3.One, 0.45f * num * num * num);
		}

		internal Vector2 method_1517(int P_0, float P_1)
		{
			Vector2 vector = array[(P_0 + 1) % int_0] - array[(P_0 - 1 + int_0) % int_0];
			Vector2 vector2 = Vector2.Normalize(new Vector2(0f - vector.Y, vector.X));
			if (Vector2.Dot(vector2, array[P_0] - smethod_2735(array)) < 0f)
			{
				vector2 = -vector2;
			}
			return array[P_0] + vector2 * P_1;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct237
	{
		public float @float;
	}

	internal static readonly Class596 class596 = new Class596(new Vector2[12]
	{
		new Vector2(0f, 0f),
		new Vector2(0.07f, 0.24f),
		new Vector2(0.21f, 0.5f),
		new Vector2(0.42f, 0.71f),
		new Vector2(0.66f, 0.82f),
		new Vector2(0.83f, 0.8f),
		new Vector2(0.85f, 0.67f),
		new Vector2(0.76f, 0.52f),
		new Vector2(0.7f, 0.37f),
		new Vector2(0.55f, 0.22f),
		new Vector2(0.34f, 0.09f),
		new Vector2(0.14f, 0.015f)
	}, new float[6] { 0.25f, 0.36f, 0.47f, 0.57f, 0.66f, 0.76f });

	internal static readonly Class596 class596_0 = new Class596(new Vector2[11]
	{
		new Vector2(0f, 0f),
		new Vector2(0.14f, -0.02f),
		new Vector2(0.31f, -0.07f),
		new Vector2(0.45f, -0.18f),
		new Vector2(0.5f, -0.32f),
		new Vector2(0.44f, -0.44f),
		new Vector2(0.37f, -0.53f),
		new Vector2(0.35f, -0.7f),
		new Vector2(0.27f, -0.58f),
		new Vector2(0.18f, -0.41f),
		new Vector2(0.08f, -0.2f)
	}, new float[5] { 0.27f, 0.38f, 0.49f, 0.63f, 0.74f });

	internal const int @int = 5;

	internal const float @float = 1f;

	internal static readonly Vector3 vector3 = new Vector3(0.035f, -0.27f, -0.135f);

	internal static readonly Vector3 vector3_0 = new Vector3(1f, 0.8f, 0.93f);

	internal static readonly Vector3 vector3_1 = new Vector3(0.95f, 0.45f, 0.86f);

	internal static readonly Vector3 vector3_2 = new Vector3(0.5f, 0.55f, 1f);

	internal static readonly Vector4 vector4 = new Vector4(1f, 0.86f, 0.97f, 1f);

	internal static readonly List<Struct236> list_1 = new List<Struct236>(96);

	internal static readonly Random random = new Random();

	internal static double @double;

	internal static double double_0 = -1.0;

	internal static double double_1;

	internal static float float_0 = 1.6f;

	internal static float float_1 = 18f;

	public static void smethod_2727(List<Struct316> P_0, List<Struct228> P_1, double P_2, float P_3, bool P_4, Vector3 P_5, Matrix4x4 P_6, Func<Vector3, Vector3> P_7, bool P_8 = true)
	{
		double num = ((!P_8 || double_0 < 0.0) ? 0.0 : Math.Clamp(P_2 - double_0, 0.0, 0.1));
		if (P_8)
		{
			double_0 = P_2;
		}
		float num2 = (P_4 ? 5.5f : ((P_3 > 0.8f) ? 3.4f : 1.6f));
		float num3 = (P_4 ? 38f : ((P_3 > 0.8f) ? 27f : 18f));
		float num4 = (float)(1.0 - Math.Exp((0.0 - num) * 4.0));
		float_0 += (num2 - float_0) * num4;
		float_1 += (num3 - float_1) * num4;
		@double += num * (double)float_0 * 2.0 * Math.PI;
		double num5 = (P_8 ? @double : (P_2 * 2.0 * Math.PI * 1.6));
		float num6 = (P_8 ? float_1 : 18f);
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_2728(P_0, class596, i, 14f + num6 * smethod_2741(num5), 10f + 1.5f * num6 * smethod_2741(num5 - 0.7), 0f, P_2, P_5, P_6, P_7, num, 0.65, P_8);
			smethod_2728(P_0, class596_0, i, 12f + 0.8f * num6 * smethod_2741(num5 - 0.5), 8f + 1.25f * num6 * smethod_2741(num5 - 1.3), 0.012f, P_2, P_5, P_6, P_7, num, 0.35, P_8);
		}
		if (P_8)
		{
			smethod_2737(num);
		}
	}

	internal static void smethod_2728(List<Struct316> P_0, Class596 P_1, int P_2, float P_3, float P_4, float P_5, double P_6, Vector3 P_7, Matrix4x4 P_8, Func<Vector3, Vector3> P_9, double P_10, double P_11, bool P_12)
	{
		Class597 CS_0024_003C_003E8__locals81 = new Class597();
		CS_0024_003C_003E8__locals81.class596 = P_1;
		CS_0024_003C_003E8__locals81.@float = P_3;
		CS_0024_003C_003E8__locals81.float_0 = P_4;
		CS_0024_003C_003E8__locals81.@int = P_2;
		CS_0024_003C_003E8__locals81.vector3_0 = P_7;
		CS_0024_003C_003E8__locals81.matrix4x4 = P_8;
		CS_0024_003C_003E8__locals81.@double = P_6;
		CS_0024_003C_003E8__locals81.vector3 = new Vector3((float)CS_0024_003C_003E8__locals81.@int * Class595.vector3.X, Class595.vector3.Y, Class595.vector3.Z - P_5);
		CS_0024_003C_003E8__locals81.array = CS_0024_003C_003E8__locals81.class596.array;
		CS_0024_003C_003E8__locals81.int_0 = CS_0024_003C_003E8__locals81.array.Length;
		Vector3[,] array = new Vector3[CS_0024_003C_003E8__locals81.int_0, 6];
		Vector3[,] array2 = new Vector3[CS_0024_003C_003E8__locals81.int_0, 6];
		for (int i = 0; i < CS_0024_003C_003E8__locals81.int_0; i++)
		{
			for (int j = 0; j <= 5; j++)
			{
				float num = (float)j / 5f;
				array[i, j] = CS_0024_003C_003E8__locals81.method_1515(CS_0024_003C_003E8__locals81.array[i] * num);
				array2[i, j] = CS_0024_003C_003E8__locals81.method_1516(CS_0024_003C_003E8__locals81.array[i] * num, num);
			}
		}
		for (int k = 0; k < CS_0024_003C_003E8__locals81.int_0; k++)
		{
			int num2 = (k + 1) % CS_0024_003C_003E8__locals81.int_0;
			for (int l = 0; l < 5; l++)
			{
				float num3 = ((float)l + 0.5f) / 5f;
				float num4 = 0.3f + 0.1f * MathF.Pow(1f - num3, 2f) + 0.36f * num3 * num3 * num3;
				smethod_2729(P_0, array[k, l], array[k, l + 1], array[num2, l + 1], array2[k, l], array2[k, l + 1], array2[num2, l + 1], num4);
				smethod_2729(P_0, array[k, l], array[num2, l + 1], array[num2, l], array2[k, l], array2[num2, l + 1], array2[num2, l], num4);
			}
		}
		Vector4 vector = new Vector4(Vector3.Lerp(vector3_1, Vector3.One, 0.35f), 0.5f);
		for (int m = 2; m < CS_0024_003C_003E8__locals81.int_0 - 2; m++)
		{
			Vector3 vector2 = array[m, 5];
			Vector3 vector3 = CS_0024_003C_003E8__locals81.method_1515(CS_0024_003C_003E8__locals81.method_1517(m, 0.055f));
			Vector3 vector4 = array[m + 1, 5];
			Vector3 vector5 = CS_0024_003C_003E8__locals81.method_1515(CS_0024_003C_003E8__locals81.method_1517(m + 1, 0.055f));
			int count = P_0.Count;
			Vector3 vector6 = Vector3.Normalize(Vector3.Cross(vector3 - vector2, vector4 - vector2));
			Class591.smethod_2704(P_0, vector2, vector4, vector3, vector6, vector, false);
			Class591.smethod_2704(P_0, vector4, vector3, vector5, vector6, vector, false);
			Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
			int num5 = count;
			Span<Struct316> span2 = span.Slice(num5, span.Length - num5);
			span2[0].vector3_8 = new Vector3(1f, 1f, 0f);
			span2[1].vector3_8 = new Vector3(1f, 0f, 1f);
			span2[2].vector3_8 = (span2[3].vector3_8 = new Vector3(1f, 0f, 0f));
		}
		Vector3[] array3 = new Vector3[CS_0024_003C_003E8__locals81.int_0 + 1];
		float[] array4 = new float[CS_0024_003C_003E8__locals81.int_0 + 1];
		for (int n = 0; n <= CS_0024_003C_003E8__locals81.int_0; n++)
		{
			array3[n] = CS_0024_003C_003E8__locals81.method_1515(CS_0024_003C_003E8__locals81.array[n % CS_0024_003C_003E8__locals81.int_0]);
			array4[n] = 0.0065f;
		}
		smethod_2730(P_0, array3, array4);
		float[] array_ = CS_0024_003C_003E8__locals81.class596.array_0;
		foreach (float num6 in array_)
		{
			Vector2 vector7 = smethod_2734(CS_0024_003C_003E8__locals81.array, num6);
			Vector2 vector8 = vector7 * 0.5f + new Vector2(0f - vector7.Y, vector7.X) * ((0.5f - num6) * 0.35f);
			smethod_2732(P_0, delegate(Vector2 vector12)
			{
				float num9 = Math.Clamp(vector12.Length() / CS_0024_003C_003E8__locals81.class596.@float, 0f, 1.1f);
				float x = (CS_0024_003C_003E8__locals81.@float + (CS_0024_003C_003E8__locals81.float_0 - CS_0024_003C_003E8__locals81.@float) * num9 * num9) * (MathF.PI / 180f);
				float num10 = 0.035f * MathF.Sin(MathF.PI * MathF.Min(1f, num9));
				Vector3 normal = CS_0024_003C_003E8__locals81.vector3 + new Vector3((float)CS_0024_003C_003E8__locals81.@int * MathF.Cos(x), 0f, 0f - MathF.Sin(x)) * (vector12.X * 1f) + Vector3.UnitY * (vector12.Y * 1f) + Vector3.UnitZ * num10;
				return CS_0024_003C_003E8__locals81.vector3_0 + Vector3.TransformNormal(normal, CS_0024_003C_003E8__locals81.matrix4x4);
			}, Vector2.Zero, vector8, vector7, 0.0058f, 0.003f);
			Vector2 vector9 = smethod_2733(Vector2.Zero, vector8, vector7, 0.58f);
			Vector2 vector10 = smethod_2733(Vector2.Zero, vector8, vector7, 0.8f);
			smethod_2732(P_0, delegate(Vector2 vector12)
			{
				float num9 = Math.Clamp(vector12.Length() / CS_0024_003C_003E8__locals81.class596.@float, 0f, 1.1f);
				float x = (CS_0024_003C_003E8__locals81.@float + (CS_0024_003C_003E8__locals81.float_0 - CS_0024_003C_003E8__locals81.@float) * num9 * num9) * (MathF.PI / 180f);
				float num10 = 0.035f * MathF.Sin(MathF.PI * MathF.Min(1f, num9));
				Vector3 normal = CS_0024_003C_003E8__locals81.vector3 + new Vector3((float)CS_0024_003C_003E8__locals81.@int * MathF.Cos(x), 0f, 0f - MathF.Sin(x)) * (vector12.X * 1f) + Vector3.UnitY * (vector12.Y * 1f) + Vector3.UnitZ * num10;
				return CS_0024_003C_003E8__locals81.vector3_0 + Vector3.TransformNormal(normal, CS_0024_003C_003E8__locals81.matrix4x4);
			}, vector9, vector10, smethod_2734(CS_0024_003C_003E8__locals81.array, num6 - 0.04f), 0.0036f, 0.0022f);
			smethod_2732(P_0, delegate(Vector2 vector12)
			{
				float num9 = Math.Clamp(vector12.Length() / CS_0024_003C_003E8__locals81.class596.@float, 0f, 1.1f);
				float x = (CS_0024_003C_003E8__locals81.@float + (CS_0024_003C_003E8__locals81.float_0 - CS_0024_003C_003E8__locals81.@float) * num9 * num9) * (MathF.PI / 180f);
				float num10 = 0.035f * MathF.Sin(MathF.PI * MathF.Min(1f, num9));
				Vector3 normal = CS_0024_003C_003E8__locals81.vector3 + new Vector3((float)CS_0024_003C_003E8__locals81.@int * MathF.Cos(x), 0f, 0f - MathF.Sin(x)) * (vector12.X * 1f) + Vector3.UnitY * (vector12.Y * 1f) + Vector3.UnitZ * num10;
				return CS_0024_003C_003E8__locals81.vector3_0 + Vector3.TransformNormal(normal, CS_0024_003C_003E8__locals81.matrix4x4);
			}, vector9, vector10, smethod_2734(CS_0024_003C_003E8__locals81.array, num6 + 0.04f), 0.0036f, 0.0022f);
		}
		for (int num7 = 0; num7 + 1 < CS_0024_003C_003E8__locals81.class596.array_0.Length; num7++)
		{
			Vector2 vector11 = smethod_2734(CS_0024_003C_003E8__locals81.array, (CS_0024_003C_003E8__locals81.class596.array_0[num7] + CS_0024_003C_003E8__locals81.class596.array_0[num7 + 1]) * 0.5f) * 0.9f;
			float num8 = 0.009f + 0.008f * vector11.Length() / CS_0024_003C_003E8__locals81.class596.@float;
			int count2 = P_0.Count;
			MathHelper.smethod_2951(P_0, CS_0024_003C_003E8__locals81.method_1515(vector11), new Vector3(num8, num8, num8), Vector4.One, 4, 6);
			smethod_2731(P_0, count2);
		}
		if (!P_12)
		{
			smethod_2736(P_0, CS_0024_003C_003E8__locals81.array, delegate(Vector2 vector12)
			{
				float num9 = Math.Clamp(vector12.Length() / CS_0024_003C_003E8__locals81.class596.@float, 0f, 1.1f);
				float x = (CS_0024_003C_003E8__locals81.@float + (CS_0024_003C_003E8__locals81.float_0 - CS_0024_003C_003E8__locals81.@float) * num9 * num9) * (MathF.PI / 180f);
				float num10 = 0.035f * MathF.Sin(MathF.PI * MathF.Min(1f, num9));
				Vector3 normal = CS_0024_003C_003E8__locals81.vector3 + new Vector3((float)CS_0024_003C_003E8__locals81.@int * MathF.Cos(x), 0f, 0f - MathF.Sin(x)) * (vector12.X * 1f) + Vector3.UnitY * (vector12.Y * 1f) + Vector3.UnitZ * num10;
				return CS_0024_003C_003E8__locals81.vector3_0 + Vector3.TransformNormal(normal, CS_0024_003C_003E8__locals81.matrix4x4);
			}, CS_0024_003C_003E8__locals81.@double, CS_0024_003C_003E8__locals81.@int);
		}
		double_1 += P_10 * 16.0 * P_11 * 0.5;
		while (P_10 > 0.0 && double_1 >= 1.0 && list_1.Count < 96)
		{
			double_1 -= 1.0;
			Vector3 arg = CS_0024_003C_003E8__locals81.method_1515(CS_0024_003C_003E8__locals81.array[random.Next(2, CS_0024_003C_003E8__locals81.int_0 - 2)]);
			list_1.Add(new Struct236
			{
				vector3 = P_9(arg),
				vector3_0 = new Vector3((float)(random.NextDouble() - 0.5) * 0.12f, -0.22f - (float)random.NextDouble() * 0.15f, (float)(random.NextDouble() - 0.5) * 0.12f),
				float_0 = 0.9f + (float)random.NextDouble() * 0.8f,
				float_1 = (float)random.NextDouble() * 10f
			});
		}
		if (double_1 > 3.0)
		{
			double_1 = 3.0;
		}
	}

	internal static void smethod_2729(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector3 P_6, float P_7)
	{
		Vector3 value = Vector3.Cross(P_2 - P_1, P_3 - P_1);
		if (!(value.LengthSquared() < 1E-14f))
		{
			value = Vector3.Normalize(value);
			Vector3 vector = (P_4 + P_5 + P_6) / 3f;
			float num = smethod_2742(vector);
			Vector3 vector2 = (P_1 + P_2 + P_3) / 3f;
			Struct316 item = new Struct316
			{
				vector3 = P_1,
				vector3_0 = P_2,
				vector3_1 = P_3,
				vector3_2 = vector2 - value * 0.05f,
				vector3_3 = value,
				vector3_4 = value,
				vector3_5 = value,
				vector3_6 = value,
				vector3_7 = new Vector3(smethod_2742(P_4), smethod_2742(P_5), smethod_2742(P_6)) / num,
				vector4 = new Vector4(vector, P_7),
				bool_1 = true,
				@float = 1f
			};
			P_0.Add(item);
			item.vector3_2 = vector2 + value * 0.05f;
			P_0.Add(item);
		}
	}

	internal static void smethod_2730(List<Struct316> P_0, Vector3[] P_1, float[] P_2)
	{
		int count = P_0.Count;
		MathHelper.smethod_2966(P_0, P_1, P_2, vector4, 3);
		smethod_2731(P_0, count);
	}

	internal static void smethod_2731(List<Struct316> P_0, int P_1)
	{
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		Span<Struct316> span2 = span.Slice(P_1, span.Length - P_1);
		for (int i = 0; i < span2.Length; i++)
		{
			span2[i].@float = 0.82f;
		}
	}

	internal static void smethod_2732(List<Struct316> P_0, Func<Vector2, Vector3> P_1, Vector2 P_2, Vector2 P_3, Vector2 P_4, float P_5, float P_6)
	{
		Vector3[] array = new Vector3[6];
		float[] array2 = new float[6];
		for (int i = 0; i <= 5; i++)
		{
			float num = (float)i / 5f;
			array[i] = P_1(smethod_2733(P_2, P_3, P_4, num));
			array2[i] = P_5 + (P_6 - P_5) * num;
		}
		smethod_2730(P_0, array, array2);
	}

	internal static Vector2 smethod_2733(Vector2 P_0, Vector2 P_1, Vector2 P_2, float P_3)
	{
		return P_0 * ((1f - P_3) * (1f - P_3)) + P_1 * (2f * P_3 * (1f - P_3)) + P_2 * (P_3 * P_3);
	}

	internal static Vector2 smethod_2734(Vector2[] P_0, float P_1)
	{
		float num = Math.Clamp(P_1, 0f, 0.999f) * (float)P_0.Length;
		int num2 = (int)num;
		return Vector2.Lerp(P_0[num2], P_0[(num2 + 1) % P_0.Length], num - (float)num2);
	}

	internal static Vector2 smethod_2735(Vector2[] P_0)
	{
		Vector2 zero = Vector2.Zero;
		foreach (Vector2 vector in P_0)
		{
			zero += vector;
		}
		return zero / P_0.Length;
	}

	internal static void smethod_2736(List<Struct316> P_0, Vector2[] P_1, Func<Vector2, Vector3> P_2, double P_3, int P_4)
	{
		Struct237 @struct = default(Struct237);
		for (int i = 0; i < 5; i++)
		{
			@struct.@float = (float)i * 12.9898f + (float)P_4 * 37.7f + (float)P_1.Length;
			float num = 1f + 0.8f * smethod_2743(1f, ref @struct);
			float num2 = (float)((P_3 + (double)(smethod_2743(2f, ref @struct) * num)) % (double)num);
			float num3 = num2 / num;
			Vector3 vector = P_2(smethod_2734(P_1, 0.15f + 0.7f * smethod_2743(3f, ref @struct))) - Vector3.UnitY * (0.25f * num2);
			MathHelper.smethod_2933(P_0, vector, 0.03f * MathF.Sin(MathF.PI * num3), new Vector4(1f, 0.92f, 0.98f, 0.95f));
		}
	}

	internal static void smethod_2737(double P_0)
	{
		for (int num = list_1.Count - 1; num >= 0; num--)
		{
			Struct236 value = list_1[num];
			value.@float += (float)P_0;
			if (value.@float >= value.float_0)
			{
				list_1.RemoveAt(num);
			}
			else
			{
				value.vector3 += value.vector3_0 * (float)P_0;
				value.vector3_0 *= (float)Math.Pow(0.6, P_0);
				list_1[num] = value;
			}
		}
	}

	public static void smethod_2738(List<Struct229> P_0)
	{
		foreach (Struct236 item in list_1)
		{
			float num = 1f - item.@float / item.float_0;
			float num2 = 0.55f + 0.45f * (float)Math.Sin(item.@float * 18f + item.float_1);
			float num3 = num * num2;
			if (num3 > 0.02f)
			{
				P_0.Add(new Struct229(item.vector3, new Vector4(1f, 0.92f, 0.98f, num3), 1.5f + 2.5f * num3, true));
			}
		}
	}

	public static void smethod_2739()
	{
		list_1.Clear();
	}

	internal static Vector2[] smethod_2740(Vector2[] P_0, int P_1)
	{
		int num = P_0.Length;
		Vector2[] array = new Vector2[num * P_1];
		for (int i = 0; i < num; i++)
		{
			Vector2 vector = P_0[(i - 1 + num) % num];
			Vector2 vector2 = P_0[i];
			Vector2 vector3 = P_0[(i + 1) % num];
			Vector2 vector4 = P_0[(i + 2) % num];
			for (int j = 0; j < P_1; j++)
			{
				float num2 = (float)j / (float)P_1;
				float num3 = num2 * num2;
				float num4 = num3 * num2;
				array[i * P_1 + j] = 0.5f * (2f * vector2 + (-vector + vector3) * num2 + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * num3 + (-vector + 3f * vector2 - 3f * vector3 + vector4) * num4);
			}
		}
		return array;
	}

	[CompilerGenerated]
	internal static float smethod_2741(double P_0)
	{
		return 0.5f + 0.5f * (float)Math.Sin(P_0);
	}

	[CompilerGenerated]
	internal static float smethod_2742(Vector3 P_0)
	{
		return P_0.X + P_0.Y + P_0.Z;
	}

	[CompilerGenerated]
	internal static float smethod_2743(float P_0, ref Struct237 P_1)
	{
		return MathF.Abs(MathF.Sin(P_1.@float + P_0) * 43758.547f) % 1f;
	}
}
