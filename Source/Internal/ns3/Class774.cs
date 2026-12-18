using System;
using System.Collections.Generic;
using System.Numerics;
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

internal static class Class774
{
	internal struct Struct341
	{
		public (Point Start, Point End)[] array;

		public Vector2[][] array_0;
	}

	internal static bool @bool;

	[CompilerGenerated]
	internal static bool bool_0 = true;

	[CompilerGenerated]
	internal static double @double = 0.25;

	[CompilerGenerated]
	internal static bool bool_1 = false;

	[CompilerGenerated]
	internal static double double_0 = 1.8;

	internal static readonly (double X, double Y, double Z)[] array = new(double, double, double)[8];

	internal static readonly (double Vx, double Vy, double Vz)[] array_0 = new(double, double, double)[8];

	internal static readonly List<(Point Start, Point End)> list_1 = new List<(Point, Point)>(12);

	internal static readonly (int A, int B)[] array_1 = new(int, int)[12]
	{
		(0, 1),
		(1, 2),
		(2, 3),
		(3, 0),
		(4, 5),
		(5, 6),
		(6, 7),
		(7, 4),
		(0, 4),
		(1, 5),
		(2, 6),
		(3, 7)
	};

	internal static readonly int[][] array_2 = new int[6][]
	{
		new int[4] { 0, 1, 2, 3 },
		new int[4] { 4, 5, 6, 7 },
		new int[4] { 0, 1, 5, 4 },
		new int[4] { 1, 2, 6, 5 },
		new int[4] { 2, 3, 7, 6 },
		new int[4] { 3, 0, 4, 7 }
	};

	internal static Struct341? nullable_1 = null;

	internal static readonly object @object = new object();

	[SpecialName]
	public static bool smethod_3665()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3666()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3667(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_3668()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3669(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3670()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3671(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_3672()
	{
		return double_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3673(double P_0)
	{
		double_0 = P_0;
	}

	public static bool smethod_3674(bool P_0, bool P_1 = true, double P_2 = 0.25, bool P_3 = false, double P_4 = 1.8)
	{
		smethod_3667(P_1);
		smethod_3673(Math.Clamp(P_4, 0.5, 5.0));
		smethod_3669(P_2);
		smethod_3671(P_3);
		if (P_0 != @bool)
		{
			@bool = P_0;
			if (P_0)
			{
				smethod_3676();
			}
			else
			{
				smethod_3677();
			}
		}
		return true;
	}

	public static void smethod_3675()
	{
	}

	public static void smethod_3676()
	{
		if (@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1305(), true);
		}
	}

	public static void smethod_3677()
	{
		@bool = false;
		lock (@object)
		{
			nullable_1 = null;
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1305(), false);
	}

	public static void smethod_3678()
	{
		if (!@bool)
		{
			return;
		}
		if (!WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
		{
			lock (@object)
			{
				nullable_1 = null;
				return;
			}
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			lock (@object)
			{
				nullable_1 = null;
				return;
			}
		}
		if (!ClientCore.smethod_690().HasValue)
		{
			lock (@object)
			{
				nullable_1 = null;
				return;
			}
		}
		Struct75? @struct = ClientCore.smethod_589();
		if (!@struct.HasValue || !@struct.Value.method_792())
		{
			lock (@object)
			{
				nullable_1 = null;
				return;
			}
		}
		int int_ = @struct.Value.int_0;
		int int_2 = @struct.Value.int_1;
		int int_3 = @struct.Value.int_2;
		Struct214? struct2 = Struct214.smethod_2375();
		if (struct2.HasValue)
		{
			Struct214 valueOrDefault = struct2.GetValueOrDefault();
			double double_ = valueOrDefault.double_4;
			double double_2 = valueOrDefault.double_5;
			double double_3 = valueOrDefault.double_6;
			double double_4 = valueOrDefault.double_7;
			double double_5 = valueOrDefault.double_2;
			double double_6 = valueOrDefault.double_3;
			double item = int_;
			double item2 = (double)int_ + 1.0;
			double item3 = int_2;
			double item4 = (double)int_2 + 1.0;
			double item5 = int_3;
			double item6 = (double)int_3 + 1.0;
			Class774.array[0] = (X: item, Y: item3, Z: item5);
			Class774.array[1] = (X: item2, Y: item3, Z: item5);
			Class774.array[2] = (X: item2, Y: item3, Z: item6);
			Class774.array[3] = (X: item, Y: item3, Z: item6);
			Class774.array[4] = (X: item, Y: item4, Z: item5);
			Class774.array[5] = (X: item2, Y: item4, Z: item5);
			Class774.array[6] = (X: item2, Y: item4, Z: item6);
			Class774.array[7] = (X: item, Y: item4, Z: item6);
			for (int i = 0; i < 8; i++)
			{
				(double, double, double) tuple2 = Class774.array[i];
				array_0[i] = valueOrDefault.method_1386(tuple2.Item1, tuple2.Item2, tuple2.Item3);
			}
			list_1.Clear();
			(int, int)[] array = array_1;
			for (int j = 0; j < array.Length; j++)
			{
				(int, int) tuple3 = array[j];
				if (Class530.smethod_2374(array_0[tuple3.Item1], array_0[tuple3.Item2], double_3, double_4, double_2, double_, double_5, double_6, out var item7, out var item8))
				{
					list_1.Add((item7, item8));
				}
			}
			List<Vector2[]> list = new List<Vector2[]>();
			if (smethod_3666())
			{
				int[][] array2 = array_2;
				foreach (int[] array3 in array2)
				{
					bool flag = true;
					Vector2[] array4 = new Vector2[4];
					for (int k = 0; k < 4; k++)
					{
						(double, double, double) tuple4 = array_0[array3[k]];
						if (tuple4.Item3 < 0.05)
						{
							flag = false;
							break;
						}
						double num = 1.0 / tuple4.Item3;
						array4[k] = new Vector2((float)(double_3 - tuple4.Item1 * num * double_2), (float)(double_4 - tuple4.Item2 * num * double_));
					}
					if (flag)
					{
						list.Add(array4);
					}
				}
			}
			lock (@object)
			{
				nullable_1 = new Struct341
				{
					array = list_1.ToArray(),
					array_0 = list.ToArray()
				};
				return;
			}
		}
		lock (@object)
		{
			nullable_1 = null;
		}
	}

	public static void smethod_3679(DirectRenderContext P_0)
	{
		if (!@bool || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		Struct341 value;
		lock (@object)
		{
			if (!nullable_1.HasValue)
			{
				return;
			}
			value = nullable_1.Value;
		}
		System.Windows.Media.Color color = (smethod_3670() ? Class914.smethod_4221(0.0, 0.6) : Class259.smethod_1407(Class775.smethod_3681().property_368));
		Color4 color2 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f);
		Color4 color3 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, 0.4f);
		if (smethod_3666() && value.array_0 != null)
		{
			Color4 color4 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, (float)Math.Clamp(smethod_3668(), 0.05, 0.9));
			Vector2[][] array = value.array_0;
			foreach (Vector2[] points in array)
			{
				P_0.FillPolygon(points, color4);
			}
		}
		if (value.array != null)
		{
			float num = (float)smethod_3672();
			float strokeWidth = num + 2.2f;
			(Point, Point)[] array2 = value.array;
			for (int i = 0; i < array2.Length; i++)
			{
				(Point, Point) tuple = array2[i];
				Point item = tuple.Item1;
				float x = (float)item.X;
				item = tuple.Item1;
				float y = (float)item.Y;
				item = tuple.Item2;
				float x2 = (float)item.X;
				item = tuple.Item2;
				P_0.DrawLine(x, y, x2, (float)item.Y, color3, strokeWidth);
				item = tuple.Item1;
				float x3 = (float)item.X;
				item = tuple.Item1;
				float y2 = (float)item.Y;
				item = tuple.Item2;
				float x4 = (float)item.X;
				item = tuple.Item2;
				P_0.DrawLine(x3, y2, x4, (float)item.Y, color2, num);
			}
		}
	}

	internal static void smethod_3680()
	{
		Class775 @class = Class775.smethod_3681();
		smethod_3674(NotificationState.smethod_4609(StringDecryptor.Decode_1926()), @class.property_365, @class.property_366, @class.property_367, @class.property_369);
	}
}
