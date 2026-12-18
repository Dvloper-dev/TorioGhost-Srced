using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Cosmetics;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns1;
using ns12;
using ns3;
using ns4;

namespace ns2;

internal static class Class608
{
	internal struct Struct260 : IEquatable<Struct260>
	{
		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal int int_0;

		[CompilerGenerated]
		internal int int_1;

		[CompilerGenerated]
		internal int int_2;

		[CompilerGenerated]
		internal Vector4 vector4;

		[CompilerGenerated]
		internal Vector4 vector4_0;

		[CompilerGenerated]
		internal int int_3;

		[CompilerGenerated]
		internal int int_4;

		public Struct260(string P_0, int P_1, int P_2, int P_3, int P_4, Vector4 P_5, Vector4 P_6, int P_7 = 1, int P_8 = 80)
		{
			@string = P_0;
			@int = P_1;
			int_0 = P_2;
			int_1 = P_3;
			int_2 = P_4;
			vector4 = P_5;
			vector4_0 = P_6;
			int_3 = P_7;
			int_4 = P_8;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1570()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1571(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1572()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1573(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1574()
		{
			return int_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1575(int P_0)
		{
			int_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1576()
		{
			return int_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1577(int P_0)
		{
			int_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1578()
		{
			return int_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1579(int P_0)
		{
			int_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector4 method_1580()
		{
			return vector4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1581(Vector4 P_0)
		{
			vector4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector4 method_1582()
		{
			return vector4_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1583(Vector4 P_0)
		{
			vector4_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1584()
		{
			return int_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1585(int P_0)
		{
			int_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1586()
		{
			return int_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1587(int P_0)
		{
			int_4 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3666());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1588(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1588(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3667());
			P_0.Append((object?)method_1570());
			P_0.Append(StringDecryptor.Decode_3668());
			P_0.Append(method_1572().ToString());
			P_0.Append(StringDecryptor.Decode_3669());
			P_0.Append(method_1574().ToString());
			P_0.Append(StringDecryptor.Decode_3670());
			P_0.Append(method_1576().ToString());
			P_0.Append(StringDecryptor.Decode_3671());
			P_0.Append(method_1578().ToString());
			P_0.Append(StringDecryptor.Decode_3672());
			P_0.Append(method_1580().ToString());
			P_0.Append(StringDecryptor.Decode_3673());
			P_0.Append(method_1582().ToString());
			P_0.Append(StringDecryptor.Decode_3674());
			P_0.Append(method_1584().ToString());
			P_0.Append(StringDecryptor.Decode_3675());
			P_0.Append(method_1586().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct260 P_0, Struct260 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct260 P_0, Struct260 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((((EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_1)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_2)) * -1521134295 + EqualityComparer<Vector4>.Default.GetHashCode(vector4)) * -1521134295 + EqualityComparer<Vector4>.Default.GetHashCode(vector4_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_3)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_4);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct260)
			{
				return Equals((Struct260)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct260 P_0)
		{
			if (EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0) && EqualityComparer<int>.Default.Equals(int_1, P_0.int_1) && EqualityComparer<int>.Default.Equals(int_2, P_0.int_2) && EqualityComparer<Vector4>.Default.Equals(vector4, P_0.vector4) && EqualityComparer<Vector4>.Default.Equals(vector4_0, P_0.vector4_0) && EqualityComparer<int>.Default.Equals(int_3, P_0.int_3))
			{
				return EqualityComparer<int>.Default.Equals(int_4, P_0.int_4);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1589(out string P_0, out int P_1, out int P_2, out int P_3, out int P_4, out Vector4 P_5, out Vector4 P_6, out int P_7, out int P_8)
		{
			P_0 = method_1570();
			P_1 = method_1572();
			P_2 = method_1574();
			P_3 = method_1576();
			P_4 = method_1578();
			P_5 = method_1580();
			P_6 = method_1582();
			P_7 = method_1584();
			P_8 = method_1586();
		}
	}

	internal sealed class Class609
	{
		public Class691[] array;

		public double[] array_0;

		public double @double;

		public Class609(Class691[] P_0, double[] P_1)
		{
			array = P_0;
			array_0 = P_1;
			foreach (double num in P_1)
			{
				@double += num;
			}
		}

		public Class691 method_1590(double P_0)
		{
			if (array.Length == 1 || @double <= 0.0)
			{
				return array[0];
			}
			double num = P_0 % @double;
			for (int i = 0; i < array.Length; i++)
			{
				if (num < array_0[i])
				{
					return array[i];
				}
				num -= array_0[i];
			}
			return array[^1];
		}
	}

	internal delegate void Delegate0(byte[] P_0, int P_1, int P_2, int P_3, int P_4, double P_5);

	[CompilerGenerated]
	internal sealed class Class610
	{
		public int @int;

		internal void method_1591()
		{
			try
			{
				smethod_2858(@int);
			}
			finally
			{
				Volatile.Write(ref array_8[@int], 0);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class611
	{
		public int @int;

		public Struct260 struct260;

		public int int_0;

		public int int_1;

		public List<Class691> list_1;

		public List<double> list_1_0;

		internal void method_1592(byte[] P_0, int P_1, int P_2, int P_3, int P_4, double P_5)
		{
			if (P_3 == 0)
			{
				@int = Math.Min((P_4 > 4) ? 240 : 480, struct260.method_1576());
				int_0 = @int * 768 / 480;
				int_1 = ((P_4 <= 40) ? 1 : 2);
			}
			if (P_3 % int_1 == 0)
			{
				list_1.Add(smethod_2863(P_0, P_1, P_2, in struct260, @int, int_0));
				list_1_0.Add(P_5);
			}
			else
			{
				List<double> list = list_1_0;
				list[list.Count - 1] += P_5;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct261
	{
		public int @int;

		public int int_0;

		public byte[] array;
	}

	[CompilerGenerated]
	internal sealed class Class612
	{
		public RenderHelper.Struct318 struct318;

		public double @double;

		public float @float;

		public bool @bool;

		public Vector3 vector3;

		public Matrix4x4 matrix4x4;

		public Func<Vector3, Vector3> func_2;

		public Vector3 vector3_0;

		public Struct259 struct259;

		public bool bool_0;

		public Vector3 vector3_1;

		public Matrix4x4 matrix4x4_0;

		public Vector3 vector3_2;

		internal Vector3 method_1593(Vector3 P_0)
		{
			return struct318.method_1787(P_0);
		}

		internal void method_1594()
		{
			Class595.smethod_2727(list_1, list_1_2, @double, @float, @bool, vector3, matrix4x4, func_2);
			Class595.smethod_2738(list_1_3);
		}

		internal void method_1595()
		{
			Class589.smethod_2693(list_1, @double, @float, @bool, vector3, matrix4x4, func_2);
			Class589.smethod_2698(list_1_3);
		}

		internal void method_1596()
		{
			Class593.smethod_2713(list_1, list_1_2, @double, @float, @bool, vector3, matrix4x4, func_2);
			Class593.smethod_2721(list_1_3);
		}

		internal void method_1597()
		{
			Class599.smethod_2746(list_1, @double, vector3, matrix4x4, func_2, vector3_0);
			Class599.smethod_2762(list_1_3);
		}

		internal void method_1598()
		{
			Class602.smethod_2794(list_1, struct259.method_1566(), @double, vector3, matrix4x4, vector3_0);
		}

		internal void method_1599()
		{
			Class592.smethod_2709(list_1, @double, @float, float_5, Class608.vector3_1.Y, vector3, matrix4x4, vector3_0);
		}

		internal void method_1600()
		{
			Class601.smethod_2773(list_1, @double, @bool, vector3, matrix4x4, func_2, vector3_0);
			Class601.smethod_2783(list_1_3);
		}

		internal void method_1601()
		{
			int count = list_1.Count;
			bool num = Class588.smethod_2689(StringDecryptor.Decode_1409());
			Matrix4x4 matrix4x = (num ? Matrix4x4.CreateScale(-1f, 1f, 1f) : Matrix4x4.Identity);
			Vector3 vector = Vector3.TransformNormal(vector3_0 - vector3, Matrix4x4.Transpose(matrix4x4));
			MathHelper.smethod_2924(num ? (vector * new Vector3(-1f, 1f, 1f)) : vector);
			MathHelper.smethod_2925(list_1, @double);
			MathHelper.smethod_2941(list_1, count, list_1.Count, matrix4x * matrix4x4 * Matrix4x4.CreateTranslation(vector3));
		}

		internal void method_1602()
		{
			Class657.smethod_3113(list_1, @double, struct259.method_1550(), vector3, matrix4x4, Class588.smethod_2689(StringDecryptor.Decode_1410()));
		}

		internal void method_1603()
		{
			Class658.smethod_3118(list_1, @double, vector3, matrix4x4, Class588.smethod_2689(StringDecryptor.Decode_1406()));
		}

		internal void method_1604()
		{
			Class652.smethod_3094(list_1, @double, vector3, matrix4x4, Class588.smethod_2689(StringDecryptor.Decode_1408()), vector3_0);
		}

		internal void method_1605()
		{
			int count = list_1.Count;
			Class640.smethod_3035(list_1, struct259.method_1558(), @double, Vector3.TransformNormal(vector3_0 - vector3_1, Matrix4x4.Transpose(matrix4x4_0)));
			MathHelper.smethod_2941(list_1, count, list_1.Count, matrix4x4_0 * Matrix4x4.CreateTranslation(vector3_1));
		}

		internal void method_1606()
		{
			Class625.smethod_2911(list_1, @double, Class625.smethod_2910());
		}

		internal bool method_1607(Vector3 P_0)
		{
			return smethod_2840(struct318, vector3_2, P_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class613
	{
		public Vector3 vector3;

		public Class612 class612;

		internal void method_1608()
		{
			Class648.smethod_3085(list_1, in class612.struct318, class612.vector3_0, vector3, class612.bool_0, class612.@double);
		}
	}

	[CompilerGenerated]
	internal sealed class Class614
	{
		public RenderHelper.Struct318 struct318;

		public Class612 class612;

		internal void method_1609()
		{
			Class623.smethod_2899(list_1, class612.struct259.method_1560(), in struct318, class612.@double);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct262
	{
		public Vector3 vector3;

		public Matrix4x4 matrix4x4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct263
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct264
	{
		public RenderHelper.Struct318 struct318;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct265
	{
		public List<Struct316> list_1;

		public Vector3[] array;

		public float[] array_0;

		public Vector3[] array_1;

		public Vector3[] array_2;

		public Struct260 struct260;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct266
	{
		public Class691 class691;
	}

	internal static bool @bool;

	internal const float @float = 75f / 128f;

	internal const float float_0 = 0.9375f;

	internal const float float_1 = 0.05859375f;

	internal const float float_2 = 1.396f;

	internal const float float_3 = -0.13f;

	internal static readonly Vector3 vector3 = new Vector3(0f, -0.010249972f, 0.045781255f);

	internal const int @int = 12;

	internal const int int_0 = 480;

	internal const int int_1 = 768;

	internal static readonly Vector4 vector4 = new Vector4(0.05f, 0.05f, 0.06f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.85f, 0.45f, 0.62f, 1f);

	internal static readonly List<Struct316> list_1 = new List<Struct316>(1024);

	internal static readonly List<Struct294> list_1_0 = new List<Struct294>(1024);

	internal static readonly List<Struct295> list_1_1 = new List<Struct295>(256);

	internal static readonly List<Struct228> list_1_2 = new List<Struct228>(256);

	internal static readonly List<Struct229> list_1_3 = new List<Struct229>(256);

	internal static Struct259 struct259 = new Struct259(true, Enum20.enum20, false, false);

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static double @double = -1.0;

	internal static Vector3 vector3_0;

	internal static Vector3 vector3_1;

	internal static float float_4;

	internal static bool bool_0;

	internal static double double_0 = 6.0;

	internal static double double_1 = 6.0;

	internal static double double_2;

	internal static float float_5;

	internal static bool bool_1;

	internal static bool bool_2;

	internal const float float_6 = 0.42f;

	internal const float float_7 = 0.12f;

	internal const double double_3 = 20.0;

	internal const double double_4 = 8.0;

	internal static double double_5;

	internal static bool bool_3;

	internal static float float_8 = 0.3f;

	internal const ulong @ulong = 2uL;

	internal const float float_9 = 0.01f;

	internal const double double_6 = 0.08;

	internal const double double_7 = 0.35;

	internal static bool bool_4;

	internal static float float_10;

	internal static float float_11;

	internal static double double_8;

	internal static double double_9;

	internal const int int_2 = 16;

	internal static readonly Vector2[] array = smethod_2838();

	internal const float float_12 = 0.4f;

	internal static bool bool_5;

	internal const double double_10 = 6.0;

	internal const double double_11 = 20.0;

	internal const int int_3 = 8;

	internal const int int_4 = 9;

	internal const float float_13 = 0.5f;

	[ThreadStatic]
	internal static Vector3[]? array_0;

	[ThreadStatic]
	internal static Vector3[]? array_1;

	[ThreadStatic]
	internal static Vector3[]? array_2;

	[ThreadStatic]
	internal static float[]? array_3;

	internal static readonly Vector4 vector4_1 = new Vector4(0.1f, 0.1f, 0.11f, 1f);

	internal static readonly Vector4 vector4_2 = new Vector4(0.06f, 0.06f, 0.07f, 1f);

	internal static readonly Struct260[] array_4 = new Struct260[18]
	{
		new Struct260(StringDecryptor.Decode_1485(), 0, 0, 480, 768, vector4_0, new Vector4(vector4.X * 0.8f, vector4.Y * 0.8f, vector4.Z * 0.8f, 1f)),
		new Struct260(StringDecryptor.Decode_1486(), 150, 0, 480, 768, vector4_1, vector4_2),
		new Struct260(StringDecryptor.Decode_1487(), 205, 0, 480, 768, vector4_1, vector4_2),
		new Struct260(StringDecryptor.Decode_1488(), 90, 0, 375, 600, vector4_1, vector4_2),
		new Struct260(StringDecryptor.Decode_1489(), 32, 32, 320, 512, new Vector4(0.06f, 0.06f, 0.06f, 1f), new Vector4(0.05f, 0.05f, 0.05f, 1f)),
		new Struct260(StringDecryptor.Decode_1490(), 0, 24, 281, 450, vector4_1, vector4_2),
		new Struct260(StringDecryptor.Decode_1491(), 30, 0, 311, 498, vector4_1, vector4_2),
		new Struct260(StringDecryptor.Decode_1492(), 0, 0, 240, 384, new Vector4(0.8f, 0.6f, 0.2f, 1f), new Vector4(0.035f, 0.035f, 0.05f, 1f)),
		new Struct260(StringDecryptor.Decode_1493(), 0, 0, 480, 768, new Vector4(0.17f, 0.2f, 0.13f, 1f), new Vector4(0.12f, 0.14f, 0.1f, 1f)),
		new Struct260(StringDecryptor.Decode_1494(), 0, 0, 480, 768, new Vector4(0.62f, 0.65f, 0.69f, 1f), new Vector4(0.45f, 0.48f, 0.52f, 1f)),
		new Struct260(StringDecryptor.Decode_1495(), 0, 0, 480, 768, new Vector4(0.52f, 0.42f, 0.29f, 1f), new Vector4(0.38f, 0.3f, 0.21f, 1f)),
		new Struct260(StringDecryptor.Decode_1496(), 0, 0, 240, 384, new Vector4(0.78f, 0.3f, 0.5f, 1f), new Vector4(0.86f, 0.8f, 0.86f, 1f), 36),
		new Struct260(StringDecryptor.Decode_1497(), 0, 0, 240, 384, new Vector4(0.45f, 0.12f, 0.35f, 1f), new Vector4(0.08f, 0.05f, 0.16f, 1f), 36),
		new Struct260(StringDecryptor.Decode_1498(), 0, 0, 240, 384, new Vector4(0.05f, 0.3f, 0.12f, 1f), new Vector4(0.01f, 0.04f, 0.02f, 1f)),
		new Struct260(StringDecryptor.Decode_1499(), 0, 0, 240, 384, new Vector4(0.1f, 0.4f, 0.35f, 1f), new Vector4(0.03f, 0.05f, 0.12f, 1f), 40, 90),
		new Struct260(StringDecryptor.Decode_1500(), 0, 0, 240, 384, new Vector4(0.3f, 0.15f, 0.4f, 1f), new Vector4(0.05f, 0.03f, 0.1f, 1f), 36, 90),
		new Struct260(StringDecryptor.Decode_1501(), 0, 0, 360, 576, new Vector4(0.1f, 0.3f, 0.32f, 1f), new Vector4(0.04f, 0.16f, 0.2f, 1f), 30, 100),
		new Struct260(StringDecryptor.Decode_1502(), 0, 0, 360, 576, new Vector4(0.45f, 0.12f, 0.45f, 1f), new Vector4(0.05f, 0.03f, 0.1f, 1f), 30)
	};

	internal static readonly Class609?[] array_5 = new Class609[array_4.Length];

	internal static readonly bool[] array_6 = new bool[array_4.Length];

	internal static readonly long[] array_7 = new long[array_4.Length];

	internal static readonly int[] array_8 = new int[array_4.Length];

	internal static long @long;

	internal const long long_0 = 90000L;

	internal static readonly object @object = new object();

	internal static readonly Class609?[] array_9 = new Class609[array_4.Length];

	internal static readonly long[] array_10 = new long[array_4.Length];

	internal static readonly double[] array_11 = new double[array_4.Length];

	internal static readonly object object_0 = new object();

	internal const int int_5 = 240;

	[SpecialName]
	public static bool smethod_2825()
	{
		return @bool;
	}

	[SpecialName]
	internal static double smethod_2826()
	{
		return stopwatch.Elapsed.TotalSeconds;
	}

	public static Enum20 smethod_2827(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (!(text == StringDecryptor.Decode_1429()))
		{
			if (!(text == StringDecryptor.Decode_1430()))
			{
				if (text == StringDecryptor.Decode_1431())
				{
					return Enum20.enum20_2;
				}
				return Enum20.enum20;
			}
			return Enum20.enum20_1;
		}
		return Enum20.enum20_0;
	}

	public static string smethod_2828(Enum20 P_0)
	{
		return P_0 switch
		{
			Enum20.enum20_0 => StringDecryptor.Decode_1429(), 
			Enum20.enum20_1 => StringDecryptor.Decode_1430(), 
			Enum20.enum20_2 => StringDecryptor.Decode_1431(), 
			_ => StringDecryptor.Decode_55(), 
		};
	}

	public static Enum23 smethod_2829(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (!(text == StringDecryptor.Decode_249()))
		{
			if (text == StringDecryptor.Decode_1432())
			{
				return Enum23.enum23_1;
			}
			return Enum23.enum23;
		}
		return Enum23.enum23_0;
	}

	public static string smethod_2830(Enum23 P_0)
	{
		return P_0 switch
		{
			Enum23.enum23_0 => StringDecryptor.Decode_249(), 
			Enum23.enum23_1 => StringDecryptor.Decode_1432(), 
			_ => StringDecryptor.Decode_55(), 
		};
	}

	public static bool smethod_2831(bool P_0, Struct259 P_1)
	{
		struct259 = P_1;
		if (!P_0 || P_1.method_1560() == Enum23.enum23)
		{
			Class623.smethod_2896();
		}
		if (!P_0 || !P_1.method_1562())
		{
			Class625.smethod_2908();
		}
		if (!P_0 || !P_1.method_1564())
		{
			Class620.smethod_2883();
		}
		if (!P_0 || P_1.method_1538() != Enum20.enum20_0)
		{
			Class595.smethod_2739();
		}
		if (!P_0 || P_1.method_1538() != Enum20.enum20_1)
		{
			Class589.smethod_2699();
		}
		if (!P_0 || P_1.method_1538() != Enum20.enum20_2)
		{
			Class593.smethod_2722();
		}
		if (!P_0 || !P_1.method_1540())
		{
			Class599.smethod_2763();
		}
		if (!P_0 || !P_1.method_1546())
		{
			Class601.smethod_2784();
		}
		if (!P_0 || !P_1.method_1554())
		{
			Class648.smethod_3070();
		}
		if (P_0 == @bool)
		{
			return true;
		}
		@bool = P_0;
		HashHelper.smethod_2389(StringDecryptor.Decode_1433(), P_0);
		return true;
	}

	public static void smethod_2832(DirectRenderContext P_0)
	{
		if (smethod_2834())
		{
			RenderHelper.smethod_3298(P_0, list_1_0, list_1_1);
		}
	}

	internal static bool smethod_2833(out List<Struct294> P_0, out List<Struct295> P_1)
	{
		P_0 = list_1_0;
		P_1 = list_1_1;
		return smethod_2834();
	}

	internal static bool smethod_2834()
	{
		list_1_0.Clear();
		list_1_1.Clear();
		if (!Class608.@bool)
		{
			return false;
		}
		if (!RenderHelper.smethod_3269(out var f))
		{
			return false;
		}
		bool bool_0 = f.@int == 0;
		bool flag = Class608.struct259.method_1554() || Class608.struct259.method_1560() != Enum23.enum23 || Class608.struct259.method_1562();
		if (bool_0 && !flag)
		{
			return false;
		}
		Struct259 struct259 = (bool_0 ? new Struct259(false, Enum20.enum20, false, false, Enum22.enum22, false, false, Enum28.enum28, false, Class608.struct259.method_1554(), false, Enum26.enum26, Class608.struct259.method_1560(), Class608.struct259.method_1562()) : Class608.struct259);
		double @double = stopwatch.Elapsed.TotalSeconds;
		Vector3 vector = new Vector3((float)f.double_3, (float)f.double_4, (float)f.double_5);
		long num = Class919.smethod_4231();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		Class919.smethod_4234(StringDecryptor.Decode_1434(), num);
		long num2 = Class919.smethod_4231();
		if (tuple.HasValue)
		{
			smethod_2846(tuple.Value.Item2, @double);
		}
		smethod_2845(vector, in f, @double);
		Class919.smethod_4234(StringDecryptor.Decode_1435(), num2);
		Vector3? vector2 = null;
		Vector3 vector3 = new Vector3(0f, 1.40625f, 0f);
		Matrix4x4 matrix4x4 = Matrix4x4.Identity;
		long num3 = Class919.smethod_4231();
		Vector3 vector4 = default(Vector3);
		Matrix4x4 matrix4x5 = default(Matrix4x4);
		bool num4 = bool_1 && StringHelper.smethod_3173(out vector4, out matrix4x5);
		Class919.smethod_4234(StringDecryptor.Decode_1436(), num3);
		if (num4)
		{
			vector.Y = (double.IsNaN(f.@double) ? (vector.Y + StringHelper.smethod_3157()) : ((float)f.@double));
			vector3 = vector4;
			matrix4x4 = matrix4x5;
			vector2 = vector3 + Vector3.TransformNormal(new Vector3(0f, 0f, -0.17578125f), matrix4x4) + Class608.vector3 - new Vector3(0f, 0.05859375f * StringHelper.smethod_3153() * (1f - StringHelper.smethod_3156()), 0f);
		}
		RenderHelper.Struct318 struct318 = new RenderHelper.Struct318(vector, float_4, 1f);
		Class678.@float = float_4;
		Class678.vector3 = vector;
		Class678.float_1 = (float)double_0;
		float num5 = MathF.Acos(Math.Clamp(Vector3.TransformNormal(Vector3.UnitY, matrix4x4).Y, -1f, 1f)) * (180f / MathF.PI);
		long num6 = Class919.smethod_4231();
		if (struct259.method_1536())
		{
			smethod_2847(@double, vector2, num5);
		}
		else
		{
			list_1.Clear();
		}
		Class919.smethod_4234(StringDecryptor.Decode_1437(), num6);
		list_1_2.Clear();
		list_1_3.Clear();
		float @float = MathF.Sqrt(vector3_1.X * vector3_1.X + vector3_1.Z * vector3_1.Z);
		bool @bool = Math.Abs(vector3_1.Y) > 1.5f;
		Func<Vector3, Vector3> func_2 = (Vector3 P_0) => struct318.method_1787(P_0);
		Vector3 vector3_2 = new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2);
		Vector3 vector5 = vector3_2 - struct318.vector3;
		Vector3 vector3_3 = new Vector3(Vector3.Dot(vector5, struct318.vector3_0), vector5.Y, Vector3.Dot(vector5, struct318.vector3_1));
		switch (struct259.method_1538())
		{
		case Enum20.enum20_0:
			smethod_2866(StringDecryptor.Decode_1438(), delegate
			{
				Class595.smethod_2727(list_1, list_1_2, @double, @float, @bool, vector3, matrix4x4, func_2);
				Class595.smethod_2738(list_1_3);
			});
			break;
		case Enum20.enum20_1:
			smethod_2866(StringDecryptor.Decode_1439(), delegate
			{
				Class589.smethod_2693(list_1, @double, @float, @bool, vector3, matrix4x4, func_2);
				Class589.smethod_2698(list_1_3);
			});
			break;
		case Enum20.enum20_2:
			smethod_2866(StringDecryptor.Decode_1440(), delegate
			{
				Class593.smethod_2713(list_1, list_1_2, @double, @float, @bool, vector3, matrix4x4, func_2);
				Class593.smethod_2721(list_1_3);
			});
			break;
		}
		if (struct259.method_1540())
		{
			smethod_2866(StringDecryptor.Decode_1441(), delegate
			{
				Class599.smethod_2746(list_1, @double, vector3, matrix4x4, func_2, vector3_3);
				Class599.smethod_2762(list_1_3);
			});
		}
		if (struct259.method_1566() != Enum21.enum21)
		{
			smethod_2866(StringDecryptor.Decode_1442(), delegate
			{
				Class602.smethod_2794(list_1, struct259.method_1566(), @double, vector3, matrix4x4, vector3_3);
			});
		}
		if (struct259.method_1542())
		{
			smethod_2866(StringDecryptor.Decode_1443(), delegate
			{
				Class592.smethod_2709(list_1, @double, @float, float_5, vector3_1.Y, vector3, matrix4x4, vector3_3);
			});
		}
		if (struct259.method_1546())
		{
			smethod_2866(StringDecryptor.Decode_1444(), delegate
			{
				Class601.smethod_2773(list_1, @double, @bool, vector3, matrix4x4, func_2, vector3_3);
				Class601.smethod_2783(list_1_3);
			});
		}
		if (struct259.method_1548())
		{
			smethod_2866(StringDecryptor.Decode_1409(), delegate
			{
				int count2 = list_1.Count;
				bool num14 = Class588.smethod_2689(StringDecryptor.Decode_1409());
				Matrix4x4 matrix4x7 = (num14 ? Matrix4x4.CreateScale(-1f, 1f, 1f) : Matrix4x4.Identity);
				Vector3 vector9 = Vector3.TransformNormal(vector3_3 - vector3, Matrix4x4.Transpose(matrix4x4));
				MathHelper.smethod_2924(num14 ? (vector9 * new Vector3(-1f, 1f, 1f)) : vector9);
				MathHelper.smethod_2925(list_1, @double);
				MathHelper.smethod_2941(list_1, count2, list_1.Count, matrix4x7 * matrix4x4 * Matrix4x4.CreateTranslation(vector3));
			});
		}
		int count = list_1.Count;
		if (struct259.method_1550() != Enum28.enum28)
		{
			smethod_2866(StringDecryptor.Decode_1445() + Class657.smethod_3112(struct259.method_1550()), delegate
			{
				Class657.smethod_3113(list_1, @double, struct259.method_1550(), vector3, matrix4x4, Class588.smethod_2689(StringDecryptor.Decode_1410()));
			});
		}
		if (struct259.method_1552())
		{
			smethod_2866(StringDecryptor.Decode_1406(), delegate
			{
				Class658.smethod_3118(list_1, @double, vector3, matrix4x4, Class588.smethod_2689(StringDecryptor.Decode_1406()));
			});
		}
		if (struct259.method_1556())
		{
			smethod_2866(StringDecryptor.Decode_1408(), delegate
			{
				Class652.smethod_3094(list_1, @double, vector3, matrix4x4, Class588.smethod_2689(StringDecryptor.Decode_1408()), vector3_3);
			});
		}
		if (struct259.method_1554())
		{
			long num7 = Class919.smethod_4231();
			Class648.smethod_3071(in struct318, @double);
			Class919.smethod_4234(StringDecryptor.Decode_1446(), num7);
			Vector3 vector6 = (f.@bool ? f.vector3_1 : Class940.smethod_4491(f.float_4, f.float_5));
			Vector3 vector7 = new Vector3(Vector3.Dot(vector6, struct318.vector3_0), vector6.Y, Vector3.Dot(vector6, struct318.vector3_1));
			long num8 = Class919.smethod_4231();
			smethod_2866(StringDecryptor.Decode_1407(), delegate
			{
				Class648.smethod_3085(list_1, in struct318, vector3_3, vector7, bool_0, @double);
			});
			Class919.smethod_4234(StringDecryptor.Decode_1447(), num8);
		}
		Span<Struct316> span = CollectionsMarshal.AsSpan(list_1);
		int num9 = count;
		Span<Struct316> span2 = span.Slice(num9, span.Length - num9);
		for (int num10 = 0; num10 < span2.Length; num10++)
		{
			span2[num10].@bool = true;
		}
		Vector3 vector3_4 = vector3;
		Matrix4x4 matrix4x4_0 = matrix4x4;
		long num11 = Class919.smethod_4231();
		if (bool_1 && StringHelper.smethod_3149(out var vector8, out var matrix4x6))
		{
			vector3_4 = vector8;
			matrix4x4_0 = matrix4x6;
		}
		Class919.smethod_4234(StringDecryptor.Decode_1448(), num11);
		if (struct259.method_1558() != Enum26.enum26)
		{
			smethod_2866(StringDecryptor.Decode_1449() + Class640.smethod_3034(struct259.method_1558()), delegate
			{
				int count2 = list_1.Count;
				Class640.smethod_3035(list_1, struct259.method_1558(), @double, Vector3.TransformNormal(vector3_3 - vector3_4, Matrix4x4.Transpose(matrix4x4_0)));
				MathHelper.smethod_2941(list_1, count2, list_1.Count, matrix4x4_0 * Matrix4x4.CreateTranslation(vector3_4));
			});
		}
		if (struct259.method_1560() != Enum23.enum23)
		{
			Class623.smethod_2897(vector, float_4, @double);
			RenderHelper.Struct318 struct319 = struct318;
			smethod_2866(StringDecryptor.Decode_1450() + smethod_2830(struct259.method_1560()), delegate
			{
				Class623.smethod_2899(list_1, struct259.method_1560(), in struct319, @double);
			});
		}
		if (struct259.method_1562())
		{
			Class625.smethod_2909(@float, @double);
			smethod_2866(StringDecryptor.Decode_1451(), delegate
			{
				Class625.smethod_2911(list_1, @double, Class625.smethod_2910());
			});
		}
		if (struct259.method_1564())
		{
			Class620.smethod_2884(list_1, @double, vector3_4, matrix4x4_0, vector3, matrix4x4, vector3_3, func_2);
			Class620.smethod_2886(list_1_3);
		}
		if (bool_1 && !bool_0)
		{
			smethod_2835(vector3, matrix4x4);
		}
		Func<Vector3, bool> func = ((Vector3.Dot(vector3_2 - struct318.vector3, struct318.vector3_1) > 0.3f && StringHelper.smethod_3156() < 0.3f && StringHelper.smethod_3162() < 0.3f) ? ((Func<Vector3, bool>)((Vector3 P_0) => smethod_2840(struct318, vector3_2, P_0))) : null);
		long num12 = Class919.smethod_4231();
		RenderHelper.smethod_3278(list_1, in struct318, in f, list_1_0, bool_1 ? null : func);
		Class919.smethod_4234(StringDecryptor.Decode_1452(), num12);
		long num13 = Class919.smethod_4231();
		smethod_2836(struct318, in f, func);
		Class919.smethod_4234(StringDecryptor.Decode_1453(), num13);
		if (list_1_0.Count <= 0)
		{
			return list_1_1.Count > 0;
		}
		return true;
	}

	internal static void smethod_2835(Vector3 P_0, Matrix4x4 P_1)
	{
		int count = list_1.Count;
		Class591.smethod_2706(list_1, P_0 + Vector3.TransformNormal(new Vector3(0f, -45f / 128f, 0f), P_1), smethod_2867(Vector3.UnitX, P_1), smethod_2867(Vector3.UnitY, P_1), smethod_2867(Vector3.UnitZ, P_1), 0.226375f, 0.3475625f, 0.1091875f, default(Vector4));
		bool flag = Class637.smethod_3003() && Class637.smethod_3006() == Enum27.enum27_5;
		Struct262 @struct = default(Struct262);
		if (StringHelper.smethod_3149(out @struct.vector3, out @struct.matrix4x4))
		{
			Struct263 struct2 = default(Struct263);
			struct2.vector3 = smethod_2867(Vector3.UnitX, @struct.matrix4x4);
			struct2.vector3_0 = smethod_2867(Vector3.UnitY, @struct.matrix4x4);
			struct2.vector3_1 = smethod_2867(Vector3.UnitZ, @struct.matrix4x4);
			if (flag)
			{
				float num = Math.Max(0f, 0.2705508f);
				float num2 = Math.Min(15f / 32f, 0.45308203f);
				smethod_2868(0f, num, 0.226375f, ref @struct, ref struct2);
				smethod_2868(num, num2, 15f / 128f, ref @struct, ref struct2);
				smethod_2868(num2, 15f / 32f, 0.226375f, ref @struct, ref struct2);
			}
			else
			{
				smethod_2868(0f, 15f / 32f, 0.226375f, ref @struct, ref struct2);
			}
		}
		for (int i = 0; i < 4; i++)
		{
			if (StringHelper.smethod_3174(i, 0.008f, out var vector, out var vector2, out var vector3, out var vector4, out var vector5))
			{
				Class591.smethod_2706(list_1, vector, vector2, vector3, vector4, vector5.X, vector5.Y, vector5.Z, default(Vector4));
			}
		}
		for (int j = count; j < list_1.Count; j++)
		{
			Struct316 value = list_1[j];
			value.bool_0 = true;
			value.bool_1 = false;
			list_1[j] = value;
		}
	}

	internal static void smethod_2836(RenderHelper.Struct318 P_0, in Struct315 f, Func<Vector3, bool>? P_2)
	{
		if (list_1_2.Count == 0 && list_1_3.Count == 0)
		{
			return;
		}
		RenderHelper.Struct317 proj = new RenderHelper.Struct317(in f);
		foreach (Struct228 item in list_1_2)
		{
			Vector3 vector = P_0.method_1787(item.vector3);
			Vector3 vector2 = P_0.method_1787(item.vector3_0);
			float num = RenderHelper.smethod_3275(in proj, (vector + vector2) * 0.5f, item.@float);
			if ((!bool_1 || !RenderHelper.smethod_3287(list_1_0, in proj, vector, vector2, item.vector4, num)) && (P_2 == null || !P_2((vector + vector2) * 0.5f)) && !Class670.smethod_3199((vector + vector2) * 0.5f, in f) && proj.method_1785(proj.method_1784(vector), out var vector3) && proj.method_1785(proj.method_1784(vector2), out var vector4))
			{
				list_1_1.Add(new Struct295(vector3, vector4, item.vector4, num));
			}
		}
		foreach (Struct229 item2 in list_1_3)
		{
			if (item2.vector4.W <= 0.02f)
			{
				continue;
			}
			Vector3 vector5 = proj.method_1784(item2.vector3);
			if (!proj.method_1785(vector5, out var vector6) || (P_2 != null && P_2(item2.vector3)) || Class670.smethod_3199(item2.vector3, in f))
			{
				continue;
			}
			Vector2 vector7 = vector6 + new Vector2(0.01f, 0f);
			float num2 = RenderHelper.smethod_3275(in proj, item2.vector3, item2.@float);
			Vector4 vector8 = new Vector4(item2.vector4.X, item2.vector4.Y * 0.6f, item2.vector4.Z * 0.9f, item2.vector4.W * 0.3f);
			if (item2.bool_0)
			{
				smethod_2837(vector6, num2 * 1.3f, vector8);
				smethod_2837(vector6, num2 * 0.5f, item2.vector4);
			}
			else if (bool_1)
			{
				RenderHelper.smethod_3287(list_1_0, in proj, item2.vector3, item2.vector3, vector8, num2 * 2.6f);
				if (item2.@bool)
				{
					smethod_2839(vector6, num2 * 1.5f, item2.vector4, vector5.Z);
				}
				else
				{
					RenderHelper.smethod_3287(list_1_0, in proj, item2.vector3, item2.vector3, item2.vector4, num2);
				}
			}
			else
			{
				list_1_1.Add(new Struct295(vector6, vector7, vector8, num2 * 2.6f));
				if (item2.@bool)
				{
					smethod_2839(vector6, num2 * 1.5f, item2.vector4);
				}
				else
				{
					list_1_1.Add(new Struct295(vector6, vector7, item2.vector4, num2));
				}
			}
		}
	}

	internal static void smethod_2837(Vector2 P_0, float P_1, Vector4 P_2)
	{
		Vector2[] array = RenderHelper.array_3;
		for (int i = 1; i < array.Length; i++)
		{
			list_1_0.Add(new Struct294(P_0, P_0 + array[i - 1] * P_1, P_0 + array[i] * P_1, P_2));
		}
	}

	internal static Vector2[] smethod_2838()
	{
		Vector2[] array = new Vector2[16];
		for (int i = 0; i < 16; i++)
		{
			double num = (double)i * (Math.PI / 8.0);
			int num2 = i % 4;
			array[i] = new Vector2((float)Math.Cos(num), (float)Math.Sin(num)) * num2 switch
			{
				0 => 1f, 
				2 => 0.42f, 
				_ => 0.16f, 
			};
		}
		return array;
	}

	internal static void smethod_2839(Vector2 P_0, float P_1, Vector4 P_2, float P_3 = 0f)
	{
		Vector3 vector = new Vector3(P_3);
		Struct294 item;
		for (int i = 0; i < 16; i++)
		{
			List<Struct294> list = list_1_0;
			item = new Struct294(P_0, P_0 + array[i] * P_1, P_0 + array[(i + 1) % 16] * P_1, P_2);
			item.method_1672(vector);
			list.Add(item);
		}
		Vector4 vector2 = new Vector4(1f, 1f, 1f, P_2.W);
		float num = P_1 * 0.14f;
		List<Struct294> list2 = list_1_0;
		item = new Struct294(P_0 + new Vector2(0f - num, 0f), P_0 + new Vector2(0f, 0f - num), P_0 + new Vector2(num, 0f), vector2);
		item.method_1672(vector);
		list2.Add(item);
		List<Struct294> list3 = list_1_0;
		item = new Struct294(P_0 + new Vector2(0f - num, 0f), P_0 + new Vector2(num, 0f), P_0 + new Vector2(0f, num), vector2);
		item.method_1672(vector);
		list3.Add(item);
	}

	internal static bool smethod_2840(RenderHelper.Struct318 P_0, Vector3 P_1, Vector3 P_2)
	{
		Struct264 @struct = default(Struct264);
		@struct.struct318 = P_0;
		Vector3 vector = smethod_2869(P_1, ref @struct);
		Vector3 vector2 = smethod_2869(P_2, ref @struct) - vector;
		float num = vector2.Length();
		if (num < 0.0001f)
		{
			return false;
		}
		vector2 /= num;
		float num2 = num - 0.02f;
		if (!smethod_2841(vector, vector2, new Vector3(-0.235f, 0f, -0.12f), new Vector3(0.235f, 1.41f, 0.12f), num2) && !smethod_2841(vector, vector2, new Vector3(-0.47f, 0.7f, -0.12f), new Vector3(0.47f, 1.41f, 0.12f), num2))
		{
			return smethod_2841(vector, vector2, new Vector3(-0.235f, 1.41f, -0.235f), new Vector3(0.235f, 1.88f, 0.235f), num2);
		}
		return true;
	}

	internal static bool smethod_2841(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, float P_4)
	{
		float num = 0f;
		float num2 = P_4;
		for (int i = 0; i < 3; i++)
		{
			float num3 = i switch
			{
				1 => P_0.Y, 
				0 => P_0.X, 
				_ => P_0.Z, 
			};
			float num4 = i switch
			{
				1 => P_1.Y, 
				0 => P_1.X, 
				_ => P_1.Z, 
			};
			float num5 = i switch
			{
				1 => P_2.Y, 
				0 => P_2.X, 
				_ => P_2.Z, 
			};
			float num6 = i switch
			{
				1 => P_3.Y, 
				0 => P_3.X, 
				_ => P_3.Z, 
			};
			if (Math.Abs(num4) < 1E-07f)
			{
				if (num3 < num5 || num3 > num6)
				{
					return false;
				}
				continue;
			}
			float num7 = (num5 - num3) / num4;
			float num8 = (num6 - num3) / num4;
			if (num7 > num8)
			{
				float num9 = num8;
				num8 = num7;
				num7 = num9;
			}
			num = Math.Max(num, num7);
			num2 = Math.Min(num2, num8);
			if (num > num2)
			{
				return false;
			}
		}
		return true;
	}

	internal static void smethod_2842()
	{
		HashHelper.smethod_2380(CosmeticsSettings.Instance.ShowOnStream);
		if (CosmeticsService.Host != null)
		{
			CosmeticsService.LoadProfileData();
		}
		Class615 @class = Class615.smethod_2875();
		Struct259 @struct = new Struct259(@class.property_287, smethod_2827(@class.property_289), @class.property_290, @class.property_292, smethod_2851(@class.property_288), @class.property_293, @class.property_294, Class657.smethod_3111(@class.property_295), @class.property_296, @class.property_297, @class.property_298, Class640.smethod_3033(@class.property_299), smethod_2829(@class.property_300), @class.property_301, @class.property_302, Class602.smethod_2792(@class.property_291));
		smethod_2831(NotificationState.smethod_4609(StringDecryptor.Decode_1454()), @struct);
		smethod_2843();
	}

	internal static void smethod_2843()
	{
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1455(), NotificationState.smethod_4609(StringDecryptor.Decode_1456()) || NotificationState.smethod_4609(StringDecryptor.Decode_1454()));
	}

	internal static void smethod_2844(List<Struct316> P_0, double P_1, Enum22 P_2)
	{
		smethod_2850(P_0, P_1, new Vector3(0f, 1.396f, -0.13f), 13.0 + 4.0 * Math.Sin(P_1 * 1.3), 0.0, 0.0, 0.4f, P_2, smethod_2855(P_1, P_2));
	}

	internal static void smethod_2845(Vector3 P_0, in Struct315 f, double P_2)
	{
		float num = f.float_1;
		if (!bool_0)
		{
			float_4 = default!;
			bool_0 = true;
		}
		bool_1 = StringHelper.smethod_3175(f.float_0, out var num2, out var num3);
		bool_2 = bool_1 && StringHelper.smethod_3152();
		if (bool_1)
		{
			bool flag = StringHelper.smethod_3156() > 0.05f || StringHelper.smethod_3162() > 0.05f;
			float_4 = ((RenderHelper.smethod_3259(num3) && float.IsFinite(f.float_2)) ? f.float_2 : AimCalculator.smethod_4269((flag ? f.float_1 : f.@float) - num3));
			Class678.float_0 = num3;
		}
		if (@double < 0.0 || P_2 - @double > 0.5)
		{
			@double = P_2;
			vector3_0 = P_0;
			vector3_1 = Vector3.Zero;
			bool_5 = true;
			return;
		}
		double num4 = P_2 - @double;
		if (num4 < 0.004)
		{
			return;
		}
		Vector3 vector = (P_0 - vector3_0) / (float)num4;
		@double = P_2;
		vector3_0 = P_0;
		if (vector.Length() > 40f)
		{
			vector = Vector3.Zero;
		}
		vector3_1 = (bool_5 ? vector : (vector3_1 + (vector - vector3_1) * (float)Math.Min(1.0, num4 * 10.0)));
		bool flag2 = MathF.Sqrt(vector3_1.X * vector3_1.X + vector3_1.Z * vector3_1.Z) > 0.4f;
		if (!bool_1)
		{
			if (flag2)
			{
				float num5 = (float)(Math.Atan2(0f - vector3_1.X, vector3_1.Z) * (180.0 / Math.PI));
				if (Math.Abs(AimCalculator.smethod_4269(num5 - num)) > 90f)
				{
					num5 += 180f;
				}
				float_4 += AimCalculator.smethod_4269(num5 - float_4) * (float)(1.0 - Math.Exp((0.0 - num4) * 7.0));
			}
			float num6 = (flag2 ? 75f : 50f);
			float num7 = AimCalculator.smethod_4269(float_4 - num);
			if (num7 > num6)
			{
				float_4 = num + num6;
			}
			else if (num7 < 0f - num6)
			{
				float_4 = num - num6;
			}
			float_4 = AimCalculator.smethod_4269(float_4);
		}
		double num8 = (double)float_4 * (Math.PI / 180.0);
		float value = (float)((0.0 - Math.Sin(num8)) * (double)vector3_1.X + Math.Cos(num8) * (double)vector3_1.Z);
		float value2 = (float_5 = (float)((0.0 - Math.Cos(num8)) * (double)vector3_1.X - Math.Sin(num8) * (double)vector3_1.Z));
		double num9 = 6.0 + (double)Math.Clamp(value, 0f, 8f) * 7.0;
		num9 += ((vector3_1.Y < 0f) ? Math.Min((double)(0f - vector3_1.Y) * 4.0, 35.0) : (0.0 - Math.Min((double)vector3_1.Y * 2.0, 6.0)));
		num9 = Math.Clamp(num9, 2.0, 80.0);
		double_1 = (bool_5 ? num9 : (double_1 + (num9 - double_1) * Math.Min(1.0, num4 * 6.0)));
		double_0 = (bool_2 ? ((double)num2 + (double_1 - (double)num2) * (double)StringHelper.smethod_3153()) : double_1);
		double num10 = (double)Math.Clamp(value2, -6f, 6f) * 4.0;
		double_2 = (bool_5 ? num10 : (double_2 + (num10 - double_2) * Math.Min(1.0, num4 * 6.0)));
		bool_5 = false;
		if (bool_1 && StringHelper.smethod_3154())
		{
			double_5 = StringHelper.smethod_3153();
			return;
		}
		ulong? num11 = StringHelper.smethod_3167();
		bool num12;
		if (num11.HasValue)
		{
			ulong valueOrDefault = num11.GetValueOrDefault();
			num12 = (valueOrDefault & 2) != 0;
		}
		else
		{
			num12 = bool_3;
		}
		double num13 = (num12 ? 1.0 : 0.0);
		double_5 += (num13 - double_5) * (1.0 - Math.Exp((0.0 - num4) * 30.0));
	}

	internal static void smethod_2846(float P_0, double P_1)
	{
		if (Math.Abs(P_0 - float_11) > 0.01f)
		{
			float_11 = P_0;
			double_8 = P_1;
		}
		if (bool_4 && Math.Abs(P_0 - float_10) <= 0.01f)
		{
			double_9 = P_1;
		}
		if (P_1 - double_8 < 0.08)
		{
			return;
		}
		if (!bool_4)
		{
			bool_4 = true;
			float_10 = float_11;
			double_9 = P_1;
		}
		else if (!(Math.Abs(float_11 - float_10) <= 0.01f))
		{
			float num = float_11 - float_10;
			bool flag = double_8 - double_9 <= 0.35;
			if (flag && !bool_3 && num <= -0.15f && num >= -0.45f)
			{
				bool_3 = true;
				float_8 = 0f - num;
			}
			else if (flag && bool_3 && num >= 0.15f && num <= 0.45f)
			{
				bool_3 = false;
			}
			else if (Math.Abs(num) > 3f)
			{
				bool_3 = false;
			}
			float_10 = float_11;
			double_9 = P_1;
		}
	}

	internal static void smethod_2847(double P_0, Vector3? P_1, float P_2)
	{
		list_1.Clear();
		float num = Math.Clamp(MathF.Sqrt(vector3_1.X * vector3_1.X + vector3_1.Z * vector3_1.Z) / 4.3f, 0f, 1.3f);
		float num2 = (float)double_5;
		double num3 = double_0 + 20.0 * (double)num2;
		if (StringHelper.smethod_3156() < 0.05f)
		{
			num3 = Math.Max(num3, ((double)P_2 + 6.0) * (double)num2);
		}
		float num4 = StringHelper.smethod_3171();
		if (num4 > 0f)
		{
			num3 = Math.Max(num3, (double)num4 + 6.0);
		}
		double num5 = (bool_1 ? ((double)StringHelper.smethod_3156()) : 0.0);
		double val = (bool_1 ? ((double)StringHelper.smethod_3162() * (1.0 - num5)) : 0.0);
		double num6 = num5 * (double)StringHelper.smethod_3155() + (1.0 - num5) * (double)StringHelper.smethod_3170();
		double num7 = Math.Max(num5, val);
		num3 += (8.0 - num3) * num7;
		Vector3 vector = P_1 ?? new Vector3(0f, 1.396f + float_8 * 0.42f * num2, -0.13f + 0.12f * num2);
		smethod_2849(list_1, P_0, vector, num3, num6, double_2, num, struct259.method_1544());
	}

	internal static Vector3 smethod_2848(Vector3 P_0, Matrix4x4 P_1)
	{
		return P_0 + Vector3.TransformNormal(new Vector3(0f, 0f, -0.17578125f), P_1) + vector3;
	}

	internal static void smethod_2849(List<Struct316> P_0, double P_1, Vector3 P_2, double P_3, double P_4, double P_5, float P_6, Enum22 P_7)
	{
		float num = Math.Clamp(Math.Max(P_6, (float)(P_3 - 12.0) / 45f), 0f, 1.3f);
		smethod_2850(P_0, P_1, P_2, P_3, P_4, P_5, num, P_7, smethod_2854(P_1, P_7, false));
	}

	internal static void smethod_2850(List<Struct316> P_0, double P_1, Vector3 P_2, double P_3, double P_4, double P_5, float P_6, Enum22 P_7, Class691? tex)
	{
		Struct265 @struct = default(Struct265);
		@struct.list_1 = P_0;
		int count = @struct.list_1.Count;
		@struct.array_1 = array_0 ?? (array_0 = new Vector3[117]);
		@struct.array_2 = array_1 ?? (array_1 = new Vector3[117]);
		@struct.array = array_2 ?? (array_2 = new Vector3[117]);
		@struct.array_0 = array_3 ?? (array_3 = new float[117]);
		float num = 1f - Math.Min(1f, P_6);
		float num2 = 1f + 0.35f * (float)Math.Sin(P_1 * 0.83) * (float)Math.Sin(P_1 * 0.37 + 1.0);
		float num3 = 0.6f * MathF.Sin((float)Math.Clamp(P_3, 1.0, 9.0) * (MathF.PI / 180f));
		for (int i = 0; i <= 8; i++)
		{
			float num4 = 2f * (float)i / 8f - 1f;
			Vector3 vector = P_2;
			Vector3 vector2 = P_2;
			for (int j = 0; j <= 12; j++)
			{
				float num5 = (float)j / 12f;
				float num6 = (float)(P_4 + P_3 * (0.72 + 0.56 * (double)num5));
				float x = num6 * (MathF.PI / 180f);
				Vector3 vector3 = new Vector3(0f, MathF.Sin(x), 0f - MathF.Cos(x));
				float num7 = num5 * (0.016f * MathF.Sin(num4 * 4.4f + 0.7f + 0.6f * (float)Math.Sin(P_1 * 0.9)) + 0.024f * P_6 * (float)Math.Sin((double)num4 * 3.4 - (double)num5 * 2.2 + P_1 * 6.1));
				float num8 = Vector3.Dot(vector2 - vector, vector3) + num7;
				float num9 = num3 * num5 * 0.9375f;
				if (num8 < 0f)
				{
					num8 = ((num9 > 1E-05f) ? ((0f - num9) * MathF.Tanh((0f - num8) / num9)) : 0f);
				}
				float x2 = num4 * (75f / 128f) * 0.5f + num5 * num5 * (0.018f * num * (float)Math.Sin(P_1 * 1.1 - (double)num5) + 0.03f * P_6 * (float)Math.Sin(P_1 * 4.7 - (double)num5 * 2.5));
				int num10 = j * 9 + i;
				@struct.array_1[num10] = vector + vector3 * num8 + new Vector3(x2, 0f, 0f);
				@struct.array_0[num10] = Math.Clamp(1f + num7 * 7f, 0.78f, 1.2f);
				float num11 = num5 * num2 * (P_6 * (18f * (float)Math.Sin(P_1 * 7.6 - (double)num5 * 5.2 + (double)num4 * 0.7) + 7f * (float)Math.Sin(P_1 * 12.7 - (double)num5 * 10.0 - (double)num4 * 1.1)) + num * (6f * (float)Math.Sin(P_1 * 1.9 - (double)num5 * 3.6 + (double)num4 * 0.8) + 2.5f * (float)Math.Sin(P_1 * 3.3 - (double)num5 * 6.0 - (double)num4 * 1.3)));
				float x3 = (num6 + num11) * (MathF.PI / 180f);
				vector += new Vector3(0f, 0f - MathF.Cos(x), 0f - MathF.Sin(x)) * (5f / 64f);
				vector2 += new Vector3(0f, 0f - MathF.Cos(x3), 0f - MathF.Sin(x3)) * (5f / 64f);
			}
		}
		for (int k = 0; k <= 12; k++)
		{
			for (int l = 0; l <= 8; l++)
			{
				Vector3 vector4 = @struct.array_1[Math.Min(k + 1, 12) * 9 + l] - @struct.array_1[Math.Max(k - 1, 0) * 9 + l];
				Vector3 vector5 = @struct.array_1[k * 9 + Math.Min(l + 1, 8)] - @struct.array_1[k * 9 + Math.Max(l - 1, 0)];
				int num12 = k * 9 + l;
				@struct.array[num12] = Vector3.Normalize(Vector3.Cross(vector5, vector4));
				@struct.array_2[num12] = @struct.array_1[num12] + @struct.array[num12] * (0.05859375f * (1f + -0.5f * (float)k / 12f));
			}
		}
		@struct.struct260 = array_4[Math.Clamp((int)P_7, 0, array_4.Length - 1)];
		for (int m = 0; m < 12; m++)
		{
			for (int n = 0; n < 8; n++)
			{
				int num13 = m * 9 + n;
				int num14 = num13 + 1;
				int num15 = num13 + 9;
				int num16 = num15 + 1;
				Vector3 vector6 = (@struct.array_1[num13] + @struct.array_1[num16] + @struct.array_2[num13] + @struct.array_2[num16]) * 0.25f;
				smethod_2871(@struct.array_2, num13, num14, num16, vector6, @struct.struct260.method_1582(), tex, 1f, ref @struct);
				smethod_2871(@struct.array_2, num13, num16, num15, vector6, @struct.struct260.method_1582(), tex, 1f, ref @struct);
				smethod_2871(@struct.array_1, num13, num14, num16, vector6, @struct.struct260.method_1582(), null, -1f, ref @struct);
				smethod_2871(@struct.array_1, num13, num16, num15, vector6, @struct.struct260.method_1582(), null, -1f, ref @struct);
			}
		}
		for (int num17 = 0; num17 < 12; num17++)
		{
			smethod_2873(num17 * 9, (num17 + 1) * 9, 1, ref @struct);
			smethod_2873(num17 * 9 + 8, (num17 + 1) * 9 + 8, -1, ref @struct);
		}
		for (int num18 = 0; num18 < 8; num18++)
		{
			smethod_2873(num18, num18 + 1, 9, ref @struct);
			smethod_2873(108 + num18, 108 + num18 + 1, -9, ref @struct);
		}
		if (Math.Abs(P_5) > 0.05)
		{
			Matrix4x4 matrix4x = Matrix4x4.CreateTranslation(-P_2) * Matrix4x4.CreateRotationZ((float)((0.0 - P_5) * Math.PI / 180.0)) * Matrix4x4.CreateTranslation(P_2);
			MathHelper.smethod_2941(@struct.list_1, count, @struct.list_1.Count, matrix4x);
		}
	}

	public static Enum22 smethod_2851(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 11:
				switch (text[5])
				{
				case 'a':
					if (!(text == StringDecryptor.Decode_1457()))
					{
						break;
					}
					return Enum22.enum22_0;
				case 'f':
					if (!(text == StringDecryptor.Decode_1458()))
					{
						break;
					}
					return Enum22.enum22_7;
				case 'd':
					if (!(text == StringDecryptor.Decode_1459()))
					{
						break;
					}
					return Enum22.enum22_9;
				}
				break;
			case 6:
				switch (text[0])
				{
				case 'c':
					if (!(text == StringDecryptor.Decode_1462()))
					{
						break;
					}
					return Enum22.enum22_3;
				case 'm':
					if (!(text == StringDecryptor.Decode_1463()))
					{
						break;
					}
					return Enum22.enum22_12;
				case 'a':
					if (!(text == StringDecryptor.Decode_1464()))
					{
						break;
					}
					return Enum22.enum22_13;
				case 'g':
					if (!(text == StringDecryptor.Decode_1465()))
					{
						break;
					}
					return Enum22.enum22_14;
				}
				break;
			case 9:
				switch (text[0])
				{
				case 'b':
					if (!(text == StringDecryptor.Decode_1466()))
					{
						break;
					}
					return Enum22.enum22_4;
				case 'c':
					if (!(text == StringDecryptor.Decode_1467()))
					{
						break;
					}
					return Enum22.enum22_8;
				case 'n':
					if (!(text == StringDecryptor.Decode_1468()))
					{
						break;
					}
					return Enum22.enum22_16;
				}
				break;
			case 16:
				if (!(text == StringDecryptor.Decode_1460()))
				{
					break;
				}
				return Enum22.enum22_1;
			case 10:
				if (!(text == StringDecryptor.Decode_1461()))
				{
					break;
				}
				return Enum22.enum22_2;
			case 13:
				if (!(text == StringDecryptor.Decode_1469()))
				{
					break;
				}
				return Enum22.enum22_5;
			case 15:
				if (!(text == StringDecryptor.Decode_1470()))
				{
					break;
				}
				return Enum22.enum22_10;
			case 17:
				if (!(text == StringDecryptor.Decode_1471()))
				{
					break;
				}
				return Enum22.enum22_11;
			case 8:
				if (!(text == StringDecryptor.Decode_1472()))
				{
					break;
				}
				return Enum22.enum22_15;
			}
		}
		return Enum22.enum22;
	}

	public static string smethod_2852(Enum22 P_0)
	{
		return P_0 switch
		{
			Enum22.enum22_0 => StringDecryptor.Decode_1457(), 
			Enum22.enum22_1 => StringDecryptor.Decode_1460(), 
			Enum22.enum22_2 => StringDecryptor.Decode_1461(), 
			Enum22.enum22_3 => StringDecryptor.Decode_1462(), 
			Enum22.enum22_4 => StringDecryptor.Decode_1466(), 
			Enum22.enum22_5 => StringDecryptor.Decode_1469(), 
			Enum22.enum22_7 => StringDecryptor.Decode_1458(), 
			Enum22.enum22_8 => StringDecryptor.Decode_1467(), 
			Enum22.enum22_9 => StringDecryptor.Decode_1459(), 
			Enum22.enum22_10 => StringDecryptor.Decode_1470(), 
			Enum22.enum22_11 => StringDecryptor.Decode_1471(), 
			Enum22.enum22_12 => StringDecryptor.Decode_1463(), 
			Enum22.enum22_13 => StringDecryptor.Decode_1464(), 
			Enum22.enum22_14 => StringDecryptor.Decode_1465(), 
			Enum22.enum22_15 => StringDecryptor.Decode_1472(), 
			Enum22.enum22_16 => StringDecryptor.Decode_1468(), 
			_ => StringDecryptor.Decode_1473(), 
		};
	}

	internal static void smethod_2853()
	{
		smethod_2854(0.0);
	}

	internal static Class691? smethod_2854(double P_0, Enum22? P_1 = null, bool P_2 = true)
	{
		int num = Math.Clamp((int)(P_1 ?? struct259.method_1544()), 0, array_4.Length - 1);
		long tickCount = Environment.TickCount64;
		array_7[num] = tickCount;
		if (tickCount - @long > 10000)
		{
			smethod_2859(tickCount);
		}
		if (!Volatile.Read(in array_6[num]))
		{
			if (!P_2)
			{
				smethod_2857(num);
				return null;
			}
			smethod_2858(num);
		}
		return array_5[num]?.method_1590(P_0);
	}

	internal static Class691? smethod_2855(double P_0, Enum22 P_1)
	{
		int num = Math.Clamp((int)P_1, 0, array_4.Length - 1);
		long tickCount = Environment.TickCount64;
		if (Volatile.Read(in array_6[num]))
		{
			Class609 @class = array_5[num];
			if (@class != null)
			{
				array_7[num] = tickCount;
				return @class.method_1590(P_0);
			}
		}
		long num2 = array_10[num];
		bool num3 = num2 != 0L && tickCount - num2 < 1000 && P_0 != array_11[num];
		array_10[num] = tickCount;
		array_11[num] = P_0;
		if (num3)
		{
			array_7[num] = tickCount;
			smethod_2857(num);
		}
		return smethod_2856(num);
	}

	internal static Class691? smethod_2856(int P_0)
	{
		Class609 @class = Volatile.Read(in array_9[P_0]);
		if (@class != null)
		{
			return @class.array[0];
		}
		lock (object_0)
		{
			@class = array_9[P_0];
			if (@class == null)
			{
				try
				{
					@class = smethod_2860(in array_4[P_0], true);
				}
				catch (Exception)
				{
					return null;
				}
				Volatile.Write(ref array_9[P_0], @class);
				Class955.smethod_4555();
			}
		}
		return @class.array[0];
	}

	internal static void smethod_2857(int P_0)
	{
		if (Interlocked.Exchange(ref array_8[P_0], 1) == 1)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				smethod_2858(P_0);
			}
			finally
			{
				Volatile.Write(ref array_8[P_0], 0);
			}
		});
	}

	internal static void smethod_2858(int P_0)
	{
		lock (@object)
		{
			if (!array_6[P_0])
			{
				try
				{
					array_5[P_0] = smethod_2860(in array_4[P_0]);
				}
				catch (Exception)
				{
				}
				Volatile.Write(ref array_6[P_0], value: true);
				Class955.smethod_4555();
			}
		}
	}

	internal static void smethod_2859(long P_0)
	{
		if (!Monitor.TryEnter(@object))
		{
			return;
		}
		try
		{
			@long = P_0;
			int num = Math.Clamp((int)struct259.method_1544(), 0, array_4.Length - 1);
			for (int i = 0; i < array_4.Length; i++)
			{
				if (i != num && array_6[i] && P_0 - array_7[i] >= 90000)
				{
					array_6[i] = false;
					array_5[i] = null;
				}
			}
		}
		finally
		{
			Monitor.Exit(@object);
		}
	}

	internal static Class609 smethod_2860(in Struct260 style, bool P_1 = false)
	{
		Uri uri = new Uri(StringDecryptor.Decode_1474() + style.method_1570(), UriKind.Absolute);
		if (style.method_1570().EndsWith(StringDecryptor.Decode_1475(), StringComparison.OrdinalIgnoreCase))
		{
			List<Class691> list_1 = new List<Class691>();
			List<double> list_1_0 = new List<double>();
			Struct260 struct260 = style;
			int @int = 0;
			int int_0 = 0;
			int int_1 = 1;
			smethod_2862(uri, P_1 ? 1 : int.MaxValue, delegate(byte[] array5, int num10, int num11, int num8, int num9, double num12)
			{
				if (num8 == 0)
				{
					@int = Math.Min((num9 > 4) ? 240 : 480, struct260.method_1576());
					int_0 = @int * 768 / 480;
					int_1 = ((num9 <= 40) ? 1 : 2);
				}
				if (num8 % int_1 == 0)
				{
					list_1.Add(smethod_2863(array5, num10, num11, in struct260, @int, int_0));
					list_1_0.Add(num12);
				}
				else
				{
					List<double> list = list_1_0;
					list[list.Count - 1] += num12;
				}
			});
			return new Class609(list_1.ToArray(), list_1_0.ToArray());
		}
		if (style.method_1584() > 1)
		{
			BitmapFrame bitmapFrame = BitmapDecoder.Create(uri, BitmapCreateOptions.None, (!P_1) ? BitmapCacheOption.OnLoad : BitmapCacheOption.Default).Frames[0];
			int pixelWidth = bitmapFrame.PixelWidth;
			int num = bitmapFrame.PixelHeight / style.method_1584();
			int num2 = Math.Min(240, style.method_1576());
			int num3 = num2 * 768 / 480;
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(bitmapFrame, PixelFormats.Bgra32, null, 0.0);
			int num4 = (P_1 ? 1 : style.method_1584());
			Class691[] array = new Class691[num4];
			double[] array2 = new double[num4];
			byte[] array3 = new byte[pixelWidth * num * 4];
			for (int num5 = 0; num5 < num4; num5++)
			{
				formatConvertedBitmap.CopyPixels(new Int32Rect(0, num5 * num, pixelWidth, num), array3, pixelWidth * 4, 0);
				array[num5] = smethod_2863(array3, pixelWidth, num, in style, num2, num3);
				array2[num5] = (double)style.method_1586() / 1000.0;
			}
			return new Class609(array, array2);
		}
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = uri;
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		var (array4, num6, num7) = smethod_2861(bitmapImage);
		return new Class609(new Class691[1] { smethod_2863(array4, num6, num7, in style) }, new double[1]);
	}

	internal static (byte[] Px, int W, int H) smethod_2861(BitmapSource P_0)
	{
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(P_0, PixelFormats.Bgra32, null, 0.0);
		int pixelWidth = formatConvertedBitmap.PixelWidth;
		int pixelHeight = formatConvertedBitmap.PixelHeight;
		byte[] array = new byte[pixelWidth * pixelHeight * 4];
		formatConvertedBitmap.CopyPixels(array, pixelWidth * 4, 0);
		return (Px: array, W: pixelWidth, H: pixelHeight);
	}

	internal static void smethod_2862(Uri P_0, int P_1, Delegate0 P_2)
	{
		using Stream bitmapStream = (Application.GetResourceStream(P_0) ?? throw new InvalidOperationException(StringDecryptor.Decode_1476())).Stream;
		GifBitmapDecoder gifBitmapDecoder = new GifBitmapDecoder(bitmapStream, BitmapCreateOptions.PreservePixelFormat, (P_1 != 1) ? BitmapCacheOption.OnLoad : BitmapCacheOption.Default);
		int num = gifBitmapDecoder.Frames[0].PixelWidth;
		int num2 = gifBitmapDecoder.Frames[0].PixelHeight;
		try
		{
			if (gifBitmapDecoder.Metadata?.GetQuery(StringDecryptor.Decode_1477()) is ushort num3 && num3 > 0)
			{
				num = num3;
			}
			if (gifBitmapDecoder.Metadata?.GetQuery(StringDecryptor.Decode_1478()) is ushort num4 && num4 > 0)
			{
				num2 = num4;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1479(), 338, StringDecryptor.Decode_1480());
		}
		byte[] array = new byte[num * num2 * 4];
		int num5 = Math.Min(P_1, gifBitmapDecoder.Frames.Count);
		int num6 = 0;
		foreach (BitmapFrame frame in gifBitmapDecoder.Frames)
		{
			if (num6 >= P_1)
			{
				break;
			}
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int val = 10;
			if (frame.Metadata is BitmapMetadata bitmapMetadata)
			{
				try
				{
					if (bitmapMetadata.GetQuery(StringDecryptor.Decode_1481()) is ushort num10)
					{
						num7 = num10;
					}
					if (bitmapMetadata.GetQuery(StringDecryptor.Decode_1482()) is ushort num11)
					{
						num8 = num11;
					}
					if (bitmapMetadata.GetQuery(StringDecryptor.Decode_1483()) is byte b)
					{
						num9 = b;
					}
					if (bitmapMetadata.GetQuery(StringDecryptor.Decode_1484()) is ushort num12)
					{
						val = num12;
					}
				}
				catch (Exception ex2)
				{
					MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_1479(), 355, StringDecryptor.Decode_1480());
				}
			}
			byte[] array2 = ((num9 == 3) ? ((byte[])array.Clone()) : null);
			(byte[] Px, int W, int H) tuple = smethod_2861(frame);
			byte[] item = tuple.Px;
			int item2 = tuple.W;
			int item3 = tuple.H;
			for (int i = 0; i < item3; i++)
			{
				int num13 = num8 + i;
				if (num13 < 0 || num13 >= num2)
				{
					continue;
				}
				for (int j = 0; j < item2; j++)
				{
					int num14 = num7 + j;
					if (num14 >= 0 && num14 < num)
					{
						int num15 = (i * item2 + j) * 4;
						if (item[num15 + 3] != 0)
						{
							int num16 = (num13 * num + num14) * 4;
							array[num16] = item[num15];
							array[num16 + 1] = item[num15 + 1];
							array[num16 + 2] = item[num15 + 2];
							array[num16 + 3] = item[num15 + 3];
						}
					}
				}
			}
			P_2(array, num, num2, num6++, num5, (double)Math.Max(2, val) / 100.0);
			if (num9 == 2)
			{
				for (int k = Math.Max(0, num8); k < Math.Min(num2, num8 + item3); k++)
				{
					Array.Clear(array, (k * num + Math.Max(0, num7)) * 4, (Math.Min(num, num7 + item2) - Math.Max(0, num7)) * 4);
				}
			}
			else if (array2 != null)
			{
				array = array2;
			}
		}
	}

	internal static Class691 smethod_2863(byte[] P_0, int P_1, int P_2, in Struct260 style, int P_4 = 480, int P_5 = 768)
	{
		byte[] array = new byte[P_4 * P_5 * 4];
		Vector4 vector = style.method_1582();
		for (int i = 0; i < P_5; i++)
		{
			for (int j = 0; j < P_4; j++)
			{
				double num = (double)style.method_1572() + ((double)j + 0.5) / (double)P_4 * (double)style.method_1576() - 0.5;
				double num2 = (double)style.method_1574() + ((double)i + 0.5) / (double)P_5 * (double)style.method_1578() - 0.5;
				Vector4 vector2 = smethod_2865(P_0, P_1, P_2, num, num2);
				smethod_2864(array, j, i, new Vector4(vector.X + (vector2.X - vector.X) * vector2.W, vector.Y + (vector2.Y - vector.Y) * vector2.W, vector.Z + (vector2.Z - vector.Z) * vector2.W, 1f), P_4);
			}
		}
		return new Class691(P_4, P_5, array);
	}

	internal static void smethod_2864(byte[] P_0, int P_1, int P_2, Vector4 P_3, int P_4 = 480)
	{
		int num = (P_2 * P_4 + P_1) * 4;
		P_0[num] = (byte)(Math.Clamp(P_3.Z, 0f, 1f) * 255f);
		P_0[num + 1] = (byte)(Math.Clamp(P_3.Y, 0f, 1f) * 255f);
		P_0[num + 2] = (byte)(Math.Clamp(P_3.X, 0f, 1f) * 255f);
		P_0[num + 3] = byte.MaxValue;
	}

	internal static Vector4 smethod_2865(byte[] P_0, int P_1, int P_2, double P_3, double P_4)
	{
		Struct261 @struct = default(Struct261);
		@struct.@int = P_1;
		@struct.int_0 = P_2;
		@struct.array = P_0;
		int num = (int)Math.Floor(P_3);
		int num2 = (int)Math.Floor(P_4);
		float amount = (float)(P_3 - (double)num);
		float amount2 = (float)(P_4 - (double)num2);
		Vector4 value = Vector4.Lerp(smethod_2874(num, num2, ref @struct), smethod_2874(num + 1, num2, ref @struct), amount);
		Vector4 value2 = Vector4.Lerp(smethod_2874(num, num2 + 1, ref @struct), smethod_2874(num + 1, num2 + 1, ref @struct), amount);
		return Vector4.Lerp(value, value2, amount2);
	}

	[CompilerGenerated]
	internal static void smethod_2866(string P_0, Action P_1)
	{
		int count = list_1.Count;
		int count2 = list_1_2.Count;
		int count3 = list_1_3.Count;
		long num = Class919.smethod_4231();
		P_1();
		if (Class919.smethod_4232())
		{
			Class919.smethod_4234(StringDecryptor.Decode_1503() + P_0, num);
		}
		Class578.smethod_2659(list_1, count, P_0);
		Class578.smethod_2660(list_1_2, count2, P_0);
		Class578.smethod_2661(list_1_3, count3, P_0);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2867(Vector3 P_0, Matrix4x4 P_1)
	{
		return Vector3.Normalize(Vector3.TransformNormal(P_0, P_1));
	}

	[CompilerGenerated]
	internal static void smethod_2868(float P_0, float P_1, float P_2, ref Struct262 P_3, ref Struct263 P_4)
	{
		float num = (P_1 - P_0) * 0.5f - 0.002f;
		if (!(num <= 0.0001f))
		{
			Class591.smethod_2706(list_1, P_3.vector3 + Vector3.TransformNormal(new Vector3(0f, (P_0 + P_1) * 0.5f, 0f), P_3.matrix4x4), P_4.vector3, P_4.vector3_0, P_4.vector3_1, P_2, num, P_2, default(Vector4));
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2869(Vector3 P_0, ref Struct264 P_1)
	{
		Vector3 vector = P_0 - P_1.struct318.vector3;
		return new Vector3(Vector3.Dot(vector, P_1.struct318.vector3_0), vector.Y, Vector3.Dot(vector, P_1.struct318.vector3_1));
	}

	[CompilerGenerated]
	internal static void smethod_2870(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector4 P_5, ref Struct265 P_6)
	{
		P_6.list_1.Add(new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_1,
			vector3_1 = P_2,
			vector3_2 = P_4,
			vector4 = P_5,
			bool_1 = true
		});
		P_6.list_1.Add(new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_2,
			vector3_1 = P_3,
			vector3_2 = P_4,
			vector4 = P_5,
			bool_1 = true
		});
	}

	[CompilerGenerated]
	internal static void smethod_2871(Vector3[] P_0, int P_1, int P_2, int P_3, Vector3 P_4, Vector4 P_5, Class691? image, float P_7, ref Struct265 P_8)
	{
		Struct266 @struct = default(Struct266);
		@struct.class691 = image;
		Struct316 item = new Struct316
		{
			vector3 = P_0[P_1],
			vector3_0 = P_0[P_2],
			vector3_1 = P_0[P_3],
			vector3_2 = P_4,
			vector4 = P_5,
			bool_1 = true,
			vector3_4 = P_8.array[P_1] * P_7,
			vector3_5 = P_8.array[P_2] * P_7,
			vector3_6 = P_8.array[P_3] * P_7,
			vector3_7 = new Vector3(P_8.array_0[P_1], P_8.array_0[P_2], P_8.array_0[P_3])
		};
		if (@struct.class691 != null)
		{
			item.class691 = @struct.class691;
			item.vector2 = smethod_2872(P_1, ref @struct);
			item.vector2_0 = smethod_2872(P_2, ref @struct);
			item.vector2_1 = smethod_2872(P_3, ref @struct);
		}
		P_8.list_1.Add(item);
	}

	[CompilerGenerated]
	internal static Vector2 smethod_2872(int P_0, ref Struct266 P_1)
	{
		return new Vector2((float)(P_1.class691.method_1796() * (P_0 % 9)) / 8f, (float)(P_1.class691.method_1797() * (P_0 / 9)) / 12f);
	}

	[CompilerGenerated]
	internal static void smethod_2873(int P_0, int P_1, int P_2, ref Struct265 P_3)
	{
		smethod_2870(P_3.array_1[P_0], P_3.array_2[P_0], P_3.array_2[P_1], P_3.array_1[P_1], (P_3.array_1[P_0 + P_2] + P_3.array_2[P_1 + P_2]) * 0.5f, P_3.struct260.method_1580(), ref P_3);
	}

	[CompilerGenerated]
	internal static Vector4 smethod_2874(int P_0, int P_1, ref Struct261 P_2)
	{
		P_0 = Math.Clamp(P_0, 0, P_2.@int - 1);
		P_1 = Math.Clamp(P_1, 0, P_2.int_0 - 1);
		int num = (P_1 * P_2.@int + P_0) * 4;
		return new Vector4((float)(int)P_2.array[num + 2] / 255f, (float)(int)P_2.array[num + 1] / 255f, (float)(int)P_2.array[num] / 255f, (float)(int)P_2.array[num + 3] / 255f);
	}
}
