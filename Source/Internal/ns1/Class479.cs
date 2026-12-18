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

internal static class Class479
{
	internal sealed class Class480
	{
		public nint nint;

		public nint nint_0;

		public int @int;

		public string @string = StringDecryptor.Decode_0();

		public long @long;
	}

	[CompilerGenerated]
	internal static class Class481
	{
		public static Action action;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class482
	{
		public static readonly Class482 class482 = new Class482();

		public static Func<Task?> func_1;

		internal async Task? method_1314()
		{
			for (int i = 0; i < 10; i++)
			{
				if (i > 0)
				{
					await Task.Delay(40).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (smethod_2221() && ClientCore.smethod_823() == 0)
				{
					(float, float, float, nint)? tuple = ClientCore.smethod_690();
					if (tuple.HasValue && smethod_2236(tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3, tuple.Value.Item4))
					{
						break;
					}
					continue;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class483
	{
		public CancellationToken cancellationToken;

		internal void method_1315()
		{
			smethod_2235(cancellationToken);
		}
	}

	internal static readonly object @object = new object();

	internal static bool @bool = false;

	internal static string @string = StringDecryptor.Decode_966();

	internal static double @double = 8.0;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static long @long = 0L;

	internal static long long_0 = 0L;

	internal static readonly Dictionary<nint, Class480> dictionary_2 = new Dictionary<nint, Class480>();

	internal static long long_1 = 0L;

	internal const long long_2 = 10000L;

	[SpecialName]
	public static bool smethod_2221()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	public static void smethod_2222(bool P_0, string P_1, double P_2, int P_3 = 0)
	{
		lock (@object)
		{
			@bool = P_0;
			@string = (string.IsNullOrWhiteSpace(P_1) ? StringDecryptor.Decode_966() : P_1.Trim().ToLowerInvariant());
			@double = Math.Clamp(P_2, 1.0, 8.0);
		}
		if (P_0)
		{
			ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
			string text = StringDecryptor.Decode_1244();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(@double, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1202());
			@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
			smethod_2223();
		}
		else
		{
			smethod_2224();
		}
	}

	public static void smethod_2223()
	{
		smethod_2226();
		smethod_2233();
		string text;
		lock (@object)
		{
			text = @string;
		}
		if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1245(), text, smethod_2227));
		}
	}

	public static void smethod_2224()
	{
		smethod_2226();
		smethod_2234();
	}

	public static void smethod_2225(string P_0)
	{
		lock (@object)
		{
			@string = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_966() : P_0.Trim().ToLowerInvariant());
		}
		if (smethod_2221())
		{
			smethod_2223();
		}
	}

	internal static void smethod_2226()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1245());
	}

	internal static void smethod_2227()
	{
		if (smethod_2221() && !ThreadWorker.sproperty_11.method_2210() && !Class726.smethod_3517() && WindowManager.sproperty_12.method_2244() && ClientCore.smethod_823() == 0 && (ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_0()).Contains(StringDecryptor.Decode_1205()))
		{
			smethod_2232();
		}
	}

	public static void smethod_2228()
	{
		if (smethod_2221() && ClientCore.smethod_823() == 0)
		{
			smethod_2232();
		}
	}

	internal static void smethod_2229(nint P_0)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_1 < 100)
		{
			return;
		}
		long_1 = tickCount;
		List<(float, float, float, nint, string)> item = ClientCore.smethod_836(P_0).Entities;
		lock (dictionary_2)
		{
			if (item != null)
			{
				foreach (var item2 in item)
				{
					if (item2.Item4 == IntPtr.Zero || item2.Item4 == P_0)
					{
						continue;
					}
					if (dictionary_2.TryGetValue(item2.Item4, out Class480 value) && value.@int != 0)
					{
						value.@long = tickCount;
						value.@string = item2.Item5;
						continue;
					}
					int num = smethod_2230(item2.Item4, item2.Item1, item2.Item2, item2.Item3);
					byte[] array = ClientCore.smethod_160(item2.Item4, 8);
					if (num != 0 && array != null)
					{
						dictionary_2[item2.Item4] = new Class480
						{
							nint = item2.Item4,
							nint_0 = (nint)BitConverter.ToInt64(array, 0),
							@int = num,
							@string = item2.Item5,
							@long = tickCount
						};
					}
				}
			}
			List<nint> list = null;
			foreach (KeyValuePair<nint, Class480> item3 in dictionary_2)
			{
				if (tickCount - item3.Value.@long > 10000)
				{
					(list ?? (list = new List<nint>())).Add(item3.Key);
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (nint item4 in list)
			{
				dictionary_2.Remove(item4);
			}
		}
	}

	internal static int smethod_2230(nint P_0, float P_1, float P_2, float P_3)
	{
		byte[] array = ClientCore.smethod_160(P_0 + 1344, 160);
		if (array == null)
		{
			return 0;
		}
		for (int i = 0; i + 12 <= array.Length; i += 4)
		{
			if (BitConverter.ToSingle(array, i) == P_1 && BitConverter.ToSingle(array, i + 4) == P_2 && BitConverter.ToSingle(array, i + 8) == P_3)
			{
				return 1344 + i;
			}
		}
		return 0;
	}

	internal static List<(float X, float Y, float Z, nint Ptr, string Name)> smethod_2231(nint P_0)
	{
		List<(float, float, float, nint, string)> list = new List<(float, float, float, nint, string)>();
		HashSet<nint> hashSet = new HashSet<nint>();
		List<(float, float, float, nint, string)> item = Class964.smethod_4589(P_0, StringDecryptor.Decode_1246()).Entities;
		if (item != null)
		{
			foreach (var item2 in item)
			{
				if (hashSet.Add(item2.Item4))
				{
					list.Add(item2);
				}
			}
		}
		long tickCount = Environment.TickCount64;
		lock (dictionary_2)
		{
			foreach (Class480 value in dictionary_2.Values)
			{
				if (value.nint == P_0 || hashSet.Contains(value.nint) || tickCount - value.@long > 10000)
				{
					continue;
				}
				byte[] array = ClientCore.smethod_160(value.nint, 8);
				if (array == null || (nint)BitConverter.ToInt64(array, 0) != value.nint_0)
				{
					continue;
				}
				byte[] array2 = ClientCore.smethod_160(value.nint + value.@int, 12);
				if (array2 != null)
				{
					float num = BitConverter.ToSingle(array2, 0);
					float num2 = BitConverter.ToSingle(array2, 4);
					float num3 = BitConverter.ToSingle(array2, 8);
					if (AimCalculator.smethod_4263(num, num2, num3))
					{
						hashSet.Add(value.nint);
						list.Add((num, num2, num3, value.nint, value.@string));
					}
				}
			}
			return list;
		}
	}

	internal static void smethod_2232()
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (long_0 <= 0 || !((double)(timestamp - long_0) / (double)Stopwatch.Frequency < 1.2))
		{
			Interlocked.Exchange(ref @long, timestamp);
		}
	}

	internal static void smethod_2233()
	{
		smethod_2234();
		cancellationTokenSource = new CancellationTokenSource();
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		Task.Run(delegate
		{
			smethod_2235(cancellationToken);
		}, cancellationToken);
	}

	internal static void smethod_2234()
	{
		cancellationTokenSource?.Cancel();
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
	}

	internal static void smethod_2235(CancellationToken P_0)
	{
		double num = double.NaN;
		double num2 = double.NaN;
		double num3 = double.NaN;
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				Thread.Sleep(5);
				if (!smethod_2221() || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517() || !WindowManager.sproperty_12.method_2244())
				{
					continue;
				}
				(float, float, float, nint)? tuple = ClientCore.smethod_690();
				if (!tuple.HasValue)
				{
					num = double.NaN;
					continue;
				}
				double num4 = tuple.Value.Item1;
				double num5 = tuple.Value.Item2;
				double num6 = tuple.Value.Item3;
				smethod_2229(tuple.Value.Item4);
				if (double.IsNaN(num))
				{
					num = num4;
					num2 = num5;
					num3 = num6;
					continue;
				}
				double num7 = num4 - num;
				double num8 = num5 - num2;
				double num9 = num6 - num3;
				double num10 = num7 * num7 + num8 * num8 + num9 * num9;
				long num11 = Interlocked.Read(in @long);
				if (num11 <= 0)
				{
					goto IL_0184;
				}
				long timestamp = Stopwatch.GetTimestamp();
				if ((double)(timestamp - num11) / (double)Stopwatch.Frequency <= 5.0)
				{
					if (!(num10 >= 4.0))
					{
						goto IL_0184;
					}
					Interlocked.Exchange(ref @long, 0L);
					Interlocked.Exchange(ref long_0, timestamp);
					num = num4;
					num2 = num5;
					num3 = num6;
					Task.Run(async delegate
					{
						for (int i = 0; i < 10; i++)
						{
							if (i > 0)
							{
								await Task.Delay(40).ConfigureAwait(continueOnCapturedContext: false);
							}
							if (!smethod_2221() || ClientCore.smethod_823() != 0)
							{
								break;
							}
							(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
							if (tuple2.HasValue && smethod_2236(tuple2.Value.Item1, tuple2.Value.Item2, tuple2.Value.Item3, tuple2.Value.Item4))
							{
								break;
							}
						}
					});
					continue;
				}
				Interlocked.Exchange(ref @long, 0L);
				goto IL_0184;
				IL_0184:
				num = num4;
				num2 = num5;
				num3 = num6;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_1247(), 370, StringDecryptor.Decode_1248());
			}
		}
	}

	internal static bool smethod_2236(double P_0, double P_1, double P_2, nint P_3)
	{
		double num;
		lock (@object)
		{
			num = @double;
		}
		List<(float, float, float, nint, string)> list = smethod_2231(P_3);
		if (list.Count == 0)
		{
			return false;
		}
		(float, float, float, nint, string)? tuple = null;
		double num2 = num * num;
		foreach (var item in list)
		{
			if (!Class964.smethod_4586(item.Item4, item.Item5))
			{
				double num3 = (double)item.Item1 - P_0;
				double num4 = (double)item.Item2 - P_1;
				double num5 = (double)item.Item3 - P_2;
				double num6 = num3 * num3 + num4 * num4 + num5 * num5;
				if (num6 <= num2)
				{
					num2 = num6;
					tuple = item;
				}
			}
		}
		if (!tuple.HasValue)
		{
			return false;
		}
		smethod_2237(tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3, P_0, P_1, P_2);
		return true;
	}

	internal static void smethod_2237(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5)
	{
		var (num, num2) = AimCalculator.smethod_4256(P_3, P_4 + 1.62, P_5, P_0, P_1 + 1.2, P_2);
		if (float.IsFinite(num) && float.IsFinite(num2))
		{
			ClientCore.smethod_407(num);
			ClientCore.smethod_409(num2);
		}
	}

	internal static void smethod_2238()
	{
		smethod_2222(NotificationState.smethod_4609(StringDecryptor.Decode_1246()), NotificationState.smethod_4610(StringDecryptor.Decode_86()), Class484.smethod_2239().property_229);
	}
}
