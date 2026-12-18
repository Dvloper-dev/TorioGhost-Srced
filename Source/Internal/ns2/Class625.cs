using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace ns2;

internal static class Class625
{
	internal static double @double;

	internal static double double_0 = -1.0;

	internal static float @float;

	public static void smethod_2908()
	{
		@double = 0.0;
		@float = 0f;
		double_0 = -1.0;
	}

	public static void smethod_2909(float P_0, double P_1)
	{
		double num = ((double_0 < 0.0) ? 0.0 : Math.Clamp(P_1 - double_0, 0.0, 0.1));
		double_0 = P_1;
		@double = ((P_0 < 0.3f) ? (@double + num) : 0.0);
		float num2 = ((@double > 0.6) ? 1f : 0f);
		@float += (num2 - @float) * (float)(1.0 - Math.Exp((0.0 - num) * ((num2 > @float) ? 3.0 : 8.0)));
	}

	[SpecialName]
	public static float smethod_2910()
	{
		return @float;
	}

	public static void smethod_2911(List<Struct316> P_0, double P_1, float P_2)
	{
		if (P_2 <= 0.02f)
		{
			return;
		}
		float num = 0.75f + 0.25f * (float)Math.Sin(P_1 * 2.4);
		Vector4 vector = new Vector4(0.72f, 0.42f, 1f, 0.85f * P_2 * num);
		Vector4 vector2 = new Vector4(vector.X, vector.Y, vector.Z, vector.W * 0.6f);
		Vector3 vector3 = new Vector3(0f, 0.015f, 0f);
		float num2 = 0.6f + 0.4f * P_2;
		Class624.smethod_2904(P_0, vector3, 0.7f * num2, 0.735f * num2, vector);
		Class624.smethod_2904(P_0, vector3, 0.52f * num2, 0.54f * num2, vector);
		Class624.smethod_2904(P_0, vector3, 0.12f * num2, 0.135f * num2, vector, 24);
		float num3 = (float)(P_1 * 0.4);
		for (int i = 0; i < 16; i++)
		{
			float x = num3 + (float)i * (MathF.PI * 2f) / 16f;
			Vector3 vector4 = new Vector3(MathF.Cos(x), 0f, MathF.Sin(x));
			Vector3 vector5 = new Vector3(0f - vector4.Z, 0f, vector4.X);
			Vector3 vector6 = vector3 + vector4 * (0.62f * num2);
			float num4 = ((i % 2 == 0) ? 0.05f : 0.03f) * num2;
			Class624.smethod_2905(P_0, vector6 - vector4 * num4, vector6 + vector4 * num4, 0.018f * num2, vector2);
			if (i % 4 == 0)
			{
				Class624.smethod_2905(P_0, vector6 - vector5 * 0.03f * num2, vector6 + vector5 * 0.03f * num2, 0.014f * num2, vector2);
			}
		}
		float num5 = (float)((0.0 - P_1) * 0.6);
		Vector3[] array = new Vector3[6];
		for (int j = 0; j < 6; j++)
		{
			float x2 = num5 + (float)j * (MathF.PI * 2f) / 6f;
			array[j] = vector3 + new Vector3(MathF.Cos(x2), 0f, MathF.Sin(x2)) * (0.5f * num2);
		}
		for (int k = 0; k < 6; k++)
		{
			Class624.smethod_2905(P_0, array[k], array[(k + 2) % 6], 0.016f * num2, vector);
		}
	}
}
