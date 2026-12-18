using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns10;
using ns3;

namespace ns1;

internal static class Class537
{
	internal struct Struct215
	{
		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public double double_4;

		public double double_5;

		public double double_6;

		public double double_7;

		public long @long;

		public double double_8;

		public double double_9;

		public bool @bool;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class538
	{
		public static readonly Class538 class538 = new Class538();

		public static Comparison<Vector2> comparison_1;

		internal int method_1427(Vector2 P_0, Vector2 P_1)
		{
			if (P_0.X == P_1.X)
			{
				return P_0.Y.CompareTo(P_1.Y);
			}
			return P_0.X.CompareTo(P_1.X);
		}
	}

	internal static bool @bool;

	[CompilerGenerated]
	internal static int @int;

	internal static readonly List<(nint Actor, Vector3 Feet, float Alpha)> list_1 = new List<(nint, Vector3, float)>();

	internal static readonly List<(nint Actor, Vector2[] Hull, float Alpha)> list_1_0 = new List<(nint, Vector2[], float)>();

	internal static readonly HashSet<nint> hashSet_1 = new HashSet<nint>();

	internal static readonly Vector2[] array = new Vector2[8];

	internal static readonly Dictionary<nint, Struct215> dictionary_2 = new Dictionary<nint, Struct215>();

	internal static readonly (double X, double Y, double Z)[] array_0 = new(double, double, double)[8];

	internal static readonly Point[] array_1 = new Point[8];

	internal static readonly bool[] array_2 = new bool[8];

	internal static readonly (int A, int B)[] array_3 = new(int, int)[12]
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

	internal static long @long;

	[SpecialName]
	public static nint smethod_2393()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	[CompilerGenerated]
	public static int smethod_2394()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2395(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	public static bool smethod_2396()
	{
		return @bool;
	}

	public static void smethod_2397(bool P_0)
	{
		if (P_0 != @bool)
		{
			@bool = P_0;
			if (P_0)
			{
				smethod_2399();
			}
			else
			{
				smethod_2400();
			}
		}
	}

	public static void smethod_2398()
	{
	}

	public static void smethod_2399()
	{
		if (@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1300(), true);
		}
	}

	public static void smethod_2400()
	{
		@bool = false;
		dictionary_2.Clear();
		HashHelper.smethod_2389(StringDecryptor.Decode_1300(), false);
	}

	public static void smethod_2401()
	{
		HashHelper.smethod_2391();
	}

	internal static void smethod_2402()
	{
	}

	internal static void smethod_2403(List<(float X, float Y, float Z, nint Ptr, string Name)> entities)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - @long < 1000)
		{
			return;
		}
		@long = tickCount;
		HashSet<nint> hashSet = new HashSet<nint>();
		foreach (var entity in entities)
		{
			hashSet.Add(entity.Ptr);
		}
		Class95.smethod_129(hashSet);
	}

	public static void smethod_2404(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		try
		{
			if (!WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown)
			{
				return;
			}
			Class88 @class = Class89.smethod_107().method_276();
			bool num = @class.method_223();
			bool flag = @class.method_225() == 0;
			bool flag2 = (num || Class461.smethod_2167()) && flag;
			bool flag3 = ClientCore.smethod_717() && ((@class.method_225() == 1 && @class.method_255() && @class.method_257()) || (@class.method_225() == 2 && @class.method_223()));
			(float, float, float, nint)? tuple = ClientCore.smethod_690();
			if (!tuple.HasValue)
			{
				return;
			}
			List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4).Entities;
			if (item == null || item.Count == 0)
			{
				return;
			}
			smethod_2403(item);
			list_1.Clear();
			list_1_0.Clear();
			hashSet_1.Clear();
			Struct214? @struct = Struct214.smethod_2375();
			if (!@struct.HasValue)
			{
				return;
			}
			Struct214 valueOrDefault = @struct.GetValueOrDefault();
			double double_ = valueOrDefault.double_2;
			double double_2 = valueOrDefault.double_3;
			long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			double num3 = 1.62;
			double val = ((@class.method_229() > 0) ? ((double)@class.method_229()) : 120.0);
			foreach (var item6 in item)
			{
				if (item6.Item4 == 0)
				{
					continue;
				}
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = item6.Item1;
				double num8 = item6.Item2;
				double num9 = item6.Item3;
				double num10 = 0.0;
				long num11 = num2;
				double num12 = item6.Item1;
				double double_3 = item6.Item2;
				double double_4 = item6.Item3;
				if (dictionary_2.TryGetValue(item6.Item4, out var value) && value.@bool)
				{
					num7 = value.double_5;
					num8 = value.double_6;
					num9 = value.double_7;
					num10 = value.double_8;
					num4 = value.double_2;
					num5 = value.double_3;
					num6 = value.double_4;
					num11 = value.@long;
					num12 = value.@double;
					double_3 = value.double_0;
					double_4 = value.double_1;
					double num13 = num2 - value.@long;
					double num14 = (double)item6.Item1 - value.@double;
					double num15 = (double)item6.Item2 - value.double_0;
					double num16 = (double)item6.Item3 - value.double_1;
					if (num14 * num14 + num15 * num15 + num16 * num16 > 0.0001)
					{
						if (num13 >= 15.0 && num13 < 400.0)
						{
							double num17 = num14 / num13;
							double num18 = num15 / num13;
							double num19 = num16 / num13;
							double num20 = Math.Sqrt(num17 * num17 + num19 * num19);
							if (num20 > 0.015 && num20 > 0.0)
							{
								double num21 = 0.015 / num20;
								num17 *= num21;
								num19 *= num21;
							}
							num4 = value.double_2 + (num17 - value.double_2) * 0.45;
							num5 = value.double_3 + (num18 - value.double_3) * 0.45;
							num6 = value.double_4 + (num19 - value.double_4) * 0.45;
						}
						num12 = item6.Item1;
						double_3 = item6.Item2;
						double_4 = item6.Item3;
						num11 = num2;
					}
					else if (num13 > 200.0)
					{
						num4 *= 0.8;
						num5 *= 0.8;
						num6 *= 0.8;
						if (Math.Abs(num4) < 0.0001)
						{
							num4 = 0.0;
						}
						if (Math.Abs(num5) < 0.0001)
						{
							num5 = 0.0;
						}
						if (Math.Abs(num6) < 0.0001)
						{
							num6 = 0.0;
						}
					}
				}
				double num22 = Math.Sqrt(num4 * num4 + num6 * num6);
				if (num22 > 0.012 && num22 > 0.0)
				{
					double num23 = 0.012 / num22;
					num4 *= num23;
					num6 *= num23;
				}
				double num24 = num10;
				double num25 = ((dictionary_2.TryGetValue(item6.Item4, out var value2) && value2.@bool) ? value2.double_9 : 0.0);
				long num28;
				if (flag2 || flag3)
				{
					if (Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6) > 0.0003)
					{
						Struct215 value3;
						double num26 = ((dictionary_2.TryGetValue(item6.Item4, out value3) && value3.@bool) ? ((double)(num2 - value3.@long)) : 16.0);
						num25 = Math.Min(num25 + num26, val);
					}
					else
					{
						num25 = Math.Max(num25 * 0.7 - 10.0, 0.0);
					}
					double num27 = Math.Min(num25, val);
					double num29;
					double num30;
					double num31;
					if (Class95.smethod_127(item6.Item4, new Vector3(item6.Item1, item6.Item2, item6.Item3), out var vector, out num28))
					{
						num29 = vector.X;
						num30 = vector.Y;
						num31 = vector.Z;
					}
					else if (flag2)
					{
						num29 = (double)item6.Item1 + num4 * num27;
						num30 = (double)item6.Item2 + num5 * num27;
						num31 = (double)item6.Item3 + num6 * num27;
					}
					else
					{
						num29 = item6.Item1;
						num30 = item6.Item2;
						num31 = item6.Item3;
					}
					num24 += (1.0 - num24) * 0.35;
					num7 += (num29 - num7) * 0.35;
					num8 += (num30 - num8) * 0.45;
					num9 += (num31 - num9) * 0.35;
				}
				else
				{
					num25 = 0.0;
					Class95.smethod_127(item6.Item4, new Vector3(item6.Item1, item6.Item2, item6.Item3), out var _, out num28);
					double num29 = item6.Item1;
					double num30 = item6.Item2;
					double num31 = item6.Item3;
					num7 += (num29 - num7) * 0.3;
					num8 += (num30 - num8) * 0.4;
					num9 += (num31 - num9) * 0.3;
					num24 *= 0.75;
				}
				dictionary_2[item6.Item4] = new Struct215
				{
					@double = num12,
					double_0 = double_3,
					double_1 = double_4,
					double_2 = num4,
					double_3 = num5,
					double_4 = num6,
					double_5 = num7,
					double_6 = num8,
					double_7 = num9,
					@long = num11,
					double_8 = num24,
					double_9 = num25,
					@bool = true
				};
				if (num24 < 0.03)
				{
					continue;
				}
				double num32 = num7;
				double num33 = num8;
				double num34 = num9;
				double num35 = num33 - num3;
				double item2 = num35;
				double item3 = num35 + 1.8;
				if (smethod_2394() == 1)
				{
					list_1.Add((item6.Item4, new Vector3((float)num32, (float)num35, (float)num34), (float)num24));
					continue;
				}
				array_0[0] = (X: num32 - 0.35, Y: item2, Z: num34 - 0.35);
				array_0[1] = (X: num32 + 0.35, Y: item2, Z: num34 - 0.35);
				array_0[2] = (X: num32 + 0.35, Y: item2, Z: num34 + 0.35);
				array_0[3] = (X: num32 - 0.35, Y: item2, Z: num34 + 0.35);
				array_0[4] = (X: num32 - 0.35, Y: item3, Z: num34 - 0.35);
				array_0[5] = (X: num32 + 0.35, Y: item3, Z: num34 - 0.35);
				array_0[6] = (X: num32 + 0.35, Y: item3, Z: num34 + 0.35);
				array_0[7] = (X: num32 - 0.35, Y: item3, Z: num34 + 0.35);
				for (int i = 0; i < 8; i++)
				{
					(double, double, double) tuple2 = array_0[i];
					(double, double, double)? tuple3 = valueOrDefault.method_1385(tuple2.Item1, tuple2.Item2, tuple2.Item3);
					if (tuple3.HasValue)
					{
						(double, double, double) valueOrDefault2 = tuple3.GetValueOrDefault();
						array_1[i] = new Point(valueOrDefault2.Item1, valueOrDefault2.Item2);
						array_2[i] = true;
					}
					else
					{
						array_2[i] = false;
					}
				}
				if (smethod_2394() == 2)
				{
					bool flag4 = true;
					for (int j = 0; j < 8; j++)
					{
						if (!array_2[j])
						{
							flag4 = false;
							break;
						}
						array[j] = new Vector2((float)array_1[j].X, (float)array_1[j].Y);
					}
					if (flag4)
					{
						list_1_0.Add((item6.Item4, smethod_2407(array), (float)num24));
						hashSet_1.Add(item6.Item4);
					}
					continue;
				}
				float num36 = Math.Clamp((float)num24 * 0.9f, 0f, 0.9f);
				Color4 color = smethod_2405(0f, 0.9f, 1f, num36);
				for (int k = 0; k < array_3.Length; k++)
				{
					int item4 = array_3[k].A;
					int item5 = array_3[k].B;
					if (array_2[item4] && array_2[item5])
					{
						Point point = array_1[item4];
						Point point2 = array_1[item5];
						if (Class530.smethod_2373(point.X, point.Y, point2.X, point2.Y, double_, double_2, out var point3, out var point4))
						{
							P_0.DrawLine((float)point3.X, (float)point3.Y, (float)point4.X, (float)point4.Y, color, 1.8f);
						}
					}
				}
			}
			if (smethod_2394() == 1)
			{
				Class573.smethod_2637(P_0, list_1);
			}
			if (smethod_2394() == 2)
			{
				smethod_2406(P_0);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1314(), 377, StringDecryptor.Decode_1315());
		}
	}

	internal static Color4 smethod_2405(float P_0, float P_1, float P_2, float P_3)
	{
		int property_ = Class463.smethod_2180().property_207;
		if (property_ < 0)
		{
			return new Color4(P_0, P_1, P_2, P_3);
		}
		System.Windows.Media.Color color = Class259.smethod_1407(property_);
		return new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_3);
	}

	internal static void smethod_2406(DirectRenderContext P_0)
	{
		if (list_1_0.Count == 0)
		{
			return;
		}
		IReadOnlyDictionary<nint, (int, int)> readOnlyDictionary = Class573.smethod_2638(hashSet_1);
		foreach (var item4 in list_1_0)
		{
			nint item = item4.Actor;
			Vector2[] item2 = item4.Hull;
			float item3 = item4.Alpha;
			ID2D1PathGeometry iD2D1PathGeometry = null;
			if (readOnlyDictionary.TryGetValue(item, out var value))
			{
				iD2D1PathGeometry = P_0.CreateUnionOutline(Class573.list_1_7, value.Item1, value.Item2);
			}
			try
			{
				using ID2D1PathGeometry iD2D1PathGeometry2 = P_0.CreatePolygonMinus(item2, iD2D1PathGeometry);
				if (!(iD2D1PathGeometry2 == null))
				{
					float num = Math.Clamp(item3, 0f, 1f);
					P_0.FillGeometry(iD2D1PathGeometry2, smethod_2405(0.78f, 0.95f, 1f, 0.42f * num));
				}
			}
			finally
			{
				iD2D1PathGeometry?.Dispose();
			}
		}
	}

	internal static Vector2[] smethod_2407(Vector2[] P_0)
	{
		Vector2[] array = (Vector2[])P_0.Clone();
		Array.Sort(array, (Vector2 vector, Vector2 vector2) => (vector.X == vector2.X) ? vector.Y.CompareTo(vector2.Y) : vector.X.CompareTo(vector2.X));
		Vector2[] array2 = new Vector2[array.Length * 2];
		int num = 0;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			while (num >= 2 && smethod_2408(array2[num - 2], array2[num - 1], array[num2]) <= 0f)
			{
				num--;
			}
			array2[num++] = array[num2];
		}
		int num3 = array.Length - 2;
		int num4 = num + 1;
		while (num3 >= 0)
		{
			while (num >= num4 && smethod_2408(array2[num - 2], array2[num - 1], array[num3]) <= 0f)
			{
				num--;
			}
			array2[num++] = array[num3];
			num3--;
		}
		Array.Resize(ref array2, Math.Max(1, num - 1));
		return array2;
	}

	[CompilerGenerated]
	internal static float smethod_2408(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		return (P_1.X - P_0.X) * (P_2.Y - P_0.Y) - (P_1.Y - P_0.Y) * (P_2.X - P_0.X);
	}
}
