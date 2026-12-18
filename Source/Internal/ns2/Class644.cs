using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class644
{
	internal sealed class Class645
	{
		public List<Struct316> list_1 = new List<Struct316>(8192);

		public List<(int First, float Amount, float Ground)> list_1_0 = new List<(int, float, float)>();

		public void method_1681(float P_0, float P_1 = 1f)
		{
			list_1_0.Add((list_1.Count, P_0, P_1));
		}
	}

	[CompilerGenerated]
	internal static class Class646
	{
		public static Func<Vector3, Vector3> func_2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct296
	{
		public Vector3 vector3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct297
	{
		public Vector3[] array;

		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;
	}

	[CompilerGenerated]
	internal sealed class Class647
	{
		public float @float;

		public float float_0;

		public List<Struct316> list_1;

		public Vector3 vector3;

		internal float method_1682(float P_0)
		{
			return MathF.Exp((0f - (P_0 - @float)) * (P_0 - @float) / 0.55f);
		}

		internal float method_1683(float P_0)
		{
			return float_0 * (0.75f + 0.25f * method_1682(P_0));
		}

		internal float method_1684(float P_0)
		{
			return float_0;
		}

		internal float method_1685(float P_0)
		{
			return 0.25f * float_0 + 0.75f * method_1682(P_0);
		}

		internal void method_1686(Vector4 P_0, float P_1, Func<float, float> P_2, (float Up, float Alpha)[] rows)
		{
			Struct298 @struct = default(Struct298);
			@struct.vector4 = P_0;
			@struct.@float = P_1;
			Struct299 struct2 = default(Struct299);
			for (int i = 0; i < 56; i++)
			{
				float num = 2.75f * (2f * (float)i / 56f - 1f);
				float num2 = 2.75f * (2f * (float)(i + 1) / 56f - 1f);
				float num3 = P_2(num) * smethod_3069(num);
				float num4 = P_2(num2) * smethod_3069(num2);
				for (int j = 0; j + 1 < rows.Length; j++)
				{
					Vector3 vector = method_1688(num, rows[j].Up, ref @struct);
					Vector3 vector2 = method_1688(num2, rows[j].Up, ref @struct);
					Vector3 vector3 = method_1688(num2, rows[j + 1].Up, ref @struct);
					Vector3 vector4 = method_1688(num, rows[j + 1].Up, ref @struct);
					struct2.vector3 = vector - Vector3.UnitZ;
					float num5 = rows[j].Alpha * num3;
					float num6 = rows[j].Alpha * num4;
					float num7 = rows[j + 1].Alpha * num4;
					float num8 = rows[j + 1].Alpha * num3;
					method_1687(vector, vector2, vector3, num5, num6, num7, ref @struct, ref struct2);
					method_1687(vector, vector3, vector4, num5, num7, num8, ref @struct, ref struct2);
				}
			}
		}

		internal void method_1687(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, float P_5, ref Struct298 P_6, ref Struct299 P_7)
		{
			if (!(P_3 + P_4 + P_5 < 0.004f))
			{
				list_1.Add(new Struct316
				{
					vector3 = P_0,
					vector3_0 = P_1,
					vector3_1 = P_2,
					vector3_2 = P_7.vector3,
					vector4 = P_6.vector4,
					vector3_8 = new Vector3(P_3, P_4, P_5)
				});
			}
		}

		internal Vector3 method_1688(float P_0, float P_1, ref Struct298 P_2)
		{
			float num = 3.1499999f + 0.03f * P_0 * P_0 + P_1;
			Vector3 vector = new Vector3(P_0, num, smethod_3057(P_0, num) + 0.05f);
			return vector + Vector3.Normalize(vector3 - vector) * P_2.@float;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct298
	{
		public Vector4 vector4;

		public float @float;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct299
	{
		public Vector3 vector3;
	}

	internal static readonly Vector4 vector4 = new Vector4(0.9f, 0.905f, 0.925f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.6f, 0.61f, 0.64f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.075f, 0.08f, 0.1f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.115f, 0.115f, 0.13f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(0.185f, 0.19f, 0.215f, 1f);

	internal static readonly Vector4 vector4_4 = new Vector4(0.36f, 0.37f, 0.41f, 1f);

	internal static readonly Vector4 vector4_5 = new Vector4(0.52f, 0.54f, 0.58f, 1f);

	internal const float @float = 4.45f;

	internal static readonly Lazy<Class645> lazy_1 = new Lazy<Class645>(smethod_3058);

	public static void smethod_3055(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		P_2 /= 0.05859375f;
		int count = P_0.Count;
		Class645 value = lazy_1.Value;
		P_0.AddRange(value.list_1);
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		int num = count;
		Span<Struct316> span2 = span.Slice(num, span.Length - num);
		for (int i = 0; i < value.list_1_0.Count; i++)
		{
			(int First, float Amount, float Ground) tuple = value.list_1_0[i];
			int item = tuple.First;
			float item2 = tuple.Amount;
			float item3 = tuple.Ground;
			int num2 = ((i + 1 < value.list_1_0.Count) ? value.list_1_0[i + 1].First : value.list_1.Count);
			if (item2 > 0f)
			{
				num = item;
				MathHelper.smethod_2957(span2.Slice(num, num2 - num), P_2, item2, item3);
			}
		}
		smethod_3065(P_0, P_1, P_2);
		MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateScale(0.05859375f));
	}

	internal static Vector3 smethod_3056(Vector3 P_0)
	{
		Vector3 result = P_0;
		result.Z = P_0.Z - 0.048f * P_0.X * P_0.X;
		return result;
	}

	internal static float smethod_3057(float P_0, float P_1)
	{
		float num = MathF.Pow(MathF.Abs(P_0) / 3.72f, 4.5f) + MathF.Pow(MathF.Abs(P_1 - 4.45f) / 1.78f, 4.5f);
		return 6.3f + 0.95f * MathF.Pow(MathF.Max(0f, 1f - num), 2f / 9f) - 0.048f * P_0 * P_0;
	}

	internal static Class645 smethod_3058()
	{
		Class645 @class = new Class645();
		List<Struct316> list_ = @class.list_1;
		@class.method_1681(0f);
		MathHelper.smethod_2952(list_, new Vector3(0f, 4.45f, 4.25f), new Vector3(4.02f, 2.1f, 0.85f), 4.5f, vector4_2, 12, 32);
		@class.method_1681(0.3f, 0.98f);
		MathHelper.smethod_2952(list_, new Vector3(0f, 4.45f, 5.5f), new Vector3(4.22f, 2.22f, 1.45f), 4.5f, vector4, 22, 44, smethod_3056);
		@class.method_1681(0f);
		smethod_3063(list_, 4.235f, 2.235f, 5.02f, 0.035f, vector4_0);
		for (int i = -3; i <= 3; i++)
		{
			MathHelper.smethod_2952(list_, smethod_3056(new Vector3((float)i * 0.52f, 6.64f, 5.55f)), new Vector3(0.16f, 0.06f, 0.42f), 3f, vector4_2, 6, 10);
		}
		@class.method_1681(1.5f, 0.75f);
		MathHelper.smethod_2952(list_, new Vector3(0f, 4.45f, 6.3f), new Vector3(3.72f, 1.78f, 0.95f), 4.5f, vector4_1, 22, 48, smethod_3056);
		@class.method_1681(0.9f);
		smethod_3059(list_);
		for (int j = -1; j <= 1; j += 2)
		{
			@class.method_1681(0.3f, 0.98f);
			MathHelper.smethod_2952(list_, new Vector3((float)j * 4.42f, 4.5f, 2.55f), new Vector3(0.26f, 0.66f, 2.45f), 3.6f, vector4, 14, 26);
			@class.method_1681(0f);
			for (int k = 0; k < 4; k++)
			{
				MathHelper.smethod_2952(list_, new Vector3((float)j * 4.665f, 4.21f + (float)k * 0.17f, 1.45f), new Vector3(0.045f, 0.05f, 0.52f), 2.6f, vector4_2, 6, 10);
			}
			@class.method_1681(0.9f);
			MathHelper.smethod_2952(list_, new Vector3((float)j * 4.6f, 4.5f, 3.95f), new Vector3(0.13f, 0.34f, 0.34f), 2.2f, vector4_5, 10, 18);
			@class.method_1681(0f);
			smethod_3064(list_, Vector3.UnitY, 0.6f, 0.13f, new Vector3((float)j * 4.36f, 4.5f, 1.7f), new Vector3((float)j * 4.4f, 4.5299997f, -0.6f), new Vector3((float)j * 4.42f, 4.6099997f, -2.6f), new Vector3((float)j * 4.28f, 4.6699996f, -3.85f), new Vector3((float)j * 3.6f, 4.71f, -4.36f), new Vector3((float)j * 2.2f, 4.73f, -4.46f), new Vector3(0f, 4.73f, -4.5f));
		}
		smethod_3064(list_, Vector3.UnitX, 0.58f, 0.13f, new Vector3(0f, 6.55f, 5f), new Vector3(0f, 7.75f, 4.62f), new Vector3(0f, 8.36f, 3.85f), new Vector3(0f, 8.5f, 2.2f), new Vector3(0f, 8.5f, -1.6f), new Vector3(0f, 8.4f, -3.5f), new Vector3(0f, 7.8f, -4.36f), new Vector3(0f, 6.4f, -4.5f), new Vector3(0f, 5.2f, -4.52f));
		@class.method_1681(0.9f);
		float[] array = new float[2] { 2.35f, 1.75f };
		foreach (float z in array)
		{
			MathHelper.smethod_2952(list_, new Vector3(0f, 8.62f, z), new Vector3(0.74f, 0.1f, 0.1f), 4f, vector4_5, 8, 14);
		}
		@class.method_1681(0f);
		MathHelper.smethod_2952(list_, new Vector3(0f, 4.73f, -4.42f), new Vector3(2.15f, 1.15f, 0.34f), 3.2f, vector4_2, 14, 30);
		@class.method_1681(0.3f, 0.98f);
		MathHelper.smethod_2952(list_, new Vector3(0f, 4.73f, -4.62f), new Vector3(1.95f, 0.98f, 0.36f), 3.2f, vector4, 14, 30);
		@class.method_1681(0.8f, 0.95f);
		smethod_3060(list_, new Vector3(0f, 4.73f, -4.9f), 0.7f, 0.34f);
		return @class;
	}

	internal static void smethod_3059(List<Struct316> P_0)
	{
		Vector3[] array = new Vector3[97];
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float x = MathF.PI * 2f * (float)i / (float)(array.Length - 1);
			float x2 = MathF.Cos(x);
			float x3 = MathF.Sin(x);
			float num = (float)MathF.Sign(x2) * MathF.Pow(MathF.Abs(x2), 4f / 9f) * 3.72f;
			float num2 = (float)MathF.Sign(x3) * MathF.Pow(MathF.Abs(x3), 4f / 9f) * 1.78f;
			float num3 = 0.5f;
			float num4 = 1f;
			for (int j = 0; j < 20; j++)
			{
				float num5 = (num3 + num4) * 0.5f;
				if (smethod_3066(num * num5, num2 * num5, 3.72f, 1.78f, 6.3f, 0.95f) > smethod_3066(num * num5, num2 * num5, 4.22f, 2.22f, 5.5f, 1.45f))
				{
					num3 = num5;
				}
				else
				{
					num4 = num5;
				}
			}
			array[i] = smethod_3056(new Vector3(num * num3, 4.45f + num2 * num3, smethod_3066(num * num3, num2 * num3, 4.22f, 2.22f, 5.5f, 1.45f)));
			array2[i] = 0.085f;
		}
		MathHelper.smethod_2966(P_0, array, array2, vector4_0 * 0.62f + new Vector4(0f, 0f, 0f, 0.38f), 7);
	}

	internal static void smethod_3060(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3)
	{
		Struct296 @struct = default(Struct296);
		@struct.vector3 = P_1;
		Vector4 vector = vector4_0 * 0.5f + new Vector4(0f, 0f, 0f, 0.5f);
		for (int i = 0; i < 48; i++)
		{
			float num = P_2 * ((i % 4 < 2) ? 1f : 0.93f);
			float num2 = P_2 * (((i + 1) % 4 < 2) ? 1f : 0.93f);
			float x = MathF.PI * 2f * ((float)i + 0.5f) / 48f;
			Vector3 vector2 = new Vector3(MathF.Cos(x), MathF.Sin(x), 0f);
			Vector3 vector3 = Vector3.Normalize(vector2 - Vector3.UnitZ);
			smethod_3061(P_0, smethod_3067(i, num, 0.2f, ref @struct), smethod_3067(i + 1, num2, 0.2f, ref @struct), smethod_3067(i + 1, num2, (0f - P_3) * 0.8f, ref @struct), smethod_3067(i, num, (0f - P_3) * 0.8f, ref @struct), vector2, vector);
			smethod_3061(P_0, smethod_3067(i, num, (0f - P_3) * 0.8f, ref @struct), smethod_3067(i + 1, num2, (0f - P_3) * 0.8f, ref @struct), smethod_3067(i + 1, P_2 * 0.8f, 0f - P_3, ref @struct), smethod_3067(i, P_2 * 0.8f, 0f - P_3, ref @struct), vector3, vector4_5);
			smethod_3061(P_0, smethod_3067(i, P_2 * 0.8f, 0f - P_3, ref @struct), smethod_3067(i + 1, P_2 * 0.8f, 0f - P_3, ref @struct), smethod_3067(i + 1, 0f, (0f - P_3) * 0.86f, ref @struct), smethod_3067(i, 0f, (0f - P_3) * 0.86f, ref @struct), -Vector3.UnitZ, vector);
		}
	}

	internal static void smethod_3061(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector4 P_6)
	{
		smethod_3062(P_0, P_1, P_2, P_3, P_5, P_5, P_5, P_6);
		smethod_3062(P_0, P_1, P_3, P_4, P_5, P_5, P_5, P_6);
	}

	internal static void smethod_3062(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector3 P_6, Vector4 P_7)
	{
		if (!(Vector3.Cross(P_2 - P_1, P_3 - P_1).LengthSquared() < 1E-12f))
		{
			Vector3 vector = Vector3.Normalize(P_4 + P_5 + P_6);
			P_0.Add(new Struct316
			{
				vector3 = P_1,
				vector3_0 = P_2,
				vector3_1 = P_3,
				vector3_2 = (P_1 + P_2 + P_3) / 3f - vector * 0.3f,
				vector3_3 = vector,
				vector3_4 = P_4,
				vector3_5 = P_5,
				vector3_6 = P_6,
				vector4 = P_7,
				bool_1 = true,
				@float = 0.55f
			});
		}
	}

	internal static void smethod_3063(List<Struct316> P_0, float P_1, float P_2, float P_3, float P_4, Vector4 P_5)
	{
		Vector3[] array = new Vector3[49];
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float x = MathF.PI * 2f * (float)i / (float)(array.Length - 1);
			float x2 = MathF.Cos(x);
			float x3 = MathF.Sin(x);
			array[i] = smethod_3056(new Vector3((float)MathF.Sign(x2) * MathF.Pow(MathF.Abs(x2), 4f / 9f) * P_1, 4.45f + (float)MathF.Sign(x3) * MathF.Pow(MathF.Abs(x3), 4f / 9f) * P_2, P_3));
			array2[i] = P_4;
		}
		MathHelper.smethod_2966(P_0, array, array2, P_5, 5);
	}

	internal static void smethod_3064(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, params Vector3[] points)
	{
		Struct297 @struct = default(Struct297);
		@struct.vector3 = P_1;
		@struct.@float = P_2;
		@struct.float_0 = P_3;
		@struct.array = MathHelper.smethod_2929(points, new float[points.Length], 4).Spine;
		(float, float, float)[] array = new(float, float, float)[10]
		{
			(-1f, -1f, -1f),
			(-1f, 0.4f, -0.8f),
			(-0.9f, 1f, -0.3f),
			(-0.78f, 1f, 0f),
			(-0.72f, 1f, 0f),
			(0.72f, 1f, 0f),
			(0.78f, 1f, 0f),
			(0.9f, 1f, 0.3f),
			(1f, 0.4f, 0.8f),
			(1f, -1f, 1f)
		};
		@struct.vector3_0 = new Vector3(0f, 4f, 0f);
		for (int i = 0; i + 1 < @struct.array.Length; i++)
		{
			for (int j = 0; j + 1 < array.Length; j++)
			{
				(Vector3, Vector3) tuple = smethod_3068(i, array[j], ref @struct);
				Vector3 item = tuple.Item1;
				Vector3 item2 = tuple.Item2;
				(Vector3, Vector3) tuple2 = smethod_3068(i, array[j + 1], ref @struct);
				Vector3 item3 = tuple2.Item1;
				Vector3 item4 = tuple2.Item2;
				(Vector3, Vector3) tuple3 = smethod_3068(i + 1, array[j + 1], ref @struct);
				Vector3 item5 = tuple3.Item1;
				Vector3 item6 = tuple3.Item2;
				(Vector3, Vector3) tuple4 = smethod_3068(i + 1, array[j], ref @struct);
				Vector3 item7 = tuple4.Item1;
				Vector3 item8 = tuple4.Item2;
				bool flag = ((j == 3 || j == 5) ? true : false);
				bool flag2 = flag && i % 2 == 0;
				smethod_3062(P_0, item, item3, item5, item2, item4, item6, flag2 ? vector4_4 : vector4_3);
				smethod_3062(P_0, item, item5, item7, item2, item6, item8, flag2 ? vector4_4 : vector4_3);
			}
		}
	}

	internal static void smethod_3065(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class647 CS_0024_003C_003E8__locals13 = new Class647();
		CS_0024_003C_003E8__locals13.list_1 = P_0;
		CS_0024_003C_003E8__locals13.vector3 = P_2;
		if (!(CS_0024_003C_003E8__locals13.vector3.Z < 4f))
		{
			CS_0024_003C_003E8__locals13.float_0 = 0.8f + 0.2f * (float)Math.Sin(P_1 * 2.2);
			CS_0024_003C_003E8__locals13.@float = (float)(P_1 * 0.35 % 1.0) * 8f - 4f;
			Vector4 vector = new Vector4(0.16f, 0.7f, 1f, 1f);
			Vector4 vector2 = vector;
			vector2.W = 0.34f;
			CS_0024_003C_003E8__locals13.method_1686(vector2, 0.03f, (float num) => CS_0024_003C_003E8__locals13.float_0 * (0.75f + 0.25f * CS_0024_003C_003E8__locals13.method_1682(num)), new(float, float)[5]
			{
				(-0.26f, 0f),
				(-0.1f, 0.4f),
				(0f, 1f),
				(0.14f, 0.42f),
				(0.42f, 0f)
			});
			vector2 = vector;
			vector2.W = 0.95f;
			CS_0024_003C_003E8__locals13.method_1686(vector2, 0.1f, (float num) => CS_0024_003C_003E8__locals13.float_0, new(float, float)[4]
			{
				(-0.055f, 0f),
				(-0.022f, 1f),
				(0.022f, 1f),
				(0.055f, 0f)
			});
			CS_0024_003C_003E8__locals13.method_1686(new Vector4(0.82f, 0.96f, 1f, 0.95f), 0.17f, (float num) => 0.25f * CS_0024_003C_003E8__locals13.float_0 + 0.75f * CS_0024_003C_003E8__locals13.method_1682(num), new(float, float)[3]
			{
				(-0.04f, 0f),
				(0f, 1f),
				(0.04f, 0f)
			});
		}
	}

	[CompilerGenerated]
	internal static float smethod_3066(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5)
	{
		return P_4 + P_5 * MathF.Pow(MathF.Max(0f, 1f - MathF.Pow(MathF.Abs(P_0) / P_2, 4.5f) - MathF.Pow(MathF.Abs(P_1) / P_3, 4.5f)), 2f / 9f);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3067(int P_0, float P_1, float P_2, ref Struct296 P_3)
	{
		float x = MathF.PI * 2f * (float)P_0 / 48f;
		return P_3.vector3 + new Vector3(MathF.Cos(x) * P_1, MathF.Sin(x) * P_1, P_2);
	}

	[CompilerGenerated]
	internal static (Vector3, Vector3) smethod_3068(int P_0, (float X, float Up, float Tilt) s, ref Struct297 P_2)
	{
		Vector3 vector = Vector3.Normalize(Vector3.Cross(Vector3.Normalize(P_2.array[Math.Min(P_0 + 1, P_2.array.Length - 1)] - P_2.array[Math.Max(P_0 - 1, 0)]), P_2.vector3));
		if (Vector3.Dot(vector, P_2.array[P_0] - P_2.vector3_0) < 0f)
		{
			vector = -vector;
		}
		return (P_2.array[P_0] + P_2.vector3 * (s.X * P_2.@float) + vector * (s.Up * P_2.float_0), Vector3.Normalize(vector * (1f - 0.7f * MathF.Abs(s.Tilt)) + P_2.vector3 * s.Tilt));
	}

	[CompilerGenerated]
	internal static float smethod_3069(float P_0)
	{
		float num = Math.Clamp((1f - MathF.Abs(P_0) / 2.75f) / 0.55f, 0f, 1f);
		return num * num * (3f - 2f * num);
	}
}
