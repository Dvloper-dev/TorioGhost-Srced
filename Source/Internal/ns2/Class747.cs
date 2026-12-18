using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns3;
using ns4;

namespace ns2;

internal static class Class747
{
	internal struct Struct336
	{
		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public double double_4;

		public long @long;

		public long long_0;

		public double double_5;

		public double double_6;

		public double double_7;

		public int @int;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct337
	{
		public double @double;

		public Vector2 vector2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct338
	{
		public Vector2 vector2;
	}

	internal const int @int = 1;

	internal static readonly List<Struct336> list_1 = new List<Struct336>();

	internal static readonly Random random = new Random();

	internal static bool @bool;

	internal static bool bool_0;

	internal static long @long;

	internal static int int_0 = 0;

	internal static int int_1 = 10;

	internal static double @double = 1.0;

	internal static bool bool_1 = false;

	internal static bool bool_2 = false;

	internal static SolidColorBrush solidColorBrush = smethod_3588(System.Windows.Media.Color.FromRgb(byte.MaxValue, 105, 180));

	internal static System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(byte.MaxValue, 105, 180);

	[SpecialName]
	public static nint smethod_3575()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	public static bool smethod_3576()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3577()
	{
		return bool_2;
	}

	[SpecialName]
	public static void smethod_3578(bool P_0)
	{
		bool_2 = P_0;
	}

	public static bool smethod_3579(bool P_0, int P_1 = 0, int P_2 = 10, double P_3 = 1.0, bool P_4 = false, bool P_5 = false)
	{
		int_0 = P_1;
		int_1 = P_2;
		@double = P_3;
		bool_1 = P_4;
		bool_2 = P_5;
		if (P_0 != @bool)
		{
			if (P_0)
			{
				smethod_3581();
			}
			else
			{
				smethod_3582();
			}
		}
		return true;
	}

	public static void smethod_3580()
	{
	}

	public static void smethod_3581()
	{
		if (!@bool)
		{
			@bool = true;
			Class891.smethod_4185().method_2189();
			HashHelper.smethod_2389(StringDecryptor.Decode_1296(), true);
		}
	}

	public static void smethod_3582()
	{
		@bool = false;
		lock (list_1)
		{
			list_1.Clear();
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1296(), false);
	}

	public static void smethod_3583()
	{
		smethod_3582();
	}

	public static void smethod_3584()
	{
		HashHelper.smethod_2391();
	}

	internal static void smethod_3585()
	{
		if (!@bool)
		{
			return;
		}
		bool num = Class879.smethod_4116(1);
		long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		if (num && !bool_0 && num2 - @long > 150 && smethod_3586(out var num3, out var num4, out var num5))
		{
			@long = num2;
			smethod_3587(num3, num4, num5);
		}
		bool_0 = default!;
		lock (list_1)
		{
			double num6 = 0.016;
			for (int num7 = list_1.Count - 1; num7 >= 0; num7--)
			{
				Struct336 value = list_1[num7];
				if (num2 - value.@long >= value.long_0)
				{
					list_1.RemoveAt(num7);
				}
				else
				{
					value.@double += value.double_2 * num6;
					value.double_0 += value.double_3 * num6;
					value.double_1 += value.double_4 * num6;
					value.double_3 -= 0.6 * num6;
					value.double_2 *= 0.96;
					value.double_4 *= 0.96;
					value.double_6 += value.double_7 * num6;
					list_1[num7] = value;
				}
			}
		}
	}

	internal static bool smethod_3586(out double P_0, out double P_1, out double P_2)
	{
		P_0 = (P_1 = (P_2 = 0.0));
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		(float, float)? tuple2 = ClientCore.smethod_691();
		if (!tuple2.HasValue)
		{
			return false;
		}
		double num = 1.62;
		double num2 = (double)tuple2.Value.Item1 * (Math.PI / 180.0);
		double num3 = (double)tuple2.Value.Item2 * (Math.PI / 180.0);
		double num4 = (0.0 - Math.Sin(num2)) * Math.Cos(num3);
		double num5 = 0.0 - Math.Sin(num3);
		double num6 = Math.Cos(num2) * Math.Cos(num3);
		if (Class891.smethod_4185().method_2185())
		{
			double num7 = 3.0;
			P_0 = (double)tuple.Value.Item1 + num4 * num7;
			P_1 = (double)tuple.Value.Item2 - num + 1.2 + num5 * num7;
			P_2 = (double)tuple.Value.Item3 + num6 * num7;
			return true;
		}
		(int, List<(float, float, float, nint, string)>) tuple3 = ClientCore.smethod_838(tuple.Value.Item4);
		if (tuple3.Item2 != null && tuple3.Item2.Count > 0)
		{
			double num8 = tuple.Value.Item1;
			double num9 = (double)tuple.Value.Item2 - num + 1.62;
			double num10 = tuple.Value.Item3;
			double num11 = 4.2;
			bool flag = false;
			foreach (var item in tuple3.Item2)
			{
				double num12 = (double)item.Item1 - num8;
				double num13 = (double)item.Item2 - num + 0.9 - num9;
				double num14 = (double)item.Item3 - num10;
				double num15 = Math.Sqrt(num12 * num12 + num13 * num13 + num14 * num14);
				if (!(num15 > 4.2) && !(num15 < 0.1) && (num12 * num4 + num13 * num5 + num14 * num6) / num15 > 0.85 && num15 < num11)
				{
					num11 = num15;
					P_0 = item.Item1;
					P_1 = (double)item.Item2 - num + 0.9;
					P_2 = item.Item3;
					flag = true;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_3587(double P_0, double P_1, double P_2)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		lock (list_1)
		{
			for (int i = 0; i < int_1; i++)
			{
				double num2 = 1.2 + random.NextDouble() * 2.2;
				double num3 = random.NextDouble() * Math.PI * 2.0;
				double num4 = (random.NextDouble() - 0.4) * Math.PI * 0.5;
				double double_ = Math.Cos(num3) * Math.Cos(num4) * num2;
				double double_2 = Math.Sin(num4) * num2 + 0.8;
				double double_3 = Math.Sin(num3) * Math.Cos(num4) * num2;
				list_1.Add(new Struct336
				{
					@double = P_0 + (random.NextDouble() - 0.5) * 0.4,
					double_0 = P_1 + (random.NextDouble() - 0.5) * 0.4,
					double_1 = P_2 + (random.NextDouble() - 0.5) * 0.4,
					double_2 = double_,
					double_3 = double_2,
					double_4 = double_3,
					@long = num,
					long_0 = 450 + random.Next(350),
					double_5 = (6.0 + random.NextDouble() * 8.0) * @double,
					double_6 = random.NextDouble() * 360.0,
					double_7 = (random.NextDouble() - 0.5) * 400.0,
					@int = int_0
				});
			}
		}
	}

	internal static SolidColorBrush smethod_3588(System.Windows.Media.Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		if (solidColorBrush.CanFreeze)
		{
			solidColorBrush.Freeze();
		}
		return solidColorBrush;
	}

	public static System.Windows.Media.Color smethod_3589()
	{
		return Class259.smethod_1407(Class748.smethod_3597().property_334);
	}

	public static void smethod_3590(DirectRenderContext P_0)
	{
		if (!@bool || !WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		Struct336[] array;
		lock (list_1)
		{
			if (list_1.Count == 0)
			{
				return;
			}
			array = list_1.ToArray();
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (!@struct.HasValue)
		{
			return;
		}
		Struct214 valueOrDefault = @struct.GetValueOrDefault();
		double double_ = valueOrDefault.double_3;
		double num = Math.Max(0.2, double_ / 1080.0);
		long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		System.Windows.Media.Color color = smethod_3589();
		float num3 = (float)((double)(Environment.TickCount64 % 3000) / 3000.0 * 360.0);
		for (int i = 0; i < array.Length; i++)
		{
			Struct336 struct2 = array[i];
			(double, double, double)? tuple = valueOrDefault.method_1385(struct2.@double, struct2.double_0, struct2.double_1);
			if (tuple.HasValue)
			{
				double value = 1.0 - (double)(num2 - struct2.@long) / (double)struct2.long_0;
				value = Math.Clamp(value, 0.0, 1.0);
				float num4 = (float)(value * 0.94);
				Vector2 vector = new Vector2((float)tuple.Value.Item1, (float)tuple.Value.Item2);
				double num5 = Math.Max(0.1, tuple.Value.Item3);
				double num6 = Math.Clamp(2.5 / num5, 0.2, 1.8);
				float num7 = (float)(struct2.double_5 * num * num6 * (0.4 + value * 0.6));
				System.Windows.Media.Color color2 = (bool_2 ? Class914.smethod_4220(num3 + (float)i * 36f, 1f, 1f) : color);
				switch (struct2.@int)
				{
				case 0:
					smethod_3591(P_0, vector, num7, struct2.double_6, color2, num4, bool_1);
					break;
				case 1:
					smethod_3592(P_0, vector, (float)((double)num7 * (1.5 - value * 0.5)), color2, num4, bool_1);
					break;
				default:
					smethod_3593(P_0, vector, num7 * 1.2f, color2, num4, bool_1);
					break;
				}
			}
		}
	}

	internal static void smethod_3591(DirectRenderContext P_0, Vector2 P_1, float P_2, double P_3, System.Windows.Media.Color P_4, float P_5, bool P_6)
	{
		Struct337 @struct = default(Struct337);
		@struct.@double = P_3;
		@struct.vector2 = P_1;
		if (P_6)
		{
			Color4 color = new Color4((float)(int)P_4.R / 255f, (float)(int)P_4.G / 255f, (float)(int)P_4.B / 255f, P_5 * 0.25f);
			Color4 color2 = new Color4((float)(int)P_4.R / 255f, (float)(int)P_4.G / 255f, (float)(int)P_4.B / 255f, P_5 * 0.45f);
			P_0.FillPolygon(smethod_3595(P_2 * 1.45f, ref @struct), color);
			P_0.FillPolygon(smethod_3595(P_2 * 1.2f, ref @struct), color2);
		}
		P_0.FillPolygon(color: new Color4((float)(int)P_4.R / 255f, (float)(int)P_4.G / 255f, (float)(int)P_4.B / 255f, P_5), points: smethod_3595(P_2, ref @struct));
	}

	internal static void smethod_3592(DirectRenderContext P_0, Vector2 P_1, float P_2, System.Windows.Media.Color P_3, float P_4, bool P_5)
	{
		if (P_5)
		{
			Color4 color = new Color4((float)(int)P_3.R / 255f, (float)(int)P_3.G / 255f, (float)(int)P_3.B / 255f, P_4 * 0.4f);
			P_0.DrawEllipse(P_1, P_2 + 2f, P_2 + 2f, color, 4f);
		}
		Color4 color2 = new Color4((float)(int)P_3.R / 255f, (float)(int)P_3.G / 255f, (float)(int)P_3.B / 255f, P_4);
		P_0.DrawEllipse(P_1, P_2, P_2, color2, 2f);
	}

	internal static void smethod_3593(DirectRenderContext P_0, Vector2 P_1, float P_2, System.Windows.Media.Color P_3, float P_4, bool P_5)
	{
		Struct338 @struct = default(Struct338);
		@struct.vector2 = P_1;
		System.Windows.Media.Color color = P_3;
		if (P_5)
		{
			Color4 color2 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_4 * 0.25f);
			Color4 color3 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_4 * 0.45f);
			P_0.FillPolygon(smethod_3596(P_2 * 1.45f, ref @struct), color2);
			P_0.FillPolygon(smethod_3596(P_2 * 1.2f, ref @struct), color3);
		}
		P_0.FillPolygon(color: new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_4), points: smethod_3596(P_2, ref @struct));
	}

	internal static void smethod_3594()
	{
		Class748 @class = Class748.smethod_3597();
		smethod_3578(@class.property_333);
		smethod_3579(NotificationState.smethod_4609(StringDecryptor.Decode_1890()), @class.property_331, @class.property_335, @class.property_336, @class.property_332, @class.property_333);
	}

	[CompilerGenerated]
	internal static Vector2[] smethod_3595(float P_0, ref Struct337 P_1)
	{
		double num = P_1.@double * (Math.PI / 180.0);
		Vector2[] array = new Vector2[10];
		for (int i = 0; i < 10; i++)
		{
			float num2 = ((i % 2 == 0) ? P_0 : (P_0 * 0.45f));
			double num3 = num + (double)i * (Math.PI / 5.0);
			array[i] = new Vector2(P_1.vector2.X + (float)Math.Cos(num3) * num2, P_1.vector2.Y + (float)Math.Sin(num3) * num2);
		}
		return array;
	}

	[CompilerGenerated]
	internal static Vector2[] smethod_3596(float P_0, ref Struct338 P_1)
	{
		float num = P_0 * 0.5f;
		Vector2[] array = new Vector2[16];
		for (int i = 0; i < 16; i++)
		{
			double num2 = (double)i * (Math.PI / 8.0);
			double num3 = 16.0 * Math.Pow(Math.Sin(num2), 3.0);
			double num4 = 0.0 - (13.0 * Math.Cos(num2) - 5.0 * Math.Cos(2.0 * num2) - 2.0 * Math.Cos(3.0 * num2) - Math.Cos(4.0 * num2));
			float x = P_1.vector2.X + (float)(num3 / 16.0 * (double)num);
			float y = P_1.vector2.Y + (float)(num4 / 16.0 * (double)num);
			array[i] = new Vector2(x, y);
		}
		return array;
	}
}
