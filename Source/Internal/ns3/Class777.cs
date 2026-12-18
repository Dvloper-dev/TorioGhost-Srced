using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns4;

namespace ns3;

internal static class Class777
{
	internal sealed class Class778
	{
		public int[] array = new int[256];

		public string?[] array_0 = new string[256];

		public ulong[] array_1 = new ulong[256];

		public long @long;

		public int @int;

		public bool @bool;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class779
	{
		public static readonly Class779 class779 = new Class779();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static Comparison<(double, double, bool, nint, ClientCore.Struct43?, string)> comparison_1;

		public static Comparison<(int Cx, int Cz, long Prio)> comparison_1_0;

		internal bool method_1998()
		{
			return @bool;
		}

		internal System.Windows.Size method_1999()
		{
			double num = 140.0 * double_10 * HudLayout.GetScale(StringDecryptor.Decode_318());
			return new System.Windows.Size(num, num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_2000()
		{
			return (Anchor: HudAnchor.TopRight, X: 12.0 * double_10, Y: 164.0 * double_10);
		}

		internal int method_2001((double, double, bool, nint, ClientCore.Struct43?, string) a, (double, double, bool, nint, ClientCore.Struct43?, string) b)
		{
			return a.Item3.CompareTo(b.Item3);
		}

		internal int method_2002((int Cx, int Cz, long Prio) a, (int Cx, int Cz, long Prio) b)
		{
			return a.Prio.CompareTo(b.Prio);
		}
	}

	[CompilerGenerated]
	internal sealed class Class780
	{
		public int @int;

		internal void method_2003()
		{
			smethod_3691(@int);
		}
	}

	internal static bool @bool;

	internal const double @double = 140.0;

	internal const double double_0 = 12.0;

	internal const double double_1 = 3.0;

	internal const long @long = 250L;

	internal const long long_0 = 1000L;

	internal const int @int = 2;

	internal const int int_0 = 8;

	internal const int int_1 = 20;

	internal const int int_2 = 320;

	internal static volatile float @float = 48f;

	internal static bool bool_0 = true;

	internal static volatile bool bool_1;

	internal const double double_2 = 9.0;

	internal const float float_0 = 6.5f;

	internal const float float_1 = 4.5f;

	internal const float float_2 = 0.3f;

	internal static volatile bool bool_2;

	internal static volatile bool bool_3;

	internal static volatile float float_3 = 48f;

	internal static volatile bool bool_4;

	internal static volatile bool bool_5 = true;

	internal static volatile float float_4 = 0.09f;

	public const string @string = "minimap";

	internal static readonly Dictionary<(int Cx, int Cz), Class778> dictionary_2 = new Dictionary<(int, int), Class778>();

	internal static bool bool_6;

	internal static volatile bool bool_7;

	internal static Thread? thread;

	internal static volatile bool bool_8;

	internal static volatile int int_3;

	internal static readonly object @object = new object();

	internal static byte[]? array;

	internal static long long_1;

	internal static byte[]? array_0;

	internal static int int_4;

	internal static int int_5;

	internal static int int_6;

	internal static double double_3;

	internal static double double_4;

	internal static double double_5;

	internal static double double_6 = 140.0;

	internal static double double_7 = 1.0;

	internal static double double_8;

	internal static double double_9;

	internal static bool bool_9;

	internal static readonly List<(double Dx, double Dz, bool Friend, nint Actor, ClientCore.Struct43? Face, string Name)> list_1 = new List<(double, double, bool, nint, ClientCore.Struct43?, string)>();

	internal static double double_10 = 1.0;

	internal static bool bool_10;

	internal static int[] array_1 = new int[256];

	internal static string?[] array_2 = new string[256];

	internal static ulong[] array_3 = new ulong[256];

	internal static readonly Dictionary<string, uint> dictionary_2_0 = new Dictionary<string, uint>();

	internal static readonly (string Word, uint Rgb)[] array_4 = new(string, uint)[16]
	{
		(StringDecryptor.Decode_1943(), 3846105u),
		(StringDecryptor.Decode_1944(), 9342598u),
		(StringDecryptor.Decode_210(), 15330540u),
		(StringDecryptor.Decode_1945(), 15758867u),
		(StringDecryptor.Decode_1946(), 12403891u),
		(StringDecryptor.Decode_1947(), 16303399u),
		(StringDecryptor.Decode_1948(), 7387417u),
		(StringDecryptor.Decode_1949(), 15568300u),
		(StringDecryptor.Decode_1950(), 4080711u),
		(StringDecryptor.Decode_1951(), 1411473u),
		(StringDecryptor.Decode_1952(), 7940780u),
		(StringDecryptor.Decode_1953(), 3488157u),
		(StringDecryptor.Decode_1954(), 7489320u),
		(StringDecryptor.Decode_1955(), 5532955u),
		(StringDecryptor.Decode_1941(), 10561314u),
		(StringDecryptor.Decode_1956(), 1316121u)
	};

	internal static readonly (string Word, uint Rgb)[] array_5 = new(string, uint)[66]
	{
		(StringDecryptor.Decode_975(), 4154076u),
		(StringDecryptor.Decode_976(), 14443540u),
		(StringDecryptor.Decode_683(), 9876730u),
		(StringDecryptor.Decode_649(), 15790330u),
		(StringDecryptor.Decode_594(), 3965480u),
		(StringDecryptor.Decode_1957(), 7252540u),
		(StringDecryptor.Decode_1555(), 9730632u),
		(StringDecryptor.Decode_1556(), 9730632u),
		(StringDecryptor.Decode_651(), 7233390u),
		(StringDecryptor.Decode_652(), 8017456u),
		(StringDecryptor.Decode_662(), 5929518u),
		(StringDecryptor.Decode_1177(), 5936690u),
		(StringDecryptor.Decode_954(), 5936690u),
		(StringDecryptor.Decode_953(), 5936690u),
		(StringDecryptor.Decode_955(), 5936690u),
		(StringDecryptor.Decode_645(), 7252540u),
		(StringDecryptor.Decode_1557(), 8036412u),
		(StringDecryptor.Decode_622(), 4885034u),
		(StringDecryptor.Decode_1568(), 3111464u),
		(StringDecryptor.Decode_1937(), 12477480u),
		(StringDecryptor.Decode_646(), 14470550u),
		(StringDecryptor.Decode_647(), 9209730u),
		(StringDecryptor.Decode_648(), 10528180u),
		(StringDecryptor.Decode_655(), 3947068u),
		(StringDecryptor.Decode_644(), 8544316u),
		(StringDecryptor.Decode_653(), 6965802u),
		(StringDecryptor.Decode_672(), 10508870u),
		(StringDecryptor.Decode_1958(), 10508870u),
		(StringDecryptor.Decode_667(), 5263445u),
		(StringDecryptor.Decode_668(), 1643560u),
		(StringDecryptor.Decode_1193(), 3947580u),
		(StringDecryptor.Decode_669(), 7874600u),
		(StringDecryptor.Decode_1959(), 5324847u),
		(StringDecryptor.Decode_711(), 8006202u),
		(StringDecryptor.Decode_678(), 4868688u),
		(StringDecryptor.Decode_673(), 14474400u),
		(StringDecryptor.Decode_687(), 15460065u),
		(StringDecryptor.Decode_1547(), 13163750u),
		(StringDecryptor.Decode_596(), 7230514u),
		(StringDecryptor.Decode_597(), 7230514u),
		(StringDecryptor.Decode_598(), 10256206u),
		(StringDecryptor.Decode_599(), 7223888u),
		(StringDecryptor.Decode_666(), 8026746u),
		(StringDecryptor.Decode_588(), 8224125u),
		(StringDecryptor.Decode_674(), 8947848u),
		(StringDecryptor.Decode_675(), 12434877u),
		(StringDecryptor.Decode_676(), 9791317u),
		(StringDecryptor.Decode_690(), 7105894u),
		(StringDecryptor.Decode_689(), 14672092u),
		(StringDecryptor.Decode_665(), 8224125u),
		(StringDecryptor.Decode_670(), 9853510u),
		(StringDecryptor.Decode_686(), 6072472u),
		(StringDecryptor.Decode_684(), 12610127u),
		(StringDecryptor.Decode_587(), 14211288u),
		(StringDecryptor.Decode_970(), 16110909u),
		(StringDecryptor.Decode_586(), 6478806u),
		(StringDecryptor.Decode_757(), 1622619u),
		(StringDecryptor.Decode_971(), 2772136u),
		(StringDecryptor.Decode_605(), 14189340u),
		(StringDecryptor.Decode_606(), 9086506u),
		(StringDecryptor.Decode_658(), 11901470u),
		(StringDecryptor.Decode_1960(), 4880932u),
		(StringDecryptor.Decode_1526(), 7848030u),
		(StringDecryptor.Decode_847(), 15245610u),
		(StringDecryptor.Decode_1581(), 13130378u),
		(StringDecryptor.Decode_845(), 3832362u)
	};

	internal static int int_7 = -1;

	internal static int int_8 = -1;

	internal static readonly (string Word, uint Rgb)[] array_6 = new(string, uint)[9]
	{
		(StringDecryptor.Decode_1603(), 10516031u),
		(StringDecryptor.Decode_975(), 4159204u),
		(StringDecryptor.Decode_594(), 7842607u),
		(StringDecryptor.Decode_622(), 7842607u),
		(StringDecryptor.Decode_1568(), 2129968u),
		(StringDecryptor.Decode_645(), 9551193u),
		(StringDecryptor.Decode_955(), 9551193u),
		(StringDecryptor.Decode_1574(), 9551193u),
		(StringDecryptor.Decode_1573(), 9551193u)
	};

	internal static readonly Dictionary<ulong, uint> dictionary_2_1 = new Dictionary<ulong, uint>();

	internal static ID2D1Bitmap? iD2D1Bitmap;

	internal static long long_2 = -1L;

	internal static ID2D1DeviceContext? iD2D1DeviceContext;

	internal static int int_9;

	internal static readonly System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(80, 220, 120);

	internal static readonly System.Windows.Media.Color color_0 = System.Windows.Media.Color.FromArgb(170, 12, 12, 16);

	internal const long long_3 = 4000L;

	internal static readonly Dictionary<nint, (ClientCore.Struct43 Face, long Ms)> dictionary_2_2 = new Dictionary<nint, (ClientCore.Struct43, long)>();

	internal static readonly Dictionary<nint, (ID2D1Bitmap Bmp, byte[] Src)> dictionary_2_3 = new Dictionary<nint, (ID2D1Bitmap, byte[])>();

	internal static ID2D1DeviceContext? iD2D1DeviceContext_0;

	[SpecialName]
	public static bool smethod_3683()
	{
		return @bool;
	}

	public static bool smethod_3684(bool P_0)
	{
		if (P_0)
		{
			if (!@bool)
			{
				@bool = true;
				if (!bool_3)
				{
					smethod_3689();
				}
				HashHelper.smethod_2389(StringDecryptor.Decode_1306(), true);
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1306(), true);
		}
		else
		{
			if (@bool)
			{
				@bool = false;
				HashHelper.smethod_2389(StringDecryptor.Decode_1306(), false);
				smethod_3690();
				lock (@object)
				{
					array = null;
					array_0 = null;
					bool_9 = false;
					list_1.Clear();
				}
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1306(), false);
		}
		return true;
	}

	public static bool smethod_3685(bool P_0, double P_1, bool P_2, bool P_3, bool P_4, bool P_5, double P_6, bool P_7)
	{
		smethod_3686();
		@float = (float)Math.Clamp(P_1, 16.0, 96.0);
		float_3 = (float)Math.Clamp(P_6, 8.0, 200.0);
		bool_0 = P_2;
		bool_1 = P_3;
		bool_4 = P_7;
		bool_5 = Class781.smethod_3707().property_376;
		if (bool_2 != P_4)
		{
			bool_2 = P_4;
			bool_7 = true;
		}
		if (bool_3 != P_5)
		{
			bool_3 = P_5;
			if (@bool)
			{
				if (P_5)
				{
					smethod_3690();
					lock (@object)
					{
						array = null;
						array_0 = null;
					}
				}
				else
				{
					smethod_3689();
				}
			}
		}
		return smethod_3684(P_0);
	}

	public static void smethod_3686()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_318(),
			Name = StringDecryptor.Decode_1306(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				double num = 140.0 * double_10 * HudLayout.GetScale(StringDecryptor.Decode_318());
				return new System.Windows.Size(num, num);
			},
			GetDefault = () => (Anchor: HudAnchor.TopRight, X: 12.0 * double_10, Y: 164.0 * double_10)
		});
	}

	internal static void smethod_3687()
	{
		Class781 @class = Class781.smethod_3707();
		float_4 = (float)Math.Clamp(@class.property_378 / 100.0, 0.0, 1.0);
		smethod_3685(NotificationState.smethod_4609(StringDecryptor.Decode_318()), @class.property_371, @class.property_373, @class.property_374, @class.property_377, string.Equals(@class.property_370, StringDecryptor.Decode_317(), StringComparison.OrdinalIgnoreCase), @class.property_372, @class.property_375);
	}

	internal static void smethod_3688()
	{
		lock (@object)
		{
			bool_9 = false;
			list_1.Clear();
		}
	}

	internal static void smethod_3689()
	{
		if (thread == null)
		{
			bool_8 = true;
			bool_7 = true;
			bool_10 = false;
			int @int = ++int_3;
			thread = new Thread((ThreadStart)delegate
			{
				smethod_3691(@int);
			})
			{
				IsBackground = true,
				Name = StringDecryptor.Decode_1936(),
				Priority = ThreadPriority.BelowNormal
			};
			thread.Start();
		}
	}

	internal static void smethod_3690()
	{
		bool_8 = false;
		thread?.Join(500);
		thread = null;
	}

	internal static void smethod_3691(int P_0)
	{
		while (bool_8 && P_0 == int_3)
		{
			try
			{
				smethod_3692();
			}
			catch (Exception)
			{
			}
			Thread.Sleep(20);
		}
		if (P_0 == int_3)
		{
			dictionary_2.Clear();
		}
	}

	internal static void smethod_3692()
	{
		if (bool_7)
		{
			dictionary_2.Clear();
			bool_7 = false;
			bool_6 = true;
		}
		if (!WindowManager.sproperty_12.method_2244())
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		if (!bool_10)
		{
			ClientCore.smethod_453();
			bool_10 = true;
		}
		long tickCount = Environment.TickCount64;
		double d = tuple.Value.Item1;
		double d2 = tuple.Value.Item3;
		double d3 = (double)tuple.Value.Item2 - 1.62;
		int num = (bool_2 ? ((int)Math.Floor(d3) + 1) : 320);
		int num2 = (int)Math.Floor(d) >> 4;
		int num3 = (int)Math.Floor(d2) >> 4;
		int num4 = (int)Math.Ceiling((double)@float * 1.42 / 16.0);
		smethod_3694(num2, num3, num4, num, tickCount);
		int num5 = (2 * num4 + 1) * 16;
		int num6 = (num2 - num4) * 16;
		int num7 = (num3 - num4) * 16;
		if (smethod_3698())
		{
			bool_6 = true;
		}
		bool flag;
		lock (@object)
		{
			flag = bool_6 || Class777.array == null || int_4 != num5 || int_5 != num6 || int_6 != num7;
		}
		if (!flag)
		{
			return;
		}
		byte[] array = smethod_3696(num2, num3, num4, num5);
		bool_6 = false;
		lock (@object)
		{
			array_0 = Class777.array;
			Class777.array = array;
			int_4 = num5;
			int_5 = num6;
			int_6 = num7;
			long_1++;
		}
	}

	public static void smethod_3693()
	{
		if (!@bool)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
		(float, float)? tuple3 = ClientCore.smethod_691();
		if (!tuple.HasValue || !tuple2.HasValue || !tuple3.HasValue)
		{
			smethod_3688();
			return;
		}
		(uint, uint) tuple4 = WindowManager.sproperty_12.method_2252();
		double num = (double)tuple.Value.Item3 / ((double)tuple4.Item1 / 96.0);
		double num2 = (double)tuple.Value.Item4 / ((double)tuple4.Item2 / 96.0);
		double_10 = HudLayout.ResScale(num2);
		double num3 = double_10 * HudLayout.GetScale(StringDecryptor.Decode_318());
		double num4 = 140.0 * num3;
		if (num <= num4 + 24.0 || num2 <= num4 + 24.0)
		{
			smethod_3688();
			return;
		}
		Point point = HudLayout.TopLeft(StringDecryptor.Decode_318(), num, num2, new System.Windows.Size(num4, num4));
		double num5 = tuple2.Value.Item1;
		double num6 = tuple2.Value.Item3;
		float item = Class940.smethod_4495(tuple3.Value.Item1, tuple3.Value.Item2).Yaw;
		List<(double, double, bool, nint, ClientCore.Struct43?, string)> list = new List<(double, double, bool, nint, ClientCore.Struct43?, string)>();
		bool flag = bool_3;
		if (bool_0 || flag)
		{
			double num7 = (double)@float * 1.42;
			bool flag2 = bool_1;
			bool flag3 = bool_4;
			bool flag4 = bool_5;
			foreach (var item2 in ClientCore.smethod_838(tuple2.Value.Item4).Entities)
			{
				if (item2.Ptr == 0)
				{
					continue;
				}
				double num8 = (double)item2.X - num5;
				double num9 = (double)item2.Z - num6;
				if (!(num8 * num8 + num9 * num9 < 0.01))
				{
					bool flag5 = Class841.smethod_3928().method_2069(item2.Name);
					if (flag || (flag5 && flag4) || !(num8 * num8 + num9 * num9 > num7 * num7))
					{
						list.Add((num8, num9, flag5, item2.Ptr, flag2 ? smethod_3704(item2.Ptr) : ((ClientCore.Struct43?)null), (flag3 || (flag5 && flag4)) ? Class793.smethod_3748(item2.Name ?? StringDecryptor.Decode_0()) : StringDecryptor.Decode_0()));
					}
				}
			}
			if (flag4)
			{
				list.Sort(((double, double, bool, nint, ClientCore.Struct43?, string) a, (double, double, bool, nint, ClientCore.Struct43?, string) b) => a.Item3.CompareTo(b.Item3));
			}
		}
		lock (@object)
		{
			double_3 = num5;
			double_4 = num6;
			double_5 = item;
			double_6 = num4;
			double_7 = num3;
			double_8 = point.X;
			double_9 = point.Y;
			list_1.Clear();
			list_1.AddRange(list);
			bool_9 = true;
		}
	}

	internal static void smethod_3694(int P_0, int P_1, int P_2, int P_3, long P_4)
	{
		List<(int, int)> list = null;
		foreach (var key2 in dictionary_2.Keys)
		{
			if (Math.Abs(key2.Cx - P_0) > P_2 + 2 || Math.Abs(key2.Cz - P_1) > P_2 + 2)
			{
				(list ?? (list = new List<(int, int)>())).Add(key2);
			}
		}
		if (list != null)
		{
			foreach (var item3 in list)
			{
				dictionary_2.Remove(item3);
			}
		}
		List<(int, int, long)> list2 = new List<(int, int, long)>();
		for (int i = -P_2; i <= P_2; i++)
		{
			for (int j = -P_2; j <= P_2; j++)
			{
				(int, int) key = (P_0 + j, P_1 + i);
				long num = j * j + i * i;
				if (!dictionary_2.TryGetValue(key, out Class778 value))
				{
					list2.Add((key.Item1, key.Item2, num));
				}
				else if (value.@int != P_3 || P_4 - value.@long >= ((Math.Max(Math.Abs(j), Math.Abs(i)) <= 2) ? 250 : 1000))
				{
					list2.Add((key.Item1, key.Item2, 1000000 + num));
				}
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		list2.Sort(((int Cx, int Cz, long Prio) a, (int Cx, int Cz, long Prio) b) => a.Prio.CompareTo(b.Prio));
		for (int num2 = 0; num2 < list2.Count && num2 < 8; num2++)
		{
			(int, int, long) tuple = list2[num2];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			Class778 value2;
			bool num3 = !dictionary_2.TryGetValue((item, item2), out value2);
			Class778 @class = value2 ?? (dictionary_2[(item, item2)] = new Class778());
			bool flag = ClientCore.smethod_437(item, item2, P_3, array_1, array_2, item == P_0 && item2 == P_1, array_3);
			bool num4 = num3 || flag != @class.@bool || @class.@int != P_3 || !array_1.AsSpan().SequenceEqual(@class.array) || !smethod_3695(array_2, @class.array_0) || !array_3.AsSpan().SequenceEqual(@class.array_1);
			@class.@long = P_4;
			@class.@int = P_3;
			if (num4)
			{
				Class778 class3 = default!;
				int[] array = array_1;
				int[] obj = @class.array;
				class3.array = array;
				array_1 = obj;
				class3 = default!;
				string[] array2 = array_2;
				string?[] obj2 = @class.array_0;
				class3.array_0 = array2;
				array_2 = obj2;
				class3 = default!;
				ulong[] array3 = array_3;
				ulong[] obj3 = @class.array_1;
				class3.array_1 = array3;
				array_3 = obj3;
				@class.@bool = default!;
				bool_6 = true;
			}
		}
	}

	internal static bool smethod_3695(string?[] a, string?[] b)
	{
		for (int i = 0; i < a.Length; i++)
		{
			if ((object)a[i] != b[i] && !string.Equals(a[i], b[i], StringComparison.Ordinal))
			{
				return false;
			}
		}
		return true;
	}

	internal static byte[] smethod_3696(int P_0, int P_1, int P_2, int P_3)
	{
		byte[] array;
		lock (@object)
		{
			array = array_0;
			array_0 = null;
		}
		if (array == null || array.Length != P_3 * P_3 * 4)
		{
			array = new byte[P_3 * P_3 * 4];
		}
		else
		{
			Array.Clear(array);
		}
		int num = 2 * P_2 + 1;
		Class778[] array2 = new Class778[num * num];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				if (dictionary_2.TryGetValue((P_0 - P_2 + j, P_1 - P_2 + i), out Class778 value) && value.@bool)
				{
					array2[i * num + j] = value;
				}
			}
		}
		for (int k = 0; k < P_3; k++)
		{
			for (int l = 0; l < P_3; l++)
			{
				Class778 @class = array2[(k >> 4) * num + (l >> 4)];
				if (@class != null)
				{
					int num2 = (k & 0xF) * 16 + (l & 0xF);
					if (@class.array[num2] != int.MinValue)
					{
						uint num3 = smethod_3700(@class.array_0[num2], @class.array_1[num2]);
						int num4 = (k * P_3 + l) * 4;
						array[num4] = (byte)(num3 & 0xFF);
						array[num4 + 1] = (byte)((num3 >> 8) & 0xFF);
						array[num4 + 2] = (byte)((num3 >> 16) & 0xFF);
						array[num4 + 3] = byte.MaxValue;
					}
				}
			}
		}
		return array;
	}

	internal static uint? smethod_3697(string P_0)
	{
		if (P_0.StartsWith(StringDecryptor.Decode_1937(), StringComparison.Ordinal) || P_0.StartsWith(StringDecryptor.Decode_1938(), StringComparison.Ordinal) || P_0.Contains(StringDecryptor.Decode_1560(), StringComparison.Ordinal) || P_0.Contains(StringDecryptor.Decode_1557(), StringComparison.Ordinal))
		{
			return null;
		}
		int num = P_0.LastIndexOf('.');
		if (num >= 0 && P_0.Substring(0, num).Contains(StringDecryptor.Decode_646(), StringComparison.Ordinal))
		{
			return null;
		}
		string text;
		if (num < 0)
		{
			text = StringDecryptor.Decode_0();
		}
		else
		{
			int num2 = num + 1;
			text = P_0.Substring(num2, P_0.Length - num2).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0());
		}
		string text2 = default!;
		if (text2 == StringDecryptor.Decode_1939())
		{
			return 9342598u;
		}
		(string, uint)[] array = array_4;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			var (text3, value) = array[num2];
			if (P_0.StartsWith(text3 + StringDecryptor.Decode_74(), StringComparison.Ordinal))
			{
				return value;
			}
			if (text2.Length > 0 && text2 == text3.Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0()))
			{
				return value;
			}
		}
		if (P_0.StartsWith(StringDecryptor.Decode_1940(), StringComparison.Ordinal))
		{
			return 9342598u;
		}
		return null;
	}

	internal static bool smethod_3698()
	{
		int num = ClientCore.smethod_249();
		int num2 = ClientCore.smethod_339();
		if (num == int_7 && num2 == int_8)
		{
			return false;
		}
		int_7 = default!;
		int_8 = num2;
		dictionary_2_0.Clear();
		dictionary_2_1.Clear();
		return true;
	}

	internal static uint? smethod_3699(ulong P_0, string P_1, string P_2)
	{
		ClientCore.Struct30? @struct = ClientCore.smethod_340((nint)P_0, P_1);
		if (@struct.HasValue)
		{
			ClientCore.Struct30 valueOrDefault = @struct.GetValueOrDefault();
			int num = valueOrDefault.method_373();
			int num2 = valueOrDefault.method_375();
			Int32Rect int32Rect = valueOrDefault.method_371();
			if (int32Rect.Width <= 0 || int32Rect.Height <= 0 || int32Rect.X < 0 || int32Rect.Y < 0 || int32Rect.X + int32Rect.Width > num || int32Rect.Y + int32Rect.Height > num2)
			{
				return null;
			}
			byte[] array = ClientCore.smethod_330(num, num2);
			if (array == null || array.Length < (long)num * (long)num2 * 4)
			{
				return null;
			}
			int num3 = 0;
			for (int i = int32Rect.Y; i < int32Rect.Y + int32Rect.Height; i++)
			{
				for (int j = int32Rect.X; j < int32Rect.X + int32Rect.Width; j++)
				{
					if (array[(i * num + j) * 4 + 3] > 16)
					{
						num3++;
					}
				}
			}
			if (num3 < Math.Max(4, int32Rect.Width * int32Rect.Height / 64))
			{
				return null;
			}
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			int num7 = 0;
			for (int k = int32Rect.Y; k < int32Rect.Y + int32Rect.Height; k++)
			{
				for (int l = int32Rect.X; l < int32Rect.X + int32Rect.Width; l++)
				{
					int num8 = (k * num + l) * 4;
					int num9 = array[num8 + 3];
					if (num9 > 16)
					{
						num6 += (double)(int)array[num8] * 255.0 / (double)num9;
						num5 += (double)(int)array[num8 + 1] * 255.0 / (double)num9;
						num4 += (double)(int)array[num8 + 2] * 255.0 / (double)num9;
						num7++;
					}
				}
			}
			if (num7 == 0)
			{
				return null;
			}
			int num10 = (int)Math.Min(255.0, num4 / (double)num7);
			int num11 = (int)Math.Min(255.0, num5 / (double)num7);
			int num12 = (int)Math.Min(255.0, num6 / (double)num7);
			if (Math.Max(num10, Math.Max(num11, num12)) - Math.Min(num10, Math.Min(num11, num12)) < 24)
			{
				(string, uint)[] array2 = array_6;
				for (int m = 0; m < array2.Length; m++)
				{
					var (value, num13) = array2[m];
					if (P_2.Contains(value, StringComparison.Ordinal))
					{
						num10 = num10 * (int)((num13 >> 16) & 0xFF) / 255;
						num11 = num11 * (int)((num13 >> 8) & 0xFF) / 255;
						num12 = num12 * (int)(num13 & 0xFF) / 255;
						break;
					}
				}
			}
			return (uint)((num10 << 16) | (num11 << 8) | num12);
		}
		return null;
	}

	internal static uint smethod_3700(string? P_0, ulong P_1)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return 8224125u;
		}
		if (P_1 != 0L && dictionary_2_1.TryGetValue(P_1, out var value))
		{
			return value;
		}
		if (P_1 == 0L && dictionary_2_0.TryGetValue(P_0, out var value2))
		{
			return value2;
		}
		string text = P_0.ToLowerInvariant();
		int num = text.IndexOf(':');
		if (num >= 0)
		{
			string text2 = text;
			int num2 = num + 1;
			text = text2.Substring(num2, text2.Length - num2);
		}
		if (text.StartsWith(StringDecryptor.Decode_1543(), StringComparison.Ordinal))
		{
			string text2 = text;
			text = text2.Substring(5, text2.Length - 5);
		}
		uint? num3 = smethod_3699(P_1, P_0, text);
		if (num3.HasValue)
		{
			uint valueOrDefault = num3.GetValueOrDefault();
			if (P_1 != 0L)
			{
				if (dictionary_2_1.Count < 8192)
				{
					dictionary_2_1[P_1] = valueOrDefault;
				}
			}
			else if (dictionary_2_0.Count < 2048)
			{
				dictionary_2_0[P_0] = valueOrDefault;
			}
			return valueOrDefault;
		}
		if (P_1 != 0L && dictionary_2_0.TryGetValue(P_0, out var value3))
		{
			return value3;
		}
		uint num4 = 9211020u;
		bool flag = false;
		if (text.Contains(StringDecryptor.Decode_1560(), StringComparison.Ordinal))
		{
			num4 = (text.Contains(StringDecryptor.Decode_599(), StringComparison.Ordinal) ? 13354169u : (text.Contains(StringDecryptor.Decode_1941(), StringComparison.Ordinal) ? 12595243u : 9925201u));
			flag = true;
		}
		if (!flag && text.StartsWith(StringDecryptor.Decode_1942(), StringComparison.Ordinal))
		{
			num4 = 12477480u;
			flag = true;
		}
		if (!flag)
		{
			num3 = smethod_3697(text);
			if (num3.HasValue)
			{
				uint valueOrDefault2 = num3.GetValueOrDefault();
				num4 = valueOrDefault2;
				flag = true;
			}
		}
		if (!flag)
		{
			(string, uint)[] array = array_5;
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				var (value4, num5) = array[num2];
				if (text.Contains(value4, StringComparison.Ordinal))
				{
					num4 = num5;
					break;
				}
			}
		}
		if (dictionary_2_0.Count < 2048)
		{
			dictionary_2_0[P_0] = num4;
		}
		return num4;
	}

	internal static ID2D1Bitmap? smethod_3701(ID2D1DeviceContext P_0, byte[] P_1, int P_2, long P_3)
	{
		if ((object)P_0 != iD2D1DeviceContext)
		{
			iD2D1Bitmap?.Dispose();
			iD2D1Bitmap = null;
			long_2 = -1L;
			iD2D1DeviceContext = P_0;
		}
		if (iD2D1Bitmap != null && long_2 == P_3)
		{
			return iD2D1Bitmap;
		}
		GCHandle gCHandle = GCHandle.Alloc(P_1, GCHandleType.Pinned);
		try
		{
			if (iD2D1Bitmap != null && int_9 == P_2)
			{
				iD2D1Bitmap.CopyFromMemory(gCHandle.AddrOfPinnedObject(), (uint)(P_2 * 4));
				long_2 = P_3;
				return iD2D1Bitmap;
			}
			iD2D1Bitmap?.Dispose();
			iD2D1Bitmap = null;
			iD2D1Bitmap = P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(P_2, P_2), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(P_2 * 4));
			long_2 = P_3;
			int_9 = P_2;
		}
		catch
		{
			iD2D1Bitmap?.Dispose();
			iD2D1Bitmap = null;
		}
		finally
		{
			gCHandle.Free();
		}
		return iD2D1Bitmap;
	}

	internal static Color4 smethod_3702(System.Windows.Media.Color P_0)
	{
		return new Color4((float)(int)P_0.R / 255f, (float)(int)P_0.G / 255f, (float)(int)P_0.B / 255f, (float)(int)P_0.A / 255f);
	}

	public static void smethod_3703(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		System.Windows.Media.Color color = Class259.smethod_1407(Class781.smethod_3707().property_379);
		lock (@object)
		{
			if (!bool_9)
			{
				return;
			}
			float num = (float)double_6;
			float num2 = (float)double_7;
			float num3 = 3f * num2;
			float num4 = (float)double_8;
			float num5 = (float)double_9;
			float num6 = num4 + num * 0.5f;
			float num7 = num5 + num * 0.5f;
			float num8 = num * 0.5f;
			bool flag = bool_3;
			float num9 = num8 / (flag ? float_3 : @float);
			double num10 = double_5 * (Math.PI / 180.0);
			float num11 = (float)(0.0 - Math.Sin(num10));
			float num12 = (float)Math.Cos(num10);
			float num13 = (float)(0.0 - Math.Cos(num10));
			float num14 = (float)(0.0 - Math.Sin(num10));
			float num15 = num8 * float_4;
			P_0.FillRoundedRectangle(num4, num5, num, num, num15, num15, smethod_3702(color_0));
			ID2D1DeviceContext deviceContext = P_0.DeviceContext;
			if (flag)
			{
				Color4 color2 = new Color4(1f, 1f, 1f, 14f / 51f);
				P_0.DrawLine(num6, num5 + 4f * num2, num6, num5 + num - 4f * num2, color2, 1f * num2);
				P_0.DrawLine(num4 + 4f * num2, num7, num4 + num - 4f * num2, num7, color2, 1f * num2);
			}
			else if (array != null)
			{
				ID2D1Bitmap iD2D1Bitmap = smethod_3701(deviceContext, array, int_4, long_1);
				if ((object)iD2D1Bitmap != null)
				{
					float num16 = 2f * num2;
					Matrix3x2 transform = deviceContext.Transform;
					RawRectF rawRectF = new RawRectF(num4 + num16, num5 + num16, num4 + num - num16, num5 + num - num16);
					float num17 = Math.Max(0f, num15 - num16);
					ID2D1RoundedRectangleGeometry iD2D1RoundedRectangleGeometry = null;
					if (num17 <= 0.5f)
					{
						deviceContext.PushAxisAlignedClip(rawRectF, AntialiasMode.Aliased);
					}
					else
					{
						iD2D1RoundedRectangleGeometry = deviceContext.Factory.CreateRoundedRectangleGeometry(new RoundedRectangle(rawRectF, num17, num17));
						deviceContext.PushLayer(new LayerParameters
						{
							ContentBounds = rawRectF,
							GeometricMask = iD2D1RoundedRectangleGeometry,
							MaskAntialiasMode = AntialiasMode.PerPrimitive,
							MaskTransform = Matrix3x2.Identity,
							Opacity = 1f
						}, null);
					}
					try
					{
						Matrix3x2 matrix3x = new Matrix3x2(num9 * num13, (0f - num9) * num11, num9 * num14, (0f - num9) * num12, num6, num7);
						deviceContext.Transform = matrix3x * transform;
						float num18 = (float)((double)int_5 - double_3);
						float num19 = (float)((double)int_6 - double_4);
						deviceContext.DrawBitmap(iD2D1Bitmap, new RawRectF(num18, num19, num18 + (float)int_4, num19 + (float)int_4), 0.92f, BitmapInterpolationMode.NearestNeighbor, null);
					}
					finally
					{
						deviceContext.Transform = transform;
						if (iD2D1RoundedRectangleGeometry == null)
						{
							deviceContext.PopAxisAlignedClip();
						}
						else
						{
							deviceContext.PopLayer();
							iD2D1RoundedRectangleGeometry.Dispose();
						}
					}
				}
			}
			P_0.DrawRoundedRectangle(num4, num5, num, num, num15, num15, smethod_3702(color), 1.5f * num2);
			float num20 = (float)(4.5 * (double)num2);
			RawRectF rawRectF2 = new RawRectF(num4, num5, num4 + num, num5 + num);
			ID2D1RoundedRectangleGeometry iD2D1RoundedRectangleGeometry2 = null;
			if (num15 <= 0.5f)
			{
				deviceContext.PushAxisAlignedClip(rawRectF2, AntialiasMode.Aliased);
			}
			else
			{
				iD2D1RoundedRectangleGeometry2 = deviceContext.Factory.CreateRoundedRectangleGeometry(new RoundedRectangle(rawRectF2, num15, num15));
				deviceContext.PushLayer(new LayerParameters
				{
					ContentBounds = rawRectF2,
					GeometricMask = iD2D1RoundedRectangleGeometry2,
					MaskAntialiasMode = AntialiasMode.PerPrimitive,
					MaskTransform = Matrix3x2.Identity,
					Opacity = 1f
				}, null);
			}
			try
			{
				foreach (var item8 in list_1)
				{
					double item = item8.Dx;
					double item2 = item8.Dz;
					bool item3 = item8.Friend;
					nint item4 = item8.Actor;
					ClientCore.Struct43? item5 = item8.Face;
					string item6 = item8.Name;
					float num21 = (float)((item * (double)num13 + item2 * (double)num14) * (double)num9);
					float num22 = (float)((0.0 - (item * (double)num11 + item2 * (double)num12)) * (double)num9);
					System.Windows.Media.Color obj;
					if (!item3)
					{
						Color4? color3 = Class513.smethod_2325(item4);
						if (color3.HasValue)
						{
							Color4 valueOrDefault = color3.GetValueOrDefault();
							obj = System.Windows.Media.Color.FromRgb((byte)(valueOrDefault.R * 255f), (byte)(valueOrDefault.G * 255f), (byte)(valueOrDefault.B * 255f));
						}
						else
						{
							obj = color;
						}
					}
					else
					{
						obj = Class777.color;
					}
					System.Windows.Media.Color color4 = obj;
					object obj2;
					if (item5.HasValue)
					{
						ClientCore.Struct43 valueOrDefault2 = item5.GetValueOrDefault();
						obj2 = smethod_3705(deviceContext, item4, valueOrDefault2);
					}
					else
					{
						obj2 = null;
					}
					ID2D1Bitmap iD2D1Bitmap2 = (ID2D1Bitmap)obj2;
					float num23 = ((iD2D1Bitmap2 != null) ? num20 : num3);
					float num24 = num8 - (num23 + 2f * num2);
					bool flag2 = false;
					if (!smethod_3706(num21, num22, num24, Math.Max(0f, num15 - (num8 - num24))))
					{
						if (!flag && (!item3 || !bool_5))
						{
							continue;
						}
						float num25 = Math.Max(Math.Abs(num21), Math.Abs(num22));
						num21 *= num24 / num25;
						num22 *= num24 / num25;
						flag2 = true;
						color4 = System.Windows.Media.Color.FromArgb(150, color4.R, color4.G, color4.B);
					}
					Vector2 center = new Vector2(num6 + num21, num7 + num22);
					if (item6.Length > 0 && (!flag2 || (item3 && bool_5)))
					{
						float num26 = 6.5f * num2;
						float item7 = P_0.MeasureText(item6, num26).Width;
						float num27 = num * 0.3f;
						if (item7 > num27)
						{
							num26 = Math.Max(4.5f * num2, num26 * num27 / item7);
						}
						float num28 = center.Y + num23 + 1.2f * num2;
						float num29 = Math.Max(0.6f, 0.6f * num2);
						P_0.DrawText(item6, center.X + num29, num28 + num29, new Color4(0f, 0f, 0f, 0.7f), num26, centered: true);
						P_0.DrawText(item6, center.X, num28, new Color4(1f, 1f, 1f), num26, centered: true);
					}
					if (iD2D1Bitmap2 != null)
					{
						float num30 = 1.2f * num2;
						P_0.FillRectangle(center.X - num23 - num30, center.Y - num23 - num30, 2f * (num23 + num30), 2f * (num23 + num30), smethod_3702(color4));
						deviceContext.DrawBitmap(iD2D1Bitmap2, new RawRectF(center.X - num23, center.Y - num23, center.X + num23, center.Y + num23), 1f, BitmapInterpolationMode.NearestNeighbor, null);
					}
					else
					{
						P_0.FillEllipse(center, num3 + 1f * num2, num3 + 1f * num2, new Color4(0f, 0f, 0f, 0.7f));
						P_0.FillEllipse(center, num3, num3, smethod_3702(color4));
					}
				}
			}
			finally
			{
				if (iD2D1RoundedRectangleGeometry2 == null)
				{
					deviceContext.PopAxisAlignedClip();
				}
				else
				{
					deviceContext.PopLayer();
					iD2D1RoundedRectangleGeometry2.Dispose();
				}
			}
			Vector2[] points = new Vector2[3]
			{
				new Vector2(num6, num7 - 6f * num2),
				new Vector2(num6 + 4.5f * num2, num7 + 5f * num2),
				new Vector2(num6 - 4.5f * num2, num7 + 5f * num2)
			};
			P_0.DrawPolygon(points, new Color4(0f, 0f, 0f, 0.8f), 2f * num2);
			P_0.FillPolygon(points, new Color4(1f, 1f, 1f));
		}
	}

	internal static ClientCore.Struct43? smethod_3704(nint P_0)
	{
		long tickCount = Environment.TickCount64;
		ClientCore.Struct43? @struct = ClientCore.smethod_950(P_0);
		if (@struct.HasValue)
		{
			ClientCore.Struct43 valueOrDefault = @struct.GetValueOrDefault();
			if (dictionary_2_2.Count > 128)
			{
				dictionary_2_2.Clear();
			}
			dictionary_2_2[P_0] = (valueOrDefault, tickCount);
			return valueOrDefault;
		}
		if (!dictionary_2_2.TryGetValue(P_0, out (ClientCore.Struct43, long) value) || tickCount - value.Item2 >= 4000)
		{
			return null;
		}
		return value.Item1;
	}

	internal static ID2D1Bitmap? smethod_3705(ID2D1DeviceContext P_0, nint P_1, ClientCore.Struct43 P_2)
	{
		if ((object)P_0 != iD2D1DeviceContext_0)
		{
			foreach (var value2 in dictionary_2_3.Values)
			{
				value2.Bmp.Dispose();
			}
			dictionary_2_3.Clear();
			iD2D1DeviceContext_0 = P_0;
		}
		if (dictionary_2_3.TryGetValue(P_1, out (ID2D1Bitmap, byte[]) value))
		{
			if (value.Item2 == P_2.method_641())
			{
				return value.Item1;
			}
			if (value.Item2.AsSpan().SequenceEqual(P_2.method_641()))
			{
				dictionary_2_3[P_1] = (value.Item1, P_2.method_641());
				return value.Item1;
			}
			value.Item1.Dispose();
			dictionary_2_3.Remove(P_1);
		}
		if (dictionary_2_3.Count > 64)
		{
			foreach (var value3 in dictionary_2_3.Values)
			{
				value3.Bmp.Dispose();
			}
			dictionary_2_3.Clear();
		}
		GCHandle gCHandle = GCHandle.Alloc(P_2.method_641(), GCHandleType.Pinned);
		try
		{
			ID2D1Bitmap1 iD2D1Bitmap = P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(P_2.method_639(), P_2.method_639()), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(P_2.method_639() * 4));
			dictionary_2_3[P_1] = (iD2D1Bitmap, P_2.method_641());
			return iD2D1Bitmap;
		}
		catch
		{
			return null;
		}
		finally
		{
			gCHandle.Free();
		}
	}

	internal static bool smethod_3706(float P_0, float P_1, float P_2, float P_3)
	{
		float num = Math.Abs(P_0);
		float num2 = Math.Abs(P_1);
		if (num > P_2 || num2 > P_2)
		{
			return false;
		}
		P_3 = Math.Min(P_3, P_2);
		float num3 = num - (P_2 - P_3);
		float num4 = num2 - (P_2 - P_3);
		if (!(num3 <= 0f) && !(num4 <= 0f))
		{
			return num3 * num3 + num4 * num4 <= P_3 * P_3;
		}
		return true;
	}
}
