using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns2;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class432
{
	[CompilerGenerated]
	internal static class Class433
	{
		public static Action<bool> action_1;

		public static Action action;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class434
	{
		public static readonly Class434 class434 = new Class434();

		public static Func<Task?> func_1;

		internal async Task? method_1277()
		{
			await Task.Delay(250).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				ClientCore.smethod_630(-1);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class435
	{
		public CancellationToken cancellationToken;

		internal Task? method_1278()
		{
			return smethod_2085(cancellationToken);
		}

		internal Task? method_1279()
		{
			return smethod_2060(cancellationToken);
		}
	}

	internal static bool @bool;

	internal const int @int = 55;

	internal const float @float = 3f;

	internal static readonly object @object = new object();

	internal static volatile bool bool_0;

	internal static int int_0 = 40;

	internal static int int_1 = 40;

	internal static bool bool_1 = false;

	internal static bool bool_2 = true;

	internal static int int_2 = -1;

	internal static bool bool_3 = true;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static Task? task_0;

	internal static bool bool_4 = false;

	internal static double @double = 8.0;

	internal const double double_0 = 4.5;

	internal static double double_1 = 70.0;

	internal static bool bool_5 = false;

	internal static bool bool_6;

	internal static (double X, double Y, double Z, long TimestampTicks)? nullable_1;

	internal const double double_2 = 1.0;

	internal static readonly ConcurrentDictionary<(int X, int Y, int Z), DateTime> concurrentDictionary_2 = new ConcurrentDictionary<(int, int, int), DateTime>();

	internal static bool bool_7 = false;

	internal static Struct75 struct75;

	internal static Struct75 struct75_0;

	internal static long @long = 0L;

	internal static bool bool_8 = false;

	internal static long long_0 = 0L;

	internal static string @string = StringDecryptor.Decode_966();

	internal static string CardId = StringDecryptor.Decode_965();

	internal static long long_1 = 0L;

	internal const long long_2 = 50000000L;

	internal const int int_3 = 60;

	internal static double double_3 = 0.012;

	internal static bool bool_9;

	internal static bool bool_10;

	internal const double double_4 = 15.0;

	internal const double double_5 = 4.0;

	internal static readonly ConcurrentDictionary<(int, int, int), long> concurrentDictionary_2_0 = new ConcurrentDictionary<(int, int, int), long>();

	internal const long long_3 = 300L;

	internal static readonly (int A, int B)[] array = new(int, int)[12]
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

	internal static readonly int[][] array_0 = new int[6][]
	{
		new int[4] { 0, 1, 2, 3 },
		new int[4] { 4, 5, 6, 7 },
		new int[4] { 0, 1, 5, 4 },
		new int[4] { 1, 2, 6, 5 },
		new int[4] { 2, 3, 7, 6 },
		new int[4] { 3, 0, 4, 7 }
	};

	internal static Struct75 struct75_1;

	internal static long long_4;

	internal const long long_5 = 400L;

	internal static bool smethod_2051(out double P_0, out double P_1, out double P_2, out double P_3, out double P_4, out double P_5)
	{
		P_0 = (P_1 = (P_2 = (P_3 = (P_4 = (P_5 = 0.0)))));
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		P_0 = tuple.Value.Item1;
		P_1 = smethod_2066(tuple.Value.Item2);
		P_2 = tuple.Value.Item3;
		float num3;
		float num4;
		if (ClientCore.smethod_387() && ClientCore.smethod_388())
		{
			float? num = ClientCore.smethod_403();
			float? num2 = ClientCore.smethod_405();
			if (!num.HasValue || !num2.HasValue || !float.IsFinite(num.Value) || !float.IsFinite(num2.Value))
			{
				return false;
			}
			num3 = num.Value;
			num4 = num2.Value;
		}
		else
		{
			(float, float)? tuple2 = ClientCore.smethod_691();
			if (!tuple2.HasValue)
			{
				return false;
			}
			num3 = (float)(((double)tuple2.Value.Item1 + 180.0) * (Math.PI / 180.0));
			num4 = 0f - (float)((double)tuple2.Value.Item2 * (Math.PI / 180.0));
		}
		double num5 = Math.Cos(num4);
		P_3 = (0.0 - Math.Sin(num3)) * num5;
		P_4 = Math.Sin(num4);
		P_5 = (0.0 - Math.Cos(num3)) * num5;
		double num6 = Math.Sqrt(P_3 * P_3 + P_4 * P_4 + P_5 * P_5);
		if (num6 > 1E-06)
		{
			P_3 /= num6;
			P_4 /= num6;
			P_5 /= num6;
		}
		return true;
	}

	internal static bool smethod_2052(out Struct75 P_0)
	{
		P_0 = default(Struct75);
		Struct75? @struct = ClientCore.smethod_589();
		if (@struct.HasValue && @struct.Value.method_794())
		{
			Struct75 value = @struct.Value;
			int num = value.int_0;
			int num2 = value.int_1;
			int num3 = value.int_2;
			if (value.@int == 1)
			{
				num2--;
			}
			if (num == 0 && num2 == 0 && num3 == 0)
			{
				return false;
			}
			string text = (ClientCore.smethod_304() ? ClientCore.smethod_430(num, num2, num3) : null);
			if (text != null && (text.Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase) || text.Contains(StringDecryptor.Decode_1193(), StringComparison.OrdinalIgnoreCase)))
			{
				P_0 = new Struct75
				{
					@int = 0,
					@byte = 1,
					int_0 = num,
					int_1 = num2,
					int_2 = num3
				};
				smethod_2087(num, num2, num3);
				return true;
			}
			if (!string.IsNullOrEmpty(text))
			{
				smethod_2089(num, num2, num3);
				return false;
			}
			if (concurrentDictionary_2.ContainsKey((num, num2, num3)))
			{
				if (!smethod_2090(num, num2, num3))
				{
					P_0 = new Struct75
					{
						@int = 0,
						@byte = 1,
						int_0 = num,
						int_1 = num2,
						int_2 = num3
					};
					smethod_2087(num, num2, num3);
					return true;
				}
				smethod_2089(num, num2, num3);
			}
		}
		return false;
	}

	internal static bool smethod_2053(double P_0, double P_1, double P_2, out float P_3)
	{
		P_3 = float.MaxValue;
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		double num = tuple.Value.Item1;
		double num2 = smethod_2066(tuple.Value.Item2);
		double num3 = tuple.Value.Item3;
		double num4 = num - P_0;
		double num5 = P_1 - num2;
		double num6 = num3 - P_2;
		double num7 = Math.Sqrt(num4 * num4 + num6 * num6);
		double num8 = Math.Sqrt(num7 * num7 + num5 * num5);
		if (num8 < 0.1 || num8 > 6.0)
		{
			return false;
		}
		var (num9, num10) = AimCalculator.smethod_4256(num, num2, num3, P_0, P_1, P_2, ClientCore.smethod_823());
		float num13;
		float num14;
		if (ClientCore.smethod_387() && ClientCore.smethod_388())
		{
			float? num11 = ClientCore.smethod_403();
			float? num12 = ClientCore.smethod_405();
			if (!num11.HasValue || !num12.HasValue || !float.IsFinite(num11.Value) || !float.IsFinite(num12.Value))
			{
				return false;
			}
			num13 = num11.Value;
			num14 = num12.Value;
		}
		else
		{
			(float, float)? tuple3 = ClientCore.smethod_691();
			if (!tuple3.HasValue)
			{
				return false;
			}
			num13 = (float)(((double)tuple3.Value.Item1 + 180.0) * (Math.PI / 180.0));
			num14 = 0f - (float)((double)tuple3.Value.Item2 * (Math.PI / 180.0));
		}
		float num15 = AimCalculator.smethod_4271(num13 - num9);
		float num16 = num14 - num10;
		double num17 = Math.Sqrt(num15 * num15 + num16 * num16);
		P_3 = (float)(num17 * (180.0 / Math.PI));
		return true;
	}

	internal static bool smethod_2054(Struct75 P_0)
	{
		if (P_0.@int != 0)
		{
			return false;
		}
		if (smethod_2090(P_0.int_0, P_0.int_1, P_0.int_2))
		{
			smethod_2089(P_0.int_0, P_0.int_1, P_0.int_2);
			return false;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		double num = tuple.Value.Item1;
		double num2 = smethod_2066(tuple.Value.Item2);
		double num3 = tuple.Value.Item3;
		double num4 = (double)P_0.int_0 + 0.5;
		double num5 = (double)P_0.int_1 + 1.0;
		double num6 = (double)P_0.int_2 + 0.5;
		double num7 = num4 - num;
		double num8 = num5 - num2;
		double num9 = num6 - num3;
		if (num7 * num7 + num8 * num8 + num9 * num9 > 30.25)
		{
			return false;
		}
		if (smethod_2051(out var num10, out var num11, out var num12, out var num13, out var num14, out var num15) && smethod_2056(num10, num11, num12, num13, num14, num15, P_0.int_0, P_0.int_1, P_0.int_2, (double)P_0.int_0 + 1.0, (double)P_0.int_1 + 1.5, (double)P_0.int_2 + 1.0, 5.5, out var _))
		{
			return true;
		}
		if (smethod_2053(num4, num5, num6, out var num17))
		{
			return num17 <= 60f;
		}
		return false;
	}

	internal static bool smethod_2055(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, double P_9, double P_10, double P_11, out double P_12, out double P_13)
	{
		P_12 = double.MinValue;
		P_13 = double.MaxValue;
		if (Math.Abs(P_3) < 1E-09)
		{
			if (P_0 < P_6 || P_0 > P_9)
			{
				return false;
			}
		}
		else
		{
			double num = 1.0 / P_3;
			double num2 = (P_6 - P_0) * num;
			double num3 = (P_9 - P_0) * num;
			if (num2 > num3)
			{
				double num4 = num2;
				num2 = num3;
				num3 = num4;
			}
			if (num2 > P_12)
			{
				P_12 = num2;
			}
			if (num3 < P_13)
			{
				P_13 = num3;
			}
			if (P_12 > P_13 || P_13 < 0.0)
			{
				return false;
			}
		}
		if (Math.Abs(P_4) < 1E-09)
		{
			if (P_1 < P_7 || P_1 > P_10)
			{
				return false;
			}
		}
		else
		{
			double num5 = 1.0 / P_4;
			double num6 = (P_7 - P_1) * num5;
			double num7 = (P_10 - P_1) * num5;
			if (num6 > num7)
			{
				double num8 = num6;
				num6 = num7;
				num7 = num8;
			}
			if (num6 > P_12)
			{
				P_12 = num6;
			}
			if (num7 < P_13)
			{
				P_13 = num7;
			}
			if (P_12 > P_13 || P_13 < 0.0)
			{
				return false;
			}
		}
		if (Math.Abs(P_5) < 1E-09)
		{
			if (P_2 < P_8 || P_2 > P_11)
			{
				return false;
			}
		}
		else
		{
			double num9 = 1.0 / P_5;
			double num10 = (P_8 - P_2) * num9;
			double num11 = (P_11 - P_2) * num9;
			if (num10 > num11)
			{
				double num12 = num10;
				num10 = num11;
				num11 = num12;
			}
			if (num10 > P_12)
			{
				P_12 = num10;
			}
			if (num11 < P_13)
			{
				P_13 = num11;
			}
			if (P_12 > P_13 || P_13 < 0.0)
			{
				return false;
			}
		}
		if (P_12 < 0.0)
		{
			P_12 = 0.0;
		}
		return true;
	}

	internal static bool smethod_2056(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, double P_9, double P_10, double P_11, double P_12, out double P_13)
	{
		P_13 = 0.0;
		if (smethod_2055(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9, P_10, P_11, out var num, out var _) && num <= P_12)
		{
			P_13 = default!;
			return true;
		}
		return false;
	}

	internal static void smethod_2057()
	{
		if (bool_6)
		{
			bool_6 = false;
			if (!@bool)
			{
				TimerHelper.smethod_4208();
			}
		}
	}

	internal static async Task smethod_2058(double P_0, double P_1, double P_2, CancellationToken P_3)
	{
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		(float Pitch, float Yaw) tuple2 = TimerHelper.smethod_4204(tuple.Value.Item1, smethod_2066(tuple.Value.Item2), tuple.Value.Item3, P_0, P_1, P_2);
		float item = tuple2.Pitch;
		float item2 = tuple2.Yaw;
		bool flag = TimerHelper.smethod_4200(item, item2) > 3f;
		if (TimerHelper.smethod_4203(item, item2))
		{
			@bool = true;
			if (flag)
			{
				await Task.Delay(55, P_3).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static void smethod_2059()
	{
		if (@bool)
		{
			@bool = false;
			if (!bool_6)
			{
				TimerHelper.smethod_4208();
			}
		}
	}

	internal static async Task smethod_2060(CancellationToken P_0)
	{
		long num = Stopwatch.GetTimestamp();
		double num2 = Stopwatch.Frequency;
		while (!P_0.IsCancellationRequested && bool_0)
		{
			try
			{
				if (!bool_4 || !WindowManager.sproperty_12.method_2244() || (bool_3 && ThreadWorker.sproperty_11.method_2210()))
				{
					smethod_2057();
					await Task.Delay(16, P_0).ConfigureAwait(continueOnCapturedContext: false);
					num = Stopwatch.GetTimestamp();
					continue;
				}
				bool flag = smethod_2072() || smethod_2067();
				if (!flag)
				{
					smethod_2057();
					await Task.Delay(16, P_0).ConfigureAwait(continueOnCapturedContext: false);
					num = Stopwatch.GetTimestamp();
					continue;
				}
				bool num3 = smethod_2077();
				bool flag2 = !bool_2 && flag;
				if (!num3 && !bool_7 && !flag2)
				{
					smethod_2057();
					await Task.Delay(8, P_0).ConfigureAwait(continueOnCapturedContext: false);
					num = Stopwatch.GetTimestamp();
					continue;
				}
				long timestamp = Stopwatch.GetTimestamp();
				double num4 = (double)(timestamp - num) / num2;
				num = timestamp;
				if (num4 <= 0.0001 || num4 > 0.05)
				{
					num4 = 0.004;
				}
				if (smethod_2061(out var num5, out var num6, out var num7))
				{
					Class396.smethod_1903(0.1);
					smethod_2064(num5, num6, num7, (float)num4);
				}
				else
				{
					smethod_2057();
				}
				await Task.Delay(3, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				_ = ex2;
				await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static bool smethod_2061(out double P_0, out double P_1, out double P_2, bool P_3 = true)
	{
		P_0 = 0.0;
		P_1 = 0.0;
		P_2 = 0.0;
		bool flag = bool_7 && struct75.method_794();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		double num = smethod_2066(tuple.Value.Item2);
		float num5;
		if (smethod_2052(out var @struct) && !smethod_2062(@struct.int_1, num))
		{
			if (!smethod_2090(@struct.int_0, @struct.int_1, @struct.int_2))
			{
				smethod_2087(@struct.int_0, @struct.int_1, @struct.int_2);
				double num2 = (double)@struct.int_0 + 0.5;
				double num3 = (double)@struct.int_1 + 1.0;
				double num4 = (double)@struct.int_2 + 0.5;
				if (smethod_2063(num2, num3, num4, out num5))
				{
					if (P_3)
					{
						struct75 = default!;
						struct75_0 = default!;
					}
					P_0 = num2;
					P_1 = num3;
					P_2 = num4;
					return true;
				}
			}
			else
			{
				smethod_2089(@struct.int_0, @struct.int_1, @struct.int_2);
			}
		}
		if (flag)
		{
			if ((double)(Stopwatch.GetTimestamp() - @long) * 1000.0 / (double)Stopwatch.Frequency <= 250.0 && !smethod_2090(struct75.int_0, struct75.int_1, struct75.int_2) && smethod_2054(struct75))
			{
				double num6 = (double)struct75.int_0 + 0.5;
				double num7 = (double)struct75.int_1 + 1.0;
				double num8 = (double)struct75.int_2 + 0.5;
				if (smethod_2063(num6, num7, num8, out num5))
				{
					P_0 = num6;
					P_1 = num7;
					P_2 = num8;
					return true;
				}
			}
			else
			{
				smethod_2089(struct75.int_0, struct75.int_1, struct75.int_2);
				bool_7 = false;
				struct75 = default(Struct75);
				struct75_0 = default(Struct75);
			}
		}
		if (concurrentDictionary_2.Count > 0)
		{
			double num9 = double.MaxValue;
			(int, int, int)? tuple2 = null;
			DateTime utcNow = DateTime.UtcNow;
			foreach (KeyValuePair<(int, int, int), DateTime> item4 in concurrentDictionary_2)
			{
				item4.Deconstruct(out var key, out var value);
				(int, int, int) tuple3 = key;
				DateTime dateTime = value;
				if (tuple3.Item1 == 0 && tuple3.Item2 == 0 && tuple3.Item3 == 0)
				{
					concurrentDictionary_2.TryRemove(tuple3, out value);
				}
				else
				{
					if ((utcNow - dateTime).TotalSeconds > 10.0 || smethod_2062(tuple3.Item2, num))
					{
						continue;
					}
					if (smethod_2090(tuple3.Item1, tuple3.Item2, tuple3.Item3))
					{
						smethod_2089(tuple3.Item1, tuple3.Item2, tuple3.Item3);
						continue;
					}
					double num10 = (double)tuple3.Item1 + 0.5;
					double num11 = (double)tuple3.Item2 + 1.0;
					double num12 = (double)tuple3.Item3 + 0.5;
					if (smethod_2063(num10, num11, num12, out var num13) && (double)num13 < num9)
					{
						num9 = num13;
						tuple2 = tuple3;
					}
				}
			}
			if (tuple2.HasValue)
			{
				(int, int, int) value2 = tuple2.Value;
				int item = value2.Item1;
				int item2 = value2.Item2;
				int item3 = value2.Item3;
				P_0 = (double)item + 0.5;
				P_1 = (double)item2 + 1.0;
				P_2 = (double)item3 + 0.5;
				if (P_3 && (!bool_7 || !struct75.method_794()))
				{
					struct75_0 = (struct75 = new Struct75
					{
						@int = 0,
						@byte = 1,
						int_0 = item,
						int_1 = item2,
						int_2 = item3
					});
				}
				return true;
			}
		}
		(double, double, double, long)? tuple4 = nullable_1;
		if (tuple4.HasValue)
		{
			(double, double, double, long) valueOrDefault = tuple4.GetValueOrDefault();
			if ((double)(Stopwatch.GetTimestamp() - valueOrDefault.Item4) / (double)Stopwatch.Frequency <= 0.25)
			{
				int num14 = (int)Math.Floor(valueOrDefault.Item1);
				int num15 = (int)Math.Floor(valueOrDefault.Item2 - 1.0 + 0.1);
				int num16 = (int)Math.Floor(valueOrDefault.Item3);
				if (num14 == 0 && num15 == 0 && num16 == 0)
				{
					nullable_1 = null;
				}
				else if (!smethod_2090(num14, num15, num16))
				{
					var (num17, num18, num19, _) = valueOrDefault;
					if (smethod_2063(num17, num18, num19, out num5))
					{
						P_0 = num17;
						P_1 = num18;
						P_2 = num19;
						return true;
					}
				}
				else
				{
					smethod_2089(num14, num15, num16);
					nullable_1 = null;
				}
			}
			else
			{
				nullable_1 = null;
			}
		}
		return false;
	}

	internal static bool smethod_2062(int P_0, double P_1)
	{
		return (double)P_0 + 1.0 > P_1;
	}

	internal static bool smethod_2063(double P_0, double P_1, double P_2, out float P_3)
	{
		P_3 = float.MaxValue;
		if (!smethod_2053(P_0, P_1, P_2, out P_3))
		{
			return false;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		double num = (double)tuple.Value.Item1 - P_0;
		double num2 = smethod_2066(tuple.Value.Item2) - P_1;
		double num3 = (double)tuple.Value.Item3 - P_2;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (num4 < 0.1 || num4 > 4.5)
		{
			return false;
		}
		if (!(double_1 >= 359.0))
		{
			return (double)P_3 <= double_1 * 0.5;
		}
		return true;
	}

	internal static void smethod_2064(double P_0, double P_1, double P_2, float P_3)
	{
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		double num = tuple.Value.Item1;
		double num2 = smethod_2066(tuple.Value.Item2);
		double num3 = tuple.Value.Item3;
		float num4 = 35f / Math.Max(1f, (float)@double);
		float num5 = 1f - (float)Math.Exp((0f - P_3) * num4);
		if (bool_5)
		{
			if (!@bool)
			{
				(float Pitch, float Yaw) tuple2 = TimerHelper.smethod_4204(num, num2, num3, P_0, P_1, P_2);
				float item = tuple2.Pitch;
				float item2 = tuple2.Yaw;
				bool_6 = TimerHelper.smethod_4205(item, item2, 1f - MathF.Exp((0f - P_3) * 66f));
			}
			return;
		}
		int num6 = ClientCore.smethod_823();
		var (num7, num8) = AimCalculator.smethod_4256(num, num2, num3, P_0, P_1, P_2, num6);
		if (ClientCore.smethod_387() && ClientCore.smethod_388())
		{
			float? num9 = ClientCore.smethod_403();
			float? num10 = ClientCore.smethod_405();
			if (num9.HasValue && num10.HasValue && float.IsFinite(num9.Value) && float.IsFinite(num10.Value))
			{
				float num11 = AimCalculator.smethod_4271(num9.Value - num7);
				float num12 = num10.Value - num8;
				ClientCore.smethod_407(AimCalculator.smethod_4271(num9.Value - num11 * num5));
				float value = num10.Value - num12 * num5;
				value = ((num6 == 1 || num6 == 2) ? Math.Clamp(value, 0.05f, 3.0915928f) : Math.Clamp(value, -1.5393804f, 1.5393804f));
				ClientCore.smethod_409(value);
			}
			return;
		}
		(float, float)? tuple4 = ClientCore.smethod_691();
		if (tuple4.HasValue)
		{
			float num13 = (float)((double)tuple4.Value.Item1 * (Math.PI / 180.0));
			float num14 = 0f - (float)((double)tuple4.Value.Item2 * (Math.PI / 180.0));
			float num15 = AimCalculator.smethod_4271(num13 - num7);
			float num16 = num14 - num8;
			double num17 = (double)(0f - num15 * num5) * (180.0 / Math.PI);
			double num18 = (double)(num16 * num5) * (180.0 / Math.PI);
			int num19 = (int)Math.Round(num17 * 8.0);
			int num20 = (int)Math.Round(num18 * 8.0);
			if (num19 != 0 || num20 != 0)
			{
				MemoryPool.smethod_4015(1, num19, num20);
			}
		}
	}

	[SpecialName]
	public static bool smethod_2065()
	{
		return bool_0;
	}

	internal static double smethod_2066(double P_0)
	{
		double num = 1.62;
		return P_0 - num + 1.62;
	}

	internal static bool smethod_2067()
	{
		return Stopwatch.GetTimestamp() < long_0;
	}

	public static bool smethod_2068(bool P_0)
	{
		Class437 @class = Class437.smethod_2093();
		bool flag = @class.property_171 != StringDecryptor.Decode_275();
		bool flag2 = @class.property_171 == StringDecryptor.Decode_309();
		lock (@object)
		{
			int_0 = (int)Math.Round(1000.0 / (double)Math.Clamp(@class.property_168, 1, 40));
			int_1 = int_0;
			bool_1 = @class.property_170;
			bool_2 = @class.property_169;
			bool_3 = true;
			bool_4 = default!;
			@double = @class.property_172;
			double_1 = @class.property_173;
			bool_5 = flag2;
		}
		if (P_0)
		{
			ConcurrentQueue class2 = ConcurrentQueue.smethod_4625();
			string text = StringDecryptor.Decode_1194();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler.AppendFormatted(@class.property_168);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1195());
			class2.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
			return smethod_2069();
		}
		smethod_2070();
		return true;
	}

	public static bool smethod_2069()
	{
		lock (@object)
		{
			if (bool_0)
			{
				return true;
			}
			bool_0 = true;
			bool_7 = false;
			Class913.smethod_4218(ref cancellationTokenSource);
		}
		try
		{
			ThreadWorker.sproperty_11.method_2219();
			ThreadWorker.sproperty_11.method_2215(smethod_2074);
			ThreadWorker.sproperty_11.method_2214(smethod_2074);
			Class891.smethod_4185().method_2189();
			Class874.smethod_4086();
			_ = WindowManager.sproperty_12;
			ClientCore.smethod_453();
			HashHelper.smethod_2389(StringDecryptor.Decode_1194(), true);
			smethod_2075();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			task = Task.Run(() => smethod_2085(cancellationToken), cancellationToken);
			task_0 = Task.Run(() => smethod_2060(cancellationToken), cancellationToken);
			return true;
		}
		catch (Exception)
		{
			smethod_2070();
			return false;
		}
	}

	public static void smethod_2070()
	{
		smethod_2057();
		smethod_2059();
		lock (@object)
		{
			if (!bool_0)
			{
				return;
			}
			bool_0 = false;
			bool_7 = false;
			struct75 = default(Struct75);
			struct75_0 = default(Struct75);
			try
			{
				cancellationTokenSource?.Cancel();
				cancellationTokenSource?.Dispose();
				cancellationTokenSource = null;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1196(), 165, StringDecryptor.Decode_569());
			}
			task = null;
			task_0 = null;
			nullable_1 = null;
			bool_8 = false;
		}
		ThreadWorker.sproperty_11.method_2215(smethod_2074);
		HashHelper.smethod_2389(StringDecryptor.Decode_1194(), false);
		try
		{
			ClientCore.smethod_630(-1);
		}
		catch
		{
		}
		try
		{
			Class891.smethod_4185().method_2190();
		}
		catch
		{
		}
	}

	public static void smethod_2071()
	{
		smethod_2070();
	}

	public static bool smethod_2072()
	{
		if (smethod_2067())
		{
			return true;
		}
		int num = ClientCore.smethod_969();
		if (num < 0 || num > 8)
		{
			num = ClientCore.smethod_631();
		}
		if (int_2 >= 0 && int_2 <= 8 && num == int_2)
		{
			return true;
		}
		string text = ClientCore.smethod_656() ?? StringDecryptor.Decode_0();
		if (ClientCore.smethod_655())
		{
			if (string.IsNullOrEmpty(text) || text.Equals(StringDecryptor.Decode_1197(), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return text.Contains(StringDecryptor.Decode_244(), StringComparison.OrdinalIgnoreCase);
		}
		if (!string.IsNullOrEmpty(text) && !text.Equals(StringDecryptor.Decode_1197(), StringComparison.OrdinalIgnoreCase))
		{
			return text.Contains(StringDecryptor.Decode_244(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool smethod_2073()
	{
		if (!bool_0)
		{
			return false;
		}
		bool flag = smethod_2072();
		bool flag2 = (ClientCore.smethod_656() ?? StringDecryptor.Decode_0()).Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase) && int_2 >= 0 && int_2 <= 8;
		if (!flag && !smethod_2067() && !flag2)
		{
			return false;
		}
		if (bool_7 && struct75.method_794() && smethod_2054(struct75))
		{
			return true;
		}
		if (!smethod_2077() && !bool_7 && (bool_2 || !flag))
		{
			return false;
		}
		if (smethod_2052(out var @struct) && (!bool_1 || concurrentDictionary_2.ContainsKey((@struct.int_0, @struct.int_1, @struct.int_2))))
		{
			return true;
		}
		if (smethod_2061(out var _, out var _, out var _, false))
		{
			return true;
		}
		return false;
	}

	internal static void smethod_2074(bool P_0)
	{
		if (P_0 && bool_3 && bool_0)
		{
			bool_7 = false;
			struct75 = default(Struct75);
		}
	}

	internal static void smethod_2075()
	{
		try
		{
			Dictionary<string, string> dictionary = Class887.smethod_4178();
			if (dictionary.TryGetValue(StringDecryptor.Decode_85(), out string value) && !string.IsNullOrEmpty(value))
			{
				@string = value;
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_82(), out string value2) && !string.IsNullOrEmpty(value2))
			{
				CardId = value2;
			}
			long_1 = Stopwatch.GetTimestamp();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1196(), 263, StringDecryptor.Decode_1198());
		}
	}

	internal static void smethod_2076()
	{
		if ((Stopwatch.GetTimestamp() - long_1) * 10000000 / Stopwatch.Frequency >= 50000000)
		{
			smethod_2075();
		}
	}

	internal static bool smethod_2077()
	{
		Class874.smethod_4086();
		bool flag = Class879.smethod_4116(2);
		if (flag)
		{
			return true;
		}
		string text = @string;
		if (text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase))
		{
			return Class874.smethod_4079() || flag;
		}
		if (text.Equals(StringDecryptor.Decode_965(), StringComparison.OrdinalIgnoreCase))
		{
			if (!Class874.smethod_4077())
			{
				return Class879.smethod_4116(1);
			}
			return true;
		}
		return Class879.smethod_4117(text) || Class874.smethod_4079() || flag;
	}

	internal static async Task smethod_2078(int P_0, CancellationToken P_1)
	{
		if (P_0 < 0 || P_0 > 8)
		{
			return;
		}
		ClientCore.smethod_630(P_0);
		await MemoryPool.smethod_4018((P_0 + 1).ToString(), 20, P_1).ConfigureAwait(continueOnCapturedContext: false);
		long_0 = Stopwatch.GetTimestamp() + (long)(0.35 * (double)Stopwatch.Frequency);
		for (int i = 0; i < 10; i++)
		{
			if (P_1.IsCancellationRequested)
			{
				break;
			}
			int num = ClientCore.smethod_969();
			if (num < 0 || num > 8)
			{
				num = ClientCore.smethod_631();
			}
			if (num == P_0)
			{
				break;
			}
			await Task.Delay(10, P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		Task.Run(async delegate
		{
			await Task.Delay(250).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				ClientCore.smethod_630(-1);
			}
			catch
			{
			}
		});
	}

	internal static async Task smethod_2079(CancellationToken P_0)
	{
		await Task.Delay(60, P_0).ConfigureAwait(continueOnCapturedContext: false);
		await smethod_2078(int_2, P_0).ConfigureAwait(continueOnCapturedContext: false);
		@long = Stopwatch.GetTimestamp();
	}

	internal static bool? smethod_2080(Struct75 P_0)
	{
		List<(float, float, float)> list = ClientCore.smethod_203();
		if (list == null)
		{
			return null;
		}
		double num = (double)P_0.int_0 + 0.5;
		double num2 = (double)P_0.int_1 + 1.0;
		double num3 = (double)P_0.int_2 + 0.5;
		foreach (var item in list)
		{
			if (Math.Abs((double)item.Item1 - num) < 0.75 && Math.Abs((double)item.Item3 - num3) < 0.75 && (double)item.Item2 - num2 > -0.5 && (double)item.Item2 - num2 < 1.5)
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_2081(double P_0)
	{
		Class844.smethod_3959(P_0);
	}

	[SpecialName]
	internal static bool smethod_2082()
	{
		return MathUtility.semaphoreSlim.CurrentCount == 0;
	}

	internal static void smethod_2083()
	{
		if (smethod_2072() && !smethod_2082() && !ThreadWorker.sproperty_11.method_2210())
		{
			nuint num = 2882343476u;
			ProcessManager.smethod_4323(8u, 0, 0, 0u, num);
			MemoryPool.smethod_4015(8);
			smethod_2081(double_3);
			ProcessManager.smethod_4323(16u, 0, 0, 0u, num);
			MemoryPool.smethod_4015(16);
			string text = @string;
			if (!text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text))
			{
				MemoryPool.smethod_4018(text, 12);
			}
		}
	}

	internal static void smethod_2084()
	{
		if (!smethod_2082() && !ThreadWorker.sproperty_11.method_2210())
		{
			nuint num = 2882343476u;
			ProcessManager.smethod_4323(2u, 0, 0, 0u, num);
			MemoryPool.smethod_4015(2);
			smethod_2081(double_3);
			ProcessManager.smethod_4323(4u, 0, 0, 0u, num);
			MemoryPool.smethod_4015(4);
			string text = CardId;
			if (!text.Equals(StringDecryptor.Decode_965(), StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text))
			{
				MemoryPool.smethod_4018(text, 12);
			}
		}
	}

	internal static async Task smethod_2085(CancellationToken P_0)
	{
		long num = 0L;
		long num2 = 0L;
		double num3 = Stopwatch.Frequency;
		while (!P_0.IsCancellationRequested && bool_0)
		{
			try
			{
				int_2 = Class881.smethod_4127();
				if (!WindowManager.sproperty_12.method_2244() || Class726.smethod_3517())
				{
					bool_7 = false;
					struct75 = default(Struct75);
					await Task.Delay(25, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if ((bool_3 && ThreadWorker.sproperty_11.method_2210()) || smethod_2082())
				{
					bool_7 = false;
					struct75 = default(Struct75);
					await Task.Delay(smethod_2082() ? 10 : 25, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				smethod_2076();
				bool flag = smethod_2077();
				if (bool_2 && !flag)
				{
					bool_7 = false;
					struct75 = default(Struct75);
					struct75_0 = default(Struct75);
					nullable_1 = null;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (bool_7 && !smethod_2067() && (!struct75.method_794() || !smethod_2054(struct75)))
				{
					if (struct75.method_794())
					{
						struct75_0 = struct75;
					}
					bool_7 = false;
					struct75 = default(Struct75);
				}
				int num4 = ClientCore.smethod_969();
				if (num4 < 0 || num4 > 8)
				{
					ClientCore.smethod_631();
				}
				string text = ClientCore.smethod_656() ?? StringDecryptor.Decode_0();
				bool flag2 = smethod_2072();
				bool flag3 = !flag2 && text.Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase);
				if (smethod_2067())
				{
					flag2 = true;
					flag3 = false;
				}
				if (bool_8 && !flag2 && !smethod_2067())
				{
					bool_7 = false;
					struct75 = default(Struct75);
					struct75_0 = default(Struct75);
				}
				bool_8 = flag2;
				if (flag3 && !flag2 && int_2 < 0)
				{
					Class881.smethod_4133(StringDecryptor.Decode_1194(), StringDecryptor.Decode_3616());
				}
				if (flag3 && !flag2 && int_2 >= 0 && int_2 <= 8)
				{
					Struct75 @struct;
					bool flag4 = smethod_2052(out @struct) && @struct.method_794();
					if (flag4 && bool_1 && !concurrentDictionary_2.ContainsKey((@struct.int_0, @struct.int_1, @struct.int_2)))
					{
						flag4 = false;
					}
					if (flag4 && flag)
					{
						struct75 = default!;
						struct75_0 = default!;
						bool_7 = true;
						@long = Stopwatch.GetTimestamp();
						await smethod_2079(P_0).ConfigureAwait(continueOnCapturedContext: false);
						_ = int_2;
						flag2 = true;
						flag3 = false;
					}
					else if (flag)
					{
						Struct75? struct2 = ClientCore.smethod_589();
						if (struct2.HasValue && struct2.Value.method_794())
						{
							int num5 = struct2.Value.int_0;
							int num6 = struct2.Value.int_1;
							int num7 = struct2.Value.int_2;
							int num8 = num5;
							int num9 = num6;
							int num10 = num7;
							switch (struct2.Value.@byte)
							{
							case 0:
								num9--;
								break;
							case 1:
								num9++;
								break;
							case 2:
								num10--;
								break;
							case 3:
								num10++;
								break;
							case 4:
								num8--;
								break;
							case 5:
								num8++;
								break;
							default:
								num9++;
								break;
							}
							bool flag5 = false;
							int num11 = num8;
							int num12 = num9;
							int num13 = num10;
							if (smethod_2052(out var struct3) && struct3.method_794())
							{
								flag5 = true;
								num11 = struct3.int_0;
								num12 = struct3.int_1;
								num13 = struct3.int_2;
							}
							else if (concurrentDictionary_2.ContainsKey((num8, num9, num10)))
							{
								flag5 = true;
							}
							else if (ClientCore.smethod_304())
							{
								string text2 = ClientCore.smethod_430(num8, num9, num10);
								if (!string.IsNullOrEmpty(text2) && (text2.Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase) || text2.Contains(StringDecryptor.Decode_1193(), StringComparison.OrdinalIgnoreCase)))
								{
									flag5 = true;
								}
								else
								{
									string text3 = ClientCore.smethod_430(num5, num6, num7);
									if (!string.IsNullOrEmpty(text3) && (text3.Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase) || text3.Contains(StringDecryptor.Decode_1193(), StringComparison.OrdinalIgnoreCase)))
									{
										flag5 = true;
										num11 = num5;
										num12 = num6;
										num13 = num7;
									}
								}
							}
							if (flag5 && (num11 != 0 || num12 != 0 || num13 != 0))
							{
								smethod_2087(num11, num12, num13);
								struct75_0 = (struct75 = new Struct75
								{
									@int = 0,
									@byte = 1,
									int_0 = num11,
									int_1 = num12,
									int_2 = num13
								});
								nullable_1 = ((double)num11 + 0.5, (double)num12 + 1.0, (double)num13 + 0.5, Stopwatch.GetTimestamp());
								bool_7 = true;
								@long = Stopwatch.GetTimestamp();
								await smethod_2079(P_0).ConfigureAwait(continueOnCapturedContext: false);
								_ = int_2;
								flag2 = true;
								flag3 = false;
							}
						}
					}
				}
				bool flag6 = flag3 && int_2 >= 0 && int_2 <= 8;
				if (!flag2 && !smethod_2067() && !flag6)
				{
					bool_7 = false;
					struct75 = default(Struct75);
					struct75_0 = default(Struct75);
					await Task.Delay(15, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				Struct75 struct4 = default(Struct75);
				bool flag7 = false;
				if (flag2 || smethod_2067())
				{
					double num14 = (double)(Stopwatch.GetTimestamp() - @long) * 1000.0 / num3;
					if (smethod_2052(out var struct5) && struct5.method_794())
					{
						bool flag8 = true;
						if (bool_1)
						{
							(int, int, int) key = (struct5.int_0, struct5.int_1, struct5.int_2);
							if (!concurrentDictionary_2.TryGetValue(key, out var value) || (DateTime.UtcNow - value).TotalSeconds > 10.0)
							{
								flag8 = false;
							}
						}
						if (flag8 && (smethod_2054(struct5) || !bool_2 || flag))
						{
							smethod_2087(struct5.int_0, struct5.int_1, struct5.int_2);
							struct75 = struct5;
							struct75_0 = struct5;
							struct4 = struct5;
							bool_7 = true;
							@long = Stopwatch.GetTimestamp();
							flag7 = true;
						}
					}
					if (!flag7)
					{
						bool flag9 = bool_7 && num14 <= 250.0 && struct75.method_794() && !smethod_2090(struct75.int_0, struct75.int_1, struct75.int_2) && smethod_2054(struct75);
						if (flag9 && bool_1)
						{
							(int, int, int) key2 = (struct75.int_0, struct75.int_1, struct75.int_2);
							if (!concurrentDictionary_2.TryGetValue(key2, out var value2) || (DateTime.UtcNow - value2).TotalSeconds > 10.0)
							{
								flag9 = false;
							}
						}
						if (flag9)
						{
							struct4 = struct75;
							struct75_0 = struct75;
							bool_7 = true;
							flag7 = true;
						}
					}
					if (!flag7 && bool_7 && num14 <= 250.0 && struct75_0.method_794())
					{
						if (!smethod_2090(struct75_0.int_0, struct75_0.int_1, struct75_0.int_2))
						{
							bool flag10 = true;
							if (bool_1)
							{
								(int, int, int) key3 = (struct75_0.int_0, struct75_0.int_1, struct75_0.int_2);
								if (!concurrentDictionary_2.TryGetValue(key3, out var value3) || (DateTime.UtcNow - value3).TotalSeconds > 10.0)
								{
									flag10 = false;
								}
							}
							if (flag10 && smethod_2054(struct75_0))
							{
								struct75 = struct75_0;
								struct4 = struct75_0;
								bool_7 = true;
								@long = Stopwatch.GetTimestamp();
								flag7 = true;
							}
						}
						else
						{
							smethod_2089(struct75_0.int_0, struct75_0.int_1, struct75_0.int_2);
						}
					}
				}
				if (!flag7)
				{
					if (smethod_2067() && struct75.method_794())
					{
						struct4 = struct75;
						flag7 = true;
					}
					else
					{
						bool_7 = false;
						struct75 = default(Struct75);
						struct75_0 = default(Struct75);
						flag7 = false;
						smethod_2059();
					}
				}
				if (!(flag7 && flag2))
				{
					goto IL_0e48;
				}
				if (!smethod_2072())
				{
					bool_7 = false;
					bool_8 = false;
					continue;
				}
				long timestamp = Stopwatch.GetTimestamp();
				double num15 = (double)(timestamp - num) * 1000.0 / num3;
				bool flag11 = num15 >= (double)int_0;
				if (!flag11 && num15 >= 15.0 && (double)(timestamp - num2) * 1000.0 / num3 >= 4.0)
				{
					num2 = timestamp;
					bool? flag12 = smethod_2080(struct4);
					int num16;
					if (flag12.HasValue)
					{
						bool valueOrDefault = flag12 == true;
						num16 = ((valueOrDefault != bool_10) ? 1 : 0);
					}
					else
					{
						num16 = 0;
					}
					flag11 = (byte)num16 != 0;
				}
				if (!flag11)
				{
					goto IL_0e48;
				}
				if (!smethod_2072())
				{
					bool_7 = false;
					bool_8 = false;
					continue;
				}
				if (smethod_2090(struct4.int_0, struct4.int_1, struct4.int_2))
				{
					smethod_2089(struct4.int_0, struct4.int_1, struct4.int_2);
					bool_7 = false;
					struct75 = default(Struct75);
					struct75_0 = default(Struct75);
					continue;
				}
				bool num17 = bool_5;
				double_3 = Math.Clamp((double)int_0 * 0.25, 4.0, 12.0) / 1000.0;
				if (num17)
				{
					await smethod_2058((double)struct4.int_0 + 0.5, (double)struct4.int_1 + 1.0, (double)struct4.int_2 + 0.5, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				bool num18 = smethod_2080(struct4) ?? (bool_9 = !bool_9);
				if (num18)
				{
					smethod_2084();
				}
				else
				{
					smethod_2083();
					nullable_1 = ((double)struct4.int_0 + 0.5, (double)struct4.int_1 + 1.0, (double)struct4.int_2 + 0.5, Stopwatch.GetTimestamp());
				}
				bool_10 = num18;
				num = Stopwatch.GetTimestamp();
				@long = Stopwatch.GetTimestamp();
				goto IL_0e48;
				IL_0e48:
				await Task.Delay(1, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				_ = ex2;
				await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static void smethod_2086()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.BeginInvoke(new Action(smethod_2086));
		}
		else
		{
			smethod_2068(NotificationState.smethod_4609(StringDecryptor.Decode_118()));
		}
	}

	public static void smethod_2087(int P_0, int P_1, int P_2)
	{
		if (P_0 != 0 || P_1 != 0 || P_2 != 0)
		{
			concurrentDictionary_2[(P_0, P_1, P_2)] = DateTime.UtcNow;
		}
	}

	public static void smethod_2088(int P_0, int P_1, int P_2)
	{
		if (!bool_0 || (P_0 == 0 && P_1 == 0 && P_2 == 0))
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (tuple.HasValue)
		{
			double num = (double)P_0 + 0.5 - (double)tuple.Value.Item1;
			double num2 = (double)P_1 + 0.5 - (double)tuple.Value.Item2;
			double num3 = (double)P_2 + 0.5 - (double)tuple.Value.Item3;
			if (num * num + num2 * num2 + num3 * num3 <= 36.0)
			{
				concurrentDictionary_2[(P_0, P_1, P_2)] = DateTime.UtcNow;
			}
		}
	}

	public static void smethod_2089(int P_0, int P_1, int P_2)
	{
		concurrentDictionary_2.TryRemove((P_0, P_1, P_2), out var _);
		if (struct75.method_794() && struct75.int_0 == P_0 && struct75.int_1 == P_1 && struct75.int_2 == P_2)
		{
			struct75 = default(Struct75);
			bool_7 = false;
		}
		if (struct75_0.method_794() && struct75_0.int_0 == P_0 && struct75_0.int_1 == P_1 && struct75_0.int_2 == P_2)
		{
			struct75_0 = default(Struct75);
		}
		(double, double, double, long)? tuple = nullable_1;
		if (tuple.HasValue)
		{
			(double, double, double, long) valueOrDefault = tuple.GetValueOrDefault();
			double num = valueOrDefault.Item1 - ((double)P_0 + 0.5);
			double num2 = valueOrDefault.Item2 - ((double)P_1 + 1.0);
			double num3 = valueOrDefault.Item3 - ((double)P_2 + 0.5);
			if (num * num + num2 * num2 + num3 * num3 < 3.0)
			{
				nullable_1 = null;
			}
		}
	}

	public static bool smethod_2090(int P_0, int P_1, int P_2)
	{
		if (P_0 == 0 && P_1 == 0 && P_2 == 0)
		{
			return true;
		}
		(int, int, int) tuple = (P_0, P_1, P_2);
		if (ClientCore.smethod_434(new(int, int, int)[1] { tuple }).TryGetValue(tuple, out (string, ulong) value))
		{
			if (value.Item1 == null)
			{
				return false;
			}
			bool num = value.Item1.Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase) || value.Item1.Contains(StringDecryptor.Decode_1193(), StringComparison.OrdinalIgnoreCase);
			long tickCount = Environment.TickCount64;
			if (num)
			{
				concurrentDictionary_2_0[tuple] = tickCount;
				return false;
			}
			if (concurrentDictionary_2_0.TryGetValue(tuple, out var value2))
			{
				return tickCount - value2 >= 300;
			}
			return true;
		}
		if (ClientCore.smethod_304())
		{
			string text = ClientCore.smethod_430(P_0, P_1, P_2);
			if (!string.IsNullOrEmpty(text))
			{
				bool num2 = text.Contains(StringDecryptor.Decode_668(), StringComparison.OrdinalIgnoreCase) || text.Contains(StringDecryptor.Decode_1193(), StringComparison.OrdinalIgnoreCase);
				long tickCount2 = Environment.TickCount64;
				if (num2)
				{
					concurrentDictionary_2_0[(P_0, P_1, P_2)] = tickCount2;
					return false;
				}
				if (concurrentDictionary_2_0.TryGetValue((P_0, P_1, P_2), out var value3) && tickCount2 - value3 < 300)
				{
					return false;
				}
				if (!concurrentDictionary_2.ContainsKey((P_0, P_1, P_2)))
				{
					return true;
				}
			}
		}
		(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
		if (!tuple2.HasValue)
		{
			return false;
		}
		double num3 = 1.62;
		double num4 = tuple2.Value.Item1;
		double num5 = (double)tuple2.Value.Item2 - num3;
		double num6 = tuple2.Value.Item3;
		if (num4 + 0.25 > (double)P_0 && num4 - 0.25 < (double)P_0 + 1.0 && num5 + 1.75 > (double)P_1 && num5 + 0.1 < (double)P_1 + 1.0 && num6 + 0.25 > (double)P_2 && num6 - 0.25 < (double)P_2 + 1.0)
		{
			return true;
		}
		if (smethod_2051(out var num7, out var num8, out var num9, out var num10, out var num11, out var num12) && smethod_2055(num7, num8, num9, num10, num11, num12, (double)P_0 - 0.02, (double)P_1 - 0.02, (double)P_2 - 0.02, (double)P_0 + 1.02, (double)P_1 + 1.02, (double)P_2 + 1.02, out var num13, out var num14) && num13 < 6.0 && num14 > 0.0)
		{
			Struct75? @struct = ClientCore.smethod_589();
			if (ClientCore.smethod_587() || !@struct.HasValue || !@struct.Value.method_792())
			{
				if (@struct.HasValue && @struct.Value.@int == 1)
				{
					return false;
				}
				return true;
			}
			int num15 = @struct.Value.int_0;
			int num16 = @struct.Value.int_1;
			int num17 = @struct.Value.int_2;
			if ((num15 != P_0 || num16 != P_1 || num17 != P_2) && Math.Sqrt(((double)num15 + 0.5 - num7) * ((double)num15 + 0.5 - num7) + ((double)num16 + 0.5 - num8) * ((double)num16 + 0.5 - num8) + ((double)num17 + 0.5 - num9) * ((double)num17 + 0.5 - num9)) > num14 + 0.2)
			{
				return true;
			}
		}
		return false;
	}

	public static void smethod_2091(DirectRenderContext P_0)
	{
		if (!bool_0 || !WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown)
		{
			return;
		}
		Struct75 @struct = default(Struct75);
		bool flag = false;
		Struct75 struct2;
		if (bool_7 && struct75.method_794() && !smethod_2090(struct75.int_0, struct75.int_1, struct75.int_2))
		{
			@struct = struct75;
			flag = true;
		}
		else if (smethod_2072() && smethod_2052(out struct2) && struct2.method_794())
		{
			@struct = struct2;
			flag = true;
		}
		else if (struct75_0.method_794() && (double)(Stopwatch.GetTimestamp() - @long) * 1000.0 / (double)Stopwatch.Frequency < 400.0 && !smethod_2090(struct75_0.int_0, struct75_0.int_1, struct75_0.int_2))
		{
			@struct = struct75_0;
			flag = true;
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (flag && @struct.method_794())
		{
			struct75_1 = default!;
			long_4 = timestamp + Stopwatch.Frequency * 400 / 1000;
		}
		else if (struct75_1.method_794() && timestamp < long_4 && smethod_2072() && !smethod_2090(struct75_1.int_0, struct75_1.int_1, struct75_1.int_2))
		{
			@struct = struct75_1;
			flag = true;
			Struct75? struct3 = ClientCore.smethod_589();
			if (struct3.HasValue && struct3.GetValueOrDefault().@int == 1)
			{
				long_4 = timestamp + Stopwatch.Frequency * 400 / 1000;
			}
		}
		if (!flag || !@struct.method_794())
		{
			return;
		}
		Struct214? struct4 = Struct214.smethod_2375();
		if (!struct4.HasValue)
		{
			return;
		}
		Struct214 valueOrDefault = struct4.GetValueOrDefault();
		double num = valueOrDefault.double_4;
		double num2 = valueOrDefault.double_5;
		double double_ = valueOrDefault.double_6;
		double double_2 = valueOrDefault.double_7;
		int num3 = @struct.int_0;
		int num4 = @struct.int_1;
		int num5 = @struct.int_2;
		Span<(double, double, double)> span = stackalloc(double, double, double)[8]
		{
			(num3, num4, num5),
			((double)num3 + 1.0, num4, num5),
			((double)num3 + 1.0, num4, (double)num5 + 1.0),
			(num3, num4, (double)num5 + 1.0),
			(num3, (double)num4 + 1.0, num5),
			((double)num3 + 1.0, (double)num4 + 1.0, num5),
			((double)num3 + 1.0, (double)num4 + 1.0, (double)num5 + 1.0),
			(num3, (double)num4 + 1.0, (double)num5 + 1.0)
		};
		Span<(double, double, double)> span2 = stackalloc(double, double, double)[8];
		for (int i = 0; i < 8; i++)
		{
			span2[i] = valueOrDefault.method_1386(span[i].Item1, span[i].Item2, span[i].Item3);
		}
		List<(Point, Point)> list = new List<(Point, Point)>(12);
		(int, int)[] array = Class432.array;
		for (int j = 0; j < array.Length; j++)
		{
			(int, int) tuple = array[j];
			if (Class530.smethod_2374(span2[tuple.Item1], span2[tuple.Item2], double_, double_2, num2, num, valueOrDefault.double_2, valueOrDefault.double_3, out var item, out var item2))
			{
				list.Add((item, item2));
			}
		}
		Color4 color = new Color4(0.85f, 0.15f, 0.95f, 0.22f);
		Color4 color2 = new Color4(1f, 0.25f, 0.95f, 0.95f);
		Color4 color3 = new Color4(0.7f, 0.1f, 1f, 0.4f);
		int[][] array2 = array_0;
		foreach (int[] array3 in array2)
		{
			bool flag2 = true;
			Vector2[] array4 = new Vector2[4];
			for (int k = 0; k < 4; k++)
			{
				(double, double, double) tuple2 = span2[array3[k]];
				if (tuple2.Item3 < 0.05)
				{
					flag2 = false;
					break;
				}
				double num6 = 1.0 / tuple2.Item3;
				array4[k] = new Vector2((float)(double_ - tuple2.Item1 * num6 * num2), (float)(double_2 - tuple2.Item2 * num6 * num));
			}
			if (flag2)
			{
				P_0.FillPolygon(array4, color);
			}
		}
		foreach (var item4 in list)
		{
			Point item3 = item4.Item1;
			float x = (float)item3.X;
			item3 = item4.Item1;
			float y = (float)item3.Y;
			item3 = item4.Item2;
			float x2 = (float)item3.X;
			item3 = item4.Item2;
			P_0.DrawLine(x, y, x2, (float)item3.Y, color3, 4f);
			item3 = item4.Item1;
			float x3 = (float)item3.X;
			item3 = item4.Item1;
			float y2 = (float)item3.Y;
			item3 = item4.Item2;
			float x4 = (float)item3.X;
			item3 = item4.Item2;
			P_0.DrawLine(x3, y2, x4, (float)item3.Y, color2, 2f);
		}
	}
}
