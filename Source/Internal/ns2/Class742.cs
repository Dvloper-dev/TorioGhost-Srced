using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns4;

namespace ns2;

internal static class Class742
{
	internal class Class743
	{
		[CompilerGenerated]
		internal nint nint;

		[CompilerGenerated]
		internal string @string = string.Empty;

		[CompilerGenerated]
		internal double @double;

		[CompilerGenerated]
		internal double double_0;

		[CompilerGenerated]
		internal double double_1;

		[CompilerGenerated]
		internal double double_2;

		[CompilerGenerated]
		internal double double_3;

		[CompilerGenerated]
		internal double double_4;

		[CompilerGenerated]
		internal long @long;

		[CompilerGenerated]
		internal long long_0;

		[CompilerGenerated]
		internal bool @bool;

		[CompilerGenerated]
		internal long long_1;

		[CompilerGenerated]
		internal double double_5;

		[CompilerGenerated]
		internal long long_2;

		[CompilerGenerated]
		internal double double_6;

		[CompilerGenerated]
		internal bool bool_0;

		[SpecialName]
		[CompilerGenerated]
		public nint method_1927()
		{
			return nint;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1928(nint P_0)
		{
			nint = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1929()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1930(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1931()
		{
			return @double;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1932(double P_0)
		{
			@double = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1933()
		{
			return double_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1934(double P_0)
		{
			double_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1935()
		{
			return double_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1936(double P_0)
		{
			double_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1937()
		{
			return double_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1938(double P_0)
		{
			double_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1939()
		{
			return double_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1940(double P_0)
		{
			double_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1941()
		{
			return double_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1942(double P_0)
		{
			double_4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long method_1943()
		{
			return @long;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1944(long P_0)
		{
			@long = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long method_1945()
		{
			return long_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1946(long P_0)
		{
			long_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1947()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1948(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long method_1949()
		{
			return long_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1950(long P_0)
		{
			long_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1951()
		{
			return double_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1952(double P_0)
		{
			double_5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long method_1953()
		{
			return long_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1954(long P_0)
		{
			long_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1955()
		{
			return double_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1956(double P_0)
		{
			double_6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1957()
		{
			return bool_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1958(bool P_0)
		{
			bool_0 = P_0;
		}
	}

	internal struct Struct335
	{
		public (Point Start, Point End)[] array;

		public Vector3[]? array_0;
	}

	[CompilerGenerated]
	internal static class Class744
	{
		public static Action<Class85.Enum2> action_1;

		public static Action action;
	}

	internal static bool @bool;

	internal static bool bool_0;

	internal static double @double = 100.0;

	internal static readonly Dictionary<nint, Class743> dictionary_2 = new Dictionary<nint, Class743>();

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

	internal static OverlayGpu.Camera camera;

	internal static readonly OverlayGpu.Batch batch = new OverlayGpu.Batch();

	internal const float @float = 2f;

	internal static readonly Vector4 vector4 = new Vector4(0.55f, 0.95f, 1f, 1f);

	internal static readonly List<Struct335> list_1_0 = new List<Struct335>();

	internal static bool bool_1;

	internal static readonly Color4 color4 = new Color4(1f, 0.55f, 0.1f);

	public const string @string = "[Seeker]";

	internal static readonly HashSet<nint> hashSet_1 = new HashSet<nint>();

	internal const string CardId = "iron_sword";

	[SpecialName]
	public static bool smethod_3559()
	{
		if (@bool)
		{
			return bool_0;
		}
		return false;
	}

	public static bool smethod_3560(bool P_0)
	{
		if (P_0)
		{
			bool num = @bool;
			@bool = true;
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1303(), true);
			if (!bool_1)
			{
				bool_1 = true;
				Class85.smethod_84(smethod_3561);
				Class85.smethod_88(smethod_3562);
			}
			if (!num && Class85.smethod_91() == Class85.Enum2.enum2_0)
			{
				smethod_3563(true);
			}
		}
		else
		{
			@bool = false;
			smethod_3563(false);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1303(), false);
		}
		return true;
	}

	internal static void smethod_3561(Class85.Enum2 P_0)
	{
		if (@bool && !bool_0 && P_0 == Class85.Enum2.enum2_0)
		{
			smethod_3563(true);
			NotificationManager.ShowNotification(StringDecryptor.Decode_1885(), 2.0);
		}
	}

	internal static void smethod_3562()
	{
		if (@bool && bool_0)
		{
			smethod_3563(false);
		}
	}

	internal static void smethod_3563(bool P_0)
	{
		bool_0 = P_0;
		if (P_0)
		{
			HashHelper.smethod_2389(StringDecryptor.Decode_1303(), true);
			ClientCore.smethod_453();
		}
		else
		{
			lock (dictionary_2)
			{
				dictionary_2.Clear();
			}
			lock (list_1_0)
			{
				list_1_0.Clear();
			}
			lock (hashSet_1)
			{
				hashSet_1.Clear();
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1303(), false);
		}
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1303(), P_0 ? StringDecryptor.Decode_1886() : StringDecryptor.Decode_0());
	}

	internal static bool smethod_3564(string? P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			return P_0.Trim().Equals(StringDecryptor.Decode_1887(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool smethod_3565(nint P_0, string? P_1)
	{
		if (!@bool || !bool_0 || string.IsNullOrWhiteSpace(P_1))
		{
			return false;
		}
		if (!smethod_3564(P_1))
		{
			return true;
		}
		lock (hashSet_1)
		{
			return hashSet_1.Contains(P_0);
		}
	}

	public static Color4? smethod_3566(nint P_0, string? P_1)
	{
		if (!smethod_3565(P_0, P_1))
		{
			return null;
		}
		return color4;
	}

	internal static bool smethod_3567(nint P_0, double P_1, double P_2, double P_3)
	{
		Class83.Class84 @class = Class83.smethod_78(P_0, new Vector3((float)P_1, (float)P_2, (float)P_3));
		if (@class == null)
		{
			return false;
		}
		if (@class.nullable_1?.method_212() == StringDecryptor.Decode_1888())
		{
			return true;
		}
		Class83.Struct24?[] array = @class.array;
		foreach (Class83.Struct24? @struct in array)
		{
			if (@struct.HasValue)
			{
				return true;
			}
		}
		return false;
	}

	public static bool smethod_3568(bool P_0, double P_1)
	{
		@double = P_1;
		return smethod_3560(P_0);
	}

	internal static void smethod_3569()
	{
		if (!@bool)
		{
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (!@struct.HasValue)
		{
			return;
		}
		Struct214 proj = @struct.GetValueOrDefault();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		double num = 1.62;
		long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4, bool_0).Entities;
		HashSet<nint> hashSet = new HashSet<nint>();
		lock (dictionary_2)
		{
			if (item != null && item.Count > 0)
			{
				foreach (var item2 in item)
				{
					if (item2.Item4 == IntPtr.Zero)
					{
						continue;
					}
					hashSet.Add(item2.Item4);
					double num3 = (double)item2.Item2 - num;
					double num4 = Math.Floor(item2.Item1);
					double num5 = Math.Floor(num3 + 0.1);
					double num6 = Math.Floor(item2.Item3);
					if (ClientCore.smethod_414())
					{
						int num7 = (int)num4;
						int num8 = (int)num5;
						int num9 = (int)num6;
						if (!ClientCore.smethod_444(num7, num8, num9))
						{
							num4 = num7;
							num5 = num8;
							num6 = num9;
						}
						else if (!ClientCore.smethod_444(num7, num8 + 1, num9))
						{
							num4 = num7;
							num5 = num8 + 1;
							num6 = num9;
						}
					}
					if (!dictionary_2.TryGetValue(item2.Item4, out Class743 value))
					{
						Class743 @class = new Class743();
						@class.method_1928(item2.Item4);
						@class.method_1930(item2.Item5);
						@class.method_1932(item2.Item1);
						@class.method_1934(item2.Item2);
						@class.method_1936(item2.Item3);
						@class.method_1938(num4);
						@class.method_1940(num5);
						@class.method_1942(num6);
						@class.method_1944(num2);
						value = value;
						dictionary_2[item2.Item4] = value;
					}
					double num10 = (double)(num2 - value.method_1943()) / 1000.0;
					if (num10 > 0.01 && num10 < 1.0)
					{
						double num11 = Math.Sqrt(Math.Pow((double)item2.Item1 - value.method_1931(), 2.0) + Math.Pow((double)item2.Item3 - value.method_1935(), 2.0));
						value.method_1952(num11 / num10);
					}
					value.method_1932(item2.Item1);
					value.method_1934(item2.Item2);
					value.method_1936(item2.Item3);
					value.method_1956(num3);
					bool flag = smethod_3564(item2.Item5);
					if (flag && bool_0)
					{
						bool flag2;
						lock (hashSet_1)
						{
							flag2 = hashSet_1.Contains(item2.Item4);
						}
						if (!flag2 && smethod_3567(item2.Item4, item2.Item1, item2.Item2, item2.Item3))
						{
							lock (hashSet_1)
							{
								hashSet_1.Add(item2.Item4);
							}
							flag2 = true;
						}
						flag = !flag2;
					}
					value.method_1958(flag);
					value.method_1944(num2);
					value.method_1946(0L);
					if (value.method_1947())
					{
						if (Math.Sqrt(Math.Pow((double)item2.Item1 - (value.method_1937() + 0.5), 2.0) + Math.Pow((double)item2.Item3 - (value.method_1941() + 0.5), 2.0)) > 1.8 || value.method_1951() > 2.0)
						{
							value.method_1948(false);
						}
					}
					else
					{
						value.method_1938(num4);
						value.method_1940(num5);
						value.method_1942(num6);
					}
				}
			}
			List<nint> list = new List<nint>();
			foreach (KeyValuePair<nint, Class743> item3 in dictionary_2)
			{
				Class743 value2 = item3.Value;
				if (hashSet.Contains(value2.method_1927()))
				{
					continue;
				}
				if (!value2.method_1947())
				{
					if (value2.method_1945() == 0L)
					{
						value2.method_1946(num2);
					}
					else if (num2 - value2.method_1945() >= 500)
					{
						if (value2.method_1951() < 4.0)
						{
							value2.method_1948(true);
							value2.method_1950(num2);
						}
						else
						{
							list.Add(item3.Key);
						}
					}
				}
				else if (num2 - value2.method_1949() > 180000)
				{
					list.Add(item3.Key);
				}
				else if (num2 - value2.method_1953() >= 250)
				{
					value2.method_1954(num2);
					if (ClientCore.smethod_444((int)value2.method_1937(), (int)value2.method_1939(), (int)value2.method_1941()))
					{
						list.Add(item3.Key);
					}
				}
			}
			foreach (nint item4 in list)
			{
				dictionary_2.Remove(item4);
			}
		}
		smethod_3570(in proj);
	}

	internal static void smethod_3570(in Struct214 proj)
	{
		double num = proj.@double;
		double double_ = proj.double_0;
		double double_2 = proj.double_1;
		double double_3 = proj.double_4;
		double double_4 = proj.double_5;
		double double_5 = proj.double_6;
		double double_6 = proj.double_7;
		double double_7 = proj.double_2;
		double double_8 = proj.double_3;
		bool available = OverlayGpu.Available;
		lock (list_1_0)
		{
			list_1_0.Clear();
			if (available)
			{
				camera = proj.method_1382();
			}
			lock (dictionary_2)
			{
				foreach (KeyValuePair<nint, Class743> item3 in dictionary_2)
				{
					Class743 value = item3.Value;
					double num2;
					double num3;
					double num4;
					if (value.method_1947())
					{
						num2 = value.method_1937();
						num3 = value.method_1939();
						num4 = value.method_1941();
					}
					else
					{
						if (!value.method_1957())
						{
							continue;
						}
						Vector3 vector = ClientCore.smethod_207(value.method_1927());
						num2 = value.method_1931() + (double)vector.X - 0.5;
						num3 = value.method_1955() + (double)vector.Y;
						num4 = value.method_1935() + (double)vector.Z - 0.5;
					}
					double num5 = num2 + 0.5 - num;
					double num6 = num3 + 0.5 - double_;
					double num7 = num4 + 0.5 - double_2;
					if (Math.Sqrt(num5 * num5 + num6 * num6 + num7 * num7) > @double)
					{
						continue;
					}
					double num8 = num2;
					double num9 = num2 + 1.0;
					double num10 = num3;
					double num11 = num3 + 1.0;
					double num12 = num4;
					double num13 = num4 + 1.0;
					Class742.array[0] = (X: num8, Y: num10, Z: num12);
					Class742.array[1] = (X: num9, Y: num10, Z: num12);
					Class742.array[2] = (X: num9, Y: num10, Z: num13);
					Class742.array[3] = (X: num8, Y: num10, Z: num13);
					Class742.array[4] = (X: num8, Y: num11, Z: num12);
					Class742.array[5] = (X: num9, Y: num11, Z: num12);
					Class742.array[6] = (X: num9, Y: num11, Z: num13);
					Class742.array[7] = (X: num8, Y: num11, Z: num13);
					for (int i = 0; i < 8; i++)
					{
						(double, double, double) tuple = Class742.array[i];
						array_0[i] = proj.method_1386(tuple.Item1, tuple.Item2, tuple.Item3);
					}
					if (available)
					{
						bool flag = false;
						for (int j = 0; j < 8; j++)
						{
							if (flag)
							{
								break;
							}
							flag = array_0[j].Vz >= 0.05;
						}
						if (flag)
						{
							Vector3[] array = new Vector3[8];
							for (int k = 0; k < 8; k++)
							{
								array[k] = new Vector3((float)((((k & 1) != 0) ? num9 : num8) - num), (float)((((k & 2) != 0) ? num11 : num10) - double_), (float)((((k & 4) != 0) ? num13 : num12) - double_2));
							}
							list_1_0.Add(new Struct335
							{
								array_0 = array
							});
						}
						continue;
					}
					list_1.Clear();
					(int, int)[] array2 = array_1;
					for (int l = 0; l < array2.Length; l++)
					{
						(int, int) tuple2 = array2[l];
						if (Class530.smethod_2374(array_0[tuple2.Item1], array_0[tuple2.Item2], double_5, double_6, double_4, double_3, double_7, double_8, out var item, out var item2))
						{
							list_1.Add((item, item2));
						}
					}
					if (list_1.Count > 0)
					{
						list_1_0.Add(new Struct335
						{
							array = list_1.ToArray()
						});
					}
				}
			}
		}
	}

	public static void smethod_3571(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Color4 color = new Color4(0.2f, 0.9f, 1f, 0.45f);
		Color4 color2 = new Color4(1f, 1f, 1f, 0.95f);
		lock (list_1_0)
		{
			batch.Clear();
			batch.Cam = camera;
			batch.GlowGain = Class720.smethod_3478();
			foreach (Struct335 item2 in list_1_0)
			{
				Vector3[] array = item2.array_0;
				if (array != null)
				{
					(int, int, int, int)[] boxEdges = OverlayGpu.BoxEdges;
					for (int i = 0; i < boxEdges.Length; i++)
					{
						var (num, num2, _, _) = boxEdges[i];
						batch.Lines.Add(new OverlayGpu.Line(array[num], array[num2], vector4, 2f, Class720.smethod_3480()));
					}
				}
				else if (item2.array != null)
				{
					(Point, Point)[] array2 = item2.array;
					for (int i = 0; i < array2.Length; i++)
					{
						(Point, Point) tuple2 = array2[i];
						Point item = tuple2.Item1;
						float x = (float)item.X;
						item = tuple2.Item1;
						float y = (float)item.Y;
						item = tuple2.Item2;
						float x2 = (float)item.X;
						item = tuple2.Item2;
						P_0.DrawLine(x, y, x2, (float)item.Y, color, 4.5f);
						item = tuple2.Item1;
						float x3 = (float)item.X;
						item = tuple2.Item1;
						float y2 = (float)item.Y;
						item = tuple2.Item2;
						float x4 = (float)item.X;
						item = tuple2.Item2;
						P_0.DrawLine(x3, y2, x4, (float)item.Y, color2, 2f);
					}
				}
			}
			if (!batch.IsEmpty)
			{
				OverlayGpu.TryDraw(P_0, batch);
			}
		}
	}

	internal static void smethod_3572()
	{
		smethod_3568(NotificationState.smethod_4609(StringDecryptor.Decode_1889()), Class745.smethod_3573().property_330);
	}
}
