using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns3;

namespace ns2;

internal static class MathHelper
{
	internal sealed class Class628
	{
		public double @double = 3.0;

		public double double_0 = -10.0;

		public int @int = 1;
	}

	internal struct Struct273 : IEquatable<Struct273>
	{
		[CompilerGenerated]
		internal Vector3 vector3;

		[CompilerGenerated]
		internal Vector3 vector3_0;

		[CompilerGenerated]
		internal float @float;

		[CompilerGenerated]
		internal Vector3 vector3_1;

		[CompilerGenerated]
		internal Vector4 vector4;

		public Struct273(Vector3 P_0, Vector3 P_1, float P_2, Vector3 P_3, Vector4 P_4)
		{
			vector3 = P_0;
			vector3_0 = P_1;
			@float = P_2;
			vector3_1 = P_3;
			vector4 = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector3 method_1617()
		{
			return vector3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1618(Vector3 P_0)
		{
			vector3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector3 method_1619()
		{
			return vector3_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1620(Vector3 P_0)
		{
			vector3_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1621()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1622(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector3 method_1623()
		{
			return vector3_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1624(Vector3 P_0)
		{
			vector3_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector4 method_1625()
		{
			return vector4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1626(Vector4 P_0)
		{
			vector4 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3676());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1627(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1627(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3677());
			P_0.Append(method_1617().ToString());
			P_0.Append(StringDecryptor.Decode_3678());
			P_0.Append(method_1619().ToString());
			P_0.Append(StringDecryptor.Decode_3679());
			P_0.Append(method_1621().ToString());
			P_0.Append(StringDecryptor.Decode_3680());
			P_0.Append(method_1623().ToString());
			P_0.Append(StringDecryptor.Decode_1261());
			P_0.Append(method_1625().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct273 P_0, Struct273 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct273 P_0, Struct273 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Vector3>.Default.GetHashCode(vector3) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(vector3_0)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float)) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(vector3_1)) * -1521134295 + EqualityComparer<Vector4>.Default.GetHashCode(vector4);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct273)
			{
				return Equals((Struct273)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct273 P_0)
		{
			if (EqualityComparer<Vector3>.Default.Equals(vector3, P_0.vector3) && EqualityComparer<Vector3>.Default.Equals(vector3_0, P_0.vector3_0) && EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<Vector3>.Default.Equals(vector3_1, P_0.vector3_1))
			{
				return EqualityComparer<Vector4>.Default.Equals(vector4, P_0.vector4);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1628(out Vector3 P_0, out Vector3 P_1, out float P_2, out Vector3 P_3, out Vector4 P_4)
		{
			P_0 = method_1617();
			P_1 = method_1619();
			P_2 = method_1621();
			P_3 = method_1623();
			P_4 = method_1625();
		}
	}

	internal sealed class Class629
	{
		public Vector3[] array;

		public float[] array_0;

		public int @int;

		internal Vector3[] array_1;

		internal float[] array_2;

		internal Vector3 vector3;

		internal Vector3 vector3_0;

		public Class629(Vector3[] P_0, float[] P_1, int P_2, int P_3, float P_4, float P_5)
		{
			(array, array_0) = smethod_2929(P_0, P_1, P_2);
			if (P_4 > 0f)
			{
				Array.Reverse(array_0);
				smethod_2930(array_0, P_4);
				Array.Reverse(array_0);
			}
			if (P_5 > 0f)
			{
				smethod_2930(array_0, P_5);
			}
			@int = P_3;
			array_1 = new Vector3[array.Length - 1];
			array_2 = new float[array.Length - 1];
			vector3 = new Vector3(float.MaxValue);
			vector3_0 = new Vector3(float.MinValue);
			for (int i = 0; i < array.Length; i++)
			{
				vector3 = Vector3.Min(vector3, array[i] - new Vector3(array_0[i]));
				vector3_0 = Vector3.Max(vector3_0, array[i] + new Vector3(array_0[i]));
				if (i != array.Length - 1)
				{
					array_1[i] = array[i + 1] - array[i];
					float num = array_1[i].LengthSquared();
					array_2[i] = ((num > 1E-12f) ? (1f / num) : 0f);
					continue;
				}
				break;
			}
		}

		public bool method_1629(Vector3 P_0, float P_1)
		{
			if (P_0.X > vector3.X - P_1 && P_0.Y > vector3.Y - P_1 && P_0.Z > vector3.Z - P_1 && P_0.X < vector3_0.X + P_1 && P_0.Y < vector3_0.Y + P_1)
			{
				return P_0.Z < vector3_0.Z + P_1;
			}
			return false;
		}

		public float method_1630(Vector3 P_0, out Vector3 P_1)
		{
			float num = float.MaxValue;
			P_1 = Vector3.UnitY;
			for (int i = 0; i + 1 < array.Length; i++)
			{
				Vector3 vector = P_0 - array[i];
				float num2 = MathF.Max(0f, MathF.Min(1f, Vector3.Dot(vector, array_1[i]) * array_2[i]));
				Vector3 vector2 = vector - array_1[i] * num2;
				float num3 = vector2.Length();
				float num4 = num3 - (array_0[i] + (array_0[i + 1] - array_0[i]) * num2);
				if (!(num4 >= num))
				{
					num = num4;
					if (num3 > 1E-06f)
					{
						P_1 = vector2 / num3;
					}
				}
			}
			return num;
		}
	}

	internal sealed class Class630
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct Struct274
		{
			public List<Struct316> list_1;

			public Vector4 vector4;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct Struct275
		{
			public Vector3 vector3;
		}

		internal const float @float = 0.04f;

		internal Class629 class629;

		internal List<Class629> list_1 = new List<Class629>();

		public Class630(Class629 P_0)
		{
			class629 = P_0;
		}

		public void method_1631(Class629 P_0)
		{
			list_1.Add(P_0);
		}

		internal static float smethod_2998(float P_0, Vector3 P_1, float P_2, Vector3 P_3, out Vector3 P_4)
		{
			float num = Math.Clamp(0.5f + 0.5f * (P_2 - P_0) / 0.04f, 0f, 1f);
			P_4 = smethod_2945(Vector3.Lerp(P_3, P_1, num), P_1);
			return P_2 + (P_0 - P_2) * num - 0.04f * num * (1f - num);
		}

		internal void method_1632(Class629 P_0, Vector3 P_1, ref float P_2, ref Vector3 P_3)
		{
			if (P_0 != class629)
			{
				if (class629.method_1629(P_1, 0.04f))
				{
					P_2 = smethod_2998(P_2, P_3, class629.method_1630(P_1, out var vector), vector, out P_3);
				}
				return;
			}
			foreach (Class629 item in list_1)
			{
				if (item.method_1629(P_1, 0.04f))
				{
					P_2 = smethod_2998(P_2, P_3, item.method_1630(P_1, out var vector2), vector2, out P_3);
				}
			}
		}

		internal bool method_1633(Class629 P_0, Vector3 P_1, ref Vector3 P_2, out Vector3 P_3)
		{
			float num = 0f;
			P_3 = P_1;
			method_1632(P_0, P_2, ref num, ref P_3);
			for (int i = 0; i < 2; i++)
			{
				if (!(num < -0.0001f))
				{
					break;
				}
				P_2 += P_3 * MathF.Min(0f - num, 0.01f);
				num = P_0.method_1630(P_2, out P_3);
				method_1632(P_0, P_2, ref num, ref P_3);
			}
			return num > -0.004f;
		}

		public void method_1634(List<Struct316> P_0, Vector4 P_1)
		{
			method_1635(P_0, class629, P_1);
			foreach (Class629 item in list_1)
			{
				method_1635(P_0, item, P_1);
			}
		}

		internal void method_1635(List<Struct316> P_0, Class629 P_1, Vector4 P_2)
		{
			Struct274 @struct = default(Struct274);
			@struct.list_1 = P_0;
			@struct.vector4 = P_2;
			int num = P_1.array.Length;
			int num2 = P_1.@int;
			Vector3[,] array = new Vector3[num, num2];
			Vector3[,] array2 = new Vector3[num, num2];
			Vector3 vector = Vector3.Zero;
			for (int i = 0; i < num; i++)
			{
				Vector3 vector2 = smethod_2945(P_1.array[Math.Min(i + 1, num - 1)] - P_1.array[Math.Max(i - 1, 0)], Vector3.UnitZ);
				if (i == 0)
				{
					vector = Vector3.Cross(Vector3.Cross(vector2, (MathF.Abs(vector2.Y) < 0.9f) ? Vector3.UnitY : Vector3.UnitX), vector2);
				}
				vector = smethod_2945(vector - vector2 * Vector3.Dot(vector, vector2), vector);
				Vector3 vector3 = Vector3.Cross(vector2, vector);
				for (int j = 0; j < num2; j++)
				{
					double num3 = (double)(j * 2) * Math.PI / (double)num2;
					Vector3 vector4 = vector * (float)Math.Cos(num3) + vector3 * (float)Math.Sin(num3);
					Vector3 vector5 = P_1.array[i] + vector4 * P_1.array_0[i];
					method_1633(P_1, vector4, ref vector5, out array2[i, j]);
					array[i, j] = vector5;
				}
			}
			Struct275 struct2 = default(Struct275);
			for (int k = 0; k + 1 < num; k++)
			{
				struct2.vector3 = (P_1.array[k] + P_1.array[k + 1]) * 0.5f;
				for (int l = 0; l < num2; l++)
				{
					int num4 = (l + 1) % num2;
					smethod_2999(array[k, l], array[k, num4], array[k + 1, num4], array2[k, l], array2[k, num4], array2[k + 1, num4], ref @struct, ref struct2);
					smethod_2999(array[k, l], array[k + 1, num4], array[k + 1, l], array2[k, l], array2[k + 1, num4], array2[k + 1, l], ref @struct, ref struct2);
				}
			}
		}

		public void method_1636(List<Struct316> P_0, Class629 P_1, int P_2, int P_3, float P_4, Vector3 P_5, Vector4 P_6, Func<float, float>? lengthAt = null)
		{
			P_2 = (int)((float)P_2 * smethod_2958());
			Random random = new Random(P_3);
			int num = P_1.array.Length;
			for (int i = 0; i < P_2; i++)
			{
				float num2 = (float)random.NextDouble() * (float)(num - 1);
				double num3 = random.NextDouble() * 2.0 * Math.PI;
				int num4 = Math.Min((int)num2, num - 2);
				Vector3 vector = smethod_2945(P_1.array[num4 + 1] - P_1.array[num4], Vector3.UnitZ);
				Vector3 vector2 = Vector3.Normalize(Vector3.Cross(vector, (MathF.Abs(vector.Y) < 0.9f) ? Vector3.UnitY : Vector3.UnitX));
				Vector3 vector3 = vector2 * (float)Math.Cos(num3) + Vector3.Cross(vector, vector2) * (float)Math.Sin(num3);
				float num5 = P_1.array_0[num4] + (P_1.array_0[num4 + 1] - P_1.array_0[num4]) * (num2 - (float)num4);
				Vector3 vector4 = Vector3.Lerp(P_1.array[num4], P_1.array[num4 + 1], num2 - (float)num4) + vector3 * num5;
				Vector3 vector5;
				bool num6 = method_1633(P_1, vector3, ref vector4, out vector5);
				Vector3 vector6 = smethod_2962(random, vector5, (P_5 == Vector3.Zero) ? vector : P_5, 0.4f);
				float num7 = P_4 * (0.7f + 0.6f * (float)random.NextDouble()) * (lengthAt?.Invoke(num2 / (float)(num - 1)) ?? 1f);
				Vector4 vector7 = smethod_2961(random, P_6);
				if (num6 && num5 >= 0.004f)
				{
					smethod_2960(P_0, vector4 - vector5 * 0.003f, vector6, num7, vector5, vector7);
				}
			}
		}

		[CompilerGenerated]
		internal static void smethod_2999(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, ref Struct274 P_6, ref Struct275 P_7)
		{
			P_6.list_1.Add(new Struct316
			{
				vector3 = P_0,
				vector3_0 = P_1,
				vector3_1 = P_2,
				vector3_2 = P_7.vector3,
				vector3_3 = smethod_2945(P_3 + P_4 + P_5, P_3),
				vector4 = P_6.vector4,
				bool_1 = true,
				vector3_4 = P_3,
				vector3_5 = P_4,
				vector3_6 = P_5
			});
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class631
	{
		public static readonly Class631 class631 = new Class631();

		public static Func<float, float> func_2;

		public static Func<float, float> func_2_0;

		public static Func<float, float> func_2_1;

		public static Func<float, float> func_2_2;

		public static Func<float, float> func_2_3;

		public static Func<Vector3, bool> func_2_4;

		public static Func<Vector3, bool> func_2_5;

		public static Func<Vector3, bool> func_2_6;

		internal float method_1637(float P_0)
		{
			return 0.8f + 0.45f * MathF.Sin(MathF.PI * MathF.Min(1f, P_0 * 1.15f));
		}

		internal float method_1638(float P_0)
		{
			return 1.15f - 0.6f * P_0;
		}

		internal float method_1639(float P_0)
		{
			return 1.1f - 0.5f * P_0;
		}

		internal float method_1640(float P_0)
		{
			return 1.1f - 0.6f * P_0;
		}

		internal float method_1641(float P_0)
		{
			return 1.2f - 0.7f * P_0;
		}

		internal bool method_1642(Vector3 P_0)
		{
			return MathF.Abs(P_0.Y) < 0.9f;
		}

		internal bool method_1643(Vector3 P_0)
		{
			return P_0.Z > -0.6f;
		}

		internal bool method_1644(Vector3 P_0)
		{
			return P_0.Z < 0.6f;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct276
	{
		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct277
	{
		public List<Struct316> list_1;
	}

	[CompilerGenerated]
	internal sealed class Class632
	{
		public int @int;

		internal bool method_1645(Vector3 P_0)
		{
			return P_0.X * (float)@int > -0.5f;
		}
	}

	[CompilerGenerated]
	internal sealed class Class633
	{
		public Vector3 vector3;

		internal Vector3 method_1646(Vector3 P_0)
		{
			float num = Math.Clamp((vector3.Y - P_0.Y) / 0.28593752f, 0f, 1f);
			Vector3 result = P_0;
			result.Z = P_0.Z * (1f - 0.34f * num * num);
			return result;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct278
	{
		public int @int;

		public Random random;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct279
	{
		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct280
	{
		public int @int;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct281
	{
		public bool @bool;

		public Vector4 vector4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct282
	{
		public float @float;

		public float float_0;

		public Matrix4x4 matrix4x4;

		public Vector3 vector3;

		public float float_1;
	}

	[CompilerGenerated]
	internal sealed class Class634
	{
		public Vector3 vector3;

		public double @double;

		internal Vector4 method_1647(Vector3 P_0, Vector3 P_1, float P_2)
		{
			Vector3 vector = smethod_2945(vector3 - P_0, Vector3.UnitY);
			Vector3 vector2 = P_1 * (2f * Vector3.Dot(P_1, vector)) - vector;
			float amount = Math.Clamp(vector2.Y * 0.9f + 0.45f, 0f, 1f);
			float num = MathF.Exp(-30f * (vector2.Y - 0.3f) * (vector2.Y - 0.3f));
			float num2 = (float)Math.Cos((double)P_2 - @double * 1.5);
			float num3 = ((num2 > 0f) ? MathF.Pow(num2, 24f) : 0f);
			return new Vector4(Vector3.Lerp(Vector3.Lerp(MathHelper.vector3, vector3_0, amount), vector3_1, Math.Min(1f, 0.75f * num + 0.9f * num3)), 1f);
		}

		internal Vector4 method_1648(Vector3 P_0, Vector3 P_1, float P_2)
		{
			float num = MathF.Max(0f, Vector3.Dot(P_1, smethod_2945(vector3 - P_0, Vector3.UnitY)));
			return new Vector4(vector3_2, num * num);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct283
	{
		public Vector4[,] array;

		public float @float;

		public List<Struct316> list_1;

		public Vector3[,] array_0;

		public Vector3[,] array_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct284
	{
		public Vector3 vector3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct285
	{
		public float @float;

		public float float_0;

		public Vector3 vector3;

		public List<Struct316> list_1;

		public Vector4 vector4;
	}

	[CompilerGenerated]
	internal sealed class Class635
	{
		public List<Struct316> list_1;

		public int @int;

		public int int_0;

		public int int_1;

		public Matrix4x4 matrix4x4;

		public Matrix4x4 matrix4x4_0;

		internal void method_1649(int P_0)
		{
			Span<Struct316> span = CollectionsMarshal.AsSpan(list_1);
			int num = Math.Min(@int, int_0 + (P_0 + 1) * int_1);
			for (int i = int_0 + P_0 * int_1; i < num; i++)
			{
				smethod_2944(ref span[i], in matrix4x4, in matrix4x4_0);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class636
	{
		public List<Struct316> list_1;

		public List<Struct316> list_1_0;

		public int @int;

		public int int_0;

		public int int_1;

		public Matrix4x4 matrix4x4;

		public Matrix4x4 matrix4x4_0;

		internal void method_1650(int P_0)
		{
			Span<Struct316> span = CollectionsMarshal.AsSpan(list_1);
			Span<Struct316> span2 = CollectionsMarshal.AsSpan(list_1_0);
			int num = Math.Min(@int, (P_0 + 1) * int_0);
			for (int i = P_0 * int_0; i < num; i++)
			{
				ref Struct316 reference = ref span2[int_1 + i];
				reference = span[i];
				smethod_2944(ref reference, in matrix4x4, in matrix4x4_0);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct286
	{
		public int @int;

		public int int_0;

		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		public List<Struct316> list_1;

		public Vector4 vector4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct287
	{
		public Vector3[,] array;

		public List<Struct316> list_1;

		public Vector3[,] array_0;

		public Vector3 vector3;

		public Vector4 vector4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct288
	{
		public Vector3 vector3;

		public float @float;

		public float float_0;
	}

	internal static readonly Vector4 vector4 = new Vector4(0.17f, 0.17f, 0.19f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.36f, 0.36f, 0.41f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(1f, 0.62f, 0.76f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.8f, 0.36f, 0.5f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(1f, 0.88f, 0.93f, 1f);

	internal const float @float = 0.225f;

	internal const float float_0 = 0.104f;

	internal const float float_1 = 0.05f;

	internal const float float_2 = 0.011f;

	internal const int @int = 15;

	internal const int int_0 = 16;

	[ThreadStatic]
	internal static Class628? class628;

	internal static readonly Struct316[]?[] array = new Struct316[2][];

	internal static readonly Vector4 vector4_4 = new Vector4(1f, 0.84f, 0.15f, 1f);

	internal static readonly Vector4 vector4_5 = new Vector4(0.97f, 0.78f, 0.12f, 1f);

	internal static readonly Vector4 vector4_6 = new Vector4(1f, 0.52f, 0.08f, 1f);

	internal static readonly Vector4 vector4_7 = new Vector4(1f, 1f, 0.99f, 1f);

	internal static readonly Vector4 vector4_8 = new Vector4(1f, 0.58f, 0.64f, 1f);

	internal static readonly Vector4 vector4_9 = new Vector4(0.04f, 0.04f, 0.05f, 1f);

	internal const float float_3 = 0.72f;

	internal static readonly string[] array_0 = new string[4]
	{
		StringDecryptor.Decode_1509(),
		StringDecryptor.Decode_1510(),
		StringDecryptor.Decode_1511(),
		StringDecryptor.Decode_1512()
	};

	[ThreadStatic]
	internal static Class628? class628_0;

	internal static readonly Vector4 vector4_10 = new Vector4(0.32f, 0.08f, 0.12f, 1f);

	internal static readonly Vector4 vector4_11 = new Vector4(1f, 0.5f, 0.58f, 1f);

	internal static readonly Vector3 vector3 = new Vector3(0.8f, 0.47f, 0.1f);

	internal static readonly Vector3 vector3_0 = new Vector3(1f, 0.79f, 0.3f);

	internal static readonly Vector3 vector3_1 = new Vector3(1f, 0.97f, 0.8f);

	internal static readonly Vector3 vector3_2 = new Vector3(1f, 0.9f, 0.62f);

	internal const float float_4 = 0.265f;

	internal const float float_5 = 0.034f;

	internal const float float_6 = 0.021f;

	internal const float float_7 = 0.095f;

	internal static readonly Vector4 vector4_12 = new Vector4(0.06f, 0.06f, 0.07f, 1f);

	internal static readonly Vector4 vector4_13 = new Vector4(0.97f, 0.97f, 0.97f, 1f);

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static double @double = -1.0;

	internal static Vector3 vector3_3;

	internal static double double_0;

	internal static double double_1;

	internal static bool @bool;

	internal static bool bool_0;

	internal static double double_2 = -10.0;

	internal static double double_3 = -10.0;

	internal const double double_4 = 0.28;

	internal const double double_5 = 0.34;

	internal static readonly List<Struct316> list_1 = new List<Struct316>(4096);

	internal const float float_8 = 1.40625f;

	internal const int int_1 = 3000;

	internal const float float_9 = 0.1f;

	[ThreadStatic]
	internal static Dictionary<(int Seed, int Count, Vector3 At), Struct273[]>? dictionary_2;

	[ThreadStatic]
	internal static Vector3 vector3_4;

	[ThreadStatic]
	internal static float float_10;

	internal const float float_11 = 0.0036f;

	internal const float float_12 = 0.55f;

	internal static readonly Vector4 vector4_14 = new Vector4(0.46f, 0.28f, 0.12f, 1f);

	internal static readonly Vector4 vector4_15 = new Vector4(0.53f, 0.33f, 0.15f, 1f);

	internal static readonly Vector4 vector4_16 = new Vector4(0.93f, 0.6f, 0.27f, 1f);

	internal static readonly Vector4 vector4_17 = new Vector4(0.98f, 0.7f, 0.36f, 1f);

	internal static readonly Vector4 vector4_18 = new Vector4(0.86f, 0.52f, 0.22f, 1f);

	internal static readonly Vector4 vector4_19 = new Vector4(1f, 0.99f, 0.96f, 1f);

	internal const float float_13 = 0.075f;

	internal static readonly Vector4 vector4_20 = new Vector4(0.36f, 0.24f, 0.155f, 1f);

	internal static readonly Vector4 vector4_21 = new Vector4(0.58f, 0.415f, 0.28f, 1f);

	internal static readonly Vector4 vector4_22 = new Vector4(0.27f, 0.175f, 0.11f, 1f);

	internal static readonly Vector4 vector4_23 = new Vector4(0.235f, 0.175f, 0.145f, 1f);

	internal static readonly Vector4 vector4_24 = new Vector4(0.16f, 0.115f, 0.095f, 1f);

	internal static readonly Vector4 vector4_25 = new Vector4(0.9f, 0.68f, 0.25f, 1f);

	internal static void smethod_2917(List<Struct316> P_0, double P_1)
	{
		object obj = class628;
		if (obj == null)
		{
			obj = new Class628
			{
				@double = P_1 + 2.0
			};
			class628 = (Class628?)obj;
		}
		Class628 @class = (Class628)obj;
		if (P_1 >= @class.@double)
		{
			@class.double_0 = P_1;
			@class.@int = ((Random.Shared.Next(2) != 0) ? 1 : (-1));
			@class.@double = P_1 + 1.5 + Random.Shared.NextDouble() * 3.0;
		}
		double num = (P_1 - @class.double_0) / 0.34;
		float num2 = ((num >= 0.0 && num <= 1.0) ? ((float)Math.Abs(Math.Sin(Math.PI * 2.0 * num))) : 0f);
		float num3 = 0.34f * Math.Clamp((float)double_0 / 5.6f, 0f, 1f);
		for (int i = -1; i <= 1; i += 2)
		{
			float num4 = ((i == @class.@int) ? num2 : 0f);
			float num5 = 0.035f * (float)Math.Sin(P_1 * 1.1 + (double)i);
			Matrix4x4 matrix4x = Matrix4x4.CreateRotationY((float)i * (0.26f + 0.45f * num4)) * Matrix4x4.CreateRotationX(-0.06f - num3 - 0.3f * num4 + num5) * Matrix4x4.CreateRotationZ((float)(-i) * (0.15f + 0.1f * num3)) * Matrix4x4.CreateTranslation((float)i * 0.128f, 0.048f, -0.005f);
			smethod_2918(P_0, i, matrix4x);
		}
	}

	internal static void smethod_2918(List<Struct316> P_0, int P_1, Matrix4x4 P_2)
	{
		Struct278 @struct = default(Struct278);
		@struct.@int = P_1;
		Vector3 position = vector3_4;
		if (Matrix4x4.Invert(P_2, out var result))
		{
			vector3_4 = Vector3.Transform(position, result);
		}
		int count = P_0.Count;
		ref Struct316[] reference = ref array[(@struct.@int >= 0) ? 1u : 0u];
		if (reference == null)
		{
			List<Struct316> list = new List<Struct316>(960);
			smethod_2978(list, ref @struct);
			reference = list.ToArray();
		}
		P_0.AddRange(reference);
		@struct.random = new Random(77 + @struct.@int);
		for (int num = smethod_2982(300); num > 0; num--)
		{
			float num2 = smethod_2981(ref @struct) * 1.9f - 0.95f;
			float num3 = smethod_2981(ref @struct) * 0.92f;
			Vector3 vector = smethod_2975(num2, num3, -1f, ref @struct);
			smethod_2960(P_0, smethod_2974(num2, num3, -1f, ref @struct) - vector * 0.002f, smethod_2962(@struct.random, vector, new Vector3((0f - num2) * 0.35f, 1f, 0f), 0.1f), 0.02f + 0.012f * smethod_2981(ref @struct), vector, smethod_2961(@struct.random, smethod_2983(ref @struct)));
		}
		for (int num4 = smethod_2982(260); num4 > 0; num4--)
		{
			float num5 = ((smethod_2981(ref @struct) < 0.5f) ? (-1f) : 1f);
			float num6 = 1f - MathF.Pow(smethod_2981(ref @struct), 0.85f);
			Vector3 vector2 = smethod_2974(num5 * 0.97f, Math.Min(num6, 0.985f), 0f, ref @struct);
			Vector3 vector3 = Vector3.Normalize(Vector3.Normalize(smethod_2974(num5, Math.Min(1f, num6 + 0.05f), 0f, ref @struct) - smethod_2974(num5, Math.Max(0f, num6 - 0.05f), 0f, ref @struct)) + new Vector3(num5 * 0.42f, 0f, 0f) + smethod_2965(@struct.random) * 0.14f);
			smethod_2960(P_0, vector2, vector3, 0.012f + 0.012f * smethod_2981(ref @struct), smethod_2975(num5 * 0.9f, num6, -1f, ref @struct), smethod_2961(@struct.random, smethod_2983(ref @struct)));
		}
		for (int num7 = smethod_2982(64); num7 > 0; num7--)
		{
			float num8 = smethod_2981(ref @struct);
			float num9 = (float)(-@struct.@int) * (0.8f - 1.05f * num8 * num8);
			float num10 = 0.02f + 0.34f * (1f - num8) * smethod_2981(ref @struct);
			Vector3 vector4 = Vector3.Normalize(new Vector3((float)@struct.@int * (0.42f - 0.35f * num8 + 0.16f * smethod_2981(ref @struct)), 1f, 0.16f + 0.14f * smethod_2981(ref @struct)));
			Vector3 obj = smethod_2974(num9, num10, 1f, ref @struct);
			float num11 = 0.04f + 0.055f * smethod_2981(ref @struct);
			Vector3 unitZ = Vector3.UnitZ;
			Vector4 vector5 = smethod_2961(@struct.random, vector4_3);
			vector5.W = 0.72f;
			smethod_2960(P_0, obj, vector4, num11, unitZ, vector5);
			Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
			span[span.Length - 1].@float = 0.92f;
		}
		for (int num12 = smethod_2982(170); num12 > 0; num12--)
		{
			float num13 = smethod_2981(ref @struct) * 1.9f - 0.95f;
			float num14 = ((smethod_2981(ref @struct) < 0.5f) ? (-1f) : 1f);
			if (!(num13 * (float)@struct.@int > 0.8f))
			{
				Vector3 vector6 = smethod_2974(num13, 0.03f, num14, ref @struct);
				smethod_2960(P_0, vector6, Vector3.Normalize(new Vector3(num13 * 0.5f, 0.75f + 0.5f * smethod_2981(ref @struct), num14 * 0.55f) + smethod_2965(@struct.random) * 0.15f), 0.018f + 0.014f * smethod_2981(ref @struct), Vector3.Normalize(new Vector3(0f, 1f, num14)), smethod_2961(@struct.random, smethod_2983(ref @struct)));
			}
		}
		vector3_4 = position;
		smethod_2941(P_0, count, P_0.Count, P_2);
	}

	internal static void smethod_2919(List<Struct316> P_0, double P_1)
	{
		smethod_2951(P_0, new Vector3(0f, 0.24000001f, -0.02f), new Vector3(0.2f, 0.13f, 0.25f), vector4_4, 12, 20);
		smethod_2951(P_0, new Vector3(0f, 0.31f, -0.24f), new Vector3(0.08f, 0.07f, 0.07f), vector4_4, 7, 12);
		smethod_2951(P_0, new Vector3(0.19f, 0.26f, -0.04f), new Vector3(0.04f, 0.08f, 0.15f), vector4_5, 7, 12);
		smethod_2951(P_0, new Vector3(-0.19f, 0.26f, -0.04f), new Vector3(0.04f, 0.08f, 0.15f), vector4_5, 7, 12);
		smethod_2951(P_0, new Vector3(0f, 0.43f, 0.13f), new Vector3(0.13f, 0.13f, 0.13f), vector4_4, 12, 20);
		smethod_2951(P_0, new Vector3(0f, 0.41f, 0.27f), new Vector3(0.075f, 0.03f, 0.07f), vector4_6, 6, 14);
		smethod_2951(P_0, new Vector3(0.07f, 0.47f, 0.235f), new Vector3(0.022f, 0.026f, 0.022f), vector4_12, 5, 8);
		smethod_2951(P_0, new Vector3(-0.07f, 0.47f, 0.235f), new Vector3(0.022f, 0.026f, 0.022f), vector4_12, 5, 8);
		double num = Math.Clamp(double_0 / 4.3, 0.0, 1.0);
		if (num > 0.02)
		{
			double a = P_1 * 9.0;
			float num2 = (float)(Math.Sin(a) * 0.22 * num);
			float yPosition = (float)(Math.Abs(Math.Sin(a)) * 0.025 * num);
			Matrix4x4 matrix4x = smethod_2946(Vector3.Zero, Vector3.UnitZ, num2) * Matrix4x4.CreateTranslation(0f, yPosition, 0f);
			smethod_2941(P_0, 0, P_0.Count, matrix4x);
		}
	}

	[SpecialName]
	internal static Class628 smethod_2920()
	{
		return class628_0 ?? (class628_0 = new Class628());
	}

	internal static void smethod_2921(List<Struct316> P_0, double P_1)
	{
		int count = P_0.Count;
		Vector3 vector = -Vector3.UnitY;
		Vector3[] array = new Vector3[7]
		{
			new Vector3(0f, 0.085f, -0.04f),
			new Vector3(0f, 0.120000005f, -0.028f),
			new Vector3(0f, 0.165f, 0f),
			new Vector3(0f, 0.21f, 0.02f),
			new Vector3(0f, 0.24499999f, 0.03f),
			new Vector3(0f, 0.275f, 0.035f),
			new Vector3(0f, 0.305f, 0.04f)
		};
		float[] array2 = new float[7] { 0.08f, 0.1f, 0.097f, 0.088f, 0.08f, 0.072f, 0.055f };
		var (array3, array4) = smethod_2929(array, array2, 6);
		smethod_2966(P_0, array3, array4, vector4_7, 14);
		smethod_2951(P_0, new Vector3(0f, 0.095f, -0.04f), new Vector3(0.095f, 0.042f, 0.095f), vector4_7, 10, 20);
		smethod_2964(P_0, array3, array4, 1200, 201, 0.022f, vector, vector4_7, (float num5) => 0.8f + 0.45f * MathF.Sin(MathF.PI * MathF.Min(1f, num5 * 1.15f)));
		Vector3 vector2 = new Vector3(0f, 0.255f, 0.035f);
		Vector3 vector3 = new Vector3(0.098f, 0.058f, 0.09f);
		smethod_2951(P_0, vector2, vector3, vector4_7, 12, 20);
		smethod_2963(P_0, vector2, vector3, 600, 205, 0.03f, vector, vector4_7);
		for (int num = -1; num <= 1; num += 2)
		{
			smethod_2951(P_0, new Vector3((float)num * 0.062f, 0.11f, -0.03f), new Vector3(0.042f, 0.052f, 0.068f), vector4_7, 10, 16);
			smethod_2963(P_0, new Vector3((float)num * 0.062f, 0.11f, -0.03f), new Vector3(0.042f, 0.052f, 0.068f), 170, 210 + num, 0.02f, vector, vector4_7);
			smethod_2928(P_0, new Vector3((float)num * 0.066f, 0.062f, 0.03f), 0.75f);
			var (array5, array6) = smethod_2929(new Vector3[3]
			{
				new Vector3((float)num * 0.032f, 0.17f, 0.04f),
				new Vector3((float)num * 0.035f, 0.120000005f, 0.058f),
				new Vector3((float)num * 0.037f, 0.078f, 0.068f)
			}, new float[3] { 0.032f, 0.027f, 0.025f }, 4);
			smethod_2966(P_0, array5, array6, vector4_7, 10);
			smethod_2964(P_0, array5, array6, 170, 220 + num, 0.02f, vector, vector4_7, (float num5) => 1.15f - 0.6f * num5);
			smethod_2928(P_0, new Vector3((float)num * 0.038f, 0.066f, 0.078f), 0.9f);
		}
		int count2 = P_0.Count;
		Vector3 vector4 = new Vector3(0.015f, 0.085f, -0.12f);
		var (array7, array8) = smethod_2929(new Vector3[4]
		{
			vector4,
			new Vector3(0.08f, 0.08f, -0.14f),
			new Vector3(0.13f, 0.085f, -0.08f),
			new Vector3(0.145f, 0.1f, 0f)
		}, new float[4] { 0.028f, 0.034f, 0.034f, 0.024f }, 6);
		smethod_2930(array8, 0.25f);
		smethod_2966(P_0, array7, array8, vector4_7, 10);
		smethod_2964(P_0, array7, array8, 450, 230, 0.026f, Vector3.Zero, vector4_7);
		float num2 = (float)Math.Sin(P_1 * 2.4) * 0.2f;
		smethod_2941(P_0, count2, P_0.Count, smethod_2946(vector4, Vector3.UnitY, num2));
		Vector3 vector5 = new Vector3(0f, 0.255f, 0.03f);
		smethod_2922(P_0, smethod_2920(), vector5, P_1, 8f + 2f * (float)Math.Sin(P_1 * 1.3), 4f * (float)Math.Sin(P_1 * 0.6), -6f + 9f * (float)Math.Sin(P_1 * 0.8));
		smethod_2923(P_0, count);
		double num3 = Math.Clamp(double_0 / 4.3, 0.0, 1.0);
		if (num3 > 0.02)
		{
			double a = P_1 * 9.0;
			float num4 = (float)(Math.Sin(a) * 0.12 * num3);
			float yPosition = (float)(Math.Abs(Math.Sin(a)) * 0.02 * num3);
			Matrix4x4 matrix4x = smethod_2946(Vector3.Zero, Vector3.UnitZ, num4) * Matrix4x4.CreateTranslation(0f, yPosition, 0f);
			smethod_2941(P_0, count, P_0.Count, matrix4x);
		}
	}

	internal static void smethod_2922(List<Struct316> P_0, Class628 P_1, Vector3 P_2, double P_3, float P_4, float P_5, float P_6, float P_7 = 0f)
	{
		int count = P_0.Count;
		Vector3 vector = -Vector3.UnitY;
		Vector3 vector2 = P_2 + new Vector3(0f, 0.085f, 0.02f);
		Vector3 vector3 = new Vector3(0.122f, 0.108f, 0.104f);
		smethod_2951(P_0, vector2, vector3, vector4_7, 16, 24);
		smethod_2951(P_0, vector2 + new Vector3(0f, -0.042f, 0.04f), new Vector3(0.08f, 0.055f, 0.065f), vector4_7, 10, 16);
		smethod_2951(P_0, vector2 + new Vector3(0f, -0.036f, 0.102f), new Vector3(0.014f, 0.01f, 0.007f), vector4_8, 6, 8);
		if (P_7 > 0.02f)
		{
			float num = Math.Clamp(P_7, 0f, 1f);
			smethod_2951(P_0, vector2 + new Vector3(0f, -0.064f - 0.006f * num, 0.097f), new Vector3(0.019f, 0.004f + 0.013f * num, 0.008f), vector4_10, 8, 12);
			smethod_2951(P_0, vector2 + new Vector3(0f, -0.07f - 0.01f * num, 0.098f), new Vector3(0.012f, 0.003f + 0.004f * num, 0.007f), vector4_11, 6, 10);
		}
		smethod_2963(P_0, vector2, vector3, 800, 240, 0.016f, -Vector3.UnitZ * 0.6f + vector * 0.4f, vector4_7, 0.5f);
		if (P_3 >= P_1.@double)
		{
			P_1.double_0 = P_3;
			P_1.@int = ((Random.Shared.Next(2) != 0) ? 1 : (-1));
			P_1.@double = P_3 + 2.5 + Random.Shared.NextDouble() * 4.0;
		}
		double num2 = P_3 - P_1.double_0;
		float num3 = ((num2 >= 0.0 && num2 < 0.3) ? ((float)Math.Sin(num2 / 0.3 * Math.PI) * 0.45f) : 0f);
		for (int i = -1; i <= 1; i += 2)
		{
			int count2 = P_0.Count;
			Vector3 vector4 = vector2 + new Vector3((float)i * 0.06f, 0.045f, -0.005f);
			smethod_2967(P_0, vector4, 0.048f, 0.09f, new Vector3((float)i * 0.026f, 0f, -0.006f), vector4_7, 12);
			smethod_2967(P_0, vector4 + new Vector3(0f, 0.006f, 0.02f), 0.03f, 0.065f, new Vector3((float)i * 0.019f, 0f, -0.016f), vector4_1, 10);
			if (i == P_1.@int && num3 != 0f)
			{
				smethod_2941(P_0, count2, P_0.Count, smethod_2946(vector4, Vector3.UnitZ, (float)(-i) * num3));
			}
		}
		float num4 = vector2.Z + vector3.Z + 0.006f;
		float num5 = vector2.Y + 0.032f;
		float num6 = (float)(-array_0[0].Length) * 0.017f * 0.5f;
		for (int j = 0; j < array_0.Length; j++)
		{
			string text = array_0[j];
			for (int k = 0; k < text.Length; k++)
			{
				char c = text[k];
				if (c != '.')
				{
					Vector3 vector5 = new Vector3(vector2.X + num6 + ((float)k + 0.5f) * 0.017f, num5 - ((float)j + 0.5f) * 0.017f, num4);
					Class591.smethod_2706(P_0, vector5, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.0085f, 0.0085f, 0.006f, (c == 'W') ? vector4_13 : vector4_9);
				}
			}
		}
		for (int l = -1; l <= 1; l += 2)
		{
			Vector3 vector6 = new Vector3(vector2.X + (float)l * (0f - num6 - 0.0085f), num5 - 0.0085f, num4 - 0.008f);
			Vector3 vector7 = new Vector3(vector2.X + (float)l * (vector3.X - 0.005f), num5 - 0.0085f, vector2.Z - 0.02f);
			Vector3 vector8 = Vector3.Normalize(vector7 - vector6);
			Vector3 vector9 = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, vector8));
			Class591.smethod_2706(P_0, (vector6 + vector7) * 0.5f, vector8, Vector3.UnitY, vector9, Vector3.Distance(vector6, vector7) * 0.5f, 0.00595f, 0.003f, vector4_9);
		}
		Matrix4x4 matrix4x = Matrix4x4.CreateTranslation(-P_2) * Matrix4x4.CreateRotationY(P_5 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationX((0f - P_4) * (MathF.PI / 180f)) * Matrix4x4.CreateRotationZ(P_6 * (MathF.PI / 180f)) * Matrix4x4.CreateTranslation(P_2);
		smethod_2941(P_0, count, P_0.Count, matrix4x);
	}

	internal static void smethod_2923(List<Struct316> P_0, int P_1)
	{
		for (int i = P_1; i < P_0.Count; i++)
		{
			Struct316 value = P_0[i];
			if (value.vector4 != vector4_9 && value.vector4 != vector4_13)
			{
				value.@float = 0.72f;
				P_0[i] = value;
			}
		}
	}

	internal static void smethod_2924(Vector3 P_0)
	{
		vector3_4 = P_0;
	}

	internal static void smethod_2925(List<Struct316> P_0, double P_1)
	{
		int count = P_0.Count;
		Vector3 vector = -Vector3.UnitY;
		var (array, array2) = smethod_2929(new Vector3[5]
		{
			new Vector3(0.4f, -0.2f, -0.195f),
			new Vector3(0.4f, -0.14f, -0.19f),
			new Vector3(0.4f, -0.08f, -0.17999999f),
			new Vector3(0.4f, -0.02f, -0.16499999f),
			new Vector3(0.4f, 0.02f, -0.15f)
		}, new float[5] { 0.06f, 0.078f, 0.08f, 0.07f, 0.055f }, 6);
		smethod_2930(array2, 0.12f);
		smethod_2966(P_0, array, array2, vector4_7, 14);
		smethod_2951(P_0, new Vector3(0.4f, -0.19f, -0.195f), new Vector3(0.07f, 0.055f, 0.06f), vector4_7, 10, 16);
		smethod_2964(P_0, array, array2, 900, 401, 0.022f, vector, vector4_7);
		Vector3 vector2 = new Vector3(0.4f, 0.03f, -0.145f);
		smethod_2951(P_0, vector2 + new Vector3(0f, 0.01f, 0f), new Vector3(0.055f, 0.05f, 0.052f), vector4_7, 10, 16);
		float num = (float)Math.Sin(P_1 * 1.7) * 0.06f;
		for (int i = -1; i <= 1; i += 2)
		{
			var (array3, array4) = smethod_2929(new Vector3[3]
			{
				new Vector3(0.4f + (float)i * 0.04f, -0.04f, -0.15f),
				new Vector3(0.4f + (float)i * 0.045f, 0.02f, -0.12f),
				new Vector3(0.4f + (float)i * 0.047f, 0.03f, -0.08f)
			}, new float[3] { 0.03f, 0.026f, 0.024f }, 4);
			smethod_2966(P_0, array3, array4, vector4_7, 10);
			smethod_2964(P_0, array3, array4, 150, 410 + i, 0.018f, vector, vector4_7);
			smethod_2928(P_0, new Vector3(0.4f + (float)i * 0.048f, 0.024f, -0.045f), 0.9f);
			Vector3[] array5 = new Vector3[3]
			{
				new Vector3(0.4f + (float)i * 0.04f, -0.18f, -0.19f),
				new Vector3(0.4f + (float)i * 0.045f, -0.24f, -0.17999999f + num * (float)i),
				new Vector3(0.4f + (float)i * 0.047f, -0.28f, -0.17f + num * (float)i)
			};
			var (array6, array7) = smethod_2929(array5, new float[3] { 0.035f, 0.026f, 0.022f }, 4);
			smethod_2966(P_0, array6, array7, vector4_7, 10);
			smethod_2964(P_0, array6, array7, 120, 420 + i, 0.018f, vector, vector4_7);
			smethod_2928(P_0, array5[^1] + new Vector3(0f, -0.012f, 0.012f), 0.8f);
		}
		int count2 = P_0.Count;
		Vector3 vector3 = new Vector3(0.4f, -0.21f, -0.22999999f);
		var (array8, array9) = smethod_2929(new Vector3[4]
		{
			vector3,
			new Vector3(0.38f, -0.27f, -0.25f),
			new Vector3(0.36f, -0.34f, -0.24f),
			new Vector3(0.37f, -0.4f, -0.22f)
		}, new float[4] { 0.026f, 0.03f, 0.03f, 0.022f }, 6);
		smethod_2930(array9, 0.25f);
		smethod_2966(P_0, array8, array9, vector4_7, 10);
		smethod_2964(P_0, array8, array9, 380, 430, 0.024f, Vector3.Zero, vector4_7);
		smethod_2941(P_0, count2, P_0.Count, smethod_2946(vector3, Vector3.UnitZ, (float)Math.Sin(P_1 * 2.2) * 0.3f));
		smethod_2922(P_0, smethod_2920(), vector2, P_1, 4f + 2f * (float)Math.Sin(P_1 * 1.2), -10f + 6f * (float)Math.Sin(P_1 * 0.5), -4f + 6f * (float)Math.Sin(P_1 * 0.75));
		smethod_2923(P_0, count);
	}

	internal static void smethod_2926(List<Struct316> P_0, double P_1, float P_2, float P_3, bool P_4, float P_5, float P_6 = 0f, float P_7 = 0f, float P_8 = 0f, float P_9 = -1f, Class628? ear = null)
	{
		int count = P_0.Count;
		Vector3 vector = -Vector3.UnitY;
		Vector3 vector2;
		if (P_4)
		{
			Class629 @class = new Class629(new Vector3[5]
			{
				new Vector3(0f, 0.05f, -0.052f),
				new Vector3(0f, 0.084f, -0.04f),
				new Vector3(0f, 0.137f, -0.005f),
				new Vector3(0f, 0.18f, 0.025f),
				new Vector3(0f, 0.22f, 0.04f)
			}, new float[5] { 0.062f, 0.074f, 0.072f, 0.062f, 0.05f }, 6, 16, 0.15f, 0.12f);
			Class630 class2 = new Class630(@class);
			vector2 = new Vector3(0f, 0.215f, 0.045f);
			Class629[] array = new Class629[2];
			Class629[] array2 = new Class629[2];
			for (int i = 0; i < 2; i++)
			{
				int num = i * 2 - 1;
				class2.method_1631(array[i] = new Class629(new Vector3[4]
				{
					new Vector3((float)num * 0.034f, 0.165f, 0.035f),
					new Vector3((float)num * 0.035f, 0.115f, 0.058f),
					new Vector3((float)num * 0.034f, 0.06f, 0.072f),
					new Vector3((float)num * 0.033f, 0.022f, 0.076f)
				}, new float[4] { 0.034f, 0.031f, 0.024f, 0.022f }, 5, 12, 0.2f, 0.1f));
				class2.method_1631(array2[i] = new Class629(new Vector3[4]
				{
					new Vector3((float)num * 0.045f, 0.06f, -0.055f),
					new Vector3((float)num * 0.066f, 0.066f, -0.015f),
					new Vector3((float)num * 0.071f, 0.045f, 0.022f),
					new Vector3((float)num * 0.066f, 0.021f, 0.048f)
				}, new float[4] { 0.042f, 0.047f, 0.035f, 0.02f }, 5, 12, 0.25f, 0.1f));
			}
			Vector3 vector3 = new Vector3(0f, 0.046f, -0.07f);
			Matrix4x4 matrix = smethod_2946(vector3, Vector3.UnitY, (float)Math.Sin(P_1 * 1.6) * 0.12f);
			Vector3[] array3 = new Vector3[5]
			{
				vector3,
				new Vector3(0.05f, 0.03f, -0.145f),
				new Vector3(0.12f, 0.029f, -0.125f),
				new Vector3(0.15f, 0.027f, -0.05f),
				new Vector3(0.135f, 0.025f, 0.015f)
			};
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j] = Vector3.Transform(array3[j], matrix);
			}
			Class629 class3 = new Class629(array3, new float[5] { 0.028f, 0.028f, 0.027f, 0.025f, 0.02f }, 6, 12, 0f, 0.2f);
			class2.method_1631(class3);
			class2.method_1634(P_0, vector4_7);
			smethod_2951(P_0, new Vector3(0f, 0.042f, -0.045f), new Vector3(0.066f, 0.04f, 0.055f), vector4_7, 8, 16);
			class2.method_1636(P_0, @class, 900, 401, 0.022f, vector, vector4_7);
			for (int k = 0; k < 2; k++)
			{
				int num2 = k * 2 - 1;
				class2.method_1636(P_0, array[k], 150, 410 + num2, 0.018f, vector, vector4_7, (float num16) => 1.1f - 0.5f * num16);
				class2.method_1636(P_0, array2[k], 170, 420 + num2, 0.018f, vector, vector4_7, (float num16) => 1.1f - 0.6f * num16);
				smethod_2928(P_0, new Vector3((float)num2 * 0.033f, 0.019f, 0.086f), 0.85f);
				smethod_2928(P_0, new Vector3((float)num2 * 0.065f, 0.018f, 0.062f), 0.82f);
			}
			class2.method_1636(P_0, class3, 380, 430, 0.024f, Vector3.Zero, vector4_7);
		}
		else
		{
			P_6 = Math.Clamp(P_6, 0f, 1f) * P_3;
			Struct282 @struct = default(Struct282);
			@struct.@float = (MathF.Abs(MathF.Sin(P_2)) * 0.008f * (1f - P_6) + (0.5f + 0.5f * MathF.Sin(P_2)) * 0.026f * P_6) * P_3 - 0.012f * P_6;
			var (num3, num4) = smethod_2927(P_9);
			@struct.@float -= 0.05f * num3;
			@struct.float_1 = MathF.Max(P_6, 0.8f * num4);
			@struct.float_0 = 1f + 0.1f * MathF.Sin(P_2 + MathF.PI / 2f) * P_6;
			@struct.matrix4x4 = smethod_2946(new Vector3(0f, 0.2f, 0f), Vector3.UnitX, MathF.Sin(P_2) * 0.12f * P_6);
			Class629 class4 = new Class629(new Vector3[5]
			{
				smethod_2984(0f, 0.2f, -0.165f, ref @struct),
				smethod_2984(0f, 0.208f, -0.1f, ref @struct),
				smethod_2984(0f, 0.213f, -0.02f, ref @struct),
				smethod_2984(0f, 0.208f, 0.065f, ref @struct),
				smethod_2984(0f, 0.232f - 0.01f * P_6, 0.13f, ref @struct)
			}, new float[5] { 0.052f, 0.066f, 0.066f, 0.071f, 0.054f }, 6, 16, 0.16f, 0.12f);
			Class630 class5 = new Class630(class4);
			vector2 = smethod_2984(0f, 0.255f - 0.025f * P_6, 0.14f + 0.01f * P_6, ref @struct);
			Class629[] array4 = new Class629[4];
			(Vector3, float)[] array5 = new(Vector3, float)[4];
			for (int num5 = 0; num5 < 4; num5++)
			{
				int num6 = ((num5 % 2 != 0) ? 1 : (-1));
				bool flag = num5 < 2;
				float num7 = ((flag == num6 < 0) ? 0f : MathF.PI);
				float num8 = (flag ? 0f : MathF.PI) + ((num6 > 0) ? 0.35f : 0f);
				float x = P_2 + num7 + (num8 - num7) * P_6;
				float num9 = MathF.Sin(x);
				float num10 = MathF.Max(0f, MathF.Cos(x)) * P_3 * (1f - num4);
				float num11 = num9 * (0.062f + 0.04f * P_6) * P_3 * (1f - num4) + (flag ? 0.075f : (-0.085f)) * num4;
				float num12 = num10 * (flag ? (0.035f + 0.025f * P_6) : (0.026f + 0.01f * P_6)) + (flag ? 0.055f : 0.02f) * num4;
				Vector3 vector4 = smethod_2984((float)num6 * (flag ? 0.04f : 0.043f), flag ? 0.205f : 0.2f, flag ? 0.092f : (-0.115f), ref @struct);
				Vector3 vector5 = new Vector3((float)num6 * (flag ? 0.04f : 0.045f), 0.024f + num12, (flag ? 0.086f : (-0.115f)) * @struct.float_0 + num11);
				float item = num10 * (0.45f - 0.45f * num9) + (flag ? 0.2f : 0.9f) * num4;
				Vector3[] array6;
				float[] array7;
				if (flag)
				{
					Vector3 vector6 = new Vector3(0f, 0.034f, -0.004f - 0.02f * num10);
					Vector3 vector7 = vector5 + vector6;
					Vector3 vector8 = smethod_2969(vector4, ref vector7, 0.082f, 0.078f, -Vector3.UnitZ);
					vector5 = vector7 - vector6;
					array6 = new Vector3[5]
					{
						vector4 + new Vector3(0f, 0.012f, 0.004f),
						Vector3.Lerp(vector4, vector8, 0.55f),
						vector8,
						vector7,
						vector5
					};
					array7 = new float[5] { 0.042f, 0.041f, 0.031f, 0.0235f, 0.0215f };
				}
				else
				{
					Vector3 vector9 = new Vector3(0f, 0.054f - 0.008f * num10, -0.026f - 0.012f * num10);
					Vector3 vector10 = vector5 + vector9;
					Vector3 vector11 = smethod_2969(vector4, ref vector10, 0.08f, 0.078f, Vector3.UnitZ);
					vector5 = vector10 - vector9;
					array6 = new Vector3[5]
					{
						vector4 + new Vector3(0f, 0.012f, -0.008f),
						Vector3.Lerp(vector4, vector11, 0.55f),
						vector11,
						vector10,
						vector5
					};
					array7 = new float[5] { 0.05f, 0.052f, 0.039f, 0.0235f, 0.0215f };
				}
				array5[num5] = (vector5, item);
				class5.method_1631(array4[num5] = new Class629(array6, array7, 5, 12, 0.2f, 0.1f));
			}
			@struct.vector3 = smethod_2984(0f, 0.215f, -0.15f, ref @struct);
			Vector3[] array8 = new Vector3[5]
			{
				@struct.vector3,
				smethod_2985(new Vector3(0f, 0.055f, -0.07f), new Vector3(0f, 0.015f, -0.09f), ref @struct),
				smethod_2985(new Vector3(0f, 0.13f, -0.095f), new Vector3(0f, 0.035f, -0.17f), ref @struct),
				smethod_2985(new Vector3(0f, 0.2f, -0.085f), new Vector3(0f, 0.07f, -0.235f), ref @struct),
				smethod_2985(new Vector3(0f, 0.25f, -0.045f), new Vector3(0f, 0.115f, -0.275f), ref @struct)
			};
			for (int num13 = 1; num13 < array8.Length; num13++)
			{
				float num14 = (float)Math.Sin(P_1 * 2.4 + (double)P_2 * 0.5 - (double)num13 * 0.45) * 0.25f * (1f - 0.6f * P_6) * (0.55f + 0.15f * (float)num13);
				array8[num13] = Vector3.Transform(array8[num13], smethod_2946(@struct.vector3, Vector3.UnitZ, num14));
			}
			Class629 class6 = new Class629(array8, new float[5] { 0.027f, 0.026f, 0.027f, 0.026f, 0.02f }, 6, 12, 0f, 0.2f);
			class5.method_1631(class6);
			class5.method_1634(P_0, vector4_7);
			class5.method_1636(P_0, class4, 900, 401, 0.022f, vector, vector4_7);
			for (int num15 = 0; num15 < 4; num15++)
			{
				class5.method_1636(P_0, array4[num15], 230, 440 + num15, 0.02f, vector, vector4_7, (float num16) => 1.2f - 0.7f * num16);
				int count2 = P_0.Count;
				smethod_2928(P_0, array5[num15].Item1 + new Vector3(0f, -0.005f, 0.011f), 0.82f, 300 + num15);
				if (MathF.Abs(array5[num15].Item2) > 0.01f)
				{
					smethod_2941(P_0, count2, P_0.Count, smethod_2946(array5[num15].Item1, Vector3.UnitX, array5[num15].Item2));
				}
			}
			class5.method_1636(P_0, class6, 340, 430, 0.024f, Vector3.Zero, vector4_7);
		}
		Vector3 vector12 = vector2 + new Vector3(0f, -0.005f, -0.005f);
		Vector3 vector13 = new Vector3(0.088f, 0.058f, 0.082f);
		smethod_2951(P_0, vector12, vector13, vector4_7, 12, 20);
		smethod_2963(P_0, vector12, vector13, 500, 205, 0.03f, vector, vector4_7);
		smethod_2922(P_0, ear ?? smethod_2920(), vector2, P_1, (P_4 ? 4f : (-2f - 10f * P_6)) + P_7 + 2f * (float)Math.Sin(P_1 * 1.2), P_5 + 4f * (float)Math.Sin(P_1 * 0.5), 5f * (float)Math.Sin(P_1 * 0.75), P_8);
		smethod_2923(P_0, count);
	}

	internal static (float Crouch, float Air) smethod_2927(float P_0)
	{
		if (P_0 < 0f)
		{
			return (Crouch: 0f, Air: 0f);
		}
		float item = ((P_0 < 0.25f) ? MathF.Sin(P_0 / 0.25f * MathF.PI) : ((P_0 > 0.8f) ? (MathF.Sin((P_0 - 0.8f) / 0.2f * MathF.PI) * 0.6f) : 0f));
		float item2 = smethod_2986(0.15f, 0.3f, P_0) * (1f - smethod_2986(0.72f, 0.88f, P_0));
		return (Crouch: item, Air: item2);
	}

	internal static void smethod_2928(List<Struct316> P_0, Vector3 P_1, float P_2, int? P_3 = null)
	{
		Vector3 vector = new Vector3(0.033f, 0.021f, 0.04f) * P_2;
		smethod_2951(P_0, P_1, vector, vector4_7, 10, 14);
		for (int i = -1; i <= 1; i++)
		{
			smethod_2951(P_0, P_1 + new Vector3((float)i * 0.015f, 0.001f, 0.02f) * P_2, new Vector3(0.013f, 0.016f, 0.02f) * P_2, vector4_7, 6, 10);
		}
		smethod_2963(P_0, P_1, vector, 50, P_3 ?? (300 + (int)(P_1.X * 1000f)), 0.012f * P_2, Vector3.UnitZ, vector4_7);
	}

	internal static (Vector3[] Spine, float[] Radius) smethod_2929(Vector3[] P_0, float[] P_1, int P_2)
	{
		int num = P_0.Length - 1;
		Vector3[] array = new Vector3[num * P_2 + 1];
		float[] array2 = new float[num * P_2 + 1];
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = P_0[Math.Max(i - 1, 0)];
			Vector3 vector2 = P_0[i];
			Vector3 vector3 = P_0[i + 1];
			Vector3 vector4 = P_0[Math.Min(i + 2, num)];
			for (int j = 0; j < P_2; j++)
			{
				float num2 = (float)j / (float)P_2;
				float num3 = num2 * num2;
				float num4 = num3 * num2;
				array[i * P_2 + j] = 0.5f * (2f * vector2 + (-vector + vector3) * num2 + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * num3 + (-vector + 3f * vector2 - 3f * vector3 + vector4) * num4);
				float num5 = num2 * num2 * (3f - 2f * num2);
				array2[i * P_2 + j] = P_1[i] + (P_1[i + 1] - P_1[i]) * num5;
			}
		}
		array[^1] = P_0[^1];
		array2[^1] = P_1[^1];
		return (Spine: array, Radius: array2);
	}

	internal static void smethod_2930(float[] P_0, float P_1)
	{
		int num = P_0.Length;
		for (int i = 0; i < num; i++)
		{
			float num2 = (float)i / (float)(num - 1);
			float num3 = 1f - P_1;
			if (num2 > num3)
			{
				P_0[i] *= MathF.Sqrt(MathF.Max(0f, 1f - MathF.Pow((num2 - num3) / P_1, 2f)));
			}
		}
	}

	internal static void smethod_2931(List<Struct316> P_0, double P_1)
	{
		Matrix4x4 matrix4x = Matrix4x4.CreateFromYawPitchRoll(0f, (float)(-0.1 + 0.045 * Math.Sin(P_1 * 1.3)), (float)(0.05 * Math.Sin(P_1 * 0.9 + 1.0))) * Matrix4x4.CreateTranslation(0f, 0.3f + 0.035f * (float)Math.Sin(P_1 * 2.0), 0f);
		Vector3 vector3 = vector3_4;
		smethod_2932(P_0, matrix4x, 56, 14, 0.034f, 0.021f, delegate(Vector3 vector6, Vector3 vector8, float num7)
		{
			Vector3 vector5 = smethod_2945(vector3 - vector6, Vector3.UnitY);
			Vector3 vector7 = vector8 * (2f * Vector3.Dot(vector8, vector5)) - vector5;
			float amount = Math.Clamp(vector7.Y * 0.9f + 0.45f, 0f, 1f);
			float num5 = MathF.Exp(-30f * (vector7.Y - 0.3f) * (vector7.Y - 0.3f));
			float num6 = (float)Math.Cos((double)num7 - P_1 * 1.5);
			float num8 = ((num6 > 0f) ? MathF.Pow(num6, 24f) : 0f);
			return new Vector4(Vector3.Lerp(Vector3.Lerp(MathHelper.vector3, vector3_0, amount), vector3_1, Math.Min(1f, 0.75f * num5 + 0.9f * num8)), 1f);
		});
		float num = 0.55f + 0.08f * (float)Math.Sin(P_1 * 2.0);
		smethod_2932(P_0, matrix4x, 40, 18, 0.095f, 0.095f, delegate(Vector3 vector6, Vector3 vector5, float num6)
		{
			float num5 = MathF.Max(0f, Vector3.Dot(vector5, smethod_2945(vector3 - vector6, Vector3.UnitY)));
			return new Vector4(vector3_2, num5 * num5);
		}, num);
		for (int num2 = 0; num2 < 6; num2++)
		{
			double num3 = P_1 * 0.75 + (double)num2 * 0.37;
			float num4 = (float)(num3 - Math.Floor(num3));
			float x = (float)(Math.Floor(num3) * 2.4 + (double)num2 * Math.PI / 3.0 + P_1 * 0.15);
			Vector3 vector4 = Vector3.Transform(new Vector3(MathF.Cos(x), 0f, MathF.Sin(x)) * 0.28539997f + Vector3.UnitY * 0.021f, matrix4x);
			smethod_2933(P_0, vector4, 0.055f * MathF.Pow(MathF.Sin(MathF.PI * num4), 2f), new Vector4(vector3_1, 0.95f));
		}
	}

	internal static void smethod_2932(List<Struct316> P_0, Matrix4x4 P_1, int P_2, int P_3, float P_4, float P_5, Func<Vector3, Vector3, float, Vector4> P_6, float P_7 = 0f)
	{
		Struct283 @struct = default(Struct283);
		@struct.@float = P_7;
		@struct.list_1 = P_0;
		@struct.array_0 = new Vector3[P_2 + 1, P_3 + 1];
		@struct.array_1 = new Vector3[P_2 + 1, P_3 + 1];
		@struct.array = new Vector4[P_2 + 1, P_3 + 1];
		for (int i = 0; i <= P_2; i++)
		{
			float num = MathF.PI * 2f * (float)(i % P_2) / (float)P_2;
			Vector3 vector = new Vector3(MathF.Cos(num), 0f, MathF.Sin(num));
			for (int j = 0; j <= P_3; j++)
			{
				float x = MathF.PI * 2f * (float)(j % P_3) / (float)P_3;
				float num2 = MathF.Cos(x);
				float num3 = MathF.Sin(x);
				@struct.array_0[i, j] = Vector3.Transform(vector * (0.265f + P_4 * num2) + Vector3.UnitY * (P_5 * num3), P_1);
				@struct.array_1[i, j] = Vector3.Normalize(Vector3.TransformNormal(vector * (num2 / P_4) + Vector3.UnitY * (num3 / P_5), P_1));
				@struct.array[i, j] = P_6(@struct.array_0[i, j], @struct.array_1[i, j], num);
			}
		}
		Struct284 struct2 = default(Struct284);
		for (int k = 0; k < P_2; k++)
		{
			float x2 = MathF.PI * 2f * ((float)k + 0.5f) / (float)P_2;
			struct2.vector3 = Vector3.Transform(new Vector3(MathF.Cos(x2), 0f, MathF.Sin(x2)) * 0.265f, P_1);
			for (int l = 0; l < P_3; l++)
			{
				smethod_2987(k, l, k + 1, l, k + 1, l + 1, ref @struct, ref struct2);
				smethod_2987(k, l, k + 1, l + 1, k, l + 1, ref @struct, ref struct2);
			}
		}
	}

	internal static void smethod_2933(List<Struct316> P_0, Vector3 P_1, float P_2, Vector4 P_3)
	{
		Struct285 @struct = default(Struct285);
		@struct.@float = P_2;
		@struct.vector3 = P_1;
		@struct.list_1 = P_0;
		@struct.vector4 = P_3;
		if (!(@struct.@float < 0.002f))
		{
			@struct.float_0 = @struct.@float * 0.16f;
			smethod_2989(Vector3.UnitX, Vector3.UnitZ, ref @struct);
			smethod_2989(Vector3.UnitZ, Vector3.UnitX, ref @struct);
		}
	}

	public static void smethod_2934(Enum27 P_0, double P_1, double P_2, in Struct315 f, List<Struct294> P_4, List<Struct295> P_5)
	{
		P_4.Clear();
		P_5.Clear();
		if (f.@int == 0 && P_0 != Enum27.enum27_2)
		{
			return;
		}
		double totalSeconds = stopwatch.Elapsed.TotalSeconds;
		Vector3 vector = new Vector3((float)f.double_3, (float)(f.double_4 + P_2), (float)f.double_5);
		smethod_2938(vector, totalSeconds);
		RenderHelper.Struct318? @struct = smethod_2936(in f, P_2, (float)P_1);
		RenderHelper.Struct318 place = @struct ?? new RenderHelper.Struct318(vector, f.@float, (float)P_1);
		vector3_4 = place.method_1789(new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2));
		List<Struct316> list = list_1;
		list.Clear();
		long num = Class919.smethod_4231();
		bool num2 = smethod_2947(P_0, list, totalSeconds, (float)P_2, (float)P_1);
		if (Class919.smethod_4232())
		{
			Class919.smethod_4234(StringDecryptor.Decode_1506() + P_0, num);
		}
		if (num2)
		{
			Class578.smethod_2659(list, 0, StringDecryptor.Decode_1507() + Class637.smethod_3009(P_0));
			bool flag = ((P_0 == Enum27.enum27_5 || P_0 == Enum27.enum27_7) ? true : false);
			bool flag2 = default!;
			if (P_0 != Enum27.enum27_2 && P_0 != Enum27.enum27_6 && !flag2)
			{
				smethod_2940(list, totalSeconds);
			}
			smethod_2949(P_0, list);
			if (@struct.HasValue)
			{
				smethod_2935(list, (float)P_2, (float)P_1, 0.01f);
			}
			long num3 = Class919.smethod_4231();
			RenderHelper.smethod_3278(list, in place, in f, P_4);
			Class919.smethod_4234(StringDecryptor.Decode_1508(), num3);
		}
	}

	internal static void smethod_2935(List<Struct316> P_0, float P_1, float P_2, float P_3)
	{
		if (!(P_2 <= 0.0001f))
		{
			int count = P_0.Count;
			Vector3 vector = new Vector3(0f, 1.640625f - P_1, 0f) / P_2;
			float num = (15f / 64f - P_3) / P_2;
			Class591.smethod_2706(P_0, vector, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, num, num, num, default(Vector4));
			for (int i = count; i < P_0.Count; i++)
			{
				Struct316 value = P_0[i];
				value.bool_0 = true;
				value.bool_1 = false;
				P_0[i] = value;
			}
		}
	}

	internal static RenderHelper.Struct318? smethod_2936(in Struct315 f, double P_1, float P_2)
	{
		if (f.@int == 0)
		{
			return null;
		}
		if (!StringHelper.smethod_3175(f.float_0, out var _, out var num2))
		{
			return null;
		}
		if (!StringHelper.smethod_3149(out var vector, out var matrix4x))
		{
			return null;
		}
		Vector3 vector2 = new Vector3((float)f.double_3, (float)f.double_4 + StringHelper.smethod_3157(), (float)f.double_5);
		if (!double.IsNaN(f.@double))
		{
			vector2.Y = (float)f.@double;
		}
		else
		{
			vector2.Y += 0.05859375f * StringHelper.smethod_3153() * (1f - StringHelper.smethod_3156());
		}
		float num3 = (float)(Math.Atan2(matrix4x.M31, matrix4x.M33) * (180.0 / Math.PI));
		float num4 = ((Class703.sproperty_9.HeadOn && float.IsFinite(f.float_2)) ? f.float_2 : ((StringHelper.smethod_3156() > 0.05f || RenderHelper.smethod_3259(num3)) ? RenderHelper.smethod_3258(in f, num2) : AimCalculator.smethod_4269(f.@float - num3)));
		Vector3 vector3 = vector + Vector3.TransformNormal(new Vector3(0f, (float)P_1 - 1.40625f, 0f), matrix4x);
		Class678.float_2 = num4;
		Class678.vector3_0 = vector2;
		return new RenderHelper.Struct318(vector2, num4, P_2, vector3, matrix4x);
	}

	internal static double? smethod_2937(in Struct315 f, double P_1)
	{
		if (f.@int == 0)
		{
			return null;
		}
		if (!StringHelper.smethod_3175(f.float_0, out var _, out var _))
		{
			return null;
		}
		if (!StringHelper.smethod_3149(out var vector, out var _))
		{
			return null;
		}
		double num3 = ((!double.IsNaN(f.@double)) ? f.@double : (f.double_4 + (double)StringHelper.smethod_3157() + (double)(0.05859375f * StringHelper.smethod_3153() * (1f - StringHelper.smethod_3156())))) + (double)vector.Y + (P_1 - 1.40625);
		if (!double.IsFinite(num3))
		{
			return null;
		}
		return num3;
	}

	internal static void smethod_2938(Vector3 P_0, double P_1)
	{
		if (@double < 0.0 || P_1 - @double > 0.5)
		{
			@double = P_1;
			vector3_3 = P_0;
			return;
		}
		double num = P_1 - @double;
		if (num < 0.004)
		{
			return;
		}
		Vector3 vector = (P_0 - vector3_3) / (float)num;
		@double = P_1;
		vector3_3 = P_0;
		double num2 = Math.Sqrt(vector.X * vector.X + vector.Z * vector.Z);
		if (num2 > 30.0)
		{
			num2 = 0.0;
		}
		double_0 += (num2 - double_0) * Math.Min(1.0, num * 8.0);
		double num3 = vector.Y;
		if (!(Math.Abs(num3) > 60.0))
		{
			double_1 += (Math.Clamp((0.0 - num3 - 2.0) / 14.0, 0.0, 1.0) - double_1) * Math.Min(1.0, num * 6.0);
			if (num3 > 3.0 && !@bool)
			{
				@bool = true;
				double_2 = P_1;
			}
			else if (num3 < 0.5)
			{
				@bool = false;
			}
			if (num3 < -3.0)
			{
				bool_0 = true;
			}
			else if (bool_0 && num3 > -0.5)
			{
				bool_0 = false;
				double_3 = P_1;
			}
		}
	}

	internal static double smethod_2939(double P_0, double P_1, double P_2)
	{
		double num = (P_0 - P_1) / P_2;
		if (!(num >= 0.0) || !(num <= 1.0))
		{
			return 0.0;
		}
		return Math.Sin(Math.PI * num);
	}

	internal static void smethod_2940(List<Struct316> P_0, double P_1)
	{
		double num = smethod_2939(P_1, double_2, 0.28);
		double num2 = smethod_2939(P_1, double_3, 0.28);
		if (!(num <= 0.0) || !(num2 <= 0.0))
		{
			float yScale = (float)(1.0 + 0.25 * num - 0.35 * num2);
			float num3 = (float)(1.0 - 0.1 * num + 0.22 * num2);
			smethod_2941(P_0, 0, P_0.Count, Matrix4x4.CreateScale(num3, yScale, num3));
		}
	}

	internal static void smethod_2941(List<Struct316> P_0, int P_1, int P_2, Matrix4x4 P_3)
	{
		Matrix4x4 matrix4x4_0 = smethod_2943(P_3);
		int num = P_2 - P_1;
		if (num < 3000)
		{
			Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
			for (int i = P_1; i < P_2; i++)
			{
				smethod_2944(ref span[i], in P_3, in matrix4x4_0);
			}
			return;
		}
		int num2 = RenderHelper.smethod_3279();
		int int_1 = (num + num2 - 1) / num2;
		RenderHelper.smethod_3280(num2, delegate(int num4)
		{
			Span<Struct316> span2 = CollectionsMarshal.AsSpan(P_0);
			int num3 = Math.Min(P_2, P_1 + (num4 + 1) * int_1);
			for (int j = P_1 + num4 * int_1; j < num3; j++)
			{
				smethod_2944(ref span2[j], in P_3, in matrix4x4_0);
			}
		});
	}

	internal static void smethod_2942(List<Struct316> P_0, List<Struct316> P_1, Matrix4x4 P_2)
	{
		int int_1 = P_0.Count;
		int @int = P_1.Count;
		if (@int == 0)
		{
			return;
		}
		Matrix4x4 matrix4x4_0 = smethod_2943(P_2);
		CollectionsMarshal.SetCount(P_0, int_1 + @int);
		int num = ((@int < 3000) ? 1 : RenderHelper.smethod_3279());
		int int_2 = (@int + num - 1) / num;
		RenderHelper.smethod_3280(num, delegate(int num3)
		{
			Span<Struct316> span = CollectionsMarshal.AsSpan(P_1);
			Span<Struct316> span2 = CollectionsMarshal.AsSpan(P_0);
			int num2 = Math.Min(@int, (num3 + 1) * int_2);
			for (int i = num3 * int_2; i < num2; i++)
			{
				ref Struct316 reference = ref span2[int_1 + i];
				reference = span[i];
				smethod_2944(ref reference, in P_2, in matrix4x4_0);
			}
		});
	}

	internal static Matrix4x4 smethod_2943(Matrix4x4 P_0)
	{
		if (!Matrix4x4.Invert(P_0, out var result))
		{
			return P_0;
		}
		return Matrix4x4.Transpose(result);
	}

	internal static void smethod_2944(ref Struct316 P_0, in Matrix4x4 m, in Matrix4x4 nm)
	{
		P_0.vector3 = Vector3.Transform(P_0.vector3, m);
		P_0.vector3_0 = Vector3.Transform(P_0.vector3_0, m);
		P_0.vector3_1 = Vector3.Transform(P_0.vector3_1, m);
		P_0.vector3_2 = Vector3.Transform(P_0.vector3_2, m);
		if (P_0.vector3_3 != Vector3.Zero)
		{
			Vector3 value = Vector3.TransformNormal(P_0.vector3_3, nm);
			if (value.LengthSquared() > 1E-12f)
			{
				P_0.vector3_3 = Vector3.Normalize(value);
			}
		}
		if (P_0.vector3_4 != Vector3.Zero)
		{
			P_0.vector3_4 = smethod_2945(Vector3.TransformNormal(P_0.vector3_4, nm), P_0.vector3_4);
			P_0.vector3_5 = smethod_2945(Vector3.TransformNormal(P_0.vector3_5, nm), P_0.vector3_5);
			P_0.vector3_6 = smethod_2945(Vector3.TransformNormal(P_0.vector3_6, nm), P_0.vector3_6);
		}
	}

	internal static Vector3 smethod_2945(Vector3 P_0, Vector3 P_1)
	{
		if (!(P_0.LengthSquared() > 1E-12f))
		{
			return P_1;
		}
		return Vector3.Normalize(P_0);
	}

	internal static Matrix4x4 smethod_2946(Vector3 P_0, Vector3 P_1, float P_2)
	{
		return Matrix4x4.CreateTranslation(-P_0) * Matrix4x4.CreateFromAxisAngle(Vector3.Normalize(P_1), P_2) * Matrix4x4.CreateTranslation(P_0);
	}

	internal static bool smethod_2947(Enum27 P_0, List<Struct316> P_1, double P_2, float P_3, float P_4)
	{
		switch (P_0)
		{
		case Enum27.enum27_0:
			smethod_2919(P_1, P_2);
			return true;
		case Enum27.enum27_1:
			smethod_2970(P_1, P_2);
			return true;
		case Enum27.enum27_2:
			smethod_2931(P_1, P_2);
			return true;
		case Enum27.enum27_3:
			smethod_2917(P_1, P_2);
			return true;
		case Enum27.enum27_4:
			smethod_2921(P_1, P_2);
			return true;
		case Enum27.enum27_6:
			smethod_2971(P_1, P_2);
			return true;
		case Enum27.enum27_7:
			smethod_2972(P_1, P_2, P_3, P_4);
			return true;
		case Enum27.enum27_5:
			Class626.smethod_2913(P_1, P_2, Class626.smethod_2912(P_0), P_3, P_4);
			return true;
		default:
			return false;
		}
	}

	internal static bool smethod_2948(Enum27 P_0, List<Struct316> P_1, double P_2, float P_3 = 1.7f, float P_4 = 1f)
	{
		int count = P_1.Count;
		if (!smethod_2947(P_0, P_1, P_2, P_3, P_4))
		{
			return false;
		}
		smethod_2949(P_0, P_1, count);
		return true;
	}

	internal static void smethod_2949(Enum27 P_0, List<Struct316> P_1, int P_2 = 0)
	{
		bool flag = ((P_0 == Enum27.enum27_5 || P_0 == Enum27.enum27_7) ? true : false);
		if (!flag && P_1.Count > P_2)
		{
			smethod_2941(P_1, P_2, P_1.Count, Matrix4x4.CreateTranslation(0f, 0.1f, 0f));
		}
	}

	internal static void smethod_2950(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector4 P_5, bool P_6 = true, Vector3 P_7 = default(Vector3))
	{
		P_0.Add(new Struct316
		{
			vector3 = P_1,
			vector3_0 = P_2,
			vector3_1 = P_3,
			vector3_2 = P_4,
			vector3_3 = P_7,
			vector4 = P_5,
			bool_1 = P_6
		});
	}

	internal static void smethod_2951(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector4 P_3, int P_4, int P_5)
	{
		Struct286 @struct = default(Struct286);
		@struct.@int = P_4;
		@struct.int_0 = P_5;
		@struct.vector3 = P_1;
		@struct.vector3_0 = P_2;
		@struct.list_1 = P_0;
		@struct.vector4 = P_3;
		@struct.vector3_1 = new Vector3(1f / (@struct.vector3_0.X * @struct.vector3_0.X), 1f / (@struct.vector3_0.Y * @struct.vector3_0.Y), 1f / (@struct.vector3_0.Z * @struct.vector3_0.Z));
		for (int i = 0; i < @struct.@int; i++)
		{
			for (int j = 0; j < @struct.int_0; j++)
			{
				Vector3 vector = smethod_2990(i, j, ref @struct);
				Vector3 vector2 = smethod_2990(i, j + 1, ref @struct);
				Vector3 vector3 = smethod_2990(i + 1, j, ref @struct);
				Vector3 vector4 = smethod_2990(i + 1, j + 1, ref @struct);
				if (i > 0)
				{
					smethod_2991(vector, vector2, vector4, ref @struct);
				}
				if (i < @struct.@int - 1)
				{
					smethod_2991(vector, vector4, vector3, ref @struct);
				}
				else
				{
					smethod_2991(vector, vector2, vector3, ref @struct);
				}
			}
		}
	}

	internal static void smethod_2952(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, float P_3, Vector4 P_4, int P_5, int P_6, Func<Vector3, Vector3>? shape = null)
	{
		Struct287 @struct = default(Struct287);
		@struct.list_1 = P_0;
		@struct.vector3 = P_1;
		@struct.vector4 = P_4;
		@struct.array_0 = new Vector3[P_5 + 1, P_6];
		@struct.array = new Vector3[P_5 + 1, P_6];
		for (int i = 0; i <= P_5; i++)
		{
			for (int j = 0; j < P_6; j++)
			{
				double num = Math.PI * (double)i / (double)P_5;
				double num2 = Math.PI * 2.0 * ((double)j + 0.5) / (double)P_6;
				smethod_2953(new Vector3((float)(Math.Sin(num) * Math.Cos(num2)), (float)Math.Cos(num), (float)(Math.Sin(num) * Math.Sin(num2))), @struct.vector3, P_2, P_3, out @struct.array_0[i, j], out @struct.array[i, j]);
				if (shape != null)
				{
					@struct.array_0[i, j] = shape(@struct.array_0[i, j]);
				}
			}
		}
		for (int k = 0; k < P_5; k++)
		{
			for (int l = 0; l < P_6; l++)
			{
				int num3 = (l + 1) % P_6;
				if (k > 0)
				{
					smethod_2992(k, l, k, num3, k + 1, num3, ref @struct);
				}
				if (k < P_5 - 1)
				{
					smethod_2992(k, l, k + 1, num3, k + 1, l, ref @struct);
				}
				else
				{
					smethod_2992(k, l, k, num3, k + 1, l, ref @struct);
				}
			}
		}
	}

	internal static void smethod_2953(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, out Vector3 P_4, out Vector3 P_5)
	{
		Vector3 vector = Vector3.Abs(P_0);
		float num = MathF.Pow(MathF.Pow(vector.X, P_3) + MathF.Pow(vector.Y, P_3) + MathF.Pow(vector.Z, P_3), -1f / P_3);
		Vector3 vector2 = P_0 * num;
		P_4 = P_1 + vector2 * P_2;
		P_5 = smethod_2945(new Vector3(smethod_2993(vector2.X, P_3 - 1f) / P_2.X, smethod_2993(vector2.Y, P_3 - 1f) / P_2.Y, smethod_2993(vector2.Z, P_3 - 1f) / P_2.Z), P_0);
	}

	internal static void smethod_2954(List<Struct316> t, Vector3 P_1, Vector3 P_2, float P_3, int P_4, int P_5, float P_6, Vector3 P_7, float P_8, Vector4 P_9, Vector4 P_10, Func<Vector3, Vector3>? P_11 = null, Func<Vector3, bool>? P_12 = null)
	{
		P_4 = (int)((float)P_4 * smethod_2958() / 0.6f);
		Dictionary<(int, int, Vector3), Struct273[]> dictionary = dictionary_2 ?? (dictionary_2 = new Dictionary<(int, int, Vector3), Struct273[]>());
		if (dictionary.TryGetValue((P_5, P_4, P_1), out var value))
		{
			Span<Struct273> span = value.AsSpan();
			for (int i = 0; i < span.Length; i++)
			{
				ref Struct273 reference = ref span[i];
				smethod_2960(t, reference.method_1617(), reference.method_1619(), reference.method_1621(), reference.method_1623(), reference.method_1625());
			}
			return;
		}
		List<Struct273> list = new List<Struct273>(P_4);
		Random random = new Random(P_5);
		for (int j = 0; j < P_4; j++)
		{
			Vector3 value2 = smethod_2965(random);
			float num = (float)random.NextDouble() * (P_2.Y * P_2.Z + P_2.X * P_2.Z + P_2.X * P_2.Y);
			float num2 = ((random.Next(2) == 0) ? (-1f) : 1f);
			if (num < P_2.Y * P_2.Z)
			{
				value2.X = num2;
			}
			else if (num < P_2.Y * P_2.Z + P_2.X * P_2.Z)
			{
				value2.Y = num2;
			}
			else
			{
				value2.Z = num2;
			}
			smethod_2953(Vector3.Normalize(value2), P_1, P_2, P_3, out var vector, out var vector2);
			Vector3 value3 = P_7 - vector2 * Vector3.Dot(P_7, vector2);
			Vector3 vector3 = Vector3.Normalize(((value3.LengthSquared() > 0.0001f) ? Vector3.Normalize(value3) : Vector3.Zero) + vector2 * P_8 + smethod_2965(random) * 0.22f);
			float num3 = P_6 * (0.65f + 0.7f * (float)random.NextDouble());
			float num4 = (float)random.NextDouble();
			Vector4 vector4 = smethod_2961(random, Vector4.Lerp(P_9, P_10, num4 * num4));
			if (P_12 == null || P_12(vector2))
			{
				if (P_11 != null)
				{
					vector = P_11(vector);
				}
				list.Add(new Struct273(vector - vector2 * 0.003f, vector3, num3, vector2, vector4));
				smethod_2960(t, vector - vector2 * 0.003f, vector3, num3, vector2, vector4);
			}
		}
		if (dictionary.Count >= 24)
		{
			dictionary.Clear();
		}
		dictionary[(P_5, P_4, P_1)] = list.ToArray();
	}

	internal static void smethod_2955(List<Struct316> P_0, int P_1, Vector3 P_2, float P_3 = 1f, float P_4 = 1f)
	{
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		smethod_2957(span.Slice(P_1, span.Length - P_1), P_2, P_3, P_4);
	}

	internal static bool smethod_2956(in Struct316 tr, Vector3 P_1)
	{
		Vector3 vector = Vector3.Cross(tr.vector3_0 - tr.vector3, tr.vector3_1 - tr.vector3);
		return Vector3.Dot(vector, P_1 - tr.vector3) * Vector3.Dot(vector, tr.vector3 - tr.vector3_2) < 0f;
	}

	internal static void smethod_2957(Span<Struct316> P_0, Vector3 P_1, float P_2, float P_3)
	{
		Struct288 @struct = default(Struct288);
		@struct.vector3 = P_1;
		@struct.@float = P_3;
		@struct.float_0 = P_2;
		Span<Struct316> span = P_0;
		for (int i = 0; i < span.Length; i++)
		{
			ref Struct316 reference = ref span[i];
			if (!(reference.vector3_4 == Vector3.Zero) && !smethod_2956(in reference, @struct.vector3))
			{
				reference.vector3_7 = ((reference.vector3_7 == Vector3.Zero) ? Vector3.One : reference.vector3_7) * new Vector3(smethod_2994(reference.vector3, reference.vector3_4, ref @struct), smethod_2994(reference.vector3_0, reference.vector3_5, ref @struct), smethod_2994(reference.vector3_1, reference.vector3_6, ref @struct));
				reference.@float = 0.6f;
			}
		}
	}

	[SpecialName]
	internal static float smethod_2958()
	{
		if (!(float_10 <= 0f))
		{
			return float_10;
		}
		return 0.6f;
	}

	[SpecialName]
	internal static void smethod_2959(float P_0)
	{
		float_10 = P_0;
	}

	internal static void smethod_2960(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, float P_3, Vector3 P_4, Vector4 P_5)
	{
		Vector3 vector = P_1 + P_2 * P_3;
		Vector3 value = vector3_4 - P_1;
		if (!(value.LengthSquared() < 1E-08f))
		{
			value = Vector3.Normalize(value);
			Vector3 value2 = Vector3.Cross(P_2, value);
			if (!(value2.LengthSquared() < 1E-10f))
			{
				value2 = Vector3.Normalize(value2) * 0.0036f;
				P_0.Add(new Struct316
				{
					vector3 = P_1 - value2,
					vector3_0 = P_1 + value2,
					vector3_1 = vector,
					vector3_2 = P_1 - value * 0.02f,
					vector3_3 = P_4,
					vector4 = P_5,
					bool_1 = true
				});
			}
		}
	}

	internal static Vector4 smethod_2961(Random P_0, Vector4 P_1)
	{
		float num = 0.93f + 0.07f * (float)P_0.NextDouble();
		return new Vector4(P_1.X * num, P_1.Y * num, P_1.Z * num, 0.55f);
	}

	internal static Vector3 smethod_2962(Random P_0, Vector3 P_1, Vector3 P_2, float P_3)
	{
		Vector3 value = P_2 - P_1 * Vector3.Dot(P_2, P_1);
		return Vector3.Normalize(((value.LengthSquared() > 1E-06f) ? (Vector3.Normalize(value) + P_1 * P_3) : P_1) + smethod_2965(P_0) * 0.12f);
	}

	internal static void smethod_2963(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, int P_3, int P_4, float P_5, Vector3 P_6, Vector4 P_7, float P_8 = 2f)
	{
		P_3 = (int)((float)P_3 * smethod_2958());
		Random random = new Random(P_4);
		Vector3 vector = new Vector3(1f / (P_2.X * P_2.X), 1f / (P_2.Y * P_2.Y), 1f / (P_2.Z * P_2.Z));
		for (int i = 0; i < P_3; i++)
		{
			float num = 2f * (float)random.NextDouble() - 1f;
			float x = (float)(random.NextDouble() * 2.0 * Math.PI);
			float num2 = MathF.Sqrt(MathF.Max(0f, 1f - num * num));
			Vector3 vector2 = new Vector3(num2 * MathF.Cos(x), num, num2 * MathF.Sin(x));
			Vector3 vector3 = smethod_2962(random, Vector3.Normalize(vector2 * new Vector3(1f / P_2.X, 1f / P_2.Y, 1f / P_2.Z)), P_6, 0.35f);
			float num3 = P_5 * (0.7f + 0.6f * (float)random.NextDouble());
			Vector4 vector4 = smethod_2961(random, P_7);
			if (!(vector2.Y < -0.55f) && !(vector2.Z > P_8))
			{
				Vector3 vector5 = P_1 + vector2 * P_2;
				Vector3 vector6 = Vector3.Normalize((vector5 - P_1) * vector);
				smethod_2960(P_0, vector5 - vector6 * 0.003f, vector3, num3, vector6, vector4);
			}
		}
	}

	internal static void smethod_2964(List<Struct316> P_0, Vector3[] P_1, float[] P_2, int P_3, int P_4, float P_5, Vector3 P_6, Vector4 P_7, Func<float, float>? lengthAt = null)
	{
		P_3 = (int)((float)P_3 * smethod_2958());
		Random random = new Random(P_4);
		int num = P_1.Length;
		for (int i = 0; i < P_3; i++)
		{
			float num2 = (float)random.NextDouble() * (float)(num - 1);
			double num3 = random.NextDouble() * 2.0 * Math.PI;
			int num4 = Math.Min((int)num2, num - 2);
			float num5 = num2 - (float)num4;
			Vector3 vector = Vector3.Lerp(P_1[num4], P_1[num4 + 1], num5);
			float num6 = P_2[num4] + (P_2[num4 + 1] - P_2[num4]) * num5;
			Vector3 vector2 = Vector3.Normalize(P_1[num4 + 1] - P_1[num4]);
			Vector3 vector3 = ((MathF.Abs(vector2.Y) < 0.9f) ? Vector3.UnitY : Vector3.UnitX);
			Vector3 vector4 = Vector3.Normalize(Vector3.Cross(vector2, vector3));
			Vector3 vector5 = Vector3.Cross(vector2, vector4);
			Vector3 vector6 = vector4 * (float)Math.Cos(num3) + vector5 * (float)Math.Sin(num3);
			Vector3 vector7 = smethod_2962(random, vector6, (P_6 == Vector3.Zero) ? vector2 : P_6, 0.4f);
			float num7 = P_5 * (0.7f + 0.6f * (float)random.NextDouble()) * (lengthAt?.Invoke(num2 / (float)(num - 1)) ?? 1f);
			Vector4 vector8 = smethod_2961(random, P_7);
			if (!(num6 < 0.004f))
			{
				Vector3 vector9 = vector + vector6 * num6;
				smethod_2960(P_0, vector9 - vector6 * 0.003f, vector7, num7, vector6, vector8);
			}
		}
	}

	internal static Vector3 smethod_2965(Random P_0)
	{
		return new Vector3((float)P_0.NextDouble() * 2f - 1f, (float)P_0.NextDouble() * 2f - 1f, (float)P_0.NextDouble() * 2f - 1f);
	}

	internal static void smethod_2966(List<Struct316> P_0, Vector3[] P_1, float[] P_2, Vector4 P_3, int P_4)
	{
		int num = P_1.Length;
		Vector3[] array = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = smethod_2945(P_1[Math.Min(i + 1, num - 1)] - P_1[Math.Max(i - 1, 0)], Vector3.UnitZ);
		}
		Vector3 vector = ((MathF.Abs(array[0].Y) < 0.9f) ? Vector3.UnitY : Vector3.UnitX);
		Vector3 vector2 = Vector3.Normalize(Vector3.Cross(Vector3.Cross(array[0], vector), array[0]));
		Vector3[,] array2 = new Vector3[num, P_4];
		Vector3[,] array3 = new Vector3[num, P_4];
		for (int j = 0; j < num; j++)
		{
			if (j > 0)
			{
				vector2 = smethod_2945(vector2 - array[j] * Vector3.Dot(vector2, array[j]), vector2);
			}
			Vector3 vector3 = Vector3.Cross(array[j], vector2);
			float num2 = Vector3.Distance(P_1[Math.Min(j + 1, num - 1)], P_1[Math.Max(j - 1, 0)]);
			float num3 = ((num2 > 1E-06f) ? ((P_2[Math.Min(j + 1, num - 1)] - P_2[Math.Max(j - 1, 0)]) / num2) : 0f);
			for (int k = 0; k < P_4; k++)
			{
				double num4 = (double)(k * 2) * Math.PI / (double)P_4;
				Vector3 vector4 = vector2 * (float)Math.Cos(num4) + vector3 * (float)Math.Sin(num4);
				array2[j, k] = P_1[j] + vector4 * P_2[j];
				array3[j, k] = smethod_2945(vector4 - array[j] * num3, vector4);
			}
		}
		for (int l = 0; l + 1 < num; l++)
		{
			Vector3 vector5 = (P_1[l] + P_1[l + 1]) * 0.5f;
			for (int m = 0; m < P_4; m++)
			{
				int num5 = (m + 1) % P_4;
				Vector3 vector6 = smethod_2945(array3[l, m] + array3[l, num5] + array3[l + 1, m] + array3[l + 1, num5], array[l]);
				P_0.Add(new Struct316
				{
					vector3 = array2[l, m],
					vector3_0 = array2[l, num5],
					vector3_1 = array2[l + 1, num5],
					vector3_2 = vector5,
					vector3_3 = vector6,
					vector4 = P_3,
					bool_1 = true,
					vector3_4 = array3[l, m],
					vector3_5 = array3[l, num5],
					vector3_6 = array3[l + 1, num5]
				});
				P_0.Add(new Struct316
				{
					vector3 = array2[l, m],
					vector3_0 = array2[l + 1, num5],
					vector3_1 = array2[l + 1, m],
					vector3_2 = vector5,
					vector3_3 = vector6,
					vector4 = P_3,
					bool_1 = true,
					vector3_4 = array3[l, m],
					vector3_5 = array3[l + 1, num5],
					vector3_6 = array3[l + 1, m]
				});
			}
		}
	}

	internal static void smethod_2967(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, Vector3 P_4, Vector4 P_5, int P_6)
	{
		Vector3 vector = P_1 + new Vector3(0f, P_3, 0f) + P_4;
		Vector3 vector2 = P_1 + new Vector3(0f, P_3 * 0.3f, 0f) + P_4 * 0.3f;
		for (int i = 0; i < P_6; i++)
		{
			double num = Math.PI * 2.0 * (double)i / (double)P_6;
			double num2 = Math.PI * 2.0 * (double)(i + 1) / (double)P_6;
			double num3 = (num + num2) * 0.5;
			Vector3 vector3 = P_1 + new Vector3(P_2 * (float)Math.Cos(num), 0f, P_2 * (float)Math.Sin(num));
			Vector3 vector4 = P_1 + new Vector3(P_2 * (float)Math.Cos(num2), 0f, P_2 * (float)Math.Sin(num2));
			Vector3 vector5 = Vector3.Normalize(new Vector3((float)Math.Cos(num3), 0f, (float)Math.Sin(num3)) * P_3 + Vector3.UnitY * P_2);
			smethod_2950(P_0, vector3, vector4, vector, vector2, P_5, true, vector5);
			smethod_2950(P_0, P_1, vector3, vector4, vector2, P_5);
		}
	}

	internal static void smethod_2968(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, Vector4 P_4, Vector4 P_5, int P_6, int P_7)
	{
		Vector3 vector = P_1 + new Vector3(0f, P_3, 0f);
		Vector3 vector2 = P_1 + new Vector3(0f, P_3 * 0.3f, 0f);
		for (int i = 0; i < P_6; i++)
		{
			double num = Math.PI * 2.0 * (double)i / (double)P_6;
			double num2 = Math.PI * 2.0 * (double)(i + 1) / (double)P_6;
			double num3 = (num + num2) * 0.5;
			Vector3 vector3 = P_1 + new Vector3(P_2 * (float)Math.Cos(num), 0f, P_2 * (float)Math.Sin(num));
			Vector3 vector4 = P_1 + new Vector3(P_2 * (float)Math.Cos(num2), 0f, P_2 * (float)Math.Sin(num2));
			Vector3 vector5 = Vector3.Normalize(new Vector3((float)Math.Cos(num3), 0f, (float)Math.Sin(num3)) * P_3 + Vector3.UnitY * P_2);
			for (int j = 0; j < P_7; j++)
			{
				float num4 = (float)j / (float)P_7;
				float num5 = (float)(j + 1) / (float)P_7;
				Vector4 vector6 = Vector4.Lerp(P_4, P_5, MathF.Pow((num4 + num5) * 0.5f, 0.8f));
				Vector3 vector7 = Vector3.Lerp(vector, vector3, num4);
				Vector3 vector8 = Vector3.Lerp(vector, vector4, num4);
				Vector3 vector9 = Vector3.Lerp(vector, vector3, num5);
				Vector3 vector10 = Vector3.Lerp(vector, vector4, num5);
				if (j == 0)
				{
					smethod_2950(P_0, vector9, vector10, vector, vector2, vector6, true, vector5);
					continue;
				}
				smethod_2950(P_0, vector9, vector10, vector8, vector2, vector6, true, vector5);
				smethod_2950(P_0, vector9, vector8, vector7, vector2, vector6, true, vector5);
			}
			smethod_2950(P_0, P_1, vector3, vector4, vector2, P_5);
		}
	}

	internal static Vector3 smethod_2969(Vector3 P_0, ref Vector3 P_1, float P_2, float P_3, Vector3 P_4)
	{
		Vector3 vector = P_1 - P_0;
		float num = vector.Length();
		if (num < 1E-05f)
		{
			return P_0 + P_4 * P_2;
		}
		Vector3 vector2 = vector / num;
		float num2 = (P_2 + P_3) * 0.99f;
		if (num > num2)
		{
			float num3 = MathF.Min(num / num2, 1.15f);
			P_2 *= num3;
			P_3 *= num3;
			num = MathF.Min(num, num2 * num3);
			P_1 = P_0 + vector2 * num;
		}
		float num4 = Math.Clamp((P_2 * P_2 - P_3 * P_3 + num * num) / (2f * num), 0f - P_2, P_2);
		Vector3 vector3 = smethod_2945(P_4 - vector2 * Vector3.Dot(P_4, vector2), P_4);
		return P_0 + vector2 * num4 + vector3 * MathF.Sqrt(MathF.Max(0f, P_2 * P_2 - num4 * num4));
	}

	internal static void smethod_2970(List<Struct316> P_0, double P_1)
	{
		smethod_2951(P_0, new Vector3(0f, 0.15f, 0f), new Vector3(0.24f, 0.08f, 0.24f), vector4_14, 10, 20);
		smethod_2951(P_0, new Vector3(0.01f, 0.25f, 0f), new Vector3(0.18f, 0.07f, 0.18f), vector4_15, 10, 18);
		smethod_2951(P_0, new Vector3(-0.01f, 0.33999997f, 0.01f), new Vector3(0.12f, 0.06f, 0.12f), vector4_14, 9, 16);
		smethod_2967(P_0, new Vector3(0f, 0.37f, 0.01f), 0.07f, 0.12f, new Vector3(0.035f, 0f, -0.02f), vector4_15, 12);
		smethod_2951(P_0, new Vector3(0.065f, 0.26999998f, 0.165f), new Vector3(0.035f, 0.045f, 0.02f), vector4_13, 6, 10);
		smethod_2951(P_0, new Vector3(-0.065f, 0.26999998f, 0.165f), new Vector3(0.035f, 0.045f, 0.02f), vector4_13, 6, 10);
		smethod_2951(P_0, new Vector3(0.065f, 0.265f, 0.182f), new Vector3(0.017f, 0.02f, 0.01f), vector4_12, 5, 8);
		smethod_2951(P_0, new Vector3(-0.065f, 0.265f, 0.182f), new Vector3(0.017f, 0.02f, 0.01f), vector4_12, 5, 8);
		double num = Math.Clamp(double_0 / 4.3, 0.0, 1.0);
		if (num > 0.02)
		{
			float m = (float)(Math.Sin(P_1 * 11.0) * 0.05 * num);
			Matrix4x4 matrix4x = new Matrix4x4(1f, 0f, 0f, 0f, m, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);
			smethod_2941(P_0, 0, P_0.Count, matrix4x);
		}
	}

	internal static void smethod_2971(List<Struct316> P_0, double P_1)
	{
		Struct276 @struct = default(Struct276);
		@struct.list_1 = P_0;
		smethod_2995(new Vector3(0f, 0.105000004f, 0f), 0.28f, 0.09f, 0.28f, vector4_16, ref @struct);
		smethod_2995(new Vector3(0f, 0.23f, -0.01f), 0.22f, 0.04f, 0.23f, vector4_17, ref @struct);
		smethod_2995(new Vector3(0f, 0.125f, 0.29f), 0.12f, 0.05f, 0.025f, vector4_18, ref @struct);
		for (int i = -1; i <= 1; i += 2)
		{
			smethod_2995(new Vector3((float)i * 0.3f, 0.105000004f, 0.02f), 0.025f, 0.065f, 0.13f, vector4_18, ref @struct);
		}
		for (int j = -1; j <= 1; j += 2)
		{
			int count = @struct.list_1.Count;
			Vector3 vector = new Vector3((float)j * 0.12f, 0.265f, -0.07f);
			smethod_2995(vector + new Vector3(0f, 0.06f, 0f), 0.065f, 0.065f, 0.065f, vector4_16, ref @struct);
			smethod_2995(vector + new Vector3(0f, 0.15f, 0f), 0.04f, 0.035f, 0.04f, vector4_18, ref @struct);
			smethod_2995(vector + new Vector3(0f, 0.215f, 0f), 0.02f, 0.035f, 0.02f, vector4_19, ref @struct);
			smethod_2995(vector + new Vector3(0f, 0.265f, 0f), 0.04f, 0.02f, 0.04f, vector4_19, ref @struct);
			smethod_2941(@struct.list_1, count, @struct.list_1.Count, smethod_2946(vector, Vector3.UnitZ, (float)(-j) * 0.15f));
		}
	}

	internal static void smethod_2972(List<Struct316> P_0, double P_1, float P_2, float P_3)
	{
		Struct277 @struct = default(Struct277);
		@struct.list_1 = P_0;
		int count = @struct.list_1.Count;
		float num = 1.640625f - P_2;
		Vector3 vector = vector3_4;
		vector3_4 = vector * P_3;
		Vector3 vector2 = -Vector3.UnitY;
		Vector3 vector3 = new Vector3(0f, num + 0.2203125f, 0f);
		Vector3 vector4 = new Vector3(0.274375f, 21f / 160f, 0.274375f);
		smethod_2952(@struct.list_1, vector3, vector4, 5.5f, vector4_23, 14, 28);
		for (int i = 0; i < 2; i++)
		{
			Vector3[] array = new Vector3[17];
			float[] array2 = new float[17];
			for (int j = 0; j < array.Length; j++)
			{
				float x = ((float)j / 16f - 0.5f) * MathF.PI * 0.92f;
				smethod_2953((i == 0) ? new Vector3(MathF.Sin(x), MathF.Cos(x), 0f) : new Vector3(0f, MathF.Cos(x), MathF.Sin(x)), vector3, vector4, 5.5f, out array[j], out var _);
				array2[j] = 0.0055f;
			}
			smethod_2966(@struct.list_1, array, array2, vector4_24, 5);
		}
		smethod_2951(@struct.list_1, vector3 + new Vector3(0f, vector4.Y, 0f), new Vector3(0.022f, 0.011f, 0.022f), vector4_24, 6, 10);
		smethod_2996(new Vector3(0f, num + 9f / 64f, 0f), new Vector3(0.294375f, 9f / 128f, 0.294375f), 8f, 1500, 11, 0.036f, vector2, 0.65f, vector4_20, null, (Vector3 vector13) => MathF.Abs(vector13.Y) < 0.9f, ref @struct);
		int count2 = @struct.list_1.Count;
		Vector3 vector6 = new Vector3(0f, num + 0.19687499f, 0.31637502f);
		Vector3 vector7 = new Vector3(0.225f, 0.098437496f, 0.036f);
		smethod_2996(vector6, vector7, 3.4f, 1300, 12, 0.038f, Vector3.UnitY, 0.75f, vector4_20, null, (Vector3 vector13) => vector13.Z > -0.6f, ref @struct);
		int count3 = @struct.list_1.Count;
		Vector3 vector8 = vector6 + new Vector3(0f, 0.004f, vector7.Z + 0.012f);
		smethod_2997(vector8, 0.052f, 0.016f, vector4_25, ref @struct);
		smethod_2997(vector8 + new Vector3(0f, 0f, 0.006f), 0.04f, 0.014f, vector4_25 * new Vector4(0.7f, 0.6f, 0.5f, 1f), ref @struct);
		for (int num2 = 0; num2 < 3; num2++)
		{
			float x2 = (float)num2 * MathF.PI / 3f + MathF.PI / 6f;
			Vector3 vector9 = new Vector3(MathF.Cos(x2), MathF.Sin(x2), 0f) * 0.03f;
			Vector3 vector10 = vector8 + new Vector3(0f, 0f, 0.02f);
			smethod_2966(@struct.list_1, new Vector3[3]
			{
				vector10 - vector9,
				vector10,
				vector10 + vector9
			}, new float[3] { 0.0035f, 0.005f, 0.0035f }, vector4_25, 5);
		}
		smethod_2955(@struct.list_1, count3, vector3_4, 0.8f);
		smethod_2941(@struct.list_1, count2, @struct.list_1.Count, smethod_2946(vector6 - new Vector3(0f, vector7.Y, 0f), Vector3.UnitX, -0.1f));
		smethod_2996(new Vector3(0f, num + 0.018749999f, -0.290375f), new Vector3(0.22968751f, 9f / 64f, 0.04f), 3.6f, 1200, 13, 0.038f, vector2, 0.6f, vector4_22, null, (Vector3 vector13) => vector13.Z < 0.6f, ref @struct);
		float num3 = (float)Math.Min(1.0, double_0 / 5.6);
		float num4 = (float)double_1;
		int @int;
		for (@int = -1; @int <= 1; @int += 2)
		{
			int count4 = @struct.list_1.Count;
			Vector3 vector11 = new Vector3((float)@int * 0.27937502f, num + 0.121874996f, 0f);
			Vector3 obj = vector11 + new Vector3((float)@int * 0.014f, -0.12890625f, 0.0046874997f);
			Vector3 vector12 = new Vector3(0.037f, 0.15703125f, 9f / 64f);
			smethod_2996(obj, vector12, 3.2f, 1000, 20 + @int, 0.038f, vector2, 0.6f, vector4_20, delegate(Vector3 vector13)
			{
				float num7 = Math.Clamp((vector11.Y - vector13.Y) / 0.28593752f, 0f, 1f);
				Vector3 result = vector13;
				result.Z = vector13.Z * (1f - 0.34f * num7 * num7);
				return result;
			}, (Vector3 vector13) => vector13.X * (float)@int > -0.5f, ref @struct);
			float num5 = 0.16f * num3 * (0.6f + 0.4f * (float)Math.Sin(P_1 * 8.0 + (double)@int)) + 0.02f * (float)Math.Sin(P_1 * 1.6 + (double)@int);
			float num6 = 0.07f + num5 + num4 * (1.15f + 0.12f * (float)Math.Sin(P_1 * 15.0 + (double)@int));
			smethod_2941(@struct.list_1, count4, @struct.list_1.Count, smethod_2946(vector11, Vector3.UnitZ, (float)@int * num6));
		}
		vector3_4 = vector;
		if (P_3 > 0.0001f && Math.Abs(P_3 - 1f) > 0.0001f)
		{
			smethod_2941(@struct.list_1, count, @struct.list_1.Count, Matrix4x4.CreateScale(1f / P_3));
		}
	}

	[CompilerGenerated]
	internal static float smethod_2973(float P_0)
	{
		return 0.104f * MathF.Pow(MathF.Max(0f, 1f - MathF.Pow(P_0, 1.22f)), 0.88f);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2974(float P_0, float P_1, float P_2, ref Struct278 P_3)
	{
		float num = smethod_2973(P_1);
		float num2 = 0.05f * MathF.Pow(num / 0.104f, 0.8f) * (1f - P_0 * P_0);
		float num3 = 0.011f * MathF.Sqrt(MathF.Max(0f, 1f - P_0 * P_0)) * MathF.Min(1f, num / 0.03f);
		return new Vector3(P_0 * num + (float)P_3.@int * 0.012f * P_1 * P_1, P_1 * 0.225f, 0.016f - num2 + num3 * P_2 - 0.016f * P_1 * P_1);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2975(float P_0, float P_1, float P_2, ref Struct278 P_3)
	{
		float num = Math.Clamp(P_0 - 0.03f, -0.97f, 0.97f);
		float num2 = Math.Clamp(P_0 + 0.03f, -0.97f, 0.97f);
		if (num2 - num < 0.0001f)
		{
			num = ((P_0 > 0f) ? 0.91f : (-0.97f));
			num2 = num + 0.06f;
		}
		float num3 = Math.Clamp(P_1 - 0.03f, 0f, 0.96f);
		float num4 = Math.Clamp(P_1 + 0.03f, 0.02f, 0.98f);
		float num5 = Math.Min(P_1, 0.97f);
		return smethod_2945(Vector3.Cross(smethod_2974(num2, num5, P_2, ref P_3) - smethod_2974(num, num5, P_2, ref P_3), smethod_2974(Math.Clamp(P_0, -0.97f, 0.97f), num4, P_2, ref P_3) - smethod_2974(Math.Clamp(P_0, -0.97f, 0.97f), num3, P_2, ref P_3)) * P_2, Vector3.UnitZ * P_2);
	}

	[CompilerGenerated]
	internal static float smethod_2976(int P_0)
	{
		if (P_0 > 12)
		{
			return 0.87f + 0.13f * (float)(P_0 - 12) / 3f;
		}
		return 0.87f * MathF.Pow((float)P_0 / 12f, 0.85f);
	}

	[CompilerGenerated]
	internal static float smethod_2977(int P_0, float P_1, float P_2)
	{
		if (P_2 < 0f)
		{
			return MathF.Sin(((float)P_0 / 16f - 0.5f) * MathF.PI);
		}
		float num = (float)(P_0 - 8) / 8f;
		float num2 = MathF.Abs(num);
		float num3 = ((P_1 >= 0.87f) ? 0f : (0.76f * MathF.Pow(1f - MathF.Pow(P_1 / 0.87f, 3f), 0.5f)));
		float num4 = MathF.Min(0.1f, num3);
		float num5 = ((num2 <= 0.5f) ? (num3 * num2 * 2f) : ((num2 <= 0.625f) ? (num3 + num4 * (num2 - 0.5f) * 8f) : (num3 + num4 + (1f - num3 - num4) * MathF.Sin((num2 - 0.625f) / 0.375f * MathF.PI * 0.5f))));
		if (!(num < 0f))
		{
			return num5;
		}
		return 0f - num5;
	}

	[CompilerGenerated]
	internal static void smethod_2978(List<Struct316> P_0, ref Struct278 P_1)
	{
		Struct279 @struct = default(Struct279);
		@struct.list_1 = P_0;
		Struct280 struct2 = default(Struct280);
		struct2.@int = -1;
		Struct281 struct3 = default(Struct281);
		while (struct2.@int <= 1)
		{
			for (int i = 0; i < 15; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					float num = smethod_2976(i);
					float num2 = smethod_2976(i + 1);
					float num3 = smethod_2977(j, num, struct2.@int);
					float num4 = smethod_2977(j + 1, num, struct2.@int);
					float num5 = smethod_2977(j, num2, struct2.@int);
					float num6 = smethod_2977(j + 1, num2, struct2.@int);
					int num7 = ((j < 8) ? (7 - j) : (j - 8));
					struct3.@bool = struct2.@int > 0 && i < 12 && num7 < 4;
					bool flag = struct2.@int > 0 && i < 12 && num7 == 4;
					struct3.vector4 = (struct3.@bool ? vector4_1 : (flag ? Vector4.Lerp(vector4, vector4_2, 0.5f) : vector4));
					smethod_2979(num3, num, num4, num, num6, num2, ref P_1, ref @struct, ref struct2, ref struct3);
					if (i < 14)
					{
						smethod_2979(num3, num, num6, num2, num5, num2, ref P_1, ref @struct, ref struct2, ref struct3);
					}
				}
			}
			struct2.@int += 2;
		}
	}

	[CompilerGenerated]
	internal static void smethod_2979(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5, ref Struct278 P_6, ref Struct279 P_7, ref Struct280 P_8, ref Struct281 P_9)
	{
		Vector3 vector = smethod_2974(P_0, P_1, P_8.@int, ref P_6);
		Vector3 vector2 = smethod_2974(P_2, P_3, P_8.@int, ref P_6);
		Vector3 vector3 = smethod_2974(P_4, P_5, P_8.@int, ref P_6);
		if (!(Vector3.Cross(vector2 - vector, vector3 - vector).LengthSquared() < 1E-14f))
		{
			Vector3 vector4 = smethod_2975(P_0, P_1, P_8.@int, ref P_6);
			Vector3 vector5 = smethod_2975(P_2, P_3, P_8.@int, ref P_6);
			Vector3 vector6 = smethod_2975(P_4, P_5, P_8.@int, ref P_6);
			Vector3 vector7 = smethod_2945(vector4 + vector5 + vector6, vector4);
			Vector3 vector8 = smethod_2945(Vector3.Cross(vector2 - vector, vector3 - vector), vector7);
			if (Vector3.Dot(vector8, vector7) < 0f)
			{
				vector8 = -vector8;
			}
			P_7.list_1.Add(new Struct316
			{
				vector3 = vector,
				vector3_0 = vector2,
				vector3_1 = vector3,
				vector3_2 = (vector + vector2 + vector3) / 3f - vector8 * 0.02f,
				vector3_3 = vector7,
				vector3_4 = vector4,
				vector3_5 = vector5,
				vector3_6 = vector6,
				vector3_7 = new Vector3(smethod_2980(P_0, P_1, ref P_9), smethod_2980(P_2, P_3, ref P_9), smethod_2980(P_4, P_5, ref P_9)),
				vector4 = P_9.vector4,
				bool_1 = true,
				@float = ((P_8.@int > 0) ? 0.74f : 0.5f)
			});
		}
	}

	[CompilerGenerated]
	internal static float smethod_2980(float P_0, float P_1, ref Struct281 P_2)
	{
		if (!P_2.@bool)
		{
			return 1f;
		}
		return 0.66f + 0.3f * MathF.Min(1f, MathF.Abs(P_0) / 0.76f) + 0.24f * P_1;
	}

	[CompilerGenerated]
	internal static float smethod_2981(ref Struct278 P_0)
	{
		return (float)P_0.random.NextDouble();
	}

	[CompilerGenerated]
	internal static int smethod_2982(int P_0)
	{
		return (int)((float)P_0 * smethod_2958() / 0.6f);
	}

	[CompilerGenerated]
	internal static Vector4 smethod_2983(ref Struct278 P_0)
	{
		return Vector4.Lerp(vector4, vector4_0, smethod_2981(ref P_0) * smethod_2981(ref P_0));
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2984(float P_0, float P_1, float P_2, ref Struct282 P_3)
	{
		return Vector3.Transform(new Vector3(P_0, P_1 + P_3.@float, P_2 * P_3.float_0), P_3.matrix4x4);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2985(Vector3 P_0, Vector3 P_1, ref Struct282 P_2)
	{
		return P_2.vector3 + Vector3.Lerp(P_0, P_1, P_2.float_1);
	}

	[CompilerGenerated]
	internal static float smethod_2986(float P_0, float P_1, float P_2)
	{
		float num = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0f, 1f);
		return num * num * (3f - 2f * num);
	}

	[CompilerGenerated]
	internal static void smethod_2987(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5, ref Struct283 P_6, ref Struct284 P_7)
	{
		Vector4 vector = P_6.array[P_0, P_1];
		Vector4 vector2 = P_6.array[P_2, P_3];
		Vector4 vector3 = P_6.array[P_4, P_5];
		Vector4 vector4 = (vector + vector2 + vector3) / 3f;
		if (!(vector4.W < 0.004f))
		{
			if (P_6.@float > 0f)
			{
				P_6.list_1.Add(new Struct316
				{
					vector3 = P_6.array_0[P_0, P_1],
					vector3_0 = P_6.array_0[P_2, P_3],
					vector3_1 = P_6.array_0[P_4, P_5],
					vector3_2 = P_7.vector3,
					vector4 = new Vector4(vector3_2, P_6.@float),
					vector3_8 = new Vector3(vector.W, vector2.W, vector3.W)
				});
			}
			else
			{
				P_6.list_1.Add(new Struct316
				{
					vector3 = P_6.array_0[P_0, P_1],
					vector3_0 = P_6.array_0[P_2, P_3],
					vector3_1 = P_6.array_0[P_4, P_5],
					vector3_2 = P_7.vector3,
					vector3_4 = P_6.array_1[P_0, P_1],
					vector3_5 = P_6.array_1[P_2, P_3],
					vector3_6 = P_6.array_1[P_4, P_5],
					vector3_7 = new Vector3(smethod_2988(vector), smethod_2988(vector2), smethod_2988(vector3)) / smethod_2988(vector4),
					vector4 = vector4,
					bool_1 = true,
					@float = 1f
				});
			}
		}
	}

	[CompilerGenerated]
	internal static float smethod_2988(Vector4 P_0)
	{
		return P_0.X + P_0.Y + P_0.Z;
	}

	[CompilerGenerated]
	internal static void smethod_2989(Vector3 P_0, Vector3 P_1, ref Struct285 P_2)
	{
		Span<Vector3> span = stackalloc Vector3[8];
		for (int i = 0; i < 8; i++)
		{
			float x = (float)i * MathF.PI / 4f;
			float num = ((i % 2 == 0) ? P_2.@float : (P_2.float_0 * 1.4f));
			span[i] = P_2.vector3 + (P_0 * MathF.Cos(x) + Vector3.UnitY * MathF.Sin(x)) * num;
		}
		for (int j = 0; j < 8; j++)
		{
			Class591.smethod_2704(P_2.list_1, P_2.vector3, span[j], span[(j + 1) % 8], P_1, P_2.vector4, false);
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2990(int P_0, int P_1, ref Struct286 P_2)
	{
		double num = Math.PI * (double)P_0 / (double)P_2.@int;
		double num2 = Math.PI * 2.0 * (double)P_1 / (double)P_2.int_0;
		return P_2.vector3 + new Vector3(P_2.vector3_0.X * (float)(Math.Sin(num) * Math.Cos(num2)), P_2.vector3_0.Y * (float)Math.Cos(num), P_2.vector3_0.Z * (float)(Math.Sin(num) * Math.Sin(num2)));
	}

	[CompilerGenerated]
	internal static void smethod_2991(Vector3 P_0, Vector3 P_1, Vector3 P_2, ref Struct286 P_3)
	{
		Vector3 vector = Vector3.Normalize(((P_0 + P_1 + P_2) / 3f - P_3.vector3) * P_3.vector3_1);
		P_3.list_1.Add(new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_1,
			vector3_1 = P_2,
			vector3_2 = P_3.vector3,
			vector3_3 = vector,
			vector4 = P_3.vector4,
			bool_1 = true,
			vector3_4 = Vector3.Normalize((P_0 - P_3.vector3) * P_3.vector3_1),
			vector3_5 = Vector3.Normalize((P_1 - P_3.vector3) * P_3.vector3_1),
			vector3_6 = Vector3.Normalize((P_2 - P_3.vector3) * P_3.vector3_1)
		});
	}

	[CompilerGenerated]
	internal static void smethod_2992(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5, ref Struct287 P_6)
	{
		Vector3 vector = P_6.array[P_0, P_1];
		Vector3 vector2 = P_6.array[P_2, P_3];
		Vector3 vector3 = P_6.array[P_4, P_5];
		P_6.list_1.Add(new Struct316
		{
			vector3 = P_6.array_0[P_0, P_1],
			vector3_0 = P_6.array_0[P_2, P_3],
			vector3_1 = P_6.array_0[P_4, P_5],
			vector3_2 = P_6.vector3,
			vector3_3 = smethod_2945(vector + vector2 + vector3, vector),
			vector3_4 = vector,
			vector3_5 = vector2,
			vector3_6 = vector3,
			vector4 = P_6.vector4,
			bool_1 = true
		});
	}

	[CompilerGenerated]
	internal static float smethod_2993(float P_0, float P_1)
	{
		return (float)MathF.Sign(P_0) * MathF.Pow(MathF.Abs(P_0), P_1);
	}

	[CompilerGenerated]
	internal static float smethod_2994(Vector3 P_0, Vector3 P_1, ref Struct288 P_2)
	{
		Vector3 vector = smethod_2945(P_2.vector3 - P_0, P_1);
		Vector3 vector2 = P_1 * (2f * Vector3.Dot(P_1, vector)) - vector;
		float num = MathF.Abs(Vector3.Dot(vector2, smethod_2945(Vector3.Cross(Vector3.UnitY, vector), Vector3.UnitX)));
		float num2 = Math.Clamp(0.5f + 0.6f * vector2.Y, 0f, 1f);
		float num3 = ((num < 0.8f) ? MathF.Exp(-40f * (num - 0.42f) * (num - 0.42f)) : 0f);
		if (num > 0.58f)
		{
			num3 += 0.5f * MathF.Exp(-90f * (num - 0.85f) * (num - 0.85f));
		}
		return MathF.Max(0.1f, P_2.@float + P_2.float_0 * (0.35f * (num2 - 0.6f) + 0.6f * num3 - 0.22f * num));
	}

	[CompilerGenerated]
	internal static void smethod_2995(Vector3 P_0, float P_1, float P_2, float P_3, Vector4 P_4, ref Struct276 P_5)
	{
		Class591.smethod_2706(P_5.list_1, P_0, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, P_1, P_2, P_3, P_4);
	}

	[CompilerGenerated]
	internal static void smethod_2996(Vector3 P_0, Vector3 P_1, float P_2, int P_3, int P_4, float P_5, Vector3 P_6, float P_7, Vector4 P_8, Func<Vector3, Vector3>? P_9, Func<Vector3, bool>? P_10, ref Struct277 P_11)
	{
		smethod_2952(P_11.list_1, P_0, P_1, P_2, P_8, 10, 24, P_9);
		smethod_2954(P_11.list_1, P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, vector4_21, P_9, P_10);
	}

	[CompilerGenerated]
	internal static void smethod_2997(Vector3 P_0, float P_1, float P_2, Vector4 P_3, ref Struct277 P_4)
	{
		smethod_2952(P_4.list_1, P_0, new Vector3(P_1, P_1, P_2), 2f, P_3, 20, 20);
	}
}
