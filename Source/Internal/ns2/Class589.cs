using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class589
{
	private struct Struct225
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;

		public float float_1;
	}

	private struct Struct226
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;
	}

	private sealed class Class590(Struct226[,], Vector4, int) : IEquatable<Class590>
	{
		[CompilerGenerated]
		private readonly Struct226[,] array;

		[CompilerGenerated]
		private readonly Vector4 vector4;

		[CompilerGenerated]
		private readonly int @int;

		[CompilerGenerated]
		private Type property_286
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class590);
			}
		}

		public Class590(Struct226[,] P_0, Vector4 P_1, int P_2)
		{
			array = P_0;
			vector4 = P_1;
			@int = P_2;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public Struct226[,] method_1504()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1505(Struct226[,] P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector4 method_1506()
		{
			return vector4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1507(Vector4 P_0)
		{
			vector4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1508()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1509(int P_0)
		{
			@int = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3663());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1510(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_1510(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_3664());
			P_0.Append(method_1504());
			P_0.Append(StringDecryptor.Decode_1261());
			P_0.Append(method_1506().ToString());
			P_0.Append(StringDecryptor.Decode_3665());
			P_0.Append(method_1508().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class590? P_0, Class590? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class590? P_0, Class590? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(property_286) * -1521134295 + EqualityComparer<Struct226[,]>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<Vector4>.Default.GetHashCode(vector4)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class590);
		}

		[CompilerGenerated]
		public bool Equals(Class590? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_286 == P_0.property_286 && EqualityComparer<Struct226[,]>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<Vector4>.Default.Equals(vector4, P_0.vector4))
				{
					return EqualityComparer<int>.Default.Equals(@int, P_0.@int);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class590 method_1511()
		{
			return new Class590(this);
		}

		[CompilerGenerated]
		private Class590(Class590 P_0)
		{
			array = P_0.array;
			vector4 = P_0.vector4;
			@int = P_0.@int;
		}

		[CompilerGenerated]
		public void method_1512(out Struct226[,] P_0, out Vector4 P_1, out int P_2)
		{
			P_0 = method_1504();
			P_1 = method_1506();
			P_2 = method_1508();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Struct227
	{
		public List<Class590> list_1;
	}

	private static readonly Vector3 vector3 = new Vector3(0.062f, -0.17f, -0.15f);

	private static readonly Vector2[] array = new Vector2[6]
	{
		new Vector2(0f, -0.02f),
		new Vector2(0.045f, 0.085f),
		new Vector2(0.125f, 0.18f),
		new Vector2(0.235f, 0.245f),
		new Vector2(0.335f, 0.25f),
		new Vector2(0.4f, 0.225f)
	};

	private const float @float = 0.72f;

	private static readonly Vector4 vector4 = new Vector4(0.925f, 0.935f, 0.985f, 1f);

	private static readonly Vector4 vector4_0 = new Vector4(0.955f, 0.955f, 0.975f, 1f);

	private static readonly Vector4 vector4_1 = new Vector4(0.985f, 0.972f, 0.945f, 1f);

	private static readonly Lazy<List<Class590>> lazy_1 = new Lazy<List<Class590>>(smethod_2696);

	private static readonly List<Struct225> list_1 = new List<Struct225>(64);

	private static readonly Random random = new Random();

	private static double @double;

	private static double double_0 = -1.0;

	private static double double_1;

	private static float float_0 = 1.3f;

	private static float float_1 = 11f;

	private const int @int = 15;

	public static void smethod_2693(List<Struct316> P_0, double P_1, float P_2, bool P_3, Vector3 P_4, Matrix4x4 P_5, Func<Vector3, Vector3> P_6, bool P_7 = true)
	{
		double num = ((!P_7 || double_0 < 0.0) ? 0.0 : Math.Clamp(P_1 - double_0, 0.0, 0.1));
		if (P_7)
		{
			double_0 = P_1;
		}
		float num2 = (P_3 ? 4.6f : ((P_2 > 0.8f) ? 2.1f : 1.3f));
		float num3 = (P_3 ? 25f : ((P_2 > 0.8f) ? 15f : 11f));
		float num4 = (float)(1.0 - Math.Exp((0.0 - num) * 5.0));
		float_0 += (num2 - float_0) * num4;
		float_1 += (num3 - float_1) * num4;
		@double += num * (double)float_0 * 2.0 * Math.PI;
		float num5 = (float)((P_7 ? @double : (P_1 * 2.0 * Math.PI * 1.3)) % (Math.PI * 2.0));
		float num6 = (P_7 ? float_1 : 11f);
		float num7 = (float)(P_1 * 0.28 % 1.0) * 1.1f - 0.2f;
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_2694(P_0, i, num5, num6, num7, P_5 * Matrix4x4.CreateTranslation(P_4), P_6, num);
		}
		int num8 = list_1.Count - 1;
		while (P_7 && num8 >= 0)
		{
			Struct225 value = list_1[num8];
			value.@float += (float)num;
			if (value.@float >= value.float_0)
			{
				list_1.RemoveAt(num8);
			}
			else
			{
				value.vector3 += value.vector3_0 * (float)num;
				list_1[num8] = value;
			}
			num8--;
		}
	}

	private static void smethod_2694(List<Struct316> P_0, int P_1, float P_2, float P_3, float P_4, Matrix4x4 P_5, Func<Vector3, Vector3> P_6, double P_7)
	{
		Span<Vector3> span = stackalloc Vector3[25];
		Span<Vector2> span2 = stackalloc Vector2[25];
		Vector3 vector = Class589.vector3 * new Vector3(P_1, 1f, 1f);
		for (int i = 0; i <= 24; i++)
		{
			float num = (float)i / 24f;
			float x = (25f + P_3 * (0.5f + 0.5f * MathF.Sin(P_2 - 1.3f * num)) - 9f * num) * (MathF.PI / 180f);
			span2[i] = new Vector2(MathF.Cos(x), MathF.Sin(x));
			span[i] = vector;
			vector += new Vector3((float)P_1 * span2[i].X, 0f, 0f - span2[i].Y) * 0.030000001f;
		}
		List<Class590> value = lazy_1.Value;
		Span<Vector3> span3 = stackalloc Vector3[64];
		Span<Vector3> span4 = stackalloc Vector3[64];
		Span<float> span5 = stackalloc float[64];
		foreach (Class590 item in value)
		{
			int length = item.method_1504().GetLength(0);
			int length2 = item.method_1504().GetLength(1);
			for (int j = 0; j < length; j++)
			{
				for (int k = 0; k < length2; k++)
				{
					ref Struct226 reference = ref item.method_1504()[j, k];
					float num2 = Math.Clamp(reference.vector3.X / 0.72f, 0f, 0.999f) * 24f;
					int num3 = (int)num2;
					Vector2 vector2 = Vector2.Lerp(span2[num3], span2[num3 + 1], num2 - (float)num3);
					Vector3 vector3 = new Vector3((float)P_1 * vector2.X, 0f, 0f - vector2.Y);
					Vector3 vector4 = new Vector3((float)(-P_1) * vector2.Y, 0f, 0f - vector2.X);
					Vector3 vector5 = Vector3.Lerp(span[num3], span[num3 + 1], num2 - (float)num3) + ((reference.vector3.X < 0f) ? (vector3 * reference.vector3.X) : Vector3.Zero);
					int index = j * length2 + k;
					span3[index] = Vector3.Transform(vector5 + Vector3.UnitY * reference.vector3.Y + vector4 * reference.vector3.Z, P_5);
					span4[index] = Vector3.TransformNormal(vector3 * reference.vector3_0.X + Vector3.UnitY * reference.vector3_0.Y + vector4 * reference.vector3_0.Z, P_5);
					float num4 = reference.vector3.X - P_4 + 0.35f * reference.vector3.Y;
					span5[index] = reference.@float * (1f + 0.16f * MathF.Exp((0f - num4) * num4 / 0.004f));
				}
			}
			for (int l = 0; l + 1 < length; l++)
			{
				for (int m = 0; m + 1 < length2; m++)
				{
					int num5 = l * length2 + m;
					int num6 = num5 + 1;
					int num7 = num5 + length2;
					int num8 = num7 + 1;
					for (int n = -1; n <= 1; n += 2)
					{
						if (item.method_1508() == 0 || item.method_1508() == n)
						{
							smethod_2695(P_0, span3, span4, span5, num5, num6, num8, n, item.method_1506());
							smethod_2695(P_0, span3, span4, span5, num5, num8, num7, n, item.method_1506());
						}
					}
				}
			}
		}
		double_1 += P_7 * 5.0;
		while (P_7 > 0.0 && double_1 >= 1.0 && list_1.Count < 64)
		{
			double_1 -= 1.0;
			Struct226[,] array = value[random.Next(15)].method_1504();
			Vector3 vector6 = array[random.Next(2, array.GetLength(0)), 1].vector3;
			float num9 = Math.Clamp(vector6.X / 0.72f, 0f, 0.999f) * 24f;
			list_1.Add(new Struct225
			{
				vector3 = P_6(Vector3.Transform(span[(int)num9] + Vector3.UnitY * vector6.Y, P_5)),
				vector3_0 = new Vector3((float)(random.NextDouble() - 0.5) * 0.1f, -0.15f - (float)random.NextDouble() * 0.12f, (float)(random.NextDouble() - 0.5) * 0.1f),
				float_0 = 0.8f + (float)random.NextDouble() * 0.7f,
				float_1 = (float)random.NextDouble() * 10f
			});
		}
		if (double_1 > 3.0)
		{
			double_1 = 3.0;
		}
	}

	private static void smethod_2695(List<Struct316> tris, Span<Vector3> P_1, Span<Vector3> P_2, Span<float> P_3, int P_4, int P_5, int P_6, int P_7, Vector4 P_8)
	{
		Vector3 vector = P_2[P_4] * P_7;
		Vector3 vector2 = P_2[P_5] * P_7;
		Vector3 vector3 = P_2[P_6] * P_7;
		Vector3 vector4 = Vector3.Cross(P_1[P_5] - P_1[P_4], P_1[P_6] - P_1[P_4]);
		float num = vector4.Length();
		if (!(num < 1E-08f))
		{
			vector4 /= num;
			if (Vector3.Dot(vector4, vector + vector2 + vector3) < 0f)
			{
				vector4 = -vector4;
			}
			tris.Add(new Struct316
			{
				vector3 = P_1[P_4],
				vector3_0 = P_1[P_5],
				vector3_1 = P_1[P_6],
				vector3_2 = (P_1[P_4] + P_1[P_5] + P_1[P_6]) / 3f - vector4 * 0.02f,
				vector3_3 = vector + vector2 + vector3,
				vector3_4 = vector,
				vector3_5 = vector2,
				vector3_6 = vector3,
				vector3_7 = new Vector3(P_3[P_4], P_3[P_5], P_3[P_6]),
				vector4 = P_8,
				bool_1 = true,
				@float = 0.72f
			});
		}
	}

	private static List<Class590> smethod_2696()
	{
		Struct227 @struct = default(Struct227);
		@struct.list_1 = new List<Class590>(96);
		smethod_2703(15, 0f, 1f, 1f, 0.03f, 0f, vector4, 0, 0f, 9, 1, ref @struct);
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_2703(13, 0.02f, 0.97f, 0.66f, 0.0285f, (float)i * 0.01f, vector4_0, i, 3f, 7, 2, ref @struct);
			smethod_2703(12, 0.02f, 0.94f, 0.43f, 0.0255f, (float)i * 0.0185f, vector4_0, i, 6f, 6, 3, ref @struct);
			smethod_2703(12, 0f, 0.92f, 0.27f, 0.0215f, (float)i * 0.0255f, vector4_1, i, 10f, 5, 4, ref @struct);
			for (int j = 0; j < 13; j++)
			{
				float num = (float)j / 13f;
				Vector2 vector = smethod_2700(array, num + 0.05f) - smethod_2700(array, num);
				@struct.list_1.Add(smethod_2697(smethod_2700(array, num) + Vector2.Normalize(new Vector2(0f - vector.Y, vector.X)) * 0.004f, MathF.Atan2(vector.Y, vector.X) - 0.16f, 0.072f - 0.018f * num, 0.0165f - 0.005f * num, (float)i * (0.03f - 0.01f * num), vector4_1, i, 5));
			}
		}
		return @struct.list_1;
	}

	private static Class590 smethod_2697(Vector2 P_0, float P_1, float P_2, float P_3, float P_4, Vector4 P_5, int P_6, int P_7)
	{
		Struct226[,] array = new Struct226[P_7, 5];
		Vector2 vector = new Vector2(MathF.Cos(P_1), MathF.Sin(P_1));
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		float num = ((P_4 < 0f) ? (-1f) : 1f);
		for (int i = 0; i < P_7; i++)
		{
			float num2 = 1f - MathF.Pow(1f - (float)i / ((float)P_7 - 1f), 1.7f);
			float num3 = P_3 * MathF.Min(1f, 0.45f + 2.6f * num2) * ((num2 < 0.62f) ? 1f : MathF.Pow(MathF.Max(0f, 1f - MathF.Pow((num2 - 0.62f) / 0.38f, 2.3f)), 0.5f));
			Vector2 vector3 = P_0 + vector * (P_2 * num2) - vector2 * (P_2 * 0.1f * num2 * num2);
			for (int j = 0; j < 5; j++)
			{
				float num4 = (float)(j - 2) * 0.5f;
				float num5 = MathF.Abs(num4);
				Vector2 value = vector3 + vector2 * (num3 * num4);
				float z = P_4 + num * (0.0045f * (1f - num4 * num4) + 0.01f * num2 * num2);
				Vector2 vector4 = vector2 * (0.62f * num4 * num);
				Vector3 vector3_ = Vector3.Normalize(new Vector3(vector4.X - vector.X * 0.16f * num2 * num, vector4.Y - vector.Y * 0.16f * num2 * num, 1f));
				float num6 = 0.74f + 0.3f * MathF.Min(1f, num2 * 1.7f);
				num6 *= ((j == 2) ? 1.05f : ((num5 > 0.75f) ? ((num4 < 0f) ? 0.86f : 0.93f) : ((num4 < 0f) ? 0.95f : 1f)));
				array[i, j] = new Struct226
				{
					vector3 = new Vector3(value, z),
					vector3_0 = vector3_,
					@float = num6
				};
			}
		}
		return new Class590(array, P_5, P_6);
	}

	public static void smethod_2698(List<Struct229> P_0)
	{
		foreach (Struct225 item in list_1)
		{
			float num = (1f - item.@float / item.float_0) * (0.55f + 0.45f * (float)Math.Sin(item.@float * 16f + item.float_1));
			if (num > 0.02f)
			{
				P_0.Add(new Struct229(item.vector3, new Vector4(1f, 0.92f, 0.62f, num), 1.4f + 2.2f * num, true));
			}
		}
	}

	public static void smethod_2699()
	{
		list_1.Clear();
	}

	private static Vector2 smethod_2700(Vector2[] P_0, float P_1)
	{
		int num = P_0.Length - 1;
		float num2 = Math.Clamp(P_1, 0f, 1f) * (float)num;
		int num3 = Math.Min((int)num2, num - 1);
		float num4 = num2 - (float)num3;
		float num5 = num4 * num4;
		float num6 = num5 * num4;
		Vector2 vector = P_0[Math.Max(num3 - 1, 0)];
		Vector2 vector2 = P_0[num3];
		Vector2 vector3 = P_0[num3 + 1];
		Vector2 vector4 = P_0[Math.Min(num3 + 2, num)];
		return 0.5f * (2f * vector2 + (-vector + vector3) * num4 + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * num5 + (-vector + 3f * vector2 - 3f * vector3 + vector4) * num6);
	}

	[CompilerGenerated]
	internal static float smethod_2701(float P_0)
	{
		return (-96f + 92f * MathF.Pow(P_0, 1.5f)) * (MathF.PI / 180f);
	}

	[CompilerGenerated]
	internal static float smethod_2702(float P_0)
	{
		return 0.15f + 0.075f * MathF.Sin(MathF.PI / 2f * MathF.Min(1f, P_0 * 1.5f)) + 0.055f * P_0 * P_0;
	}

	[CompilerGenerated]
	internal static void smethod_2703(int P_0, float P_1, float P_2, float P_3, float P_4, float P_5, Vector4 P_6, int P_7, float P_8, int P_9, int P_10, ref Struct227 P_11)
	{
		Random random = new Random(P_10);
		for (int i = 0; i < P_0; i++)
		{
			float num = P_1 + (P_2 - P_1) * (float)i / ((float)P_0 - 1f);
			float num2 = (float)random.NextDouble() - 0.5f;
			float num3 = smethod_2701(num) + (P_8 + num2 * 3f) * (MathF.PI / 180f);
			P_11.list_1.Add(smethod_2697(smethod_2700(array, num), num3, smethod_2702(num) * P_3 * (1f + 0.07f * num2), P_4 * (0.88f + 0.24f * num), P_5 + (float)i * 0.0006f * ((P_5 < 0f) ? (-1f) : 1f), P_6, P_7, P_9));
		}
	}
}
