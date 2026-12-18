using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns10;
using ns2;
using ns3;
using ns4;

namespace ns1;

internal static class Class500
{
	internal struct Struct203
	{
		public nint nint;

		public string @string;

		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;
	}

	internal struct Struct204
	{
		public double @double;

		public double double_0;

		public double double_1;

		public long @long;

		public double double_2;

		public double double_3;

		public double double_4;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class501
	{
		public static readonly Class501 class501 = new Class501();

		public static Func<bool> func_1;

		public static Func<Task?> func_1_0;

		internal bool method_1329()
		{
			return !TimerHelper.smethod_4209();
		}

		internal async Task? method_1330()
		{
			while (ClientCore.smethod_829(StringDecryptor.Decode_1257()))
			{
				await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
			}
			await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
			lock (object_0)
			{
				bool_4 = false;
				if (bool_5 && int_1 >= 0)
				{
					smethod_2290();
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class502
	{
		public CancellationToken cancellationToken;

		internal Task? method_1331()
		{
			return smethod_2287(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class503
	{
		public int @int;

		internal async Task? method_1332()
		{
			await Task.Delay(200).ConfigureAwait(continueOnCapturedContext: false);
			lock (object_0)
			{
				if (@int == int_3)
				{
					int_2 = -1;
					ClientCore.smethod_827(StringDecryptor.Decode_1257());
				}
			}
		}
	}

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static double @double = 5.3;

	internal static double double_0 = 360.0;

	internal static double double_1 = 8.0;

	internal static double double_2 = 12.0;

	internal static double double_3 = 47.0;

	internal static bool bool_0 = true;

	internal static bool bool_1 = false;

	internal static bool bool_2 = false;

	internal static bool bool_3 = false;

	internal const double double_4 = 0.05;

	internal const double double_5 = 0.2;

	internal const double double_6 = 1.7;

	internal const double double_7 = 0.4;

	internal const float @float = 10f;

	internal const int @int = 15;

	internal const long @long = 200L;

	internal const double double_8 = 0.25;

	internal const long long_0 = 100L;

	internal const string @string = "silentaura";

	internal const long long_1 = 350L;

	internal const long long_2 = 30L;

	internal const long long_3 = 150L;

	internal const int int_0 = 200;

	internal static readonly object object_0 = new object();

	internal static int int_1 = -1;

	internal static bool bool_4;

	internal static bool bool_5;

	internal static int int_2 = -1;

	internal static int int_3;

	internal const long long_4 = 250L;

	internal const long long_5 = 50L;

	internal static int int_4 = -1;

	internal static long long_6;

	internal static bool bool_6;

	[SpecialName]
	public static bool smethod_2282()
	{
		return @bool;
	}

	public static void smethod_2283(double P_0, double P_1, double P_2, double P_3, double P_4, bool P_5, bool P_6, bool P_7, bool P_8)
	{
		lock (@object)
		{
			@double = Math.Clamp(P_0, 1.0, 8.0);
			double_0 = Math.Clamp(P_1, 15.0, 360.0);
			double_1 = Math.Clamp(Math.Min(P_2, P_3), 1.0, 30.0);
			double_2 = Math.Clamp(Math.Max(P_2, P_3), 1.0, 30.0);
			double_3 = Math.Clamp(P_4, 0.0, 100.0);
			bool_0 = P_5;
			bool_1 = P_6;
			bool_2 = P_7;
			bool_3 = P_8;
		}
		if (@bool)
		{
			smethod_2286();
		}
	}

	public static void smethod_2284()
	{
		smethod_2286();
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1256(), true);
		if (!@bool)
		{
			@bool = true;
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Task.Run(() => smethod_2287(cancellationToken));
		}
	}

	public static void smethod_2285()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
		TimerHelper.smethod_4208();
		if (int_1 >= 0)
		{
			SpinWait.SpinUntil(() => !TimerHelper.smethod_4209(), 50);
		}
		smethod_2289();
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1256(), StringDecryptor.Decode_0());
	}

	internal static void smethod_2286()
	{
		double value;
		lock (@object)
		{
			value = @double;
		}
		ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
		string text = StringDecryptor.Decode_1256();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
		defaultInterpolatedStringHandler.AppendFormatted(value, StringDecryptor.Decode_1048());
		@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal static async Task smethod_2287(CancellationToken P_0)
	{
		bool flag = false;
		long num = Stopwatch.GetTimestamp();
		long num2 = 0L;
		double num3 = double.MinValue;
		Dictionary<nint, Struct204> motion = new Dictionary<nint, Struct204>();
		Dictionary<nint, (bool Visible, long Ms)> sight = new Dictionary<nint, (bool, long)>();
		nint num4 = IntPtr.Zero;
		Struct203? @struct = null;
		(double X, double Y, double Z) tuple = default((double, double, double));
		long num5 = 0L;
		long num6 = 0L;
		long num7 = 0L;
		bool flag2 = false;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
				long timestamp = Stopwatch.GetTimestamp();
				float num8 = (float)((double)(timestamp - num) / (double)Stopwatch.Frequency);
				num = timestamp;
				if (num8 <= 0.0001f || num8 > 0.05f)
				{
					num8 = 0.005f;
				}
				double num9;
				double num10;
				double num11;
				double num12;
				double num13;
				bool flag3;
				bool flag4;
				bool flag5;
				bool flag6;
				lock (@object)
				{
					num9 = @double;
					num10 = double_0;
					num11 = double_1;
					num12 = double_2;
					num13 = double_3;
					flag3 = bool_0;
					flag4 = bool_1;
					flag5 = bool_2;
					flag6 = bool_3;
				}
				long num14 = Environment.TickCount64 - num7;
				if (!flag6 || num14 > 350 || (flag2 && (!TimerHelper.smethod_4209() || num14 > 150)))
				{
					smethod_2289();
				}
				double num15 = (double)timestamp / (double)Stopwatch.Frequency;
				if (smethod_2297())
				{
					num3 = num15;
				}
				bool flag7 = WindowManager.sproperty_12.method_2244() && !ThreadWorker.sproperty_11.method_2210() && !Class726.smethod_3517() && DisposableResource.sproperty_14.method_2281() == 1 && (!flag4 || smethod_2294());
				bool flag8 = flag7 && (!flag3 || num15 - num3 <= 0.4);
				flag2 = !flag7;
				(double, double, double) eye = default((double, double, double));
				Struct203? struct2 = (flag8 ? smethod_2292(num9, num10, flag5, motion, sight, num4, out eye) : ((Struct203?)null));
				long tickCount = Environment.TickCount64;
				if (struct2.HasValue && num4 != IntPtr.Zero && struct2.Value.nint != num4 && @struct.HasValue && tickCount - num5 <= 200)
				{
					struct2 = null;
				}
				if (!struct2.HasValue)
				{
					if (flag8 && @struct.HasValue && tickCount - num5 <= 200)
					{
						struct2 = default!;
						eye = tuple;
						goto IL_037c;
					}
					if (flag)
					{
						TimerHelper.smethod_4208();
						flag = false;
					}
					num4 = IntPtr.Zero;
					@struct = null;
					continue;
				}
				@struct = struct2;
				tuple = eye;
				num5 = tickCount;
				goto IL_037c;
				IL_037c:
				Struct203 value = struct2.Value;
				if (value.nint != num4)
				{
					num4 = value.nint;
				}
				Class963.smethod_4584(value.nint);
				(float Pitch, float Yaw) tuple2 = TimerHelper.smethod_4204(eye.Item1, eye.Item2, eye.Item3, value.@double, value.double_0, value.double_1);
				float item = tuple2.Pitch;
				float item2 = tuple2.Yaw;
				float num16 = (float)(6.0 + 114.0 * (1.0 - num13 / 100.0));
				float num17 = 1f - MathF.Exp((0f - num16) * num8);
				bool flag9 = default!;
				flag = TimerHelper.smethod_4205(item, item2, num17);
				if (flag)
				{
					if (!flag9)
					{
						num6 = tickCount;
					}
					num7 = tickCount;
					if (flag6 && tickCount - num6 >= (TimerHelper.smethod_4209() ? 30 : 150))
					{
						smethod_2288(P_0);
					}
				}
				bool flag10 = Class843.smethod_3938() || Class843.smethod_3935();
				if (flag && !flag10 && tickCount >= num2 && TimerHelper.smethod_4200(item, item2) <= 10f)
				{
					double num18 = num11 + Random.Shared.NextDouble() * (num12 - num11);
					num2 = tickCount + (long)(Class844.smethod_3957(num18) * 1000.0);
					await smethod_2296(P_0).ConfigureAwait(continueOnCapturedContext: false);
					Class963.smethod_4577(value.nint);
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
		if (flag)
		{
			TimerHelper.smethod_4208();
		}
	}

	internal static void smethod_2288(CancellationToken P_0)
	{
		lock (object_0)
		{
			if (!@bool || P_0.IsCancellationRequested)
			{
				return;
			}
			bool_5 = false;
			if (int_1 < 0 && !ClientCore.smethod_829(StringDecryptor.Decode_1257()))
			{
				int num = ((int_2 >= 0) ? int_2 : ClientCore.smethod_823());
				if ((num == 0 || num == 2) ? true : false)
				{
					int_2 = -1;
					int_3++;
					int_1 = default!;
					ClientCore.smethod_826(StringDecryptor.Decode_1257(), 1);
					ClientCore.smethod_825(1);
				}
			}
		}
	}

	internal static void smethod_2289()
	{
		lock (object_0)
		{
			if (int_1 < 0)
			{
				return;
			}
			bool_5 = true;
			if (!ClientCore.smethod_829(StringDecryptor.Decode_1257()))
			{
				smethod_2290();
				return;
			}
			if (bool_4)
			{
				return;
			}
			bool_4 = true;
		}
		Task.Run(async delegate
		{
			while (ClientCore.smethod_829(StringDecryptor.Decode_1257()))
			{
				await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
			}
			await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
			lock (object_0)
			{
				bool_4 = false;
				if (bool_5 && int_1 >= 0)
				{
					smethod_2290();
				}
			}
		});
	}

	internal static void smethod_2290()
	{
		int num = int_1;
		int_1 = -1;
		bool_5 = false;
		int_2 = default!;
		int @int = ++int_3;
		ClientCore.smethod_826(StringDecryptor.Decode_1257(), (byte)num);
		ClientCore.smethod_825((byte)num);
		Task.Run(async delegate
		{
			await Task.Delay(200).ConfigureAwait(continueOnCapturedContext: false);
			lock (object_0)
			{
				if (@int == int_3)
				{
					int_2 = -1;
					ClientCore.smethod_827(StringDecryptor.Decode_1257());
				}
			}
		});
	}

	internal static (double Vx, double Vy, double Vz) smethod_2291(Dictionary<nint, Struct204> motion, nint P_1, double P_2, double P_3, double P_4, long P_5)
	{
		if (!motion.TryGetValue(P_1, out var value))
		{
			motion[P_1] = new Struct204
			{
				@double = P_2,
				double_0 = P_3,
				double_1 = P_4,
				@long = P_5
			};
			return (Vx: 0.0, Vy: 0.0, Vz: 0.0);
		}
		if (P_2 != value.@double || P_3 != value.double_0 || P_4 != value.double_1)
		{
			double num = (double)Math.Max(P_5 - value.@long, 1L) / 1000.0;
			double value2 = (P_2 - value.@double) / num;
			double value3 = (P_3 - value.double_0) / num;
			double value4 = (P_4 - value.double_1) / num;
			if (num > 0.5 || Math.Abs(value2) > 30.0 || Math.Abs(value3) > 30.0 || Math.Abs(value4) > 30.0)
			{
				value2 = (value3 = (value4 = 0.0));
			}
			value = (motion[P_1] = new Struct204
			{
				@double = P_2,
				double_0 = P_3,
				double_1 = P_4,
				@long = P_5,
				double_2 = value2,
				double_3 = value3,
				double_4 = value4
			});
		}
		if (P_5 - value.@long <= 250)
		{
			return (Vx: value.double_2, Vy: value.double_3, Vz: value.double_4);
		}
		return (Vx: 0.0, Vy: 0.0, Vz: 0.0);
	}

	internal static Struct203? smethod_2292(double P_0, double P_1, bool P_2, Dictionary<nint, Struct204> motion, Dictionary<nint, (bool Visible, long Ms)> sight, nint P_5, out (double X, double Y, double Z) eye)
	{
		eye = default((double, double, double));
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		(float, float)? tuple2 = ClientCore.smethod_691();
		if (!tuple.HasValue || !tuple2.HasValue)
		{
			return null;
		}
		double num = 1.62;
		eye = (X: tuple.Value.Item1, Y: (double)tuple.Value.Item2 - num + 1.62, Z: tuple.Value.Item3);
		List<(float, float, float, nint, string)> item = Class964.smethod_4589(tuple.Value.Item4, StringDecryptor.Decode_1257()).Entities;
		if (item == null || item.Count == 0)
		{
			return null;
		}
		nint num2 = Class953.sproperty_16.method_2350();
		long tickCount = Environment.TickCount64;
		Struct203? @struct = null;
		Struct203? struct2 = null;
		double num3 = double.MaxValue;
		foreach (var item8 in item)
		{
			if (item8.Item4 == IntPtr.Zero || item8.Item4 == num2 || Class964.smethod_4586(item8.Item4, item8.Item5))
			{
				continue;
			}
			(double Vx, double Vy, double Vz) tuple3 = smethod_2291(motion, item8.Item4, item8.Item1, item8.Item2, item8.Item3, tickCount);
			double item2 = tuple3.Vx;
			double item3 = tuple3.Vy;
			double item4 = tuple3.Vz;
			double num4 = (double)item8.Item2 - num + item3 * 0.05;
			double num5 = (double)item8.Item1 + item2 * 0.05;
			(double W, double H) tuple4 = Class964.smethod_4590(item8.Item4);
			double item5 = tuple4.W;
			double item6 = tuple4.H;
			double num6 = Math.Min(0.2, item6 * 0.25);
			double num7 = Math.Max(num6, item6 - 0.10000000000000009);
			double num8 = Math.Clamp(eye.Y, num4 + num6, num4 + num7);
			double num9 = (double)item8.Item3 + item4 * 0.05;
			double num10 = num5 - eye.X;
			double num11 = num8 - eye.Y;
			double num12 = num9 - eye.Z;
			double num13 = Math.Sqrt(num10 * num10 + num11 * num11 + num12 * num12);
			if (num13 - Math.Max(0.0, item5 - 0.6) * 0.5 > P_0)
			{
				continue;
			}
			(float Pitch, float Yaw) tuple5 = TimerHelper.smethod_4204(eye.X, eye.Y, eye.Z, num5, num8, num9);
			float item7 = tuple5.Pitch;
			double num14 = AimCalculator.smethod_4269(tuple5.Yaw - tuple2.Value.Item1);
			double num15 = item7 - tuple2.Value.Item2;
			double num16 = Math.Sqrt(num14 * num14 + num15 * num15);
			if (!(num16 > P_1 * 0.5) && (P_2 || smethod_2293(sight, item8.Item4, eye, (X: num5, Y: num8, Z: num9), tickCount)))
			{
				Struct203 value = new Struct203
				{
					nint = item8.Item4,
					@string = (item8.Item5 ?? StringDecryptor.Decode_490()),
					@double = num5,
					double_0 = num8,
					double_1 = num9,
					double_2 = num13,
					double_3 = Math.Sqrt(item2 * item2 + item4 * item4)
				};
				if (item8.Item4 == P_5)
				{
					struct2 = value;
				}
				if (num16 < num3)
				{
					num3 = num16;
					@struct = value;
				}
			}
		}
		if (motion.Count > 256)
		{
			motion.Clear();
		}
		if (sight.Count > 256)
		{
			sight.Clear();
		}
		return struct2 ?? @struct;
	}

	internal static bool smethod_2293(Dictionary<nint, (bool Visible, long Ms)> sight, nint P_1, (double X, double Y, double Z) from, (double X, double Y, double Z) to, long P_4)
	{
		if (sight.TryGetValue(P_1, out (bool, long) value) && P_4 - value.Item2 < 100)
		{
			return value.Item1;
		}
		double num = to.X - from.X;
		double num2 = to.Y - from.Y;
		double num3 = to.Z - from.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
		(int, int, int) tuple = ((int)Math.Floor(to.X), (int)Math.Floor(to.Y), (int)Math.Floor(to.Z));
		for (double num5 = 0.25; num5 < num4; num5 += 0.25)
		{
			double num6 = num5 / num4;
			(int, int, int) tuple2 = ((int)Math.Floor(from.X + num * num6), (int)Math.Floor(from.Y + num2 * num6), (int)Math.Floor(from.Z + num3 * num6));
			(int, int, int) tuple3 = tuple2;
			(int, int, int) tuple4 = tuple;
			if (tuple3.Item1 != tuple4.Item1 || tuple3.Item2 != tuple4.Item2 || tuple3.Item3 != tuple4.Item3)
			{
				hashSet.Add(tuple2);
			}
		}
		bool flag = true;
		if (hashSet.Count > 0)
		{
			foreach (var (_, tuple7) in ClientCore.smethod_434(hashSet))
			{
				if (tuple7.Item1 != null && !ClientCore.smethod_447(tuple7.Item1))
				{
					flag = false;
					break;
				}
			}
		}
		sight[P_1] = (flag, P_4);
		return flag;
	}

	internal static bool smethod_2294()
	{
		int num = ClientCore.smethod_969();
		long tickCount = Environment.TickCount64;
		if (num != int_4 || tickCount - long_6 >= 50)
		{
			int_4 = default!;
			long_6 = tickCount;
			bool_6 = smethod_2295(Class1001.smethod_4655());
		}
		return bool_6;
	}

	internal static bool smethod_2295(string P_0)
	{
		if (!P_0.Contains(StringDecryptor.Decode_578()) && !P_0.Contains(StringDecryptor.Decode_721()) && !P_0.Contains(StringDecryptor.Decode_722()))
		{
			if (P_0.Contains(StringDecryptor.Decode_574()))
			{
				return !P_0.Contains(StringDecryptor.Decode_573());
			}
			return false;
		}
		return true;
	}

	internal static Task smethod_2296(CancellationToken P_0)
	{
		MemoryPool.smethod_4015(2);
		Class844.smethod_3959(0.015);
		MemoryPool.smethod_4015(4);
		return Task.CompletedTask;
	}

	internal static bool smethod_2297()
	{
		Class874.smethod_4086();
		if (!Class874.smethod_4077())
		{
			return Class879.smethod_4116(1);
		}
		return true;
	}

	internal static void smethod_2298()
	{
		Class504 @class = Class504.smethod_2299();
		smethod_2283(@class.property_239, @class.property_240, @class.property_241.method_2637(), @class.property_241.method_2639(), @class.property_242, @class.property_243, @class.property_244, @class.property_245, @class.property_246);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1257()))
		{
			smethod_2284();
		}
		else
		{
			smethod_2285();
		}
	}
}
