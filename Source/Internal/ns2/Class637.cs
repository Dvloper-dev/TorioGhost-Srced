using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Cosmetics;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns12;
using ns3;
using ns4;

namespace ns2;

internal static class Class637
{
	internal enum Enum25
	{
		enum25,
		enum25_0
	}

	internal struct Struct289 : IEquatable<Struct289>
	{
		[CompilerGenerated]
		internal Enum25 enum25;

		[CompilerGenerated]
		internal Vector2 vector2;

		[CompilerGenerated]
		internal Vector2 vector2_0;

		[CompilerGenerated]
		internal Vector2 vector2_1;

		[CompilerGenerated]
		internal System.Windows.Media.Color color;

		[CompilerGenerated]
		internal float @float;

		public Struct289(Enum25 P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3, System.Windows.Media.Color P_4, float P_5)
		{
			enum25 = P_0;
			vector2 = P_1;
			vector2_0 = P_2;
			vector2_1 = P_3;
			color = P_4;
			@float = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public Enum25 method_1651()
		{
			return enum25;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1652(Enum25 P_0)
		{
			enum25 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector2 method_1653()
		{
			return vector2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1654(Vector2 P_0)
		{
			vector2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector2 method_1655()
		{
			return vector2_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1656(Vector2 P_0)
		{
			vector2_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector2 method_1657()
		{
			return vector2_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1658(Vector2 P_0)
		{
			vector2_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public System.Windows.Media.Color method_1659()
		{
			return color;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1660(System.Windows.Media.Color P_0)
		{
			color = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1661()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1662(float P_0)
		{
			@float = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3681());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1663(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1663(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3682());
			P_0.Append(method_1651().ToString());
			P_0.Append(StringDecryptor.Decode_3683());
			P_0.Append(method_1653().ToString());
			P_0.Append(StringDecryptor.Decode_3684());
			P_0.Append(method_1655().ToString());
			P_0.Append(StringDecryptor.Decode_3685());
			P_0.Append(method_1657().ToString());
			P_0.Append(StringDecryptor.Decode_1261());
			P_0.Append(method_1659().ToString());
			P_0.Append(StringDecryptor.Decode_3686());
			P_0.Append(method_1661().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct289 P_0, Struct289 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct289 P_0, Struct289 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<Enum25>.Default.GetHashCode(enum25) * -1521134295 + EqualityComparer<Vector2>.Default.GetHashCode(vector2)) * -1521134295 + EqualityComparer<Vector2>.Default.GetHashCode(vector2_0)) * -1521134295 + EqualityComparer<Vector2>.Default.GetHashCode(vector2_1)) * -1521134295 + EqualityComparer<System.Windows.Media.Color>.Default.GetHashCode(color)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct289)
			{
				return Equals((Struct289)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct289 P_0)
		{
			if (EqualityComparer<Enum25>.Default.Equals(enum25, P_0.enum25) && EqualityComparer<Vector2>.Default.Equals(vector2, P_0.vector2) && EqualityComparer<Vector2>.Default.Equals(vector2_0, P_0.vector2_0) && EqualityComparer<Vector2>.Default.Equals(vector2_1, P_0.vector2_1) && EqualityComparer<System.Windows.Media.Color>.Default.Equals(color, P_0.color))
			{
				return EqualityComparer<float>.Default.Equals(@float, P_0.@float);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1664(out Enum25 P_0, out Vector2 P_1, out Vector2 P_2, out Vector2 P_3, out System.Windows.Media.Color P_4, out float P_5)
		{
			P_0 = method_1651();
			P_1 = method_1653();
			P_2 = method_1655();
			P_3 = method_1657();
			P_4 = method_1659();
			P_5 = method_1661();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class638
	{
		public static readonly Class638 class638 = new Class638();

		public static Comparison<(int I, double D)> comparison_1;

		internal int method_1665((int I, double D) a, (int I, double D) b)
		{
			return b.D.CompareTo(a.D);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct290
	{
		public Struct315 struct315;

		public float @float;

		public System.Windows.Media.Color color;
	}

	internal static bool @bool;

	internal static bool bool_0 = false;

	internal static double @double = 0.65;

	internal static double double_0 = 0.3;

	internal static double double_1 = 0.4;

	internal static double double_2 = 1.8;

	internal static double double_3 = 1.88;

	internal static Enum27 enum27 = Enum27.enum27;

	internal static bool bool_1;

	internal const double double_4 = 0.65;

	internal static readonly List<Struct294> list_1 = new List<Struct294>(512);

	internal static readonly List<Struct295> list_1_0 = new List<Struct295>(128);

	internal const int @int = 16;

	internal const int int_0 = 9;

	internal const float @float = 0.4f;

	internal const float float_0 = 0.7f;

	internal const float float_1 = 0.42f;

	internal const float float_2 = 28f;

	internal const float float_3 = 0.86f;

	internal const float float_4 = -12f;

	internal const float float_5 = 0.5f;

	internal const float float_6 = 0.5f;

	internal const float float_7 = 28f;

	internal const float float_8 = 0.45f;

	internal const float float_9 = 0.55f;

	internal const float float_10 = 0.85f;

	internal const float float_11 = 1.1f;

	internal static readonly List<Struct289> list_1_1 = new List<Struct289>(512);

	[SpecialName]
	public static nint smethod_3000()
	{
		return HashHelper.smethod_2377();
	}

	public static bool smethod_3001(Enum27 P_0)
	{
		if (P_0 == Enum27.enum27_3 || P_0 == Enum27.enum27_5)
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	internal static bool smethod_3002()
	{
		if (enum27 != Enum27.enum27)
		{
			if (bool_1)
			{
				return smethod_3001(enum27);
			}
			return false;
		}
		return true;
	}

	[SpecialName]
	public static bool smethod_3003()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3004()
	{
		return bool_0;
	}

	[SpecialName]
	public static void smethod_3005(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	public static Enum27 smethod_3006()
	{
		return enum27;
	}

	public static bool smethod_3007(bool P_0, double P_1 = 0.65, double P_2 = 0.3, double P_3 = 0.4, double P_4 = 1.8, double P_5 = 1.88, bool P_6 = false, Enum27 P_7 = Enum27.enum27, bool P_8 = false)
	{
		bool_1 = P_8;
		@double = P_1;
		double_0 = P_2;
		double_1 = P_3;
		double_2 = P_4;
		double_3 = P_5;
		bool_0 = P_6;
		enum27 = P_7;
		if (P_0 != @bool)
		{
			if (P_0)
			{
				smethod_3011();
			}
			else
			{
				smethod_3012();
			}
		}
		return true;
	}

	public static Enum27 smethod_3008(string? P_0)
	{
		string text = (P_0 ?? StringDecryptor.Decode_0()).Trim().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 4:
				switch (text[0])
				{
				case 'd':
					if (!(text == StringDecryptor.Decode_249()))
					{
						break;
					}
					return Enum27.enum27_0;
				case 'p':
					if (!(text == StringDecryptor.Decode_1513()))
					{
						break;
					}
					return Enum27.enum27_1;
				case 'h':
					if (!(text == StringDecryptor.Decode_1514()))
					{
						break;
					}
					return Enum27.enum27_2;
				}
				break;
			case 7:
			{
				char c = text[0];
				if (c != 'c')
				{
					if (c != 'u' || !(text == StringDecryptor.Decode_1516()))
					{
						break;
					}
					return Enum27.enum27_7;
				}
				if (!(text == StringDecryptor.Decode_1515()))
				{
					break;
				}
				goto IL_0162;
			}
			case 6:
				switch (text[0])
				{
				case 'g':
					if (!(text == StringDecryptor.Decode_1518()))
					{
						break;
					}
					return Enum27.enum27_4;
				case 't':
					if (!(text == StringDecryptor.Decode_1519()))
					{
						break;
					}
					return Enum27.enum27_6;
				}
				break;
			case 8:
				if (!(text == StringDecryptor.Decode_1517()))
				{
					break;
				}
				goto IL_0162;
			case 3:
				if (!(text == StringDecryptor.Decode_1432()))
				{
					break;
				}
				goto IL_0162;
			case 13:
				{
					if (!(text == StringDecryptor.Decode_1520()))
					{
						break;
					}
					return Enum27.enum27_5;
				}
				IL_0162:
				return Enum27.enum27_3;
			}
		}
		return Enum27.enum27;
	}

	public static string smethod_3009(Enum27 P_0)
	{
		return P_0 switch
		{
			Enum27.enum27_0 => StringDecryptor.Decode_249(), 
			Enum27.enum27_1 => StringDecryptor.Decode_1513(), 
			Enum27.enum27_2 => StringDecryptor.Decode_1514(), 
			Enum27.enum27_3 => StringDecryptor.Decode_1515(), 
			Enum27.enum27_4 => StringDecryptor.Decode_1518(), 
			Enum27.enum27_5 => StringDecryptor.Decode_1520(), 
			Enum27.enum27_6 => StringDecryptor.Decode_1519(), 
			Enum27.enum27_7 => StringDecryptor.Decode_1516(), 
			_ => StringDecryptor.Decode_1521(), 
		};
	}

	public static void smethod_3010()
	{
	}

	public static void smethod_3011()
	{
		if (!@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1522(), true);
		}
	}

	public static void smethod_3012()
	{
		@bool = false;
		HashHelper.smethod_2389(StringDecryptor.Decode_1522(), false);
	}

	public static void smethod_3013()
	{
		HashHelper.smethod_2391();
	}

	public static System.Windows.Media.Color smethod_3014()
	{
		return Class259.smethod_1404();
	}

	internal static bool smethod_3015(out Struct315 P_0)
	{
		P_0 = default(Struct315);
		if (@bool)
		{
			return RenderHelper.smethod_3269(out P_0);
		}
		return false;
	}

	internal static void smethod_3016(in Struct315 f)
	{
		MathHelper.smethod_2934(enum27, @double / 0.65, double_3, in f, list_1, list_1_0);
	}

	internal static bool smethod_3017(out List<Struct294> P_0, out List<Struct295> P_1)
	{
		P_0 = list_1;
		P_1 = list_1_0;
		if (enum27 == Enum27.enum27 || !smethod_3015(out var f))
		{
			return false;
		}
		smethod_3016(in f);
		return true;
	}

	internal static void smethod_3018(DirectRenderContext P_0)
	{
		if (smethod_3002() && smethod_3015(out var f))
		{
			smethod_3026(P_0, in f);
		}
	}

	internal static System.Windows.Media.Color smethod_3019()
	{
		System.Windows.Media.Color result = smethod_3014();
		float num = Class578.smethod_2655(StringDecryptor.Decode_1523());
		if (num == 0f)
		{
			return result;
		}
		Vector4 vector = Class578.smethod_2663(new Vector4((float)(int)result.R / 255f, (float)(int)result.G / 255f, (float)(int)result.B / 255f, 1f), num);
		return System.Windows.Media.Color.FromRgb((byte)(vector.X * 255f), (byte)(vector.Y * 255f), (byte)(vector.Z * 255f));
	}

	internal static System.Windows.Media.Color smethod_3020(System.Windows.Media.Color P_0, float P_1)
	{
		return System.Windows.Media.Color.FromArgb((byte)Math.Clamp(P_1 * 255f, 0f, 255f), P_0.R, P_0.G, P_0.B);
	}

	internal static System.Windows.Media.Color smethod_3021(System.Windows.Media.Color P_0, float P_1)
	{
		return System.Windows.Media.Color.FromRgb((byte)Math.Clamp((float)(int)P_0.R * P_1, 0f, 255f), (byte)Math.Clamp((float)(int)P_0.G * P_1, 0f, 255f), (byte)Math.Clamp((float)(int)P_0.B * P_1, 0f, 255f));
	}

	internal static System.Windows.Media.Color smethod_3022(System.Windows.Media.Color P_0, float P_1)
	{
		Vector4 vector = Class578.smethod_2663(new Vector4((float)(int)P_0.R / 255f, (float)(int)P_0.G / 255f, (float)(int)P_0.B / 255f, 1f), P_1);
		return System.Windows.Media.Color.FromRgb((byte)Math.Clamp(vector.X * 255f, 0f, 255f), (byte)Math.Clamp(vector.Y * 255f, 0f, 255f), (byte)Math.Clamp(vector.Z * 255f, 0f, 255f));
	}

	internal static System.Windows.Media.Color smethod_3023(System.Windows.Media.Color P_0, System.Windows.Media.Color P_1, float P_2)
	{
		return System.Windows.Media.Color.FromRgb((byte)((float)(int)P_0.R + (float)(P_1.R - P_0.R) * P_2), (byte)((float)(int)P_0.G + (float)(P_1.G - P_0.G) * P_2), (byte)((float)(int)P_0.B + (float)(P_1.B - P_0.B) * P_2));
	}

	internal static System.Windows.Media.Color smethod_3024(System.Windows.Media.Color P_0, float P_1)
	{
		return System.Windows.Media.Color.FromRgb((byte)((float)(int)P_0.R + (float)(255 - P_0.R) * P_1), (byte)((float)(int)P_0.G + (float)(255 - P_0.G) * P_1), (byte)((float)(int)P_0.B + (float)(255 - P_0.B) * P_1));
	}

	internal static bool smethod_3025(in Struct315 f)
	{
		list_1_1.Clear();
		if (f.@int == 0)
		{
			return false;
		}
		double num = f.double_3;
		double num2 = f.double_4;
		double double_ = f.double_5;
		double num3 = (f.@bool ? ((double)f.vector3_2.X) : f.double_0);
		double num4 = (f.@bool ? ((double)f.vector3_2.Y) : f.double_1);
		double num5 = (f.@bool ? ((double)f.vector3_2.Z) : f.double_2);
		float num6 = f.float_0;
		int num7 = f.@int;
		Struct290 @struct = default(Struct290);
		@struct.struct315 = f;
		double num8 = (MathHelper.smethod_2937(in f, double_3) ?? (num2 + double_3)) + 0.10000000149011612;
		double num9 = num8 + double_0;
		double num10 = num - num3;
		double num11 = num8 - num4;
		double num12 = double_ - num5;
		double num13 = Math.Sqrt(num10 * num10 + num11 * num11 + num12 * num12);
		double num14 = Math.Pow((num7 != 2) ? ((num6 < 0f) ? ((double)Math.Abs(num6) / 90.0) : 0.0) : ((num6 > 0f) ? ((double)num6 / 90.0) : 0.0), 3.0);
		double num15 = 1.0 + num13 / 4.0 * num14 * 0.4;
		double num16 = @double * num15;
		Vector2? vector = smethod_3029(num, num9, double_, ref @struct);
		if (!vector.HasValue)
		{
			return false;
		}
		Vector2 value = vector.Value;
		Vector2?[] array = new Vector2?[16];
		(double, double)[] array2 = new(double, double)[16];
		for (int i = 0; i < 16; i++)
		{
			double num17 = (double)i * 22.5 * (Math.PI / 180.0);
			array2[i] = (num + num16 * Math.Cos(num17), double_ + num16 * Math.Sin(num17));
			array[i] = smethod_3029(array2[i].Item1, num8, array2[i].Item2, ref @struct);
		}
		@struct.color = smethod_3019();
		@struct.@float = (float)((double)(Environment.TickCount64 % 3000) / 3000.0 * 360.0);
		List<(int, double)> list = new List<(int, double)>(16);
		for (int j = 0; j < 16; j++)
		{
			int num18 = (j + 1) % 16;
			if (array[j].HasValue && array[num18].HasValue)
			{
				double num19 = (num + array2[j].Item1 + array2[num18].Item1) / 3.0 - num3;
				double num20 = (num9 + 2.0 * num8) / 3.0 - num4;
				double num21 = (double_ + array2[j].Item2 + array2[num18].Item2) / 3.0 - num5;
				list.Add((j, num19 * num19 + num20 * num20 + num21 * num21));
			}
		}
		list.Sort(((int I, double D) a, (int I, double D) b) => b.D.CompareTo(a.D));
		float num22 = Math.Clamp(0.4f + (float)double_1 * 0.75f, 0f, 0.92f);
		Vector3 vector2 = Vector3.Normalize(Vector3.Normalize(new Vector3((float)(num3 - num), 0f, (float)(num5 - double_)) + new Vector3(0.0001f, 0f, 0f)) * 0.6f + new Vector3(0.35f, 1.2f, 0.2f));
		float num23 = (float)Math.Max(0.01, double_0);
		float y = (float)Math.Max(0.01, num16);
		foreach (var item2 in list)
		{
			int item = item2.Item1;
			double num24 = ((double)item + 0.5) * 22.5 * (Math.PI / 180.0);
			Vector3 vector3 = Vector3.Normalize(new Vector3((float)Math.Cos(num24) * num23, y, (float)Math.Sin(num24) * num23));
			Vector3 vector4 = Vector3.Normalize(-new Vector3((float)(num + num16 * 0.5 * Math.Cos(num24) - num3), (float)((num9 + num8) / 2.0 - num4), (float)(double_ + num16 * 0.5 * Math.Sin(num24) - num5)));
			Vector3 vector5 = Vector3.Normalize(vector2 + vector4);
			float num25 = 0.5f + 0.5f * Math.Max(0f, Vector3.Dot(vector3, vector2));
			float num26 = 0.45f * MathF.Pow(Math.Max(0f, Vector3.Dot(vector3, vector5)), 28f);
			System.Windows.Media.Color color = smethod_3030(item, ref @struct);
			System.Windows.Media.Color color2 = smethod_3024(smethod_3022(color, 28f), 0.42f);
			System.Windows.Media.Color color3 = smethod_3021(smethod_3022(color, -12f), 0.86f);
			Vector2 value2 = array[item].Value;
			Vector2 value3 = array[(item + 1) % 16].Value;
			for (int num27 = 0; num27 < 9; num27++)
			{
				float num28 = (float)num27 / 9f;
				float num29 = (float)(num27 + 1) / 9f;
				float num30 = MathF.Pow((num28 + num29) * 0.5f, 0.8f);
				System.Windows.Media.Color color4 = smethod_3020(smethod_3024(smethod_3021(smethod_3023(color2, color3, num30), num25), Math.Min(1f, num26 * (1f - 0.5f * num30))), num22 * (0.7f + 0.3f * num30));
				Vector2 vector6 = Vector2.Lerp(value, value2, num28);
				Vector2 vector7 = Vector2.Lerp(value, value3, num28);
				Vector2 vector8 = Vector2.Lerp(value, value2, num29);
				Vector2 vector9 = Vector2.Lerp(value, value3, num29);
				if (num27 == 0)
				{
					list_1_1.Add(new Struct289(Enum25.enum25, value, vector8, vector9, color4, 0f));
					continue;
				}
				list_1_1.Add(new Struct289(Enum25.enum25, vector6, vector8, vector9, color4, 0f));
				list_1_1.Add(new Struct289(Enum25.enum25, vector6, vector9, vector7, color4, 0f));
			}
		}
		for (int num31 = 0; num31 < 16; num31++)
		{
			int num32 = (num31 + 1) % 16;
			if (array[num31].HasValue && array[num32].HasValue)
			{
				list_1_1.Add(new Struct289(Enum25.enum25_0, array[num31].Value, array[num32].Value, default(Vector2), smethod_3020(smethod_3021(smethod_3030(num31, ref @struct), 0.55f), 0.85f), 1.1f));
			}
		}
		return true;
	}

	internal static void smethod_3026(DirectRenderContext P_0, in Struct315 f)
	{
		if (!smethod_3025(in f))
		{
			return;
		}
		ID2D1DeviceContext deviceContext = P_0.DeviceContext;
		AntialiasMode antialiasMode = deviceContext.AntialiasMode;
		deviceContext.AntialiasMode = AntialiasMode.Aliased;
		try
		{
			foreach (Struct289 item in list_1_1)
			{
				if (item.method_1651() == Enum25.enum25)
				{
					P_0.FillPolygon(new Vector2[3]
					{
						item.method_1653(),
						item.method_1655(),
						item.method_1657()
					}, smethod_3031(item.method_1659()));
				}
			}
		}
		finally
		{
			deviceContext.AntialiasMode = antialiasMode;
		}
		foreach (Struct289 item2 in list_1_1)
		{
			if (item2.method_1651() == Enum25.enum25_0)
			{
				P_0.DrawLine(item2.method_1653(), item2.method_1655(), smethod_3031(item2.method_1659()), item2.method_1661());
			}
		}
	}

	public static void smethod_3027(DirectRenderContext P_0)
	{
		if (!smethod_3015(out var f))
		{
			return;
		}
		if (enum27 != Enum27.enum27)
		{
			smethod_3016(in f);
			RenderHelper.smethod_3298(P_0, list_1, list_1_0);
			if (smethod_3002())
			{
				smethod_3026(P_0, in f);
			}
		}
		else
		{
			smethod_3026(P_0, in f);
		}
	}

	internal static void smethod_3028()
	{
		HashHelper.smethod_2380(CosmeticsSettings.Instance.ShowOnStream);
		Class639 @class = Class639.smethod_3032();
		double num = ((@class.property_306 > 1.0) ? (@class.property_306 / 100.0) : @class.property_306);
		smethod_3005(@class.property_308);
		smethod_3007(NotificationState.smethod_4609(StringDecryptor.Decode_1456()), @class.property_304, @class.property_305, num, 1.8, @class.property_307, @class.property_308, smethod_3008(@class.property_303), @class.property_309);
		Class608.smethod_2843();
	}

	[CompilerGenerated]
	internal static Vector2? smethod_3029(double P_0, double P_1, double P_2, ref Struct290 P_3)
	{
		(double, double)? tuple = RenderHelper.smethod_3276(in P_3.struct315, new Vector3((float)P_0, (float)P_1, (float)P_2));
		if (tuple.HasValue)
		{
			return new Vector2((float)tuple.Value.Item1, (float)tuple.Value.Item2);
		}
		return null;
	}

	[CompilerGenerated]
	internal static System.Windows.Media.Color smethod_3030(int P_0, ref Struct290 P_1)
	{
		if (!bool_0)
		{
			return P_1.color;
		}
		return Class914.smethod_4220(P_1.@float + (float)P_0 * 22.5f, 1f, 1f);
	}

	[CompilerGenerated]
	internal static Color4 smethod_3031(System.Windows.Media.Color P_0)
	{
		return new Color4((float)(int)P_0.R / 255f, (float)(int)P_0.G / 255f, (float)(int)P_0.B / 255f, (float)(int)P_0.A / 255f);
	}
}
