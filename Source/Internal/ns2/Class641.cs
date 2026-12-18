using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class641
{
	internal struct Struct291
	{
		internal Func<float, float, float> func_3;

		internal Matrix4x4 matrix4x4;

		public Struct291(Func<float, float, float> P_0, Matrix4x4 P_1)
		{
			func_3 = P_0;
			matrix4x4 = P_1;
		}

		public Vector3 method_1666(Vector2 P_0, float P_1 = 0f)
		{
			return Vector3.Transform(new Vector3(P_0, func_3(P_0.X, P_0.Y)) + method_1668(P_0) * P_1, matrix4x4) * 0.05859375f;
		}

		public Vector3 method_1667(Vector2 P_0)
		{
			return Vector3.Normalize(Vector3.TransformNormal(method_1668(P_0), matrix4x4));
		}

		internal Vector3 method_1668(Vector2 P_0)
		{
			return Vector3.Normalize(new Vector3(func_3(P_0.X - 0.04f, P_0.Y) - func_3(P_0.X + 0.04f, P_0.Y), func_3(P_0.X, P_0.Y - 0.04f) - func_3(P_0.X, P_0.Y + 0.04f), 0.08f));
		}
	}

	[CompilerGenerated]
	internal static class Class642
	{
		public static Func<float, float, float> func_3;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class643
	{
		public static readonly Class643 class643 = new Class643();

		public static Func<float, float, float> func_3;

		public static Func<float, float, float> func_3_0;

		internal float method_1669(float P_0, float P_1)
		{
			return smethod_3040(P_0, P_1, 0f);
		}

		internal float method_1670(float P_0, float P_1)
		{
			return -0.75f * MathF.Max(0f, 1f - P_0 * P_0 / 1.6f) * MathF.Max(0f, 1f - P_1 / 3.7f) - 0.05f * P_1 * P_1;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct292
	{
		public int @int;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct293
	{
		public Struct291 struct291;

		public Vector3 vector3;

		public float @float;
	}

	internal const float @float = 0.05859375f;

	internal static readonly Vector4 vector4 = new Vector4(0.97f, 0.95f, 0.91f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.42f, 0.34f, 0.28f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.8f, 0.09f, 0.1f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.52f, 0.04f, 0.07f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(0.95f, 0.72f, 0.24f, 1f);

	internal static readonly Vector4 vector4_4 = new Vector4(0.06f, 0.05f, 0.06f, 1f);

	internal const float float_0 = 0.12f;

	internal static readonly Vector2[] array = new Vector2[10]
	{
		new Vector2(0f, 7.35f),
		new Vector2(1.3f, 7.75f),
		new Vector2(2.8f, 7.85f),
		new Vector2(4f, 7f),
		new Vector2(4.6f, 5.6f),
		new Vector2(4.45f, 4.1f),
		new Vector2(3.75f, 2.7f),
		new Vector2(2.6f, 1.35f),
		new Vector2(1.25f, 0.25f),
		new Vector2(0f, -0.15f)
	};

	internal static readonly Vector2 vector2 = new Vector2(0f, 2.9f);

	internal static readonly Vector2[] array_0 = new Vector2[10]
	{
		new Vector2(-1.35f, -0.5f),
		new Vector2(-1.3f, 0.6f),
		new Vector2(-0.85f, 2f),
		new Vector2(-0.05f, 3.35f),
		new Vector2(0.3f, 3.6f),
		new Vector2(0.6f, 3.25f),
		new Vector2(1.15f, 1.9f),
		new Vector2(1.4f, 0.5f),
		new Vector2(1.25f, -0.5f),
		new Vector2(0f, -0.75f)
	};

	internal static readonly Lazy<List<Struct316>> lazy_1 = new Lazy<List<Struct316>>(smethod_3041);

	public static void smethod_3036(List<Struct316> P_0, double P_1)
	{
		P_0.AddRange(lazy_1.Value);
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_3044(P_0, i, P_1);
		}
	}

	internal static float smethod_3037(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
	{
		float num = (P_0 - P_2) / P_4;
		float num2 = (P_1 - P_3) / P_5;
		return MathF.Exp((0f - num) * num - num2 * num2);
	}

	internal static float smethod_3038(float P_0, float P_1, float P_2)
	{
		P_2 = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0f, 1f);
		return P_2 * P_2 * (3f - 2f * P_2);
	}

	internal static float smethod_3039(float P_0, float P_1)
	{
		return smethod_3040(P_0, P_1, 2.5f);
	}

	internal static float smethod_3040(float P_0, float P_1, float P_2)
	{
		float num = MathF.Abs(P_0);
		float num2 = 1f - P_0 * P_0 / 22.089998f - (P_1 - 3.7f) * (P_1 - 3.7f) / 19.36f;
		float num3 = 0.85f + 0.22f * MathF.Max(0f, P_1 - 2.2f);
		float num4 = MathF.Pow(smethod_3038(6.2f, 2.3f, P_1), 1.5f) * smethod_3038(0.2f, 1.9f, P_1) * MathF.Exp(0f - MathF.Pow(num / num3, 2.2f));
		return 4.95f + 1f * num2 + P_2 * num4 - 0.38f * smethod_3037(num, P_1, 2f, 4.6f, 1.2f, 0.7f) + 0.28f * smethod_3037(num, P_1, 2.2f, 5.9f, 1.5f, 0.7f) + 0.3f * smethod_3037(num, P_1, 2.6f, 2.9f, 1.1f, 0.9f);
	}

	internal static List<Struct316> smethod_3041()
	{
		List<Struct316> list = new List<Struct316>(4096);
		Struct291 @struct = new Struct291(smethod_3039, Matrix4x4.Identity);
		Vector2[] array = Class641.array;
		List<Vector2> list2 = new List<Vector2>(array);
		for (int num = array.Length - 2; num > 0; num--)
		{
			list2.Add(array[num] * new Vector2(-1f, 1f));
		}
		smethod_3046(list, @struct, new Struct291((float P_0, float P_1) => smethod_3040(P_0, P_1, 0f), Matrix4x4.Identity), smethod_3052(list2, 3), vector2, 10, 0.42f, vector4, vector4_3);
		smethod_3048(list, @struct, new Vector2[6]
		{
			new Vector2(0f, 7.15f),
			new Vector2(0.26f, 6.5f),
			new Vector2(0.3f, 6f),
			new Vector2(0f, 5.5f),
			new Vector2(-0.3f, 6f),
			new Vector2(-0.26f, 6.5f)
		}, 0.12f, vector4_1);
		smethod_3048(list, @struct, smethod_3050(new Vector2(0f, 5.05f), 0.17f, 0.17f), 0.12f, vector4_3);
		Struct292 struct2 = default(Struct292);
		struct2.@int = -1;
		while (struct2.@int <= 1)
		{
			smethod_3049(list, @struct, smethod_3053(0.55f, 6.35f, ref struct2), smethod_3053(0.5f, 6.95f, ref struct2), smethod_3053(1.15f, 7.25f, ref struct2), 0.17f, 0.12f, vector4_1);
			smethod_3049(list, @struct, smethod_3053(0.72f, 3.75f, ref struct2), smethod_3053(1.75f, 5.75f, ref struct2), smethod_3053(4.1f, 6.15f, ref struct2), 0.36f, 0.12f, vector4_1);
			smethod_3049(list, @struct, smethod_3053(1.35f, 3.8f, ref struct2), smethod_3053(2.5f, 3.95f, ref struct2), smethod_3053(3.7f, 5.3f, ref struct2), 0.15f, 0.12f, vector4_1);
			smethod_3048(list, @struct, new Vector2[6]
			{
				smethod_3053(0.98f, 4.02f, ref struct2),
				smethod_3053(1.55f, 4.72f, ref struct2),
				smethod_3053(2.35f, 5.12f, ref struct2),
				smethod_3053(3.25f, 5.32f, ref struct2),
				smethod_3053(2.6f, 4.66f, ref struct2),
				smethod_3053(1.75f, 4.18f, ref struct2)
			}, 0.17f, vector4_4);
			smethod_3048(list, @struct, new Vector2[5]
			{
				smethod_3053(1.72f, 4.42f, ref struct2),
				smethod_3053(1.95f, 4.78f, ref struct2),
				smethod_3053(2.28f, 4.9f, ref struct2),
				smethod_3053(2.25f, 4.62f, ref struct2),
				smethod_3053(2.02f, 4.4f, ref struct2)
			}, 0.19999999f, vector4_3);
			smethod_3048(list, @struct, new Vector2[4]
			{
				smethod_3053(1.93f, 4.46f, ref struct2),
				smethod_3053(1.97f, 4.74f, ref struct2),
				smethod_3053(2.05f, 4.78f, ref struct2),
				smethod_3053(2.07f, 4.48f, ref struct2)
			}, 0.22999999f, vector4_4);
			smethod_3049(list, @struct, smethod_3053(2.25f, 3.1f, ref struct2), smethod_3053(3.1f, 3.2f, ref struct2), smethod_3053(4.05f, 3.85f, ref struct2), 0.17f, 0.12f, vector4_1);
			smethod_3049(list, @struct, smethod_3053(2.1f, 2.55f, ref struct2), smethod_3053(2.8f, 2.5f, ref struct2), smethod_3053(3.45f, 2.8f, ref struct2), 0.15f, 0.12f, vector4_1);
			smethod_3049(list, @struct, smethod_3053(1.85f, 2.05f, ref struct2), smethod_3053(2.3f, 1.9f, ref struct2), smethod_3053(2.75f, 2f, ref struct2), 0.12f, 0.12f, vector4_1);
			smethod_3049(list, @struct, smethod_3053(0f, 1.3f, ref struct2), smethod_3053(0.7f, 0.75f, ref struct2), smethod_3053(1.65f, 1.45f, ref struct2), 0.12f, 0.12f, vector4_2);
			Struct291 struct3 = new Struct291((float P_0, float P_1) => -0.75f * MathF.Max(0f, 1f - P_0 * P_0 / 1.6f) * MathF.Max(0f, 1f - P_1 / 3.7f) - 0.05f * P_1 * P_1, Matrix4x4.CreateScale(struct2.@int, 1f, 1f) * Matrix4x4.CreateRotationY((float)struct2.@int * 0.16f) * Matrix4x4.CreateRotationZ((float)(-struct2.@int) * 0.2f) * Matrix4x4.CreateTranslation((float)struct2.@int * 2.55f, 7.15f, 5.15f));
			smethod_3046(list, struct3, struct3, smethod_3052(array_0, 3), new Vector2(0.05f, 0.9f), 5, 0.34f, vector4, vector4_3);
			Vector2[] array2 = new Vector2[array_0.Length];
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				array2[num2] = new Vector2(0.05f, 0.95f) + (array_0[num2] - new Vector2(0.05f, 0.95f)) * 0.66f;
			}
			smethod_3048(list, struct3, array2, 0.12f, vector4_1);
			smethod_3049(list, struct3, new Vector2(0.05f, 0f), new Vector2(0.02f, 1.2f), new Vector2(0.2f, 2.45f), 0.16f, 0.17f, vector4_2);
			smethod_3042(list, struct2.@int);
			struct2.@int += 2;
		}
		MathHelper.smethod_2951(list, @struct.method_1666(new Vector2(0f, 2.18f), -0.05f), new Vector3(0.48f, 0.34f, 0.3f) * 0.05859375f, vector4_4, 8, 12);
		MathHelper.smethod_2951(list, @struct.method_1666(new Vector2(0f, 2.18f), -0.05f) + new Vector3(0.13f, 0.17f, 0.2f) * 0.05859375f, new Vector3(0.11f, 0.06f, 0.06f) * 0.05859375f, vector4, 6, 8);
		Vector3 vector = new Vector3(0f, 4.6f, -4.55f);
		MathHelper.smethod_2951(list, vector * 0.05859375f, new Vector3(0.4f, 0.36f, 0.3f) * 0.05859375f, vector4_1, 6, 10);
		for (int num3 = -1; num3 <= 1; num3 += 2)
		{
			smethod_3043(list, vector4_1, 0.17f, 0.17f, vector, vector + new Vector3((float)num3 * 0.9f, 0.75f, -0.25f), vector + new Vector3((float)num3 * 1.75f, 0.35f, -0.15f), vector + new Vector3((float)num3 * 1.1f, -0.25f, -0.1f), vector);
			smethod_3043(list, vector4_1, 0.17f, 0.12f, vector, vector + new Vector3((float)num3 * 0.35f, -0.9f, -0.15f), vector + new Vector3((float)num3 * 0.75f, -2.2f, 0f));
		}
		return list;
	}

	internal static void smethod_3042(List<Struct316> P_0, int P_1)
	{
		smethod_3043(P_0, vector4_1, 0.17f, 0.17f, new Vector3((float)P_1 * 4.25f, 5f, 4.75f), new Vector3((float)P_1 * 4.55f, 4.95f, 3.6f), new Vector3((float)P_1 * 4.55f, 4.75f, 0f), new Vector3((float)P_1 * 4.52f, 4.62f, -3.6f), new Vector3((float)P_1 * 4.1f, 4.6f, -4.45f), new Vector3((float)P_1 * 2.8f, 4.6f, -4.55f), new Vector3(0f, 4.6f, -4.55f));
	}

	internal static void smethod_3043(List<Struct316> P_0, Vector4 P_1, float P_2, float P_3, params Vector3[] points)
	{
		float[] array = new float[points.Length];
		for (int i = 0; i < array.Length; i++)
		{
			points[i] *= 0.05859375f;
			array[i] = (P_2 + (P_3 - P_2) * (float)i / ((float)array.Length - 1f)) * 0.05859375f;
		}
		var (array2, array3) = MathHelper.smethod_2929(points, array, 4);
		MathHelper.smethod_2966(P_0, array2, array3, P_1, 6);
	}

	internal static void smethod_3044(List<Struct316> P_0, int P_1, double P_2)
	{
		int count = P_0.Count;
		Vector3 vector = new Vector3((float)P_1 * 4.72f, 4.75f, 4.05f);
		smethod_3043(P_0, vector4_1, 0.09f, 0.09f, vector, vector + new Vector3(0f, -0.7f, 0f));
		Vector3 vector2 = vector + new Vector3(0f, -1.1f, 0f);
		MathHelper.smethod_2951(P_0, vector2 * 0.05859375f, new Vector3(0.46f, 0.46f, 0.46f) * 0.05859375f, vector4_3, 8, 12);
		MathHelper.smethod_2951(P_0, (vector2 - new Vector3(0f, 0.04f, 0f)) * 0.05859375f, new Vector3(0.5f, 0.08f, 0.5f) * 0.05859375f, vector4_3 * new Vector4(0.72f, 0.66f, 0.6f, 1f), 4, 12);
		MathHelper.smethod_2951(P_0, (vector2 + new Vector3((float)P_1 * 0.3f, -0.27f, 0.12f)) * 0.05859375f, new Vector3(0.16f, 0.1f, 0.16f) * 0.05859375f, vector4_4, 4, 8);
		int count2 = P_0.Count;
		Vector3 vector3 = vector2 - new Vector3(0f, 0.45f, 0f);
		smethod_3043(P_0, vector4_1, 0.2f, 0.36f, vector3, vector3 + new Vector3(0f, -0.35f, 0f), vector3 + new Vector3(0f, -1f, 0f), vector3 + new Vector3(0f, -1.9f, 0f));
		MathHelper.smethod_2951(P_0, (vector3 - new Vector3(0f, 0.34f, 0f)) * 0.05859375f, new Vector3(0.3f, 0.09f, 0.3f) * 0.05859375f, vector4_3, 4, 8);
		MathHelper.smethod_2951(P_0, (vector3 - new Vector3(0f, 1.9f, 0f)) * 0.05859375f, new Vector3(0.36f, 0.05f, 0.36f) * 0.05859375f, vector4_2, 4, 8);
		double num = P_2 * 2.1 + (double)P_1 * 0.8;
		MathHelper.smethod_2941(P_0, count2, P_0.Count, MathHelper.smethod_2946(vector3 * 0.05859375f, Vector3.UnitX, 0.16f * (float)Math.Sin(num - 0.9)));
		MathHelper.smethod_2941(P_0, count, P_0.Count, MathHelper.smethod_2946(vector * 0.05859375f, Vector3.UnitX, 0.13f * (float)Math.Sin(num)) * MathHelper.smethod_2946(vector * 0.05859375f, Vector3.UnitZ, (float)P_1 * (0.05f + 0.04f * (float)Math.Sin(P_2 * 1.4 + (double)P_1))));
	}

	internal static void smethod_3045(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector3 P_6, Vector4 P_7)
	{
		Vector3 value = P_4 + P_5 + P_6;
		if (!(Vector3.Cross(P_2 - P_1, P_3 - P_1).LengthSquared() < 1E-16f))
		{
			value = Vector3.Normalize(value);
			P_0.Add(new Struct316
			{
				vector3 = P_1,
				vector3_0 = P_2,
				vector3_1 = P_3,
				vector3_2 = (P_1 + P_2 + P_3) / 3f - value * 0.02f,
				vector3_3 = value,
				vector3_4 = P_4,
				vector3_5 = P_5,
				vector3_6 = P_6,
				vector4 = P_7,
				bool_1 = true,
				@float = 0.58f
			});
		}
	}

	internal static void smethod_3046(List<Struct316> P_0, Struct291 P_1, Struct291 P_2, Vector2[] P_3, Vector2 P_4, int P_5, float P_6, Vector4 P_7, Vector4 P_8)
	{
		Struct293 @struct = default(Struct293);
		@struct.struct291 = P_2;
		@struct.@float = P_6;
		int num = P_3.Length;
		smethod_3047(P_0, P_1, P_3, P_4, P_5, 0f, P_7);
		@struct.vector3 = -P_1.method_1667(P_4);
		Vector3 vector = P_1.method_1666(P_4);
		int num2 = (P_5 + 1) / 2;
		for (int i = 0; i < num; i++)
		{
			Vector2 vector2 = P_3[i];
			Vector2 vector3 = P_3[(i + 1) % num];
			for (int j = 0; j < num2; j++)
			{
				float amount = (float)j / (float)num2;
				float amount2 = ((float)j + 1f) / (float)num2;
				Vector2 vector4 = Vector2.Lerp(P_4, vector2, amount);
				Vector2 vector5 = Vector2.Lerp(P_4, vector2, amount2);
				Vector2 vector6 = Vector2.Lerp(P_4, vector3, amount);
				Vector2 vector7 = Vector2.Lerp(P_4, vector3, amount2);
				Vector3 vector8 = -@struct.struct291.method_1667(vector4);
				Vector3 vector9 = -@struct.struct291.method_1667(vector5);
				Vector3 vector10 = -@struct.struct291.method_1667(vector6);
				Vector3 vector11 = -@struct.struct291.method_1667(vector7);
				smethod_3045(P_0, smethod_3054(vector4, ref @struct), smethod_3054(vector5, ref @struct), smethod_3054(vector7, ref @struct), vector8, vector9, vector11, vector4_0);
				if (j > 0)
				{
					smethod_3045(P_0, smethod_3054(vector4, ref @struct), smethod_3054(vector7, ref @struct), smethod_3054(vector6, ref @struct), vector8, vector11, vector10, vector4_0);
				}
			}
			Vector3 vector12 = (P_1.method_1666(vector2) + P_1.method_1666(vector3)) * 0.5f - vector;
			vector12 = Vector3.Normalize(vector12 - @struct.vector3 * Vector3.Dot(vector12, @struct.vector3));
			Vector3 vector13 = P_1.method_1666(vector2);
			Vector3 vector14 = P_1.method_1666(vector3);
			Vector3 vector15 = smethod_3054(vector2, ref @struct);
			Vector3 vector16 = smethod_3054(vector3, ref @struct);
			smethod_3045(P_0, vector13, vector14, vector16, vector12, vector12, vector12, P_8);
			smethod_3045(P_0, vector13, vector16, vector15, vector12, vector12, vector12, P_8);
		}
	}

	internal static void smethod_3047(List<Struct316> P_0, Struct291 P_1, Vector2[] P_2, Vector2 P_3, int P_4, float P_5, Vector4 P_6)
	{
		int num = P_2.Length;
		Vector3[,] array = new Vector3[P_4 + 1, num];
		Vector3[,] array2 = new Vector3[P_4 + 1, num];
		for (int i = 0; i <= P_4; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Vector2 vector = Vector2.Lerp(P_3, P_2[j], (float)i / (float)P_4);
				array[i, j] = P_1.method_1666(vector, P_5);
				array2[i, j] = P_1.method_1667(vector);
			}
		}
		for (int k = 0; k < P_4; k++)
		{
			for (int l = 0; l < num; l++)
			{
				int num2 = (l + 1) % num;
				smethod_3045(P_0, array[k, l], array[k + 1, l], array[k + 1, num2], array2[k, l], array2[k + 1, l], array2[k + 1, num2], P_6);
				if (k > 0)
				{
					smethod_3045(P_0, array[k, l], array[k + 1, num2], array[k, num2], array2[k, l], array2[k + 1, num2], array2[k, num2], P_6);
				}
			}
		}
	}

	internal static void smethod_3048(List<Struct316> P_0, Struct291 P_1, Vector2[] P_2, float P_3, Vector4 P_4)
	{
		Vector2[] array = smethod_3052(P_2, 3);
		Vector2 zero = Vector2.Zero;
		Vector2[] array2 = array;
		foreach (Vector2 vector in array2)
		{
			zero += vector / array.Length;
		}
		smethod_3047(P_0, P_1, array, zero, 3, P_3, P_4);
	}

	internal static void smethod_3049(List<Struct316> P_0, Struct291 P_1, Vector2 P_2, Vector2 P_3, Vector2 P_4, float P_5, float P_6, Vector4 P_7)
	{
		Vector3[,] array = new Vector3[15, 3];
		Vector3[,] array2 = new Vector3[15, 3];
		for (int i = 0; i <= 14; i++)
		{
			float num = (float)i / 14f;
			Vector2 vector = P_2 * ((1f - num) * (1f - num)) + P_3 * (2f * num * (1f - num)) + P_4 * (num * num);
			Vector2 vector2 = Vector2.Normalize((P_3 - P_2) * (1f - num) + (P_4 - P_3) * num);
			float num2 = P_5 * MathF.Min(1f, 0.25f + num * 4f) * MathF.Pow(1f - num, 0.6f);
			for (int j = 0; j <= 2; j++)
			{
				Vector2 vector3 = vector + new Vector2(0f - vector2.Y, vector2.X) * (num2 * (2f * (float)j / 2f - 1f));
				array[i, j] = P_1.method_1666(vector3, P_6);
				array2[i, j] = P_1.method_1667(vector3);
			}
		}
		for (int k = 0; k < 14; k++)
		{
			for (int l = 0; l < 2; l++)
			{
				smethod_3045(P_0, array[k, l], array[k + 1, l], array[k + 1, l + 1], array2[k, l], array2[k + 1, l], array2[k + 1, l + 1], P_7);
				smethod_3045(P_0, array[k, l], array[k + 1, l + 1], array[k, l + 1], array2[k, l], array2[k + 1, l + 1], array2[k, l + 1], P_7);
			}
		}
	}

	internal static Vector2[] smethod_3050(Vector2 P_0, float P_1, float P_2)
	{
		Vector2[] array = new Vector2[6];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = P_0 + new Vector2(P_1 * MathF.Cos((float)i * MathF.PI / 3f), P_2 * MathF.Sin((float)i * MathF.PI / 3f));
		}
		return array;
	}

	internal static Vector2 smethod_3051(Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3, float P_4)
	{
		return 0.5f * (2f * P_1 + (P_2 - P_0) * P_4 + (2f * P_0 - 5f * P_1 + 4f * P_2 - P_3) * (P_4 * P_4) + (3f * P_1 - P_0 - 3f * P_2 + P_3) * (P_4 * P_4 * P_4));
	}

	internal static Vector2[] smethod_3052(IReadOnlyList<Vector2> P_0, int P_1)
	{
		int count = P_0.Count;
		Vector2[] array = new Vector2[count * P_1];
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < P_1; j++)
			{
				array[i * P_1 + j] = smethod_3051(P_0[(i - 1 + count) % count], P_0[i], P_0[(i + 1) % count], P_0[(i + 2) % count], (float)j / (float)P_1);
			}
		}
		return array;
	}

	[CompilerGenerated]
	internal static Vector2 smethod_3053(float P_0, float P_1, ref Struct292 P_2)
	{
		return new Vector2(P_0 * (float)P_2.@int, P_1);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3054(Vector2 P_0, ref Struct293 P_1)
	{
		return P_1.struct291.method_1666(P_0) + P_1.vector3 * (P_1.@float * 0.05859375f);
	}
}
