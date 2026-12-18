using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns2;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class444
{
	[CompilerGenerated]
	internal sealed class Class445
	{
		public CancellationToken cancellationToken;

		internal Task? method_1282()
		{
			return smethod_2121(cancellationToken);
		}
	}

	internal static volatile bool @bool;

	internal static bool bool_0 = true;

	internal const int @int = 0;

	internal const int int_0 = 1;

	internal const int int_1 = 2;

	internal static int int_2 = 0;

	internal static int int_3 = 100;

	internal static int int_4 = 500;

	internal static int int_5 = 100;

	internal static double @double = 3.0;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal const float @float = 1.5f;

	internal const float float_0 = 0.03f;

	internal const float float_1 = 0.92f;

	internal const int int_6 = 60;

	internal const double double_0 = 1.0;

	internal const double double_1 = 0.72;

	internal const int int_7 = 1500;

	internal const int int_8 = 150;

	internal const int int_9 = 60;

	internal const int int_10 = 100;

	internal const int int_11 = 60;

	internal const int int_12 = 800;

	internal const int int_13 = 50;

	internal const int int_14 = 90;

	internal const int int_15 = 120;

	[SpecialName]
	public static bool smethod_2118()
	{
		return @bool;
	}

	public static void smethod_2119(bool P_0)
	{
		smethod_2120(P_0, bool_0, int_3, int_4, int_5, @double, int_2);
	}

	public static void smethod_2120(bool P_0, bool P_1, int P_2, int P_3, int P_4, double P_5, int P_6)
	{
		bool_0 = P_1;
		int_3 = Math.Clamp(P_2, 0, 1000);
		int_4 = Math.Clamp(P_3, 0, 3000);
		int_5 = Math.Clamp(P_4, 0, 100);
		@double = Math.Clamp(P_5, 0.0, 8.0);
		int_2 = Math.Clamp(P_6, 0, 2);
		if (P_0 && !@bool)
		{
			@bool = true;
			cancellationTokenSource = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			Task.Run(() => smethod_2121(cancellationToken), cancellationToken);
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			cancellationTokenSource?.Cancel();
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = null;
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1201(), P_0);
		if (P_0)
		{
			ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
			string text = StringDecryptor.Decode_1201();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(@double, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1202());
			@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	internal static async Task smethod_2121(CancellationToken P_0)
	{
		bool flag = false;
		long num = Class963.smethod_4583();
		long num2 = 0L;
		nint num3 = IntPtr.Zero;
		long num4 = 0L;
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
				bool flag2 = Class879.smethod_4116(1);
				bool flag3 = flag2 && !flag;
				flag = flag2;
				if (ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517() || !WindowManager.sproperty_12.method_2244())
				{
					num3 = IntPtr.Zero;
					continue;
				}
				if (flag3)
				{
					Class963.smethod_4579();
				}
				long num5 = Class963.smethod_4583();
				if (num5 != num)
				{
					num = num5;
					nint num6 = Class963.smethod_4581();
					bool flag4 = int_5 >= 100 || Random.Shared.Next(100) < int_5;
					num3 = ((num6 != IntPtr.Zero && flag4 && !Class440.smethod_2098()) ? num6 : IntPtr.Zero);
					num4 = num5;
				}
				if (num3 == IntPtr.Zero)
				{
					continue;
				}
				if (Class440.smethod_2098())
				{
					num3 = IntPtr.Zero;
					continue;
				}
				long tickCount = Environment.TickCount64;
				if (tickCount - num4 > 1500)
				{
					num3 = IntPtr.Zero;
				}
				else
				{
					if (tickCount - num4 < int_3 || tickCount - num2 < int_4)
					{
						continue;
					}
					(double, double, double, double, double, double, double)? tuple = smethod_2130(num3);
					if (tuple.HasValue)
					{
						if (!(tuple.GetValueOrDefault().Item7 < Math.Max(1.0, @double)))
						{
							nint num7 = num3;
							num3 = IntPtr.Zero;
							if (await smethod_2122(num7, P_0).ConfigureAwait(continueOnCapturedContext: false))
							{
								num2 = Environment.TickCount64;
							}
							num = Class963.smethod_4583();
						}
					}
					else
					{
						num3 = IntPtr.Zero;
					}
					continue;
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				_ = ex2;
				await Task.Delay(500, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static async Task<bool> smethod_2122(nint P_0, CancellationToken P_1)
	{
		int num = Class881.smethod_4125();
		if (num < 0)
		{
			Class881.smethod_4133(StringDecryptor.Decode_1201(), StringDecryptor.Decode_3438());
			return false;
		}
		int num2 = ClientCore.smethod_969();
		if (num2 < 0 || num2 > 8)
		{
			num2 = ClientCore.smethod_631();
		}
		if (num2 == num)
		{
			return false;
		}
		Class843.smethod_3942(true);
		Class396.smethod_1903(1.2);
		(float Yaw, float Pitch)? tuple = null;
		bool result;
		try
		{
			ClientCore.smethod_630(num);
			await MemoryPool.smethod_4018((num + 1).ToString(), 15, P_1).ConfigureAwait(continueOnCapturedContext: false);
			long num3 = Environment.TickCount64 + 150;
			while (true)
			{
				int num4 = ClientCore.smethod_969();
				if (num4 < 0 || num4 == num || Environment.TickCount64 >= num3)
				{
					break;
				}
				await Task.Delay(5, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			int num5 = ClientCore.smethod_969();
			long num6;
			bool flag;
			(float Pitch, float Yaw, int Ticks)? tuple2;
			if (num5 >= 0 && num5 != num)
			{
				result = false;
			}
			else
			{
				num6 = Environment.TickCount64 + 60;
				int num7 = int_2;
				flag = num7 == 0;
				tuple2 = null;
				if (num7 == 2)
				{
					goto IL_0482;
				}
				tuple2 = smethod_2131(P_0);
				if (tuple2.HasValue)
				{
					if (flag)
					{
						await smethod_2123(tuple2.Value.Pitch, tuple2.Value.Yaw, P_1).ConfigureAwait(continueOnCapturedContext: false);
					}
					else
					{
						tuple = smethod_2125();
						if (tuple.HasValue)
						{
							(float, float) valueOrDefault = tuple.GetValueOrDefault();
							(float, float)? tuple3 = smethod_2127(tuple2.Value.Pitch, tuple2.Value.Yaw);
							if (tuple3.HasValue)
							{
								(float, float) valueOrDefault2 = tuple3.GetValueOrDefault();
								await smethod_2124(valueOrDefault, valueOrDefault2, 90, P_1).ConfigureAwait(continueOnCapturedContext: false);
								await Task.Delay(50, P_1).ConfigureAwait(continueOnCapturedContext: false);
								goto IL_0482;
							}
						}
						tuple = null;
					}
					goto IL_0482;
				}
				result = false;
			}
			goto end_IL_00dd;
			IL_0482:
			long num8 = num6 - Environment.TickCount64;
			if (num8 > 0)
			{
				await Task.Delay((int)num8, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (flag && tuple2.HasValue)
			{
				(float, float, int) valueOrDefault3 = tuple2.GetValueOrDefault();
				TimerHelper.smethod_4203(valueOrDefault3.Item1, valueOrDefault3.Item2);
			}
			else if (tuple.HasValue && tuple2.HasValue)
			{
				(float, float, int) valueOrDefault4 = tuple2.GetValueOrDefault();
				smethod_2128(valueOrDefault4.Item1, valueOrDefault4.Item2);
			}
			await smethod_2129(P_1).ConfigureAwait(continueOnCapturedContext: false);
			if (tuple2.HasValue)
			{
				(float, float, int) valueOrDefault5 = tuple2.GetValueOrDefault();
				if (flag)
				{
					TimerHelper.smethod_4203(valueOrDefault5.Item1, valueOrDefault5.Item2);
				}
				else if (tuple.HasValue)
				{
					smethod_2128(valueOrDefault5.Item1, valueOrDefault5.Item2);
				}
				await Task.Delay(50, P_1).ConfigureAwait(continueOnCapturedContext: false);
				if (flag)
				{
					TimerHelper.smethod_4208();
				}
			}
			if (tuple.HasValue)
			{
				(float, float) valueOrDefault6 = tuple.GetValueOrDefault();
				if (tuple2.HasValue)
				{
					(float, float, int) valueOrDefault7 = tuple2.GetValueOrDefault();
					(float, float)? tuple3 = smethod_2127(valueOrDefault7.Item1, valueOrDefault7.Item2);
					if (tuple3.HasValue)
					{
						(float, float) valueOrDefault8 = tuple3.GetValueOrDefault();
						await smethod_2124(valueOrDefault8, valueOrDefault6, 120, P_1).ConfigureAwait(continueOnCapturedContext: false);
						tuple = null;
					}
				}
			}
			int millisecondsDelay;
			if (tuple2.HasValue)
			{
				millisecondsDelay = Math.Min(800, tuple2.GetValueOrDefault().Ticks * 50 + 100);
			}
			else
			{
				(double, double, double, double, double, double, double)? tuple4 = smethod_2130(P_0);
				millisecondsDelay = ((!tuple4.HasValue) ? 800 : Math.Min(800, (int)Math.Ceiling(tuple4.GetValueOrDefault().Item7 / 1.5) * 50 + 100));
			}
			await Task.Delay(millisecondsDelay, P_1).ConfigureAwait(continueOnCapturedContext: false);
			result = true;
			end_IL_00dd:;
		}
		finally
		{
			TimerHelper.smethod_4208();
			if (tuple.HasValue)
			{
				(float, float) valueOrDefault9 = tuple.GetValueOrDefault();
				try
				{
					smethod_2126(valueOrDefault9);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3619(), 233, StringDecryptor.Decode_3620());
				}
			}
			try
			{
				if (num2 >= 0 && num2 <= 8)
				{
					ClientCore.smethod_630(num2);
					await MemoryPool.smethod_4018((num2 + 1).ToString(), 15, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					await Task.Delay(30, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3619(), 243, StringDecryptor.Decode_3620());
			}
			finally
			{
				try
				{
					ClientCore.smethod_630(-1);
				}
				catch (Exception ex3)
				{
					MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3619(), 246, StringDecryptor.Decode_3620());
				}
				Class843.smethod_3942(false);
			}
		}
		return result;
	}

	internal static async Task smethod_2123(float P_0, float P_1, CancellationToken P_2)
	{
		uint num = ClientCore.smethod_942();
		if (!TimerHelper.smethod_4203(P_0, P_1))
		{
			return;
		}
		long num2 = Environment.TickCount64 + 100;
		while (Environment.TickCount64 < num2)
		{
			await Task.Delay(5, P_2).ConfigureAwait(continueOnCapturedContext: false);
			TimerHelper.smethod_4203(P_0, P_1);
			if (TimerHelper.smethod_4209() && ClientCore.smethod_942() != num)
			{
				break;
			}
		}
	}

	internal static async Task smethod_2124((float Yaw, float Pitch) from, (float Yaw, float Pitch) to, int P_2, CancellationToken P_3)
	{
		double num = Math.IEEERemainder(to.Yaw - from.Yaw, Math.PI * 2.0);
		double num2 = to.Pitch - from.Pitch;
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			double num3 = Math.Min(1.0, stopwatch.Elapsed.TotalMilliseconds / (double)Math.Max(1, P_2));
			double num4 = 1.0 - Math.Pow(1.0 - num3, 3.0);
			smethod_2126((Yaw: (float)((double)from.Yaw + num * num4), Pitch: (float)((double)from.Pitch + num2 * num4)));
			if (num3 >= 1.0)
			{
				break;
			}
			await Task.Delay(4, P_3).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static (float Yaw, float Pitch)? smethod_2125()
	{
		return Class962.smethod_4574();
	}

	internal static void smethod_2126((float Yaw, float Pitch) view)
	{
		Class962.smethod_4575(view);
	}

	internal static (float Yaw, float Pitch)? smethod_2127(float P_0, float P_1)
	{
		return Class962.smethod_4576(P_0, P_1);
	}

	internal static bool smethod_2128(float P_0, float P_1)
	{
		(float, float)? tuple = smethod_2127(P_0, P_1);
		if (tuple.HasValue)
		{
			(float, float) valueOrDefault = tuple.GetValueOrDefault();
			smethod_2126(valueOrDefault);
			return true;
		}
		return false;
	}

	internal static async Task smethod_2129(CancellationToken P_0)
	{
		string text = Struct359.smethod_3927(StringDecryptor.Decode_85());
		if (string.IsNullOrEmpty(text) || text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase))
		{
			MemoryPool.smethod_4015(8);
			try
			{
				await Task.Delay(60, P_0).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			finally
			{
				MemoryPool.smethod_4015(16);
			}
		}
		await MemoryPool.smethod_4018(text, 60, P_0).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static (double Ex, double Ey, double Ez, double Tx, double Ty, double Tz, double Dist)? smethod_2130(nint P_0)
	{
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return null;
		}
		double num = 1.62;
		double num2 = tuple.Value.Item1;
		double num3 = (double)tuple.Value.Item2 - num + 1.62;
		double num4 = tuple.Value.Item3;
		foreach (var item in Class964.smethod_4589(tuple.Value.Item4, StringDecryptor.Decode_1203()).Entities)
		{
			if (item.Ptr == P_0)
			{
				if (Class964.smethod_4586(item.Ptr, item.Name))
				{
					return null;
				}
				double num5 = item.X;
				double num6 = (double)item.Y - num + 1.62 - 0.72;
				double num7 = item.Z;
				double num8 = num5 - num2;
				double num9 = num6 - num3;
				double num10 = num7 - num4;
				return (num2, num3, num4, num5, num6, num7, Math.Sqrt(num8 * num8 + num9 * num9 + num10 * num10));
			}
		}
		return null;
	}

	internal static (float Pitch, float Yaw, int Ticks)? smethod_2131(nint P_0)
	{
		(double, double, double, double, double, double, double)? tuple = smethod_2130(P_0);
		if (tuple.HasValue)
		{
			(double, double, double, double, double, double, double) valueOrDefault = tuple.GetValueOrDefault();
			if (!(valueOrDefault.Item7 < 1.0))
			{
				(float, float, float) tuple2 = default((float, float, float));
				if (bool_0)
				{
					foreach (ClientCore.Struct28 item in ClientCore.smethod_196())
					{
						if (item.method_338() == P_0)
						{
							tuple2 = (item.method_348(), item.method_350(), item.method_352());
							break;
						}
					}
				}
				double num = valueOrDefault.Item4;
				double num2 = valueOrDefault.Item5;
				double num3 = valueOrDefault.Item6;
				(float, float, int)? result = null;
				for (int i = 0; i < 2; i++)
				{
					(float, float, int)? tuple3 = smethod_2132(valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3, num, num2, num3);
					if (!tuple3.HasValue)
					{
						return result;
					}
					result = tuple3;
					if (!bool_0)
					{
						break;
					}
					num = valueOrDefault.Item4 + (double)(tuple2.Item1 * (float)tuple3.Value.Item3);
					num2 = valueOrDefault.Item5 + (double)(Math.Max(0f, tuple2.Item2) * (float)tuple3.Value.Item3);
					num3 = valueOrDefault.Item6 + (double)(tuple2.Item3 * (float)tuple3.Value.Item3);
				}
				return result;
			}
		}
		return null;
	}

	internal static (float Pitch, float Yaw, int Ticks)? smethod_2132(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5)
	{
		double num = P_3 - P_0;
		double num2 = P_5 - P_2;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		float item = (float)(Math.Atan2(0.0 - num, num2) * (180.0 / Math.PI));
		double num4 = P_4 - P_1;
		float item2 = 0f;
		int item3 = 0;
		double num5 = double.MaxValue;
		for (float num6 = -60f; num6 <= 60f; num6 += 0.5f)
		{
			double num7 = (double)num6 * Math.PI / 180.0;
			double num8 = 1.5 * Math.Cos(num7);
			double num9 = -1.5 * Math.Sin(num7);
			double num10 = 0.0;
			double num11 = 0.0;
			for (int i = 1; i <= 60; i++)
			{
				double num12 = num10 + num8;
				double num13 = num11 + num9;
				if (num12 >= num3)
				{
					double num14 = (num3 - num10) / Math.Max(1E-06, num8);
					double num15 = Math.Abs(num11 + (num13 - num11) * num14 - num4);
					if (num15 < num5)
					{
						num5 = num15;
						item2 = num6;
						item3 = i;
					}
					break;
				}
				num10 = num12;
				num11 = num13;
				num8 *= 0.9200000166893005;
				num9 = num9 * 0.9200000166893005 - 0.029999999329447746;
				if (num8 < 0.01)
				{
					break;
				}
			}
		}
		if (num5 > 1.0)
		{
			return null;
		}
		return (item2, item, item3);
	}

	internal static void smethod_2133()
	{
		Class446 @class = Class446.smethod_2134();
		smethod_2120(NotificationState.smethod_4609(StringDecryptor.Decode_1203()), @class.property_185, @class.property_189, @class.property_190, @class.property_187, @class.property_188, @class.property_186);
	}
}
