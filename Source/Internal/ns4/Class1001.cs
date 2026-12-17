using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns4;

internal static class Class1001
{
	public readonly struct Struct439 : IEquatable<Struct439>
	{
		[CompilerGenerated]
		private readonly float @float;

		[CompilerGenerated]
		private readonly float float_0;

		public Struct439(float P_0, float P_1)
		{
			@float = P_0;
			float_0 = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2501()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2502(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2503()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2504(float P_0)
		{
			float_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3753());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2505(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_2505(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3754());
			P_0.Append(method_2501().ToString());
			P_0.Append(StringDecryptor.Decode_3755());
			P_0.Append(method_2503().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct439 P_0, Struct439 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct439 P_0, Struct439 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<float>.Default.GetHashCode(@float) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct439)
			{
				return Equals((Struct439)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct439 P_0)
		{
			if (EqualityComparer<float>.Default.Equals(@float, P_0.@float))
			{
				return EqualityComparer<float>.Default.Equals(float_0, P_0.float_0);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_2506(out float P_0, out float P_1)
		{
			P_0 = method_2501();
			P_1 = method_2503();
		}
	}

	public enum Enum50
	{
		enum50,
		enum50_0,
		enum50_1
	}

	public readonly struct Struct440 : IEquatable<Struct440>
	{
		[CompilerGenerated]
		private readonly string @string;

		[CompilerGenerated]
		private readonly float @float;

		[CompilerGenerated]
		private readonly string string_0;

		[CompilerGenerated]
		private readonly Enum50 enum50;

		[CompilerGenerated]
		private readonly float float_0;

		public Struct440(string P_0, float P_1, string P_2, Enum50 P_3, float P_4 = 0f)
		{
			@string = P_0;
			@float = P_1;
			string_0 = P_2;
			enum50 = P_3;
			float_0 = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2507()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2508(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2509()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2510(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2511()
		{
			return string_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2512(string P_0)
		{
			string_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Enum50 method_2513()
		{
			return enum50;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2514(Enum50 P_0)
		{
			enum50 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2515()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2516(float P_0)
		{
			float_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3849());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2517(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_2517(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3850());
			P_0.Append((object?)method_2507());
			P_0.Append(StringDecryptor.Decode_3851());
			P_0.Append(method_2509().ToString());
			P_0.Append(StringDecryptor.Decode_3852());
			P_0.Append((object?)method_2511());
			P_0.Append(StringDecryptor.Decode_3853());
			P_0.Append(method_2513().ToString());
			P_0.Append(StringDecryptor.Decode_3854());
			P_0.Append(method_2515().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct440 P_0, Struct440 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct440 P_0, Struct440 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(string_0)) * -1521134295 + EqualityComparer<Enum50>.Default.GetHashCode(enum50)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct440)
			{
				return Equals((Struct440)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct440 P_0)
		{
			if (EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<string>.Default.Equals(string_0, P_0.string_0) && EqualityComparer<Enum50>.Default.Equals(enum50, P_0.enum50))
			{
				return EqualityComparer<float>.Default.Equals(float_0, P_0.float_0);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_2518(out string P_0, out float P_1, out string P_2, out Enum50 P_3, out float P_4)
		{
			P_0 = method_2507();
			P_1 = method_2509();
			P_2 = method_2511();
			P_3 = method_2513();
			P_4 = method_2515();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Struct441
	{
		public (float Pitch, int Ticks, double Err) valueTuple_3;

		public double @double;

		public float @float;

		public double double_0;

		public double double_1;

		public Struct439 struct439;

		public int @int;
	}

	public static readonly Dictionary<string, Struct439> dictionary_2 = new Dictionary<string, Struct439>(StringComparer.Ordinal)
	{
		[StringDecryptor.Decode_730()] = new Struct439(0.03f, 0.99f),
		[StringDecryptor.Decode_729()] = new Struct439(0.05f, 0.99f),
		[StringDecryptor.Decode_1803()] = new Struct439(0.05f, 0.99f),
		[StringDecryptor.Decode_731()] = new Struct439(0.03f, 0.99f),
		[StringDecryptor.Decode_732()] = new Struct439(0.03f, 0.99f),
		[StringDecryptor.Decode_922()] = new Struct439(0.05f, 0.99f),
		[StringDecryptor.Decode_1804()] = new Struct439(0.05f, 0.99f),
		[StringDecryptor.Decode_1805()] = new Struct439(0.07f, 0.99f),
		[StringDecryptor.Decode_1813()] = new Struct439(0f, 1f),
		[StringDecryptor.Decode_1815()] = new Struct439(0.03f, 0.92f)
	};

	private static readonly Struct440[] array = new Struct440[10]
	{
		new Struct440(StringDecryptor.Decode_730(), 1.5f, StringDecryptor.Decode_730(), Enum50.enum50),
		new Struct440(StringDecryptor.Decode_731(), 1.5f, StringDecryptor.Decode_731(), Enum50.enum50),
		new Struct440(StringDecryptor.Decode_732(), 1.5f, StringDecryptor.Decode_732(), Enum50.enum50),
		new Struct440(StringDecryptor.Decode_733(), 1.5f, StringDecryptor.Decode_1813(), Enum50.enum50),
		new Struct440(StringDecryptor.Decode_766(), 0.7f, StringDecryptor.Decode_1805(), Enum50.enum50, -20f),
		new Struct440(StringDecryptor.Decode_922(), 0.5f, StringDecryptor.Decode_922(), Enum50.enum50, -20f),
		new Struct440(StringDecryptor.Decode_1804(), 0.5f, StringDecryptor.Decode_1804(), Enum50.enum50, -20f),
		new Struct440(StringDecryptor.Decode_570(), 1.5f, StringDecryptor.Decode_1815(), Enum50.enum50),
		new Struct440(StringDecryptor.Decode_723(), 3f, StringDecryptor.Decode_729(), Enum50.enum50_0),
		new Struct440(StringDecryptor.Decode_722(), 2.5f, StringDecryptor.Decode_1803(), Enum50.enum50_1)
	};

	public static string smethod_4654(string? name)
	{
		string text = (name ?? StringDecryptor.Decode_0()).ToLowerInvariant();
		int num = text.IndexOf(':');
		if (num < 0)
		{
			return text;
		}
		string text2 = text;
		int num2 = num + 1;
		return text2.Substring(num2, text2.Length - num2);
	}

	public static string smethod_4655()
	{
		int num = Class103.smethod_969();
		if (num >= 0 && num <= 8)
		{
			Struct77[] array = Class103.smethod_602();
			if (array != null && num < array.Length)
			{
				Struct77 @struct = array[num];
				if (@struct.method_817())
				{
					return StringDecryptor.Decode_0();
				}
				string text = smethod_4654((@struct.method_811().Length > 0) ? @struct.method_811() : @struct.method_805());
				if (text.Length > 0)
				{
					return text;
				}
			}
		}
		return smethod_4654(Class103.smethod_656());
	}

	public static Struct440? smethod_4656(string? P_0)
	{
		string text = smethod_4654(P_0);
		if (text.Length == 0)
		{
			return null;
		}
		Struct440[] array = Class1001.array;
		for (int i = 0; i < array.Length; i++)
		{
			Struct440 value = array[i];
			if (text == value.method_2507())
			{
				return value;
			}
		}
		return null;
	}

	public static float smethod_4657(long P_0)
	{
		float num = (float)Math.Max(0L, P_0) / 1000f;
		return Math.Min(1f, (num * num + 2f * num) / 3f);
	}

	public static (float Pitch, float Yaw, int Ticks, double Err)? smethod_4658(Vector3 P_0, Vector3 P_1, float P_2, Struct439 P_3, int P_4 = 100)
	{
		Struct441 @struct = default(Struct441);
		@struct.@float = P_2;
		@struct.struct439 = P_3;
		@struct.@int = P_4;
		double num = P_1.X - P_0.X;
		double num2 = P_1.Z - P_0.Z;
		@struct.double_0 = Math.Sqrt(num * num + num2 * num2);
		float item = (float)(Math.Atan2(0.0 - num, num2) * (180.0 / Math.PI));
		@struct.double_1 = P_1.Y - P_0.Y;
		if (@struct.double_0 < 0.3)
		{
			return null;
		}
		@struct.@double = Math.Max(0.25, @struct.double_0 * 0.02);
		@struct.valueTuple_3 = (Pitch: 0f, Ticks: 0, Err: double.MaxValue);
		smethod_4660(-80f, 80f, 1f, true, ref @struct);
		if (@struct.valueTuple_3.Err == double.MaxValue)
		{
			return null;
		}
		float item2 = @struct.valueTuple_3.Pitch;
		smethod_4660(item2 - 1f, item2 + 1f, 0.05f, false, ref @struct);
		return (@struct.valueTuple_3.Pitch, item, @struct.valueTuple_3.Ticks, @struct.valueTuple_3.Err);
	}

	public static Vector3 smethod_4659(float P_0, float P_1)
	{
		double num = (double)P_0 * Math.PI / 180.0;
		double num2 = (double)P_1 * Math.PI / 180.0;
		return new Vector3((float)((0.0 - Math.Sin(num2)) * Math.Cos(num)), (float)(0.0 - Math.Sin(num)), (float)(Math.Cos(num2) * Math.Cos(num)));
	}

	[CompilerGenerated]
	internal static void smethod_4660(float P_0, float P_1, float P_2, bool P_3, ref Struct441 P_4)
	{
		float num = P_1;
		while (num >= P_0 && (!P_3 || !(P_4.valueTuple_3.Err < P_4.@double)))
		{
			double num2 = (double)num * Math.PI / 180.0;
			double num3 = (double)P_4.@float * Math.Cos(num2);
			double num4 = (double)(0f - P_4.@float) * Math.Sin(num2);
			double num5 = 0.0;
			double num6 = 0.0;
			for (int i = 1; i <= P_4.@int; i++)
			{
				double num7 = num5 + num3;
				double num8 = num6 + num4;
				if (num7 >= P_4.double_0)
				{
					double num9 = (P_4.double_0 - num5) / Math.Max(1E-06, num3);
					double num10 = Math.Abs(num6 + (num8 - num6) * num9 - P_4.double_1);
					if (num10 < P_4.valueTuple_3.Err)
					{
						P_4.valueTuple_3 = (Pitch: num, Ticks: i, Err: num10);
					}
					break;
				}
				num5 = num7;
				num6 = num8;
				num3 *= (double)P_4.struct439.method_2503();
				num4 = num4 * (double)P_4.struct439.method_2503() - (double)P_4.struct439.method_2501();
				if (num3 < 0.01)
				{
					break;
				}
			}
			num -= P_2;
		}
	}
}
