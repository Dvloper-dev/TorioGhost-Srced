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
using ns4;

namespace ns3;

internal static class Class810
{
	internal struct Struct348
	{
		public double @double;

		public double double_0;

		public double double_1;

		public long @long;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct349
	{
		public bool @bool;
	}

	internal static readonly LinkedList<Struct348> linkedList_1 = new LinkedList<Struct348>();

	internal static bool @bool;

	internal static double @double = 3.0;

	internal static double double_0 = 2.0;

	internal static int @int = 0;

	internal static bool bool_0 = false;

	internal static bool bool_1 = false;

	internal static SolidColorBrush solidColorBrush = smethod_3818(System.Windows.Media.Color.FromRgb(byte.MaxValue, 105, 180));

	internal static System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(byte.MaxValue, 105, 180);

	[SpecialName]
	public static nint smethod_3807()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	public static bool smethod_3808()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3809()
	{
		return bool_1;
	}

	[SpecialName]
	public static void smethod_3810(bool P_0)
	{
		bool_1 = P_0;
	}

	public static bool smethod_3811(bool P_0, double P_1 = 3.0, double P_2 = 2.0, int P_3 = 0, bool P_4 = false, bool P_5 = false)
	{
		@double = P_1;
		double_0 = P_2;
		@int = P_3;
		bool_0 = P_4;
		bool_1 = P_5;
		if (P_0 != @bool)
		{
			if (P_0)
			{
				smethod_3813();
			}
			else
			{
				smethod_3814();
			}
		}
		return true;
	}

	public static void smethod_3812()
	{
	}

	public static void smethod_3813()
	{
		if (!@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1299(), true);
		}
	}

	public static void smethod_3814()
	{
		@bool = false;
		lock (linkedList_1)
		{
			linkedList_1.Clear();
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1299(), false);
	}

	public static void smethod_3815()
	{
		HashHelper.smethod_2391();
	}

	public static void smethod_3816()
	{
	}

	internal static void smethod_3817()
	{
		if (!@bool)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		double num2 = 1.62;
		double num3 = tuple.Value.Item1;
		double num4 = (double)tuple.Value.Item2 - num2 + 0.1;
		double num5 = tuple.Value.Item3;
		lock (linkedList_1)
		{
			double num6 = ((@int == 0) ? 0.03 : 0.5);
			if (linkedList_1.Count == 0 || Math.Abs(linkedList_1.First.Value.@double - num3) > num6 || Math.Abs(linkedList_1.First.Value.double_0 - num4) > num6 || Math.Abs(linkedList_1.First.Value.double_1 - num5) > num6)
			{
				linkedList_1.AddFirst(new Struct348
				{
					@double = num3,
					double_0 = num4,
					double_1 = num5,
					@long = num
				});
			}
			long num7 = (long)(@double * 1000.0);
			while (linkedList_1.Count > 0 && num - linkedList_1.Last.Value.@long > num7)
			{
				linkedList_1.RemoveLast();
			}
		}
	}

	internal static SolidColorBrush smethod_3818(System.Windows.Media.Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		if (solidColorBrush.CanFreeze)
		{
			solidColorBrush.Freeze();
		}
		return solidColorBrush;
	}

	public static System.Windows.Media.Color smethod_3819()
	{
		return Class259.smethod_1407(Class811.smethod_3825().property_398);
	}

	public static void smethod_3820(DirectRenderContext P_0)
	{
		if (!@bool || !WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		Struct348[] array;
		lock (linkedList_1)
		{
			if (linkedList_1.Count == 0)
			{
				return;
			}
			array = new Struct348[linkedList_1.Count];
			linkedList_1.CopyTo(array, 0);
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (!@struct.HasValue)
		{
			return;
		}
		Struct214 valueOrDefault = @struct.GetValueOrDefault();
		Struct349 struct2 = default(Struct349);
		struct2.@bool = valueOrDefault.@int == 0;
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		long num2 = (long)(@double * 1000.0);
		System.Windows.Media.Color color = smethod_3819();
		float num3 = (float)((double)(Environment.TickCount64 % 3000) / 3000.0 * 360.0);
		bool num4 = @int == 0;
		bool flag = @int == 1;
		bool flag2 = @int == 2;
		if (num4 && array.Length >= 2)
		{
			Vector2? vector = null;
			for (int i = 0; i < array.Length; i++)
			{
				Struct348 struct3 = array[i];
				(double, double, double)? tuple = valueOrDefault.method_1385(struct3.@double, struct3.double_0, struct3.double_1);
				if (tuple.HasValue)
				{
					Vector2 vector2 = new Vector2((float)tuple.Value.Item1, (float)tuple.Value.Item2);
					if (vector.HasValue)
					{
						double value = 1.0 - (double)(num - struct3.@long) / (double)num2;
						value = Math.Clamp(value, 0.05, 1.0);
						float num5 = (float)(double_0 * value) * smethod_3823(tuple.Value.Item3, ref struct2);
						System.Windows.Media.Color color2 = color;
						if (bool_1)
						{
							color2 = Class914.smethod_4220(num3 + (float)i * 15f, 1f, 1f);
						}
						if (bool_0)
						{
							Color4 color3 = new Color4((float)(int)color2.R / 255f, (float)(int)color2.G / 255f, (float)(int)color2.B / 255f, (float)(value * 0.25));
							Color4 color4 = new Color4((float)(int)color2.R / 255f, (float)(int)color2.G / 255f, (float)(int)color2.B / 255f, (float)(value * 0.45));
							P_0.DrawLine(vector.Value, vector2, color3, Math.Max(1f, num5 + 5f));
							P_0.DrawLine(vector.Value, vector2, color4, Math.Max(1f, num5 + 2.5f));
						}
						P_0.DrawLine(color: new Color4((float)(int)color2.R / 255f, (float)(int)color2.G / 255f, (float)(int)color2.B / 255f, (float)(value * 0.85)), start: vector.Value, end: vector2, strokeWidth: Math.Max(0.5f, num5));
					}
					vector = vector2;
				}
				else
				{
					vector = null;
				}
			}
		}
		if (flag)
		{
			Struct348? struct4 = null;
			for (int j = 0; j < array.Length; j++)
			{
				Struct348 value2 = array[j];
				if (struct4.HasValue && Math.Sqrt(Math.Pow(value2.@double - struct4.Value.@double, 2.0) + Math.Pow(value2.double_0 - struct4.Value.double_0, 2.0) + Math.Pow(value2.double_1 - struct4.Value.double_1, 2.0)) < 0.48)
				{
					continue;
				}
				(double, double, double)? tuple2 = valueOrDefault.method_1385(value2.@double, value2.double_0, value2.double_1);
				if (tuple2.HasValue)
				{
					struct4 = value2;
					double value3 = 1.0 - (double)(num - value2.@long) / (double)num2;
					value3 = Math.Clamp(value3, 0.05, 1.0);
					float num6 = (float)((3.5 + double_0 * 1.5) * value3) * smethod_3823(tuple2.Value.Item3, ref struct2);
					Vector2 center = new Vector2((float)tuple2.Value.Item1, (float)tuple2.Value.Item2);
					System.Windows.Media.Color color5 = color;
					if (bool_1)
					{
						color5 = Class914.smethod_4220(num3 + (float)j * 15f, 1f, 1f);
					}
					if (bool_0)
					{
						float red = (float)(int)color5.R / 255f;
						float green = (float)(int)color5.G / 255f;
						float blue = (float)(int)color5.B / 255f;
						P_0.FillEllipse(center, num6 * 1.6f, num6 * 1.6f, new Color4(red, green, blue, (float)(value3 * 0.1)));
						P_0.FillEllipse(center, num6 * 1.35f, num6 * 1.35f, new Color4(red, green, blue, (float)(value3 * 0.14)));
						P_0.FillEllipse(center, num6 * 1.15f, num6 * 1.15f, new Color4(red, green, blue, (float)(value3 * 0.2)));
					}
					Color4 color6 = new Color4((float)(int)color5.R / 255f, (float)(int)color5.G / 255f, (float)(int)color5.B / 255f, (float)(value3 * 0.9));
					P_0.FillEllipse(center, num6, num6, color6);
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		Struct348? struct5 = null;
		for (int k = 0; k < array.Length; k++)
		{
			Struct348 value4 = array[k];
			if (!struct5.HasValue || !(Math.Sqrt(Math.Pow(value4.@double - struct5.Value.@double, 2.0) + Math.Pow(value4.double_0 - struct5.Value.double_0, 2.0) + Math.Pow(value4.double_1 - struct5.Value.double_1, 2.0)) < 0.65))
			{
				(double, double, double)? tuple3 = valueOrDefault.method_1385(value4.@double, value4.double_0, value4.double_1);
				if (tuple3.HasValue)
				{
					struct5 = value4;
					double value5 = 1.0 - (double)(num - value4.@long) / (double)num2;
					value5 = Math.Clamp(value5, 0.05, 1.0);
					float num7 = (float)((6.0 + double_0 * 2.2) * value5) * smethod_3823(tuple3.Value.Item3, ref struct2);
					Vector2 vector3 = new Vector2((float)tuple3.Value.Item1, (float)tuple3.Value.Item2);
					smethod_3821(P_0, vector3, num7, (float)value5);
				}
			}
		}
	}

	internal static void smethod_3821(DirectRenderContext P_0, Vector2 P_1, float P_2, float P_3)
	{
		if (!(P_2 < 1f))
		{
			float num = 0.95f * P_3;
			Color4 color = smethod_3824(132, 70, 30, num);
			Color4 color2 = smethod_3824(68, 34, 12, num);
			Color4 color3 = smethod_3824(205, 140, 80, num * 0.75f);
			float strokeWidth = Math.Max(1f, P_2 * 0.09f);
			P_0.FillEllipse(new Vector2(P_1.X, P_1.Y + P_2 * 0.02f), P_2 * 1.1f, P_2 * 0.3f, new Color4(0f, 0f, 0f, 0.28f * P_3));
			ReadOnlySpan<(float, float, float)> readOnlySpan = stackalloc(float, float, float)[3]
			{
				(0.28f, 1f, 0.4f),
				(0.64f, 0.76f, 0.34f),
				(0.94f, 0.5f, 0.28f)
			};
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				(float, float, float) tuple = readOnlySpan[i];
				float item = tuple.Item1;
				float item2 = tuple.Item2;
				float item3 = tuple.Item3;
				Vector2 center = new Vector2(P_1.X, P_1.Y - P_2 * item);
				P_0.FillEllipse(center, P_2 * item2, P_2 * item3, color);
				P_0.DrawEllipse(center, P_2 * item2, P_2 * item3, color2, strokeWidth);
				P_0.FillEllipse(new Vector2(center.X - P_2 * item2 * 0.38f, center.Y - P_2 * item3 * 0.38f), P_2 * item2 * 0.3f, P_2 * item3 * 0.26f, color3);
			}
			Vector2[] points = new Vector2[5]
			{
				new Vector2(P_1.X - P_2 * 0.2f, P_1.Y - P_2 * 1.06f),
				new Vector2(P_1.X + P_2 * 0.22f, P_1.Y - P_2 * 1.06f),
				new Vector2(P_1.X + P_2 * 0.18f, P_1.Y - P_2 * 1.26f),
				new Vector2(P_1.X + P_2 * 0.32f, P_1.Y - P_2 * 1.42f),
				new Vector2(P_1.X + P_2 * 0.02f, P_1.Y - P_2 * 1.3f)
			};
			P_0.FillPolygon(points, color);
			P_0.DrawPolygon(points, color2, strokeWidth);
		}
	}

	internal static void smethod_3822()
	{
		Class811 @class = Class811.smethod_3825();
		smethod_3810(@class.property_397);
		smethod_3811(NotificationState.smethod_4609(StringDecryptor.Decode_2011()), @class.property_399, @class.property_400, @class.property_395, @class.property_396, @class.property_397);
	}

	[CompilerGenerated]
	internal static float smethod_3823(double P_0, ref Struct349 P_1)
	{
		if (!P_1.@bool)
		{
			return 1f;
		}
		return (float)Math.Clamp(4.0 / Math.Max(0.3, P_0), 1.0, 4.0);
	}

	[CompilerGenerated]
	internal static Color4 smethod_3824(int P_0, int P_1, int P_2, float P_3)
	{
		return new Color4((float)P_0 / 255f, (float)P_1 / 255f, (float)P_2 / 255f, P_3);
	}
}
