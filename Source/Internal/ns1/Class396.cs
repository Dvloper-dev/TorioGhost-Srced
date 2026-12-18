using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns2;
using ns3;
using ns4;
using ns9;

namespace ns1;

public static class Class396
{
	[CompilerGenerated]
	internal static class Class397
	{
		public static Action<nint> action_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class398
	{
		public static readonly Class398 class398 = new Class398();

		public static Func<(float X, float Y, float Z, nint Ptr, string Name), bool> func_2;

		public static Func<(float X, float Y, float Z, nint Ptr, string Name), (double, double, double, nint Ptr, string TAG_PLAYER)> func_2_0;

		public static Func<bool> func_1;

		public static Func<bool> func_1_0;

		public static Func<bool> func_1_1;

		public static Func<bool> func_1_2;

		public static Comparison<(double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr)> comparison_1;

		public static Converter<(double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr), (nint Ptr, double CrosshairDist)> converter_2;

		public static Predicate<(nint Ptr, double ChDist)> predicate_1;

		internal bool method_1182((float X, float Y, float Z, nint Ptr, string Name) e)
		{
			return !Class964.smethod_4586(e.Ptr, e.Name);
		}

		internal (double, double, double, nint Ptr, string TAG_PLAYER) method_1183((float X, float Y, float Z, nint Ptr, string Name) e)
		{
			return (e.X, e.Y, e.Z, Ptr: e.Ptr, TAG_PLAYER: StringDecryptor.Decode_237());
		}

		internal bool method_1184()
		{
			if (!Class843.smethod_3946())
			{
				return Class843.smethod_3951(150.0);
			}
			return true;
		}

		internal bool method_1185()
		{
			return WindowManager.sproperty_12.method_2244();
		}

		internal bool method_1186()
		{
			return ThreadWorker.sproperty_11.method_2210();
		}

		internal bool method_1187()
		{
			if (!Class874.smethod_4077() && !Class879.smethod_4116(1) && !Class843.smethod_3946())
			{
				return Class843.smethod_3951(150.0);
			}
			return true;
		}

		internal int method_1188((double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr) a, (double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr) b)
		{
			return a.CrosshairDist.CompareTo(b.CrosshairDist);
		}

		internal (nint Ptr, double CrosshairDist) method_1189((double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr) t)
		{
			return (Ptr: t.Rest.Item1, CrosshairDist: t.CrosshairDist);
		}

		internal bool method_1190((nint Ptr, double ChDist) t)
		{
			return t.Ptr != nint_0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class399
	{
		public CancellationToken cancellationToken;

		internal void method_1191()
		{
			smethod_1917(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class400
	{
		public CancellationToken cancellationToken;

		internal void method_1192()
		{
			smethod_1918(cancellationToken);
		}

		internal void method_1193()
		{
			smethod_1919(cancellationToken);
		}

		internal void method_1194()
		{
			smethod_1920(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class401
	{
		public bool @bool;

		public Class403 class403;

		public Func<bool> func_1;

		public string @string;

		internal void method_1195()
		{
			smethod_1910(@bool, class403.property_124, class403.property_127, 1.0, class403.property_128, class403.property_129, class403.property_130, func_1, @string, Class398.class398.method_1185, Class398.class398.method_1186, Class398.class398.method_1187, class403.property_131 != StringDecryptor.Decode_275(), class403.property_131 == StringDecryptor.Decode_281(), class403.property_132, class403.property_133, class403.property_134, class403.property_136.method_2643(), class403.property_136.method_2645(), class403.property_137.method_2651(), class403.property_137.method_2655(), class403.property_123, class403.property_125, class403.property_126);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct149
	{
		public List<(nint Ptr, double ChDist)> list_1;

		public long @long;
	}

	[CompilerGenerated]
	internal sealed class Class402
	{
		public nint nint;

		internal bool method_1196((nint Ptr, double ChDist) t)
		{
			return t.Ptr == nint;
		}
	}

	internal static readonly object @object = new object();

	internal static double @double = 5.0;

	internal static double double_0 = 10.0;

	internal static double double_1 = 6.0;

	internal static double double_2 = 1.0;

	internal static bool @bool = true;

	internal static double double_3 = 1.8;

	internal static bool bool_0 = false;

	internal static bool bool_1 = true;

	internal static bool bool_2;

	internal static bool bool_3 = false;

	internal static bool bool_4 = true;

	internal static bool bool_5 = true;

	internal static bool bool_6 = false;

	internal static string @string = StringDecryptor.Decode_0();

	internal static bool bool_7 = false;

	internal static readonly bool[] array = new bool[9];

	internal static bool bool_8 = false;

	internal static string[] array_0 = Array.Empty<string>();

	internal static bool bool_9 = false;

	internal static string CardId = StringDecryptor.Decode_1162();

	internal static double double_4 = 10.0;

	internal static double double_5;

	internal static double double_6;

	internal static double double_7;

	internal static double double_8;

	internal static Func<bool>? func_1;

	internal static Func<bool>? func_1_0;

	internal static Func<bool>? func_1_1;

	internal static Func<bool>? func_1_2;

	internal static readonly Class404 class404 = new Class404();

	internal static readonly object object_0 = new object();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static volatile bool bool_10;

	internal static volatile bool bool_11;

	internal static readonly object object_1 = new object();

	internal static double double_9;

	internal static double double_10;

	internal static double double_11;

	internal static nint nint;

	internal static double double_12;

	internal static readonly object object_2 = new object();

	internal static double double_13;

	internal static double double_14;

	internal static double double_15;

	internal static float @float;

	internal static float float_0;

	internal static readonly object object_3 = new object();

	internal static double double_16 = 110.0;

	internal static double double_17 = 100.0;

	internal static readonly object object_4 = new object();

	internal static double double_18;

	internal static double double_19;

	internal static double double_20;

	internal static List<(double X, double Y, double Z, nint Ptr, string Tag)> list_1 = new List<(double, double, double, nint, string)>();

	internal static readonly object object_5 = new object();

	internal static (double Sx, double Sy, double Dist)? nullable_1;

	internal static (double X, double Y, double Z)? nullable_1_0;

	internal const long @long = 3000L;

	internal const long long_0 = 500L;

	internal const long long_1 = 350L;

	internal const double double_21 = 1.6;

	internal const double double_22 = 0.35;

	internal static nint nint_0;

	internal static nint nint_1;

	internal static long long_2;

	internal static long long_3;

	internal static bool bool_12;

	internal static bool bool_13;

	internal static (int W, int H)? nullable_1_1;

	internal static int @int;

	internal static double double_23;

	internal static int int_0;

	internal static double double_24 = 1.0;

	internal static double double_25 = double.NaN;

	internal static double double_26;

	internal static double double_27;

	internal static double double_28;

	internal static double double_29 = 0.0;

	internal static readonly Random random = new Random(10567261);

	internal static float float_1 = 0f;

	internal static float float_2 = 0f;

	internal static float float_3 = float.NaN;

	internal static int int_1 = -1;

	internal static float float_4 = float.NaN;

	internal static double double_30 = 0.0;

	internal static readonly object object_6 = new object();

	internal static nint nint_2;

	internal static bool bool_14;

	internal static long long_4 = 0L;

	internal static bool bool_15 = false;

	internal static double double_31;

	internal static double double_32;

	internal static double double_33;

	internal static double double_34;

	internal static double double_35;

	internal static double double_36;

	internal static double double_37;

	internal static double double_38;

	internal const double double_39 = 0.21;

	internal const double double_40 = 0.62;

	internal const double double_41 = 3.0;

	internal const double double_42 = 0.4;

	internal const double double_43 = 0.8;

	internal const double double_44 = 1.3;

	internal const double double_45 = 0.04;

	internal const double double_46 = 4.0;

	internal const double double_47 = 0.08;

	internal const double double_48 = 0.2;

	internal const long long_5 = 50L;

	internal static bool bool_16;

	internal static float float_5 = float.NaN;

	internal static float float_6 = float.NaN;

	internal static int int_2 = -1;

	internal const double double_49 = 0.0002;

	internal static (double Pull, double Bend, double Friction, double Activation) smethod_1901(double P_0)
	{
		double num = smethod_1902(P_0);
		return (Pull: 0.15 + 1.05 * num, Bend: 0.08 + 0.62 * num, Friction: 0.1 + 0.6 * num, Activation: 0.15 - 0.12 * num);
	}

	internal static double smethod_1902(double P_0)
	{
		return Math.Pow(Math.Clamp((P_0 - 1.0) / 29.0, 0.0, 1.0), 1.15);
	}

	public static void smethod_1903(double P_0 = 0.25)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)(P_0 * 1000.0);
		long num2 = Interlocked.Read(in long_4);
		if (num > num2)
		{
			Interlocked.Exchange(ref long_4, num);
		}
		class404.method_1198();
		nullable_1 = null;
	}

	public static bool smethod_1904(ResourceRegistry P_0)
	{
		smethod_1905(P_0.method_862(ClassRegistry.class195_20.method_931()) ? P_0.method_861(ClassRegistry.class195_20.method_931()) : IntPtr.Zero);
		smethod_1907();
		return ClientCore.sproperty_2?.method_789() ?? false;
	}

	public static void smethod_1905(nint P_0)
	{
		lock (object_6)
		{
			nint_2 = P_0;
		}
	}

	internal static nint smethod_1906()
	{
		lock (object_6)
		{
			return nint_2;
		}
	}

	internal static void smethod_1907()
	{
		if (!bool_14)
		{
			Class953.sproperty_16.method_2348(smethod_1905);
			bool_14 = true;
		}
	}

	public static void smethod_1908()
	{
		bool_15 = true;
	}

	public static void smethod_1909()
	{
		bool_15 = false;
	}

	public static void smethod_1910(bool P_0, double P_1, double P_2, double P_3, double P_4, double P_5, bool P_6, Func<bool> isACActive, string mcVersion, Func<bool>? P_9 = null, Func<bool>? P_10 = null, Func<bool>? P_11 = null, bool P_12 = true, bool P_13 = false, bool P_14 = false, bool P_15 = true, bool P_16 = true, bool P_17 = false, bool[]? P_18 = null, bool P_19 = false, string[]? allowedItems = null, string aimMode = "mouse", double P_22 = 10.0, double P_23 = 10.0)
	{
		lock (@object)
		{
			@double = Math.Clamp(P_1, 0.0, 20.0);
			double_0 = Math.Clamp(P_22, 1.0, 20.0);
			double_1 = Math.Max(3.0, Math.Min(8.0, P_2));
			double_2 = smethod_1911(P_3, 1.0);
			double_17 = Math.Clamp(P_4, 0.0, 100.0);
			@bool = true;
			double_3 = Math.Clamp(P_5, 0.0, 1.0);
			bool_0 = P_6;
			func_1 = isACActive;
			@string = mcVersion ?? StringDecryptor.Decode_0();
			bool_1 = P_12;
			bool_2 = P_13;
			bool_3 = P_14;
			bool_4 = P_15;
			bool_5 = P_16;
			bool_7 = P_17;
			if (P_18 != null && P_18.Length == 9)
			{
				Array.Copy(P_18, array, 9);
			}
			bool_8 = P_19;
			array_0 = allowedItems ?? Array.Empty<string>();
			string text = (aimMode ?? StringDecryptor.Decode_1162()).Trim().ToLowerInvariant();
			CardId = (text.Contains(StringDecryptor.Decode_308()) ? StringDecryptor.Decode_308() : (text.Contains(StringDecryptor.Decode_1163()) ? StringDecryptor.Decode_1163() : StringDecryptor.Decode_1162()));
			double_4 = Math.Clamp(P_23, 1.0, 30.0);
			(double Pull, double Bend, double Friction, double Activation) tuple = smethod_1901(double_4);
			double_5 = tuple.Pull;
			double_6 = tuple.Bend;
			double_7 = tuple.Friction;
			double_8 = tuple.Activation;
			bool_6 = P_0;
		}
		if (P_9 != null)
		{
			func_1_0 = P_9;
		}
		if (P_10 != null)
		{
			func_1_1 = P_10;
		}
		if (P_11 != null)
		{
			func_1_2 = P_11;
		}
		class404.method_1197(isACActive, P_6);
		if (P_0)
		{
			Class874.smethod_4086();
			if (CardId == StringDecryptor.Decode_1163())
			{
				Class877.smethod_4097();
			}
			double value = ((CardId == StringDecryptor.Decode_308()) ? double_0 : ((CardId == StringDecryptor.Decode_1163()) ? double_4 : @double));
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1164(), $"{Math.Round(value, 1)}");
			smethod_1914();
		}
		else
		{
			smethod_1915();
		}
		smethod_1916();
	}

	internal static double smethod_1911(double P_0, double P_1)
	{
		if (double.IsNaN(P_0) || double.IsInfinity(P_0))
		{
			return P_1;
		}
		if (P_0 > 1.0)
		{
			P_0 /= 100.0;
		}
		return Math.Max(0.0, Math.Min(1.0, P_0));
	}

	internal static float smethod_1912(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = Math.Abs(P_0);
		if (num < 1E-06f)
		{
			return 0f;
		}
		float num2 = 1f + (1f - P_3) * 4f;
		float num3 = 2f / (1f + (float)Math.Exp((0f - num) * num2)) - 1f;
		float val = (float)Math.Pow(1f - P_3, 1.5);
		val = Math.Max(0.015f, val);
		float num4 = (0.5f + P_2 * 8f) * val * 6f * num3 * P_1;
		float num5 = P_3 * 0.12f;
		num4 *= 1f + (P_4 * 2f - 1f) * num5 * num3;
		float num6 = (1f - P_2) * 0.011f;
		if (num6 > 1E-05f && num < 3f * num6)
		{
			float num7 = num / (3f * num6);
			num4 *= num7 * num7;
		}
		if (num4 > num)
		{
			num4 = default!;
		}
		float num8 = 0.05f + (1f - P_3) * 0.25f;
		if (num4 > num8)
		{
			num4 = num8;
		}
		if (num4 < 0f)
		{
			num4 = 0f;
		}
		if (!(P_0 > 0f))
		{
			return num4;
		}
		return 0f - num4;
	}

	public static void smethod_1913()
	{
		lock (@object)
		{
			bool_6 = false;
			func_1 = null;
			bool_0 = false;
			bool_1 = false;
			bool_3 = false;
			bool_5 = true;
		}
		smethod_1915();
		lock (object_5)
		{
			list_1 = new List<(double, double, double, nint, string)>();
		}
		bool_10 = false;
		bool_11 = false;
		int_0 = 0;
		double_30 = 0.0;
		double_29 = 0.0;
		float_1 = 0f;
		float_2 = 0f;
		float_3 = float.NaN;
		float_4 = float.NaN;
	}

	internal static void smethod_1914()
	{
		lock (object_0)
		{
			if (task == null || task.IsCompleted)
			{
				cancellationTokenSource = new CancellationTokenSource();
				double_24 = smethod_1922();
				double_23 = smethod_1925();
				(int, int)? tuple = smethod_1923();
				if (tuple.HasValue)
				{
					nullable_1_1 = tuple;
				}
				CancellationToken cancellationToken = cancellationTokenSource.Token;
				task = Task.Run(delegate
				{
					smethod_1917(cancellationToken);
				}, cancellationToken);
			}
		}
	}

	internal static void smethod_1915()
	{
		CancellationTokenSource cancellationTokenSource;
		lock (object_0)
		{
			cancellationTokenSource = Class396.cancellationTokenSource;
			_ = task;
			Class396.cancellationTokenSource = null;
			task = null;
		}
		cancellationTokenSource?.Cancel();
		cancellationTokenSource = null;
		class404.method_1198();
		nullable_1 = null;
		nullable_1_0 = null;
		smethod_1916();
	}

	internal static void smethod_1916()
	{
		bool flag;
		lock (@object)
		{
			flag = bool_6 && bool_1;
		}
		if (flag)
		{
			if (!bool_9 && Class894.smethod_4187().method_2201())
			{
				bool_9 = true;
			}
		}
		else if (bool_9)
		{
			Class894.smethod_4187().method_2202();
			bool_9 = false;
		}
	}

	internal static void smethod_1917(CancellationToken P_0)
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			smethod_1918(P_0);
		})
		{
			IsBackground = true,
			Name = StringDecryptor.Decode_1165()
		};
		Thread thread2 = new Thread((ThreadStart)delegate
		{
			smethod_1919(P_0);
		})
		{
			IsBackground = true,
			Name = StringDecryptor.Decode_1166()
		};
		Thread obj = new Thread((ThreadStart)delegate
		{
			smethod_1920(P_0);
		})
		{
			IsBackground = true,
			Name = StringDecryptor.Decode_1167()
		};
		thread.Start();
		thread2.Start();
		obj.Start();
		thread.Join();
		thread2.Join();
		obj.Join();
	}

	internal static void smethod_1918(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			(float, float)? tuple = ClientCore.smethod_691();
			if (tuple.HasValue)
			{
				(float, float, float)? tuple2 = AimCalculator.smethod_4262(tuple.Value.Item1, tuple.Value.Item2);
				if (tuple2.HasValue)
				{
					lock (object_2)
					{
						double_13 = tuple2.Value.Item1;
						double_14 = tuple2.Value.Item2;
						double_15 = tuple2.Value.Item3;
						@float = tuple.Value.Item1;
						float_0 = tuple.Value.Item2;
					}
					bool_11 = true;
				}
			}
			smethod_1924(0.001);
		}
	}

	internal static void smethod_1919(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			double num = smethod_1921();
			double num2 = smethod_1925();
			if (smethod_1925() - double_23 >= 3.5)
			{
				ClientCore.smethod_835();
				double_23 = smethod_1925();
			}
			bool flag;
			lock (@object)
			{
				flag = @bool;
			}
			if (flag)
			{
				nint num3;
				lock (object_1)
				{
					num3 = (bool_10 ? nint : IntPtr.Zero);
				}
				var (num4, source) = Class964.smethod_4589(num3, StringDecryptor.Decode_190());
				if (int_0 >= 30 && (double)num4 < (double)int_0 * 0.25)
				{
					ClientCore.smethod_835();
					double_23 = smethod_1925();
				}
				int_0 = num4;
				List<(double, double, double, nint, string)> list = (from e in source
					where !Class964.smethod_4586(e.Ptr, e.Name)
					select ((double, double, double, nint Ptr, string TAG_PLAYER))(e.X, e.Y, e.Z, Ptr: e.Ptr, TAG_PLAYER: StringDecryptor.Decode_237())).ToList();
				lock (object_5)
				{
					list_1 = list;
				}
			}
			else
			{
				lock (object_5)
				{
					list_1 = new List<(double, double, double, nint, string)>();
				}
			}
			smethod_1924(Math.Max(0.0, num - (smethod_1925() - num2)));
		}
	}

	internal static void smethod_1920(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			double num = smethod_1921();
			double num2 = smethod_1925();
			bool flag = func_1_0?.Invoke() ?? false;
			Func<bool>? func = func_1_1;
			bool flag2 = (func != null && func()) || Class726.smethod_3517();
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			lock (@object)
			{
				if (bool_1 && ClientCore.smethod_285() && (bool_2 || !(ClientCore.smethod_656() ?? StringDecryptor.Decode_0()).Contains(StringDecryptor.Decode_578(), StringComparison.OrdinalIgnoreCase)))
				{
					flag3 = true;
				}
				if (bool_3 && Class884.smethod_4137(ClientCore.smethod_656() ?? StringDecryptor.Decode_0()))
				{
					flag4 = true;
				}
				if (bool_7)
				{
					int num3 = ClientCore.smethod_969();
					if (num3 >= 0 && num3 < array.Length && !array[num3])
					{
						flag5 = true;
					}
				}
				if (bool_8 && !Class884.smethod_4135(true, array_0))
				{
					flag6 = true;
				}
			}
			bool flag7 = Class432.smethod_2073();
			if (!flag || flag2 || flag3 || flag4 || flag5 || flag6 || flag7)
			{
				class404.method_1198();
				nullable_1 = null;
				smethod_1924(Math.Max(0.0, num - (smethod_1925() - num2)));
				continue;
			}
			if (bool_15 || DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() < Interlocked.Read(in long_4))
			{
				class404.method_1198();
				nullable_1 = null;
				smethod_1924(Math.Max(0.0, num - (smethod_1925() - num2)));
				continue;
			}
			@int++;
			if (@int >= 60)
			{
				@int = 0;
				(int, int)? tuple = smethod_1923();
				if (tuple.HasValue)
				{
					nullable_1_1 = tuple;
				}
			}
			if (!nullable_1_1.HasValue)
			{
				smethod_1924(0.01);
				continue;
			}
			(int W, int H) value = nullable_1_1.Value;
			int item = value.W;
			int item2 = value.H;
			(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
			if (tuple2.HasValue)
			{
				double num4 = smethod_1925();
				double num5 = tuple2.Value.Item1;
				double num6 = tuple2.Value.Item2;
				double num7 = tuple2.Value.Item3;
				lock (object_4)
				{
					if (!double.IsNaN(double_25) && double_28 > 0.0)
					{
						double num8 = num4 - double_28;
						if (num8 > 0.0 && num8 < 0.2)
						{
							double num9 = (num5 - double_25) / num8;
							double num10 = (num6 - double_26) / num8;
							double num11 = (num7 - double_27) / num8;
							if (Math.Sqrt(num9 * num9 + num10 * num10 + num11 * num11) < 50.0)
							{
								double_18 = 0.05 * num9 + 0.95 * double_18;
								double_19 = 0.05 * num10 + 0.95 * double_19;
								double_20 = 0.05 * num11 + 0.95 * double_20;
							}
						}
					}
					double_25 = num5;
					double_26 = num6;
					double_27 = num7;
					double_28 = num4;
				}
				lock (object_1)
				{
					double_9 = num5;
					double_10 = num6;
					double_11 = num7;
					nint = tuple2.Value.Item4;
					double_12 = num4;
				}
				bool_10 = true;
			}
			float? num12 = ClientCore.smethod_507();
			if (num12.HasValue && num12.Value >= 20f && num12.Value <= 160f)
			{
				lock (object_3)
				{
					double_16 = num12.Value;
				}
			}
			List<(double, double, double, nint, string)> list;
			lock (object_5)
			{
				list = list_1;
			}
			HashSet<nint> hashSet = new HashSet<nint>();
			List<(double, double, double, nint, string)> list2 = new List<(double, double, double, nint, string)>();
			foreach (var item7 in list)
			{
				if (hashSet.Add(item7.Item4))
				{
					list2.Add(item7);
				}
			}
			nullable_1 = smethod_1932(list2, item, item2);
			if (!nullable_1.HasValue)
			{
				nullable_1_0 = null;
			}
			double num13;
			double num14;
			lock (@object)
			{
				num13 = @double;
				num14 = double_2;
			}
			double num15;
			lock (object_3)
			{
				num15 = double_16;
			}
			Class407 @class = Class408.smethod_1941(item, item2, num15, num13, double_24);
			@class.double_7 *= num14;
			@class.double_8 = Math.Max(0.02, Math.Min(0.99, @class.double_8 * (0.35 + num14 * 1.3)));
			double num16 = smethod_1925();
			bool flag8 = Class879.smethod_4116(1) || Class874.smethod_4077();
			bool num17 = (func_1_2?.Invoke() ?? false) || flag8;
			bool flag9 = func_1?.Invoke() ?? false;
			if (num17 || flag9)
			{
				double_30 = num16;
			}
			bool flag10 = num16 - double_30 < 0.15;
			double num18;
			lock (object_1)
			{
				num18 = double_12;
			}
			bool flag11;
			bool flag12;
			lock (@object)
			{
				flag11 = bool_4;
				flag12 = bool_5;
			}
			string text;
			double num19;
			bool flag13;
			lock (@object)
			{
				text = CardId;
				num19 = double_0;
				flag13 = bool_0;
			}
			if (Class733.smethod_3538())
			{
				if ((!flag13 || flag10) && flag && !flag2 && nullable_1_0.HasValue)
				{
					double num20;
					double num21;
					double num22;
					lock (object_1)
					{
						num20 = double_9;
						num21 = double_10;
						num22 = double_11;
					}
					double num23 = num21 - 1.62 + 1.62;
					(double, double, double) value2 = nullable_1_0.Value;
					(float Pitch, float Yaw) tuple3 = TimerHelper.smethod_4204(num20, num23, num22, value2.Item1, value2.Item2, value2.Item3);
					float item3 = tuple3.Pitch;
					float item4 = tuple3.Yaw;
					float num24 = (float)(6.0 + 60.0 * Math.Clamp(num14, 0.05, 1.0));
					float num25 = 1f - MathF.Exp((0f - num24) * (float)num);
					if (TimerHelper.smethod_4205(item3, item4, num25, !flag12))
					{
						bool_13 = true;
					}
				}
				else if (bool_13)
				{
					TimerHelper.smethod_4208();
					bool_13 = false;
				}
				smethod_1924(Math.Max(0.0, num - (smethod_1925() - num2)));
				continue;
			}
			if (bool_13)
			{
				TimerHelper.smethod_4208();
				bool_13 = false;
			}
			int num26 = ClientCore.smethod_823();
			if (text == StringDecryptor.Decode_308() && ClientCore.smethod_387())
			{
				if ((!flag13 || flag10) && ClientCore.smethod_388() && nullable_1.HasValue && nullable_1_0.HasValue && ClientCore.smethod_402(out var num27, out var num28, out var num29))
				{
					if (num29 != int_1)
					{
						int_1 = num29;
						float_3 = float.NaN;
						float_4 = float.NaN;
						double_29 = 0.0;
					}
					else
					{
						num26 = num29;
						float? num30 = ClientCore.smethod_161(num27);
						float? num31 = ClientCore.smethod_161(num28);
						if (num30.HasValue && num31.HasValue && float.IsFinite(num30.Value) && float.IsFinite(num31.Value))
						{
							if (float.IsFinite(float_3) && float.IsFinite(float_4))
							{
								float num32 = Math.Abs(AimCalculator.smethod_4271(num30.Value - float_3));
								float num33 = Math.Abs(num31.Value - float_4);
								if (num32 > 1.2f || num33 > 1.2f)
								{
									float_1 = 0f;
									float_2 = 0f;
									float_3 = float.NaN;
									float_4 = float.NaN;
									double_29 = 0.0;
									goto IL_0d2e;
								}
							}
							double num34;
							double num35;
							double num36;
							lock (object_1)
							{
								num34 = double_9;
								num35 = double_10;
								num36 = double_11;
							}
							double num37 = 1.62;
							double num38 = num35 - num37 + 1.62;
							float num39 = (float)nullable_1_0.Value.X;
							float num40 = (float)nullable_1_0.Value.Y;
							float num41 = (float)nullable_1_0.Value.Z;
							(float Yaw, float Pitch) tuple4 = AimCalculator.smethod_4256(num34, num38, num36, num39, num40, num41, num26);
							float item5 = tuple4.Yaw;
							float item6 = tuple4.Pitch;
							float val = AimCalculator.smethod_4274((float)(num34 - (double)num39), (float)(num38 - (double)num40), (float)(num36 - (double)num41));
							float num42 = AimCalculator.smethod_4271(num30.Value - item5);
							float num43 = num31.Value - item6;
							float num44 = ((double_29 > 0.0 && num16 - double_29 <= 0.05) ? ((float)(num16 - double_29)) : ((float)num));
							double_29 = num16;
							if (num44 < 0f || num44 > 0.05f)
							{
								num44 = (float)num;
							}
							float num45 = Math.Clamp((float)num14, 0.05f, 1f);
							float num46 = Math.Clamp((float)(num19 / 20.0), 0.05f, 0.98f);
							float num47 = (float)Math.Exp((0f - num44) / 0.6f);
							float val2 = 0.006f + num46 * 0.016f;
							float num48 = (float)Math.Atan2(0.30000001192092896, Math.Max(val, 0.5f));
							float num49 = Math.Min(val2, num48 * 0.25f) * (float)Math.Sqrt(Math.Max(0f, 1f - num47 * num47)) * 1.732f;
							float_1 = float_1 * num47 + ((float)random.NextDouble() * 2f - 1f) * num49;
							float_2 = float_2 * num47 + ((float)random.NextDouble() * 2f - 1f) * num49;
							float num50 = AimCalculator.smethod_4271(num42 + float_1);
							num43 = Math.Clamp(num43 + float_2, -MathF.PI / 2f, MathF.PI / 2f);
							float num51 = smethod_1912(num50, num44, num45, num46, (float)random.NextDouble());
							float num52 = (flag12 ? smethod_1912(num43, num44, num45, num46, (float)random.NextDouble()) : 0f);
							float num53 = AimCalculator.smethod_4271(num30.Value + num51);
							float num54 = ((num26 != 1 && num26 != 2) ? Math.Clamp(num31.Value + num52, -1.5393804f, 1.5393804f) : Math.Clamp(num31.Value + num52, 0.05f, 3.0915928f));
							if (float.IsFinite(num53) && float.IsFinite(num54))
							{
								ClientCore.smethod_167(num27, num53);
								if (flag12)
								{
									ClientCore.smethod_167(num28, num54);
								}
								float_3 = num53;
								float_4 = (flag12 ? num54 : num31.Value);
							}
						}
					}
				}
				else
				{
					double_29 = 0.0;
					float_1 = 0f;
					float_2 = 0f;
					float_3 = float.NaN;
					float_4 = float.NaN;
				}
			}
			else if (text == StringDecryptor.Decode_1163())
			{
				bool flag14 = flag && !flag2 && (!flag13 || flag10);
				if (!ClientCore.smethod_387() || !smethod_1931(flag14, flag12, num16))
				{
					smethod_1929(nullable_1, item, item2, flag14, flag12, num16);
				}
			}
			else
			{
				class404.method_1199(nullable_1, item, item2, flag, flag2, @class, num18, flag10, flag11, flag12);
			}
			goto IL_0d2e;
			IL_0d2e:
			smethod_1924(Math.Max(0.0, num - (smethod_1925() - num2)));
		}
	}

	internal static double smethod_1921()
	{
		return 1.0 / 240.0;
	}

	internal static double smethod_1922()
	{
		return Math.Max(1.0, Math.Min(2.5, 0.6));
	}

	internal static (int W, int H)? smethod_1923()
	{
		try
		{
			Process process = ProcessManager.smethod_4407();
			if (process == null)
			{
				return null;
			}
			nint mainWindowHandle = process.MainWindowHandle;
			if (mainWindowHandle == IntPtr.Zero)
			{
				return null;
			}
			if (!ProcessManager.smethod_4304(mainWindowHandle))
			{
				return null;
			}
			ProcessManager.smethod_4306(mainWindowHandle, out var @struct);
			int num = @struct.method_2316();
			int num2 = @struct.method_2317();
			if (num > 0 && num2 > 0)
			{
				return (num, num2);
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	internal static void smethod_1924(double P_0)
	{
		if (!(P_0 <= 0.0))
		{
			double num = smethod_1925() + P_0;
			double num2 = P_0 - 0.001;
			if (num2 > 0.0)
			{
				Thread.Sleep((int)(num2 * 1000.0));
			}
			while (smethod_1925() < num)
			{
			}
		}
	}

	internal static double smethod_1925()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	internal static void smethod_1926()
	{
		Class403 class403 = Class403.smethod_1936();
		double value = ((class403.property_123 == StringDecryptor.Decode_308()) ? class403.property_125 : ((class403.property_123 == StringDecryptor.Decode_1163()) ? class403.property_126 : class403.property_124));
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1164(), $"{Math.Round(value, 1)}");
		if (NotificationState.smethod_4605() != null && !(ClientCore.sproperty_2 == null) && ClientCore.sproperty_2.method_789())
		{
			bool @bool = NotificationState.smethod_4609(StringDecryptor.Decode_190());
			Func<bool> func_1 = () => Class843.smethod_3946() || Class843.smethod_3951(150.0);
			ThreadWorker.sproperty_11.method_2219();
			_ = WindowManager.sproperty_12;
			string @string = NotificationState.smethod_4607() ?? StringDecryptor.Decode_0();
			Task.Run(delegate
			{
				smethod_1910(@bool, class403.property_124, class403.property_127, 1.0, class403.property_128, class403.property_129, class403.property_130, func_1, @string, Class398.class398.method_1185, Class398.class398.method_1186, Class398.class398.method_1187, class403.property_131 != StringDecryptor.Decode_275(), class403.property_131 == StringDecryptor.Decode_281(), class403.property_132, class403.property_133, class403.property_134, class403.property_136.method_2643(), class403.property_136.method_2645(), class403.property_137.method_2651(), class403.property_137.method_2655(), class403.property_123, class403.property_125, class403.property_126);
			});
		}
	}

	internal static double smethod_1927(double P_0, double P_1, double P_2)
	{
		double num = Math.Clamp((P_2 - P_0) / (P_1 - P_0), 0.0, 1.0);
		return num * num * (3.0 - 2.0 * num);
	}

	internal static void smethod_1928()
	{
		double_31 = (double_32 = 0.0);
		double_36 = (double_37 = (double_38 = 0.0));
		double_34 = 0.0;
	}

	internal static void smethod_1929((double Sx, double Sy, double Dist)? target, int P_1, int P_2, bool P_3, bool P_4, double P_5)
	{
		(int Dx, int Dy) tuple = Class877.smethod_4098();
		int item = tuple.Dx;
		int item2 = tuple.Dy;
		double num = ((double_33 > 0.0) ? Math.Clamp(P_5 - double_33, 0.0005, 0.05) : 0.005);
		double_33 = P_5;
		bool flag = Environment.TickCount64 - Class877.smethod_4096() > 50;
		(double, double, double) valueOrDefault = default((double, double, double));
		int num2;
		if (P_3)
		{
			if (target.HasValue)
			{
				valueOrDefault = target.GetValueOrDefault();
				num2 = ((1 == 0) ? 1 : 0);
			}
			else
			{
				num2 = 1;
			}
		}
		else
		{
			num2 = 1;
		}
		if (((uint)num2 | (flag ? 1u : 0u)) != 0)
		{
			smethod_1928();
			return;
		}
		double num3 = valueOrDefault.Item1 - (double)P_1 * 0.5;
		double num4 = (P_4 ? (valueOrDefault.Item2 - (double)P_2 * 0.5) : 0.0);
		double num5 = Math.Max(valueOrDefault.Item3, 0.5);
		double num6 = 0.21 * (double)P_2 / num5;
		double num7 = 0.62 * (double)P_2 / num5;
		if (bool_16)
		{
			bool_16 = false;
			double_35 = 0.0;
		}
		(double, double)? tuple2 = smethod_1930(item, item2, num3, num4, num6, num7, num, 0.2);
		if (tuple2.HasValue)
		{
			var (num8, num9) = tuple2.GetValueOrDefault();
			double_31 += num8;
			double_32 += num9;
			int num10 = (int)Math.Truncate(double_31);
			int num11 = (int)Math.Truncate(double_32);
			if (num10 != 0 || num11 != 0)
			{
				double_31 -= num10;
				double_32 -= num11;
				MemoryPool.smethod_4015(1, num10, num11);
			}
		}
	}

	internal static (double X, double Y)? smethod_1930(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7)
	{
		double num;
		double num2;
		double num3;
		double num4;
		double num5;
		lock (@object)
		{
			num = double_5;
			num2 = double_6;
			num3 = double_7;
			num4 = double_8;
			num5 = double_4;
		}
		double num6 = Math.Sqrt(P_0 * P_0 + P_1 * P_1);
		double_34 += (num6 / P_6 * 0.01 - double_34) * (1.0 - Math.Exp((0.0 - P_6) / 0.04));
		if (double_34 > P_7)
		{
			double_35 = ((double_35 <= 0.0) ? double_34 : (double_35 + (double_34 - double_35) * (1.0 - Math.Exp((0.0 - P_6) / 4.0))));
		}
		bool num7 = double_34 < Math.Max(P_7, num4 * double_35);
		double num8 = double_34 / Math.Max(double_35, 0.001);
		double num9 = 1.0 / (1.0 + 0.6 * Math.Max(0.0, num8 - 1.2));
		double num10 = Math.Clamp(1.3 - 0.3 * num8, 0.8, 1.3);
		double num11 = Math.Sqrt(P_2 / P_4 * (P_2 / P_4) + P_3 / P_5 * (P_3 / P_5));
		double num12 = 1.0 - smethod_1927(0.8, 1.3, num11);
		double num13 = 1.0 - Math.Exp((0.0 - P_6) / 0.08);
		double num14 = ((!num7) ? 1 : 0);
		double num15 = smethod_1927(1.0, 4.0, num11);
		double num16 = num14 * num * num9 * (0.4 + 0.6 * num15) * (1.0 - num12);
		double num17 = num14 * Math.Min(0.75, num2 * num10) * (1.0 - num12);
		double num18 = num14 * Math.Min(0.75, num3 * num10) * num12;
		double_36 += (num16 - double_36) * num13;
		double_37 += (num17 - double_37) * num13;
		double_38 += (num18 - double_38) * num13;
		double num19 = (0.0 - double_38) * P_0;
		double num20 = (0.0 - double_38) * P_1;
		double num21 = Math.Sqrt(P_2 * P_2 + P_3 * P_3);
		if (num21 > 1E-06 && num6 > 0.0)
		{
			double num22 = P_2 / num21;
			double num23 = P_3 / num21;
			double num24 = P_0 * num22 + P_1 * num23;
			if (num24 > 0.0)
			{
				double num25 = P_0 - num24 * num22;
				double num26 = P_1 - num24 * num23;
				num19 += double_36 * num24 * num22 - double_37 * num25;
				num20 += double_36 * num24 * num23 - double_37 * num26;
			}
		}
		if (num6 <= 0.0)
		{
			return null;
		}
		double num27 = num19;
		double num28 = num20;
		double num29 = Math.Sqrt(num27 * num27 + num28 * num28);
		double num30 = (1.0 + 1.0 * smethod_1902(num5)) * num6;
		if (num29 > num30)
		{
			num27 *= num30 / num29;
			num28 *= num30 / num29;
		}
		return (num27, num28);
	}

	internal static bool smethod_1931(bool P_0, bool P_1, double P_2)
	{
		if (!ClientCore.smethod_388() || !ClientCore.smethod_402(out var num, out var num2, out var num3))
		{
			return false;
		}
		Class877.smethod_4098();
		double num4 = ((double_33 > 0.0) ? Math.Clamp(P_2 - double_33, 0.0005, 0.05) : 0.005);
		double_33 = P_2;
		if (!bool_16)
		{
			bool_16 = true;
			double_35 = 0.0;
		}
		float? num5 = ClientCore.smethod_161(num);
		float? num6 = ClientCore.smethod_161(num2);
		if (num5.HasValue)
		{
			float valueOrDefault = num5.GetValueOrDefault();
			if (num6.HasValue)
			{
				float valueOrDefault2 = num6.GetValueOrDefault();
				if (float.IsFinite(valueOrDefault) && float.IsFinite(valueOrDefault2))
				{
					double num7 = 0.0;
					double num8 = 0.0;
					bool flag = num3 != int_2 || float.IsNaN(float_5);
					if (!flag)
					{
						num7 = AimCalculator.smethod_4271(valueOrDefault - float_5);
						num8 = valueOrDefault2 - float_6;
						if (Math.Abs(num7) > 1.2 || Math.Abs(num8) > 1.2)
						{
							flag = true;
						}
					}
					int_2 = num3;
					float_5 = valueOrDefault;
					float_6 = valueOrDefault2;
					if (flag)
					{
						smethod_1928();
						return true;
					}
					bool flag2 = Environment.TickCount64 - Class877.smethod_4096() > 50;
					if (!P_0 || !nullable_1_0.HasValue || flag2)
					{
						smethod_1928();
						return true;
					}
					double num9;
					double num10;
					double num11;
					lock (object_1)
					{
						num9 = double_9;
						num10 = double_10;
						num11 = double_11;
					}
					double num12 = num10 - 1.62 + 1.62;
					(double, double, double) value = nullable_1_0.Value;
					(float Yaw, float Pitch) tuple = AimCalculator.smethod_4256(num9, num12, num11, (float)value.Item1, (float)value.Item2, (float)value.Item3, num3);
					float item = tuple.Yaw;
					float item2 = tuple.Pitch;
					double x = Math.Max(0.5, AimCalculator.smethod_4274((float)(num9 - value.Item1), (float)(num12 - value.Item2), (float)(num11 - value.Item3)));
					double num13 = AimCalculator.smethod_4271(item - valueOrDefault);
					double num14 = (P_1 ? (item2 - valueOrDefault2) : 0f);
					double num15 = Math.Atan2(0.3, x);
					double num16 = Math.Atan2(0.9, x);
					(double, double)? tuple2 = smethod_1930(num7, P_1 ? num8 : 0.0, num13, num14, num15, num16, num4, 0.0002);
					if (tuple2.HasValue)
					{
						(double, double) valueOrDefault3 = tuple2.GetValueOrDefault();
						float num17 = AimCalculator.smethod_4271(valueOrDefault + (float)valueOrDefault3.Item1);
						float value2 = valueOrDefault2 + (float)valueOrDefault3.Item2;
						bool flag3 = (uint)(num3 - 1) <= 1u;
						value2 = (flag3 ? Math.Clamp(value2, 0.05f, 3.0915928f) : Math.Clamp(value2, -1.5393804f, 1.5393804f));
						if (!float.IsFinite(num17) || !float.IsFinite(value2))
						{
							return true;
						}
						ClientCore.smethod_167(num, num17);
						if (P_1)
						{
							ClientCore.smethod_167(num2, value2);
						}
						float_5 = num17;
						if (P_1)
						{
							float_6 = value2;
						}
						return true;
					}
					return true;
				}
			}
		}
		return true;
	}

	internal static (double Sx, double Sy, double Dist)? smethod_1932(List<(double X, double Y, double Z, nint Ptr, string Tag)> entities, int P_1, int P_2)
	{
		if (!bool_10 || !bool_11)
		{
			return null;
		}
		double num;
		double num2;
		double num3;
		nint num4;
		lock (object_1)
		{
			num = double_9;
			num2 = double_10;
			num3 = double_11;
			num4 = nint;
			_ = double_12;
		}
		float num5;
		float num6;
		lock (object_2)
		{
			_ = double_13;
			_ = double_14;
			_ = double_15;
			num5 = @float;
			num6 = float_0;
		}
		lock (object_4)
		{
			_ = double_18;
			_ = double_19;
			_ = double_20;
		}
		double num7;
		double num8;
		double num9;
		double value;
		double num10;
		lock (@object)
		{
			num7 = @double;
			num8 = double_1;
			num9 = double_2;
			value = double_3;
			num10 = double_17;
		}
		double num11;
		lock (object_3)
		{
			num11 = double_16;
		}
		Class407 @class = Class408.smethod_1941(P_1, P_2, num11, num7, double_24);
		@class.double_7 *= num9;
		@class.double_8 = Math.Max(0.02, Math.Min(0.99, @class.double_8 * (0.35 + num9 * 1.3)));
		nint num12 = smethod_1906();
		double num13 = 1.62;
		double num14 = num2 - num13 + 1.62;
		double num15 = num3;
		double num16 = value;
		double num17 = num14;
		double num18 = num15;
		float num19 = num5;
		float num20 = num6;
		int num21 = ClientCore.smethod_823();
		(double X, double Y, double Z, float Yaw, float Pitch) tuple = Class940.smethod_4489(num, num14, num15, num5, num6, num21);
		num16 = tuple.X;
		num17 = tuple.Y;
		num18 = tuple.Z;
		num19 = tuple.Yaw;
		num20 = tuple.Pitch;
		double num22 = Math.Clamp(value, 0.0, 1.0);
		double num23 = (double)P_1 * (Math.Clamp(num10, 0.0, 100.0) / 100.0);
		double num24 = (double)P_2 * (Math.Clamp(num10, 0.0, 100.0) / 100.0);
		double num25 = num23 / 2.0;
		double num26 = num24 / 2.0;
		double num27 = (double)P_1 / 2.0;
		double num28 = (double)P_2 / 2.0;
		List<(double, double, double, double, double, double, double, nint)> list = new List<(double, double, double, double, double, double, double, nint)>();
		foreach (var entity in entities)
		{
			if (entity.Tag == StringDecryptor.Decode_237() && (entity.Ptr == num4 || (num12 != IntPtr.Zero && entity.Ptr == num12)))
			{
				continue;
			}
			double item = entity.X;
			double item2 = entity.Y;
			double item3 = entity.Z;
			double num29 = AimCalculator.smethod_4273(item - num, item2 - num2, item3 - num3);
			var (num30, num31) = Class964.smethod_4590(entity.Ptr);
			if (num29 - Math.Max(0.0, num30 - 0.6) * 0.5 > num8 || (Class440.smethod_2095() && item2 > num2 + 0.3 && (!Class440.smethod_2097() || !(num29 <= 5.0))))
			{
				continue;
			}
			double num32 = item2 - num13 + num31 * num22;
			(double, double)? tuple3 = Class940.smethod_4493(item, num32, item3, num16, num17, num18, num19, num20, num11, P_1, P_2);
			if (tuple3.HasValue)
			{
				double item4 = tuple3.Value.Item1;
				double item5 = tuple3.Value.Item2;
				bool num33 = num10 >= 100.0 || (Math.Abs(item4 - num27) <= num25 && Math.Abs(item5 - num28) <= num26);
				bool flag = num10 >= 100.0 || (Math.Abs(item4 - num27) <= num25 * 1.6 && Math.Abs(item5 - num28) <= num26 * 1.6);
				if (num33 || (flag && (entity.Ptr == nint_0 || entity.Ptr == Class963.smethod_4582(3000L))))
				{
					double num34 = item4 - num27;
					double num35 = item5 - num28;
					double item6 = Math.Sqrt(num34 * num34 + num35 * num35);
					list.Add((item4, item5, num29, item6, item, num32, item3, entity.Ptr));
				}
			}
		}
		long tickCount = Environment.TickCount64;
		Class963.smethod_4578(ref bool_12);
		if (list.Count == 0)
		{
			if (nint_0 != IntPtr.Zero && tickCount - long_2 > 500)
			{
				nint_0 = IntPtr.Zero;
			}
			return null;
		}
		list.Sort(((double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr) a, (double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr) b) => a.CrosshairDist.CompareTo(b.CrosshairDist));
		int num36 = smethod_1933(list.ConvertAll(((double Sx, double Sy, double Dist, double CrosshairDist, double WorldX, double WorldY, double WorldZ, nint Ptr) t) => (Ptr: t.Rest.Item1, CrosshairDist: t.CrosshairDist)), tickCount);
		if (num36 < 0)
		{
			return null;
		}
		(double, double, double, double, double, double, double, nint) tuple4 = list[num36];
		nullable_1_0 = (tuple4.Item5, tuple4.Item6, tuple4.Item7);
		Class963.smethod_4584(tuple4.Rest.Item1);
		return (tuple4.Item1, tuple4.Item2, tuple4.Item3);
	}

	internal static int smethod_1933(List<(nint Ptr, double ChDist)> targets, long P_1)
	{
		Struct149 @struct = default(Struct149);
		@struct.list_1 = targets;
		@struct.@long = P_1;
		int num = smethod_1934(Class963.smethod_4582(3000L), ref @struct);
		if (num >= 0)
		{
			return smethod_1935(@struct.list_1[num].Ptr, num, ref @struct);
		}
		int num2 = smethod_1934(nint_0, ref @struct);
		if (num2 >= 0)
		{
			if (num2 > 0 && @struct.list_1[0].ChDist < @struct.list_1[num2].ChDist * 0.35)
			{
				if (nint_1 != @struct.list_1[0].Ptr)
				{
					nint_1 = @struct.list_1[0].Ptr;
					long_3 = @struct.@long;
				}
				if (@struct.@long - long_3 >= 350)
				{
					return smethod_1935(@struct.list_1[0].Ptr, 0, ref @struct);
				}
			}
			else
			{
				nint_1 = IntPtr.Zero;
			}
			return smethod_1935(nint_0, num2, ref @struct);
		}
		if (nint_0 != IntPtr.Zero && @struct.@long - long_2 <= 500)
		{
			return -1;
		}
		int num3 = @struct.list_1.FindIndex(((nint Ptr, double ChDist) t) => t.Ptr != nint_0);
		if (num3 >= 0)
		{
			return smethod_1935(@struct.list_1[num3].Ptr, num3, ref @struct);
		}
		return -1;
	}

	[CompilerGenerated]
	internal static int smethod_1934(nint P_0, ref Struct149 P_1)
	{
		if (P_0 != IntPtr.Zero)
		{
			return P_1.list_1.FindIndex(((nint Ptr, double ChDist) t) => t.Ptr == P_0);
		}
		return -1;
	}

	[CompilerGenerated]
	internal static int smethod_1935(nint P_0, int P_1, ref Struct149 P_2)
	{
		if (P_0 != nint_0)
		{
			nint_1 = IntPtr.Zero;
		}
		nint_0 = P_0;
		long_2 = P_2.@long;
		return P_1;
	}
}
