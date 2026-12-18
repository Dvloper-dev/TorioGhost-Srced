using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;

namespace ns2;

internal static class Class579
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class580
	{
		public static readonly Class580 class580 = new Class580();

		public static Func<Vector3, Vector3> func_2;

		public static Func<Vector3, Vector3> func_2_0;

		public static Func<Vector3, Vector3> func_2_1;

		public static Func<Vector3, Vector3> func_2_2;

		public static Func<Vector3, Vector3> func_2_3;

		internal Vector3 method_1492(Vector3 P_0)
		{
			return P_0;
		}

		internal Vector3 method_1493(Vector3 P_0)
		{
			return P_0;
		}

		internal Vector3 method_1494(Vector3 P_0)
		{
			return P_0;
		}

		internal Vector3 method_1495(Vector3 P_0)
		{
			return P_0;
		}

		internal Vector3 method_1496(Vector3 P_0)
		{
			return P_0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class581
	{
		public float @float;

		public Enum27 enum27;

		public float float_0;

		internal void method_1497(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			Vector3 vector = new Vector3(0f, @float, 0f);
			if (enum27 == Enum27.enum27)
			{
				Color color = Class637.smethod_3014();
				Vector4 vector2 = new Vector4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, 1f);
				Vector4 vector3 = Class578.smethod_2663(vector2, 28f);
				vector3 = new Vector4(vector3.X + (1f - vector3.X) * 0.42f, vector3.Y + (1f - vector3.Y) * 0.42f, vector3.Z + (1f - vector3.Z) * 0.42f, 0.53f);
				Vector4 vector4 = Class578.smethod_2663(vector2, -12f) * 0.86f;
				vector4.W = 0.75f;
				MathHelper.smethod_2968(P_0, vector + new Vector3(0f, 0.1f, 0f), 0.65f * float_0, 0.3f, vector3, vector4, 40, 9);
			}
			else
			{
				list_1_0.Clear();
				MathHelper.smethod_2924((P_2 - vector) / float_0);
				if (MathHelper.smethod_2948(enum27, list_1_0, P_1, @float, float_0))
				{
					MathHelper.smethod_2941(list_1_0, 0, list_1_0.Count, Matrix4x4.CreateScale(float_0) * Matrix4x4.CreateTranslation(vector));
					P_0.AddRange(list_1_0);
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class582
	{
		public Enum22 enum22;

		internal void method_1498(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			Class608.smethod_2844(P_0, P_1, enum22);
		}
	}

	[CompilerGenerated]
	internal sealed class Class583
	{
		public Enum20 enum20;

		internal void method_1499(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			list_1.Clear();
			if (enum20 == Enum20.enum20_0)
			{
				Class595.smethod_2727(P_0, list_1, P_1, 0f, false, vector3, Matrix4x4.Identity, Class580.class580.method_1492, false);
			}
			else if (enum20 == Enum20.enum20_1)
			{
				Class589.smethod_2693(P_0, P_1, 0f, false, vector3, Matrix4x4.Identity, Class580.class580.method_1493, false);
			}
			else if (enum20 == Enum20.enum20_2)
			{
				Class593.smethod_2713(P_0, list_1, P_1, 0f, false, vector3, Matrix4x4.Identity, Class580.class580.method_1494, false);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class584
	{
		public Enum21 enum21;

		internal void method_1500(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			Class602.smethod_2794(P_0, enum21, P_1, vector3, Matrix4x4.Identity, P_2);
		}
	}

	[CompilerGenerated]
	internal sealed class Class585
	{
		public Enum28 enum28;

		internal void method_1501(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			Class657.smethod_3113(P_0, P_1, enum28, vector3, Matrix4x4.Identity, Class588.smethod_2689(StringDecryptor.Decode_1410()));
		}
	}

	[CompilerGenerated]
	internal sealed class Class586
	{
		public Enum26 enum26;

		internal void method_1502(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			int count = P_0.Count;
			Class640.smethod_3035(P_0, enum26, P_1, P_2 - vector3);
			MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateTranslation(vector3));
		}
	}

	[CompilerGenerated]
	internal sealed class Class587
	{
		public Enum23 enum23;

		internal void method_1503(List<Struct316> P_0, double P_1, Vector3 P_2)
		{
			for (int i = 0; i < 6; i++)
			{
				bool flag = i % 2 == 0;
				Vector3 vector = new Vector3(flag ? (-0.12f) : 0.12f, 0.012f, 0.25f + 0.32f * (float)i);
				Class623.smethod_2900(P_0, enum23, vector, Matrix4x4.Identity, 0.9f - 0.1f * (float)i, flag);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct223
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct224
	{
		public List<Struct316> list_1;
	}

	internal static readonly Vector4 vector4 = new Vector4(0.36f, 0.38f, 0.46f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.3f, 0.32f, 0.4f, 1f);

	internal static readonly Vector4 vector4_1 = new Vector4(0.33f, 0.35f, 0.43f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.25f, 0.27f, 0.34f, 1f);

	internal static readonly Vector4 vector4_3 = new Vector4(0.95f, 0.45f, 0.65f, 0.55f);

	public static readonly Vector3 vector3 = new Vector3(0f, 1.40625f, 0f);

	internal static readonly List<Struct228> list_1 = new List<Struct228>();

	internal const float @float = 0.35f;

	internal static readonly List<Struct316> list_1_0 = new List<Struct316>(8192);

	internal static readonly Vector4 vector4_4 = new Vector4(0.95f, 0.35f, 0.62f, 1f);

	internal static readonly Vector4 vector4_5 = new Vector4(0.35f, 0.85f, 1f, 1f);

	public static void smethod_2664(List<Struct316> P_0)
	{
		Struct224 @struct = default(Struct224);
		@struct.list_1 = P_0;
		smethod_2686(-4f, 4f, 24f, 32f, -4f, 4f, vector4, ref @struct);
		smethod_2686(-4f, 4f, 12f, 24f, -2f, 2f, vector4_0, ref @struct);
		smethod_2686(-8f, -4f, 12f, 24f, -2f, 2f, vector4_1, ref @struct);
		smethod_2686(4f, 8f, 12f, 24f, -2f, 2f, vector4_1, ref @struct);
		smethod_2686(-4f, 0f, 0f, 12f, -2f, 2f, vector4_2, ref @struct);
		smethod_2686(0f, 4f, 0f, 12f, -2f, 2f, vector4_2, ref @struct);
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2665(Enum27 P_0, float P_1, float P_2)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector4)
		{
			Vector3 vector = new Vector3(0f, P_1, 0f);
			if (P_0 == Enum27.enum27)
			{
				Color color = Class637.smethod_3014();
				Vector4 obj = new Vector4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, 1f);
				Vector4 vector2 = Class578.smethod_2663(obj, 28f);
				vector2 = new Vector4(vector2.X + (1f - vector2.X) * 0.42f, vector2.Y + (1f - vector2.Y) * 0.42f, vector2.Z + (1f - vector2.Z) * 0.42f, 0.53f);
				Vector4 vector3 = Class578.smethod_2663(obj, -12f) * 0.86f;
				vector3.W = 0.75f;
				MathHelper.smethod_2968(list, vector + new Vector3(0f, 0.1f, 0f), 0.65f * P_2, 0.3f, vector2, vector3, 40, 9);
			}
			else
			{
				list_1_0.Clear();
				MathHelper.smethod_2924((vector4 - vector) / P_2);
				if (MathHelper.smethod_2948(P_0, list_1_0, num, P_1, P_2))
				{
					MathHelper.smethod_2941(list_1_0, 0, list_1_0.Count, Matrix4x4.CreateScale(P_2) * Matrix4x4.CreateTranslation(vector));
					list.AddRange(list_1_0);
				}
			}
		};
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2666(Enum22 P_0)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector)
		{
			Class608.smethod_2844(list, num, P_0);
		};
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2667(Enum20 P_0)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector)
		{
			list_1.Clear();
			if (P_0 == Enum20.enum20_0)
			{
				Class595.smethod_2727(list, list_1, num, 0f, false, vector3, Matrix4x4.Identity, Class580.class580.method_1492, false);
			}
			else if (P_0 == Enum20.enum20_1)
			{
				Class589.smethod_2693(list, num, 0f, false, vector3, Matrix4x4.Identity, Class580.class580.method_1493, false);
			}
			else if (P_0 == Enum20.enum20_2)
			{
				Class593.smethod_2713(list, list_1, num, 0f, false, vector3, Matrix4x4.Identity, Class580.class580.method_1494, false);
			}
		};
	}

	public static void smethod_2668(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class599.smethod_2746(P_0, P_1, vector3, Matrix4x4.Identity, (Vector3 result) => result, P_2, false);
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2669(Enum21 P_0)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector)
		{
			Class602.smethod_2794(list, P_0, num, vector3, Matrix4x4.Identity, vector);
		};
	}

	public static void smethod_2670(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class592.smethod_2709(P_0, P_1, 0f, 0f, 0f, vector3, Matrix4x4.Identity, P_2, false);
	}

	public static void smethod_2671(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class601.smethod_2773(P_0, P_1, true, vector3, Matrix4x4.Identity, (Vector3 result) => result, P_2, false);
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2672(Enum28 P_0)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector)
		{
			Class657.smethod_3113(list, num, P_0, vector3, Matrix4x4.Identity, Class588.smethod_2689(StringDecryptor.Decode_1410()));
		};
	}

	public static void smethod_2673(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class658.smethod_3118(P_0, P_1, vector3, Matrix4x4.Identity, Class588.smethod_2689(StringDecryptor.Decode_1406()));
	}

	public static void smethod_2674(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		int count = P_0.Count;
		Vector3 vector = new Vector3(Class588.smethod_2689(StringDecryptor.Decode_1407()) ? (-0.8f) : 0.8f, 0f, 0.15f);
		bool flag = P_1 % 6.0 > 3.0;
		MathHelper.smethod_2924((P_2 - vector) / 1.5f);
		MathHelper.smethod_2926(P_0, P_1, (float)(P_1 * 7.0), 1f, flag, 0f);
		MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateScale(1.5f) * Matrix4x4.CreateTranslation(vector));
	}

	public static void smethod_2675(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class652.smethod_3094(P_0, P_1, vector3, Matrix4x4.Identity, Class588.smethod_2689(StringDecryptor.Decode_1408()), P_2, true);
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2676(Enum26 P_0)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector)
		{
			int count = list.Count;
			Class640.smethod_3035(list, P_0, num, vector - vector3);
			MathHelper.smethod_2941(list, count, list.Count, Matrix4x4.CreateTranslation(vector3));
		};
	}

	public static Action<List<Struct316>, double, Vector3> smethod_2677(Enum23 P_0)
	{
		return delegate(List<Struct316> list, double num, Vector3 vector2)
		{
			for (int i = 0; i < 6; i++)
			{
				bool flag = i % 2 == 0;
				Vector3 vector = new Vector3(flag ? (-0.12f) : 0.12f, 0.012f, 0.25f + 0.32f * (float)i);
				Class623.smethod_2900(list, P_0, vector, Matrix4x4.Identity, 0.9f - 0.1f * (float)i, flag);
			}
		};
	}

	public static void smethod_2678(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class625.smethod_2911(P_0, P_1, 1f);
	}

	public static void smethod_2679(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		float num = 0.066955194f;
		for (int i = 0; i < 32; i++)
		{
			float x = (float)i * MathF.PI * 2f / 32f;
			Vector3 vector = new Vector3(MathF.Cos(x), 0f, MathF.Sin(x));
			Vector3 vector2 = new Vector3(0f - vector.Z, 0f, vector.X);
			Vector4 vector3 = Vector4.Lerp(vector4_4, vector4_5, 0.5f + 0.5f * MathF.Sin(x));
			Class591.smethod_2706(P_0, vector * 0.62f + new Vector3(0f, 0.015f, 0f), vector2, Vector3.UnitY, vector, num, 0.012f, 0.035f, vector3);
		}
	}

	internal static Vector4 smethod_2680()
	{
		Color color = Class259.smethod_1404();
		return new Vector4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, 1f);
	}

	public static void smethod_2681(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Vector4 vector = smethod_2680();
		for (int i = 0; i < 28; i++)
		{
			float num = (float)i / 28f;
			float num2 = (float)(i + 1) / 28f;
			Vector3 vector2 = smethod_2687(num);
			Vector3 vector3 = smethod_2687(num2);
			Vector3 vector4 = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, vector3 - vector2));
			float num3 = 0.07f * (1f - 0.85f * num);
			float num4 = 0.07f * (1f - 0.85f * num2);
			Vector4 vector5 = vector * new Vector4(1f, 1f, 1f, 1f - 0.7f * num);
			Class591.smethod_2704(P_0, vector2 - vector4 * num3, vector2 + vector4 * num3, vector3 + vector4 * num4, Vector3.UnitY, vector5, false);
			Class591.smethod_2704(P_0, vector2 - vector4 * num3, vector3 + vector4 * num4, vector3 - vector4 * num4, Vector3.UnitY, vector5, false);
		}
	}

	public static void smethod_2682(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Vector4 vector = smethod_2680();
		Vector3 vector2 = new Vector3(0.05f, 1.3f, 0.45f);
		(Vector3, float, bool)[] array = new(Vector3, float, bool)[7]
		{
			(new Vector3(0f, 0f, 0f), 0.11f, false),
			(new Vector3(-0.24f, 0.16f, 0.06f), 0.07f, false),
			(new Vector3(0.26f, 0.12f, 0.02f), 0.08f, false),
			(new Vector3(0.18f, -0.2f, 0.08f), 0.06f, false),
			(new Vector3(-0.2f, -0.16f, 0.04f), 0.07f, false),
			(new Vector3(0.02f, 0.28f, 0.05f), 0.05f, false),
			(new Vector3(-0.06f, 0.02f, 0.02f), 0.19f, true)
		};
		Struct223 @struct = default(Struct223);
		for (int i = 0; i < array.Length; i++)
		{
			(Vector3, float, bool) tuple = array[i];
			Vector3 item = tuple.Item1;
			float item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			@struct.vector3 = vector2 + item;
			Vector3 vector3 = Vector3.Normalize(P_2 - @struct.vector3);
			@struct.vector3_0 = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, vector3));
			@struct.vector3_1 = Vector3.Cross(vector3, @struct.vector3_0);
			if (item3)
			{
				for (int j = 0; j < 28; j++)
				{
					float num = (float)j * MathF.PI * 2f / 28f;
					float num2 = (float)(j + 1) * MathF.PI * 2f / 28f;
					Vector4 vector4 = vector * new Vector4(1f, 1f, 1f, 0.8f);
					Class591.smethod_2704(P_0, smethod_2688(num, item2, ref @struct), smethod_2688(num2, item2, ref @struct), smethod_2688(num2, item2 * 0.82f, ref @struct), vector3, vector4, false);
					Class591.smethod_2704(P_0, smethod_2688(num, item2, ref @struct), smethod_2688(num2, item2 * 0.82f, ref @struct), smethod_2688(num, item2 * 0.82f, ref @struct), vector3, vector4, false);
				}
				continue;
			}
			List<Vector3> list = new List<Vector3> { @struct.vector3 };
			for (int k = 0; k <= 10; k++)
			{
				float x = MathF.PI / 2f + (float)k * MathF.PI / 5f;
				float num3 = ((k % 2 == 0) ? item2 : (item2 * 0.42f));
				list.Add(@struct.vector3 + (@struct.vector3_0 * MathF.Cos(x) + @struct.vector3_1 * MathF.Sin(x)) * num3);
			}
			Class591.smethod_2705(P_0, list, vector3, vector, false);
		}
	}

	public static void smethod_2683(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		Class620.smethod_2885(P_0, P_1);
	}

	public static void smethod_2684(List<Struct316> P_0, double P_1, Vector3 P_2)
	{
		int count = P_0.Count;
		bool num = Class588.smethod_2689(StringDecryptor.Decode_1409());
		Vector3 vector = P_2 - vector3;
		MathHelper.smethod_2924(num ? (vector * new Vector3(-1f, 1f, 1f)) : vector);
		MathHelper.smethod_2925(P_0, P_1);
		Matrix4x4 matrix4x = (num ? Matrix4x4.CreateScale(-1f, 1f, 1f) : Matrix4x4.Identity);
		MathHelper.smethod_2941(P_0, count, P_0.Count, matrix4x * Matrix4x4.CreateTranslation(vector3));
	}

	public unsafe static void smethod_2685(Action<List<Struct316>, double, Vector3> P_0, Enum19 P_1, double P_2, float P_3, WriteableBitmap P_4, List<Struct316> P_5, List<Struct294> P_6, float P_7 = 1f, double? P_8 = null, float P_9 = 0.35f)
	{
		RenderHelper.Struct318 place = new RenderHelper.Struct318(Vector3.Zero, 0f, 1f);
		object obj = P_1 switch
		{
			Enum19.enum19 => (new Vector3(0f, 1.9f, 0f), 1.85f, 14f), 
			Enum19.enum19_0 => (new Vector3(0f, 1.45f, 0f), 2.1f, 12f), 
			_ => (new Vector3(0f, 0.98f, 0f), 3.6f, 10f), 
		};
		Vector3 item = ((ValueTuple<Vector3, float, float>*)(&obj))->Item1;
		float item2 = ((ValueTuple<Vector3, float, float>*)(&obj))->Item2;
		float num = ((ValueTuple<Vector3, float, float>*)(&obj))->Item3 * (MathF.PI / 180f);
		item2 /= Math.Clamp(P_7, 0.4f, 4f);
		double num2 = (P_8 ?? (P_2 * 0.55 + (double)P_3)) + Math.PI;
		Vector3 obj2 = place.method_1787(item);
		Vector3 vector = obj2 + new Vector3((float)(Math.Sin(num2) * Math.Cos(num)), MathF.Sin(num), (float)(Math.Cos(num2) * Math.Cos(num))) * item2;
		Vector3 vector2 = Vector3.Normalize(obj2 - vector);
		float num3 = (float)(Math.Atan2(0f - vector2.X, vector2.Z) * (180.0 / Math.PI));
		float num4 = (float)((0.0 - Math.Asin(vector2.Y)) * (180.0 / Math.PI));
		Struct315 f = new Struct315
		{
			@int = 1,
			@float = num3,
			float_0 = num4,
			float_2 = float.NaN,
			float_3 = float.NaN,
			double_0 = vector.X,
			double_1 = vector.Y,
			double_2 = vector.Z,
			float_4 = num3,
			float_5 = num4,
			float_6 = 34f,
			double_8 = 1.0,
			double_6 = P_4.PixelWidth,
			double_7 = P_4.PixelHeight
		};
		P_5.Clear();
		P_6.Clear();
		smethod_2664(P_5);
		float num5 = MathHelper.smethod_2958();
		MathHelper.smethod_2959(P_9);
		try
		{
			P_0(P_5, P_2, place.method_1789(vector));
		}
		finally
		{
			MathHelper.smethod_2959(num5);
		}
		RenderHelper.smethod_3278(P_5, in place, in f, P_6);
		Class682.smethod_3240(P_6, P_4);
	}

	[CompilerGenerated]
	internal static void smethod_2686(float P_0, float P_1, float P_2, float P_3, float P_4, float P_5, Vector4 P_6, ref Struct224 P_7)
	{
		Class591.smethod_2706(P_7.list_1, new Vector3((P_0 + P_1) * 0.5f, (P_2 + P_3) * 0.5f, (P_4 + P_5) * 0.5f) * 0.05859375f, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, (P_1 - P_0) * 0.5f * 0.05859375f, (P_3 - P_2) * 0.5f * 0.05859375f, (P_5 - P_4) * 0.5f * 0.05859375f, P_6);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2687(float P_0)
	{
		return new Vector3(-0.55f * MathF.Sin(P_0 * MathF.PI * 0.9f), 0.03f, -0.1f - 1.9f * P_0);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2688(float P_0, float P_1, ref Struct223 P_2)
	{
		return P_2.vector3 + (P_2.vector3_0 * MathF.Cos(P_0) + P_2.vector3_1 * MathF.Sin(P_0)) * P_1;
	}
}
