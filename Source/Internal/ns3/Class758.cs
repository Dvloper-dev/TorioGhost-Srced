using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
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

internal static class Class758
{
	internal struct Struct340
	{
		public double @double;

		public double double_0;

		public double double_1;

		public long @long;
	}

	internal delegate void Delegate1(Point P_0, Point P_1, System.Windows.Media.Color P_2, double P_3);

	[CompilerGenerated]
	internal sealed class Class759
	{
		public long @long;

		public long long_0;

		internal bool method_1960(Struct340 P_0)
		{
			return @long - P_0.@long > long_0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class760
	{
		public DirectRenderContext directRenderContext;

		internal void method_1961(Point P_0, Point P_1, System.Windows.Media.Color P_2, double P_3)
		{
			Color4 color = new Color4((float)(int)P_2.R / 255f, (float)(int)P_2.G / 255f, (float)(int)P_2.B / 255f, (float)P_3);
			directRenderContext.DrawLine((float)P_0.X, (float)P_0.Y, (float)P_1.X, (float)P_1.Y, color, 2.5f);
		}
	}

	internal const int @int = 48;

	internal const long @long = 1000L;

	internal const double @double = 0.05;

	internal static readonly List<Struct340> list_1 = new List<Struct340>();

	internal static bool @bool;

	internal static double double_0 = 1.2;

	internal static double double_1 = 1.0;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static uint[] array = new uint[1] { 32u };

	internal static long long_0;

	[SpecialName]
	public static bool smethod_3617()
	{
		return @bool;
	}

	public static bool smethod_3618(bool P_0, double P_1 = 1.2, double P_2 = 1.0, bool P_3 = false)
	{
		double_0 = P_1;
		double_1 = P_2;
		bool_0 = P_3;
		if (P_0 != @bool)
		{
			if (P_0)
			{
				smethod_3619();
			}
			else
			{
				smethod_3620();
			}
		}
		return true;
	}

	public static void smethod_3619()
	{
		if (!@bool)
		{
			@bool = true;
			bool_1 = true;
			long_0 = 0L;
			HashHelper.smethod_2389(StringDecryptor.Decode_1297(), true);
		}
	}

	public static void smethod_3620()
	{
		@bool = false;
		lock (list_1)
		{
			list_1.Clear();
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1297(), false);
	}

	internal static void smethod_3621()
	{
		if (!@bool)
		{
			return;
		}
		long @long = Environment.TickCount64;
		long long_0 = (long)(double_1 * 1000.0);
		lock (list_1)
		{
			list_1.RemoveAll((Struct340 P_0) => @long - P_0.@long > long_0);
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (tuple.HasValue)
		{
			double num = (double)tuple.Value.Item2 - 1.62;
			bool flag = smethod_3622(@long);
			bool num2 = flag && !bool_1;
			bool_1 = default!;
			if (num2)
			{
				smethod_3623(tuple.Value.Item1, num, tuple.Value.Item3, @long);
			}
		}
	}

	internal static bool smethod_3622(long P_0)
	{
		if (P_0 >= long_0)
		{
			long_0 = P_0 + 1000;
			Class758.array = Class887.smethod_4182().method_2174();
			if (Class758.array.Length == 0)
			{
				Class758.array = new uint[1] { 32u };
			}
		}
		uint[] array = Class758.array;
		for (int i = 0; i < array.Length; i++)
		{
			if (Class879.smethod_4116((short)array[i]))
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_3623(double P_0, double P_1, double P_2, long P_3)
	{
		lock (list_1)
		{
			list_1.Add(new Struct340
			{
				@double = P_0,
				double_0 = P_1 + 0.05,
				double_1 = P_2,
				@long = P_3
			});
		}
	}

	public static void smethod_3624(DirectRenderContext P_0)
	{
		smethod_3625(delegate(Point point, Point point2, System.Windows.Media.Color color2, double num)
		{
			Color4 color = new Color4((float)(int)color2.R / 255f, (float)(int)color2.G / 255f, (float)(int)color2.B / 255f, (float)num);
			P_0.DrawLine((float)point.X, (float)point.Y, (float)point2.X, (float)point2.Y, color, 2.5f);
		});
	}

	internal static void smethod_3625(Delegate1 P_0)
	{
		if (!@bool || !WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		Struct340[] array;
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
		long tickCount = Environment.TickCount64;
		double num = double_1 * 1000.0;
		System.Windows.Media.Color color = Class259.smethod_1407(Class761.smethod_3627().property_347);
		float num2 = (float)((double)(tickCount % 3000) / 3000.0 * 360.0);
		Struct340[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Struct340 struct2 = array2[i];
			double num3 = Math.Clamp((double)(tickCount - struct2.@long) / num, 0.0, 1.0);
			double num4 = 1.0 - Math.Pow(1.0 - num3, 3.0);
			double num5 = double_0 * num4;
			double num6 = 1.0 - num3;
			Point? point = null;
			for (int j = 0; j <= 48; j++)
			{
				double num7 = (double)(j % 48) * (Math.PI / 24.0);
				if (!valueOrDefault.method_1384(struct2.@double + Math.Cos(num7) * num5, struct2.double_0, struct2.double_1 + Math.Sin(num7) * num5, out var num8, out var num9))
				{
					point = null;
					continue;
				}
				Point point2 = new Point(num8, num9);
				if (point.HasValue)
				{
					System.Windows.Media.Color color2 = (bool_0 ? Class914.smethod_4220(num2 + (float)j * 7.5f, 1f, 1f) : color);
					P_0(point.Value, point2, color2, num6);
				}
				point = point2;
			}
		}
	}

	internal static void smethod_3626()
	{
		Class761 @class = Class761.smethod_3627();
		smethod_3618(NotificationState.smethod_4609(StringDecryptor.Decode_1897()), @class.property_344, @class.property_345, @class.property_346);
	}
}
