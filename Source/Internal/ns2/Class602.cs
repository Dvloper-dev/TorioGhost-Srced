using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class602
{
	internal sealed class Class603
	{
		public List<Struct316> list_1 = new List<Struct316>(8192);

		public List<(int First, float Amount, float Ground)> list_1_0 = new List<(int, float, float)>();

		public void method_1520(float P_0, float P_1 = 1f)
		{
			list_1_0.Add((list_1.Count, P_0, P_1));
		}
	}

	[CompilerGenerated]
	internal static class Class604
	{
		public static Func<float, (float W, float D)> func_2;

		public static Func<float, (float W, float D)> func_2_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class605
	{
		public static readonly Class605 class605 = new Class605();

		public static Func<float, (float W, float D)> func_2;

		public static Func<float, (float W, float D)> func_2_0;

		public static Func<float, (float W, float D)> func_2_1;

		public static Func<float, (float W, float D)> func_2_2;

		public static Func<float, (float W, float D)> func_2_3;

		public static Func<float, (float W, float D)> func_2_4;

		public static Func<float, (float W, float D)> func_2_5;

		public static Func<float, (float W, float D)> func_2_6;

		public static Func<float, (float W, float D)> func_2_7;

		public static Func<float, (float W, float D)> func_2_8;

		public static Func<float, (float W, float D)> func_2_9;

		internal (float W, float D) method_1521(float P_0)
		{
			return (W: 0.0365f - 0.06f * (P_0 - 0.008f), D: 0.0135f - 0.03f * (P_0 - 0.008f));
		}

		internal (float W, float D) method_1522(float P_0)
		{
			return (W: 0.0375f, D: 0.0148f);
		}

		internal (float W, float D) method_1523(float P_0)
		{
			return (W: 0.0355f, D: 0.0138f);
		}

		internal (float W, float D) method_1524(float P_0)
		{
			float num = smethod_2798(1.97f, 2f, P_0);
			float num2 = MathF.Sqrt(MathF.Max(0f, 1f - num * num * 0.96f));
			return (W: (smethod_2816(P_0).W + 0.0035f) * num2, D: (smethod_2816(P_0).D + 0.0035f) * num2);
		}

		internal (float W, float D) method_1525(float P_0)
		{
			return (W: 0.0285f, D: 0.0215f);
		}

		internal (float W, float D) method_1526(float P_0)
		{
			return (W: 0.0302f, D: 0.0232f);
		}

		internal (float W, float D) method_1527(float P_0)
		{
			return (W: 0.0302f, D: 0.0232f);
		}

		internal (float W, float D) method_1528(float P_0)
		{
			float num = 1f - smethod_2798(-0.56f, -0.54f, P_0);
			float num2 = MathF.Sqrt(MathF.Max(0f, 1f - num * num * 0.75f));
			return (W: 0.029f * num2, D: 0.022f * num2);
		}

		internal (float W, float D) method_1529(float P_0)
		{
			return (W: 0.0302f, D: 0.0232f);
		}

		internal (float W, float D) method_1530(float P_0)
		{
			return (W: 0.035f, D: 0.0265f);
		}

		internal (float W, float D) method_1531(float P_0)
		{
			return (W: 0.0395f, D: 0.024f);
		}

		internal Class603 method_1532()
		{
			return smethod_2799(false);
		}

		internal Class603 method_1533()
		{
			return smethod_2799(true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct252
	{
		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct253
	{
		public float @float;

		public float float_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct254
	{
		public int @int;

		public int int_0;
	}

	[CompilerGenerated]
	internal sealed class Class606
	{
		public float @float;

		internal (float, float) method_1534(float P_0)
		{
			return (smethod_2816(P_0).W + @float, smethod_2816(P_0).D + @float);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct255
	{
		public Random random;

		public List<Struct316> list_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct256
	{
		public Vector3 vector3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct257
	{
		public float @float;

		public float float_0;

		public float float_1;

		public float float_2;

		public Vector3 vector3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct258
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		public List<Struct316> list_1;
	}

	[CompilerGenerated]
	internal sealed class Class607
	{
		public float @float;

		public float float_0;

		public Func<float, (float W, float D)> func_2;

		internal (float W, float D) method_1535(float P_0)
		{
			return (W: @float, D: float_0);
		}
	}

	internal const float @float = 1.95f;

	internal const float float_0 = 0.56f;

	internal const float float_1 = 0.1f;

	internal const float float_2 = 0.064f;

	internal const float float_3 = 0.0095f;

	internal const float float_4 = 0.095f;

	internal static readonly Vector3 vector3 = new Vector3(0.37f, 0.045f, -0.238f);

	internal static readonly Vector3 vector3_0 = Vector3.Normalize(new Vector3(-0.765f, -0.644f, 0f));

	internal static readonly Vector3 vector3_1 = new Vector3(0f - vector3_0.Y, vector3_0.X, 0f);

	internal static readonly Vector4 vector4 = new Vector4(0.98f, 0.985f, 0.99f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.8f, 0.825f, 0.86f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.455f, 0.485f, 0.535f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.4f, 0.425f, 0.47f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(0.2f, 0.215f, 0.245f, 1f);

	internal static readonly Vector4 vector4_4 = new Vector4(0.27f, 0.29f, 0.33f, 1f);

	internal static readonly Vector4 vector4_5 = new Vector4(0.86f, 0.64f, 0.27f, 1f);

	internal static readonly Vector4 vector4_6 = new Vector4(0.17f, 0.155f, 0.15f, 1f);

	internal static readonly Vector4 vector4_7 = new Vector4(0.13f, 0.12f, 0.15f, 1f);

	internal static readonly Vector4 vector4_8 = new Vector4(0.86f, 0.83f, 0.76f, 1f);

	internal static readonly Vector4 vector4_9 = new Vector4(0.085f, 0.085f, 0.115f, 1f);

	internal static readonly Vector4 vector4_10 = new Vector4(0.2f, 0.195f, 0.22f, 1f);

	internal static readonly Vector4 vector4_11 = new Vector4(0.62f, 0.07f, 0.09f, 1f);

	internal static readonly Vector4 vector4_12 = new Vector4(0.2f, 0.12f, 0.085f, 1f);

	internal static readonly Lazy<Class603> lazy_1 = new Lazy<Class603>(() => smethod_2799(false));

	internal static readonly Lazy<Class603> lazy_1_0 = new Lazy<Class603>(() => smethod_2799(true));

	internal const int @int = 11;

	internal const float float_5 = 1.855f;

	internal const float float_6 = 0.2f;

	internal const float float_7 = 0.86f;

	public static Enum21 smethod_2792(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (!(text == StringDecryptor.Decode_1411()))
		{
			if (text == StringDecryptor.Decode_1412())
			{
				return Enum21.enum21_1;
			}
			return Enum21.enum21;
		}
		return Enum21.enum21_0;
	}

	public static string smethod_2793(Enum21 P_0)
	{
		return P_0 switch
		{
			Enum21.enum21_0 => StringDecryptor.Decode_1411(), 
			Enum21.enum21_1 => StringDecryptor.Decode_1412(), 
			_ => StringDecryptor.Decode_55(), 
		};
	}

	public static void smethod_2794(List<Struct316> P_0, Enum21 P_1, double P_2, Vector3 P_3, Matrix4x4 P_4, Vector3 P_5)
	{
		Lazy<Class603> lazy;
		switch (P_1)
		{
		case Enum21.enum21:
			return;
		default:
			lazy = lazy_1;
			break;
		case Enum21.enum21_1:
			lazy = lazy_1_0;
			break;
		}
		Class603 value = lazy.Value;
		Vector3 vector = Vector3.TransformNormal(P_5 - P_3, Matrix4x4.Transpose(P_4));
		int count = P_0.Count;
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
				MathHelper.smethod_2957(span2.Slice(num, num2 - num), vector, item2, item3);
			}
		}
		smethod_2808(P_0, P_2);
		MathHelper.smethod_2941(P_0, count, P_0.Count, P_4 * Matrix4x4.CreateTranslation(P_3));
	}

	internal static float smethod_2795(float P_0)
	{
		float num = P_0 / 1.95f;
		if (!(P_0 < 0f))
		{
			return 0.4f * num * (1f - num);
		}
		return 0.4f * num;
	}

	internal static (Vector3 At, Vector3 Along, Vector3 Edge) smethod_2796(float P_0)
	{
		float num = 8f / 39f * ((P_0 < 0f) ? 1f : (1f - 2f * P_0 / 1.95f));
		Vector3 item = Vector3.Normalize(vector3_0 + vector3_1 * num);
		return (At: vector3 + vector3_0 * P_0 + vector3_1 * smethod_2795(P_0), Along: item, Edge: new Vector3(0f - item.Y, item.X, 0f));
	}

	internal static Vector3 smethod_2797(float P_0, float P_1, float P_2)
	{
		var (vector, _, vector2) = smethod_2796(P_0);
		return vector + vector2 * P_1 + Vector3.UnitZ * P_2;
	}

	internal static float smethod_2798(float P_0, float P_1, float P_2)
	{
		P_2 = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0f, 1f);
		return P_2 * P_2 * (3f - 2f * P_2);
	}

	internal static Class603 smethod_2799(bool P_0)
	{
		Class603 @class = new Class603();
		smethod_2805(@class);
		smethod_2806(@class);
		if (P_0)
		{
			smethod_2803(@class);
		}
		else
		{
			smethod_2802(@class);
		}
		if (P_0)
		{
			smethod_2807(@class, 0.0485f, 0.0265f);
		}
		else
		{
			smethod_2807(@class, 0.041f, 0.0165f);
		}
		return @class;
	}

	internal static float smethod_2800(float P_0)
	{
		float x = MathF.Abs(MathF.Sin(P_0 * 27f + 1.3f * MathF.Sin(P_0 * 5.3f) + 0.7f * MathF.Sin(P_0 * 11.7f)));
		float num = 0.3f + 0.045f * MathF.Sin(P_0 * 8.1f + 0.6f) + 0.21f * MathF.Pow(x, 0.8f) * (0.65f + 0.35f * MathF.Sin(P_0 * 3.7f + 2f));
		return num + (0.34f - num) * smethod_2798(1.817f, 1.893f, P_0);
	}

	internal static (float W, float D) smethod_2801(float P_0, int P_1)
	{
		float num = P_0 / 1.95f;
		float num2 = 0.064f * (1f - 0.3f * num);
		float num3 = 0.0095f * (1f - 0.3f * num);
		float num4 = Math.Clamp((P_0 - 1.855f) / 0.095f, 0f, 1f);
		float num5 = 0.5f - num4 * num4;
		float num6 = -0.14f - 0.36f * num4;
		float num7 = MathF.Pow(1f - num4, 0.65f);
		float num8 = smethod_2800(P_0);
		float num9 = P_1 switch
		{
			0 => 0f, 
			1 => num8 - 0.075f, 
			2 => num8 + 0.015f, 
			3 => num8 + (1f - num8) * 0.35f, 
			4 => num8 + (1f - num8) * 0.7f, 
			5 => 1f, 
			6 => 1.16f, 
			7 => 1.34f, 
			8 => 1.62f, 
			9 => 1.8f, 
			_ => 2f, 
		};
		if (num9 <= 1f)
		{
			return (W: (num5 + (num6 - num5) * num9) * num2, D: num3 * num7 * MathF.Pow(num9, 0.88f));
		}
		float num10 = num9 - 1f;
		float num11 = ((P_1 == 10) ? 0f : (1f - 0.18f * num10));
		if ((uint)(P_1 - 7) <= 1u)
		{
			num11 -= 0.5f * smethod_2798(0.05f, 0.09f, P_0) * (1f - smethod_2798(1.22f, 1.3f, P_0));
		}
		return (W: (num6 + (-0.5f - num6) * num10) * num2, D: num3 * num7 * num11);
	}

	internal static void smethod_2802(Class603 P_0)
	{
		P_0.method_1520(0.62f, 0.92f);
		Struct252 @struct = default(Struct252);
		@struct.list_1 = P_0.list_1;
		List<float> list = new List<float>();
		for (int i = 0; i <= 134; i++)
		{
			list.Add(0.012f + 1.8414f * (float)i / 134f);
		}
		for (int j = 0; j <= 14; j++)
		{
			list.Add(1.8566f + 0.0934f * (float)j / 14f);
		}
		Struct253 struct2 = default(Struct253);
		for (int k = 0; k + 1 < list.Count; k++)
		{
			struct2.@float = list[k];
			struct2.float_0 = list[k + 1];
			bool flag = struct2.@float < 1.855f && struct2.float_0 > 1.855f;
			float num = (struct2.@float + struct2.float_0) * 0.5f;
			bool flag2 = num > 0.07f && num < 1.26f;
			for (int l = 0; l + 1 < 11; l++)
			{
				Vector4 vector;
				if (flag)
				{
					vector = vector4;
				}
				else
				{
					Vector4 vector2;
					switch (l)
					{
					case 0:
						vector2 = vector4;
						break;
					case 1:
						vector2 = vector4_0;
						break;
					case 2:
					case 3:
					case 4:
						vector2 = vector4_1;
						break;
					case 7:
						if (flag2)
						{
							vector2 = vector4_3;
							break;
						}
						goto default;
					case 6:
					case 8:
						if (flag2)
						{
							vector2 = vector4_4;
							break;
						}
						goto default;
					default:
						vector2 = vector4_2;
						break;
					}
					vector = vector2;
				}
				Vector4 vector3 = vector;
				for (int m = -1; m <= 1; m += 2)
				{
					smethod_2812(l, m, vector3, ref @struct, ref struct2);
				}
			}
		}
		P_0.method_1520(0.9f);
		smethod_2810(@struct.list_1, 0.008f, 0.06f, 6, 18, (float num2) => (W: 0.0365f - 0.06f * (num2 - 0.008f), D: 0.0135f - 0.03f * (num2 - 0.008f)), vector4_5, true);
		smethod_2810(@struct.list_1, 0.016f, 0.02f, 1, 18, (float num2) => (W: 0.0375f, D: 0.0148f), vector4_5, true);
		smethod_2810(@struct.list_1, 0.046f, 0.05f, 1, 18, (float num2) => (W: 0.0355f, D: 0.0138f), vector4_5, true);
	}

	internal static void smethod_2803(Class603 P_0)
	{
		List<Struct316> list_ = P_0.list_1;
		P_0.method_1520(2.6f, 0.24f);
		smethod_2810(list_, 0.01f, 1.94f, 56, 24, (float num15) => (W: 0.043f - 0.0105f * num15 / 2f, D: 0.0215f - 0.0055f * num15 / 2f), vector4_10, false);
		P_0.method_1520(0.9f);
		smethod_2810(list_, 0.008f, 0.034f, 2, 24, smethod_2817(0.003f), vector4_5, true);
		smethod_2810(list_, 0.034f, 0.04f, 1, 24, smethod_2817(0.0045f), vector4_7, true);
		smethod_2810(list_, 1.915f, 2f, 8, 24, delegate(float num16)
		{
			float num15 = smethod_2798(1.97f, 2f, num16);
			float num17 = MathF.Sqrt(MathF.Max(0f, 1f - num15 * num15 * 0.96f));
			return (W: (smethod_2816(num16).W + 0.0035f) * num17, D: (smethod_2816(num16).D + 0.0035f) * num17);
		}, vector4_5, true);
		smethod_2810(list_, 1.906f, 1.915f, 1, 24, smethod_2817(0.0055f), vector4_7, true);
		float[] array = new float[2] { 0.29f, 0.6f };
		foreach (float num2 in array)
		{
			smethod_2810(list_, num2 - 0.015f, num2 + 0.015f, 1, 24, smethod_2817(0.0035f), vector4_7, true);
			smethod_2810(list_, num2 - 0.019f, num2 - 0.014f, 1, 24, smethod_2817(0.0055f), vector4_5, true);
			smethod_2810(list_, num2 + 0.014f, num2 + 0.019f, 1, 24, smethod_2817(0.0055f), vector4_5, true);
		}
		array = new float[2] { 1.12f, 1.46f };
		foreach (float num3 in array)
		{
			for (int num4 = -1; num4 <= 1; num4 += 2)
			{
				for (int num5 = 0; num5 < 3; num5++)
				{
					float x = (float)num5 * 2f * MathF.PI / 3f;
					float num6 = num3 + 0.0125f * MathF.Cos(x);
					float num7 = 0.0125f * MathF.Sin(x);
					var (num8, num9) = smethod_2816(num6);
					MathHelper.smethod_2952(list_, smethod_2797(num6, num7, (float)num4 * num9 * MathF.Sqrt(1f - num7 * num7 / (num8 * num8))), new Vector3(0.0095f, 0.0095f, 0.0022f), 2f, vector4_5, 8, 12);
				}
			}
		}
		P_0.method_1520(0f);
		Vector3[] array2 = new Vector3[85];
		for (int num10 = 0; num10 < array2.Length; num10++)
		{
			float num11 = (float)num10 / 84f;
			float num12 = 0.085f + 0.062f * num11;
			float x2 = num11 * 2f * MathF.PI * 6f;
			var (num13, num14) = smethod_2816(num12);
			array2[num10] = smethod_2797(num12, (num13 + 0.006f) * MathF.Cos(x2), (num14 + 0.006f) * MathF.Sin(x2));
		}
		smethod_2811(list_, vector4_11, 0.0062f, 1, array2);
		MathHelper.smethod_2951(list_, smethod_2797(0.118f, 0.052f, 0f), new Vector3(0.016f, 0.015f, 0.014f), vector4_11, 6, 10);
	}

	internal static (float W, float D) smethod_2804(float P_0)
	{
		float num = 1f - 0.13f * MathF.Sin(MathF.PI * Math.Clamp((0f - P_0) / 0.56f, 0f, 1f));
		return (W: 0.025f * num, D: 0.0178f * num);
	}

	internal static void smethod_2805(Class603 P_0)
	{
		Struct255 @struct = default(Struct255);
		@struct.list_1 = P_0.list_1;
		P_0.method_1520(0f);
		smethod_2810(@struct.list_1, -0.53000003f, -0.04f, 60, 18, smethod_2804, vector4_8, false);
		@struct.random = new Random(5);
		Span<Struct316> span = CollectionsMarshal.AsSpan(@struct.list_1);
		for (int i = 0; i < span.Length; i++)
		{
			span[i].vector3_7 = new Vector3(smethod_2818(ref @struct), smethod_2818(ref @struct), smethod_2818(ref @struct));
		}
		int num = 83;
		Struct256 struct2 = default(Struct256);
		Struct257 struct3 = default(Struct257);
		for (int j = 0; j < 4; j++)
		{
			float num2 = ((j < 2) ? 1f : (-1f));
			float num3 = (float)(j % 2) * MathF.PI + MathF.PI / 2f;
			Vector3 vector = default(Vector3);
			Vector3 vector2 = default(Vector3);
			Vector3 vector3 = default(Vector3);
			struct2.vector3 = default(Vector3);
			for (int k = 0; k <= num; k++)
			{
				struct3.@float = -0.53000003f + 0.49000004f * (float)k / (float)num;
				struct3.float_1 = num3 + num2 * 2f * MathF.PI * (struct3.@float - -0.53000003f) / 0.118f;
				(float, float) tuple = smethod_2804(struct3.@float);
				struct3.float_0 = tuple.Item1;
				struct3.float_2 = tuple.Item2;
				float num4 = 0.0042f + 0.002f * num2 * MathF.Cos((struct3.@float - -0.53000003f) / 0.118f * 2f * MathF.PI);
				struct3.vector3 = Vector3.Normalize(smethod_2796(struct3.@float).Edge * (MathF.Cos(struct3.float_1) / struct3.float_0) + Vector3.UnitZ * (MathF.Sin(struct3.float_1) / struct3.float_2));
				Vector3 vector4 = smethod_2819(-0.0135f, num4 - 0.002f, ref struct3);
				Vector3 vector5 = smethod_2819(0f, num4 + 0.001f, ref struct3);
				Vector3 vector6 = smethod_2819(0.0135f, num4 - 0.002f, ref struct3);
				if (k > 0)
				{
					smethod_2820(vector, vector2, vector4, vector5, 0.7f, 1.45f, ref @struct, ref struct2, ref struct3);
					smethod_2820(vector2, vector3, vector5, vector6, 1.45f, 0.7f, ref @struct, ref struct2, ref struct3);
				}
				Vector3 vector7 = struct3.vector3;
				struct2.vector3 = vector7;
				vector3 = vector6;
				vector2 = vector5;
				vector = vector4;
			}
		}
		P_0.method_1520(0.9f);
		for (int l = -1; l <= 1; l += 2)
		{
			float num5 = -0.53000003f + 0.118f * ((l > 0) ? 1.25f : 2.25f);
			MathHelper.smethod_2952(@struct.list_1, smethod_2797(num5, 0f, (float)l * (smethod_2804(num5).D + 0.0015f)), new Vector3(0.016f, 0.011f, 0.0048f), 2.2f, vector4_5, 8, 12);
		}
		smethod_2810(@struct.list_1, -0.042f, -0.014f, 2, 22, (float num7) => (W: 0.0285f, D: 0.0215f), vector4_7, true);
		smethod_2810(@struct.list_1, -0.044f, -0.038f, 1, 22, (float num7) => (W: 0.0302f, D: 0.0232f), vector4_5, true);
		smethod_2810(@struct.list_1, -0.018f, -0.013f, 1, 22, (float num7) => (W: 0.0302f, D: 0.0232f), vector4_5, true);
		smethod_2810(@struct.list_1, -0.56f, -0.52400005f, 8, 22, delegate(float num8)
		{
			float num7 = 1f - smethod_2798(-0.56f, -0.54f, num8);
			float num9 = MathF.Sqrt(MathF.Max(0f, 1f - num7 * num7 * 0.75f));
			return (W: 0.029f * num9, D: 0.022f * num9);
		}, vector4_7, true);
		smethod_2810(@struct.list_1, -0.52800006f, -0.521f, 1, 22, (float num7) => (W: 0.0302f, D: 0.0232f), vector4_5, true);
		for (int num6 = -1; num6 <= 1; num6 += 2)
		{
			MathHelper.smethod_2952(@struct.list_1, smethod_2797(-0.542f, 0f, (float)num6 * 0.0215f), new Vector3(0.009f, 0.009f, 0.004f), 2f, vector4_5, 8, 12);
		}
	}

	internal static void smethod_2806(Class603 P_0)
	{
		Struct258 @struct = default(Struct258);
		@struct.list_1 = P_0.list_1;
		float[] array = new float[4] { 0.3f, 0.5f, 0.8f, 1f };
		(@struct.vector3, @struct.vector3_1, @struct.vector3_0) = smethod_2796(0f);
		P_0.method_1520(0.45f, 0.95f);
		for (int i = 0; i < 64; i++)
		{
			int num = i + 1;
			for (int j = -1; j <= 1; j += 2)
			{
				for (int k = 0; k < 3; k++)
				{
					if (k != 1 || !smethod_2823(i))
					{
						float num2 = (float)j * ((k == 2) ? 0.0068f : 0.0045f);
						smethod_2824(smethod_2821(i, array[k], num2, ref @struct), smethod_2821(num, array[k], num2, ref @struct), smethod_2821(num, array[k + 1], num2, ref @struct), smethod_2821(i, array[k + 1], num2, ref @struct), @struct.vector3_1 * j, @struct.vector3_1 * j, vector4_6, ref @struct);
					}
				}
			}
			smethod_2824(smethod_2821(i, array[2], -0.0068f, ref @struct), smethod_2821(num, array[2], -0.0068f, ref @struct), smethod_2821(num, array[2], 0.0068f, ref @struct), smethod_2821(i, array[2], 0.0068f, ref @struct), -smethod_2822(i, ref @struct), -smethod_2822(num, ref @struct), vector4_6, ref @struct);
			if (!smethod_2823(i))
			{
				continue;
			}
			smethod_2824(smethod_2821(i, array[1], -0.0045f, ref @struct), smethod_2821(num, array[1], -0.0045f, ref @struct), smethod_2821(num, array[1], 0.0045f, ref @struct), smethod_2821(i, array[1], 0.0045f, ref @struct), smethod_2822(i, ref @struct), smethod_2822(num, ref @struct), vector4_6, ref @struct);
			for (int l = 0; l <= 1; l++)
			{
				if (!smethod_2823((l == 0) ? (i + 64 - 1) : num))
				{
					int num3 = i + l;
					Vector3 vector = Vector3.Normalize(smethod_2821(i + 1 - l, 0.65f, 0f, ref @struct) - smethod_2821(num3, 0.65f, 0f, ref @struct));
					smethod_2824(smethod_2821(num3, array[1], -0.0045f, ref @struct), smethod_2821(num3, array[2], -0.0045f, ref @struct), smethod_2821(num3, array[2], 0.0045f, ref @struct), smethod_2821(num3, array[1], 0.0045f, ref @struct), vector, vector, vector4_6, ref @struct);
				}
			}
		}
		P_0.method_1520(0.9f);
		for (int m = 0; m < 64; m++)
		{
			smethod_2824(smethod_2821(m, 1f, -0.0068f, ref @struct), smethod_2821(m + 1, 1f, -0.0068f, ref @struct), smethod_2821(m + 1, 1f, 0.0068f, ref @struct), smethod_2821(m, 1f, 0.0068f, ref @struct), smethod_2822(m, ref @struct), smethod_2822(m + 1, ref @struct), vector4_5, ref @struct);
		}
		smethod_2810(@struct.list_1, -0.013f, -0.004f, 1, 22, (float num4) => (W: 0.035f, D: 0.0265f), vector4_5, true);
		smethod_2810(@struct.list_1, 0.004f, 0.01f, 1, 22, (float num4) => (W: 0.0395f, D: 0.024f), vector4_5, true);
	}

	internal static void smethod_2807(Class603 P_0, float P_1, float P_2)
	{
		List<Struct316> list_ = P_0.list_1;
		P_0.method_1520(0f);
		float[] array = new float[2] { 0.2f, 0.86f };
		foreach (float num in array)
		{
			smethod_2810(list_, num - 0.012f, num + 0.012f, 2, 20, (float num3) => (W: P_1, D: P_2), vector4_12, true);
		}
		smethod_2811(list_, vector4_11, 0.0105f, 6, smethod_2797(0.2f, 0f, 0.03f), new Vector3(0.175f, 0.005f, -0.15f), new Vector3(0.16f, 0.03f, -0.06f), new Vector3(0.145f, 0.03f, 0.07f), new Vector3(0.115f, -0.035f, 0.143f), new Vector3(-0.045f, -0.27f, 0.15f), new Vector3(-0.19f, -0.48f, 0.143f), new Vector3(-0.252f, -0.56f, 0.06f), new Vector3(-0.252f, -0.575f, -0.08f), new Vector3(-0.225f, -0.56f, -0.155f), smethod_2797(0.86f, 0f, 0.03f));
		P_0.method_1520(0.9f);
		array = new float[2] { 0.2f, 0.86f };
		foreach (float num2 in array)
		{
			MathHelper.smethod_2952(list_, smethod_2797(num2, 0f, 0f - P_2 - 0.0005f), new Vector3(0.013f, 0.013f, 0.004f), 2f, vector4_5, 8, 14);
		}
	}

	internal static void smethod_2808(List<Struct316> P_0, double P_1)
	{
		Vector3 vector = smethod_2797(0.2f, 0.052f, -0.01f);
		for (int i = 0; i < 2; i++)
		{
			float num = 0.1f * (float)Math.Sin(P_1 * 1.7 + (double)i * 0.9);
			float num2 = 0.07f * (float)Math.Sin(P_1 * 1.2 + (double)i * 2.0);
			Vector3 vector2 = Vector3.Normalize(new Vector3(num + ((float)i - 0.5f) * 0.18f, -1f, num2));
			float num3 = 0.105f + 0.045f * (float)i;
			Vector3 vector3 = vector + vector2 * num3;
			smethod_2811(P_0, vector4_11, 0.0058f, 4, vector, vector + Vector3.Lerp(vector2, -Vector3.UnitY, 0.4f) * (num3 * 0.5f), vector3);
			MathHelper.smethod_2951(P_0, vector3, new Vector3(0.0115f), vector4_5, 5, 8);
			Vector3 vector4 = Vector3.Normalize(Vector3.Lerp(vector2, new Vector3(num * 1.8f, -1f, num2 * 1.8f), 0.6f));
			MathHelper.smethod_2966(P_0, new Vector3[4]
			{
				vector3 + vector4 * 0.006f,
				vector3 + vector4 * 0.022f,
				vector3 + vector4 * 0.075f,
				vector3 + vector4 * 0.076f
			}, new float[4] { 0.007f, 0.0115f, 0.0145f, 0.001f }, vector4_11, 9);
		}
	}

	internal static void smethod_2809(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector3 P_6, Vector4 P_7, Vector3 P_8)
	{
		if (!(Vector3.Cross(P_2 - P_1, P_3 - P_1).LengthSquared() < 1E-18f))
		{
			Vector3 vector = Vector3.Normalize(P_4 + P_5 + P_6);
			P_0.Add(new Struct316
			{
				vector3 = P_1,
				vector3_0 = P_2,
				vector3_1 = P_3,
				vector3_2 = (P_1 + P_2 + P_3) / 3f - vector * 0.02f,
				vector3_3 = vector,
				vector3_4 = P_4,
				vector3_5 = P_5,
				vector3_6 = P_6,
				vector3_7 = P_8,
				vector4 = P_7,
				bool_1 = true,
				@float = 0.55f
			});
		}
	}

	internal static void smethod_2810(List<Struct316> P_0, float P_1, float P_2, int P_3, int P_4, Func<float, (float W, float D)> section, Vector4 P_6, bool P_7)
	{
		Vector3[,] array = new Vector3[P_3 + 1, P_4];
		Vector3[,] array2 = new Vector3[P_3 + 1, P_4];
		for (int i = 0; i <= P_3; i++)
		{
			float num = P_1 + (P_2 - P_1) * (float)i / (float)P_3;
			float num2 = MathF.Min(0.002f, (P_2 - P_1) * 0.2f);
			(float, float) tuple = section(num);
			float item = tuple.Item1;
			float item2 = tuple.Item2;
			float num3 = MathF.Max(P_1, num - num2);
			float num4 = MathF.Min(P_2, num + num2);
			float num5 = (section(num4).Item1 - section(num3).Item1) / (num4 - num3);
			(Vector3 At, Vector3 Along, Vector3 Edge) tuple2 = smethod_2796(num);
			Vector3 item3 = tuple2.Along;
			Vector3 item4 = tuple2.Edge;
			for (int j = 0; j < P_4; j++)
			{
				float x = MathF.PI * 2f * (float)j / (float)P_4;
				float num6 = MathF.Cos(x);
				float num7 = MathF.Sin(x);
				array[i, j] = smethod_2797(num, item * num6, item2 * num7);
				array2[i, j] = Vector3.Normalize(Vector3.Normalize(item4 * (num6 / item) + Vector3.UnitZ * (num7 / item2)) - item3 * num5);
			}
		}
		for (int k = 0; k < P_3; k++)
		{
			for (int l = 0; l < P_4; l++)
			{
				int num8 = (l + 1) % P_4;
				smethod_2809(P_0, array[k, l], array[k, num8], array[k + 1, num8], array2[k, l], array2[k, num8], array2[k + 1, num8], P_6, default(Vector3));
				smethod_2809(P_0, array[k, l], array[k + 1, num8], array[k + 1, l], array2[k, l], array2[k + 1, num8], array2[k + 1, l], P_6, default(Vector3));
			}
		}
		if (!P_7)
		{
			return;
		}
		for (int m = 0; m <= 1; m++)
		{
			int num9 = m * P_3;
			(Vector3 At, Vector3 Along, Vector3 Edge) tuple3 = smethod_2796((m == 0) ? P_1 : P_2);
			Vector3 item5 = tuple3.At;
			Vector3 item6 = tuple3.Along;
			Vector3 vector = ((m == 0) ? (-item6) : item6);
			for (int n = 0; n < P_4; n++)
			{
				smethod_2809(P_0, item5, array[num9, n], array[num9, (n + 1) % P_4], vector, vector, vector, P_6, default(Vector3));
			}
		}
	}

	internal static void smethod_2811(List<Struct316> P_0, Vector4 P_1, float P_2, int P_3, params Vector3[] points)
	{
		float[] array = new float[points.Length];
		Array.Fill(array, P_2);
		if (P_3 > 1)
		{
			(points, array) = MathHelper.smethod_2929(points, array, P_3);
		}
		MathHelper.smethod_2966(P_0, points, array, P_1, 6);
	}

	[CompilerGenerated]
	internal static void smethod_2812(int P_0, int P_1, Vector4 P_2, ref Struct252 P_3, ref Struct253 P_4)
	{
		Struct254 @struct = default(Struct254);
		@struct.@int = P_1;
		@struct.int_0 = P_0;
		Vector3 vector = smethod_2814(P_4.@float, ref @struct);
		Vector3 vector2 = smethod_2814(P_4.float_0, ref @struct);
		float x = smethod_2815(P_4.@float, @struct.int_0, ref @struct);
		float z = smethod_2815(P_4.@float, @struct.int_0 + 1, ref @struct);
		float y = smethod_2815(P_4.float_0, @struct.int_0, ref @struct);
		float num = smethod_2815(P_4.float_0, @struct.int_0 + 1, ref @struct);
		smethod_2809(P_3.list_1, smethod_2813(P_4.@float, @struct.int_0, ref @struct), smethod_2813(P_4.float_0, @struct.int_0, ref @struct), smethod_2813(P_4.float_0, @struct.int_0 + 1, ref @struct), vector, vector2, vector2, P_2, new Vector3(x, y, num));
		smethod_2809(P_3.list_1, smethod_2813(P_4.@float, @struct.int_0, ref @struct), smethod_2813(P_4.float_0, @struct.int_0 + 1, ref @struct), smethod_2813(P_4.@float, @struct.int_0 + 1, ref @struct), vector, vector2, vector, P_2, new Vector3(x, num, z));
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2813(float P_0, int P_1, ref Struct254 P_2)
	{
		var (num, num2) = smethod_2801(P_0, P_1);
		return smethod_2797(P_0, num, num2 * (float)P_2.@int);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2814(float P_0, ref Struct254 P_1)
	{
		Vector3 value = Vector3.Cross(smethod_2796(P_0).Along, smethod_2813(P_0, P_1.int_0 + 1, ref P_1) - smethod_2813(P_0, P_1.int_0, ref P_1));
		if (value.LengthSquared() < 1E-14f)
		{
			return Vector3.UnitZ * P_1.@int;
		}
		value = Vector3.Normalize(value);
		if (!(value.Z * (float)P_1.@int < 0f))
		{
			return value;
		}
		return -value;
	}

	[CompilerGenerated]
	internal static float smethod_2815(float P_0, int P_1, ref Struct254 P_2)
	{
		if (P_2.int_0 < 2 || P_2.int_0 > 4)
		{
			if (P_2.int_0 != 1 || P_1 != 1)
			{
				if (P_1 != 0)
				{
					return 1f;
				}
				return 1.06f;
			}
			return 1.16f + 0.06f * MathF.Sin(P_0 * 211f);
		}
		return 1f + 0.055f * MathF.Sin(P_0 * 61f + (float)P_1 * 1.9f + 2.5f * MathF.Sin(P_0 * 17f + (float)P_1)) + 0.04f * MathF.Sin(P_0 * 143f - (float)P_1 * 2.7f);
	}

	[CompilerGenerated]
	internal static (float W, float D) smethod_2816(float P_0)
	{
		return (W: 0.043f - 0.0105f * P_0 / 2f, D: 0.0215f - 0.0055f * P_0 / 2f);
	}

	[CompilerGenerated]
	internal static Func<float, (float, float)> smethod_2817(float P_0)
	{
		return (float num) => (smethod_2816(num).W + P_0, smethod_2816(num).D + P_0);
	}

	[CompilerGenerated]
	internal static float smethod_2818(ref Struct255 P_0)
	{
		return 0.8f + 0.35f * (float)P_0.random.NextDouble();
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2819(float P_0, float P_1, ref Struct257 P_2)
	{
		return smethod_2797(Math.Clamp(P_2.@float + P_0, -0.53000003f, -0.04f), (P_2.float_0 + P_1) * MathF.Cos(P_2.float_1), (P_2.float_2 + P_1) * MathF.Sin(P_2.float_1));
	}

	[CompilerGenerated]
	internal static void smethod_2820(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, float P_4, float P_5, ref Struct255 P_6, ref Struct256 P_7, ref Struct257 P_8)
	{
		smethod_2809(P_6.list_1, P_0, P_2, P_3, P_7.vector3, P_8.vector3, P_8.vector3, vector4_9, new Vector3(P_4, P_4, P_5));
		smethod_2809(P_6.list_1, P_0, P_3, P_1, P_7.vector3, P_8.vector3, P_7.vector3, vector4_9, new Vector3(P_4, P_5, P_5));
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2821(int P_0, float P_1, float P_2, ref Struct258 P_3)
	{
		float num = MathF.PI * 2f * (float)P_0 / 64f;
		float num2 = 0.092f * (0.925f + 0.075f * MathF.Cos(4f * num));
		return P_3.vector3 + (P_3.vector3_0 * MathF.Cos(num) + Vector3.UnitZ * MathF.Sin(num) * 0.95f) * (num2 * P_1) + P_3.vector3_1 * P_2;
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2822(int P_0, ref Struct258 P_1)
	{
		return Vector3.Normalize(smethod_2821(P_0, 1f, 0f, ref P_1) - P_1.vector3);
	}

	[CompilerGenerated]
	internal static bool smethod_2823(int P_0)
	{
		int num = (P_0 + 8) % 16;
		if (num >= 2 && num < 14 && num != 7)
		{
			return num != 8;
		}
		return false;
	}

	[CompilerGenerated]
	internal static void smethod_2824(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, Vector4 P_6, ref Struct258 P_7)
	{
		smethod_2809(P_7.list_1, P_0, P_1, P_2, P_4, P_5, P_5, P_6, default(Vector3));
		smethod_2809(P_7.list_1, P_0, P_2, P_3, P_4, P_5, P_4, P_6, default(Vector3));
	}
}
