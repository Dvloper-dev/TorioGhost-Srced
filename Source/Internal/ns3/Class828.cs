using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns15;
using ns2;
using ns4;

namespace ns3;

internal static class Class828
{
	internal struct Struct353
	{
		public Point point;

		public Point point_0;

		public Color4? nullable_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct354
	{
		public Struct214 struct214;

		public Point point;

		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;
	}

	internal static bool @bool;

	internal static int @int = 0;

	internal static int int_0 = 0;

	internal static double @double = 1.5;

	internal static bool bool_0 = false;

	internal static bool bool_1 = true;

	internal static bool[] array = new bool[Enum.GetValues<Class718.Enum33>().Length];

	internal static bool bool_2;

	internal static bool bool_3;

	internal static float @float = 1f;

	internal static readonly List<Struct353> list_1 = new List<Struct353>();

	internal static SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 75, 130));

	internal static System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(byte.MaxValue, 75, 130);

	[SpecialName]
	public static bool smethod_3871()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3872()
	{
		return bool_0;
	}

	[SpecialName]
	public static void smethod_3873(bool P_0)
	{
		bool_0 = P_0;
	}

	public static void smethod_3874(IReadOnlyCollection<string> P_0)
	{
		bool_1 = P_0.Contains<string>(StringDecryptor.Decode_237(), StringComparer.OrdinalIgnoreCase);
		array = Class718.smethod_3458(P_0);
		bool_2 = Array.IndexOf(array, value: true) >= 0;
	}

	public static bool smethod_3875(bool P_0)
	{
		if (P_0)
		{
			if (!@bool)
			{
				@bool = true;
				HashHelper.smethod_2389(StringDecryptor.Decode_1287(), true);
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1287(), true);
		}
		else
		{
			if (@bool)
			{
				@bool = false;
				HashHelper.smethod_2389(StringDecryptor.Decode_1287(), false);
				lock (list_1)
				{
					list_1.Clear();
				}
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1287(), false);
		}
		return true;
	}

	public static bool smethod_3876(bool P_0, int P_1, int P_2, double P_3, bool P_4 = false)
	{
		@int = P_1;
		int_0 = P_2;
		@double = P_3;
		bool_0 = P_4;
		return smethod_3875(P_0);
	}

	public static System.Windows.Media.Color smethod_3877()
	{
		return Class259.smethod_1407(Class829.smethod_3884().property_423);
	}

	internal static SolidColorBrush smethod_3878()
	{
		System.Windows.Media.Color color = smethod_3877();
		if (Class828.solidColorBrush.Color == color)
		{
			return Class828.solidColorBrush;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		if (solidColorBrush.CanFreeze)
		{
			solidColorBrush.Freeze();
		}
		Class828.solidColorBrush = solidColorBrush;
		Class828.color = color;
		return Class828.solidColorBrush;
	}

	public static void smethod_3879()
	{
		if (!@bool)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (tuple.HasValue)
		{
			Struct214? @struct = Struct214.smethod_2375();
			if (@struct.HasValue)
			{
				Struct354 struct2 = default(Struct354);
				struct2.struct214 = @struct.GetValueOrDefault();
				double num = 1.62;
				struct2.double_1 = struct2.struct214.@double;
				struct2.double_2 = struct2.struct214.double_0;
				struct2.double_3 = struct2.struct214.double_1;
				struct2.@double = struct2.struct214.double_2;
				struct2.double_0 = struct2.struct214.double_3;
				struct2.point = int_0 switch
				{
					1 => new Point(struct2.@double * 0.5, struct2.double_0 * 0.5), 
					2 => new Point(struct2.@double * 0.5, 0.0), 
					_ => new Point(struct2.@double * 0.5, struct2.double_0), 
				};
				lock (list_1)
				{
					list_1.Clear();
					if (bool_1)
					{
						List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4).Entities;
						if (item != null && item.Count > 0)
						{
							foreach (var item3 in item)
							{
								if (item3.Item4 != 0 && !smethod_3883(item3.Item1, item3.Item2, item3.Item3, ref struct2))
								{
									Vector3 vector = ClientCore.smethod_208(item3.Item4, item3.Item1, item3.Item2, item3.Item3);
									double num2 = (double)(item3.Item2 + vector.Y) - num;
									int num3 = @int;
									smethod_3882(item3.Item1 + vector.X, num3 switch
									{
										1 => num2 + 0.9, 
										2 => num2, 
										_ => num2 + 1.62, 
									}, item3.Item3 + vector.Z, Class513.smethod_2325(item3.Item4), ref struct2);
								}
							}
						}
					}
					if (!bool_2)
					{
						return;
					}
					foreach (ClientCore.Struct28 item4 in ClientCore.smethod_196())
					{
						ClientCore.Struct28 a = item4;
						Class718.Enum33 @enum = Class718.smethod_3451(a.method_340());
						if (@enum != Class718.Enum33.enum33_6 && array[(int)@enum])
						{
							double item2 = Class718.smethod_3456(in a, @enum).H;
							if (!smethod_3883(a.method_342(), (double)a.method_344() + item2 * 0.5, a.method_346(), ref struct2))
							{
								double num4 = @int switch
								{
									1 => (double)a.method_344() + item2 * 0.5, 
									2 => a.method_344(), 
									_ => (double)a.method_344() + item2 * 0.9, 
								};
								smethod_3882(a.method_342(), num4, a.method_346(), Class718.smethod_3457(@enum), ref struct2);
							}
						}
					}
					return;
				}
			}
		}
		lock (list_1)
		{
			list_1.Clear();
		}
	}

	public static void smethod_3880(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		System.Windows.Media.Color color = smethod_3877();
		if (bool_0)
		{
			color = Class914.smethod_4221(0.0, 0.6);
		}
		Color4 color2 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, (float)(int)color.A / 255f);
		float num = (float)Math.Max(1.0, @double);
		lock (list_1)
		{
			foreach (Struct353 item in list_1)
			{
				Point point = item.point;
				float x = (float)point.X;
				point = item.point;
				float y = (float)point.Y;
				point = item.point_0;
				float x2 = (float)point.X;
				point = item.point_0;
				P_0.DrawLine(x, y, x2, (float)point.Y, item.nullable_1 ?? color2, num);
			}
			if (!bool_3 || list_1.Count <= 0 || !P_0.BeginGlow())
			{
				return;
			}
			foreach (Struct353 item2 in list_1)
			{
				Point point = item2.point;
				float x3 = (float)point.X;
				point = item2.point;
				float y2 = (float)point.Y;
				point = item2.point_0;
				float x4 = (float)point.X;
				point = item2.point_0;
				P_0.DrawLine(x3, y2, x4, (float)point.Y, item2.nullable_1 ?? color2, num + 2f);
			}
			P_0.EndGlowScaled(@float);
		}
	}

	internal static void smethod_3881()
	{
		Class829 @class = Class829.smethod_3884();
		smethod_3873(@class.property_422);
		bool_3 = @class.property_424;
		@float = (float)@class.property_425;
		smethod_3874(Class79.smethod_64(@class.property_419));
		smethod_3876(NotificationState.smethod_4609(StringDecryptor.Decode_157()), @class.property_420, @class.property_421, @class.property_426, @class.property_422);
	}

	[CompilerGenerated]
	internal static void smethod_3882(double P_0, double P_1, double P_2, Color4? P_3, ref Struct354 P_4)
	{
		(double, double, double)? tuple = P_4.struct214.method_1385(P_0, P_1, P_2);
		if (tuple.HasValue)
		{
			(double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			list_1.Add(new Struct353
			{
				point = P_4.point,
				point_0 = new Point(valueOrDefault.Item1, valueOrDefault.Item2),
				nullable_1 = P_3
			});
			return;
		}
		(double Vx, double Vy, double Vz) tuple2 = P_4.struct214.method_1386(P_0, P_1, P_2);
		double item = tuple2.Vx;
		double item2 = tuple2.Vy;
		double num = 0.0 - item;
		double num2 = 0.0 - item2;
		if (!(Math.Abs(num) <= 1E-05) || !(Math.Abs(num2) <= 1E-05))
		{
			double num3 = P_4.@double * 0.5;
			double num4 = P_4.double_0 * 0.5;
			double num5 = Math.Max(P_4.@double, P_4.double_0) * 4.0;
			if (Class530.smethod_2373(num3, num4, num3 + num * num5, num4 + num2 * num5, P_4.@double, P_4.double_0, out var _, out var point_))
			{
				list_1.Add(new Struct353
				{
					point = P_4.point,
					point_0 = point_,
					nullable_1 = P_3
				});
			}
		}
	}

	[CompilerGenerated]
	internal static bool smethod_3883(double P_0, double P_1, double P_2, ref Struct354 P_3)
	{
		double num = P_0 - P_3.double_1;
		double num2 = P_1 - P_3.double_2;
		double num3 = P_2 - P_3.double_3;
		return num * num + num2 * num2 + num3 * num3 < 0.09;
	}
}
