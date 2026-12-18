using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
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

internal static class Class410
{
	[CompilerGenerated]
	internal static class Class411
	{
		public static Func<string, bool> func_2;
	}

	[CompilerGenerated]
	internal sealed class Class412
	{
		public CancellationToken cancellationToken;

		internal Task? method_1201()
		{
			return smethod_1954(cancellationToken);
		}
	}

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static int @int = 1;

	internal static int int_0 = 50;

	internal static bool bool_0 = true;

	internal static bool bool_1 = true;

	internal static bool bool_2 = false;

	internal static bool bool_3 = false;

	internal static bool bool_4 = false;

	internal const long @long = 40L;

	internal const int int_1 = 15;

	internal const int int_2 = 5;

	internal const long long_0 = 100L;

	internal const double @double = 4.5;

	internal const long long_1 = 1500L;

	internal const double double_0 = 90.0;

	internal static volatile List<(int X, int Y, int Z)> list_1 = new List<(int, int, int)>();

	internal static readonly ConcurrentDictionary<(int X, int Y, int Z), long> concurrentDictionary_2 = new ConcurrentDictionary<(int, int, int), long>();

	internal static readonly HashSet<(int X, int Y, int Z)> hashSet_1 = new HashSet<(int, int, int)>();

	internal static bool bool_5;

	internal static readonly Dictionary<(int X, int Y, int Z), long> dictionary_2 = new Dictionary<(int, int, int), long>();

	internal static long long_2 = long.MinValue;

	internal static (int X, int Y, int Z)? nullable_1;

	internal const long long_3 = 600L;

	internal const long long_4 = 1500L;

	internal const double double_1 = 7.0;

	internal static readonly (int Dx, int Dy, int Dz)[] array = new(int, int, int)[6]
	{
		(0, -1, 0),
		(0, 1, 0),
		(0, 0, -1),
		(0, 0, 1),
		(-1, 0, 0),
		(1, 0, 0)
	};

	internal const long long_5 = 300L;

	internal const double double_2 = 0.2;

	internal const double double_3 = 0.999;

	internal static readonly HashSet<string> hashSet_1_0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		StringDecryptor.Decode_975(),
		StringDecryptor.Decode_1172(),
		StringDecryptor.Decode_976(),
		StringDecryptor.Decode_1173(),
		StringDecryptor.Decode_1174(),
		StringDecryptor.Decode_1175(),
		StringDecryptor.Decode_1176(),
		StringDecryptor.Decode_1177(),
		StringDecryptor.Decode_953(),
		StringDecryptor.Decode_954(),
		StringDecryptor.Decode_955(),
		StringDecryptor.Decode_956(),
		StringDecryptor.Decode_1178(),
		StringDecryptor.Decode_1179(),
		StringDecryptor.Decode_1180(),
		StringDecryptor.Decode_622(),
		StringDecryptor.Decode_1181(),
		StringDecryptor.Decode_1182()
	};

	internal static bool bool_6;

	internal static (float Pitch, float Yaw) valueTuple_2;

	internal const int int_3 = 55;

	internal const float @float = 3f;

	internal static Task task = Task.CompletedTask;

	internal const int int_4 = 150;

	internal const int int_5 = 16;

	internal const int int_6 = 20;

	internal const int int_7 = 500;

	[SpecialName]
	public static bool smethod_1947()
	{
		return @bool;
	}

	public static void smethod_1948(int P_0, int P_1, bool P_2, bool P_3)
	{
		lock (@object)
		{
			@int = Math.Clamp(P_0, 1, 4);
			int_0 = Math.Clamp(P_1, 20, 250);
			bool_0 = P_2;
			bool_1 = P_3;
		}
		if (@bool)
		{
			smethod_1953();
		}
	}

	public static void smethod_1949(bool P_0, bool P_1)
	{
		lock (@object)
		{
			bool_2 = P_0;
			bool_3 = P_1;
		}
		if (@bool)
		{
			smethod_1953();
		}
	}

	public static void smethod_1950(bool P_0)
	{
		lock (@object)
		{
			bool_4 = P_0;
		}
	}

	public static void smethod_1951()
	{
		smethod_1953();
		if (!@bool)
		{
			@bool = true;
			concurrentDictionary_2.Clear();
			hashSet_1.Clear();
			dictionary_2.Clear();
			bool_5 = false;
			ClientCore.smethod_453();
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Task.Run(() => smethod_1954(cancellationToken));
		}
	}

	public static void smethod_1952()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
		list_1 = new List<(int, int, int)>();
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1168(), StringDecryptor.Decode_0());
	}

	internal static void smethod_1953()
	{
		int value;
		bool flag;
		lock (@object)
		{
			value = @int;
			flag = bool_2 || bool_3;
		}
		ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
		string text = StringDecryptor.Decode_1168();
		string text2;
		if (!flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1169());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		@class.method_2473(text, text2);
	}

	internal static async Task smethod_1954(CancellationToken P_0)
	{
		long num = 0L;
		long num2 = 0L;
		bool flag = false;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
				if (!WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517() || DisposableResource.sproperty_14.method_2281() != 1)
				{
					flag = false;
					continue;
				}
				bool flag2;
				bool flag3;
				lock (@object)
				{
					flag2 = bool_2;
					flag3 = bool_3;
				}
				long tickCount = Environment.TickCount64;
				bool flag4 = smethod_1983();
				bool num3 = flag4 && !flag;
				flag = flag4;
				if (!num3 || tickCount < num || !smethod_1980())
				{
					goto IL_02a7;
				}
				Struct75? @struct = ClientCore.smethod_589();
				if (!@struct.HasValue)
				{
					goto IL_02a7;
				}
				Struct75 valueOrDefault = @struct.GetValueOrDefault();
				if (!valueOrDefault.method_792() || valueOrDefault.@byte >= array.Length)
				{
					goto IL_02a7;
				}
				(int, int, int) tuple = array[valueOrDefault.@byte];
				(int, int, int) tuple2 = (valueOrDefault.int_0 + tuple.Item1, valueOrDefault.int_1 + tuple.Item2, valueOrDefault.int_2 + tuple.Item3);
				(int, int, int) lookCell = (valueOrDefault.int_0, valueOrDefault.int_1, valueOrDefault.int_2);
				long_2 = tickCount;
				nullable_1 = tuple2;
				Class874.smethod_4084();
				try
				{
					await smethod_1955(tuple2, lookCell, flag2, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					Class874.smethod_4085();
					long_2 = Environment.TickCount64;
				}
				num = Environment.TickCount64 + 40;
				goto end_IL_003a;
				IL_02a7:
				if (!flag3 || tickCount < num2)
				{
					continue;
				}
				num2 = tickCount + 100;
				list_1 = smethod_1963();
				smethod_1959(list_1, tickCount);
				if (flag3 && !flag4)
				{
					Class874.smethod_4084();
					try
					{
						await smethod_1960(P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
					finally
					{
						Class874.smethod_4085();
					}
				}
				end_IL_003a:;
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

	internal static async Task smethod_1955((int X, int Y, int Z) placeCell, (int X, int Y, int Z) lookCell, bool P_2, CancellationToken P_3)
	{
		int num;
		int num2;
		bool flag;
		bool flag2;
		lock (@object)
		{
			num = @int;
			num2 = int_0;
			flag = bool_0;
			flag2 = bool_1;
		}
		int num3 = smethod_1991();
		if (num3 < 0)
		{
			Class881.smethod_4133(StringDecryptor.Decode_1168(), StringDecryptor.Decode_1171());
			return;
		}
		MemoryPool.smethod_4015(16);
		await Task.Delay(15, P_3).ConfigureAwait(continueOnCapturedContext: false);
		long num4 = Environment.TickCount64 + 300;
		(int X, int Y, int Z) tuple4;
		while (true)
		{
			(int, int, int)? tuple = smethod_1958();
			if (tuple.HasValue)
			{
				(int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				(int, int, int) tuple2 = valueOrDefault;
				(int, int, int) tuple3 = placeCell;
				if (tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2 || tuple2.Item3 != tuple3.Item3)
				{
					tuple3 = valueOrDefault;
					tuple2 = lookCell;
					if (tuple3.Item1 != tuple2.Item1 || tuple3.Item2 != tuple2.Item2 || tuple3.Item3 != tuple2.Item3)
					{
						goto IL_01e6;
					}
				}
				tuple4 = valueOrDefault;
				break;
			}
			goto IL_01e6;
			IL_01e6:
			if (smethod_1957(placeCell))
			{
				tuple4 = placeCell;
				break;
			}
			if (smethod_1957(lookCell))
			{
				tuple4 = lookCell;
				break;
			}
			if (Environment.TickCount64 >= num4)
			{
				return;
			}
			await Task.Delay(3, P_3).ConfigureAwait(continueOnCapturedContext: false);
		}
		var (num5, num6, num7) = tuple4;
		hashSet_1.Add(tuple4);
		concurrentDictionary_2[tuple4] = Environment.TickCount64;
		(float Yaw, float Pitch)? view = smethod_1971();
		int num8 = smethod_1979();
		int num9 = num8;
		try
		{
			int num10;
			_ = 0;
			_ = 10;
			try
			{
				num9 = await smethod_1984(num3, num9, P_3).ConfigureAwait(continueOnCapturedContext: false);
				if (P_2)
				{
					await smethod_1961(num5, num6, num7, num2, P_3).ConfigureAwait(continueOnCapturedContext: false);
				}
				ulong num11 = smethod_1985(tuple4);
				int num12 = 0;
				for (int i = 0; i < num; i++)
				{
					if (!smethod_1981())
					{
						break;
					}
					if (!(await smethod_1956(num5, num6, num7, P_3).ConfigureAwait(continueOnCapturedContext: false)))
					{
						break;
					}
					await smethod_1987(P_3).ConfigureAwait(continueOnCapturedContext: false);
					num12++;
					if (i + 1 < num)
					{
						await Task.Delay(num2, P_3).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				if (flag && num12 > 0 && num8 >= 0 && num8 <= 8)
				{
					num9 = await smethod_1984(num8, num9, P_3).ConfigureAwait(continueOnCapturedContext: false);
				}
				bool flag3 = num12 > 0 && num11 != 0;
				if (flag3)
				{
					flag3 = await smethod_1986(tuple4, num11, P_3).ConfigureAwait(continueOnCapturedContext: false);
				}
				bool flag4 = flag3;
				if (!flag || num12 > 0)
				{
				}
				if (!(flag && flag4))
				{
					return;
				}
				int num13 = num8;
				if (num13 >= 0 && num13 <= 8 && smethod_1957(tuple4))
				{
					num9 = await smethod_1984(num13, num9, P_3).ConfigureAwait(continueOnCapturedContext: false);
					if (!smethod_1981() && await smethod_1956(num5, num6, num7, P_3).ConfigureAwait(continueOnCapturedContext: false))
					{
						await smethod_1987(P_3).ConfigureAwait(continueOnCapturedContext: false);
						await Task.Delay(20, P_3).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			await smethod_1962(flag2, num8, num9).ConfigureAwait(continueOnCapturedContext: false);
			await smethod_1972(view, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static async Task<bool> smethod_1956(int P_0, int P_1, int P_2, CancellationToken P_3)
	{
		Struct75? @struct = ClientCore.smethod_589();
		if (@struct.HasValue)
		{
			Struct75 valueOrDefault = @struct.GetValueOrDefault();
			if (valueOrDefault.method_792() && valueOrDefault.int_0 == P_0 && valueOrDefault.int_1 == P_1 && valueOrDefault.int_2 == P_2)
			{
				return true;
			}
		}
		if (smethod_1968(out var num, out var num2, out var num3) && num2 > (double)P_1 + 1.0)
		{
			double num4 = (double)P_0 + 0.5;
			double num5 = (double)P_2 + 0.5;
			double num6 = num4 - num;
			double num7 = num5 - num3;
			double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
			double num9 = ((num8 > 0.001) ? (0.2 / num8) : 0.0);
			if (await smethod_1975(num4 + num6 * num9, (double)P_1 + 0.999, num5 + num7 * num9, P_0, P_1, P_2, P_3).ConfigureAwait(continueOnCapturedContext: false))
			{
				return true;
			}
		}
		return await smethod_1975((double)P_0 + 0.5, (double)P_1 + 0.5, (double)P_2 + 0.5, P_0, P_1, P_2, P_3).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static bool smethod_1957((int X, int Y, int Z) cell)
	{
		(int, int, int)? tuple = smethod_1958();
		(int, int, int) tuple2 = cell;
		bool hasValue = tuple.HasValue;
		if (hasValue)
		{
			if (hasValue)
			{
				(int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item1 != tuple2.Item1 || valueOrDefault.Item2 != tuple2.Item2 || valueOrDefault.Item3 != tuple2.Item3)
				{
					goto IL_005c;
				}
			}
			return true;
		}
		goto IL_005c;
		IL_005c:
		if (ClientCore.smethod_434(new(int, int, int)[1] { cell }).TryGetValue(cell, out (string, ulong) value) && value.Item1 != null && smethod_1988(value.Item1))
		{
			return true;
		}
		string text = (ClientCore.smethod_304() ? ClientCore.smethod_430(cell.X, cell.Y, cell.Z) : null);
		if (text != null)
		{
			return smethod_1988(text);
		}
		return false;
	}

	internal static (int X, int Y, int Z)? smethod_1958()
	{
		Struct75? @struct = ClientCore.smethod_589();
		if (@struct.HasValue)
		{
			Struct75 valueOrDefault = @struct.GetValueOrDefault();
			if (valueOrDefault.method_792())
			{
				(int, int, int) tuple = (valueOrDefault.int_0, valueOrDefault.int_1, valueOrDefault.int_2);
				if (!ClientCore.smethod_434(new(int, int, int)[1] { tuple }, true).TryGetValue(tuple, out (string, ulong) value) || value.Item1 == null || !smethod_1988(value.Item1))
				{
					return null;
				}
				return tuple;
			}
		}
		return null;
	}

	internal static void smethod_1959(List<(int X, int Y, int Z)> anchors, long P_1)
	{
		if (!bool_5)
		{
			hashSet_1.Clear();
			foreach (var anchor in anchors)
			{
				hashSet_1.Add(anchor);
			}
			bool_5 = true;
			return;
		}
		foreach (var anchor2 in anchors)
		{
			if (hashSet_1.Contains(anchor2))
			{
				continue;
			}
			if (P_1 - long_2 <= 600)
			{
				(int, int, int)? tuple = nullable_1;
				if (tuple.HasValue)
				{
					(int, int, int) valueOrDefault = tuple.GetValueOrDefault();
					if (Math.Abs(anchor2.X - valueOrDefault.Item1) + Math.Abs(anchor2.Y - valueOrDefault.Item2) + Math.Abs(anchor2.Z - valueOrDefault.Item3) <= 1)
					{
						continue;
					}
				}
			}
			dictionary_2[anchor2] = P_1;
		}
		hashSet_1.Clear();
		foreach (var anchor3 in anchors)
		{
			hashSet_1.Add(anchor3);
		}
		List<(int, int, int)> list = new List<(int, int, int)>();
		foreach (var (item, num2) in dictionary_2)
		{
			if (P_1 - num2 > 1500 || !hashSet_1.Contains(item))
			{
				list.Add(item);
			}
		}
		foreach (var item2 in list)
		{
			dictionary_2.Remove(item2);
		}
	}

	internal static async Task smethod_1960(CancellationToken P_0)
	{
		if (dictionary_2.Count == 0 || !smethod_1968(out var num, out var num2, out var num3))
		{
			return;
		}
		bool flag = smethod_1973();
		(float, float)? tuple = smethod_1971();
		if (!tuple.HasValue && !flag)
		{
			return;
		}
		int num4 = ClientCore.smethod_823();
		long tickCount = Environment.TickCount64;
		(int X, int Y, int Z)? tuple2 = null;
		double num5 = double.MaxValue;
		foreach (var key in dictionary_2.Keys)
		{
			if ((concurrentDictionary_2.TryGetValue(key, out var value) && tickCount - value < 1500) || smethod_1969(num, num2, num3, (double)key.X + 0.5, (double)key.Y + 0.5, (double)key.Z + 0.5) > 7.0 || !smethod_1964(key.X, key.Y, key.Z, num, num3, out (int, int, int) cell))
			{
				continue;
			}
			double num6 = (double)cell.Item1 + 0.5;
			double num7 = cell.Item2;
			double num8 = (double)cell.Item3 + 0.5;
			double num9 = smethod_1969(num, num2, num3, num6, num7, num8);
			if (num9 > 4.5)
			{
				continue;
			}
			double num10 = num9;
			if (!flag)
			{
				(float Yaw, float Pitch) tuple3 = AimCalculator.smethod_4256(num, num2, num3, num6, num7, num8, num4);
				float item = tuple3.Yaw;
				float item2 = tuple3.Pitch;
				double num11 = AimCalculator.smethod_4271(item - tuple.Value.Item1);
				double num12 = item2 - tuple.Value.Item2;
				num10 = Math.Sqrt(num11 * num11 + num12 * num12) * (180.0 / Math.PI);
				if (num10 > 45.0)
				{
					continue;
				}
			}
			if (!(num10 >= num5) && smethod_1965(cell))
			{
				num5 = num10;
				tuple2 = key;
			}
		}
		if (!tuple2.HasValue)
		{
			return;
		}
		concurrentDictionary_2[tuple2.Value] = tickCount;
		dictionary_2.Remove(tuple2.Value);
		int num13 = smethod_1991();
		if (num13 < 0)
		{
			Class881.smethod_4133(StringDecryptor.Decode_1168(), StringDecryptor.Decode_1171());
			return;
		}
		int num14;
		lock (@object)
		{
			num14 = int_0;
		}
		(float Yaw, float Pitch)? view = smethod_1971();
		int num15 = smethod_1979();
		int num16 = num15;
		try
		{
			_ = 1;
			try
			{
				num16 = await smethod_1984(num13, num16, P_0).ConfigureAwait(continueOnCapturedContext: false);
				await smethod_1961(tuple2.Value.X, tuple2.Value.Y, tuple2.Value.Z, num14, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			await smethod_1962(true, num15, num16).ConfigureAwait(continueOnCapturedContext: false);
			await smethod_1972(view, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static async Task<bool> smethod_1961(int P_0, int P_1, int P_2, int P_3, CancellationToken P_4)
	{
		if (!smethod_1968(out var num, out var _, out var num3))
		{
			return false;
		}
		if (!smethod_1964(P_0, P_1, P_2, num, num3, out (int, int, int) cell))
		{
			return false;
		}
		if (!smethod_1965(cell))
		{
			return false;
		}
		int num4 = cell.Item2 - 1;
		if (!(await smethod_1975((double)cell.Item1 + 0.5, cell.Item2, (double)cell.Item3 + 0.5, cell.Item1, num4, cell.Item3, P_4, cell).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		await smethod_1987(P_4).ConfigureAwait(continueOnCapturedContext: false);
		await Task.Delay(P_3, P_4).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	internal static async Task smethod_1962(bool P_0, int P_1, int P_2)
	{
		MemoryPool.smethod_4015(16);
		try
		{
			if (P_0 && P_1 >= 0 && P_1 != P_2)
			{
				await smethod_1984(P_1, P_2, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3606(), 485, StringDecryptor.Decode_3607());
		}
		finally
		{
			ClientCore.smethod_630(-1);
		}
	}

	internal static List<(int X, int Y, int Z)> smethod_1963()
	{
		List<(int, int, int)> list = new List<(int, int, int)>();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return list;
		}
		int num = (int)Math.Floor(tuple.Value.Item1);
		int num2 = (int)Math.Floor((double)tuple.Value.Item2 - 1.62);
		int num3 = (int)Math.Floor(tuple.Value.Item3);
		List<(int, int, int)> list2 = new List<(int, int, int)>();
		for (int i = num - 5; i <= num + 5; i++)
		{
			for (int j = num2 - 3; j <= num2 + 3; j++)
			{
				for (int k = num3 - 5; k <= num3 + 5; k++)
				{
					list2.Add((i, j, k));
				}
			}
		}
		foreach (var (item, tuple4) in ClientCore.smethod_434(list2))
		{
			if (tuple4.Item1 != null && smethod_1988(tuple4.Item1))
			{
				list.Add(item);
			}
		}
		return list;
	}

	internal static bool smethod_1964(int P_0, int P_1, int P_2, double P_3, double P_4, out (int X, int Y, int Z) cell)
	{
		double value = P_3 - ((double)P_0 + 0.5);
		double value2 = P_4 - ((double)P_2 + 0.5);
		cell = default((int, int, int));
		if (Math.Abs(value) < 0.5 && Math.Abs(value2) < 0.5)
		{
			return false;
		}
		cell = ((Math.Abs(value) >= Math.Abs(value2)) ? (X: P_0 + Math.Sign(value), Y: P_1, Z: P_2) : (X: P_0, Y: P_1, Z: P_2 + Math.Sign(value2)));
		return !smethod_1967(cell);
	}

	internal static bool smethod_1965((int X, int Y, int Z) cell)
	{
		(int, int, int) tuple = (cell.X, cell.Y - 1, cell.Z);
		Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary = ClientCore.smethod_434(new(int, int, int)[2] { cell, tuple });
		string item = dictionary[cell].Name;
		string item2 = dictionary[tuple].Name;
		if (item == null || item2 == null)
		{
			return false;
		}
		if (!smethod_1966(item))
		{
			return false;
		}
		if (!ClientCore.smethod_447(item2))
		{
			return !smethod_1988(item2);
		}
		return false;
	}

	internal static bool smethod_1966(string P_0)
	{
		if (!ClientCore.smethod_446(P_0))
		{
			return hashSet_1_0.Contains(ClientCore.smethod_449(P_0));
		}
		return true;
	}

	internal static bool smethod_1967((int X, int Y, int Z) cell)
	{
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return true;
		}
		double num = tuple.Value.Item1;
		double num2 = tuple.Value.Item3;
		double num3 = (double)tuple.Value.Item2 - 1.62;
		if (num + 0.3 > (double)cell.X && num - 0.3 < (double)(cell.X + 1) && num2 + 0.3 > (double)cell.Z && num2 - 0.3 < (double)(cell.Z + 1) && num3 + 1.8 > (double)cell.Y)
		{
			return num3 < (double)(cell.Y + 1);
		}
		return false;
	}

	internal static bool smethod_1968(out double P_0, out double P_1, out double P_2)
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

	internal static double smethod_1969(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5)
	{
		double num = P_0 - P_3;
		double num2 = P_1 - P_4;
		double num3 = P_2 - P_5;
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	[SpecialName]
	internal static bool smethod_1970()
	{
		if (ClientCore.smethod_387())
		{
			return ClientCore.smethod_388();
		}
		return false;
	}

	internal static (float Yaw, float Pitch)? smethod_1971()
	{
		if (!smethod_1970())
		{
			return null;
		}
		float? num = ClientCore.smethod_403();
		float? num2 = ClientCore.smethod_405();
		if (!num.HasValue || !num2.HasValue || !float.IsFinite(num.Value) || !float.IsFinite(num2.Value))
		{
			return null;
		}
		return (num.Value, num2.Value);
	}

	internal static async Task smethod_1972((float Yaw, float Pitch)? view, CancellationToken P_1)
	{
		if (bool_6)
		{
			bool_6 = false;
			TimerHelper.smethod_4208();
		}
		else if (view.HasValue)
		{
			try
			{
				await smethod_1977(view.Value.Yaw, view.Value.Pitch, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
		}
	}

	[SpecialName]
	internal static bool smethod_1973()
	{
		lock (@object)
		{
			return bool_4;
		}
	}

	internal static async Task<bool> smethod_1974(double P_0, double P_1, double P_2, CancellationToken P_3)
	{
		if (!smethod_1968(out var num, out var num2, out var num3))
		{
			return false;
		}
		(float Pitch, float Yaw) tuple = TimerHelper.smethod_4204(num, num2, num3, P_0, P_1, P_2);
		float item = tuple.Pitch;
		float item2 = tuple.Yaw;
		bool flag = TimerHelper.smethod_4200(item, item2) > 3f;
		if (!TimerHelper.smethod_4203(item, item2))
		{
			return false;
		}
		bool_6 = true;
		valueTuple_2 = (Pitch: item, Yaw: item2);
		await Task.Delay(flag ? 55 : 15, P_3).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	internal static async Task<bool> smethod_1975(double P_0, double P_1, double P_2, int P_3, int P_4, int P_5, CancellationToken P_6, (int X, int Y, int Z)? alt = null)
	{
		if (smethod_1973())
		{
			if (!(await smethod_1974(P_0, P_1, P_2, P_6).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return false;
			}
			return await smethod_1976(P_3, P_4, P_5, P_6, alt).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!smethod_1968(out var num, out var num2, out var num3))
		{
			return false;
		}
		int num4 = ClientCore.smethod_823();
		var (num5, num6) = AimCalculator.smethod_4256(num, num2, num3, P_0, P_1, P_2, num4);
		if (!(await smethod_1977(num5, num6, P_6).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		return await smethod_1976(P_3, P_4, P_5, P_6, alt).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<bool> smethod_1976(int P_0, int P_1, int P_2, CancellationToken P_3, (int X, int Y, int Z)? alt = null)
	{
		long num = Environment.TickCount64 + 120;
		while (Environment.TickCount64 < num)
		{
			Struct75? @struct = ClientCore.smethod_589();
			if (@struct.HasValue && @struct.Value.method_792())
			{
				Struct75 value = @struct.Value;
				if (value.int_0 == P_0 && value.int_1 == P_1 && value.int_2 == P_2)
				{
					return true;
				}
				if (alt.HasValue)
				{
					(int, int, int) valueOrDefault = alt.GetValueOrDefault();
					if (value.int_0 == valueOrDefault.Item1 && value.int_1 == valueOrDefault.Item2 && value.int_2 == valueOrDefault.Item3)
					{
						return true;
					}
				}
			}
			await Task.Delay(5, P_3).ConfigureAwait(continueOnCapturedContext: false);
		}
		return false;
	}

	internal static async Task<bool> smethod_1977(float P_0, float P_1, CancellationToken P_2)
	{
		if (!smethod_1970())
		{
			return false;
		}
		int num = ClientCore.smethod_823();
		P_1 = smethod_1978(P_1, num);
		Class396.smethod_1903(0.1);
		ClientCore.smethod_407(P_0);
		ClientCore.smethod_409(P_1);
		await Task.Delay(15, P_2).ConfigureAwait(continueOnCapturedContext: false);
		return true;
	}

	internal static float smethod_1978(float P_0, int P_1)
	{
		if (P_1 != 1 && P_1 != 2)
		{
			return Math.Clamp(P_0, -1.5393804f, 1.5393804f);
		}
		return Math.Clamp(P_0, 0.05f, 3.0915928f);
	}

	internal static int smethod_1979()
	{
		int num = ClientCore.smethod_969();
		if (num < 0 || num > 8)
		{
			num = ClientCore.smethod_631();
		}
		return num;
	}

	internal static bool smethod_1980()
	{
		return smethod_1982(smethod_1988);
	}

	internal static bool smethod_1981()
	{
		int num = smethod_1979();
		Struct77[] array = Class881.smethod_4121();
		if (array != null && num >= 0 && num < array.Length)
		{
			return smethod_1990(array[num]);
		}
		string text = ClientCore.smethod_656() ?? StringDecryptor.Decode_0();
		if (smethod_1989(text))
		{
			return !text.Contains(StringDecryptor.Decode_1170(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool smethod_1982(Func<string, bool> P_0)
	{
		if (P_0(ClientCore.smethod_656() ?? StringDecryptor.Decode_0()))
		{
			return true;
		}
		int num = smethod_1979();
		Struct77[] array = Class881.smethod_4121();
		if (array != null && num >= 0 && num < array.Length && !array[num].method_817())
		{
			return P_0(array[num].method_805());
		}
		return false;
	}

	internal static bool smethod_1983()
	{
		Class874.smethod_4086();
		return Class874.smethod_4079();
	}

	internal static async Task<int> smethod_1984(int P_0, int P_1, CancellationToken P_2)
	{
		if (P_0 == P_1 && smethod_1979() == P_0)
		{
			return P_0;
		}
		await task.ConfigureAwait(continueOnCapturedContext: false);
		ClientCore.smethod_630(P_0);
		task = MemoryPool.smethod_4018((P_0 + 1).ToString(), 12, P_2);
		long num = Environment.TickCount64 + 150;
		while (Environment.TickCount64 < num && smethod_1979() != P_0)
		{
			await Task.Delay(2, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		return P_0;
	}

	internal static ulong smethod_1985((int X, int Y, int Z) cell)
	{
		if (!ClientCore.smethod_434(new(int, int, int)[1] { cell }, true).TryGetValue(cell, out (string, ulong) value) || value.Item1 == null || !smethod_1988(value.Item1))
		{
			return 0uL;
		}
		return value.Item2;
	}

	internal static async Task<bool> smethod_1986((int X, int Y, int Z) cell, ulong P_1, CancellationToken P_2)
	{
		long num = Environment.TickCount64 + 500;
		while (Environment.TickCount64 < num)
		{
			ulong num2 = smethod_1985(cell);
			if (num2 != 0L && num2 != P_1)
			{
				return true;
			}
			await Task.Delay(3, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		return false;
	}

	internal static async Task smethod_1987(CancellationToken P_0)
	{
		if (bool_6)
		{
			TimerHelper.smethod_4203(valueTuple_2.Pitch, valueTuple_2.Yaw);
		}
		MemoryPool.smethod_4015(8);
		await Task.Delay(16, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		MemoryPool.smethod_4015(16);
	}

	internal static bool smethod_1988(string P_0)
	{
		return P_0.Contains(StringDecryptor.Decode_706(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool smethod_1989(string P_0)
	{
		string text = P_0.ToLowerInvariant();
		int num = text.IndexOf(':');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		return text == StringDecryptor.Decode_1171();
	}

	internal static bool smethod_1990(Struct77 P_0)
	{
		if (!P_0.method_817())
		{
			if (!string.IsNullOrEmpty(P_0.method_811()))
			{
				return smethod_1989(P_0.method_811());
			}
			if (smethod_1989(P_0.method_805()))
			{
				return !P_0.method_805().Contains(StringDecryptor.Decode_1170(), StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}

	internal static int smethod_1991()
	{
		Struct77[] array = Class881.smethod_4121();
		if (array == null)
		{
			return -1;
		}
		for (int i = 0; i < 9 && i < array.Length; i++)
		{
			if (smethod_1990(array[i]))
			{
				return i;
			}
		}
		return -1;
	}

	internal static void smethod_1992()
	{
		Class413 @class = Class413.smethod_1993();
		smethod_1948(@class.property_138, @class.property_139, @class.property_140, @class.property_141);
		smethod_1949(@class.property_142, @class.property_143);
		smethod_1950(@class.property_144);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_171()))
		{
			smethod_1951();
		}
		else
		{
			smethod_1952();
		}
	}
}
