using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class620
{
	internal struct Struct268
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector4 vector4;

		public float @float;

		public float float_0;

		public float float_1;

		public bool @bool;

		public bool bool_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct269
	{
		public Vector3 vector3;
	}

	[CompilerGenerated]
	internal sealed class Class621
	{
		public Func<Vector3, Vector3> func_2;

		public Vector3 vector3;

		public Vector3 vector3_0;

		internal Struct268 method_1614()
		{
			Vector3 vector = func_2(vector3 + new Vector3(smethod_2887(0.5f), 0.2f + smethod_2887(0.15f), smethod_2887(0.5f)));
			return new Struct268
			{
				vector3 = vector,
				vector3_0 = new Vector3(smethod_2887(0.4f), 0.4f + (float)random.NextDouble() * 0.4f, smethod_2887(0.4f)),
				vector4 = array[random.Next(array.Length)],
				@float = 1.8f,
				float_1 = 2.2f,
				bool_0 = true
			};
		}

		internal Struct268 method_1615()
		{
			float x = (float)random.NextDouble() * (MathF.PI * 2f);
			Vector3 vector = func_2(vector3_0 + new Vector3(MathF.Cos(x) * 0.45f, 0.1f, MathF.Sin(x) * 0.45f));
			return new Struct268
			{
				vector3 = vector,
				vector3_0 = new Vector3(0f, 0.45f, 0f),
				vector4 = array[random.Next(array.Length)],
				@float = 1.4f,
				float_1 = 3.2f,
				@bool = true
			};
		}
	}

	[CompilerGenerated]
	internal sealed class Class622
	{
		public Vector3 vector3;

		public Class621 class621;

		internal Struct268 method_1616()
		{
			return new Struct268
			{
				vector3 = class621.func_2(vector3 + new Vector3(smethod_2887(0.12f), smethod_2887(0.12f), smethod_2887(0.12f))),
				vector3_0 = new Vector3(smethod_2887(0.1f), 0.12f, smethod_2887(0.1f)),
				vector4 = new Vector4(1f, 0.95f, 0.6f, 1f),
				@float = 0.8f,
				float_1 = 2.4f,
				@bool = true
			};
		}
	}

	internal static readonly List<Struct268> list_1 = new List<Struct268>(256);

	internal static readonly Random random = new Random();

	internal static double @double = -1.0;

	internal static double double_0;

	internal const float @float = 0.05859375f;

	internal static readonly Vector4[] array = new Vector4[5]
	{
		new Vector4(1f, 0.3f, 0.35f, 1f),
		new Vector4(1f, 0.85f, 0.2f, 1f),
		new Vector4(0.3f, 0.9f, 0.45f, 1f),
		new Vector4(0.3f, 0.6f, 1f, 1f),
		new Vector4(0.85f, 0.4f, 1f, 1f)
	};

	public static void smethod_2883()
	{
		list_1.Clear();
		@double = -1.0;
	}

	public static void smethod_2884(List<Struct316> P_0, double P_1, Vector3 P_2, Matrix4x4 P_3, Vector3 P_4, Matrix4x4 P_5, Vector3 P_6, Func<Vector3, Vector3> P_7)
	{
		double num = ((@double < 0.0) ? 0.0 : Math.Clamp(P_1 - @double, 0.0, 0.1));
		@double = P_1;
		smethod_2889(num);
		var (@class, num2) = Class703.sproperty_8;
		if (@class == null)
		{
			double_0 = 0.0;
			return;
		}
		Vector3 vector3 = P_2 + new Vector3(0f, 0.78f, 0f);
		if (@class.method_1837() == Enum31.enum31_4)
		{
			smethod_2891(P_0, vector3 + new Vector3(0f, 0.05f * MathF.Sin((float)P_1 * 3f), 0f), (float)P_1);
			smethod_2888(num, 40.0, delegate
			{
				Vector3 vector5 = P_7(vector3 + new Vector3(smethod_2887(0.5f), 0.2f + smethod_2887(0.15f), smethod_2887(0.5f)));
				return new Struct268
				{
					vector3 = vector5,
					vector3_0 = new Vector3(smethod_2887(0.4f), 0.4f + (float)random.NextDouble() * 0.4f, smethod_2887(0.4f)),
					vector4 = array[random.Next(array.Length)],
					@float = 1.8f,
					float_1 = 2.2f,
					bool_0 = true
				};
			});
		}
		else if (@class.method_1837() == Enum31.enum31_3)
		{
			smethod_2892(P_0, P_2 + new Vector3(0f, 0.95f, 0f), (float)P_1);
			smethod_2888(num, 6.0, delegate
			{
				float x = (float)random.NextDouble() * (MathF.PI * 2f);
				Vector3 vector5 = P_7(P_4 + new Vector3(MathF.Cos(x) * 0.45f, 0.1f, MathF.Sin(x) * 0.45f));
				return new Struct268
				{
					vector3 = vector5,
					vector3_0 = new Vector3(0f, 0.45f, 0f),
					vector4 = array[random.Next(array.Length)],
					@float = 1.4f,
					float_1 = 3.2f,
					@bool = true
				};
			});
		}
		else if (@class.method_1837() == Enum31.enum31_1)
		{
			smethod_2893(P_0, P_2 + new Vector3(0.3f, 0.7f, 0f), P_6, num2);
		}
		else if (@class.method_1837() == Enum31.enum31_2)
		{
			int count = P_0.Count;
			smethod_2894(P_0, num2);
			MathHelper.smethod_2941(P_0, count, P_0.Count, P_3 * Matrix4x4.CreateTranslation(P_2));
		}
		else if (@class.method_1837() == Enum31.enum31_0)
		{
			Vector3 vector4 = P_4 + Vector3.TransformNormal(new Vector3(15f / 32f, 15f / 32f, 0.05859375f), P_5);
			smethod_2888(num, 14.0, () => new Struct268
			{
				vector3 = P_7(vector4 + new Vector3(smethod_2887(0.12f), smethod_2887(0.12f), smethod_2887(0.12f))),
				vector3_0 = new Vector3(smethod_2887(0.1f), 0.12f, smethod_2887(0.1f)),
				vector4 = new Vector4(1f, 0.95f, 0.6f, 1f),
				@float = 0.8f,
				float_1 = 2.4f,
				@bool = true
			});
		}
	}

	public static void smethod_2885(List<Struct316> P_0, double P_1)
	{
		Vector3 vector = new Vector3(0f, 1.40625f, 0f);
		smethod_2891(P_0, vector + new Vector3(-0.22f, 0.72f, 0f), (float)P_1);
		smethod_2892(P_0, vector + new Vector3(0.22f, 0.8f, 0f), (float)P_1);
	}

	public static void smethod_2886(List<Struct229> P_0)
	{
		foreach (Struct268 item in list_1)
		{
			float num = 1f - item.float_0 / item.@float;
			if (!(num <= 0.02f))
			{
				Vector4 vector = item.vector4;
				vector.W *= num;
				P_0.Add(new Struct229(item.vector3, vector, item.float_1 * (0.6f + 0.4f * num), item.@bool));
			}
		}
	}

	internal static float smethod_2887(float P_0)
	{
		return ((float)random.NextDouble() * 2f - 1f) * P_0;
	}

	internal static void smethod_2888(double P_0, double P_1, Func<Struct268> P_2)
	{
		double_0 += P_0 * P_1;
		while (double_0 >= 1.0 && list_1.Count < 256)
		{
			double_0 -= 1.0;
			list_1.Add(P_2());
		}
		if (double_0 > 3.0)
		{
			double_0 = 3.0;
		}
	}

	internal static void smethod_2889(double P_0)
	{
		for (int num = list_1.Count - 1; num >= 0; num--)
		{
			Struct268 value = list_1[num];
			value.float_0 += (float)P_0;
			if (value.float_0 >= value.@float)
			{
				list_1.RemoveAt(num);
			}
			else
			{
				if (value.bool_0)
				{
					value.vector3_0.Y -= 1.6f * (float)P_0;
					value.vector3_0 *= (float)Math.Pow(0.5, P_0);
				}
				value.vector3 += value.vector3_0 * (float)P_0;
				list_1[num] = value;
			}
		}
	}

	internal static void smethod_2890(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, float P_4, Vector4 P_5, Matrix4x4 P_6)
	{
		Class591.smethod_2706(P_0, P_1, Vector3.TransformNormal(Vector3.UnitX, P_6), Vector3.UnitY, Vector3.TransformNormal(Vector3.UnitZ, P_6), P_2, P_3, P_4, P_5);
	}

	internal static void smethod_2891(List<Struct316> P_0, Vector3 P_1, float P_2)
	{
		Vector4 vector = new Vector4(1f, 0.8f, 0.2f, 1f);
		Vector4 vector2 = new Vector4(0.25f, 0.18f, 0.12f, 1f);
		Matrix4x4 matrix4x = Matrix4x4.CreateRotationY(P_2 * 1.5f);
		smethod_2890(P_0, P_1, 0.09f, 0.025f, 0.09f, vector2, matrix4x);
		smethod_2890(P_0, P_1 + new Vector3(0f, 0.07f, 0f), 0.025f, 0.05f, 0.025f, vector, matrix4x);
		smethod_2890(P_0, P_1 + new Vector3(0f, 0.19f, 0f), 0.08f, 0.075f, 0.08f, vector, matrix4x);
		float[] array = new float[2] { -1f, 1f };
		foreach (float num in array)
		{
			smethod_2890(P_0, P_1 + Vector3.TransformNormal(new Vector3(0.105f * num, 0.2f, 0f), matrix4x), 0.02f, 0.045f, 0.015f, vector, matrix4x);
		}
	}

	internal static void smethod_2892(List<Struct316> P_0, Vector3 P_1, float P_2)
	{
		Struct269 @struct = default(Struct269);
		@struct.vector3 = P_1;
		int count = P_0.Count;
		smethod_2890(P_0, @struct.vector3 + new Vector3(0f, 0.26f, 0f), 0.005f, 0.12f, 0.005f, new Vector4(0.2f, 0.2f, 0.2f, 1f), Matrix4x4.Identity);
		float num = P_2 * 0.8f;
		for (int i = 0; i < 6; i++)
		{
			float num2 = MathF.PI * (float)i / 6f;
			float num3 = MathF.PI * (float)(i + 1) / 6f;
			for (int j = 0; j < 10; j++)
			{
				float num4 = num + MathF.PI * 2f * (float)j / 10f;
				float num5 = num + MathF.PI * 2f * (float)(j + 1) / 10f;
				float num6 = 0.55f + 0.45f * MathF.Max(0f, MathF.Sin(P_2 * 9f + (float)i * 2.1f + (float)j * 1.3f));
				Vector4 vector = new Vector4(0.75f * num6 + 0.2f, 0.78f * num6 + 0.2f, 0.85f * num6 + 0.15f, 1f);
				P_0.Add(new Struct316
				{
					vector3 = smethod_2895(num2, num4, ref @struct),
					vector3_0 = smethod_2895(num3, num4, ref @struct),
					vector3_1 = smethod_2895(num3, num5, ref @struct),
					vector3_2 = @struct.vector3,
					vector4 = vector,
					bool_1 = true
				});
				P_0.Add(new Struct316
				{
					vector3 = smethod_2895(num2, num4, ref @struct),
					vector3_0 = smethod_2895(num3, num5, ref @struct),
					vector3_1 = smethod_2895(num2, num5, ref @struct),
					vector3_2 = @struct.vector3,
					vector4 = vector,
					bool_1 = true
				});
			}
		}
		for (int k = count; k < P_0.Count; k++)
		{
			Struct316 value = P_0[k];
			value.@bool = true;
			P_0[k] = value;
		}
	}

	internal static void smethod_2893(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, float P_3)
	{
		Vector3 vector = P_2 - P_1;
		Matrix4x4 matrix4x = Matrix4x4.CreateRotationY(MathF.Atan2(vector.X, vector.Z));
		Vector4 vector2 = new Vector4(0.97f, 0.97f, 0.98f, 1f);
		Vector4 vector3 = new Vector4(0.15f, 0.15f, 0.18f, 1f);
		smethod_2890(P_0, P_1, 0.17f, 0.085f, 0.025f, vector2, matrix4x);
		smethod_2890(P_0, P_1 + new Vector3(-0.13f, -0.13f, 0f), 0.03f, 0.03f, 0.02f, vector2, matrix4x);
		smethod_2890(P_0, P_1 + new Vector3(-0.19f, -0.19f, 0f), 0.018f, 0.018f, 0.015f, vector2, matrix4x);
		int num = 1 + (int)(P_3 * 2.5f) % 3;
		for (int i = 0; i < num; i++)
		{
			smethod_2890(P_0, P_1 + Vector3.TransformNormal(new Vector3(-0.08f + 0.08f * (float)i, 0f, 0.03f), matrix4x), 0.018f, 0.018f, 0.008f, vector3, matrix4x);
		}
	}

	internal static void smethod_2894(List<Struct316> P_0, float P_1)
	{
		Vector4 vector = new Vector4(0.55f, 0.82f, 1f, 0.9f);
		float num = P_1 * 0.8f % 1f;
		Vector3 vector2 = new Vector3(0.27539062f, (7.2f - 2.5f * num) * 0.05859375f, 0.087890625f);
		Class591.smethod_2706(P_0, vector2, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.03515625f, 3f / 64f, 0.029296875f, vector);
		Class591.smethod_2706(P_0, vector2 + new Vector3(0f, 0.05859375f, 0f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.017578125f, 3f / 128f, 0.0146484375f, vector);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2895(float P_0, float P_1, ref Struct269 P_2)
	{
		return P_2.vector3 + new Vector3(MathF.Sin(P_0) * MathF.Cos(P_1), MathF.Cos(P_0), MathF.Sin(P_0) * MathF.Sin(P_1)) * 0.14f;
	}
}
