using System;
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
using ns9;

namespace ns1;

internal static class Class520
{
	[CompilerGenerated]
	internal static class Class521
	{
		public static Action<bool> action_1;

		public static Action<bool> action_1_0;

		public static Action<bool> action_1_1;

		public static Action<Struct389> action_1_2;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class522
	{
		public static readonly Class522 class522 = new Class522();

		public static Action action;

		public static Func<Task?> func_1;

		public static Action action_0;

		public static Func<Task?> func_1_0;

		public static Action<double> action_1;

		internal void method_1377()
		{
			smethod_2352();
		}

		internal async Task? method_1378()
		{
			bool flag = false;
			try
			{
				while (@bool && Class891.smethod_4185().method_2185())
				{
					if (!Class964.smethod_4587())
					{
						flag = true;
						break;
					}
					await Task.Delay(10).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3911(), 264, StringDecryptor.Decode_3912());
			}
			finally
			{
				Interlocked.Exchange(ref int_0, 0);
			}
			if (flag)
			{
				smethod_2338(true);
			}
		}

		internal void method_1379()
		{
			smethod_2352();
		}

		internal Task? method_1380()
		{
			return smethod_2351(cancellationTokenSource.Token);
		}

		internal void method_1381(double P_0)
		{
			lock (@object)
			{
				@double = Math.Clamp(P_0, 1.0, 50.0);
			}
		}
	}

	internal static readonly object @object = new object();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static ResourceRegistry? class175;

	internal static string @string = StringDecryptor.Decode_1285();

	internal static double @double = 12.0;

	internal static string CardId = StringDecryptor.Decode_965();

	internal static bool bool_2;

	internal static bool bool_3;

	internal static double double_0;

	internal static double double_1;

	internal static bool bool_4;

	internal static double double_2 = 2.0;

	internal const double double_3 = 0.7;

	internal const double double_4 = 0.12;

	internal static readonly Class943 class943 = new Class943();

	internal static double double_5 = 12.0;

	internal static double double_6 = 12.0;

	internal const int @int = 500;

	internal static bool bool_5;

	internal static readonly bool[] array = new bool[9];

	internal static bool bool_6;

	internal static string[] array_0 = Array.Empty<string>();

	internal static bool bool_7;

	internal static int int_0;

	public static bool smethod_2334(bool P_0, ResourceRegistry? P_1 = null)
	{
		Class523 @class = Class523.smethod_2359();
		lock (@object)
		{
			if (P_1 != null)
			{
				class175 = P_1;
			}
			@string = @class.property_255;
			bool_7 = @class.property_256;
			CardId = smethod_2354(Struct359.smethod_3927(StringDecryptor.Decode_83()));
			bool_2 = @class.property_257;
			if (!bool_2)
			{
				bool_3 = false;
			}
			bool_4 = Class424.smethod_2030().method_1275();
			double_2 = Class424.smethod_2030().property_152;
			double num = @class.property_258.method_2637();
			double num2 = @class.property_258.method_2639();
			double_5 = default!;
			double_6 = num2;
			@double = (double_5 + double_6) / 2.0;
			bool_5 = @class.property_259.method_2643();
			Array.Copy(@class.property_259.method_2645(), array, 9);
			bool_6 = @class.property_260.method_2651();
			array_0 = @class.property_260.method_2655();
		}
		smethod_2342();
		if (P_0)
		{
			if (@string == StringDecryptor.Decode_1279())
			{
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1280(), StringDecryptor.Decode_1281());
			}
			else if (bool_7)
			{
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1280(), StringDecryptor.Decode_1282());
			}
			else
			{
				object obj;
				if (!(double_5 < double_6))
				{
					obj = $"{Math.Round(@double, 1)}";
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
					defaultInterpolatedStringHandler.AppendFormatted(Math.Round(double_5, 1));
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1188());
					defaultInterpolatedStringHandler.AppendFormatted(Math.Round(double_6, 1));
					obj = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				string text = (string)obj;
				ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1280(), text);
			}
			return smethod_2335();
		}
		smethod_2336();
		return true;
	}

	public static bool smethod_2335()
	{
		lock (@object)
		{
			if (@bool)
			{
				smethod_2357();
				smethod_2356();
				smethod_2349();
				return true;
			}
			@bool = true;
			bool_0 = false;
		}
		try
		{
			ThreadWorker.sproperty_11.method_2219();
			_ = WindowManager.sproperty_12;
			if (!Class891.smethod_4185().method_2189())
			{
				lock (@object)
				{
					@bool = false;
				}
				return false;
			}
			Class891.smethod_4185().method_2187(smethod_2338);
			ThreadWorker.sproperty_11.method_2214(smethod_2340);
			WindowManager.sproperty_12.method_2240(smethod_2344);
			smethod_2356();
			smethod_2342();
			smethod_2349();
			return true;
		}
		catch (Exception)
		{
			smethod_2336();
			return false;
		}
	}

	public static void smethod_2336()
	{
		bool flag;
		lock (@object)
		{
			flag = @bool;
			@bool = false;
			bool_0 = false;
			bool_3 = false;
		}
		if (flag)
		{
			Class891.smethod_4185().method_2188(smethod_2338);
			ThreadWorker.sproperty_11.method_2215(smethod_2340);
			WindowManager.sproperty_12.method_2241(smethod_2344);
			smethod_2357();
			smethod_2342();
			Class891.smethod_4185().method_2190();
			smethod_2350();
			Class843.smethod_3937(false);
			Class843.smethod_3942(false);
		}
	}

	public static void smethod_2337()
	{
		smethod_2336();
	}

	internal static void smethod_2338(bool P_0)
	{
		bool flag;
		string text;
		bool flag2;
		lock (@object)
		{
			flag = @bool;
			text = @string;
			flag2 = bool_2;
		}
		if (!flag || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517() || !WindowManager.sproperty_12.method_2244())
		{
			return;
		}
		if (bool_5)
		{
			int num = ClientCore.smethod_969();
			if (num >= 0 && num < array.Length && !array[num])
			{
				smethod_2346();
				return;
			}
		}
		if (flag2)
		{
			if (P_0)
			{
				smethod_2343();
			}
			else
			{
				smethod_2346();
			}
		}
		else if (P_0)
		{
			if (Class964.smethod_4587())
			{
				smethod_2346();
				smethod_2339();
			}
			else if (text == StringDecryptor.Decode_1279() && !smethod_2347())
			{
				smethod_2346();
			}
			else if (text == StringDecryptor.Decode_1193() && bool_7)
			{
				Task.Run(delegate
				{
					smethod_2352();
				});
			}
			else
			{
				smethod_2345();
			}
		}
		else
		{
			smethod_2346();
		}
	}

	internal static void smethod_2339()
	{
		if (Interlocked.Exchange(ref int_0, 1) != 0)
		{
			return;
		}
		Task.Run(async delegate
		{
			bool flag = false;
			try
			{
				while (@bool && Class891.smethod_4185().method_2185())
				{
					if (!Class964.smethod_4587())
					{
						flag = true;
						break;
					}
					await Task.Delay(10).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3911(), 264, StringDecryptor.Decode_3912());
			}
			finally
			{
				Interlocked.Exchange(ref int_0, 0);
			}
			if (flag)
			{
				smethod_2338(true);
			}
		});
	}

	internal static void smethod_2340(bool P_0)
	{
		if (P_0)
		{
			smethod_2346();
		}
		else if (WindowManager.sproperty_12.method_2244() && Class891.smethod_4185().method_2185())
		{
			smethod_2338(true);
		}
	}

	internal static void smethod_2341(Struct389 P_0)
	{
		lock (@object)
		{
			if (!@bool || !bool_2)
			{
				return;
			}
			double_0 = smethod_2355() + 0.7;
		}
		smethod_2343();
	}

	internal static void smethod_2342()
	{
		bool flag;
		ResourceRegistry @class;
		lock (@object)
		{
			flag = @bool && bool_2;
			@class = class175;
		}
		if (flag)
		{
			bool flag2 = false;
			lock (@object)
			{
				if (!bool_1)
				{
					bool_1 = true;
					flag2 = true;
				}
			}
			if (!flag2)
			{
				return;
			}
			Class902.sproperty_13.method_2260(smethod_2341);
			if (Class902.sproperty_13.method_2266(@class))
			{
				return;
			}
			Class902.sproperty_13.method_2261(smethod_2341);
			lock (@object)
			{
				bool_1 = false;
				return;
			}
		}
		bool flag3 = false;
		lock (@object)
		{
			if (bool_1)
			{
				bool_1 = false;
				flag3 = true;
			}
			double_0 = 0.0;
			double_1 = 0.0;
			bool_3 = false;
		}
		if (flag3)
		{
			Class902.sproperty_13.method_2261(smethod_2341);
			Class902.sproperty_13.method_2267();
		}
	}

	internal static void smethod_2343()
	{
		if (ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517() || !WindowManager.sproperty_12.method_2244() || !Class891.smethod_4185().method_2185())
		{
			return;
		}
		if (Class964.smethod_4587())
		{
			smethod_2339();
			return;
		}
		double num = smethod_2355();
		string text;
		lock (@object)
		{
			if (!@bool || !bool_2)
			{
				return;
			}
			text = @string;
			if (!(text == StringDecryptor.Decode_1193()) || bool_7 || !bool_3)
			{
				if (num > double_0 || num - double_1 < 0.12)
				{
					return;
				}
				double_1 = default!;
				if (text == StringDecryptor.Decode_1193() && bool_7)
				{
					double_0 = 0.0;
				}
			}
		}
		if (text == StringDecryptor.Decode_1279() && !smethod_2347())
		{
			smethod_2346();
		}
		else if (text == StringDecryptor.Decode_1193() && bool_7)
		{
			Task.Run(delegate
			{
				smethod_2352();
			});
		}
		else if (smethod_2345())
		{
			lock (@object)
			{
				bool_3 = true;
			}
		}
	}

	internal static void smethod_2344(bool P_0)
	{
		if (!P_0)
		{
			smethod_2346();
		}
		else if (Class891.smethod_4185().method_2185())
		{
			smethod_2338(true);
		}
	}

	internal static bool smethod_2345()
	{
		if (Class843.smethod_3938())
		{
			return false;
		}
		if (Class843.smethod_3936())
		{
			lock (@object)
			{
				bool_0 = true;
			}
			return true;
		}
		return false;
	}

	internal static void smethod_2346()
	{
		lock (@object)
		{
			bool_0 = false;
			bool_3 = false;
			double_0 = 0.0;
		}
		Class843.smethod_3937(false);
	}

	internal static bool smethod_2347()
	{
		if (bool_6)
		{
			return Class884.smethod_4135(true, array_0);
		}
		return true;
	}

	internal static double smethod_2348()
	{
		string text = ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_839();
		if (text.Contains(StringDecryptor.Decode_578()))
		{
			return 0.625;
		}
		if (text.Contains(StringDecryptor.Decode_574()))
		{
			return 1.0;
		}
		if (text.Contains(StringDecryptor.Decode_721()))
		{
			return 1.667;
		}
		if (text.Contains(StringDecryptor.Decode_722()) || text.Contains(StringDecryptor.Decode_1283()))
		{
			return 0.909;
		}
		if (text.Contains(StringDecryptor.Decode_573()))
		{
			return 0.833;
		}
		if (text.Contains(StringDecryptor.Decode_575()))
		{
			return 1.0;
		}
		text.Contains(StringDecryptor.Decode_576());
		return 0.5;
	}

	internal static void smethod_2349()
	{
		string text;
		bool flag;
		lock (@object)
		{
			text = @string;
			flag = bool_7;
		}
		if (text == StringDecryptor.Decode_1279() || (text == StringDecryptor.Decode_1193() && !flag))
		{
			if (task == null || task.IsCompleted)
			{
				cancellationTokenSource = new CancellationTokenSource();
				task = Task.Run(() => smethod_2351(cancellationTokenSource.Token));
			}
		}
		else
		{
			smethod_2350();
		}
	}

	internal static void smethod_2350()
	{
		cancellationTokenSource?.Cancel();
		task = null;
		cancellationTokenSource = null;
	}

	internal static async Task smethod_2351(CancellationToken P_0)
	{
		double num = smethod_2355();
		bool flag = true;
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				bool flag2;
				bool flag3;
				bool flag4;
				double num2;
				string text;
				lock (@object)
				{
					flag2 = @bool;
					flag3 = bool_0;
					flag4 = bool_2;
					num2 = @double;
					text = @string;
				}
				if (!Class891.smethod_4185().method_2185())
				{
					smethod_2346();
					num = smethod_2355();
					flag = true;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (!flag2 || !flag3)
				{
					num = smethod_2355();
					flag = true;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (Class843.smethod_3938() || ThreadWorker.sproperty_11.method_2210() || !WindowManager.sproperty_12.method_2244())
				{
					smethod_2346();
					num = smethod_2355();
					flag = true;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (Class964.smethod_4587())
				{
					smethod_2346();
					smethod_2339();
					num = smethod_2355();
					flag = true;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (!bool_5)
				{
					goto IL_03bc;
				}
				int num3 = ClientCore.smethod_969();
				if (num3 < 0 || num3 >= array.Length || array[num3])
				{
					goto IL_03bc;
				}
				smethod_2346();
				num = smethod_2355();
				await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				goto end_IL_004e;
				IL_03bc:
				if (text == StringDecryptor.Decode_1279() && !smethod_2347())
				{
					smethod_2346();
					num = smethod_2355();
					flag = true;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				if (flag4 && !bool_3)
				{
					smethod_2346();
					num = smethod_2355();
					flag = true;
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				double num4 = ((text == StringDecryptor.Decode_1279()) ? smethod_2348() : Class844.smethod_3957(num2));
				double num5 = smethod_2355();
				if (flag)
				{
					flag = false;
					num = num5 - num4;
				}
				else if (num5 - num > num4 * 2.0)
				{
					num = num5;
				}
				if (num5 - num >= num4)
				{
					num += num4;
					smethod_2352();
				}
				Class941.smethod_4505(num, P_0);
				end_IL_004e:;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch
			{
				await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static void smethod_2352()
	{
		if (!Class843.smethod_3938() && !Class964.smethod_4587() && (!bool_6 || Class884.smethod_4135(true, array_0)))
		{
			string text;
			bool flag;
			double num;
			double num2;
			string text2;
			lock (@object)
			{
				text = CardId;
				flag = bool_4;
				num = double_2;
				num2 = @double;
				text2 = @string;
			}
			double num3 = ((text2 == StringDecryptor.Decode_1279()) ? smethod_2348() : Class844.smethod_3957(num2));
			double num4 = ((text2 == StringDecryptor.Decode_1279()) ? Math.Max(0.012, Math.Min(0.05, num3 * 0.1)) : Class844.smethod_3958(num3));
			if (text == StringDecryptor.Decode_965())
			{
				Class843.smethod_3942(true);
				Class843.smethod_3949();
				MemoryPool.smethod_4015(2);
				smethod_2353(true, flag, num, num4);
				MemoryPool.smethod_4015(4);
				Class843.smethod_3942(false);
			}
			else if (text == StringDecryptor.Decode_966())
			{
				Class843.smethod_3942(true);
				Class843.smethod_3949();
				MemoryPool.smethod_4015(8);
				smethod_2353(false, flag, num, num4);
				MemoryPool.smethod_4015(16);
				Class843.smethod_3942(false);
			}
			else
			{
				MemoryPool.smethod_4018(text);
			}
		}
	}

	internal static void smethod_2353(bool P_0, bool P_1, double P_2, double P_3)
	{
		if (P_1)
		{
			Class876.smethod_4090(P_0, P_2, P_3);
		}
		else
		{
			Class844.smethod_3959(P_3);
		}
	}

	internal static string smethod_2354(string P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			return P_0.Trim().ToLowerInvariant().Replace(' ', '_');
		}
		return StringDecryptor.Decode_965();
	}

	internal static double smethod_2355()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	internal static void smethod_2356()
	{
		lock (@object)
		{
			if (!(double_5 < double_6))
			{
				return;
			}
			class943.method_2330(StringDecryptor.Decode_1284(), double_5, double_6, 500, delegate(double P_0)
			{
				lock (@object)
				{
					@double = Math.Clamp(P_0, 1.0, 50.0);
				}
			});
		}
	}

	internal static void smethod_2357()
	{
		class943.method_2333();
	}

	internal static void smethod_2358()
	{
		smethod_2334(NotificationState.smethod_4609(StringDecryptor.Decode_217()), NotificationState.smethod_4605());
	}
}
