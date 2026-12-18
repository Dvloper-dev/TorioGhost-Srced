using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class599
{
	internal struct Struct238
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;
	}

	[CompilerGenerated]
	internal sealed class Class600
	{
		public Matrix4x4 matrix4x4;

		public Func<Vector3, Vector3> func_2;

		public Matrix4x4 matrix4x4_0;

		internal Vector3 method_1518(Vector3 P_0)
		{
			return Vector3.TransformNormal(P_0, matrix4x4);
		}

		internal Vector3 method_1519(Vector3 P_0)
		{
			return func_2(Vector3.Transform(P_0, matrix4x4_0));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct239
	{
		public float[,] array;

		public List<Struct316> list_1;

		public float[,] array_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct240
	{
		public Vector3[,] array;

		public Vector3[,] array_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct241
	{
		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct242
	{
		public float @float;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct243
	{
		public int @int;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct244
	{
		public double @double;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct245
	{
		public int @int;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct246
	{
		public float @float;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct247
	{
		public Vector3 vector3;

		public float @float;
	}

	internal static readonly Vector3 vector3 = new Vector3(0.2f, 0.03f, -0.27f);

	internal static readonly Vector3 vector3_0 = Vector3.Normalize(new Vector3(-0.42f, -0.95f, 0f));

	internal const float @float = 0.022f;

	internal const float float_0 = 1.08f;

	internal const float float_1 = 0.074f;

	internal const float float_2 = 0.015f;

	internal const int @int = 76;

	internal const int int_0 = 18;

	internal static readonly Vector4 vector4 = new Vector4(0.88f, 0.62f, 0.24f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.52f, 0.34f, 0.13f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.17f, 0.075f, 0.065f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.95f, 0.1f, 0.05f, 1f);

	internal const int int_1 = 30;

	internal const int int_2 = 7;

	internal static readonly List<Struct238> list_1 = new List<Struct238>(96);

	internal static readonly List<Struct229> list_1_0 = new List<Struct229>(7);

	internal static readonly Random random = new Random();

	internal static double @double = -1.0;

	internal static double double_0;

	internal static readonly Lazy<(List<Struct316> Tris, int Metal)> lazy_1 = new Lazy<(List<Struct316>, int)>(smethod_2757);

	internal static readonly (float At, Vector3 Color)[] array = new(float, Vector3)[6]
	{
		(0f, new Vector3(0.165f, 0.15f, 0.165f)),
		(0.14f, new Vector3(0.24f, 0.085f, 0.075f)),
		(0.32f, new Vector3(0.58f, 0.075f, 0.025f)),
		(0.54f, new Vector3(1f, 0.29f, 0.035f)),
		(0.76f, new Vector3(1f, 0.63f, 0.16f)),
		(1f, new Vector3(1f, 0.95f, 0.74f))
	};

	internal static readonly Vector3 vector3_1 = new Vector3(0.45f, 0.45f, 0.1f);

	internal static readonly (Vector3[,] P, Vector3[,] N) valueTuple_2 = smethod_2753(-1);

	internal static readonly (Vector3[,] P, Vector3[,] N) valueTuple_2_0 = smethod_2753(1);

	internal static readonly Vector4[][] array_0 = new Vector4[7][]
	{
		new Vector4[3]
		{
			new Vector4(-0.6f, 0f, -0.6f, 1f),
			new Vector4(-0.6f, 1f, 0.7f, 0.7f),
			new Vector4(-0.6f, 0.62f, 0.7f, 0.32f)
		},
		new Vector4[3]
		{
			new Vector4(0f, 0f, 0f, 1f),
			new Vector4(0f, 1f, -0.8f, 0.66f),
			new Vector4(0f, 1f, 0.8f, 0.66f)
		},
		new Vector4[3]
		{
			new Vector4(-0.7f, 0f, -0.7f, 1f),
			new Vector4(0.7f, 0f, 0.7f, 1f),
			new Vector4(-0.7f, 0.68f, 0.7f, 0.36f)
		},
		new Vector4[2]
		{
			new Vector4(0.6f, 1f, -0.6f, 0.5f),
			new Vector4(-0.6f, 0.5f, 0.6f, 0f)
		},
		new Vector4[4]
		{
			new Vector4(-0.6f, 0f, -0.6f, 1f),
			new Vector4(-0.6f, 1f, 0.6f, 0.76f),
			new Vector4(0.6f, 0.76f, -0.6f, 0.5f),
			new Vector4(-0.6f, 0.5f, 0.7f, 0f)
		},
		new Vector4[6]
		{
			new Vector4(0f, 0.36f, -0.75f, 0.68f),
			new Vector4(-0.75f, 0.68f, 0f, 1f),
			new Vector4(0f, 1f, 0.75f, 0.68f),
			new Vector4(0.75f, 0.68f, 0f, 0.36f),
			new Vector4(0f, 0.36f, -0.75f, 0f),
			new Vector4(0f, 0.36f, 0.75f, 0f)
		},
		new Vector4[2]
		{
			new Vector4(0f, 0f, 0f, 1f),
			new Vector4(-0.7f, 0.7f, 0.7f, 0.3f)
		}
	};

	public static void smethod_2746(List<Struct316> P_0, double P_1, Vector3 P_2, Matrix4x4 P_3, Func<Vector3, Vector3> P_4, Vector3 P_5, bool P_6 = true)
	{
		Class600 CS_0024_003C_003E8__locals10 = new Class600();
		CS_0024_003C_003E8__locals10.matrix4x4 = P_3;
		CS_0024_003C_003E8__locals10.func_2 = P_4;
		double num = ((!P_6 || @double < 0.0) ? 0.0 : Math.Clamp(P_1 - @double, 0.0, 0.1));
		if (P_6)
		{
			@double = P_1;
		}
		Vector3 vector = P_2 + CS_0024_003C_003E8__locals10.method_1518(Class599.vector3) + Vector3.UnitY * (0.008f * (float)Math.Sin(P_1 * 1.6));
		Vector3 vector2 = Vector3.Normalize(CS_0024_003C_003E8__locals10.method_1518(vector3_0));
		Vector3 vector3 = Vector3.Normalize(CS_0024_003C_003E8__locals10.method_1518(-Vector3.UnitZ));
		Vector3 vector4 = Vector3.Cross(vector2, vector3);
		CS_0024_003C_003E8__locals10.matrix4x4_0 = new Matrix4x4(vector4.X, vector4.Y, vector4.Z, 0f, vector2.X, vector2.Y, vector2.Z, 0f, vector3.X, vector3.Y, vector3.Z, 0f, vector.X, vector.Y, vector.Z, 1f);
		Matrix4x4 matrix = CS_0024_003C_003E8__locals10.matrix4x4_0;
		matrix.M41 = 0f;
		matrix.M42 = 0f;
		matrix.M43 = 0f;
		Matrix4x4 matrix2 = Matrix4x4.Transpose(matrix);
		Vector3 vector5 = Vector3.TransformNormal(P_5 - vector, matrix2);
		Vector3 vector6 = Vector3.TransformNormal(Vector3.UnitY, matrix2);
		int count = P_0.Count;
		var (collection, num2) = lazy_1.Value;
		P_0.AddRange(collection);
		MathHelper.smethod_2955(P_0, count + num2, vector5);
		smethod_2754(P_0, P_1, vector5);
		smethod_2755(P_0, P_1, vector5);
		smethod_2760(P_0, P_1, vector5);
		smethod_2756(P_0, P_1, vector5, vector6);
		MathHelper.smethod_2941(P_0, count, P_0.Count, CS_0024_003C_003E8__locals10.matrix4x4_0);
		if (P_6)
		{
			smethod_2761(P_1, num, (Vector3 position) => CS_0024_003C_003E8__locals10.func_2(Vector3.Transform(position, CS_0024_003C_003E8__locals10.matrix4x4_0)));
		}
	}

	internal static (float Mid, float Half) smethod_2747(float P_0)
	{
		float num = smethod_2764(0.1f, 0.22f, P_0) * (1f - smethod_2764(0.62f, 0.9f, P_0));
		float num2 = ((P_0 < 0.74f) ? 1f : MathF.Pow(MathF.Max(0f, 1f - MathF.Pow((P_0 - 0.74f) / 0.26f, 1.7f)), 0.9f));
		float num3 = 0.7f + 0.3f * smethod_2764(0.03f, 0.13f, P_0);
		return (Mid: 0.0125f * num * MathF.Sin(P_0 * 2f * MathF.PI * 5.2f), Half: 0.074f * (1f - 0.16f * P_0) * num3 * num2);
	}

	internal static float smethod_2748(float P_0, float P_1)
	{
		float num = MathF.Abs(P_0);
		float num2 = smethod_2764(0.02f, 0.07f, P_1) * (1f - smethod_2764(0.66f, 0.74f, P_1));
		float num3 = ((num > 0.46f) ? MathF.Pow((1f - num) / 0.54f, 0.9f) : 1f);
		return 0.015f * (smethod_2747(P_1).Half / 0.074f) * (num3 - 0.45f * num2 * (1f - smethod_2764(0.3f, 0.4f, num)));
	}

	internal static Vector3 smethod_2749(float P_0, float P_1, float P_2)
	{
		var (num, num2) = smethod_2747(P_1);
		return new Vector3(num + P_0 * num2, 0.022f + 1.08f * P_1, P_2 * smethod_2748(P_0, P_1));
	}

	internal static float smethod_2750(float P_0, float P_1, float P_2, float P_3)
	{
		float num = MathF.Abs(P_0);
		float num2 = P_1 * 15f + P_2 * 2.1f;
		float num3 = 0.5f + 0.5f * MathF.Sin(P_3 * 2.6f + P_1 * 11f + MathF.Sin(P_3 * 1.3f + P_0 * 3f + P_1 * 5f) * 1.4f);
		float num4 = MathF.Pow(num, 4.2f) * (0.92f + 0.22f * num3);
		float x = MathF.Sin(P_0 * 4.3f + 1.7f * MathF.Sin(num2 * 1.1f)) + MathF.Sin(num2 * 2.9f + 2.1f * MathF.Sin(P_0 * 3.1f + num2 * 0.9f));
		float num5 = MathF.Pow(MathF.Max(0f, 1f - 1.5f * MathF.Abs(x)), 1.6f) * (0.36f + 0.42f * num3) * smethod_2764(0.3f, 0.52f, num);
		float num6 = 0.3f * (1f - smethod_2764(0f, 0.1f, P_1));
		float num7 = 0.5f * smethod_2764(0.84f, 1f, P_1);
		return Math.Clamp(num4 + num5 + num6 * num3 + num7, 0f, 1f);
	}

	internal static Vector3 smethod_2751(float P_0)
	{
		for (int i = 1; i < array.Length; i++)
		{
			if (P_0 <= array[i].At)
			{
				return Vector3.Lerp(array[i - 1].Color, array[i].Color, (P_0 - array[i - 1].At) / (array[i].At - array[i - 1].At));
			}
		}
		return array[^1].Color;
	}

	internal static float smethod_2752(int P_0)
	{
		float num = 2f * (float)P_0 / 18f - 1f;
		return MathF.Sin(num * MathF.PI * 0.5f) * 0.55f + num * 0.45f;
	}

	internal static (Vector3[,], Vector3[,]) smethod_2753(int P_0)
	{
		Vector3[,] array = new Vector3[77, 19];
		Vector3[,] array2 = new Vector3[77, 19];
		for (int i = 0; i <= 76; i++)
		{
			for (int j = 0; j <= 18; j++)
			{
				float num = smethod_2752(j);
				float num2 = (float)i / 76f;
				array[i, j] = smethod_2749(num, num2, P_0);
				Vector3 vector = smethod_2749(MathF.Min(1f, num + 0.03f), num2, P_0) - smethod_2749(MathF.Max(-1f, num - 0.03f), num2, P_0);
				Vector3 vector2 = smethod_2749(num, MathF.Min(1f, num2 + 0.004f), P_0) - smethod_2749(num, MathF.Max(0f, num2 - 0.004f), P_0);
				Vector3 vector3 = Vector3.Cross(vector, vector2);
				array2[i, j] = ((vector3.LengthSquared() < 1E-16f) ? (Vector3.UnitZ * P_0) : Vector3.Normalize((vector3.Z * (float)P_0 < 0f) ? (-vector3) : vector3));
			}
		}
		return (array, array2);
	}

	internal static void smethod_2754(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Struct239 @struct = default(Struct239);
		@struct.list_1 = P_0;
		float num = (float)(P_1 % 10000.0);
		@struct.array = new float[77, 19];
		@struct.array_0 = new float[77, 19];
		Struct240 struct2 = default(Struct240);
		for (int i = -1; i <= 1; i += 2)
		{
			if (P_2.Z * (float)i < -0.5f * P_2.Length())
			{
				continue;
			}
			if (i < 0)
			{
				(struct2.array, struct2.array_0) = valueTuple_2;
			}
			else
			{
				(struct2.array, struct2.array_0) = valueTuple_2_0;
			}
			for (int j = 0; j <= 76; j++)
			{
				for (int k = 0; k <= 18; k++)
				{
					@struct.array[j, k] = smethod_2750(smethod_2752(k), (float)j / 76f, i, num);
					@struct.array_0[j, k] = Vector3.Dot(smethod_2751(@struct.array[j, k]), vector3_1);
				}
			}
			for (int l = 0; l < 76; l++)
			{
				for (int m = 0; m < 18; m++)
				{
					smethod_2766(l, m, l, m + 1, l + 1, m + 1, ref @struct, ref struct2);
					smethod_2766(l, m, l + 1, m + 1, l + 1, m, ref @struct, ref struct2);
				}
			}
		}
	}

	internal static void smethod_2755(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Struct241 @struct = default(Struct241);
		@struct.list_1 = P_0;
		Struct242 struct2 = default(Struct242);
		Struct243 struct3 = default(Struct243);
		for (int i = 0; i < 9; i++)
		{
			struct2.@float = 0.1f + 0.06f * (float)i;
			float num = 0.5f + 0.5f * (float)Math.Sin(P_1 * 2.2 - (double)i * 0.8);
			Vector4 vector = new Vector4(smethod_2751(0.6f + 0.38f * num), 1f);
			Vector4 vector2 = new Vector4(1f, 0.3f, 0.04f, 0.3f + 0.35f * num);
			struct3.@int = -1;
			while (struct3.@int <= 1)
			{
				if (!(P_2.Z * (float)struct3.@int < 0f))
				{
					Vector4[] array = array_0[i % array_0.Length];
					for (int j = 0; j < array.Length; j++)
					{
						Vector4 vector3 = array[j];
						Vector3 vector4 = smethod_2767(vector3.X, vector3.Y, ref struct2, ref struct3);
						Vector3 vector5 = smethod_2767(vector3.Z, vector3.W, ref struct2, ref struct3);
						Vector3 vector6 = Vector3.Normalize(vector5 - vector4);
						Vector3 vector7 = new Vector3(0f - vector6.Y, vector6.X, 0f);
						smethod_2768(vector4 - vector6 * 0.0012f, vector5 + vector6 * 0.0012f, vector7 * 0.0021f, vector, 0.0012f, ref @struct, ref struct3);
						Vector3 vector8 = Vector3.UnitZ * ((float)struct3.@int * 0.0007f);
						Vector3 vector9 = vector7 * 0.0095f;
						for (int k = -1; k <= 1; k += 2)
						{
							@struct.list_1.Add(smethod_2769(vector4 + vector8, vector5 + vector8, vector5 + vector8 + vector9 * k, struct3.@int, vector2, new Vector3(1f, 1f, 0.001f)));
							@struct.list_1.Add(smethod_2769(vector4 + vector8, vector5 + vector8 + vector9 * k, vector4 + vector8 + vector9 * k, struct3.@int, vector2, new Vector3(1f, 0.001f, 0.001f)));
						}
					}
				}
				struct3.@int += 2;
			}
		}
	}

	internal static void smethod_2756(List<Struct316> P_0, double P_1, Vector3 P_2, Vector3 P_3)
	{
		Struct244 @struct = default(Struct244);
		@struct.@double = P_1;
		Vector4 vector = new Vector4(1f, 0.33f, 0.05f, 0.42f + 0.08f * (float)Math.Sin(@struct.@double * 3.1));
		Struct245 struct2 = default(Struct245);
		struct2.@int = -1;
		while (struct2.@int <= 1)
		{
			for (int i = 0; i < 40; i++)
			{
				(Vector3 Edge, Vector3 Far) tuple = smethod_2770(i, ref @struct, ref struct2);
				Vector3 item = tuple.Edge;
				Vector3 item2 = tuple.Far;
				(Vector3 Edge, Vector3 Far) tuple2 = smethod_2770(i + 1, ref @struct, ref struct2);
				Vector3 item3 = tuple2.Edge;
				Vector3 item4 = tuple2.Far;
				Vector3 vector3_ = item - Vector3.UnitZ * ((float)MathF.Sign(P_2.Z) * 0.02f);
				P_0.Add(new Struct316
				{
					vector3 = item,
					vector3_0 = item3,
					vector3_1 = item4,
					vector3_2 = vector3_,
					vector4 = vector,
					vector3_8 = new Vector3(1f, 1f, 0.001f)
				});
				P_0.Add(new Struct316
				{
					vector3 = item,
					vector3_0 = item4,
					vector3_1 = item2,
					vector3_2 = vector3_,
					vector4 = vector,
					vector3_8 = new Vector3(1f, 0.001f, 0.001f)
				});
			}
			struct2.@int += 2;
		}
		for (int j = 0; j < 30; j++)
		{
			float num = smethod_2765(j * 3 + 1);
			float num2 = smethod_2765(j * 3 + 2);
			float num3 = smethod_2765(j * 3 + 3);
			float num4 = (float)((@struct.@double * (0.9 + 0.6 * (double)num) + (double)num2) % 1.0);
			float num5 = 0.06f + 0.92f * ((float)j + num3 * 0.8f) / 30f;
			(float Mid, float Half) tuple3 = smethod_2747(num5);
			float item5 = tuple3.Mid;
			float item6 = tuple3.Half;
			float num6 = ((j % 3 == 2) ? ((num - 0.5f) * 0.8f) : ((j % 3 == 0) ? 0.9f : (-0.9f)));
			Vector3 vector2 = new Vector3(item5 + num6 * item6, 0.022f + 1.08f * num5, (num3 - 0.5f) * 0.02f) + P_3 * (0.05f * num4 - 0.03f);
			float num7 = (0.2f + 0.15f * num2) * (0.45f + 0.55f * num4);
			float num8 = ((j % 3 == 2) ? 0.03f : 0.054f) * (1f - 0.4f * num4);
			float num9 = MathF.Min(1f, num4 * 5f) * MathF.Pow(1f - num4, 0.6f);
			Class598.smethod_2744(P_0, vector2, P_3, num7, num8, @struct.@double * 0.45, j * 7, P_2, new Vector4(1f, 0.2f, 0.02f, 0.6f * num9), 0.02f, 0.022f, 7, true);
			Class598.smethod_2744(P_0, vector2, P_3, num7 * 0.72f, num8 * 0.62f, @struct.@double * 0.45, j * 7, P_2, new Vector4(1f, 0.5f, 0.08f, 0.78f * num9), 0.028f, 0.018f, 6, true);
			Class598.smethod_2744(P_0, vector2, P_3, num7 * 0.42f, num8 * 0.34f, @struct.@double * 0.45, j * 7, P_2, new Vector4(1f, 0.9f, 0.55f, 0.95f * num9), 0.036f, 0.012f, 5, true);
		}
	}

	internal static (List<Struct316>, int) smethod_2757()
	{
		List<Struct316> list = new List<Struct316>(4096);
		Vector3[] array = new Vector3[61];
		float[] array2 = new float[61];
		for (int i = 0; i <= 60; i++)
		{
			float num = (float)i / 60f;
			array[i] = new Vector3(0f, -0.03f - 0.225f * num, 0f);
			array2[i] = 0.0165f + 0.004f * MathF.Sin(MathF.PI * num) + 0.0011f * MathF.Cos((float)i * MathF.PI * 0.5f);
		}
		MathHelper.smethod_2966(list, array, array2, vector4_1, 14);
		int count = list.Count;
		Vector3[] array3 = new Vector3[97];
		float[] array4 = new float[array3.Length];
		for (int j = 0; j < array3.Length; j++)
		{
			float num2 = (float)j / (float)(array3.Length - 1);
			float x = num2 * 2f * MathF.PI * 6f;
			float num3 = 0.0178f + 0.004f * MathF.Sin(MathF.PI * num2);
			array3[j] = new Vector3(num3 * MathF.Cos(x), -0.04f - 0.205f * num2, num3 * MathF.Sin(x));
			array4[j] = 0.0021f;
		}
		MathHelper.smethod_2966(list, array3, array4, vector4, 5);
		smethod_2758(list, -0.036f, 0.0215f, 0.0055f);
		smethod_2758(list, -0.25f, 0.0205f, 0.0055f);
		MathHelper.smethod_2952(list, new Vector3(0f, 0.002f, 0f), new Vector3(0.05f, 0.032f, 0.027f), 3f, vector4, 12, 20);
		for (int k = -1; k <= 1; k += 2)
		{
			smethod_2759(list, vector4, new float[6] { 0.023f, 0.0205f, 0.0165f, 0.012f, 0.0075f, 0.0008f }, new Vector3((float)k * 0.03f, 0.002f, 0f), new Vector3((float)k * 0.08f, -0.006f, 0f), new Vector3((float)k * 0.128f, 0.004f, 0f), new Vector3((float)k * 0.162f, 0.036f, 0f), new Vector3((float)k * 0.172f, 0.082f, 0f), new Vector3((float)k * 0.156f, 0.13f, 0f));
			smethod_2759(list, vector4, new float[5] { 0.012f, 0.0105f, 0.0078f, 0.0045f, 0.0006f }, new Vector3((float)k * 0.095f, -0.002f, 0f), new Vector3((float)k * 0.112f, -0.03f, 0f), new Vector3((float)k * 0.108f, -0.058f, 0f), new Vector3((float)k * 0.088f, -0.074f, 0f), new Vector3((float)k * 0.07f, -0.07f, 0f));
			for (int l = -1; l <= 1; l += 2)
			{
				smethod_2759(list, vector4, new float[4] { 0.0095f, 0.0085f, 0.0055f, 0.0006f }, new Vector3((float)k * 0.03f, 0.018f, (float)l * 0.014f), new Vector3((float)k * 0.044f, 0.048f, (float)l * 0.016f), new Vector3((float)k * 0.04f, 0.082f, (float)l * 0.013f), new Vector3((float)k * 0.024f, 0.112f, (float)l * 0.0105f));
			}
			smethod_2759(list, vector4_0, new float[2] { 0.0245f, 0.0245f }, new Vector3((float)k * 0.063f, -0.0035f, 0f), new Vector3((float)k * 0.071f, -0.0048f, 0f));
			smethod_2759(list, vector4_0, new float[2] { 0.019f, 0.018f }, new Vector3((float)k * 0.126f, 0.003f, 0f), new Vector3((float)k * 0.1325f, 0.0075f, 0f));
			for (int m = 0; m < 12; m++)
			{
				float x2 = (float)m * MathF.PI / 6f;
				MathHelper.smethod_2951(list, new Vector3(0.0255f * MathF.Cos(x2), 0.002f + 0.0255f * MathF.Sin(x2), (float)k * 0.0245f), new Vector3(0.0048f), vector4, 4, 6);
			}
		}
		MathHelper.smethod_2952(list, new Vector3(0f, -0.264f, 0f), new Vector3(0.019f, 0.012f, 0.019f), 2.6f, vector4, 8, 14);
		Struct246 @struct = default(Struct246);
		for (int n = 0; n < 4; n++)
		{
			@struct.@float = ((float)n + 0.5f) * MathF.PI * 0.5f;
			smethod_2759(list, vector4, new float[5] { 0.008f, 0.0072f, 0.0058f, 0.004f, 0.0006f }, smethod_2771(0.012f, -0.262f, ref @struct), smethod_2771(0.027f, -0.276f, ref @struct), smethod_2771(0.031f, -0.298f, ref @struct), smethod_2771(0.023f, -0.319f, ref @struct), smethod_2771(0.01f, -0.33f, ref @struct));
		}
		return (list, count);
	}

	internal static void smethod_2758(List<Struct316> P_0, float P_1, float P_2, float P_3)
	{
		MathHelper.smethod_2952(P_0, new Vector3(0f, P_1, 0f), new Vector3(P_2, P_3, P_2), 2.6f, vector4, 8, 18);
	}

	internal static void smethod_2759(List<Struct316> P_0, Vector4 P_1, float[] P_2, params Vector3[] points)
	{
		if (points.Length > 2)
		{
			(points, P_2) = MathHelper.smethod_2929(points, P_2, (P_2[0] > 0.0125f) ? 4 : 3);
		}
		MathHelper.smethod_2966(P_0, points, P_2, P_1, (P_2[0] > 0.0125f) ? 12 : 8);
	}

	internal static void smethod_2760(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Struct247 @struct = default(Struct247);
		@struct.vector3 = P_2;
		@struct.@float = 0.5f + 0.5f * (float)Math.Sin(P_1 * 3.1);
		int count = P_0.Count;
		for (int i = -1; i <= 1; i += 2)
		{
			MathHelper.smethod_2952(P_0, new Vector3(0f, 0.002f, (float)i * 0.0235f), new Vector3(0.0215f, 0.0215f, 0.0135f), 2f, vector4_2, 10, 16);
		}
		MathHelper.smethod_2952(P_0, new Vector3(0f, -0.297f, 0f), new Vector3(0.0245f, 0.027f, 0.0245f), 2f, vector4_2, 12, 16);
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		int num = count;
		Span<Struct316> span2 = span.Slice(num, span.Length - num);
		for (int j = 0; j < span2.Length; j++)
		{
			ref Struct316 reference = ref span2[j];
			reference.vector3_7 = new Vector3(smethod_2772(reference.vector3, reference.vector3_4, ref @struct), smethod_2772(reference.vector3_0, reference.vector3_5, ref @struct), smethod_2772(reference.vector3_1, reference.vector3_6, ref @struct));
			reference.@float = 1f;
		}
		Vector4 vector = new Vector4(1f, 0.22f, 0.05f, 0.3f + 0.16f * @struct.@float);
		Vector3 vector2 = new Vector3(0f, 0.002f, (float)MathF.Sign(@struct.vector3.Z) * 0.04f);
		Class598.smethod_2745(P_0, vector2, 0.06f, @struct.vector3, vector);
		Class598.smethod_2745(P_0, new Vector3(0f, -0.297f, 0f) + Vector3.Normalize(@struct.vector3) * 0.036f, 0.06f, @struct.vector3, vector);
	}

	internal static void smethod_2761(double P_0, double P_1, Func<Vector3, Vector3> P_2)
	{
		list_1_0.Clear();
		for (int i = 0; i < 7; i++)
		{
			float num = (float)((P_0 * 0.3 + (double)i / 7.0) % 1.0);
			double num2 = P_0 * 3.0 + (double)i * 0.8975979010256552 + (double)num * 6.0;
			Vector3 arg = new Vector3(0.12f * (float)Math.Cos(num2), 0.022f + 1.08f * (1f - num), 0.12f * (float)Math.Sin(num2));
			list_1_0.Add(new Struct229(P_2(arg), new Vector4(1f, 0.85f, 0.45f, MathF.Sin(MathF.PI * num)), 2.4f, true));
		}
		double_0 += P_1 * 22.0;
		while (P_1 > 0.0 && double_0 >= 1.0 && list_1.Count < 96)
		{
			double_0 -= 1.0;
			float num3 = (float)random.NextDouble();
			Vector3 arg2 = new Vector3((float)(random.NextDouble() - 0.5) * 2f * 0.074f, 0.022f + 1.08f * num3, 0f);
			list_1.Add(new Struct238
			{
				vector3 = P_2(arg2),
				vector3_0 = new Vector3((float)(random.NextDouble() - 0.5) * 0.2f, 0.35f + (float)random.NextDouble() * 0.4f, (float)(random.NextDouble() - 0.5) * 0.2f),
				float_0 = 0.5f + (float)random.NextDouble() * 0.6f
			});
		}
		if (double_0 > 3.0)
		{
			double_0 = 3.0;
		}
		for (int num4 = list_1.Count - 1; num4 >= 0; num4--)
		{
			Struct238 value = list_1[num4];
			value.@float += (float)P_1;
			if (value.@float >= value.float_0)
			{
				list_1.RemoveAt(num4);
			}
			else
			{
				value.vector3 += value.vector3_0 * (float)P_1;
				value.vector3_0.X += (float)(random.NextDouble() - 0.5) * (float)P_1 * 0.8f;
				list_1[num4] = value;
			}
		}
	}

	public static void smethod_2762(List<Struct229> P_0)
	{
		foreach (Struct238 item in list_1)
		{
			float num = item.@float / item.float_0;
			Vector4 vector = ((num < 0.4f) ? Vector4.Lerp(new Vector4(1f, 0.95f, 0.5f, 1f), new Vector4(1f, 0.55f, 0.1f, 1f), num / 0.4f) : Vector4.Lerp(new Vector4(1f, 0.55f, 0.1f, 1f), new Vector4(0.8f, 0.12f, 0.05f, 1f), (num - 0.4f) / 0.6f));
			vector.W = 1f - num * num;
			P_0.Add(new Struct229(item.vector3, vector, 1.6f + 1.4f * (1f - num), false));
		}
		P_0.AddRange(list_1_0);
	}

	public static void smethod_2763()
	{
		list_1.Clear();
	}

	internal static float smethod_2764(float P_0, float P_1, float P_2)
	{
		float num = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0f, 1f);
		return num * num * (3f - 2f * num);
	}

	internal static float smethod_2765(int P_0)
	{
		double num = Math.Sin((double)P_0 * 127.1 + 311.7) * 43758.5453;
		return (float)(num - Math.Floor(num));
	}

	[CompilerGenerated]
	internal static void smethod_2766(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5, ref Struct239 P_6, ref Struct240 P_7)
	{
		Vector3 vector = P_7.array[P_0, P_1];
		Vector3 vector2 = P_7.array[P_2, P_3];
		Vector3 vector3 = P_7.array[P_4, P_5];
		if (!(Vector3.Cross(vector2 - vector, vector3 - vector).LengthSquared() < 1E-16f))
		{
			float num = P_6.array[P_0, P_1];
			float num2 = P_6.array[P_2, P_3];
			float num3 = P_6.array[P_4, P_5];
			float num4 = (num + num2 + num3) / 3f;
			Vector3 vector4 = smethod_2751(num4);
			Vector3 vector5 = Vector3.Normalize(P_7.array_0[P_0, P_1] + P_7.array_0[P_2, P_3] + P_7.array_0[P_4, P_5]);
			P_6.list_1.Add(new Struct316
			{
				vector3 = vector,
				vector3_0 = vector2,
				vector3_1 = vector3,
				vector3_2 = (vector + vector2 + vector3) / 3f - vector5 * 0.02f,
				vector3_3 = vector5,
				vector3_4 = P_7.array_0[P_0, P_1],
				vector3_5 = P_7.array_0[P_2, P_3],
				vector3_6 = P_7.array_0[P_4, P_5],
				vector4 = new Vector4(vector4, 1f),
				bool_1 = true,
				@float = 0.45f + 0.55f * smethod_2764(0.05f, 0.4f, num4),
				vector3_7 = new Vector3(P_6.array_0[P_0, P_1], P_6.array_0[P_2, P_3], P_6.array_0[P_4, P_5]) / Vector3.Dot(vector4, vector3_1)
			});
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2767(float P_0, float P_1, ref Struct242 P_2, ref Struct243 P_3)
	{
		float num = P_2.@float + P_1 * 0.04f;
		return smethod_2749(0f, num, P_3.@int) + Vector3.UnitX * (P_0 * 0.0155f);
	}

	[CompilerGenerated]
	internal static void smethod_2768(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector4 P_3, float P_4, ref Struct241 P_5, ref Struct243 P_6)
	{
		Vector3 vector = Vector3.UnitZ * ((float)P_6.@int * P_4);
		P_5.list_1.Add(new Struct316
		{
			vector3 = P_0 - P_2 + vector,
			vector3_0 = P_0 + P_2 + vector,
			vector3_1 = P_1 + P_2 + vector,
			vector3_2 = P_0 - vector * 20f,
			vector4 = P_3
		});
		P_5.list_1.Add(new Struct316
		{
			vector3 = P_0 - P_2 + vector,
			vector3_0 = P_1 + P_2 + vector,
			vector3_1 = P_1 - P_2 + vector,
			vector3_2 = P_0 - vector * 20f,
			vector4 = P_3
		});
	}

	[CompilerGenerated]
	internal static Struct316 smethod_2769(Vector3 P_0, Vector3 P_1, Vector3 P_2, int P_3, Vector4 P_4, Vector3 P_5)
	{
		return new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_1,
			vector3_1 = P_2,
			vector3_2 = P_0 - Vector3.UnitZ * ((float)P_3 * 0.02f),
			vector4 = P_4,
			vector3_8 = P_5
		};
	}

	[CompilerGenerated]
	internal static (Vector3 Edge, Vector3 Far) smethod_2770(int P_0, ref Struct244 P_1, ref Struct245 P_2)
	{
		float num = (float)P_0 / 40f;
		Vector3 obj = smethod_2749(P_2.@int, num, 1f);
		float num2 = 0.04f + 0.01f * (float)Math.Sin(P_1.@double * 5.0 - (double)P_0 * 0.9 + (double)P_2.@int);
		return (Edge: obj, Far: obj + new Vector3(P_2.@int, 0.9f * smethod_2764(0.86f, 1f, num), 0f) * num2);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2771(float P_0, float P_1, ref Struct246 P_2)
	{
		return new Vector3(P_0 * MathF.Cos(P_2.@float), P_1, P_0 * MathF.Sin(P_2.@float));
	}

	[CompilerGenerated]
	internal static float smethod_2772(Vector3 P_0, Vector3 P_1, ref Struct247 P_2)
	{
		Vector3 vector = Vector3.Normalize(P_2.vector3 - P_0);
		float num = MathF.Max(0f, Vector3.Dot(P_1, vector));
		float x = MathF.Max(0f, Vector3.Dot(P_1, Vector3.Normalize(vector + new Vector3(0.35f, -0.65f, 0f))));
		return 0.45f + (0.65f + 0.45f * P_2.@float) * num * num + 6f * MathF.Pow(x, 60f);
	}
}
