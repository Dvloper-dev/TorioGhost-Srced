using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class658
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class659
	{
		public static readonly Class659 class659 = new Class659();

		public static Func<float, Vector3> func_2;

		public static Func<float, Vector3> func_2_0;

		internal Vector3 method_1726(float P_0)
		{
			float x = (P_0 + 1f) * MathF.PI;
			return smethod_3117(MathF.Sin(x) * 0.036f, 0.104f + MathF.Cos(x) * 0.025f, 0.003f);
		}

		internal Vector3 method_1727(float P_0)
		{
			return smethod_3117(0f, 0.108f - 0.006f * (P_0 + 1f) * 0.5f, 0.003f);
		}
	}

	[CompilerGenerated]
	internal sealed class Class660
	{
		public int @int;

		internal Vector3 method_1728(float P_0)
		{
			return smethod_3117((float)@int * 0.009f + P_0 * 0.009f, 0.101f - 0.006f * (1f - P_0 * P_0), 0.003f);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct307
	{
		public float @float;
	}

	internal static readonly Vector4 vector4 = new Vector4(0.1f, 0.09f, 0.11f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(1f, 0.62f, 0.8f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(1f, 0.55f, 0.72f, 1f);

	internal const float @float = 0.008f;

	internal const float float_0 = 0.0042f;

	internal const float float_1 = 0.1f;

	internal const float float_2 = 0.122f;

	internal const float float_3 = 0.1f;

	internal const float float_4 = 0.15f;

	internal static readonly Vector3 vector3 = new Vector3(0.44f, 0.14f, 0.03f);

	internal static List<Struct316>? list_1;

	internal static List<Struct316>? list_1_0;

	internal static List<Struct316>? list_1_1;

	internal static Vector3[]? array;

	internal static List<Struct316>[]? array_0;

	internal static readonly (float X, float H, float Lean)[] array_1 = new(float, float, float)[3]
	{
		(-0.022f, 0.05f, 0.1f),
		(0.006f, 0.042f, -0.35f),
		(0.03f, 0.032f, -0.8f)
	};

	internal const float float_5 = 0.25f;

	internal static float smethod_3116(float P_0)
	{
		float num = ((P_0 < 0.1f) ? ((0.1f - P_0) / 0.1f) : ((P_0 - 0.1f) / 0.15f));
		if (!(num >= 1f))
		{
			return 0.122f * MathF.Sqrt(1f - num * num);
		}
		return 0f;
	}

	internal static Vector3 smethod_3117(float P_0, float P_1, float P_2)
	{
		float num = smethod_3116(P_1);
		float z = MathF.Sqrt(MathF.Max(0f, num * num - P_0 * P_0));
		Vector3 vector = Vector3.Normalize(new Vector3(P_0, 0f, z));
		return new Vector3(P_0, P_1, z) + vector * P_2;
	}

	public static void smethod_3118(List<Struct316> P_0, double P_1, Vector3 P_2, Matrix4x4 P_3, bool P_4 = false)
	{
		smethod_3119();
		int count = P_0.Count;
		float num = (float)Math.Sin(P_1 * 2.2) * 0.012f;
		int count2 = P_0.Count;
		P_0.AddRange(list_1);
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		Vector3[] array = Class658.array;
		for (int i = 0; i < array.Length; i++)
		{
			ref Struct316 reference = ref span[count2 + i];
			reference.vector3.X += num * array[i].X;
			reference.vector3_0.X += num * array[i].Y;
			reference.vector3_1.X += num * array[i].Z;
		}
		float num2 = (float)Math.Sin(P_1 * 3.0) * 0.15f;
		for (int j = -1; j <= 1; j += 2)
		{
			MathHelper.smethod_2942(P_0, list_1_0, smethod_3124(j, num2));
		}
		float num3 = (float)Math.Sin(P_1 * 2.3) * 0.1f;
		for (int k = 0; k < array_1.Length; k++)
		{
			Vector3 vector = new Vector3(array_1[k].X, 0.236f, -0.01f);
			MathHelper.smethod_2942(P_0, array_0[k], MathHelper.smethod_2946(vector, Vector3.UnitZ, array_1[k].Lean + num3));
		}
		P_0.AddRange(list_1_1);
		float num4 = (float)Math.Sin(P_1 * 2.0) * 0.03f;
		float radians = (float)(Math.Sin(P_1 * 0.6) * 0.45 + (P_4 ? 0.25 : (-0.25)));
		Matrix4x4 matrix4x = Matrix4x4.CreateRotationZ((float)Math.Sin(P_1 * 1.3) * 0.08f) * Matrix4x4.CreateRotationY(radians) * Matrix4x4.CreateTranslation(new Vector3(P_4 ? (0f - vector3.X) : vector3.X, vector3.Y + num4, vector3.Z)) * P_3 * Matrix4x4.CreateTranslation(P_2);
		MathHelper.smethod_2941(P_0, count, P_0.Count, matrix4x);
	}

	internal static void smethod_3119()
	{
		if (list_1 != null)
		{
			return;
		}
		List<Struct316> list = new List<Struct316>(2048);
		Vector3[] array = new Vector3[21];
		float[] array2 = new float[21];
		Vector3[] array3 = new Vector3[21];
		float[] array4 = new float[21];
		float num = 0f;
		float num2 = 0.25f;
		for (int i = 0; i <= 20; i++)
		{
			float num3 = num + (num2 - num) * (float)i / 20f;
			array[i] = new Vector3(0f, num3, 0f);
			array2[i] = smethod_3116(num3);
			array3[i] = new Vector3(0f, num - 0.008f + (num2 - num + 0.016f) * (float)i / 20f, 0f);
			array4[i] = smethod_3116(Math.Clamp(num + (num2 - num) * (float)i / 20f, num, num2)) + 0.008f;
		}
		array4[0] = (array4[20] = 0f);
		MathHelper.smethod_2966(list, array, array2, vector4, 20);
		int count = list.Count;
		MathHelper.smethod_2966(list, array3, array4, vector4_0, 20);
		smethod_3126(list, count);
		Vector3[] array5 = new Vector3[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			array5[j] = new Vector3(smethod_3121(list[j].vector3), smethod_3121(list[j].vector3_0), smethod_3121(list[j].vector3_1));
		}
		smethod_3122(list, 0, 0f);
		List<Struct316> list2 = new List<Struct316>(512);
		smethod_3123(list2);
		List<Struct316>[] array6 = new List<Struct316>[array_1.Length];
		for (int k = 0; k < array_1.Length; k++)
		{
			(float X, float H, float Lean) tuple = array_1[k];
			float item = tuple.X;
			float item2 = tuple.H;
			Vector3 vector = new Vector3(item, num2 - 0.014f, -0.01f);
			array6[k] = new List<Struct316>(512);
			smethod_3125(array6[k], vector + new Vector3(0f, item2 * 0.55f, 0f), new Vector3(0.014f, item2 * 0.55f, 0.01f), 0.0064000003f);
		}
		List<Struct316> list3 = new List<Struct316>(1024);
		int num4 = 0;
		smethod_3120(list3, delegate(float P_0)
		{
			float x = (P_0 + 1f) * MathF.PI;
			return smethod_3117(MathF.Sin(x) * 0.036f, 0.104f + MathF.Cos(x) * 0.025f, 0.003f);
		}, 24);
		MathHelper.smethod_2951(list3, smethod_3117(0f, 71f / (200f * MathF.PI), 0.004f), new Vector3(0.011f, 0.0075f, 0.006f), vector4_0, 6, 10);
		smethod_3120(list3, (float P_0) => smethod_3117(0f, 0.108f - 0.006f * (P_0 + 1f) * 0.5f, 0.003f), 4);
		int @int;
		for (@int = -1; @int <= 1; @int += 2)
		{
			smethod_3120(list3, (float P_0) => smethod_3117((float)@int * 0.009f + P_0 * 0.009f, 0.101f - 0.006f * (1f - P_0 * P_0), 0.003f));
		}
		for (int num5 = -1; num5 <= 1; num5 += 2)
		{
			Vector3 position = smethod_3117((float)num5 * 0.074f, 0.108f, -0.001f);
			int count2 = list3.Count;
			MathHelper.smethod_2951(list3, Vector3.Zero, new Vector3(0.018f, 0.016f, 0.006f), vector4_1, 8, 12);
			MathHelper.smethod_2941(list3, count2, list3.Count, Matrix4x4.CreateRotationY(MathF.Atan2(position.X, position.Z)) * Matrix4x4.CreateTranslation(position));
		}
		for (int num6 = num4; num6 < list3.Count; num6++)
		{
			Struct316 value = list3[num6];
			value.bool_1 = false;
			list3[num6] = value;
		}
		list_1_0 = list2;
		array_0 = array6;
		list_1_1 = list3;
		Class658.array = array5;
		list_1 = list;
	}

	internal static void smethod_3120(List<Struct316> P_0, Func<float, Vector3> P_1, int P_2 = 10)
	{
		Vector3[] array = new Vector3[P_2 + 1];
		float[] array2 = new float[P_2 + 1];
		for (int i = 0; i <= P_2; i++)
		{
			float arg = -1f + 2f * (float)i / (float)P_2;
			array[i] = P_1(arg);
			array2[i] = 0.0042f * ((i == 0 || i == P_2) ? 0.6f : 1f);
		}
		MathHelper.smethod_2966(P_0, array, array2, vector4_0, 8);
	}

	internal static float smethod_3121(Vector3 P_0)
	{
		float num = MathF.Sqrt(P_0.X * P_0.X + P_0.Z * P_0.Z);
		if (num < 1E-05f)
		{
			return 0f;
		}
		float x = Math.Clamp((0f - P_0.Z) / num, 0f, 1f);
		return smethod_3127(P_0.Y, 0.045f, 0.05f) * MathF.Pow(x, 6f);
	}

	internal static void smethod_3122(List<Struct316> P_0, int P_1, float P_2)
	{
		Struct307 @struct = default(Struct307);
		@struct.@float = P_2;
		for (int i = P_1; i < P_0.Count; i++)
		{
			Struct316 value = P_0[i];
			value.vector3 = smethod_3128(value.vector3, ref @struct);
			value.vector3_0 = smethod_3128(value.vector3_0, ref @struct);
			value.vector3_1 = smethod_3128(value.vector3_1, ref @struct);
			P_0[i] = value;
		}
	}

	internal static void smethod_3123(List<Struct316> P_0)
	{
		(Vector3[] Spine, float[] Radius) tuple = MathHelper.smethod_2929(new Vector3[3]
		{
			Vector3.Zero,
			new Vector3(0.03f, -0.002f, 0f),
			new Vector3(0.058f, -0.004f, 0f)
		}, new float[3] { 0.028f, 0.022f, 0.016f }, 6);
		Vector3[] item = tuple.Spine;
		float[] item2 = tuple.Radius;
		float[] array = new float[item2.Length];
		for (int i = 0; i < item2.Length; i++)
		{
			array[i] = item2[i] + 0.008f;
		}
		MathHelper.smethod_2930(item2, 0.3f);
		MathHelper.smethod_2930(array, 0.3f);
		MathHelper.smethod_2966(P_0, item, item2, vector4, 14);
		Vector3[] array2 = (Vector3[])item.Clone();
		array2[^1] += Vector3.UnitX * 0.008f;
		int count = P_0.Count;
		MathHelper.smethod_2966(P_0, array2, array, vector4_0, 14);
		smethod_3126(P_0, count);
	}

	internal static Matrix4x4 smethod_3124(int P_0, float P_1)
	{
		Vector3 position = new Vector3((float)P_0 * 0.08f, 0.05f, 0.025f);
		return Matrix4x4.CreateScale(1f, 1f, 0.45f) * Matrix4x4.CreateScale(P_0, 1f, 1f) * Matrix4x4.CreateRotationZ((float)(-P_0) * (0.6f + P_1)) * Matrix4x4.CreateRotationY((float)(-P_0) * 0.35f) * Matrix4x4.CreateTranslation(position);
	}

	internal static void smethod_3125(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, float P_3)
	{
		MathHelper.smethod_2951(P_0, P_1, P_2, vector4, 8, 12);
		int count = P_0.Count;
		MathHelper.smethod_2951(P_0, P_1, P_2 + new Vector3(P_3), vector4_0, 8, 12);
		smethod_3126(P_0, count);
	}

	internal static void smethod_3126(List<Struct316> P_0, int P_1)
	{
		for (int i = P_1; i < P_0.Count; i++)
		{
			Struct316 value = P_0[i];
			Vector3 vector = (value.vector3 + value.vector3_0 + value.vector3_1) / 3f;
			value.vector3_2 = vector * 2f - value.vector3_2;
			value.bool_1 = false;
			value.vector3_4 = (value.vector3_5 = (value.vector3_6 = Vector3.Zero));
			P_0[i] = value;
		}
	}

	[CompilerGenerated]
	internal static float smethod_3127(float P_0, float P_1, float P_2)
	{
		float num = (P_0 - P_1) / P_2;
		return MathF.Exp((0f - num) * num);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3128(Vector3 P_0, ref Struct307 P_1)
	{
		float num = smethod_3121(P_0);
		if (num == 0f)
		{
			return P_0;
		}
		P_0.Z -= 0.075f * num;
		P_0.Y += 0.03f * num * num;
		P_0.X += P_1.@float * num;
		return P_0;
	}
}
