using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace ns2;

internal static class Class652
{
	[CompilerGenerated]
	internal static class Class653
	{
		public static Func<Vector3, float> func_2;

		public static Func<Vector3, float> func_2_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class654
	{
		public static readonly Class654 class654 = new Class654();

		public static Action action;

		public static Func<Vector3, Vector3, Vector4> func_3;

		public static Func<Vector3, Vector3, Vector4> func_3_0;

		public static Func<Vector3, Vector3, Vector4> func_3_1;

		internal void method_1716()
		{
			_ = lazy_1.Value;
			_ = lazy_1_0.Value;
			_ = lazy_1_1.Value;
			_ = lazy_1_2.Value;
			_ = lazy_1_3.Value;
		}

		internal Vector4 method_1717(Vector3 P_0, Vector3 P_1)
		{
			float num = MathF.Abs(P_0.X);
			Vector4 value = Vector4.Lerp(Vector4.Lerp(vector4, vector4_0, 0.75f * smethod_3096(0.2f, 1f, 0f - P_1.Z) * smethod_3096(0.05f, 0.12f, P_0.Y) + 0.35f * smethod_3096(0.02f, 0f, P_0.Y)), vector4_1, 0.55f * smethod_3096(0.2f, 0.9f, P_1.X * (float)MathF.Sign(P_0.X) * ((P_0.Y < 0.11f) ? 1f : 0f)));
			float num2 = 0.0035f * MathF.Sin(P_0.Y * 95f);
			float x = (1f - smethod_3096(-0.006f, 0.006f, num - (0.013f + 0.026f * smethod_3096(0.085f, 0.175f, P_0.Y)) - num2)) * smethod_3096(0.026f, 0.04f, P_0.Z) * smethod_3096(0.07f, 0.082f, P_0.Y);
			float num3 = 1f - smethod_3096(0.02f, 0.03f, P_0.Y);
			return Vector4.Lerp(amount: MathF.Max(x, num3 * ((P_0.Z > 0.015f) ? 1f : 0f)), value1: value, value2: vector4_2);
		}

		internal Vector4 method_1718(Vector3 P_0, Vector3 P_1)
		{
			float num = MathF.Abs(P_0.X);
			Vector3 vector = new Vector3(num, P_0.Y, P_0.Z);
			Vector4 value = Vector4.Lerp(Vector4.Lerp(vector4, vector4_0, 0.7f * smethod_3096(0.01f, 0.05f, P_0.Y) * smethod_3096(0.02f, -0.06f, P_0.Z)), vector4_1, 0.6f * smethod_3096(0.03f, 0.055f, num) * smethod_3096(0.02f, -0.02f, P_0.Y));
			float num2 = 0.003f + 0.007f * smethod_3096(0.046f, 0.01f, P_0.Y) + 0.04f * smethod_3096(0.052f, 0.078f, P_0.Z - 0.35f * num);
			float x = (1f - smethod_3096(-0.0034f, 0.0034f, num - num2)) * smethod_3096(0.012f, 0.026f, P_0.Z) * (1f - smethod_3096(0.043f, 0.05f, P_0.Y));
			x = MathF.Max(x, smethod_3096(0.032f, 0.044f, P_0.Z) * smethod_3096(-0.032f, -0.04f, P_0.Y));
			Vector4 value2 = Vector4.Lerp(Vector4.Lerp(amount: MathF.Max(x, smethod_3096(-0.048f, -0.058f, P_0.Y) * smethod_3096(-0.01f, 0.006f, P_0.Z)), value1: value, value2: vector4_2), vector4_0 * 0.55f + new Vector4(0f, 0f, 0f, 0.45f), 0.85f * (1f - smethod_3096(0.012f, 0.0165f, Vector3.Distance(vector, vector3_3))));
			float x2 = MathF.Min(Class692.smethod_3310(vector, new Vector3(0f, -0.0335f, 0.0965f), new Vector3(0.0185f, -0.0385f, 0.082f), 0f, 0f), Class692.smethod_3310(vector, new Vector3(0.0185f, -0.0385f, 0.082f), new Vector3(0.032f, -0.033f, 0.05f), 0f, 0f));
			return Vector4.Lerp(amount: 0.92f * (1f - smethod_3096(0.0024f, 0.0052f, MathF.Min(x2, Class692.smethod_3310(vector, new Vector3(0f, -0.014f, 0.101f), new Vector3(0f, -0.033f, 0.0985f), 0f, 0f) + 0.0008f))), value1: value2, value2: vector4_3);
		}

		internal Vector4 method_1719(Vector3 P_0, Vector3 P_1)
		{
			return Vector4.Lerp(Vector4.Lerp(vector4, vector4_0, 0.65f), vector4_5, 0.75f * smethod_3096(0.35f, 0.75f, P_1.Z) * smethod_3096(0.067f, 0.058f, P_0.Y) * smethod_3096(0.016f, 0.004f, P_0.Z));
		}

		internal (Vector3, Vector3) method_1720()
		{
			return smethod_3106(0f, 0f);
		}
	}

	[CompilerGenerated]
	internal sealed class Class655
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		internal float method_1721(Vector3 P_0)
		{
			Struct303 @struct = default(Struct303);
			@struct.vector3 = Vector3.Normalize(new Vector3(0.25f, 0.45f, 0.86f));
			Vector3 vector = P_0 - vector3;
			vector += @struct.vector3 * (Vector3.Dot(vector, @struct.vector3) * 1.1f);
			vector += vector3;
			return Class692.smethod_3312(Class692.smethod_3310(vector, vector3, method_1722(vector3_0, ref @struct), 0.0215f, 0.0165f), Class692.smethod_3310(vector, method_1722(vector3_0, ref @struct), method_1722(vector3_1, ref @struct), 0.0165f, 0.009f), 0.012f) * 0.5f;
		}

		internal Vector3 method_1722(Vector3 P_0, ref Struct303 P_1)
		{
			Vector3 vector = P_0 - vector3;
			return vector3 + vector + P_1.vector3 * (Vector3.Dot(vector, P_1.vector3) * 1.1f);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct303
	{
		public Vector3 vector3;
	}

	[CompilerGenerated]
	internal sealed class Class656
	{
		public int @int;

		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		internal Vector3 method_1723(int P_0, int P_1, ref Struct304 P_2, ref Struct305 P_3)
		{
			float num = 2f * (float)P_0 / 14f - 1f;
			float x = num * 1.25f;
			float num2 = 0.1f * num * (float)@int;
			float value = num2 + (P_3.@float - num2) * MathF.Cos(num * MathF.PI * 0.5f) + (float)P_2.@int * P_3.array[P_1];
			value = Math.Clamp(value, -1.45f, 1.45f);
			return Vector3.Normalize((vector3 * MathF.Cos(x) + vector3_0 * MathF.Sin(x)) * MathF.Cos(value) + Vector3.UnitY * MathF.Sin(value));
		}

		internal Vector3 method_1724(float P_0, int P_1)
		{
			float x = MathF.PI * 2f * (float)P_1 / 22f;
			return vector3 * MathF.Cos(P_0) + (vector3_0 * MathF.Cos(x) + Vector3.UnitY * MathF.Sin(x)) * MathF.Sin(P_0);
		}

		internal float method_1725(Vector3 P_0)
		{
			return 0.9f + 1.6f * MathF.Pow(MathF.Max(0f, Vector3.Dot(P_0, vector3_1)), 24f);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct304
	{
		public int @int;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct305
	{
		public float @float;

		public float[] array;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct306
	{
		public (Vector3 At, Vector3 Out)[] array;

		public (float Up, float Out, float Tilt)[] array_0;

		public List<Struct316> list_1;
	}

	internal static readonly Vector4 vector4 = new Vector4(0.7f, 0.42f, 0.235f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.5f, 0.275f, 0.15f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.82f, 0.565f, 0.36f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.95f, 0.93f, 0.9f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(0.055f, 0.045f, 0.045f, 1f);

	internal static readonly Vector4 vector4_4 = new Vector4(0.24f, 0.135f, 0.12f, 1f);

	internal static readonly Vector4 vector4_5 = new Vector4(0.83f, 0.5f, 0.47f, 1f);

	internal static readonly Vector4 vector4_6 = new Vector4(0.13f, 0.085f, 0.075f, 1f);

	internal static readonly Vector4 vector4_7 = new Vector4(0.66f, 0.68f, 0.72f, 1f);

	internal static readonly Vector4 vector4_8 = new Vector4(0.88f, 0.66f, 0.28f, 1f);

	internal static readonly Vector4 vector4_9 = new Vector4(0.62f, 0.36f, 0.1f, 1f);

	internal static readonly Vector4 vector4_10 = new Vector4(0.16f, 0.12f, 0.11f, 1f);

	internal static readonly Vector4 vector4_11 = new Vector4(0.9f, 0.42f, 0.47f, 1f);

	internal const float @float = 0.375f;

	internal static readonly Vector3 vector3 = new Vector3(0f, 0.268f, 0.048f);

	internal static readonly Vector3 vector3_0 = new Vector3(0f, 0.232f, 0.024f);

	internal static readonly Vector3 vector3_1 = new Vector3(0.047f, 0.04f, -0.012f);

	internal static readonly Vector3 vector3_2 = new Vector3(0f, 0.026f, -0.104f);

	internal static readonly Lazy<List<Struct316>> lazy_1 = new Lazy<List<Struct316>>(smethod_3099);

	internal static readonly Lazy<List<Struct316>> lazy_1_0 = new Lazy<List<Struct316>>(smethod_3101);

	internal static readonly Lazy<List<Struct316>> lazy_1_1 = new Lazy<List<Struct316>>(smethod_3102);

	internal static readonly Lazy<List<Struct316>> lazy_1_2 = new Lazy<List<Struct316>>(smethod_3107);

	internal static Task? task;

	internal static readonly Vector3 vector3_3 = new Vector3(0.029f, 0.0105f, 0.0425f);

	internal const float float_0 = 0.0108f;

	internal static readonly Vector3 vector3_4 = new Vector3(0f, 0.206f, 0.015f);

	internal static readonly Vector3 vector3_5 = Vector3.Normalize(new Vector3(0f, 1f, 0.3f));

	internal static readonly Lazy<(Vector3, Vector3)> lazy_1_3 = new Lazy<(Vector3, Vector3)>(() => ((Vector3, Vector3))smethod_3106(0f, 0f));

	internal static bool smethod_3093()
	{
		if (lazy_1.IsValueCreated && lazy_1_0.IsValueCreated && lazy_1_1.IsValueCreated && lazy_1_2.IsValueCreated && lazy_1_3.IsValueCreated)
		{
			return true;
		}
		if (task == null)
		{
			task = Task.Run(delegate
			{
				_ = lazy_1.Value;
				_ = lazy_1_0.Value;
				_ = lazy_1_1.Value;
				_ = lazy_1_2.Value;
				_ = lazy_1_3.Value;
			});
		}
		return false;
	}

	public static void smethod_3094(List<Struct316> P_0, double P_1, Vector3 P_2, Matrix4x4 P_3, bool P_4, Vector3 P_5, bool P_6 = false)
	{
		if (P_6 || smethod_3093())
		{
			int count = P_0.Count;
			Vector3 vector = new Vector3(P_4 ? (-0.375f) : 0.375f, 0f, 0f);
			smethod_3095(P_0, P_1, Vector3.TransformNormal(P_5 - P_2, Matrix4x4.Transpose(P_3)) - vector);
			MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateTranslation(vector) * P_3 * Matrix4x4.CreateTranslation(P_2));
		}
	}

	internal static void smethod_3095(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		float num = smethod_3096(0.55f, 0.75f, (float)Math.Sin(P_1 * 0.31 + 1.0));
		float num2 = (float)Math.Sin(P_1 * 2.0) * 0.01f + num * (float)Math.Sin(P_1 * 15.0) * 0.005f;
		int count = P_0.Count;
		P_0.AddRange(lazy_1.Value);
		MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateScale(1f + num2, 1f + 0.3f * num2, 1f + num2));
		int count2 = P_0.Count;
		var (array, array2) = MathHelper.smethod_2929(new Vector3[5]
		{
			vector3_2 + new Vector3(0f, 0.004f, 0.02f),
			vector3_2,
			new Vector3(0.045f, 0.014f, -0.128f),
			new Vector3(0.095f, 0.011f, -0.108f),
			new Vector3(0.124f, 0.011f, -0.062f)
		}, new float[5] { 0.016f, 0.0135f, 0.0105f, 0.0075f, 0.003f }, 4);
		MathHelper.smethod_2966(P_0, array, array2, vector4, 10);
		float y = MathF.Max(0f, (float)Math.Sin(P_1 * 0.35)) + 0.6f * num;
		MathHelper.smethod_2941(P_0, count2, P_0.Count, MathHelper.smethod_2946(vector3_2, Vector3.UnitY, (float)Math.Sin(P_1 * 11.0) * 0.35f * MathF.Min(1f, y)));
		int count3 = P_0.Count;
		P_0.AddRange(lazy_1_2.Value);
		MathHelper.smethod_2955(P_0, count3, P_2, 0.9f);
		smethod_3108(P_0, P_1, P_2);
		int count4 = P_0.Count;
		float radians = (13f * (float)Math.Sin(P_1 * 0.4) + 5f * (float)Math.Sin(P_1 * 1.13)) * (MathF.PI / 180f);
		float num3 = (1f + 3f * (float)Math.Sin(P_1 * 0.7)) * (MathF.PI / 180f);
		float radians2 = 15f * smethod_3096(0.45f, 0.8f, (float)Math.Sin(P_1 * 0.43)) * (MathF.PI / 180f) - 4f * (float)Math.Sin(P_1 * 0.5) * (MathF.PI / 180f);
		Matrix4x4 matrix4x = Matrix4x4.CreateTranslation(vector3 - vector3_0) * Matrix4x4.CreateRotationZ(radians2) * Matrix4x4.CreateRotationX(0f - num3) * Matrix4x4.CreateRotationY(radians) * Matrix4x4.CreateTranslation(vector3_0);
		Matrix4x4.Invert(matrix4x, out var result);
		Vector3 vector = Vector3.Transform(P_2, result);
		P_0.AddRange(lazy_1_0.Value);
		for (int i = -1; i <= 1; i += 2)
		{
			int count5 = P_0.Count;
			P_0.AddRange(lazy_1_1.Value);
			double num4 = (P_1 + ((i > 0) ? 2.3 : 0.0)) % 5.1;
			float num5 = ((num4 < 0.35) ? ((float)Math.Sin(num4 / 0.35 * Math.PI * 3.0) * 0.22f) : 0f);
			MathHelper.smethod_2941(P_0, count5, P_0.Count, MathHelper.smethod_2946(vector3_1, Vector3.UnitZ, num5 + 0.03f * (float)Math.Sin(P_1 * 1.4)) * Matrix4x4.CreateScale(i, 1f, 1f));
		}
		smethod_3105(P_0, P_1, vector, num);
		MathHelper.smethod_2941(P_0, count4, P_0.Count, matrix4x);
	}

	internal static float smethod_3096(float P_0, float P_1, float P_2)
	{
		P_2 = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0f, 1f);
		return P_2 * P_2 * (3f - 2f * P_2);
	}

	internal static float smethod_3097(Vector3 P_0)
	{
		P_0.X = MathF.Abs(P_0.X);
		float num = Class692.smethod_3312(Class692.smethod_3312(Class692.smethod_3312(Class692.smethod_3312(Class692.smethod_3312(Class692.smethod_3310(P_0, new Vector3(0f, 0.072f, -0.046f), new Vector3(0f, 0.16f, 0.004f), 0.056f, 0.062f), Class692.smethod_3309(P_0, new Vector3(0f, 0.056f, -0.056f), new Vector3(0.066f, 0.055f, 0.062f)), 0.03f), Class692.smethod_3309(P_0, new Vector3(0f, 0.15f, 0.028f), new Vector3(0.062f, 0.058f, 0.046f)), 0.026f), Class692.smethod_3310(P_0, new Vector3(0f, 0.18f, 0.006f), new Vector3(0f, 0.24f, 0.026f), 0.054f, 0.047f), 0.028f), Class692.smethod_3309(P_0, new Vector3(0.026f, 0.148f, 0.058f), new Vector3(0.027f, 0.034f, 0.019f)), 0.01f), Class692.smethod_3309(P_0, new Vector3(0.056f, 0.152f, 0.018f), new Vector3(0.027f, 0.043f, 0.036f)), 0.014f);
		float num2 = Class692.smethod_3310(P_0, new Vector3(0.06f, 0.138f, 0.026f), new Vector3(0.056f, 0.078f, 0.034f), 0.027f, 0.0185f);
		num2 = Class692.smethod_3312(num2, Class692.smethod_3310(P_0, new Vector3(0.056f, 0.078f, 0.034f), new Vector3(0.055f, 0.022f, 0.046f), 0.0185f, 0.0165f), 0.012f);
		num2 = Class692.smethod_3312(num2, smethod_3098(P_0, 0.055f, 0.052f, 0.072f, 1f), 0.01f);
		float num3 = Class692.smethod_3312(num, num2, 0.013f);
		float num4 = Class692.smethod_3309(P_0, new Vector3(0.062f, 0.052f, -0.036f), new Vector3(0.032f, 0.044f, 0.052f));
		float num5 = Class692.smethod_3312(Class692.smethod_3310(P_0, new Vector3(0.078f, 0.014f, -0.03f), new Vector3(0.079f, 0.013f, 0.012f), 0.0135f, 0.0135f), smethod_3098(P_0, 0.08f, 0.014f, 0.032f, 0.92f), 0.009f);
		return MathF.Max(Class692.smethod_3312(num3, Class692.smethod_3312(num4, num5, 0.012f), 0.01f), 0f - P_0.Y);
	}

	internal static float smethod_3098(Vector3 P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = Class692.smethod_3309(P_0, new Vector3(P_1, 0.013f, P_2 + 0.004f), new Vector3(0.0205f, 0.0135f, 0.023f) * P_4);
		for (int i = 0; i < 4; i++)
		{
			float num2 = (float)i - 1.5f;
			num = Class692.smethod_3312(num, Class692.smethod_3309(P_0, new Vector3(P_1 + num2 * 0.01f * P_4, 0.009f, P_3 - 0.0024f * num2 * num2), new Vector3(0.0062f, 0.0092f, 0.011f) * P_4), 0.0035f);
		}
		return num;
	}

	internal static List<Struct316> smethod_3099()
	{
		List<Struct316> list = Class692.smethod_3314(smethod_3097, new Vector3(-0.112f, -0.012f, -0.13f), new Vector3(0.112f, 0.3f, 0.096f), 0.0082f, delegate(Vector3 P_0, Vector3 P_1)
		{
			float num4 = MathF.Abs(P_0.X);
			Vector4 value = Vector4.Lerp(Vector4.Lerp(vector4, vector4_0, 0.75f * smethod_3096(0.2f, 1f, 0f - P_1.Z) * smethod_3096(0.05f, 0.12f, P_0.Y) + 0.35f * smethod_3096(0.02f, 0f, P_0.Y)), vector4_1, 0.55f * smethod_3096(0.2f, 0.9f, P_1.X * (float)MathF.Sign(P_0.X) * ((P_0.Y < 0.11f) ? 1f : 0f)));
			float num5 = 0.0035f * MathF.Sin(P_0.Y * 95f);
			float x = (1f - smethod_3096(-0.006f, 0.006f, num4 - (0.013f + 0.026f * smethod_3096(0.085f, 0.175f, P_0.Y)) - num5)) * smethod_3096(0.026f, 0.04f, P_0.Z) * smethod_3096(0.07f, 0.082f, P_0.Y);
			float num6 = 1f - smethod_3096(0.02f, 0.03f, P_0.Y);
			return Vector4.Lerp(amount: MathF.Max(x, num6 * ((P_0.Z > 0.015f) ? 1f : 0f)), value1: value, value2: vector4_2);
		});
		for (int num = -1; num <= 1; num += 2)
		{
			for (int num2 = 0; num2 < 4; num2++)
			{
				float num3 = (float)num2 - 1.5f;
				MathHelper.smethod_2951(list, new Vector3((float)num * (0.055f + num3 * 0.01f), 0.0052f, 0.0825f - 0.0024f * num3 * num3), new Vector3(0.002f, 0.0026f, 0.0048f), vector4_10, 4, 6);
				MathHelper.smethod_2951(list, new Vector3((float)num * (0.08f + num3 * 0.0092f), 0.0048f, 0.0415f - 0.0022f * num3 * num3), new Vector3(0.0019f, 0.0024f, 0.0044f), vector4_10, 4, 6);
			}
		}
		return list;
	}

	internal static float smethod_3100(Vector3 P_0)
	{
		P_0.X = MathF.Abs(P_0.X);
		float num = Class692.smethod_3312(Class692.smethod_3312(Class692.smethod_3312(Class692.smethod_3311(P_0, new Vector3(0f, 0.01f, -0.006f), new Vector3(0.057f, 0.041f, 0.05f), 0.036f), Class692.smethod_3309(P_0, new Vector3(0.046f, -0.012f, 0.006f), new Vector3(0.026f, 0.031f, 0.033f)), 0.016f), Class692.smethod_3310(P_0, new Vector3(0f, -0.012f, -0.016f), new Vector3(0f, -0.046f, -0.03f), 0.046f, 0.045f), 0.024f), Class692.smethod_3309(P_0, new Vector3(0.025f, 0.0275f, 0.034f), new Vector3(0.021f, 0.0105f, 0.014f)), 0.012f);
		float num2 = Class692.smethod_3311(P_0, new Vector3(0f, -0.0155f, 0.062f), new Vector3(0.0275f, 0.018f, 0.034f), 0.015f);
		num2 = Class692.smethod_3312(num2, Class692.smethod_3309(P_0, new Vector3(0.0155f, -0.0235f, 0.073f), new Vector3(0.0165f, 0.016f, 0.024f)), 0.008f);
		float num3 = Class692.smethod_3312(num, num2, 0.015f);
		float num4 = Class692.smethod_3310(P_0, new Vector3(0f, -0.035f, 0.024f), new Vector3(0f, -0.0415f, 0.074f), 0.023f, 0.0135f);
		float num5 = Class692.smethod_3312(num3, num4, 0.0035f);
		float x = Class692.smethod_3310(P_0, new Vector3(0f, -0.0335f, 0.0965f), new Vector3(0.0185f, -0.0385f, 0.082f), 0.0022f, 0.0026f);
		x = MathF.Min(x, Class692.smethod_3310(P_0, new Vector3(0.0185f, -0.0385f, 0.082f), new Vector3(0.032f, -0.033f, 0.05f), 0.0026f, 0.0024f));
		x = MathF.Min(x, Class692.smethod_3310(P_0, new Vector3(0f, -0.014f, 0.101f), new Vector3(0f, -0.033f, 0.0985f), 0.0016f, 0.0018f));
		return Class692.smethod_3313(Class692.smethod_3312(Class692.smethod_3313(Class692.smethod_3313(num5, x, 0.003f), Class692.smethod_3310(P_0, new Vector3(0f, 0.052f, 0.026f), new Vector3(0f, 0.014f, 0.052f), 0.0035f, 0.004f), 0.012f), Class692.smethod_3309(P_0, new Vector3(0f, -0.003f, 0.096f), new Vector3(0.015f, 0.0105f, 0.0085f)), 0.0025f), Vector3.Distance(P_0, vector3_3 + new Vector3(0.001f, 0f, 0.004f)) - 0.0105f, 0.005f);
	}

	internal static List<Struct316> smethod_3101()
	{
		return Class692.smethod_3314(smethod_3100, new Vector3(-0.084f, -0.1f, -0.084f), new Vector3(0.084f, 0.066f, 0.114f), 0.0054f, delegate(Vector3 P_0, Vector3 P_1)
		{
			float num = MathF.Abs(P_0.X);
			Vector3 vector = new Vector3(num, P_0.Y, P_0.Z);
			Vector4 value = Vector4.Lerp(Vector4.Lerp(vector4, vector4_0, 0.7f * smethod_3096(0.01f, 0.05f, P_0.Y) * smethod_3096(0.02f, -0.06f, P_0.Z)), vector4_1, 0.6f * smethod_3096(0.03f, 0.055f, num) * smethod_3096(0.02f, -0.02f, P_0.Y));
			float num2 = 0.003f + 0.007f * smethod_3096(0.046f, 0.01f, P_0.Y) + 0.04f * smethod_3096(0.052f, 0.078f, P_0.Z - 0.35f * num);
			float x = (1f - smethod_3096(-0.0034f, 0.0034f, num - num2)) * smethod_3096(0.012f, 0.026f, P_0.Z) * (1f - smethod_3096(0.043f, 0.05f, P_0.Y));
			x = MathF.Max(x, smethod_3096(0.032f, 0.044f, P_0.Z) * smethod_3096(-0.032f, -0.04f, P_0.Y));
			Vector4 value2 = Vector4.Lerp(Vector4.Lerp(amount: MathF.Max(x, smethod_3096(-0.048f, -0.058f, P_0.Y) * smethod_3096(-0.01f, 0.006f, P_0.Z)), value1: value, value2: vector4_2), vector4_0 * 0.55f + new Vector4(0f, 0f, 0f, 0.45f), 0.85f * (1f - smethod_3096(0.012f, 0.0165f, Vector3.Distance(vector, vector3_3))));
			float x2 = MathF.Min(Class692.smethod_3310(vector, new Vector3(0f, -0.0335f, 0.0965f), new Vector3(0.0185f, -0.0385f, 0.082f), 0f, 0f), Class692.smethod_3310(vector, new Vector3(0.0185f, -0.0385f, 0.082f), new Vector3(0.032f, -0.033f, 0.05f), 0f, 0f));
			return Vector4.Lerp(amount: 0.92f * (1f - smethod_3096(0.0024f, 0.0052f, MathF.Min(x2, Class692.smethod_3310(vector, new Vector3(0f, -0.014f, 0.101f), new Vector3(0f, -0.033f, 0.0985f), 0f, 0f) + 0.0008f))), value1: value2, value2: vector4_3);
		});
	}

	internal static List<Struct316> smethod_3102()
	{
		Class655 @class = new Class655();
		@class.vector3 = vector3_1;
		@class.vector3_0 = new Vector3(0.069f, 0.069f, -0.01f);
		@class.vector3_1 = new Vector3(0.087f, 0.05f, 0.017f);
		return Class692.smethod_3314(delegate(Vector3 P_0)
		{
			Struct303 @struct = default(Struct303);
			@struct.vector3 = Vector3.Normalize(new Vector3(0.25f, 0.45f, 0.86f));
			Vector3 vector = P_0 - @class.vector3;
			vector += @struct.vector3 * (Vector3.Dot(vector, @struct.vector3) * 1.1f);
			vector += @class.vector3;
			return Class692.smethod_3312(Class692.smethod_3310(vector, @class.vector3, @class.method_1722(@class.vector3_0, ref @struct), 0.0215f, 0.0165f), Class692.smethod_3310(vector, @class.method_1722(@class.vector3_0, ref @struct), @class.method_1722(@class.vector3_1, ref @struct), 0.0165f, 0.009f), 0.012f) * 0.5f;
		}, new Vector3(0.012f, 0.004f, -0.05f), new Vector3(0.112f, 0.1f, 0.044f), 0.0058f, (Vector3 P_0, Vector3 P_1) => Vector4.Lerp(Vector4.Lerp(vector4, vector4_0, 0.65f), vector4_5, 0.75f * smethod_3096(0.35f, 0.75f, P_1.Z) * smethod_3096(0.067f, 0.058f, P_0.Y) * smethod_3096(0.016f, 0.004f, P_0.Z)));
	}

	internal static void smethod_3103(List<Struct316> P_0, int P_1, Vector3 P_2, float P_3)
	{
		Class656 CS_0024_003C_003E8__locals21 = new Class656();
		CS_0024_003C_003E8__locals21.@int = P_1;
		Vector3 vector = vector3_3 * new Vector3(CS_0024_003C_003E8__locals21.@int, 1f, 1f);
		CS_0024_003C_003E8__locals21.vector3 = Vector3.Normalize(new Vector3((float)CS_0024_003C_003E8__locals21.@int * 0.22f, 0f, 1f));
		CS_0024_003C_003E8__locals21.vector3_0 = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, CS_0024_003C_003E8__locals21.vector3));
		Vector3 vector2 = Vector3.Normalize(P_2 - vector);
		if (Vector3.Dot(vector2, CS_0024_003C_003E8__locals21.vector3) < -0.6f)
		{
			return;
		}
		CS_0024_003C_003E8__locals21.vector3_1 = Vector3.Normalize(vector2 + CS_0024_003C_003E8__locals21.vector3 * 0.6f + new Vector3(0.28f, 0.75f, 0f));
		(float, Vector4)[] obj = new(float, Vector4)[5]
		{
			(0.5f, vector4_3),
			(0.72f, vector4_9 * new Vector4(0.62f, 0.62f, 0.62f, 1f)),
			(0.98f, vector4_9),
			(1.1f, vector4_9 * new Vector4(0.45f, 0.4f, 0.4f, 1f)),
			(1.6f, vector4_3)
		};
		float num = 0f;
		(float, Vector4)[] array = obj;
		for (int i = 0; i < array.Length; i++)
		{
			(float, Vector4) tuple = array[i];
			float item = tuple.Item1;
			Vector4 item2 = tuple.Item2;
			for (int j = 0; j < 22; j++)
			{
				Vector3 vector3 = CS_0024_003C_003E8__locals21.method_1724(num, j);
				Vector3 vector4 = CS_0024_003C_003E8__locals21.method_1724(num, j + 1);
				Vector3 vector5 = CS_0024_003C_003E8__locals21.method_1724(item, j + 1);
				Vector3 vector6 = CS_0024_003C_003E8__locals21.method_1724(item, j);
				smethod_3104(P_0, vector, vector3, vector4, vector5, 0.0108f, item2, 0.8f, (Vector3 vector12) => 0.9f + 1.6f * MathF.Pow(MathF.Max(0f, Vector3.Dot(vector12, CS_0024_003C_003E8__locals21.vector3_1)), 24f));
				smethod_3104(P_0, vector, vector3, vector5, vector6, 0.0108f, item2, 0.8f, (Vector3 vector12) => 0.9f + 1.6f * MathF.Pow(MathF.Max(0f, Vector3.Dot(vector12, CS_0024_003C_003E8__locals21.vector3_1)), 24f));
			}
			num = item;
		}
		if (P_3 < 0.3f)
		{
			MathHelper.smethod_2951(P_0, vector + Vector3.Normalize(CS_0024_003C_003E8__locals21.vector3 + CS_0024_003C_003E8__locals21.vector3_0 * 0.26f + Vector3.UnitY * 0.34f) * 0.0108f, new Vector3(0.002f, 0.002f, 0.0009f), Vector4.One, 4, 8);
		}
		Struct304 @struct = default(Struct304);
		@struct.@int = -1;
		Struct305 struct2 = default(Struct305);
		while (@struct.@int <= 1)
		{
			struct2.@float = ((@struct.@int > 0) ? (0.66f + -1.08f * P_3) : (-0.5f));
			struct2.array = new float[4] { 0f, 0.16f, 0.45f, 0.85f };
			for (int num2 = 0; num2 < 14; num2++)
			{
				for (int num3 = 0; num3 + 1 < struct2.array.Length; num3++)
				{
					Vector3 vector7 = CS_0024_003C_003E8__locals21.method_1723(num2, num3, ref @struct, ref struct2);
					Vector3 vector8 = CS_0024_003C_003E8__locals21.method_1723(num2 + 1, num3, ref @struct, ref struct2);
					Vector3 vector9 = CS_0024_003C_003E8__locals21.method_1723(num2 + 1, num3 + 1, ref @struct, ref struct2);
					Vector3 vector10 = CS_0024_003C_003E8__locals21.method_1723(num2, num3 + 1, ref @struct, ref struct2);
					Vector4 vector11 = ((num3 == 0) ? vector4_3 : Vector4.Lerp(vector4_0, Class652.vector4, 0.45f * (float)(num3 - 1)));
					smethod_3104(P_0, vector, vector7, vector8, vector9, 0.0118f, vector11, 0.5f, null);
					smethod_3104(P_0, vector, vector7, vector9, vector10, 0.0118f, vector11, 0.5f, null);
				}
			}
			@struct.@int += 2;
		}
	}

	internal static void smethod_3104(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, float P_5, Vector4 P_6, float P_7, Func<Vector3, float>? tint)
	{
		if (!(Vector3.Cross(P_3 - P_2, P_4 - P_2).LengthSquared() < 1E-09f))
		{
			P_0.Add(new Struct316
			{
				vector3 = P_1 + P_2 * P_5,
				vector3_0 = P_1 + P_3 * P_5,
				vector3_1 = P_1 + P_4 * P_5,
				vector3_2 = P_1,
				vector3_3 = Vector3.Normalize(P_2 + P_3 + P_4),
				vector3_4 = P_2,
				vector3_5 = P_3,
				vector3_6 = P_4,
				vector4 = P_6,
				bool_1 = true,
				@float = P_7,
				vector3_7 = ((tint == null) ? default(Vector3) : new Vector3(tint(P_2), tint(P_3), tint(P_4)))
			});
		}
	}

	internal static void smethod_3105(List<Struct316> P_0, double P_1, Vector3 P_2, float P_3)
	{
		double num = P_1 % 3.7;
		float num2 = ((num < 0.18) ? (1f - MathF.Abs((float)(num / 0.09) - 1f)) : 0f);
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_3103(P_0, i, P_2, smethod_3096(0f, 1f, num2));
		}
		int count = P_0.Count;
		MathHelper.smethod_2952(P_0, new Vector3(0f, -0.003f, 0.0962f), new Vector3(0.0156f, 0.0112f, 0.0092f), 2.4f, vector4_4, 10, 18);
		MathHelper.smethod_2955(P_0, count, P_2, 0.8f, 0.85f);
		for (int j = -1; j <= 1; j += 2)
		{
			MathHelper.smethod_2951(P_0, new Vector3((float)j * 0.0074f, -0.0048f, 0.103f), new Vector3(0.0034f, 0.0026f, 0.002f), vector4_3, 5, 10);
		}
		if (!(P_3 < 0.05f))
		{
			float num3 = (float)Math.Sin(P_1 * 15.0) * 0.0015f;
			(Vector3[] Spine, float[] Radius) tuple = MathHelper.smethod_2929(new Vector3[4]
			{
				new Vector3(0.004f, -0.036f, 0.08f),
				new Vector3(0.005f, -0.0365f, 0.097f),
				new Vector3(0.006f, -0.044f - 0.004f * P_3 + num3, 0.1035f),
				new Vector3(0.006f, -0.044f - 0.018f * P_3 + num3, 0.103f)
			}, new float[4] { 0.005f, 0.0056f, 0.006f, 0.003f }, 4);
			Vector3[] item = tuple.Spine;
			float[] item2 = tuple.Radius;
			int count2 = P_0.Count;
			MathHelper.smethod_2966(P_0, item, item2, vector4_11, 10);
			MathHelper.smethod_2951(P_0, item[^1], new Vector3(0.0034f, 0.003f, 0.0026f), vector4_11, 5, 10);
			MathHelper.smethod_2941(P_0, count2, P_0.Count, Matrix4x4.CreateTranslation(-0.005f, 0f, 0f) * Matrix4x4.CreateScale(1.7f, 1f, 1f) * Matrix4x4.CreateTranslation(0.005f, 0f, 0f));
		}
	}

	internal static (Vector3 At, Vector3 Out) smethod_3106(float P_0, float P_1)
	{
		Vector3 vector = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, vector3_5));
		Vector3 vector2 = Vector3.UnitX * MathF.Sin(P_0) + vector * MathF.Cos(P_0);
		Vector3 vector3 = vector3_4 + vector3_5 * P_1;
		float num = 0.02f;
		for (int i = 0; i < 24; i++)
		{
			num += MathF.Max(0.0002f, (0f - smethod_3097(vector3 + vector2 * num)) * 0.8f) * ((smethod_3097(vector3 + vector2 * num) < 0f) ? 1f : 0f);
		}
		return (At: vector3 + vector2 * num, Out: vector2);
	}

	internal static List<Struct316> smethod_3107()
	{
		Struct306 @struct = default(Struct306);
		@struct.list_1 = new List<Struct316>(4096);
		@struct.array_0 = new(float, float, float)[6]
		{
			(-0.0125f, -0.003f, -0.9f),
			(-0.0118f, 0.0035f, -0.55f),
			(-0.0075f, 0.0055f, 0f),
			(0.0075f, 0.0055f, 0f),
			(0.0118f, 0.0035f, 0.55f),
			(0.0125f, -0.003f, 0.9f)
		};
		@struct.array = new(Vector3, Vector3)[49];
		for (int i = 0; i <= 48; i++)
		{
			@struct.array[i] = smethod_3106(MathF.PI * 2f * (float)i / 48f, 0f);
		}
		for (int j = 0; j < 48; j++)
		{
			for (int k = 0; k + 1 < @struct.array_0.Length; k++)
			{
				var (vector, vector2) = smethod_3109(j, k, ref @struct);
				var (vector3, vector4) = smethod_3109(j + 1, k, ref @struct);
				var (vector5, vector6) = smethod_3109(j + 1, k + 1, ref @struct);
				var (vector7, vector8) = smethod_3109(j, k + 1, ref @struct);
				smethod_3110(vector, vector3, vector5, vector2, vector4, vector6, ref @struct);
				smethod_3110(vector, vector5, vector7, vector2, vector6, vector8, ref @struct);
			}
		}
		for (int l = 0; l < 14; l++)
		{
			var (vector9, vector10) = smethod_3106(MathF.PI * 2f * ((float)l + 0.5f) / 14f, 0f);
			vector9 += vector10 * 0.0045f;
			MathHelper.smethod_2966(@struct.list_1, new Vector3[5]
			{
				vector9,
				vector9 + vector10 * 0.003f,
				vector9 + vector10 * 0.0032f,
				vector9 + vector10 * 0.011f,
				vector9 + vector10 * 0.0185f
			}, new float[5] { 0.0066f, 0.0064f, 0.0052f, 0.003f, 0.0003f }, vector4_7, 10);
			if (l != 13)
			{
				(Vector3 At, Vector3 Out) tuple6 = smethod_3106(MathF.PI * 2f * ((float)l + 1f) / 14f, 0f);
				Vector3 item = tuple6.At;
				Vector3 item2 = tuple6.Out;
				for (int m = -1; m <= 1; m += 2)
				{
					MathHelper.smethod_2951(@struct.list_1, item + item2 * 0.0055f + vector3_5 * ((float)m * 0.0052f), new Vector3(0.0026f), vector4_7, 5, 8);
				}
			}
		}
		return @struct.list_1;
	}

	internal static void smethod_3108(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		int count = P_0.Count;
		(Vector3, Vector3) value = lazy_1_3.Value;
		Vector3 item = value.Item1;
		Vector3 item2 = value.Item2;
		Vector3[] array = new Vector3[13];
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float x = MathF.PI * 2f * (float)i / (float)(array.Length - 1);
			array[i] = new Vector3(0f, -0.004f + 0.0048f * MathF.Cos(x), 0.0048f * MathF.Sin(x));
			array2[i] = 0.0011f;
		}
		MathHelper.smethod_2966(P_0, array, array2, vector4_8, 6);
		MathHelper.smethod_2952(P_0, new Vector3(0f, -0.018f, 0.0015f), new Vector3(0.0108f, 0.0108f, 0.0018f), 2.4f, vector4_8, 10, 20);
		MathHelper.smethod_2952(P_0, new Vector3(0f, -0.018f, 0.0032f), new Vector3(0.006f, 0.006f, 0.0011f), 2f, vector4_8 * new Vector4(0.7f, 0.62f, 0.5f, 1f), 8, 14);
		float radians = 0.1f * (float)Math.Sin(P_1 * 2.3);
		MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateRotationZ(radians) * Matrix4x4.CreateTranslation(item + item2 * 0.01f - vector3_5 * 0.0105f));
		MathHelper.smethod_2955(P_0, count, P_2);
	}

	[CompilerGenerated]
	internal static (Vector3, Vector3) smethod_3109(int P_0, int P_1, ref Struct306 P_2)
	{
		var (vector, vector2) = P_2.array[P_0];
		return (vector + vector2 * P_2.array_0[P_1].Out + vector3_5 * P_2.array_0[P_1].Up, Vector3.Normalize(vector2 + vector3_5 * P_2.array_0[P_1].Tilt));
	}

	[CompilerGenerated]
	internal static void smethod_3110(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, ref Struct306 P_6)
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
			vector4 = vector4_6,
			bool_1 = true
		});
	}
}
