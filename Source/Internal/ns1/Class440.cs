using System;
using System.Collections.Generic;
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

internal static class Class440
{
	[CompilerGenerated]
	internal sealed class Class441
	{
		public CancellationToken cancellationToken;

		internal Task? method_1280()
		{
			return smethod_2103(cancellationToken);
		}

		internal Task? method_1281()
		{
			return smethod_2105(cancellationToken);
		}
	}

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static volatile bool bool_0;

	internal static volatile bool bool_1;

	internal static long @long = -4611686018427387904L;

	internal const long long_0 = 800L;

	internal static double @double = 1.5;

	internal static bool bool_2 = true;

	internal static Class881.Enum45 enum45 = Class881.Enum45.enum45;

	internal static bool bool_3 = true;

	internal static int @int = 100;

	internal static string @string = StringDecryptor.Decode_965();

	internal static double double_0 = 10.0;

	internal static double double_1 = 15.0;

	internal static ResourceRegistry? class175;

	internal static bool bool_4 = false;

	internal static double double_2 = 8.0;

	internal static double double_3 = 4.5;

	internal static double double_4 = 90.0;

	internal static bool bool_5 = false;

	internal static Task? task;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task_0;

	internal static double double_5;

	internal static int int_0;

	internal const double double_6 = 3.0;

	internal const double double_7 = 3.0;

	internal const int int_1 = 120;

	internal const double double_8 = 0.05;

	internal static double double_9 = double.MinValue;

	internal const float @float = 3f;

	internal const int int_2 = 80;

	[SpecialName]
	public static bool smethod_2095()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_2096()
	{
		return bool_0;
	}

	[SpecialName]
	public static bool smethod_2097()
	{
		return bool_1;
	}

	public static bool smethod_2098()
	{
		if (bool_0 || Environment.TickCount64 - @long < 800)
		{
			return true;
		}
		return (ClientCore.smethod_656() ?? StringDecryptor.Decode_0()).Contains(StringDecryptor.Decode_721(), StringComparison.OrdinalIgnoreCase);
	}

	public static bool smethod_2099(bool P_0, ResourceRegistry? P_1 = null)
	{
		Class442 @class = Class442.smethod_2116();
		bool flag = @class.property_180 == StringDecryptor.Decode_309();
		lock (@object)
		{
			@double = @class.property_175;
			bool_2 = @class.property_178 != StringDecryptor.Decode_275();
			string property_ = @class.property_178;
			Class881.Enum45 @enum = ((property_ == StringDecryptor.Decode_278()) ? Class881.Enum45.enum45_0 : ((property_ == StringDecryptor.Decode_282()) ? Class881.Enum45.enum45_1 : Class881.Enum45.enum45));
			enum45 = @enum;
			bool_3 = @class.property_179;
			@int = @class.property_176;
			string text = Struct359.smethod_3927(StringDecryptor.Decode_84());
			@string = (string.IsNullOrWhiteSpace(text) ? StringDecryptor.Decode_965() : text);
			double num = @class.property_177.method_2637();
			double num2 = @class.property_177.method_2639();
			double_0 = default!;
			double_1 = num2;
			if (P_1 != null)
			{
				class175 = P_1;
			}
			bool_4 = @class.property_180 != StringDecryptor.Decode_275();
			double_2 = @class.property_181;
			double_3 = @class.property_182;
			double_4 = @class.property_183;
			bool_5 = default!;
		}
		if (!flag)
		{
			TimerHelper.smethod_4208();
		}
		if (P_0)
		{
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1199(), string.Empty);
			return smethod_2100();
		}
		smethod_2101();
		return true;
	}

	public static bool smethod_2100()
	{
		lock (@object)
		{
			if (@bool)
			{
				return true;
			}
			@bool = true;
			Class913.smethod_4218(ref cancellationTokenSource);
		}
		try
		{
			ThreadWorker.sproperty_11.method_2219();
			Class891.smethod_4185().method_2189();
			_ = WindowManager.sproperty_12;
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			task_0 = Task.Run(() => smethod_2103(cancellationToken), cancellationToken);
			task = Task.Run(() => smethod_2105(cancellationToken), cancellationToken);
			return true;
		}
		catch (Exception)
		{
			smethod_2101();
			return false;
		}
	}

	public static void smethod_2101()
	{
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			@bool = false;
			try
			{
				cancellationTokenSource?.Cancel();
				cancellationTokenSource?.Dispose();
				cancellationTokenSource = null;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1200(), 150, StringDecryptor.Decode_569());
			}
			task_0 = null;
			task = null;
		}
		try
		{
			Class891.smethod_4185().method_2190();
		}
		catch
		{
		}
		try
		{
			ClientCore.smethod_630(-1);
		}
		catch
		{
		}
		bool_0 = false;
		bool_1 = false;
		Interlocked.Exchange(ref int_0, 0);
	}

	public static void smethod_2102()
	{
		smethod_2101();
	}

	internal static async Task smethod_2103(CancellationToken P_0)
	{
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		int num3 = -1;
		bool flag2 = false;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				if (!WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517())
				{
					if (flag2)
					{
						bool_0 = false;
						await smethod_2104(num3, bool_3).ConfigureAwait(continueOnCapturedContext: false);
						flag2 = false;
						num3 = -1;
					}
					flag = false;
					continue;
				}
				(float, float, float, nint)? tuple = ClientCore.smethod_690();
				if (!tuple.HasValue)
				{
					if (flag2)
					{
						bool_0 = false;
						await smethod_2104(num3, bool_3).ConfigureAwait(continueOnCapturedContext: false);
						flag2 = false;
						num3 = -1;
					}
					flag = false;
					continue;
				}
				(float, float)? tuple2 = smethod_2108();
				if (!tuple2.HasValue)
				{
					continue;
				}
				var (num4, num5) = tuple2.Value;
				if (!flag)
				{
					num = num4;
					num2 = num4;
					flag = true;
					continue;
				}
				bool num6 = num5 > -0.1f && num5 <= 0.01f && Math.Abs(num4 - num) < 0.001f;
				num = num4;
				if (num6 || num4 > num2)
				{
					num2 = num4;
				}
				float num7 = num2 - num4;
				double num8;
				bool flag3;
				Class881.Enum45 @enum;
				bool flag4;
				int num9;
				string text;
				double num10;
				double num11;
				lock (@object)
				{
					num8 = @double;
					flag3 = bool_2;
					@enum = enum45;
					flag4 = bool_3;
					num9 = @int;
					text = @string;
					num10 = double_0;
					num11 = double_1;
				}
				if (!(bool_1 = num5 < -0.1f && (double)num7 >= num8))
				{
					bool_1 = false;
					if (flag2)
					{
						bool_0 = false;
						await smethod_2104(num3, flag4).ConfigureAwait(continueOnCapturedContext: false);
						flag2 = false;
						num3 = -1;
					}
					continue;
				}
				(float, float)? tuple4 = ClientCore.smethod_691();
				if (!tuple4.HasValue)
				{
					continue;
				}
				List<(float, float, float, nint, string)> item = Class964.smethod_4589(tuple.Value.Item4, StringDecryptor.Decode_268()).Entities;
				if (item == null || item.Count == 0)
				{
					if (flag2)
					{
						bool_0 = false;
						await smethod_2104(num3, flag4).ConfigureAwait(continueOnCapturedContext: false);
						flag2 = false;
						num3 = -1;
					}
					continue;
				}
				double num12 = 1.62;
				double num13 = tuple.Value.Item1;
				double num14 = (double)tuple.Value.Item2 - num12 + 1.62;
				double num15 = tuple.Value.Item3;
				bool flag5;
				double num16;
				lock (@object)
				{
					flag5 = bool_5;
					num16 = double_4;
				}
				double num17 = (double)tuple4.Value.Item1 * (Math.PI / 180.0);
				double num18 = (double)tuple4.Value.Item2 * (Math.PI / 180.0);
				double num19 = (0.0 - Math.Sin(num17)) * Math.Cos(num18);
				double num20 = 0.0 - Math.Sin(num18);
				double num21 = Math.Cos(num17) * Math.Cos(num18);
				bool flag6 = Class891.smethod_4185().method_2185();
				bool flag7 = false;
				(nint Ptr, double X, double Y, double Z) target = default((nint, double, double, double));
				double num22 = double.MaxValue;
				double num23 = 3.0 + Math.Min(6.0, (double)Math.Abs(num5) * 3.0) + 0.5;
				bool flag8 = false;
				foreach (var item5 in item)
				{
					if (Class964.smethod_4586(item5.Item4, item5.Item5))
					{
						continue;
					}
					double num24 = (double)item5.Item2 - num12;
					(double W, double H) tuple5 = Class964.smethod_4590(item5.Item4);
					double item2 = tuple5.W;
					double item3 = tuple5.H;
					double num25 = item2 * 0.5;
					double num26 = (double)item5.Item1 - num25;
					double num27 = (double)item5.Item1 + num25;
					double num28 = num24;
					double num29 = num24 + item3;
					double num30 = (double)item5.Item3 - num25;
					double num31 = (double)item5.Item3 + num25;
					double num32 = Math.Clamp(num13, num26, num27) - num13;
					double num33 = Math.Clamp(num14, num28, num29) - num14;
					double num34 = Math.Clamp(num15, num30, num31) - num15;
					double num35 = Math.Sqrt(num32 * num32 + num33 * num33 + num34 * num34);
					if (num35 > num23)
					{
						continue;
					}
					double num36 = Math.Clamp(num14, num24 + Math.Min(0.2, item3 * 0.25), num24 + Math.Max(0.2, item3 - 0.1));
					(float Pitch, float Yaw) tuple6 = TimerHelper.smethod_4204(num13, num14, num15, item5.Item1, num36, item5.Item3);
					float item4 = tuple6.Pitch;
					double num37 = AimCalculator.smethod_4269(tuple6.Yaw - tuple4.Value.Item1);
					double num38 = item4 - tuple4.Value.Item2;
					double num39 = Math.Sqrt(num37 * num37 + num38 * num38);
					if (flag5)
					{
						if (!smethod_2106(num39, num16))
						{
							continue;
						}
					}
					else if (!flag6 && !smethod_2109(num13, num14, num15, num19, num20, num21, num26 - 0.1, num28 - 0.1, num30 - 0.1, num27 + 0.1, num29 + 0.1, num31 + 0.1, num23 + 0.5))
					{
						continue;
					}
					flag8 = true;
					if (!(num35 > 3.0) && !(num39 >= num22))
					{
						num22 = num39;
						flag7 = true;
						target = (Ptr: item5.Item4, X: item5.Item1, Y: num36, Z: item5.Item3);
					}
				}
				if (!flag7 && !flag8)
				{
					if (flag2)
					{
						bool_0 = false;
						await smethod_2104(num3, flag4).ConfigureAwait(continueOnCapturedContext: false);
						flag2 = false;
						num3 = -1;
					}
					continue;
				}
				int num40 = ClientCore.smethod_969();
				if (num40 < 0 || num40 > 8)
				{
					num40 = ClientCore.smethod_631();
				}
				string text2 = ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_839();
				int num41 = Class881.smethod_4129(@enum);
				bool flag9 = ((@enum != Class881.Enum45.enum45) ? (num40 == num41) : (text2.Contains(StringDecryptor.Decode_721()) || num40 == num41));
				if (!flag9 && flag3 && num41 < 0)
				{
					string text3 = StringDecryptor.Decode_1199();
					string text4;
					if (@enum != Class881.Enum45.enum45)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
						defaultInterpolatedStringHandler.AppendFormatted(@enum);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3618());
						text4 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						text4 = StringDecryptor.Decode_721();
					}
					Class881.smethod_4133(text3, text4);
					continue;
				}
				if (!flag9 && flag3)
				{
					if (!flag2)
					{
						num3 = num40;
					}
					ClientCore.smethod_630(num41);
					await MemoryPool.smethod_4018((num41 + 1).ToString(), 15, P_0).ConfigureAwait(continueOnCapturedContext: false);
					long num42 = Environment.TickCount64 + 120;
					while (Environment.TickCount64 < num42 && !smethod_2112(@enum))
					{
						await Task.Delay(2, P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
					double_9 = smethod_2114();
					flag2 = true;
					bool_0 = true;
				}
				else if (flag9 && !flag2)
				{
					flag2 = true;
					bool_0 = true;
				}
				if (!flag7 || smethod_2114() - double_9 < 0.05)
				{
					continue;
				}
				double num43 = Class844.smethod_3957(num10 + Random.Shared.NextDouble() * (num11 - num10));
				double num44 = smethod_2114();
				if (num44 - double_5 >= num43 && (num9 >= 100 || Random.Shared.Next(0, 100) < num9))
				{
					double_5 = num44;
					@long = Environment.TickCount64;
					Class843.smethod_3942(true);
					Class843.smethod_3949();
					bool flag10;
					lock (@object)
					{
						flag10 = bool_5;
					}
					bool flag11 = flag10;
					if (flag11)
					{
						flag11 = await smethod_2107(target, num13, num14, num15, P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
					bool flag12 = flag11;
					try
					{
						if (text == StringDecryptor.Decode_965())
						{
							MemoryPool.smethod_4015(2);
							Class844.smethod_3959(Class844.smethod_3958(num43));
							MemoryPool.smethod_4015(4);
						}
						else if (!(text == StringDecryptor.Decode_966()))
						{
							await MemoryPool.smethod_4018(text, 15, P_0).ConfigureAwait(continueOnCapturedContext: false);
						}
						else
						{
							MemoryPool.smethod_4015(8);
							Class844.smethod_3959(Class844.smethod_3958(num43));
							MemoryPool.smethod_4015(16);
						}
					}
					finally
					{
						if (flag12)
						{
							TimerHelper.smethod_4207();
						}
					}
					Class843.smethod_3942(false);
				}
				text = null;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
		bool_0 = false;
		if (flag2)
		{
			await smethod_2104(num3, bool_3).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static async Task smethod_2104(int P_0, bool P_1)
	{
		bool_0 = false;
		Class843.smethod_3942(false);
		Class396.smethod_1903(0.2);
		try
		{
			if (P_1 && P_0 >= 0 && P_0 <= 8)
			{
				ClientCore.smethod_630(P_0);
				await MemoryPool.smethod_4018((P_0 + 1).ToString(), 15, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				await Task.Delay(30, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1200(), 472, StringDecryptor.Decode_3617());
		}
		finally
		{
			try
			{
				ClientCore.smethod_630(-1);
			}
			catch
			{
			}
		}
	}

	internal static async Task smethod_2105(CancellationToken P_0)
	{
		long num = Stopwatch.GetTimestamp();
		bool flag = false;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				bool flag2;
				double num2;
				double num3;
				double num4;
				Class881.Enum45 @enum;
				bool flag3;
				lock (@object)
				{
					flag2 = bool_4;
					num2 = double_2;
					num3 = double_3;
					num4 = double_4;
					@enum = enum45;
					flag3 = bool_5;
				}
				if (!flag2 || !ClientCore.smethod_387() || !ClientCore.smethod_388() || !WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517() || !smethod_2112(@enum))
				{
					if (flag)
					{
						TimerHelper.smethod_4208();
						flag = false;
					}
					await Task.Delay(16, P_0).ConfigureAwait(continueOnCapturedContext: false);
					num = Stopwatch.GetTimestamp();
					continue;
				}
				long timestamp = Stopwatch.GetTimestamp();
				float num5 = (float)((double)(timestamp - num) / (double)Stopwatch.Frequency);
				num = timestamp;
				if (num5 <= 0.0001f || num5 > 0.05f)
				{
					num5 = 0.004f;
				}
				float num11;
				float num12;
				(double, double, double) point2;
				if (flag3)
				{
					if (smethod_2113(num3, num4, out float _, out float _, out (double, double, double) point) && smethod_2111(out var num8, out var num9, out var num10))
					{
						(float Pitch, float Yaw) tuple = TimerHelper.smethod_4204(num8, num9, num10, point.Item1, point.Item2, point.Item3);
						float item = tuple.Pitch;
						float item2 = tuple.Yaw;
						flag = TimerHelper.smethod_4205(item, item2, 1f - MathF.Exp((0f - num5) * 66f));
					}
					else if (flag)
					{
						TimerHelper.smethod_4208();
						flag = false;
					}
				}
				else if (smethod_2113(num3, num4, out num11, out num12, out point2))
				{
					Class396.smethod_1903(0.1);
					float? num13 = ClientCore.smethod_403();
					float? num14 = ClientCore.smethod_405();
					if (num13.HasValue && num14.HasValue && float.IsFinite(num13.Value) && float.IsFinite(num14.Value))
					{
						float num15 = 35f / Math.Max(1f, (float)num2);
						float num16 = 1f - (float)Math.Exp((0f - num5) * num15);
						int num17 = ClientCore.smethod_823();
						float value = num14.Value + (num12 - num14.Value) * num16;
						value = ((num17 == 1 || num17 == 2) ? Math.Clamp(value, 0.05f, 3.0915928f) : Math.Clamp(value, -1.5393804f, 1.5393804f));
						ClientCore.smethod_407(AimCalculator.smethod_4271(num13.Value + AimCalculator.smethod_4271(num11 - num13.Value) * num16));
						ClientCore.smethod_409(value);
					}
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
				try
				{
					await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
					goto end_IL_03d4;
				}
				catch
				{
				}
				break;
				end_IL_03d4:;
			}
		}
		if (flag)
		{
			TimerHelper.smethod_4208();
		}
	}

	internal static bool smethod_2106(double P_0, double P_1)
	{
		if (!(P_1 >= 359.0))
		{
			return P_0 <= P_1 * 0.5;
		}
		return true;
	}

	internal static async Task<bool> smethod_2107((nint Ptr, double X, double Y, double Z) target, double P_1, double P_2, double P_3, CancellationToken P_4)
	{
		if (target.Ptr == IntPtr.Zero)
		{
			return false;
		}
		(float, float) tuple = TimerHelper.smethod_4204(P_1, P_2, P_3, target.X, target.Y, target.Z);
		float item = tuple.Item1;
		float item2 = tuple.Item2;
		bool flag = TimerHelper.smethod_4200(item, item2) > 3f;
		if (!TimerHelper.smethod_4203(item, item2))
		{
			return false;
		}
		if (!flag && TimerHelper.smethod_4209())
		{
			return true;
		}
		uint num = ClientCore.smethod_942();
		long num2 = Environment.TickCount64 + 80;
		while (Environment.TickCount64 < num2)
		{
			await Task.Delay(5, P_4).ConfigureAwait(continueOnCapturedContext: false);
			TimerHelper.smethod_4203(item, item2);
			if (TimerHelper.smethod_4209() && ClientCore.smethod_942() != num)
			{
				break;
			}
		}
		return TimerHelper.smethod_4209();
	}

	internal static (float FeetY, float VelY)? smethod_2108()
	{
		ClientCore.Struct26? @struct = ClientCore.smethod_193(ClientCore.smethod_604());
		if (@struct.HasValue)
		{
			ClientCore.Struct26 valueOrDefault = @struct.GetValueOrDefault();
			float y = valueOrDefault.method_322().Y;
			float y2 = valueOrDefault.method_320().Y;
			if (!float.IsFinite(y) || !float.IsFinite(y2))
			{
				return null;
			}
			return (y, y2);
		}
		return null;
	}

	internal static bool smethod_2109(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, double P_9, double P_10, double P_11, double P_12)
	{
		double num = 0.0;
		double num2 = P_12;
		if (smethod_2110(P_0, P_3, P_6, P_9, ref num, ref num2) && smethod_2110(P_1, P_4, P_7, P_10, ref num, ref num2))
		{
			return smethod_2110(P_2, P_5, P_8, P_11, ref num, ref num2);
		}
		return false;
	}

	internal static bool smethod_2110(double P_0, double P_1, double P_2, double P_3, ref double P_4, ref double P_5)
	{
		if (Math.Abs(P_1) < 1E-12)
		{
			if (P_0 >= P_2)
			{
				return P_0 <= P_3;
			}
			return false;
		}
		double num = (P_2 - P_0) / P_1;
		double num2 = (P_3 - P_0) / P_1;
		if (num > num2)
		{
			double num3 = num2;
			num2 = default!;
			num = num3;
		}
		P_4 = Math.Max(P_4, num);
		P_5 = Math.Min(P_5, num2);
		return P_4 <= P_5;
	}

	internal static bool smethod_2111(out double P_0, out double P_1, out double P_2)
	{
		P_0 = (P_1 = (P_2 = 0.0));
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		P_0 = tuple.Value.Item1;
		P_1 = (double)tuple.Value.Item2 - 1.62 + 1.62;
		P_2 = tuple.Value.Item3;
		return true;
	}

	internal static bool smethod_2112(Class881.Enum45 P_0)
	{
		int num = ClientCore.smethod_969();
		if (num < 0 || num > 8)
		{
			num = ClientCore.smethod_631();
		}
		string text = ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_0();
		if (P_0 == Class881.Enum45.enum45 && text.Contains(StringDecryptor.Decode_721()))
		{
			return true;
		}
		int num2 = Class881.smethod_4129(P_0);
		if (num2 >= 0)
		{
			return num == num2;
		}
		return false;
	}

	internal static bool smethod_2113(double P_0, double P_1, out float P_2, out float P_3, out (double X, double Y, double Z) point)
	{
		P_2 = (P_3 = 0f);
		point = default((double, double, double));
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		float? num = ClientCore.smethod_403();
		float? num2 = ClientCore.smethod_405();
		if (!num.HasValue || !num2.HasValue)
		{
			return false;
		}
		List<(float, float, float, nint, string)> item = Class964.smethod_4589(tuple.Value.Item4, StringDecryptor.Decode_268()).Entities;
		if (item == null || item.Count == 0)
		{
			return false;
		}
		double num3 = 1.62;
		double num4 = tuple.Value.Item1;
		double num5 = (double)tuple.Value.Item2 - num3 + 1.62;
		double num6 = tuple.Value.Item3;
		int num7 = ClientCore.smethod_823();
		double num8 = double.MaxValue;
		foreach (var item4 in item)
		{
			if (Class964.smethod_4586(item4.Item4, item4.Item5))
			{
				continue;
			}
			double num9 = item4.Item1;
			double num10 = (double)item4.Item2 - num3 + 1.1;
			double num11 = item4.Item3;
			double num12 = num9 - num4;
			double num13 = num10 - num5;
			double num14 = num11 - num6;
			if (!(Math.Sqrt(num12 * num12 + num13 * num13 + num14 * num14) > P_0))
			{
				(float Yaw, float Pitch) tuple2 = AimCalculator.smethod_4256(num4, num5, num6, num9, num10, num11, num7);
				float item2 = tuple2.Yaw;
				float item3 = tuple2.Pitch;
				double num15 = AimCalculator.smethod_4271(item2 - num.Value);
				double num16 = item3 - num2.Value;
				double num17 = Math.Sqrt(num15 * num15 + num16 * num16) * (180.0 / Math.PI);
				if (smethod_2106(num17, P_1) && !(num17 >= num8))
				{
					num8 = num17;
					P_2 = item2;
					P_3 = item3;
					point = (X: num9, Y: num10, Z: num11);
				}
			}
		}
		return num8 < double.MaxValue;
	}

	internal static double smethod_2114()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	internal static void smethod_2115()
	{
		smethod_2099(NotificationState.smethod_4609(StringDecryptor.Decode_268()), NotificationState.smethod_4605());
	}
}
