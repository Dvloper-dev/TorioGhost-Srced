using System;
using System.Collections.Generic;
using System.Numerics;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class657
{
	internal static readonly Vector4 vector4 = new Vector4(0.45f, 0.88f, 0.38f, 0.55f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.3f, 0.66f, 0.24f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.05f, 0.12f, 0.05f, 1f);

	internal const float @float = 0.105f;

	internal const float float_0 = 0.062f;

	internal const double @double = 2.2;

	internal const float float_1 = 45f / 128f;

	public static Enum28 smethod_3111(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (text == StringDecryptor.Decode_1526() || text == StringDecryptor.Decode_710() || text == StringDecryptor.Decode_1527())
		{
			return Enum28.enum28_0;
		}
		return Enum28.enum28;
	}

	public static string smethod_3112(Enum28 P_0)
	{
		if (P_0 == Enum28.enum28_0)
		{
			return StringDecryptor.Decode_1526();
		}
		return StringDecryptor.Decode_55();
	}

	public static void smethod_3113(List<Struct316> P_0, double P_1, Enum28 P_2, Vector3 P_3, Matrix4x4 P_4, bool P_5 = true)
	{
		if (P_2 != Enum28.enum28)
		{
			int count = P_0.Count;
			double num = P_1 % 2.2 / 2.2;
			float num2 = 0f;
			float num3 = 0f;
			if (num < 0.08)
			{
				num3 = 0.18f * (float)Math.Sin(num / 0.08 * Math.PI);
			}
			else if (!(num < 0.34))
			{
				num3 = ((!(num < 0.46)) ? (0.03f * (float)Math.Sin(P_1 * 9.0) * (float)Math.Exp((0.0 - (num - 0.46)) * 12.0)) : (0.24f * (float)Math.Sin((num - 0.34) / 0.12 * Math.PI)));
			}
			else
			{
				num2 = 0.13f * (float)Math.Sin((num - 0.08) / 0.26 * Math.PI);
			}
			float num4 = ((num >= 0.08 && num < 0.34) ? (0.1f * (float)Math.Cos((num - 0.08) / 0.26 * Math.PI)) : 0f);
			smethod_3114(P_0, P_2);
			float yScale = 1f - num3 + num4;
			float num5 = 1f + num3 * 0.6f - num4 * 0.4f;
			float radians = (float)(Math.Sin(P_1 * 0.7) * 0.35 + Math.Sin(P_1 * 1.9) * 0.08);
			Matrix4x4 matrix4x = Matrix4x4.CreateTranslation(0f, 0.105f, 0f) * Matrix4x4.CreateScale(num5, yScale, num5) * Matrix4x4.CreateRotationY(radians) * Matrix4x4.CreateTranslation(new Vector3(P_5 ? (-45f / 128f) : (45f / 128f), 0.005f + num2, 0f)) * P_4 * Matrix4x4.CreateTranslation(P_3);
			MathHelper.smethod_2941(P_0, count, P_0.Count, matrix4x);
		}
	}

	internal static void smethod_3114(List<Struct316> P_0, Enum28 P_1)
	{
		Vector4 obj = vector4;
		Vector4 obj2 = vector4_0;
		Vector4 vector = vector4_1;
		Vector4 vector2 = obj2;
		Vector4 vector3 = obj;
		smethod_3115(P_0, Vector3.Zero, 0.062f, 0.062f, 0.062f, vector2);
		float z = 0.065f;
		smethod_3115(P_0, new Vector3(-0.03f, 0.018f, z), 0.014f, 0.014f, 0.004f, vector);
		smethod_3115(P_0, new Vector3(0.03f, 0.018f, z), 0.014f, 0.014f, 0.004f, vector);
		smethod_3115(P_0, new Vector3(0.012f, -0.026f, z), 0.008f, 0.007f, 0.004f, vector);
		smethod_3115(P_0, Vector3.Zero, 0.105f, 0.105f, 0.105f, vector3);
	}

	internal static void smethod_3115(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, float P_4, Vector4 P_5, bool P_6 = true)
	{
		int count = P_0.Count;
		Class591.smethod_2706(P_0, P_1, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, P_2, P_3, P_4, P_5);
		if (!P_6)
		{
			for (int i = count; i < P_0.Count; i++)
			{
				Struct316 value = P_0[i];
				value.bool_1 = false;
				P_0[i] = value;
			}
		}
	}
}
