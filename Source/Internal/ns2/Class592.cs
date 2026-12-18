using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class592
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct231
	{
		public Random random;
	}

	internal const int @int = 22;

	internal const int int_0 = 10;

	internal const float @float = 0.88f;

	internal const float float_0 = 0.04f;

	internal static readonly Vector3 vector3 = new Vector3(0f, -0.62f, -0.095f);

	internal const float float_1 = 0.78f;

	internal const float float_2 = 0.92f;

	internal const int int_1 = 1500;

	internal static double @double;

	internal static double double_0 = -1.0;

	internal static double double_1;

	internal static double double_2;

	internal static double double_3;

	internal static double double_4;

	internal static double double_5 = 2.0;

	internal static double double_6 = -10.0;

	internal static readonly Random random = new Random();

	public static void smethod_2709(List<Struct316> P_0, double P_1, float P_2, float P_3, float P_4, Vector3 P_5, Matrix4x4 P_6, Vector3 P_7, bool P_8 = true)
	{
		double num = ((!P_8 || double_0 < 0.0) ? 0.0 : Math.Clamp(P_1 - double_0, 0.0, 0.1));
		if (P_8)
		{
			double_0 = P_1;
			double num2 = 1.0 - Math.Exp((0.0 - num) * 4.0);
			double_1 += (Math.Clamp((double)P_2 / 5.6, 0.0, 1.2) - double_1) * num2;
			double_2 += (Math.Clamp((double)(0f - P_3) * 6.0, -30.0, 30.0) - double_2) * num2;
			double_3 += (Math.Clamp((double)(0f - P_4) * 5.0, -18.0, 55.0) - double_3) * (1.0 - Math.Exp((0.0 - num) * 7.0));
			double num3 = ((P_4 < -11f) ? 1.0 : 0.0);
			double_4 += (num3 - double_4) * (1.0 - Math.Exp((0.0 - num) * ((num3 > double_4) ? 9.0 : 1.6)));
			@double += num * (0.55 + 0.95 * double_1) * 2.0 * Math.PI;
			if (P_1 >= double_5)
			{
				double_6 = P_1;
				double_5 = P_1 + 2.5 + random.NextDouble() * 4.0;
			}
		}
		double num4 = (P_8 ? double_1 : 0.0);
		double num5 = (P_8 ? double_2 : 0.0);
		double num6 = (P_8 ? double_3 : 0.0);
		float num7 = (P_8 ? ((float)double_4) : 0f);
		double num8 = (P_8 ? @double : (P_1 * 2.0 * Math.PI * 0.55));
		double num9 = 19.0 + 5.0 * num4;
		double num10 = P_1 - double_6;
		double num11 = ((P_8 && num10 >= 0.0 && num10 < 0.45) ? (Math.Sin(num10 / 0.45 * Math.PI * 2.0) * 35.0) : 0.0);
		Vector3[] array = new Vector3[23];
		Vector3[] array2 = new Vector3[22];
		array[0] = P_5 + Vector3.TransformNormal(Class592.vector3, P_6);
		for (int i = 0; i < 22; i++)
		{
			double num12 = ((double)i + 0.5) / 22.0;
			double num13 = -42.0 + 128.0 * smethod_2710(0.0, 0.72, num12) - 62.0 * smethod_2710(0.74, 1.0, num12);
			double num14 = -14.0 + 26.0 * num12;
			double value = num13 + (num14 - num13) * Math.Min(0.8, 0.75 * num4) + num6 * Math.Pow(num12, 0.6) + 7.0 * Math.Sin(num8 * 0.5 - num12 * 2.6) * num12;
			double num15 = (num9 * Math.Sin(num8 - num12 * 2.8) + num5) * Math.Pow(num12, 0.8) + num11 * smethod_2710(0.55, 1.0, num12);
			double num16 = Math.Clamp(value, -80.0, 88.0) * (Math.PI / 180.0);
			double num17 = num15 * (Math.PI / 180.0);
			Vector3 normal = new Vector3((float)(Math.Sin(num17) * Math.Cos(num16)), (float)Math.Sin(num16), (float)((0.0 - Math.Cos(num17)) * Math.Cos(num16)));
			array2[i] = Vector3.Normalize(Vector3.TransformNormal(normal, P_6));
			array[i + 1] = array[i] + array2[i] * 0.04f;
		}
		float[] array3 = new float[23];
		for (int j = 0; j <= 22; j++)
		{
			float x = (float)j / 22f;
			array3[j] = 0.04f * (0.8f + 0.36f * MathF.Sin(MathF.PI * MathF.Pow(x, 1.25f)));
		}
		MathHelper.smethod_2930(array3, 0.1f);
		int count = P_0.Count;
		MathHelper.smethod_2966(P_0, array, array3, MathHelper.vector4, 10);
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		int num18 = count;
		Span<Struct316> span2 = span.Slice(num18, span.Length - num18);
		for (int k = 0; k < span2.Length; k++)
		{
			span2[k].vector4 = smethod_2711(((float)(k / 20) + 0.5f) / 22f);
		}
		MathHelper.smethod_2924(P_7);
		Struct231 @struct = default(Struct231);
		@struct.random = new Random(4242);
		Vector3 vector = Vector3.TransformNormal(Vector3.UnitX, P_6);
		int num19 = (int)(1500f * MathF.Min(1f, MathHelper.smethod_2958() / 0.6f));
		for (int l = 0; l < num19; l++)
		{
			float num20 = smethod_2712(ref @struct) * 0.985f * 22f;
			float x2 = smethod_2712(ref @struct) * 2f * MathF.PI;
			float num21 = 0.7f + 0.6f * smethod_2712(ref @struct);
			float num22 = smethod_2712(ref @struct) * smethod_2712(ref @struct);
			float num23 = smethod_2712(ref @struct) - 0.5f;
			float num24 = smethod_2712(ref @struct) - 0.5f;
			float num25 = 0.34f + 0.22f * smethod_2712(ref @struct) + 0.75f * num7;
			int num26 = Math.Min((int)num20, 21);
			float num27 = num20 / 22f;
			Vector3 vector2 = array2[num26];
			Vector3 value2 = vector - vector2 * Vector3.Dot(vector, vector2);
			value2 = ((value2.LengthSquared() > 1E-06f) ? Vector3.Normalize(value2) : Vector3.UnitY);
			Vector3 vector3 = Vector3.Cross(vector2, value2);
			Vector3 vector4 = value2 * MathF.Cos(x2) + vector3 * MathF.Sin(x2);
			float num28 = array3[num26] + (array3[num26 + 1] - array3[num26]) * (num20 - (float)num26);
			Vector3 vector5 = Vector3.Lerp(array[num26], array[num26 + 1], num20 - (float)num26) + vector4 * (num28 - 0.003f);
			float num29 = (0.03f + 0.026f * (float)smethod_2710(0.1, 0.7, num27)) * num21 * (1f + 0.35f * num7);
			Vector3 vector6 = Vector3.Normalize(vector2 + vector4 * num25 + value2 * (num23 * 0.35f) + vector3 * (num24 * 0.35f));
			Vector4 value3 = smethod_2711(num27);
			value3 = Vector4.Lerp(value3, (num27 > 0.78f) ? Vector4.One : MathHelper.vector4_0, num22 * ((num27 > 0.78f) ? 0.35f : 1f));
			MathHelper.smethod_2960(P_0, vector5, vector6, num29, vector4, MathHelper.smethod_2961(@struct.random, value3));
		}
	}

	internal static double smethod_2710(double P_0, double P_1, double P_2)
	{
		double num = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0.0, 1.0);
		return num * num * (3.0 - 2.0 * num);
	}

	[CompilerGenerated]
	internal static Vector4 smethod_2711(float P_0)
	{
		return Vector4.Lerp(MathHelper.vector4, MathHelper.vector4_1, (float)smethod_2710(0.7799999713897705, 0.9200000166893005, P_0));
	}

	[CompilerGenerated]
	internal static float smethod_2712(ref Struct231 P_0)
	{
		return (float)P_0.random.NextDouble();
	}
}
