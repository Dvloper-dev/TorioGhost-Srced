using System;
using System.Collections.Generic;
using System.Numerics;

namespace ns2;

internal static class Class598
{
	public static void smethod_2744(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4, double P_5, int P_6, Vector3 P_7, Vector4 P_8, float P_9, float P_10 = 0.012f, int P_11 = 8, bool P_12 = false)
	{
		if (P_8.W < 0.01f)
		{
			return;
		}
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		float x = 0f;
		for (int i = 0; i <= P_11; i++)
		{
			float num = (float)i / (float)P_11;
			Vector3 vector3 = P_1 + P_2 * (P_3 * num) + new Vector3((float)Math.Sin(P_5 * 23.0 + (double)P_6 - (double)i * 0.9), 0f, (float)Math.Cos(P_5 * 19.0 + (double)P_6 - (double)i * 0.8)) * (P_10 * num);
			Vector3 vector4 = Vector3.Normalize(P_7 - vector3);
			vector3 += vector4 * P_9;
			Vector3 value = Vector3.Cross(P_2, vector4);
			value = ((value.LengthSquared() < 1E-08f) ? Vector3.UnitX : Vector3.Normalize(value));
			value *= P_4 * (0.8f + 0.55f * num - 1.2f * num * num) * (1f + 0.1f * (float)Math.Sin(P_5 * 41.0 + (double)P_6 - (double)i * 1.7));
			float num2 = ((i == P_11) ? 0f : (1f - num * num * num));
			if (P_12)
			{
				num2 *= MathF.Min(1f, num * 2.6f);
			}
			if (i > 0)
			{
				for (int j = -1; j <= 1; j += 2)
				{
					Vector3 vector3_ = vector3 - vector4 * 0.05f;
					Vector3 vector5 = vector;
					Vector3 vector6 = vector + vector2 * j;
					Vector3 vector7 = vector3;
					Vector3 vector3_2 = vector3 + value * j;
					P_0.Add(new Struct316
					{
						vector3 = vector5,
						vector3_0 = vector6,
						vector3_1 = vector7,
						vector3_2 = vector3_,
						vector4 = P_8,
						vector3_8 = new Vector3(x, 0.001f, num2)
					});
					if (num2 > 0f)
					{
						P_0.Add(new Struct316
						{
							vector3 = vector6,
							vector3_0 = vector7,
							vector3_1 = vector3_2,
							vector3_2 = vector3_,
							vector4 = P_8,
							vector3_8 = new Vector3(0.001f, num2, 0.001f)
						});
					}
				}
			}
			Vector3 vector8 = vector3;
			Vector3 vector9 = value;
			x = num2;
			vector2 = vector9;
			vector = vector8;
		}
	}

	public static void smethod_2745(List<Struct316> P_0, Vector3 P_1, float P_2, Vector3 P_3, Vector4 P_4)
	{
		Vector3 vector = Vector3.Normalize(P_3 - P_1);
		Vector3 value = Vector3.Cross(Vector3.UnitY, vector);
		value = ((value.LengthSquared() < 1E-06f) ? Vector3.UnitX : Vector3.Normalize(value));
		Vector3 vector2 = Vector3.Cross(vector, value);
		for (int i = 0; i < 14; i++)
		{
			float x = MathF.PI * 2f * (float)i / 14f;
			float x2 = MathF.PI * 2f * (float)(i + 1) / 14f;
			P_0.Add(new Struct316
			{
				vector3 = P_1,
				vector3_0 = P_1 + (value * MathF.Cos(x) + vector2 * MathF.Sin(x)) * P_2,
				vector3_1 = P_1 + (value * MathF.Cos(x2) + vector2 * MathF.Sin(x2)) * P_2,
				vector3_2 = P_1 - vector * 0.05f,
				vector4 = P_4,
				vector3_8 = new Vector3(1f, 0f, 0f)
			});
		}
	}
}
