using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns2;
using ns20;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class427
{
	internal sealed class Class428
	{
		public int @int;

		public double @double;

		public bool @bool;

		public bool bool_0;

		public double double_0 = double.MaxValue;
	}

	[CompilerGenerated]
	internal static class Class429
	{
		public static Action<nint> action_1;
	}

	[CompilerGenerated]
	internal sealed class Class430
	{
		public CancellationToken cancellationToken;

		internal Task? method_1276()
		{
			return smethod_2041(cancellationToken);
		}
	}

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static bool bool_0;

	internal static bool bool_1 = true;

	internal static double @double = 3.0;

	internal static double double_0 = 4.5;

	internal static int @int = 100;

	internal const int int_0 = 1;

	internal const int int_1 = 3;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static readonly bool[] array = new bool[9];

	internal static string[] array_0 = Array.Empty<string>();

	internal const long @long = 500L;

	internal static readonly ConcurrentDictionary<nint, long> concurrentDictionary_2 = new ConcurrentDictionary<nint, long>();

	internal static bool bool_4;

	internal static long long_0;

	internal const double double_1 = 3.0;

	internal const int int_2 = 80;

	internal const int int_3 = 150;

	internal const int int_4 = 24;

	[SpecialName]
	public static bool smethod_2032()
	{
		return @bool;
	}

	public static bool smethod_2033(bool P_0)
	{
		Class431 @class = Class431.smethod_2050();
		lock (@object)
		{
			bool_0 = @class.property_162;
			double num = @class.property_163.method_2637();
			double num2 = @class.property_163.method_2639();
			@double = default!;
			double_0 = num2;
			bool_1 = @class.property_164;
			@int = @class.property_165;
			bool_2 = @class.property_166.method_2643();
			Array.Copy(@class.property_166.method_2645(), array, 9);
			bool_3 = @class.property_167.method_2651();
			array_0 = @class.property_167.method_2655();
		}
		if (P_0)
		{
			smethod_2034();
			ClientCore.smethod_453();
		}
		else
		{
			smethod_2035();
		}
		return true;
	}

	public static void smethod_2034()
	{
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
			Class913.smethod_4218(ref cancellationTokenSource);
		}
		ThreadWorker.sproperty_11.method_2219();
		Class891.smethod_4185().method_2189();
		Class874.smethod_4086();
		ClientCore.smethod_453();
		ResourceRegistry @class = NotificationState.smethod_4605();
		if (@class != null && !ClientCore.smethod_644() && @class.method_862(ClassRegistry.class195_11.method_931()))
		{
			ClientCore.smethod_647(@class);
		}
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		Task.Run(() => smethod_2041(cancellationToken), cancellationToken);
	}

	public static void smethod_2035()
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
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1192(), 102, StringDecryptor.Decode_569());
			}
			cancellationTokenSource = null;
		}
		try
		{
			Class891.smethod_4185().method_2190();
		}
		catch (Exception ex2)
		{
			MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_1192(), 105, StringDecryptor.Decode_569());
		}
		smethod_2039();
		Class843.smethod_3942(false);
	}

	public static void smethod_2036()
	{
		smethod_2035();
	}

	internal static void smethod_2037(nint P_0)
	{
		concurrentDictionary_2[P_0] = Environment.TickCount64;
	}

	internal static void smethod_2038()
	{
		if (bool_4)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (tickCount >= long_0)
		{
			long_0 = tickCount + 2000;
			if (Class902.sproperty_13.method_2266(NotificationState.smethod_4605()))
			{
				Class902.sproperty_13.method_2262(smethod_2037);
				bool_4 = true;
			}
		}
	}

	internal static void smethod_2039()
	{
		if (bool_4)
		{
			Class902.sproperty_13.method_2263(smethod_2037);
			Class902.sproperty_13.method_2267();
			bool_4 = false;
			concurrentDictionary_2.Clear();
		}
	}

	internal static bool smethod_2040(nint P_0)
	{
		if (concurrentDictionary_2.TryGetValue(P_0, out var value))
		{
			return Environment.TickCount64 - value < 500;
		}
		return false;
	}

	internal static async Task smethod_2041(CancellationToken P_0)
	{
		Class428 @class = null;
		long num = 0L;
		int num2 = 0;
		double num3 = double.NaN;
		long num4 = 0L;
		(double Y, double Vy) tuple = (Y: double.NaN, Vy: double.NaN);
		int? num5 = null;
		bool flag = false;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
				smethod_2038();
				if (!WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517())
				{
					@class = null;
					num4 = 0L;
					continue;
				}
				(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
				if (!tuple2.HasValue)
				{
					goto IL_0155;
				}
				Class978.Struct424? @struct = Class978.smethod_4615();
				if (!@struct.HasValue)
				{
					goto IL_0155;
				}
				Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
				if (!valueOrDefault.bool_0)
				{
					goto IL_0155;
				}
				bool flag2;
				bool flag3;
				bool flag4;
				string[] allowedItems;
				double num8;
				double num9;
				int num10;
				bool flag5;
				lock (@object)
				{
					flag2 = bool_0;
					flag3 = bool_1;
					bool num6 = bool_2;
					flag4 = bool_3;
					allowedItems = array_0;
					double num7 = Math.Min(@double, double_0);
					num8 = Math.Max(@double, double_0);
					num9 = num7;
					num10 = @int;
					int num11 = ClientCore.smethod_969();
					flag5 = !num6 || (num11 >= 0 && num11 < 9 && array[num11]);
				}
				bool flag6 = Class978.smethod_4617(valueOrDefault);
				long tickCount = Environment.TickCount64;
				if (valueOrDefault.double_0 != tuple.Y || valueOrDefault.double_3 != tuple.Vy)
				{
					tuple = (Y: valueOrDefault.double_0, Vy: valueOrDefault.double_3);
					if (!flag6)
					{
						(num5, flag) = smethod_2045(valueOrDefault);
					}
					else
					{
						num5 = null;
						flag = false;
					}
				}
				if (flag6)
				{
					if (@class != null)
					{
						@class = null;
						num = tickCount;
						num2 = Random.Shared.Next(0, 151);
					}
				}
				else if (@class == null)
				{
					@class = new Class428
					{
						@int = Random.Shared.Next(1, 4),
						@double = -0.08 * (double)Random.Shared.Next(2, 5),
						@bool = (num10 >= 100 || Random.Shared.Next(0, 100) < num10)
					};
					num3 = double.NaN;
					num4 = 0L;
				}
				bool flag7 = ClientCore.smethod_644() && ClientCore.smethod_649();
				if (!flag5 || (flag4 && !Class884.smethod_4135(true, allowedItems)) || flag7)
				{
					num4 = 0L;
					continue;
				}
				(nint, double, double, bool)? tuple4 = smethod_2044(tuple2.Value);
				if (flag6)
				{
					if (!flag2 || !tuple4.HasValue)
					{
						goto IL_03bc;
					}
					(nint, double, double, bool) valueOrDefault2 = tuple4.GetValueOrDefault();
					if ((flag3 && !Class874.smethod_4077()) || tickCount - num < num2 || !smethod_2046(valueOrDefault))
					{
						goto IL_03bc;
					}
					if (double.IsNaN(num3))
					{
						num3 = num9 + Random.Shared.NextDouble() * (num8 - num9);
					}
					if (valueOrDefault2.Item2 > num3)
					{
						num4 = 0L;
					}
					else if (num4 == 0L)
					{
						num4 = tickCount + Random.Shared.Next(0, 81);
					}
					else if (tickCount >= num4)
					{
						num4 = 0L;
						await smethod_2047(P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				else
				{
					if ((@class?.bool_0 ?? true) || flag || valueOrDefault.double_3 >= 0.0)
					{
						continue;
					}
					if (!tuple4.HasValue)
					{
						goto IL_0514;
					}
					(nint, double, double, bool) valueOrDefault3 = tuple4.GetValueOrDefault();
					if (valueOrDefault3.Item2 > valueOrDefault3.Item3)
					{
						goto IL_0514;
					}
					bool num12;
					if (num5.HasValue)
					{
						int valueOrDefault4 = num5.GetValueOrDefault();
						num12 = valueOrDefault4 <= @class.@int;
					}
					else
					{
						num12 = valueOrDefault.double_3 <= @class.@double;
					}
					bool flag8 = valueOrDefault3.Item2 > valueOrDefault3.Item3 * 0.85 && valueOrDefault3.Item2 > @class.double_0 + 0.01;
					@class.double_0 = valueOrDefault3.Item2;
					if ((num12 || flag8) && !valueOrDefault3.Item4)
					{
						@class.bool_0 = true;
						if (@class.@bool)
						{
							await smethod_2048(P_0).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
					continue;
				}
				goto end_IL_0080;
				IL_0514:
				@class.double_0 = double.MaxValue;
				goto end_IL_0080;
				IL_0155:
				@class = null;
				goto end_IL_0080;
				IL_03bc:
				num4 = 0L;
				end_IL_0080:;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
	}

	internal static double smethod_2042()
	{
		if (!Reach.smethod_2244().method_2364())
		{
			return 3.0;
		}
		return Math.Max(3.0, Class487.smethod_2245());
	}

	internal static string smethod_2043()
	{
		string text = NotificationState.smethod_4610(StringDecryptor.Decode_77());
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return StringDecryptor.Decode_1132();
	}

	internal static (nint Ptr, double Dist, double Reach, bool Hurt)? smethod_2044((float X, float Y, float Z, nint Base) lp)
	{
		(float, float)? tuple = ClientCore.smethod_691();
		if (tuple.HasValue)
		{
			(float, float) valueOrDefault = tuple.GetValueOrDefault();
			List<(float, float, float, nint, string)> item = Class964.smethod_4589(lp.Base, StringDecryptor.Decode_139()).Entities;
			if (item == null || item.Count == 0)
			{
				return null;
			}
			double num = 1.62;
			double num2 = lp.X;
			double num3 = (double)lp.Y - num + 1.62;
			double num4 = lp.Z;
			double num5 = (double)valueOrDefault.Item1 * (Math.PI / 180.0);
			double num6 = (double)valueOrDefault.Item2 * (Math.PI / 180.0);
			double num7 = (0.0 - Math.Sin(num5)) * Math.Cos(num6);
			double num8 = 0.0 - Math.Sin(num6);
			double num9 = Math.Cos(num5) * Math.Cos(num6);
			double num10 = smethod_2042();
			double num11 = Math.Max(num10, 6.5);
			(nint, double, double, bool)? result = null;
			double num12 = double.MaxValue;
			{
				foreach (var item4 in item)
				{
					if (!Class964.smethod_4586(item4.Item4, item4.Item5))
					{
						double num13 = (double)item4.Item2 - num;
						(double W, double H) tuple2 = Class964.smethod_4590(item4.Item4);
						double item2 = tuple2.W;
						double item3 = tuple2.H;
						double num14 = item2 * 0.5;
						double num15 = (double)item4.Item1 - num14;
						double num16 = (double)item4.Item1 + num14;
						double num17 = num13;
						double num18 = num13 + item3;
						double num19 = (double)item4.Item3 - num14;
						double num20 = (double)item4.Item3 + num14;
						double num21 = Math.Clamp(num2, num15, num16) - num2;
						double num22 = Math.Clamp(num3, num17, num18) - num3;
						double num23 = Math.Clamp(num4, num19, num20) - num4;
						double num24 = Math.Sqrt(num21 * num21 + num22 * num22 + num23 * num23);
						if (!(num24 > num11) && !(num24 >= num12) && Class440.smethod_2109(num2, num3, num4, num7, num8, num9, num15 - 0.1, num17 - 0.1, num19 - 0.1, num16 + 0.1, num18 + 0.1, num20 + 0.1, num11 + 0.5))
						{
							num12 = num24;
							result = (item4.Item4, num24, num10, smethod_2040(item4.Item4));
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	internal static (int? Ticks, bool Climbing) smethod_2045(Class978.Struct424 P_0)
	{
		int num = Class340.smethod_1703(P_0.double_0);
		int num2 = (int)Math.Floor(P_0.@double - P_0.double_8);
		int num3 = (int)Math.Floor(P_0.@double + P_0.double_8 - 1E-09);
		int num4 = (int)Math.Floor(P_0.double_1 - P_0.double_8);
		int num5 = (int)Math.Floor(P_0.double_1 + P_0.double_8 - 1E-09);
		List<(int, int, int)> list = new List<(int, int, int)>();
		for (int num6 = default!; num6 > num - 24; num6--)
		{
			for (int i = num2; i <= num3; i++)
			{
				for (int j = num4; j <= num5; j++)
				{
					list.Add((i, num6, j));
				}
			}
		}
		(int, int, int) tuple = ((int)Math.Floor(P_0.@double), (int)Math.Floor(P_0.double_0), (int)Math.Floor(P_0.double_1));
		list.Add(tuple);
		Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary = ClientCore.smethod_434(list);
		(string, ulong) value;
		bool item = dictionary.TryGetValue(tuple, out value) && value.Item1 != null && (Class960.smethod_4567(value.Item1) & Enum48.enum48_5) != 0;
		int? num7 = null;
		bool flag = false;
		foreach (KeyValuePair<(int, int, int), (string, ulong)> item2 in dictionary)
		{
			item2.Deconstruct(out var key, out var value2);
			(int, int, int) tuple2 = key;
			(string, ulong) tuple3 = value2;
			key = tuple2;
			(int, int, int) tuple4 = tuple;
			if ((key.Item1 != tuple4.Item1 || key.Item2 != tuple4.Item2 || key.Item3 != tuple4.Item3) && tuple3.Item1 != null)
			{
				flag = true;
				if ((Class960.smethod_4567(tuple3.Item1) & Enum48.enum48_3) != Enum48.enum48 && (!num7.HasValue || tuple2.Item2 > num7))
				{
					num7 = tuple2.Item2;
				}
			}
		}
		if (!flag || !num7.HasValue)
		{
			return (Ticks: null, Climbing: item);
		}
		double num8 = num7.Value + 1;
		double num9 = P_0.double_0;
		double num10 = P_0.double_3;
		for (int k = 1; k <= 80; k++)
		{
			num9 += num10;
			num10 = (num10 - 0.08) * 0.98;
			if (num9 <= num8)
			{
				return (Ticks: k, Climbing: item);
			}
		}
		return (Ticks: null, Climbing: item);
	}

	internal static bool smethod_2046(Class978.Struct424 P_0)
	{
		int num = (int)Math.Floor(P_0.double_0 + P_0.double_9);
		int num2 = (int)Math.Floor(P_0.@double - P_0.double_8);
		int num3 = (int)Math.Floor(P_0.@double + P_0.double_8 - 1E-09);
		int num4 = (int)Math.Floor(P_0.double_1 - P_0.double_8);
		int num5 = (int)Math.Floor(P_0.double_1 + P_0.double_8 - 1E-09);
		List<(int, int, int)> list = new List<(int, int, int)>();
		for (int i = default!; i <= num + 1; i++)
		{
			for (int j = num2; j <= num3; j++)
			{
				for (int k = num4; k <= num5; k++)
				{
					list.Add((j, i, k));
				}
			}
		}
		foreach (var (_, tuple3) in ClientCore.smethod_434(list))
		{
			if (tuple3.Item1 != null && (Class960.smethod_4567(tuple3.Item1) & Enum48.enum48_3) != Enum48.enum48)
			{
				return false;
			}
		}
		return true;
	}

	internal static async Task smethod_2047(CancellationToken P_0)
	{
		short num = UtilityHelper.smethod_4012(smethod_2043());
		if (num == 0)
		{
			return;
		}
		UtilityHelper.smethod_4003(num, false);
		try
		{
			for (int i = 0; i < 150; i += 10)
			{
				await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				Class978.Struct424? @struct = Class978.smethod_4615();
				if (@struct.HasValue)
				{
					Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
					if (!Class978.smethod_4617(valueOrDefault))
					{
						break;
					}
				}
			}
		}
		finally
		{
			UtilityHelper.smethod_4003(num, true);
		}
	}

	internal static async Task smethod_2048(CancellationToken P_0)
	{
		string text = Struct359.smethod_3927(StringDecryptor.Decode_82());
		if (string.IsNullOrWhiteSpace(text))
		{
			text = StringDecryptor.Decode_965();
		}
		Class843.smethod_3942(true);
		Class843.smethod_3949();
		try
		{
			double num = 0.03 + Random.Shared.NextDouble() * 0.04;
			if (text == StringDecryptor.Decode_965())
			{
				MemoryPool.smethod_4015(2);
				Class844.smethod_3959(num);
				MemoryPool.smethod_4015(4);
			}
			else if (text == StringDecryptor.Decode_966())
			{
				MemoryPool.smethod_4015(8);
				Class844.smethod_3959(num);
				MemoryPool.smethod_4015(16);
			}
			else
			{
				await MemoryPool.smethod_4018(text, (int)(num * 1000.0), P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		finally
		{
			Class843.smethod_3942(false);
		}
	}

	internal static void smethod_2049()
	{
		smethod_2033(NotificationState.smethod_4609(StringDecryptor.Decode_139()));
	}
}
