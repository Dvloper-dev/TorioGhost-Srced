using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns11;
using ns3;
using ns4;

namespace ns1;

internal static class Class565
{
	internal struct Struct218
	{
		public Enum6 enum6;

		public long @long;

		public long long_0;

		public int @int;

		public double @double;

		public bool @bool;
	}

	internal struct Struct219
	{
		public int @int;

		public int int_0;

		public int int_1;

		public Enum6 enum6;

		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public double double_4;

		public double double_5;

		public double double_6;

		public bool @bool;

		public bool bool_0;

		public int int_2;
	}

	internal struct Struct220
	{
		public int @int;

		public int int_0;

		public Point point;

		public bool @bool;

		public double @double;

		public Enum6 enum6;

		public string @string;

		public bool bool_0;

		public Point point_0;

		public bool bool_1;

		public int int_1;

		public int int_2;

		public int int_3;

		public int int_4;

		public int int_5;

		public int int_6;

		public int int_7;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class566
	{
		public static readonly Class566 class566 = new Class566();

		public static Comparison<(int X, int Y, int Z, Enum6 Type, double Distance)> comparison_1;

		public static Comparison<(int X, int Y, int Z, double DistSq)> comparison_1_0;

		public static Comparison<((int X, int Y, int Z) Pos, double DistSq)> comparison_1_1;

		public static Comparison<Struct219> comparison_1_2;

		internal int method_1482((int X, int Y, int Z, Enum6 Type, double Distance) a, (int X, int Y, int Z, Enum6 Type, double Distance) b)
		{
			return a.Distance.CompareTo(b.Distance);
		}

		internal int method_1483((int X, int Y, int Z, double DistSq) a, (int X, int Y, int Z, double DistSq) b)
		{
			return a.DistSq.CompareTo(b.DistSq);
		}

		internal int method_1484(((int X, int Y, int Z) Pos, double DistSq) a, ((int X, int Y, int Z) Pos, double DistSq) b)
		{
			return a.DistSq.CompareTo(b.DistSq);
		}

		internal int method_1485(Struct219 P_0, Struct219 P_1)
		{
			return P_0.@double.CompareTo(P_1.@double);
		}
	}

	[CompilerGenerated]
	internal sealed class Class567
	{
		public Enum6 enum6;

		public long @long;

		internal Struct218 method_1486((int X, int Y, int Z) _)
		{
			Interlocked.Increment(ref int_0);
			return new Struct218
			{
				enum6 = enum6,
				@long = @long,
				long_0 = @long,
				@int = 1
			};
		}

		internal Struct218 method_1487((int X, int Y, int Z) _, Struct218 P_1)
		{
			if (P_1.@bool)
			{
				Interlocked.Increment(ref int_0);
				smethod_2582();
			}
			P_1.@bool = false;
			P_1.enum6 = enum6;
			P_1.@long = @long;
			long num = @long - P_1.long_0;
			if (num >= 250)
			{
				P_1.@double = ((P_1.@int <= 1) ? ((double)num) : (P_1.@double * 0.7 + (double)num * 0.3));
				P_1.@int++;
				P_1.long_0 = @long;
			}
			return P_1;
		}
	}

	[CompilerGenerated]
	internal sealed class Class568
	{
		public List<((int X, int Y, int Z) Pos, double DistSq)> list_1;

		internal void method_1488()
		{
			try
			{
				smethod_2611(list_1);
			}
			catch (Exception)
			{
			}
			finally
			{
				Interlocked.Exchange(ref int_8, 0);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class569
	{
		public double @double;

		public double double_0;

		public double double_1;

		internal void method_1489()
		{
			try
			{
				List<(int, int, int, Enum6)> list = new List<(int, int, int, Enum6)>(1024);
				if (!ClientCore.smethod_415(@double, double_0, double_1, list))
				{
					long_1 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - 1000 + 250;
				}
				else
				{
					if (!bool_0)
					{
						return;
					}
					long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
					Struct218 value;
					foreach (var item in list)
					{
						if (item.Item4 == Enum6.enum6_13)
						{
							Class432.smethod_2088(item.Item1, item.Item2, item.Item3);
							continue;
						}
						(int, int, int) tuple = (item.Item1, item.Item2, item.Item3);
						hashSet.Add(tuple);
						ConcurrentDictionary<(int X, int Y, int Z), Struct218> concurrentDictionary_ = concurrentDictionary_2;
						value = new Struct218
						{
							enum6 = item.Item4,
							@long = num
						};
						concurrentDictionary_[tuple] = value;
					}
					{
						foreach (var key in concurrentDictionary_2.Keys)
						{
							if (!hashSet.Contains(key))
							{
								concurrentDictionary_2.TryRemove(key, out value);
							}
						}
						return;
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				Interlocked.Exchange(ref int_4, 0);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct221
	{
		public Vector3 vector3;

		public Vector3 vector3_0;
	}

	internal static volatile bool @bool;

	internal static volatile bool bool_0;

	[CompilerGenerated]
	internal static double @double;

	[CompilerGenerated]
	internal static bool bool_1;

	[CompilerGenerated]
	internal static bool bool_2;

	[CompilerGenerated]
	internal static bool bool_3;

	[CompilerGenerated]
	internal static bool bool_4;

	[CompilerGenerated]
	internal static bool bool_5;

	[CompilerGenerated]
	internal static bool bool_6;

	[CompilerGenerated]
	internal static bool bool_7;

	[CompilerGenerated]
	internal static bool bool_8;

	[CompilerGenerated]
	internal static bool bool_9;

	[CompilerGenerated]
	internal static bool bool_10;

	[CompilerGenerated]
	internal static bool bool_11;

	[CompilerGenerated]
	internal static bool bool_12;

	[CompilerGenerated]
	internal static bool bool_13;

	[CompilerGenerated]
	internal static int @int;

	[CompilerGenerated]
	internal static bool bool_14;

	[CompilerGenerated]
	internal static bool bool_15;

	internal static readonly ConcurrentDictionary<(int X, int Y, int Z), Struct218> concurrentDictionary_2;

	internal static readonly List<(int X, int Y, int Z, Enum6 Type)> list_1;

	internal static readonly List<(int X, int Y, int Z)> list_1_0;

	internal static readonly List<(int X, int Y, int Z)> list_1_1;

	internal static readonly object @object;

	internal const long @long = 100L;

	internal static int int_0;

	internal static int int_1;

	internal static int int_2;

	internal static long long_0;

	internal static int int_3;

	internal static readonly List<(int X, int Y, int Z, double DistSq)> list_1_2;

	internal static readonly List<(int X, int Y, int Z)> list_1_3;

	internal static readonly HashSet<(int X, int Y, int Z)> hashSet_1;

	internal static int int_4;

	internal static long long_1;

	internal const long long_2 = 1000L;

	internal const long long_3 = 250L;

	internal const int int_5 = 2;

	internal const double double_0 = 6.0;

	internal const long long_4 = 3000L;

	[CompilerGenerated]
	internal static bool bool_16;

	internal static long long_5;

	internal const int int_6 = 200;

	internal const int int_7 = 60;

	internal static readonly (double X, double Y, double Z)[] array;

	internal static readonly (double Vx, double Vy, double Vz)[] array_0;

	internal static readonly (int A, int B, (int X, int Y, int Z) F1, (int X, int Y, int Z) F2)[] array_1;

	internal static readonly (int A, int B, int C, int D, (int X, int Y, int Z) N)[] array_2;

	internal static readonly Vector2[] array_3;

	internal static readonly List<Vector2> list_1_4;

	internal static readonly Dictionary<(int X, int Y, int Z), Enum6> dictionary_2;

	internal static readonly Dictionary<System.Windows.Media.Color, List<Vector2>> dictionary_2_0;

	internal static readonly Dictionary<System.Windows.Media.Color, List<Vector2>> dictionary_2_1;

	internal static readonly Dictionary<(Enum6, int, int), string> dictionary_2_2;

	internal static readonly Dictionary<(int X, int Y, int Z), (int X, int Y, int Z)> dictionary_2_3;

	internal static readonly Dictionary<(int X, int Y, int Z), int> dictionary_2_4;

	internal static readonly Stack<(int X, int Y, int Z)> stack_1;

	internal static readonly List<(int X, int Y, int Z)> list_1_5;

	internal static readonly (int X, int Y, int Z)[] array_4;

	internal static readonly Dictionary<(int X, int Y, int Z), double> dictionary_2_5;

	internal static readonly List<Struct219> list_1_6;

	internal static readonly List<(Point Start, Point End)> list_1_7;

	internal static readonly HashSet<(int X, int Y, int Z)> hashSet_1_0;

	internal static readonly List<Struct220> list_1_8;

	internal static bool bool_17;

	internal static OverlayGpu.Camera camera;

	internal static readonly List<(Vector3 A, Vector3 B)> list_1_9;

	internal static readonly List<Vector3> list_1_10;

	internal static readonly OverlayGpu.Batch batch;

	internal const float @float = 1.5f;

	internal const float float_0 = 0.22f;

	internal static readonly Typeface typeface;

	internal static readonly SolidColorBrush solidColorBrush;

	internal static readonly Dictionary<Enum6, (Pen BorderPen, Brush FillBrush, Brush TextBrush, string DisplayName)> dictionary_2_6;

	[CompilerGenerated]
	internal static bool bool_18;

	internal const long long_6 = 250L;

	internal static long long_7;

	internal static readonly ConcurrentDictionary<(int X, int Y, int Z), (bool Exposed, long CheckedMs)> concurrentDictionary_2_0;

	internal static int int_8;

	internal static long long_8;

	internal static volatile bool bool_19;

	internal const long long_9 = 300L;

	internal const long long_10 = 2000L;

	internal const long long_11 = 30000L;

	internal const int int_9 = 512;

	[SpecialName]
	public static bool smethod_2542()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_2543()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_2544()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2545(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2546()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2547(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2548()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2549(bool P_0)
	{
		bool_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2550()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2551(bool P_0)
	{
		bool_3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2552()
	{
		return bool_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2553(bool P_0)
	{
		bool_4 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2554()
	{
		return bool_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2555(bool P_0)
	{
		bool_5 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2556()
	{
		return bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2557(bool P_0)
	{
		bool_6 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2558()
	{
		return bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2559(bool P_0)
	{
		bool_7 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2560()
	{
		return bool_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2561(bool P_0)
	{
		bool_8 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2562()
	{
		return bool_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2563(bool P_0)
	{
		bool_9 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2564()
	{
		return bool_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2565(bool P_0)
	{
		bool_10 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2566()
	{
		return bool_11;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2567(bool P_0)
	{
		bool_11 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2568()
	{
		return bool_12;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2569(bool P_0)
	{
		bool_12 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2570()
	{
		return bool_13;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2571(bool P_0)
	{
		bool_13 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static int smethod_2572()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2573(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2574()
	{
		return bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2575(bool P_0)
	{
		bool_14 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2576()
	{
		return bool_15;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2577(bool P_0)
	{
		bool_15 = P_0;
	}

	public static void smethod_2578(IEnumerable<string> P_0)
	{
		HashSet<string> hashSet = new HashSet<string>(P_0, StringComparer.OrdinalIgnoreCase);
		smethod_2547(hashSet.Contains(StringDecryptor.Decode_586()) || hashSet.Contains(StringDecryptor.Decode_1357()));
		smethod_2549(hashSet.Contains(StringDecryptor.Decode_968()) || hashSet.Contains(StringDecryptor.Decode_695()));
		smethod_2551(hashSet.Contains(StringDecryptor.Decode_970()) || hashSet.Contains(StringDecryptor.Decode_1358()));
		smethod_2553(hashSet.Contains(StringDecryptor.Decode_587()) || hashSet.Contains(StringDecryptor.Decode_1359()));
		smethod_2555(hashSet.Contains(StringDecryptor.Decode_757()) || hashSet.Contains(StringDecryptor.Decode_1360()));
		smethod_2557(hashSet.Contains(StringDecryptor.Decode_971()) || hashSet.Contains(StringDecryptor.Decode_1361()));
		smethod_2559(hashSet.Contains(StringDecryptor.Decode_972()) || hashSet.Contains(StringDecryptor.Decode_1362()));
		smethod_2561(hashSet.Contains(StringDecryptor.Decode_973()) || hashSet.Contains(StringDecryptor.Decode_1363()));
		smethod_2563(hashSet.Contains(StringDecryptor.Decode_684()) || hashSet.Contains(StringDecryptor.Decode_1364()));
		smethod_2565(hashSet.Contains(StringDecryptor.Decode_692()) || hashSet.Contains(StringDecryptor.Decode_1365()) || hashSet.Contains(StringDecryptor.Decode_1366()));
		smethod_2567(hashSet.Contains(StringDecryptor.Decode_1367()) || hashSet.Contains(StringDecryptor.Decode_1368()));
	}

	internal static bool smethod_2579(Enum6 P_0)
	{
		if (P_0 - 10 <= Enum6.enum6_2)
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	internal static double smethod_2580()
	{
		double num = 0.0;
		if (@bool)
		{
			num = Math.Max(num, smethod_2544());
		}
		if (Class564.smethod_2521())
		{
			num = Math.Max(num, Class564.smethod_2522());
		}
		if (!(num > 0.0))
		{
			return smethod_2544();
		}
		return num;
	}

	public static void smethod_2581()
	{
		long_1 = 0L;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2582()
	{
		return bool_16;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2583(bool P_0)
	{
		bool_16 = P_0;
	}

	internal static void smethod_2584()
	{
		dictionary_2_3.Clear();
		dictionary_2_4.Clear();
		foreach (var (tuple2, enum2) in dictionary_2)
		{
			if (dictionary_2_3.ContainsKey(tuple2))
			{
				continue;
			}
			List<(int, int, int)> list = list_1_5;
			list.Clear();
			stack_1.Clear();
			stack_1.Push(tuple2);
			dictionary_2_3[tuple2] = tuple2;
			while (stack_1.Count > 0)
			{
				(int, int, int) item = stack_1.Pop();
				list.Add(item);
				(int, int, int)[] array = array_4;
				for (int i = 0; i < array.Length; i++)
				{
					(int, int, int) tuple3 = array[i];
					(int, int, int) tuple4 = (item.Item1 + tuple3.Item1, item.Item2 + tuple3.Item2, item.Item3 + tuple3.Item3);
					if (!dictionary_2_3.ContainsKey(tuple4) && smethod_2585(tuple4.Item1, tuple4.Item2, tuple4.Item3, enum2))
					{
						dictionary_2_3[tuple4] = tuple2;
						stack_1.Push(tuple4);
					}
				}
			}
			(int, int, int) tuple5 = list[0];
			double num = double.MaxValue;
			foreach (var item2 in list)
			{
				if (dictionary_2_5.TryGetValue(item2, out var value) && value < num)
				{
					num = value;
					tuple5 = item2;
				}
			}
			foreach (var item3 in list)
			{
				dictionary_2_3[item3] = tuple5;
			}
			dictionary_2_4[tuple5] = list.Count;
		}
	}

	internal static bool smethod_2585(int P_0, int P_1, int P_2, Enum6 P_3)
	{
		if (P_3 != Enum6.enum6_16 && dictionary_2.TryGetValue((P_0, P_1, P_2), out var value))
		{
			return value == P_3;
		}
		return false;
	}

	internal static bool smethod_2586(int P_0, int P_1, int P_2, Enum6 P_3, (int X, int Y, int Z) f1, (int X, int Y, int Z) f2)
	{
		bool flag = smethod_2585(P_0 + f1.X, P_1 + f1.Y, P_2 + f1.Z, P_3);
		bool flag2 = smethod_2585(P_0 + f2.X, P_1 + f2.Y, P_2 + f2.Z, P_3);
		if (!flag && !flag2)
		{
			return true;
		}
		if (flag && flag2)
		{
			return false;
		}
		return smethod_2585(P_0 + f1.X + f2.X, P_1 + f1.Y + f2.Y, P_2 + f1.Z + f2.Z, P_3);
	}

	static Class565()
	{
		@double = 64.0;
		bool_1 = true;
		bool_2 = true;
		bool_3 = true;
		bool_4 = true;
		bool_5 = true;
		bool_6 = false;
		bool_7 = false;
		bool_8 = false;
		bool_9 = false;
		bool_10 = true;
		bool_11 = true;
		bool_12 = true;
		bool_13 = false;
		@int = 0;
		bool_14 = true;
		bool_15 = false;
		concurrentDictionary_2 = new ConcurrentDictionary<(int, int, int), Struct218>();
		list_1 = new List<(int, int, int, Enum6)>(512);
		list_1_0 = new List<(int, int, int)>(512);
		list_1_1 = new List<(int, int, int)>(256);
		@object = new object();
		int_0 = 0;
		int_1 = -1;
		int_2 = -1;
		long_0 = 0L;
		int_3 = 0;
		list_1_2 = new List<(int, int, int, double)>(1024);
		list_1_3 = new List<(int, int, int)>(2048);
		hashSet_1 = new HashSet<(int, int, int)>(2048);
		int_4 = 0;
		long_1 = 0L;
		bool_16 = false;
		long_5 = 0L;
		array = new(double, double, double)[8];
		array_0 = new(double, double, double)[8];
		array_1 = new(int, int, (int, int, int), (int, int, int))[12]
		{
			(0, 1, (0, -1, 0), (0, 0, -1)),
			(1, 2, (1, 0, 0), (0, -1, 0)),
			(2, 3, (0, -1, 0), (0, 0, 1)),
			(3, 0, (-1, 0, 0), (0, -1, 0)),
			(4, 5, (0, 1, 0), (0, 0, -1)),
			(5, 6, (1, 0, 0), (0, 1, 0)),
			(6, 7, (0, 1, 0), (0, 0, 1)),
			(7, 4, (-1, 0, 0), (0, 1, 0)),
			(0, 4, (-1, 0, 0), (0, 0, -1)),
			(1, 5, (1, 0, 0), (0, 0, -1)),
			(2, 6, (1, 0, 0), (0, 0, 1)),
			(3, 7, (-1, 0, 0), (0, 0, 1))
		};
		array_2 = new(int, int, int, int, (int, int, int))[6]
		{
			(0, 1, 2, 3, (0, -1, 0)),
			(4, 5, 6, 7, (0, 1, 0)),
			(0, 1, 5, 4, (0, 0, -1)),
			(1, 2, 6, 5, (1, 0, 0)),
			(2, 3, 7, 6, (0, 0, 1)),
			(3, 0, 4, 7, (-1, 0, 0))
		};
		array_3 = new Vector2[8];
		list_1_4 = new List<Vector2>(4096);
		dictionary_2 = new Dictionary<(int, int, int), Enum6>(512);
		dictionary_2_0 = new Dictionary<System.Windows.Media.Color, List<Vector2>>();
		dictionary_2_1 = new Dictionary<System.Windows.Media.Color, List<Vector2>>();
		dictionary_2_2 = new Dictionary<(Enum6, int, int), string>();
		dictionary_2_3 = new Dictionary<(int, int, int), (int, int, int)>(512);
		dictionary_2_4 = new Dictionary<(int, int, int), int>(256);
		stack_1 = new Stack<(int, int, int)>(64);
		list_1_5 = new List<(int, int, int)>(64);
		array_4 = new(int, int, int)[6]
		{
			(1, 0, 0),
			(-1, 0, 0),
			(0, 1, 0),
			(0, -1, 0),
			(0, 0, 1),
			(0, 0, -1)
		};
		dictionary_2_5 = new Dictionary<(int, int, int), double>(512);
		list_1_6 = new List<Struct219>(512);
		list_1_7 = new List<(Point, Point)>(2048);
		hashSet_1_0 = new HashSet<(int, int, int)>();
		list_1_8 = new List<Struct220>(256);
		list_1_9 = new List<(Vector3, Vector3)>(4096);
		list_1_10 = new List<Vector3>(4096);
		batch = new OverlayGpu.Batch();
		typeface = new Typeface(new FontFamily(StringDecryptor.Decode_1369()), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		solidColorBrush = (SolidColorBrush)new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 15, 15, 20)).GetAsFrozen();
		dictionary_2_6 = new Dictionary<Enum6, (Pen, Brush, Brush, string)>();
		concurrentDictionary_2_0 = new ConcurrentDictionary<(int, int, int), (bool, long)>();
		smethod_2589();
		DisposableResource.sproperty_14.method_2283(smethod_2587);
		DisposableResource.sproperty_14.method_2285(smethod_2587);
	}

	public static void smethod_2587()
	{
		concurrentDictionary_2.Clear();
		concurrentDictionary_2_0.Clear();
		long_1 = 0L;
		Interlocked.Increment(ref int_0);
		lock (list_1_8)
		{
			list_1_8.Clear();
			list_1_6.Clear();
			list_1_7.Clear();
			hashSet_1_0.Clear();
		}
	}

	public static void smethod_2588()
	{
		smethod_2587();
	}

	internal static void smethod_2589()
	{
		smethod_2591(Enum6.enum6_0, System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue), StringDecryptor.Decode_1370());
		smethod_2591(Enum6.enum6_1, System.Windows.Media.Color.FromRgb(byte.MaxValue, 61, 0), StringDecryptor.Decode_1371());
		smethod_2591(Enum6.enum6_2, System.Windows.Media.Color.FromRgb(byte.MaxValue, 215, 0), StringDecryptor.Decode_1372());
		smethod_2591(Enum6.enum6_3, System.Windows.Media.Color.FromRgb(209, 213, 219), StringDecryptor.Decode_1373());
		smethod_2591(Enum6.enum6_4, System.Windows.Media.Color.FromRgb(0, 230, 118), StringDecryptor.Decode_1374());
		smethod_2591(Enum6.enum6_5, System.Windows.Media.Color.FromRgb(41, 121, byte.MaxValue), StringDecryptor.Decode_1375());
		smethod_2591(Enum6.enum6_6, System.Windows.Media.Color.FromRgb(byte.MaxValue, 23, 68), StringDecryptor.Decode_960());
		smethod_2591(Enum6.enum6_7, System.Windows.Media.Color.FromRgb(80, 80, 80), StringDecryptor.Decode_1376());
		smethod_2591(Enum6.enum6_8, System.Windows.Media.Color.FromRgb(217, 119, 6), StringDecryptor.Decode_1377());
		smethod_2591(Enum6.enum6_9, System.Windows.Media.Color.FromRgb(byte.MaxValue, 160, 0), StringDecryptor.Decode_1378());
		smethod_2591(Enum6.enum6_10, System.Windows.Media.Color.FromRgb(156, 39, 176), StringDecryptor.Decode_1379());
		smethod_2591(Enum6.enum6_11, System.Windows.Media.Color.FromRgb(233, 30, 99), StringDecryptor.Decode_1380());
		smethod_2591(Enum6.enum6_12, System.Windows.Media.Color.FromRgb(160, 110, 60), StringDecryptor.Decode_1381());
		smethod_2591(Enum6.enum6_15, System.Windows.Media.Color.FromRgb(byte.MaxValue, 82, 82), StringDecryptor.Decode_1382());
		smethod_2591(Enum6.enum6_16, System.Windows.Media.Color.FromRgb(byte.MaxValue, 64, 129), StringDecryptor.Decode_1383());
	}

	public static System.Windows.Media.Color? smethod_2590(Enum6 P_0)
	{
		if (!dictionary_2_6.TryGetValue(P_0, out (Pen, Brush, Brush, string) value) || !(value.Item3 is SolidColorBrush solidColorBrush))
		{
			return null;
		}
		return solidColorBrush.Color;
	}

	internal static void smethod_2591(Enum6 P_0, System.Windows.Media.Color P_1, string P_2)
	{
		Pen pen = new Pen(new SolidColorBrush(P_1), 1.8);
		pen.Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, P_1.R, P_1.G, P_1.B));
		solidColorBrush.Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(P_1);
		solidColorBrush2.Freeze();
		dictionary_2_6[P_0] = (pen, solidColorBrush, solidColorBrush2, P_2);
	}

	public static bool smethod_2592(bool P_0)
	{
		@bool = P_0;
		smethod_2595();
		HashHelper.smethod_2389(StringDecryptor.Decode_1294(), P_0);
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1294(), P_0);
		return true;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2593()
	{
		return bool_18;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2594(bool P_0)
	{
		bool_18 = P_0;
	}

	internal static void smethod_2595()
	{
		if (@bool || Class564.smethod_2521() || smethod_2593())
		{
			if (!ClientCore.smethod_414())
			{
				if (!ClientCore.smethod_304())
				{
					ClientCore.smethod_309();
				}
				ClientCore.smethod_314(true);
			}
			bool_0 = true;
			long_1 = 0L;
		}
		else if (bool_0)
		{
			bool_0 = false;
			ClientCore.smethod_314(false);
			concurrentDictionary_2.Clear();
			lock (list_1_8)
			{
				list_1_8.Clear();
			}
		}
	}

	public static bool smethod_2596(Enum6 P_0)
	{
		if (P_0 - 1 <= Enum6.enum6_7)
		{
			return true;
		}
		return false;
	}

	public static List<(int X, int Y, int Z, Enum6 Type, double Distance)> smethod_2597(double P_0, double P_1, double P_2, double P_3, Enum6 P_4)
	{
		List<(int, int, int, Enum6, double)> list = new List<(int, int, int, Enum6, double)>();
		double num = P_3 * P_3;
		if (ClientCore.smethod_414())
		{
			List<(int, int, int, Enum6)> list2 = new List<(int, int, int, Enum6)>(256);
			if (ClientCore.smethod_415(P_0, P_2, Math.Max(P_3 + 4.0, 16.0), list2))
			{
				long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				foreach (var item in list2)
				{
					if (item.Item4 != Enum6.enum6_13 && item.Item4 != Enum6.enum6_14)
					{
						concurrentDictionary_2[(item.Item1, item.Item2, item.Item3)] = new Struct218
						{
							enum6 = item.Item4,
							@long = num2
						};
					}
				}
			}
		}
		else
		{
			smethod_2602(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
		}
		foreach (KeyValuePair<(int, int, int), Struct218> item2 in concurrentDictionary_2)
		{
			if (item2.Value.@bool)
			{
				continue;
			}
			Enum6 @enum = item2.Value.enum6;
			if ((P_4 == Enum6.enum6 || @enum == P_4) && (P_4 != Enum6.enum6 || smethod_2596(@enum)))
			{
				double num3 = (double)item2.Key.Item1 + 0.5;
				double num4 = (double)item2.Key.Item2 + 0.5;
				double num5 = (double)item2.Key.Item3 + 0.5;
				double num6 = num3 - P_0;
				double num7 = num4 - P_1;
				double num8 = num5 - P_2;
				double num9 = num6 * num6 + num7 * num7 + num8 * num8;
				if (num9 <= num)
				{
					list.Add((item2.Key.Item1, item2.Key.Item2, item2.Key.Item3, @enum, Math.Sqrt(num9)));
				}
			}
		}
		list.Sort(((int X, int Y, int Z, Enum6 Type, double Distance) a, (int X, int Y, int Z, Enum6 Type, double Distance) b) => a.Distance.CompareTo(b.Distance));
		return list;
	}

	public static bool smethod_2598(double P_0, double P_1, double P_2, double P_3, out (int X, int Y, int Z) nearest, out double P_5)
	{
		List<(int, int, int, Enum6, double)> list = smethod_2597(P_0, P_1, P_2, P_3, Enum6.enum6_6);
		if (list.Count > 0)
		{
			nearest = (X: list[0].Item1, Y: list[0].Item2, Z: list[0].Item3);
			P_5 = list[0].Item5;
			return true;
		}
		nearest = default((int, int, int));
		P_5 = double.MaxValue;
		return false;
	}

	public static void smethod_2599(int P_0, int P_1, int P_2)
	{
		concurrentDictionary_2.TryRemove((P_0, P_1, P_2), out var _);
	}

	internal static void smethod_2600(int P_0, int P_1, int P_2, Enum6 P_3, long P_4)
	{
		concurrentDictionary_2.AddOrUpdate((P_0, P_1, P_2), delegate
		{
			Interlocked.Increment(ref int_0);
			return new Struct218
			{
				enum6 = P_3,
				@long = P_4,
				long_0 = P_4,
				@int = 1
			};
		}, delegate((int X, int Y, int Z) _, Struct218 result)
		{
			if (result.@bool)
			{
				Interlocked.Increment(ref int_0);
				smethod_2582();
			}
			result.@bool = false;
			result.enum6 = P_3;
			result.@long = P_4;
			long num = P_4 - result.long_0;
			if (num >= 250)
			{
				result.@double = ((result.@int <= 1) ? ((double)num) : (result.@double * 0.7 + (double)num * 0.3));
				result.@int++;
				result.long_0 = P_4;
			}
			return result;
		});
	}

	internal static void smethod_2601(long P_0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<(int, int, int), Struct218> item in concurrentDictionary_2)
		{
			Struct218 value = item.Value;
			if (value.@bool)
			{
				num3++;
			}
			else
			{
				if (hashSet_1.Contains(item.Key) || value.@int < 2)
				{
					continue;
				}
				num++;
				double num4 = Math.Max(3000.0, value.@double * 6.0);
				if (!((double)(P_0 - value.@long) <= num4))
				{
					Struct218 newValue = value;
					newValue.@bool = true;
					if (concurrentDictionary_2.TryUpdate(item.Key, newValue, value))
					{
						Interlocked.Increment(ref int_0);
						num2++;
						num3++;
						smethod_2582();
					}
				}
			}
		}
		if (smethod_2582() && P_0 - long_5 >= 2000)
		{
			long_5 = P_0;
		}
	}

	internal static void smethod_2602(long P_0)
	{
		lock (@object)
		{
			list_1.Clear();
			list_1_0.Clear();
			list_1_1.Clear();
			ClientCore.smethod_319(list_1, list_1_0);
			ClientCore.smethod_311(list_1_1);
			foreach (var item2 in list_1)
			{
				Enum6 item = item2.Type;
				if (item - 14 > Enum6.enum6_0)
				{
					smethod_2600(item2.X, item2.Y, item2.Z, item2.Type, P_0);
				}
			}
			foreach (var item3 in list_1_1)
			{
				smethod_2603(item3, StringDecryptor.Decode_1384());
			}
			foreach (var item4 in list_1_0)
			{
				smethod_2603(item4, StringDecryptor.Decode_1385());
			}
		}
	}

	internal static void smethod_2603((int X, int Y, int Z) pos, string source)
	{
		if (concurrentDictionary_2.TryGetValue(pos, out var value) && !value.@bool)
		{
			Struct218 newValue = value;
			newValue.@bool = true;
			if (concurrentDictionary_2.TryUpdate(pos, newValue, value))
			{
				Interlocked.Increment(ref int_0);
				smethod_2582();
			}
		}
	}

	internal static void smethod_2604(double P_0, double P_1, double P_2, long P_3)
	{
		int num = Volatile.Read(in int_0);
		int num2 = ClientCore.smethod_302();
		if ((num == int_1 && num2 == int_2) || (num2 == int_2 && P_3 - long_0 < 100))
		{
			return;
		}
		list_1_2.Clear();
		foreach (KeyValuePair<(int, int, int), Struct218> item in concurrentDictionary_2)
		{
			Struct218 value = item.Value;
			if (!value.@bool && value.enum6 != Enum6.enum6_13 && value.enum6 != Enum6.enum6_14)
			{
				double num3 = (double)item.Key.Item1 + 0.5 - P_0;
				double num4 = (double)item.Key.Item2 + 0.5 - P_1;
				double num5 = (double)item.Key.Item3 + 0.5 - P_2;
				list_1_2.Add((item.Key.Item1, item.Key.Item2, item.Key.Item3, num3 * num3 + num4 * num4 + num5 * num5));
			}
		}
		if (list_1_2.Count > 2048)
		{
			list_1_2.Sort(((int X, int Y, int Z, double DistSq) a, (int X, int Y, int Z, double DistSq) b) => a.DistSq.CompareTo(b.DistSq));
		}
		list_1_3.Clear();
		int num6 = Math.Min(list_1_2.Count, 2048);
		for (int num7 = 0; num7 < num6; num7++)
		{
			list_1_3.Add((list_1_2[num7].X, list_1_2[num7].Y, list_1_2[num7].Z));
		}
		int_3 = ClientCore.smethod_310(list_1_3, hashSet_1);
		int_1 = default!;
		int_2 = num2;
		long_0 = P_3;
	}

	public static bool smethod_2605(bool P_0, double P_1)
	{
		smethod_2545(P_1);
		return smethod_2592(P_0);
	}

	internal static bool smethod_2606(Enum6 P_0, string P_1)
	{
		return P_0 switch
		{
			Enum6.enum6_0 => P_1.Contains(StringDecryptor.Decode_586(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_1 => P_1.Contains(StringDecryptor.Decode_968(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_2 => P_1.Contains(StringDecryptor.Decode_970(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_3 => P_1.Contains(StringDecryptor.Decode_587(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_4 => P_1.Contains(StringDecryptor.Decode_757(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_5 => P_1.Contains(StringDecryptor.Decode_971(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_6 => P_1.Contains(StringDecryptor.Decode_972(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_7 => P_1.Contains(StringDecryptor.Decode_973(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_8 => P_1.Contains(StringDecryptor.Decode_684(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_9 => P_1.Contains(StringDecryptor.Decode_148(), StringComparison.OrdinalIgnoreCase) && !P_1.Contains(StringDecryptor.Decode_1352(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_10 => P_1.Contains(StringDecryptor.Decode_1352(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_11 => P_1.Contains(StringDecryptor.Decode_151(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_12 => P_1.Contains(StringDecryptor.Decode_150(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_15 => P_1.Contains(StringDecryptor.Decode_692(), StringComparison.OrdinalIgnoreCase), 
			Enum6.enum6_16 => P_1.Equals(StringDecryptor.Decode_1367(), StringComparison.OrdinalIgnoreCase) || P_1.EndsWith(StringDecryptor.Decode_1386(), StringComparison.OrdinalIgnoreCase) || P_1.Contains(StringDecryptor.Decode_1387(), StringComparison.OrdinalIgnoreCase) || (P_1.Contains(StringDecryptor.Decode_1367(), StringComparison.OrdinalIgnoreCase) && !P_1.Contains(StringDecryptor.Decode_1193(), StringComparison.OrdinalIgnoreCase)), 
			_ => false, 
		};
	}

	internal static void smethod_2607()
	{
		if (!bool_0)
		{
			return;
		}
		if (ThreadWorker.sproperty_11.method_2210())
		{
			lock (list_1_8)
			{
				list_1_8.Clear();
				return;
			}
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (!@struct.HasValue)
		{
			return;
		}
		Struct214 valueOrDefault = @struct.GetValueOrDefault();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		double num = valueOrDefault.@double;
		double num2 = valueOrDefault.double_0;
		double double_ = valueOrDefault.double_1;
		long num3 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		if (ClientCore.smethod_414())
		{
			smethod_2612(tuple.Value.Item1, tuple.Value.Item3, num3);
		}
		else
		{
			if (!ClientCore.smethod_304())
			{
				ClientCore.smethod_309();
				ClientCore.smethod_314(true);
			}
			smethod_2602(num3);
		}
		if (num3 - long_7 >= 250)
		{
			long_7 = num3;
			if (!ClientCore.smethod_414())
			{
				smethod_2601(num3);
			}
			smethod_2608(num, num2, double_, num3);
		}
		if (!ClientCore.smethod_414())
		{
			smethod_2604(num, num2, double_, num3);
		}
		smethod_2610(num, num2, double_, num3);
		smethod_2614(valueOrDefault);
	}

	internal static void smethod_2608(double P_0, double P_1, double P_2, long P_3)
	{
		double num = smethod_2580();
		double num2 = (num + 32.0) * (num + 32.0);
		bool flag = concurrentDictionary_2.Count > 4000;
		List<(int, int, int)> list = null;
		bool flag2 = false;
		foreach (KeyValuePair<(int, int, int), Struct218> item in concurrentDictionary_2)
		{
			double num3 = (double)item.Key.Item1 + 0.5 - P_0;
			double num4 = (double)item.Key.Item2 + 0.5 - P_1;
			double num5 = (double)item.Key.Item3 + 0.5 - P_2;
			bool flag3 = num3 * num3 + num4 * num4 + num5 * num5 > num2;
			if (flag3 || (flag && P_3 - item.Value.@long > 600000))
			{
				(list ?? (list = new List<(int, int, int)>())).Add(item.Key);
				flag2 = flag2 || flag3;
			}
		}
		foreach (KeyValuePair<(int, int, int), (bool, long)> item2 in concurrentDictionary_2_0)
		{
			if (!concurrentDictionary_2.ContainsKey(item2.Key) || P_3 - item2.Value.Item2 > 30000)
			{
				concurrentDictionary_2_0.TryRemove(item2.Key, out (bool, long) _);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (var item3 in list)
		{
			concurrentDictionary_2.TryRemove(item3, out var _);
		}
		if (flag2)
		{
			Interlocked.Increment(ref int_0);
		}
	}

	internal static bool smethod_2609((int X, int Y, int Z) pos)
	{
		if (!concurrentDictionary_2_0.TryGetValue(pos, out (bool, long) value))
		{
			return bool_19;
		}
		return value.Item1;
	}

	internal static void smethod_2610(double P_0, double P_1, double P_2, long P_3)
	{
		if (!smethod_2576() || !@bool || P_3 - long_8 < 300 || Interlocked.CompareExchange(ref int_8, 1, 0) != 0)
		{
			return;
		}
		long_8 = P_3;
		List<((int X, int Y, int Z) Pos, double DistSq)> list_1 = new List<((int, int, int), double)>();
		double num = smethod_2544() * smethod_2544();
		foreach (KeyValuePair<(int, int, int), Struct218> item in concurrentDictionary_2)
		{
			if (!item.Value.@bool && smethod_2596(item.Value.enum6) && (!concurrentDictionary_2_0.TryGetValue(item.Key, out (bool, long) value) || P_3 - value.Item2 >= 2000))
			{
				double num2 = (double)item.Key.Item1 + 0.5 - P_0;
				double num3 = (double)item.Key.Item2 + 0.5 - P_1;
				double num4 = (double)item.Key.Item3 + 0.5 - P_2;
				double num5 = num2 * num2 + num3 * num3 + num4 * num4;
				if (num5 <= num)
				{
					list_1.Add((item.Key, num5));
				}
			}
		}
		if (list_1.Count == 0)
		{
			Interlocked.Exchange(ref int_8, 0);
			return;
		}
		if (list_1.Count > 512)
		{
			list_1.Sort((((int X, int Y, int Z) Pos, double DistSq) a, ((int X, int Y, int Z) Pos, double DistSq) b) => a.DistSq.CompareTo(b.DistSq));
			list_1.RemoveRange(512, list_1.Count - 512);
		}
		Task.Run(delegate
		{
			try
			{
				smethod_2611(list_1);
			}
			catch (Exception)
			{
			}
			finally
			{
				Interlocked.Exchange(ref int_8, 0);
			}
		});
	}

	internal static void smethod_2611(List<((int X, int Y, int Z) Pos, double DistSq)> due)
	{
		HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
		foreach (var item5 in due)
		{
			(int, int, int) item = item5.Pos;
			(int, int, int)[] array = array_4;
			for (int i = 0; i < array.Length; i++)
			{
				(int, int, int) tuple = array[i];
				hashSet.Add((item.Item1 + tuple.Item1, item.Item2 + tuple.Item2, item.Item3 + tuple.Item3));
			}
		}
		Dictionary<(int, int, int), (string, ulong)> dictionary = ClientCore.smethod_434(hashSet);
		long item2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		int num = 0;
		foreach (var item6 in due)
		{
			(int, int, int) item3 = item6.Pos;
			bool item4 = false;
			bool flag = false;
			(int, int, int)[] array = array_4;
			for (int i = 0; i < array.Length; i++)
			{
				(int, int, int) tuple2 = array[i];
				if (dictionary.TryGetValue((item3.Item1 + tuple2.Item1, item3.Item2 + tuple2.Item2, item3.Item3 + tuple2.Item3), out var value) && value.Item1 != null)
				{
					flag = true;
					if (ClientCore.smethod_447(value.Item1))
					{
						item4 = true;
						break;
					}
				}
			}
			if (flag)
			{
				num++;
				concurrentDictionary_2_0[item3] = (item4, item2);
			}
		}
		bool_19 = num == 0;
	}

	internal static void smethod_2612(double P_0, double P_1, long P_2)
	{
		if (P_2 - long_1 < 1000 || Interlocked.CompareExchange(ref int_4, 1, 0) != 0)
		{
			return;
		}
		long_1 = P_2;
		double double_1 = smethod_2580();
		Task.Run(delegate
		{
			try
			{
				List<(int, int, int, Enum6)> list = new List<(int, int, int, Enum6)>(1024);
				if (!ClientCore.smethod_415(P_0, P_1, double_1, list))
				{
					long_1 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - 1000 + 250;
				}
				else if (bool_0)
				{
					long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
					Struct218 value;
					foreach (var item in list)
					{
						if (item.Item4 == Enum6.enum6_13)
						{
							Class432.smethod_2088(item.Item1, item.Item2, item.Item3);
						}
						else
						{
							(int, int, int) tuple = (item.Item1, item.Item2, item.Item3);
							hashSet.Add(tuple);
							ConcurrentDictionary<(int X, int Y, int Z), Struct218> concurrentDictionary = concurrentDictionary_2;
							value = new Struct218
							{
								enum6 = item.Item4,
								@long = num
							};
							concurrentDictionary[tuple] = value;
						}
					}
					{
						foreach (var key in concurrentDictionary_2.Keys)
						{
							if (!hashSet.Contains(key))
							{
								concurrentDictionary_2.TryRemove(key, out value);
							}
						}
						return;
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				Interlocked.Exchange(ref int_4, 0);
			}
		});
	}

	internal static bool smethod_2613(Enum6 P_0)
	{
		return P_0 switch
		{
			Enum6.enum6_0 => smethod_2546(), 
			Enum6.enum6_1 => smethod_2548(), 
			Enum6.enum6_2 => smethod_2550(), 
			Enum6.enum6_3 => smethod_2552(), 
			Enum6.enum6_4 => smethod_2554(), 
			Enum6.enum6_5 => smethod_2556(), 
			Enum6.enum6_6 => smethod_2558(), 
			Enum6.enum6_7 => smethod_2560(), 
			Enum6.enum6_8 => smethod_2562(), 
			Enum6.enum6_9 => Class564.smethod_2524(), 
			Enum6.enum6_10 => Class564.smethod_2526(), 
			Enum6.enum6_11 => Class564.smethod_2528(), 
			Enum6.enum6_12 => Class564.smethod_2530(), 
			Enum6.enum6_15 => smethod_2564(), 
			Enum6.enum6_16 => smethod_2566(), 
			_ => false, 
		};
	}

	internal static void smethod_2614(Struct214 P_0)
	{
		double num = P_0.@double;
		double num2 = P_0.double_0;
		double double_ = P_0.double_1;
		float num3 = P_0.@float;
		float num4 = P_0.float_0;
		double double_2 = P_0.double_4;
		double double_3 = P_0.double_5;
		double double_4 = P_0.double_6;
		double double_5 = P_0.double_7;
		double double_6 = P_0.double_2;
		double double_7 = P_0.double_3;
		bool available = OverlayGpu.Available;
		lock (list_1_8)
		{
			bool_17 = available;
			list_1_9.Clear();
			list_1_10.Clear();
			if (available)
			{
				camera = P_0.method_1382();
			}
			list_1_6.Clear();
			foreach (KeyValuePair<(int, int, int), Struct218> item15 in concurrentDictionary_2)
			{
				(int, int, int) key = item15.Key;
				int item = key.Item1;
				int item2 = key.Item2;
				int item3 = key.Item3;
				Struct218 value = item15.Value;
				if (value.@bool)
				{
					continue;
				}
				bool flag = smethod_2579(value.enum6);
				if ((flag ? (!Class564.smethod_2521()) : (!@bool)) || !smethod_2613(value.enum6) || (!flag && smethod_2576() && smethod_2596(value.enum6) && !smethod_2609(item15.Key)))
				{
					continue;
				}
				double num5 = (flag ? Class564.smethod_2522() : smethod_2544());
				bool flag2 = (flag ? Class564.smethod_2532() : smethod_2570());
				bool flag3 = (flag ? Class564.smethod_2536() : smethod_2574());
				int num6 = (flag ? Class564.smethod_2534() : smethod_2572());
				double num7 = (double)item + 0.5 - num;
				double num8 = (double)item2 + 0.5 - num2;
				double num9 = (double)item3 + 0.5 - double_;
				double num10 = num7 * num7 + num8 * num8 + num9 * num9;
				if (!(num10 > num5 * num5))
				{
					var (double_8, double_9, num11) = Class940.smethod_4492(num7, num8, num9, num3, num4);
					if (!(num11 < -1.5) || flag2)
					{
						list_1_6.Add(new Struct219
						{
							@int = item,
							int_0 = item2,
							int_1 = item3,
							enum6 = value.enum6,
							@double = num10,
							double_0 = Math.Sqrt(num10),
							double_1 = num7,
							double_2 = num8,
							double_3 = num9,
							double_4 = double_8,
							double_5 = double_9,
							double_6 = num11,
							@bool = flag2,
							bool_0 = flag3,
							int_2 = num6
						});
					}
				}
			}
			if (list_1_6.Count > 200)
			{
				list_1_6.Sort((Struct219 struct4, Struct219 struct5) => struct4.@double.CompareTo(struct5.@double));
			}
			int num12 = Math.Min(list_1_6.Count, 200);
			list_1_8.Clear();
			list_1_7.Clear();
			hashSet_1_0.Clear();
			list_1_4.Clear();
			dictionary_2.Clear();
			dictionary_2_5.Clear();
			for (int num13 = 0; num13 < num12 && num13 < list_1_6.Count; num13++)
			{
				Struct219 @struct = list_1_6[num13];
				dictionary_2[(@struct.@int, @struct.int_0, @struct.int_1)] = @struct.enum6;
				dictionary_2_5[(@struct.@int, @struct.int_0, @struct.int_1)] = @struct.@double;
			}
			smethod_2584();
			int num14 = 0;
			Struct221 struct3 = default(Struct221);
			for (int num15 = 0; num15 < num12 && num15 < list_1_6.Count; num15++)
			{
				Struct219 struct2 = list_1_6[num15];
				if (struct2.enum6 == Enum6.enum6_16 && hashSet_1_0.Contains((struct2.@int, struct2.int_0, struct2.int_1)))
				{
					continue;
				}
				int count = list_1_7.Count;
				double num16 = struct2.@int;
				double num17 = (double)struct2.@int + 1.0;
				double num18 = struct2.int_0;
				double num19 = (double)struct2.int_0 + ((struct2.enum6 == Enum6.enum6_16) ? 0.5625 : 1.0);
				double num20 = struct2.int_1;
				double num21 = (double)struct2.int_1 + 1.0;
				double num22 = (double)struct2.@int + 0.5;
				double num23 = (double)struct2.int_0 + ((struct2.enum6 == Enum6.enum6_16) ? (9.0 / 32.0) : 0.5);
				double num24 = (double)struct2.int_1 + 0.5;
				if (struct2.enum6 == Enum6.enum6_16)
				{
					hashSet_1_0.Add((struct2.@int, struct2.int_0, struct2.int_1));
					(int, int)[] array = new(int, int)[4]
					{
						(1, 0),
						(-1, 0),
						(0, 1),
						(0, -1)
					};
					for (int num25 = 0; num25 < array.Length; num25++)
					{
						(int, int) tuple2 = array[num25];
						int item4 = tuple2.Item1;
						int item5 = tuple2.Item2;
						(int, int, int) tuple3 = (struct2.@int + item4, struct2.int_0, struct2.int_1 + item5);
						if (concurrentDictionary_2.TryGetValue(tuple3, out var value2) && value2.enum6 == Enum6.enum6_16 && !value2.@bool)
						{
							hashSet_1_0.Add(tuple3);
							num16 = Math.Min(struct2.@int, tuple3.Item1);
							num17 = Math.Max((double)struct2.@int + 1.0, (double)tuple3.Item1 + 1.0);
							num20 = Math.Min(struct2.int_1, tuple3.Item3);
							num21 = Math.Max((double)struct2.int_1 + 1.0, (double)tuple3.Item3 + 1.0);
							num22 = (num16 + num17) * 0.5;
							num24 = (num20 + num21) * 0.5;
							break;
						}
					}
				}
				double num26 = num22 - num;
				double num27 = num23 - num2;
				double num28 = num24 - double_;
				(double X, double Y, double Z) tuple4 = Class940.smethod_4492(num26, num27, num28, num3, num4);
				double item6 = tuple4.X;
				double item7 = tuple4.Y;
				double item8 = tuple4.Z;
				int count2 = list_1_4.Count;
				int count3 = list_1_9.Count;
				int count4 = list_1_10.Count;
				if (available && item8 >= -1.5)
				{
					struct3.vector3_0 = new Vector3((float)(num16 - num), (float)(num18 - num2), (float)(num20 - double_));
					struct3.vector3 = new Vector3((float)(num17 - num), (float)(num19 - num2), (float)(num21 - double_));
					if (smethod_2568())
					{
						(int, int, int, int, (int, int, int))[] array2 = array_2;
						for (int num25 = 0; num25 < array2.Length; num25++)
						{
							(int, int, int, int, (int, int, int)) tuple5 = array2[num25];
							(int, int, int) item9 = tuple5.Item5;
							if (((item9.Item1 < 0) ? (num < num16) : ((item9.Item1 > 0) ? (num > num17) : ((item9.Item2 < 0) ? (num2 < num18) : ((item9.Item2 > 0) ? (num2 > num19) : ((item9.Item3 < 0) ? (double_ < num20) : (double_ > num21)))))) && !smethod_2585(struct2.@int + item9.Item1, struct2.int_0 + item9.Item2, struct2.int_1 + item9.Item3, struct2.enum6))
							{
								list_1_10.Add(smethod_2621(tuple5.Item1, ref struct3));
								list_1_10.Add(smethod_2621(tuple5.Item2, ref struct3));
								list_1_10.Add(smethod_2621(tuple5.Item3, ref struct3));
								list_1_10.Add(smethod_2621(tuple5.Item4, ref struct3));
							}
						}
					}
					(int, int, (int, int, int), (int, int, int))[] array3 = array_1;
					for (int num25 = 0; num25 < array3.Length; num25++)
					{
						(int, int, (int, int, int), (int, int, int)) tuple6 = array3[num25];
						if (smethod_2586(struct2.@int, struct2.int_0, struct2.int_1, struct2.enum6, tuple6.Item3, tuple6.Item4))
						{
							list_1_9.Add((smethod_2621(tuple6.Item1, ref struct3), smethod_2621(tuple6.Item2, ref struct3)));
						}
					}
				}
				else if (item8 >= -1.5)
				{
					Class565.array[0] = (X: num16, Y: num18, Z: num20);
					Class565.array[1] = (X: num17, Y: num18, Z: num20);
					Class565.array[2] = (X: num17, Y: num18, Z: num21);
					Class565.array[3] = (X: num16, Y: num18, Z: num21);
					Class565.array[4] = (X: num16, Y: num19, Z: num20);
					Class565.array[5] = (X: num17, Y: num19, Z: num20);
					Class565.array[6] = (X: num17, Y: num19, Z: num21);
					Class565.array[7] = (X: num16, Y: num19, Z: num21);
					int num29 = 0;
					for (int num30 = 0; num30 < 8; num30++)
					{
						(double X, double Y, double Z) tuple7 = Class565.array[num30];
						double num31 = tuple7.X - num;
						double num32 = tuple7.Y - num2;
						double num33 = tuple7.Z - double_;
						var (item10, item11, num34) = Class940.smethod_4492(num31, num32, num33, num3, num4);
						array_0[num30] = (Vx: item10, Vy: item11, Vz: num34);
						if (num34 >= 0.05)
						{
							num29++;
						}
					}
					if (smethod_2568() && num29 == 8)
					{
						bool flag4 = true;
						for (int num35 = 0; num35 < 8; num35++)
						{
							double num36 = 1.0 / array_0[num35].Vz;
							float num37 = (float)(double_4 - array_0[num35].Vx * num36 * double_3);
							float num38 = (float)(double_5 - array_0[num35].Vy * num36 * double_2);
							if (!float.IsFinite(num37) || !float.IsFinite(num38))
							{
								flag4 = false;
								break;
							}
							array_3[num35] = new Vector2(num37, num38);
						}
						if (flag4)
						{
							(int, int, int, int, (int, int, int))[] array2 = array_2;
							for (int num25 = 0; num25 < array2.Length; num25++)
							{
								(int, int, int, int, (int, int, int)) tuple9 = array2[num25];
								(int, int, int) item12 = tuple9.Item5;
								if (((item12.Item1 < 0) ? (num < num16) : ((item12.Item1 > 0) ? (num > num17) : ((item12.Item2 < 0) ? (num2 < num18) : ((item12.Item2 > 0) ? (num2 > num19) : ((item12.Item3 < 0) ? (double_ < num20) : (double_ > num21)))))) && !smethod_2585(struct2.@int + item12.Item1, struct2.int_0 + item12.Item2, struct2.int_1 + item12.Item3, struct2.enum6))
								{
									list_1_4.Add(array_3[tuple9.Item1]);
									list_1_4.Add(array_3[tuple9.Item2]);
									list_1_4.Add(array_3[tuple9.Item3]);
									list_1_4.Add(array_3[tuple9.Item4]);
								}
							}
						}
					}
					(int, int, (int, int, int), (int, int, int))[] array3 = array_1;
					for (int num25 = 0; num25 < array3.Length; num25++)
					{
						(int, int, (int, int, int), (int, int, int)) tuple10 = array3[num25];
						if (smethod_2586(struct2.@int, struct2.int_0, struct2.int_1, struct2.enum6, tuple10.Item3, tuple10.Item4) && Class530.smethod_2374(array_0[tuple10.Item1], array_0[tuple10.Item2], double_4, double_5, double_3, double_2, double_6, double_7, out var item13, out var item14))
						{
							list_1_7.Add((item13, item14));
						}
					}
				}
				int num39 = list_1_7.Count - count + (list_1_9.Count - count3);
				Point point = default(Point);
				bool flag5 = false;
				if (item8 >= 0.05)
				{
					double num40 = 1.0 / item8;
					double num41 = double_4 - item6 * num40 * double_3;
					double num42 = double_5 - item7 * num40 * double_2;
					if (double.IsFinite(num41) && double.IsFinite(num42) && num41 >= 0.0 && num41 <= double_6 && num42 >= 0.0 && num42 <= double_7)
					{
						point = new Point(num41, num42);
						flag5 = true;
					}
				}
				if (num39 == 0 && !struct2.@bool && !flag5)
				{
					list_1_4.RemoveRange(count2, list_1_4.Count - count2);
					list_1_10.RemoveRange(count4, list_1_10.Count - count4);
					continue;
				}
				bool flag6 = false;
				Point point_ = default(Point);
				(int, int, int) tuple11 = (struct2.@int, struct2.int_0, struct2.int_1);
				int num43;
				if (dictionary_2_3.TryGetValue(tuple11, out (int, int, int) value3))
				{
					(int, int, int) tuple12 = value3;
					(int, int, int) tuple13 = tuple11;
					num43 = ((tuple12.Item1 == tuple13.Item1 && tuple12.Item2 == tuple13.Item2 && tuple12.Item3 == tuple13.Item3) ? 1 : 0);
				}
				else
				{
					num43 = 1;
				}
				bool flag7 = (byte)num43 != 0;
				if (struct2.@bool && flag7)
				{
					if (flag5)
					{
						point_ = point;
						flag6 = true;
					}
					else
					{
						double num44;
						double num45;
						if (item8 >= 0.05)
						{
							num44 = (0.0 - item6) / item8;
							num45 = (0.0 - item7) / item8;
						}
						else
						{
							num44 = 0.0 - item6;
							num45 = 0.0 - item7;
							if (Math.Abs(num44) < 1E-06 && Math.Abs(num45) < 1E-06)
							{
								num45 = 1.0;
							}
						}
						double num46 = Math.Sqrt(num44 * num44 + num45 * num45);
						if (num46 > 1E-09 && double.IsFinite(num46))
						{
							double num47 = (double_6 + double_7) * 4.0 / num46;
							point_ = new Point(double_4 + num44 * num47, double_5 + num45 * num47);
							flag6 = true;
						}
					}
				}
				double num48 = (smethod_2579(struct2.enum6) ? Class564.smethod_2522() : smethod_2544());
				int num49 = (smethod_2579(struct2.enum6) ? 80 : 60);
				int value4;
				int num50 = ((!dictionary_2_4.TryGetValue(tuple11, out value4)) ? 1 : value4);
				bool flag8 = flag7 && struct2.bool_0 && flag5 && struct2.double_0 <= num48 && num14 < num49;
				if (flag8)
				{
					num14++;
				}
				string value5 = StringDecryptor.Decode_0();
				if (flag8)
				{
					(Enum6, int, int) key2 = (struct2.enum6, (int)struct2.double_0, num50);
					if (!dictionary_2_2.TryGetValue(key2, out value5))
					{
						if (dictionary_2_2.Count > 2048)
						{
							dictionary_2_2.Clear();
						}
						(Pen, Brush, Brush, string) value7;
						string value6 = (dictionary_2_6.TryGetValue(struct2.enum6, out value7) ? value7.Item4 : struct2.enum6.ToString());
						string text;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
						if (num50 <= 1)
						{
							text = StringDecryptor.Decode_0();
						}
						else
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1388());
							defaultInterpolatedStringHandler.AppendFormatted(num50);
							text = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						string value8 = default!;
						Dictionary<(Enum6, int, int), string> dictionary = dictionary_2_2;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
						defaultInterpolatedStringHandler.AppendFormatted(value6);
						defaultInterpolatedStringHandler.AppendFormatted(value8);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_368());
						defaultInterpolatedStringHandler.AppendFormatted((int)struct2.double_0);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1389());
						value5 = (dictionary[key2] = defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				list_1_8.Add(new Struct220
				{
					@int = count,
					int_0 = num39,
					point = point,
					@bool = flag5,
					@double = struct2.double_0,
					enum6 = struct2.enum6,
					@string = value5,
					bool_0 = flag6,
					point_0 = point_,
					bool_1 = flag8,
					int_1 = struct2.int_2,
					int_2 = count2,
					int_3 = (list_1_4.Count - count2) / 4,
					int_4 = count3,
					int_5 = list_1_9.Count - count3,
					int_6 = count4,
					int_7 = (list_1_10.Count - count4) / 4
				});
			}
		}
	}

	internal static List<Vector2> smethod_2615(Dictionary<System.Windows.Media.Color, List<Vector2>> P_0, System.Windows.Media.Color P_1)
	{
		if (!P_0.TryGetValue(P_1, out List<Vector2> value))
		{
			value = (P_0[P_1] = new List<Vector2>(1024));
		}
		return value;
	}

	internal static Color4 smethod_2616(System.Windows.Media.Color P_0, float P_1)
	{
		return new Color4((float)(int)P_0.R / 255f, (float)(int)P_0.G / 255f, (float)(int)P_0.B / 255f, P_1);
	}

	public static void smethod_2617(DirectRenderContext P_0)
	{
		if (!bool_0 || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		lock (list_1_8)
		{
			if (list_1_8.Count == 0)
			{
				return;
			}
			double num = 0.0;
			double num2 = 0.0;
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue)
			{
				(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
				num = (double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0);
				num2 = (double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0);
			}
			if (bool_17)
			{
				smethod_2618(P_0);
			}
			else
			{
				smethod_2619(P_0);
			}
			foreach (Struct220 item3 in list_1_8)
			{
				if (!dictionary_2_6.TryGetValue(item3.enum6, out (Pen, Brush, Brush, string) value))
				{
					continue;
				}
				Color4 color = smethod_2616((value.Item1.Brush as SolidColorBrush)?.Color ?? System.Windows.Media.Colors.White, 1f);
				if (item3.bool_1 && item3.@bool && !string.IsNullOrEmpty(item3.@string))
				{
					(float Width, float Height) tuple3 = P_0.MeasureText(item3.@string, 11f);
					float item = tuple3.Width;
					float item2 = tuple3.Height;
					Point point = item3.point;
					float num3 = (float)point.X - item * 0.5f;
					point = item3.point;
					float num4 = (float)point.Y - item2 * 0.5f - 14f;
					P_0.FillRoundedRectangle(num3 - 3f, num4 - 2f, item + 6f, item2 + 4f, 3f, 3f, new Color4(0f, 0f, 0f, 0.65f));
					P_0.DrawText(item3.@string, num3, num4, color, 11f);
				}
				if (item3.bool_0 && num > 10.0 && num2 > 10.0)
				{
					Point point2 = item3.int_1 switch
					{
						1 => new Point(num * 0.5, num2 * 0.5), 
						2 => new Point(num * 0.5, 0.0), 
						_ => new Point(num * 0.5, num2), 
					};
					double x = point2.X;
					double y = point2.Y;
					Point point = item3.point_0;
					double x2 = point.X;
					point = item3.point_0;
					if (Class530.smethod_2373(x, y, x2, point.Y, num, num2, out var point3, out var point4))
					{
						P_0.DrawLine((float)point3.X, (float)point3.Y, (float)point4.X, (float)point4.Y, color, 1.5f);
					}
				}
			}
		}
	}

	internal static void smethod_2618(DirectRenderContext P_0)
	{
		batch.Clear();
		batch.Cam = camera;
		foreach (Struct220 item in list_1_8)
		{
			if (!dictionary_2_6.TryGetValue(item.enum6, out (Pen, Brush, Brush, string) value))
			{
				continue;
			}
			System.Windows.Media.Color color = (value.Item1.Brush as SolidColorBrush)?.Color ?? System.Windows.Media.Colors.White;
			Vector4 vector = new Vector4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, 1f);
			if (smethod_2568())
			{
				Vector4 vector2 = vector;
				vector2.W = 0.22f;
				Vector4 color2 = vector2;
				for (int i = 0; i < item.int_7; i++)
				{
					int num = item.int_6 + i * 4;
					batch.AddQuad(list_1_10[num], list_1_10[num + 1], list_1_10[num + 2], list_1_10[num + 3], color2);
				}
			}
			for (int j = 0; j < item.int_5; j++)
			{
				var (a, b) = list_1_9[item.int_4 + j];
				batch.Lines.Add(new OverlayGpu.Line(a, b, vector, 1.5f));
			}
		}
		OverlayGpu.TryDraw(P_0, batch);
	}

	internal static void smethod_2619(DirectRenderContext P_0)
	{
		foreach (List<Vector2> value3 in dictionary_2_1.Values)
		{
			value3.Clear();
		}
		foreach (List<Vector2> value4 in dictionary_2_0.Values)
		{
			value4.Clear();
		}
		foreach (Struct220 item in list_1_8)
		{
			if (!dictionary_2_6.TryGetValue(item.enum6, out (Pen, Brush, Brush, string) value))
			{
				continue;
			}
			System.Windows.Media.Color color = (value.Item1.Brush as SolidColorBrush)?.Color ?? System.Windows.Media.Colors.White;
			if (smethod_2568() && item.int_3 > 0)
			{
				List<Vector2> list = smethod_2615(dictionary_2_1, color);
				for (int i = 0; i < item.int_3 * 4; i++)
				{
					list.Add(list_1_4[item.int_2 + i]);
				}
			}
			if (item.int_0 > 0)
			{
				List<Vector2> list2 = smethod_2615(dictionary_2_0, color);
				for (int j = 0; j < item.int_0; j++)
				{
					(Point, Point) tuple = list_1_7[item.@int + j];
					list2.Add(new Vector2((float)tuple.Item1.X, (float)tuple.Item1.Y));
					list2.Add(new Vector2((float)tuple.Item2.X, (float)tuple.Item2.Y));
				}
			}
		}
		System.Windows.Media.Color key;
		List<Vector2> value2;
		foreach (KeyValuePair<System.Windows.Media.Color, List<Vector2>> item2 in dictionary_2_1)
		{
			item2.Deconstruct(out key, out value2);
			System.Windows.Media.Color color2 = key;
			List<Vector2> list3 = value2;
			if (list3.Count > 0)
			{
				P_0.FillQuads(list3, smethod_2616(color2, 0.22f));
			}
		}
		foreach (KeyValuePair<System.Windows.Media.Color, List<Vector2>> item3 in dictionary_2_0)
		{
			item3.Deconstruct(out key, out value2);
			System.Windows.Media.Color color3 = key;
			List<Vector2> list4 = value2;
			if (list4.Count > 0)
			{
				P_0.DrawSegments(list4, smethod_2616(color3, 1f), 1.5f);
			}
		}
	}

	internal static void smethod_2620()
	{
		Class570 @class = Class570.smethod_2622();
		smethod_2545(@class.property_276);
		smethod_2578(@class.property_274.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
		smethod_2573(@class.property_280);
		smethod_2575(@class.property_277);
		smethod_2571(@class.property_279);
		smethod_2569(@class.property_278);
		smethod_2577(@class.property_275);
		smethod_2605(NotificationState.smethod_4609(StringDecryptor.Decode_102()), @class.property_276);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2621(int P_0, ref Struct221 P_1)
	{
		return new Vector3((P_0 == 1 || P_0 == 2 || P_0 == 5 || P_0 == 6) ? P_1.vector3.X : P_1.vector3_0.X, (P_0 >= 4) ? P_1.vector3.Y : P_1.vector3_0.Y, (P_0 == 2 || P_0 == 3 || P_0 == 6 || P_0 == 7) ? P_1.vector3.Z : P_1.vector3_0.Z);
	}
}
