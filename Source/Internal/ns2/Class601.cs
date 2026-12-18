using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class601
{
	internal struct Struct248
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;

		public float float_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct249
	{
		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct250
	{
		public float @float;

		public float float_0;

		public (float Y, float R)[] array;

		public List<Struct316> list_1;

		public Vector4 vector4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct251
	{
		public float @float;

		public int @int;

		public List<Struct316> list_1;
	}

	internal static readonly Vector4 vector4 = new Vector4(0.7f, 0.73f, 0.78f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.27f, 0.29f, 0.33f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.93f, 0.4f, 0.08f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.8f, 0.44f, 0.26f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(0.17f, 0.15f, 0.15f, 1f);

	internal static readonly Vector4 vector4_4 = new Vector4(0.82f, 0.68f, 0.36f, 1f);

	internal static readonly Vector4 vector4_5 = new Vector4(0.35f, 0.95f, 1f, 1f);

	internal static readonly Vector4 vector4_6 = new Vector4(0.06f, 0.16f, 0.2f, 1f);

	internal static readonly Vector4 vector4_7 = new Vector4(1f, 0.36f, 0.06f, 0.75f);

	internal static readonly Vector4 vector4_8 = new Vector4(1f, 0.7f, 0.22f, 0.9f);

	internal static readonly Vector4 vector4_9 = new Vector4(0.92f, 0.97f, 1f, 1f);

	internal const float @float = 0.112f;

	internal const float float_0 = -0.242f;

	internal const float float_1 = -0.03f;

	internal const float float_2 = -0.55f;

	internal const float float_3 = 0.08f;

	internal const float float_4 = -0.215f;

	internal const float float_5 = 0.16f;

	internal static readonly List<Struct248> list_1 = new List<Struct248>(96);

	internal static readonly Random random = new Random();

	internal static double @double = -1.0;

	internal static double double_0;

	internal static float float_6;

	public static void smethod_2773(List<Struct316> P_0, double P_1, bool P_2, Vector3 P_3, Matrix4x4 P_4, Func<Vector3, Vector3> P_5, Vector3 P_6, bool P_7 = true)
	{
		double num = ((@double < 0.0) ? 0.0 : Math.Clamp(P_1 - @double, 0.0, 0.1));
		float num2 = float_6;
		if (P_7)
		{
			@double = P_1;
			float num3 = (P_2 ? 1f : 0f);
			float_6 += (num3 - float_6) * (float)(1.0 - Math.Exp((0.0 - num) * (P_2 ? 12.0 : 5.0)));
			num2 = float_6;
		}
		else
		{
			num2 = 0.8f;
		}
		float num4 = Math.Max(0.16f, num2);
		Vector3 vector = Vector3.TransformNormal(P_6 - P_3, Matrix4x4.Transpose(P_4));
		int count = P_0.Count;
		smethod_2774(P_0, vector);
		int count2 = P_0.Count;
		MathHelper.smethod_2952(P_0, new Vector3(0f, -0.29f, -0.15f), new Vector3(0.13f, 0.235f, 0.03f), 4f, vector4_0, 10, 20);
		smethod_2775(P_0, 0f, -0.23f, vector4_0, 14, (-0.055f, 0f), (-0.062f, 0.026f), (-0.085f, 0.04f), (-0.44f, 0.04f), (-0.475f, 0.028f), (-0.485f, 0f));
		for (int i = -1; i <= 1; i += 2)
		{
			float num5 = (float)i * 0.112f;
			smethod_2775(P_0, num5, -0.242f, vector4, 18, (0.0040000025f, 0f), (0f, 0.016f), (-0.018f, 0.018f), (-0.02f, 0.028f), (-0.03f, 0.046f), (-0.049999997f, 0.066f), (-0.078f, 0.078f), (-0.105000004f, 0.08f));
			smethod_2775(P_0, num5, -0.242f, vector4_1, 18, (-0.105000004f, 0.08f), (-0.18f, 0.08f), (-0.4f, 0.08f));
			smethod_2775(P_0, num5, -0.242f, vector4, 18, (-0.4f, 0.08f), (-0.485f, 0.078999996f), (-0.52000004f, 0.07f), (-0.542f, 0.05f), (-0.55f, 0.034f));
			smethod_2776(P_0, num5, -0.115f, 0.019f, vector4_0);
			smethod_2776(P_0, num5, -0.395f, 0.019f, vector4_0);
			smethod_2776(P_0, num5, -0.165f, 0.005f, vector4);
			smethod_2775(P_0, num5, -0.242f, vector4_0, 16, (-0.546f, 0.036f), (-0.568f, 0.03f), (-0.595f, 0.041f), (-0.635f, 0.058f), (-0.642f, 0.06f), (-0.642f, 0.052f), (-0.62f, 0.043f));
			smethod_2777(P_0, 0.0095f, new Vector3(num5 * 0.92f, -0.007999999f, -0.242f), new Vector3(num5 * 0.72f, 0.020000001f, -0.238f), new Vector3(num5 * 0.3f, -0.0019999985f, -0.23f), new Vector3(num5 * 0.1f, -0.075f, -0.23f));
			smethod_2777(P_0, 0.0085f, new Vector3(num5 * 0.14f, -0.445f, -0.255f), new Vector3(num5 * 0.3f, -0.52f, -0.26500002f), new Vector3(num5 * 0.62f, -0.56200004f, -0.242f), new Vector3(num5 * 0.8f, -0.568f, -0.242f));
			smethod_2778(P_0, i);
		}
		MathHelper.smethod_2955(P_0, count2, vector);
		smethod_2779(P_0, P_1, num4);
		for (int j = -1; j <= 1; j += 2)
		{
			Vector3 vector2 = new Vector3((float)j * 0.112f, -0.625f, -0.242f);
			smethod_2780(P_0, vector2, P_1, j, num4, vector);
			if (P_7 && num2 > 0.25f)
			{
				smethod_2781(P_3 + Vector3.TransformNormal(vector2, P_4), -Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitY, P_4)), num2, num, P_5);
			}
		}
		MathHelper.smethod_2941(P_0, count, P_0.Count, P_4 * Matrix4x4.CreateTranslation(P_3));
		if (P_7)
		{
			smethod_2782(num);
		}
	}

	internal static void smethod_2774(List<Struct316> P_0, Vector3 P_1)
	{
		Struct249 @struct = default(Struct249);
		@struct.list_1 = P_0;
		for (int i = -1; i <= 1; i += 2)
		{
			float x = (float)i * 0.128f;
			smethod_2785(new Vector3(x, -0.165f, 0.139f), new Vector3(0.027f, 0.185f, 0.007f), ref @struct);
			smethod_2785(new Vector3(x, 0.016f, 0f), new Vector3(0.027f, 0.007f, 0.139f), ref @struct);
			smethod_2785(new Vector3(x, -0.06f, -0.139f), new Vector3(0.027f, 0.08f, 0.007f), ref @struct);
			smethod_2785(new Vector3((float)i * 0.241f, -0.335f, 0f), new Vector3(0.007f, 0.024f, 0.139f), ref @struct);
		}
		smethod_2785(new Vector3(0f, -0.335f, 0.139f), new Vector3(0.246f, 0.024f, 0.007f), ref @struct);
		int count = @struct.list_1.Count;
		for (int j = -1; j <= 1; j += 2)
		{
			MathHelper.smethod_2952(@struct.list_1, new Vector3((float)j * 0.128f, -0.1f, 0.145f), new Vector3(0.033f, 0.012f, 0.008f), 5f, vector4_4, 6, 12);
		}
		MathHelper.smethod_2952(@struct.list_1, new Vector3(0f, -0.335f, 0.146f), new Vector3(0.045f, 0.034f, 0.01f), 5f, vector4_4, 8, 16);
		MathHelper.smethod_2955(@struct.list_1, count, P_1);
		MathHelper.smethod_2952(@struct.list_1, new Vector3(0f, -0.335f, 0.152f), new Vector3(0.026f, 0.017f, 0.007f), 5f, vector4_3, 6, 12);
	}

	internal static void smethod_2775(List<Struct316> P_0, float P_1, float P_2, Vector4 P_3, int P_4, params (float Y, float R)[] profile)
	{
		Struct250 @struct = default(Struct250);
		@struct.@float = P_1;
		@struct.float_0 = P_2;
		@struct.array = profile;
		@struct.list_1 = P_0;
		@struct.vector4 = P_3;
		for (int i = 0; i + 1 < @struct.array.Length; i++)
		{
			(float Y, float R) tuple = @struct.array[i];
			float item = tuple.Y;
			float item2 = tuple.R;
			(float Y, float R) tuple2 = @struct.array[i + 1];
			float item3 = tuple2.Y;
			float item4 = tuple2.R;
			Vector2 vector = smethod_2788(i, ref @struct);
			Vector2 vector2 = smethod_2788(i + 1, ref @struct);
			Vector2 vector3 = Vector2.Normalize(new Vector2(item - item3, item4 - item2));
			if (Vector2.Dot(vector, vector3) < 0.8f)
			{
				vector = vector3;
			}
			if (Vector2.Dot(vector2, vector3) < 0.8f)
			{
				vector2 = vector3;
			}
			for (int j = 0; j < P_4; j++)
			{
				float x = MathF.PI * 2f * (float)j / (float)P_4;
				float x2 = MathF.PI * 2f * (float)(j + 1) / (float)P_4;
				Vector3 vector4 = new Vector3(MathF.Cos(x), 0f, MathF.Sin(x));
				Vector3 vector5 = new Vector3(MathF.Cos(x2), 0f, MathF.Sin(x2));
				smethod_2789(smethod_2786(item, item2, vector4, ref @struct), smethod_2786(item, item2, vector5, ref @struct), smethod_2786(item3, item4, vector5, ref @struct), smethod_2787(vector, vector4), smethod_2787(vector, vector5), smethod_2787(vector2, vector5), ref @struct);
				smethod_2789(smethod_2786(item, item2, vector4, ref @struct), smethod_2786(item3, item4, vector5, ref @struct), smethod_2786(item3, item4, vector4, ref @struct), smethod_2787(vector, vector4), smethod_2787(vector2, vector5), smethod_2787(vector2, vector4), ref @struct);
			}
		}
	}

	internal static void smethod_2776(List<Struct316> P_0, float P_1, float P_2, float P_3, Vector4 P_4)
	{
		smethod_2775(P_0, P_1, -0.242f, P_4, 18, (P_2 + P_3, 0.078f), (P_2 + P_3, 0.087f), (P_2 - P_3, 0.087f), (P_2 - P_3, 0.078f));
	}

	internal static void smethod_2777(List<Struct316> P_0, float P_1, params Vector3[] points)
	{
		float[] array = new float[points.Length];
		Array.Fill(array, P_1);
		var (array2, array3) = MathHelper.smethod_2929(points, array, 5);
		MathHelper.smethod_2966(P_0, array2, array3, vector4_2, 7);
	}

	internal static void smethod_2778(List<Struct316> P_0, int P_1)
	{
		Struct251 @struct = default(Struct251);
		@struct.@int = P_1;
		@struct.list_1 = P_0;
		@struct.@float = (float)@struct.@int * 0.18800001f;
		Vector2[] array = new Vector2[6]
		{
			new Vector2(0f, -0.27f),
			new Vector2(0.03f, -0.31f),
			new Vector2(0.085f, -0.46f),
			new Vector2(0.085f, -0.535f),
			new Vector2(0.06f, -0.52f),
			new Vector2(0f, -0.455f)
		};
		Vector3 vector = new Vector3(@struct.@float + (float)@struct.@int * 0.03f, -0.42f, -0.242f);
		for (int i = 0; i < array.Length; i++)
		{
			Vector2 vector2 = array[i];
			Vector2 vector3 = array[(i + 1) % array.Length];
			for (int j = -1; j <= 1; j += 2)
			{
				smethod_2791(vector + new Vector3(0f, 0f, (float)j * 0.007f), smethod_2790(vector2, (float)j * 0.007f, ref @struct), smethod_2790(vector3, (float)j * 0.007f, ref @struct), new Vector3(0f, 0f, j), vector4_1, ref @struct);
			}
			Vector3 vector4 = Vector3.Normalize(new Vector3((float)@struct.@int * (vector2.Y - vector3.Y), vector3.X - vector2.X, 0f));
			if (Vector3.Dot(vector4, (smethod_2790(vector2, 0f, ref @struct) + smethod_2790(vector3, 0f, ref @struct)) * 0.5f - vector) < 0f)
			{
				vector4 = -vector4;
			}
			smethod_2791(smethod_2790(vector2, -0.007f, ref @struct), smethod_2790(vector3, -0.007f, ref @struct), smethod_2790(vector3, 0.007f, ref @struct), vector4, vector4_0, ref @struct);
			smethod_2791(smethod_2790(vector2, -0.007f, ref @struct), smethod_2790(vector3, 0.007f, ref @struct), smethod_2790(vector2, 0.007f, ref @struct), vector4, vector4_0, ref @struct);
		}
	}

	internal static void smethod_2779(List<Struct316> P_0, double P_1, float P_2)
	{
		Class591.smethod_2706(P_0, new Vector3(0f, -0.265f, -0.269f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.021f, 0.15f, 0.006f, vector4_0 * new Vector4(0.6f, 0.6f, 0.6f, 1f));
		for (int i = 0; i < 7; i++)
		{
			float num = Math.Clamp(P_2 * 7f * 1.05f - (float)i, 0f, 1f);
			float num2 = (float)(P_1 * 1.6 % 1.0) * 9f - 1f;
			float amount = num * (0.7f + 0.3f * MathF.Exp((0f - ((float)i - num2)) * ((float)i - num2)));
			int count = P_0.Count;
			Class591.smethod_2706(P_0, new Vector3(0f, -0.391f + (float)i * 0.042f, -0.276f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.015f, 0.016f, 0.003f, Vector4.Lerp(vector4_6, vector4_5, amount));
			Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
			int num3 = count;
			Span<Struct316> span2 = span.Slice(num3, span.Length - num3);
			for (int j = 0; j < span2.Length; j++)
			{
				span2[j].bool_1 = false;
			}
		}
	}

	internal static void smethod_2780(List<Struct316> P_0, Vector3 P_1, double P_2, int P_3, float P_4, Vector3 P_5)
	{
		float num = 0.86f + 0.14f * (float)(Math.Sin(P_2 * 31.0 + (double)P_3) * Math.Sin(P_2 * 17.0 + (double)(P_3 * 2)));
		float num2 = 0.5f * P_4 * num;
		float num3 = 0.032f + 0.038f * P_4;
		Vector3 vector = P_1 - new Vector3(0f, 0.03f * P_4, 0f);
		float num4 = 0.07f + 0.1f * P_4;
		Vector4 vector2 = vector4_7;
		vector2.W = 0.55f * num;
		Class598.smethod_2745(P_0, vector, num4, P_5, vector2);
		Class598.smethod_2744(P_0, P_1, -Vector3.UnitY, num2, num3 * 1.35f, P_2, P_3, P_5, vector4_7, 0f);
		Class598.smethod_2744(P_0, P_1, -Vector3.UnitY, num2 * 0.72f, num3 * 0.9f, P_2, P_3 + 7, P_5, vector4_8, 0.012f);
		Class598.smethod_2744(P_0, P_1, -Vector3.UnitY, num2 * 0.42f, num3 * 0.55f, P_2, P_3 + 13, P_5, vector4_9, 0.024f);
		if (!(P_4 < 0.5f))
		{
			for (int i = 1; i <= 3; i++)
			{
				Vector3 vector3 = P_1 - new Vector3(0f, num2 * 0.19f * (float)i, 0f) + Vector3.Normalize(P_5 - P_1) * 0.036f;
				float num5 = num3 * (0.75f - 0.13f * (float)i);
				vector2 = vector4_9;
				vector2.W = 0.9f * (P_4 - 0.4f);
				Class598.smethod_2745(P_0, vector3, num5, P_5, vector2);
			}
		}
	}

	internal static void smethod_2781(Vector3 P_0, Vector3 P_1, float P_2, double P_3, Func<Vector3, Vector3> P_4)
	{
		double_0 += P_3 * 14.0 * (double)P_2;
		Vector3 vector = P_4(P_0 + P_1 * 0.4f * P_2);
		while (double_0 >= 1.0 && list_1.Count < 96)
		{
			double_0 -= 1.0;
			list_1.Add(new Struct248
			{
				vector3 = vector + new Vector3((float)(random.NextDouble() - 0.5) * 0.04f, 0f, (float)(random.NextDouble() - 0.5) * 0.04f),
				vector3_0 = new Vector3((float)(random.NextDouble() - 0.5) * 0.3f, -0.6f - (float)random.NextDouble() * 0.4f, (float)(random.NextDouble() - 0.5) * 0.3f),
				float_0 = 0.7f + (float)random.NextDouble() * 0.6f,
				float_1 = 4f + (float)random.NextDouble() * 3f
			});
		}
		if (double_0 > 3.0)
		{
			double_0 = 3.0;
		}
	}

	internal static void smethod_2782(double P_0)
	{
		for (int num = list_1.Count - 1; num >= 0; num--)
		{
			Struct248 value = list_1[num];
			value.@float += (float)P_0;
			if (value.@float >= value.float_0)
			{
				list_1.RemoveAt(num);
			}
			else
			{
				value.vector3 += value.vector3_0 * (float)P_0;
				value.vector3_0 *= (float)Math.Pow(0.25, P_0);
				value.vector3_0.Y += (float)P_0 * 0.25f;
				list_1[num] = value;
			}
		}
	}

	public static void smethod_2783(List<Struct229> P_0)
	{
		foreach (Struct248 item in list_1)
		{
			float num = item.@float / item.float_0;
			float num2 = 0.55f + 0.2f * num;
			P_0.Add(new Struct229(item.vector3, new Vector4(num2, num2, num2, 0.45f * (1f - num)), item.float_1 * (1f + 2.2f * num), false));
		}
	}

	public static void smethod_2784()
	{
		list_1.Clear();
	}

	[CompilerGenerated]
	internal static void smethod_2785(Vector3 P_0, Vector3 P_1, ref Struct249 P_2)
	{
		Class591.smethod_2706(P_2.list_1, P_0, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, P_1.X, P_1.Y, P_1.Z, vector4_3);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2786(float P_0, float P_1, Vector3 P_2, ref Struct250 P_3)
	{
		return new Vector3(P_3.@float, P_0, P_3.float_0) + P_2 * P_1;
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2787(Vector2 P_0, Vector3 P_1)
	{
		return Vector3.Normalize(P_1 * P_0.X + Vector3.UnitY * P_0.Y);
	}

	[CompilerGenerated]
	internal static Vector2 smethod_2788(int P_0, ref Struct250 P_1)
	{
		Vector2 zero = Vector2.Zero;
		if (P_0 > 0)
		{
			zero += Vector2.Normalize(new Vector2(P_1.array[P_0 - 1].Y - P_1.array[P_0].Y, P_1.array[P_0].R - P_1.array[P_0 - 1].R));
		}
		if (P_0 + 1 < P_1.array.Length)
		{
			zero += Vector2.Normalize(new Vector2(P_1.array[P_0].Y - P_1.array[P_0 + 1].Y, P_1.array[P_0 + 1].R - P_1.array[P_0].R));
		}
		if (!(zero.LengthSquared() > 1E-06f))
		{
			return Vector2.UnitX;
		}
		return Vector2.Normalize(zero);
	}

	[CompilerGenerated]
	internal static void smethod_2789(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, ref Struct250 P_6)
	{
		if (!(Vector3.Cross(P_1 - P_0, P_2 - P_0).LengthSquared() < 1E-16f))
		{
			Vector3 vector = Vector3.Normalize(P_3 + P_4 + P_5);
			P_6.list_1.Add(new Struct316
			{
				vector3 = P_0,
				vector3_0 = P_1,
				vector3_1 = P_2,
				vector3_2 = (P_0 + P_1 + P_2) / 3f - vector * 0.02f,
				vector3_3 = vector,
				vector3_4 = P_3,
				vector3_5 = P_4,
				vector3_6 = P_5,
				vector4 = P_6.vector4,
				bool_1 = true
			});
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2790(Vector2 P_0, float P_1, ref Struct251 P_2)
	{
		return new Vector3(P_2.@float + (float)P_2.@int * P_0.X, P_0.Y, -0.242f + P_1);
	}

	[CompilerGenerated]
	internal static void smethod_2791(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector4 P_4, ref Struct251 P_5)
	{
		P_5.list_1.Add(new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_1,
			vector3_1 = P_2,
			vector3_2 = (P_0 + P_1 + P_2) / 3f - P_3 * 0.02f,
			vector3_3 = P_3,
			vector3_4 = P_3,
			vector3_5 = P_3,
			vector3_6 = P_3,
			vector4 = P_4,
			bool_1 = true
		});
	}
}
