using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;
using ns7;

namespace ns0;

internal static class Class233
{
	[CompilerGenerated]
	internal static class Class234
	{
		public static Func<int> func_1;
	}

	[CompilerGenerated]
	internal sealed class Class235
	{
		public CancellationToken cancellationToken;

		internal Task? method_961()
		{
			return smethod_1335(cancellationToken);
		}
	}

	public static readonly (string Name, string Keyword, bool On)[] array = new(string, string, bool)[9]
	{
		(StringDecryptor.Decode_742(), StringDecryptor.Decode_725(), true),
		(StringDecryptor.Decode_743(), StringDecryptor.Decode_720(), true),
		(StringDecryptor.Decode_744(), StringDecryptor.Decode_727(), false),
		(StringDecryptor.Decode_745(), StringDecryptor.Decode_202(), true),
		(StringDecryptor.Decode_746(), StringDecryptor.Decode_738(), true),
		(StringDecryptor.Decode_747(), StringDecryptor.Decode_728(), true),
		(StringDecryptor.Decode_398(), StringDecryptor.Decode_241(), true),
		(StringDecryptor.Decode_748(), StringDecryptor.Decode_739(), true),
		(StringDecryptor.Decode_749(), StringDecryptor.Decode_740(), false)
	};

	internal const int @int = 0;

	internal const long @long = 2000L;

	internal const long long_0 = 1500L;

	internal const int int_0 = 176;

	internal const int int_1 = 114;

	internal const int int_2 = 18;

	internal const int int_3 = 8;

	internal const int int_4 = 18;

	internal const int int_5 = 1000;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static HashSet<string> hashSet_1 = new HashSet<string>
	{
		StringDecryptor.Decode_725(),
		StringDecryptor.Decode_720(),
		StringDecryptor.Decode_202(),
		StringDecryptor.Decode_738(),
		StringDecryptor.Decode_728(),
		StringDecryptor.Decode_241(),
		StringDecryptor.Decode_739()
	};

	internal static (int Min, int Max) valueTuple_2 = (Min: 60, Max: 120);

	internal static int int_6 = 150;

	internal static bool bool_0 = true;

	internal static readonly Random random = new Random();

	internal static bool bool_1;

	internal static readonly string[] array_0 = new string[25]
	{
		StringDecryptor.Decode_519(),
		StringDecryptor.Decode_750(),
		StringDecryptor.Decode_751(),
		StringDecryptor.Decode_520(),
		StringDecryptor.Decode_535(),
		StringDecryptor.Decode_752(),
		StringDecryptor.Decode_537(),
		StringDecryptor.Decode_536(),
		StringDecryptor.Decode_753(),
		StringDecryptor.Decode_754(),
		StringDecryptor.Decode_530(),
		StringDecryptor.Decode_755(),
		StringDecryptor.Decode_531(),
		StringDecryptor.Decode_756(),
		StringDecryptor.Decode_532(),
		StringDecryptor.Decode_539(),
		StringDecryptor.Decode_521(),
		StringDecryptor.Decode_522(),
		StringDecryptor.Decode_523(),
		StringDecryptor.Decode_524(),
		StringDecryptor.Decode_525(),
		StringDecryptor.Decode_526(),
		StringDecryptor.Decode_527(),
		StringDecryptor.Decode_540(),
		StringDecryptor.Decode_542()
	};

	internal static readonly string[] array_1 = new string[12]
	{
		StringDecryptor.Decode_586(),
		StringDecryptor.Decode_757(),
		StringDecryptor.Decode_758(),
		StringDecryptor.Decode_759(),
		StringDecryptor.Decode_760(),
		StringDecryptor.Decode_761(),
		StringDecryptor.Decode_762(),
		StringDecryptor.Decode_763(),
		StringDecryptor.Decode_764(),
		StringDecryptor.Decode_765(),
		StringDecryptor.Decode_766(),
		StringDecryptor.Decode_767()
	};

	[SpecialName]
	public static bool smethod_1329()
	{
		return @bool;
	}

	public static bool smethod_1330(bool P_0)
	{
		Class236 @class = Class236.smethod_1340();
		lock (@object)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string[] array = (@class.property_49 ?? StringDecryptor.Decode_0()).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			foreach (string item in array)
			{
				hashSet.Add(item);
			}
			hashSet_1 = hashSet;
			valueTuple_2 = (Min: (int)Math.Min(@class.property_50.method_2637(), @class.property_50.method_2639()), Max: (int)Math.Max(@class.property_50.method_2637(), @class.property_50.method_2639()));
			int_6 = Math.Max(0, @class.property_51);
			bool_0 = @class.property_52;
		}
		if (P_0)
		{
			smethod_1331();
		}
		else
		{
			smethod_1332();
		}
		return true;
	}

	public static void smethod_1331()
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
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		Task.Run(() => smethod_1335(cancellationToken), cancellationToken);
	}

	public static void smethod_1332()
	{
		lock (@object)
		{
			if (@bool)
			{
				@bool = false;
				try
				{
					cancellationTokenSource?.Cancel();
					cancellationTokenSource?.Dispose();
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_718(), 93, StringDecryptor.Decode_569());
				}
				cancellationTokenSource = null;
			}
		}
	}

	public static void smethod_1333()
	{
		smethod_1332();
	}

	internal static int smethod_1334()
	{
		lock (@object)
		{
			return random.Next(valueTuple_2.Min, valueTuple_2.Max + 1);
		}
	}

	internal static async Task smethod_1335(CancellationToken P_0)
	{
		bool flag = false;
		long num = 0L;
		int num2 = -1;
		long num3 = 0L;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
				long tickCount = Environment.TickCount64;
				bool flag2 = ThreadWorker.sproperty_11.method_2210();
				if (flag2 && !flag)
				{
					num = tickCount;
				}
				flag = flag2;
				if (!flag2 || tickCount < num3 || MathUtility.smethod_4024() || !WindowManager.sproperty_12.method_2244() || DisposableResource.sproperty_14.method_2281() != 1)
				{
					continue;
				}
				var (num4, num5, num6) = Class81.sproperty_1;
				if (num5 != 0 || num4 == num2 || Math.Abs(num6 - num) > 1500)
				{
					continue;
				}
				int num7;
				lock (@object)
				{
					num7 = int_6;
				}
				if (tickCount - Math.Max(num6, num) < num7)
				{
					continue;
				}
				Class81.Class82 @class = Class81.smethod_69(num4);
				if (@class == null || @class.@long < num6 - 100)
				{
					if (tickCount - num6 > 2000)
					{
						num2 = num4;
					}
					continue;
				}
				int num8 = @class.array.Length / 9;
				bool flag3 = @class.array.Length % 9 != 0;
				if (!flag3)
				{
					int num9 = num8;
					bool flag4 = ((num9 == 3 || num9 == 6) ? true : false);
					flag3 = !flag4;
				}
				if (flag3)
				{
					num2 = num4;
				}
				else
				{
					if (MathUtility.smethod_4027())
					{
						continue;
					}
					if (!MathUtility.smethod_4050())
					{
						if (!bool_1)
						{
							NotificationManager.ShowNotification(StringDecryptor.Decode_3439(), 2.0);
						}
						bool_1 = true;
						num3 = tickCount + 1000;
						continue;
					}
					bool_1 = false;
					if (await MathUtility.semaphoreSlim.WaitAsync(0, P_0).ConfigureAwait(continueOnCapturedContext: false))
					{
						try
						{
							await smethod_1336(@class, num8, P_0).ConfigureAwait(continueOnCapturedContext: false);
						}
						finally
						{
							MathUtility.semaphoreSlim.Release();
						}
						num2 = num4;
					}
					continue;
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
	}

	internal static async Task<int> smethod_1336(Class81.Class82 P_0, int P_1, CancellationToken P_2)
	{
		HashSet<string> hashSet;
		bool flag;
		lock (@object)
		{
			hashSet = hashSet_1;
			flag = bool_0;
		}
		Struct77[] array = ClientCore.smethod_602();
		int num = 0;
		if (array != null)
		{
			for (int i = 0; i < 36 && i < array.Length; i++)
			{
				if (array[i].method_817())
				{
					num++;
				}
			}
		}
		List<(int X, int Y)> list = new List<(int, int)>();
		Class81.Struct23[] array2 = P_0.array;
		for (int j = 0; j < array2.Length; j++)
		{
			Class81.Struct23 @struct = array2[j];
			Class83.Struct24? struct2 = @struct.method_204();
			if (!struct2.HasValue)
			{
				continue;
			}
			Class83.Struct24 valueOrDefault = struct2.GetValueOrDefault();
			if (hashSet.Contains(smethod_1338((valueOrDefault.method_210().Length > 0) ? valueOrDefault.method_210() : valueOrDefault.method_212())))
			{
				if (num <= 0)
				{
					break;
				}
				if (!smethod_1337(@struct.method_202(), P_1, out var item, out var item2))
				{
					return 0;
				}
				list.Add((item, item2));
				num--;
			}
		}
		ProcessManager.smethod_4326(out var struct3);
		try
		{
			if (list.Count > 0)
			{
				await MathUtility.smethod_4041(list, MathUtility.Enum42.enum42, smethod_1334, smethod_1334(), P_2).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		finally
		{
			if (ThreadWorker.sproperty_11.method_2210())
			{
				if (!flag)
				{
					await MathUtility.smethod_4043(struct3.@int, struct3.int_0, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await Task.Delay(smethod_1334(), P_2).ConfigureAwait(continueOnCapturedContext: false);
					await MathUtility.smethod_4036().ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		return list.Count;
	}

	internal static bool smethod_1337(int P_0, int P_1, out int P_2, out int P_3)
	{
		P_2 = (P_3 = 0);
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 100 || tuple.Value.Item4 < 100)
		{
			return false;
		}
		double num = MathUtility.smethod_4049(tuple.Value.Item3, tuple.Value.Item4);
		int num2 = 114 + P_1 * 18;
		double num3 = (Math.Ceiling((double)tuple.Value.Item3 / num) - 176.0) / 2.0;
		double num4 = (Math.Ceiling((double)tuple.Value.Item4 / num) - (double)num2) / 2.0;
		double num5 = num3 + 8.0 + (double)(P_0 % 9 * 18) + 9.0 - 1.0;
		double num6 = num4 + 18.0 + (double)(P_0 / 9 * 18) + 9.0 - 1.0;
		P_2 = tuple.Value.Item1 + (int)Math.Round(num5 * num);
		P_3 = tuple.Value.Item2 + (int)Math.Round(num6 * num);
		return true;
	}

	internal static string smethod_1338(string P_0)
	{
		string text = Class1001.smethod_4654(P_0);
		bool flag = text.EndsWith(StringDecryptor.Decode_556()) || text.EndsWith(StringDecryptor.Decode_557()) || text.EndsWith(StringDecryptor.Decode_558()) || text.EndsWith(StringDecryptor.Decode_559());
		if (!flag)
		{
			bool flag2 = ((text == StringDecryptor.Decode_455() || text == StringDecryptor.Decode_719()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return StringDecryptor.Decode_720();
		}
		flag = text.EndsWith(StringDecryptor.Decode_584()) || text.EndsWith(StringDecryptor.Decode_581());
		if (!flag)
		{
			bool flag2 = ((text == StringDecryptor.Decode_721() || text == StringDecryptor.Decode_722() || text == StringDecryptor.Decode_723() || text == StringDecryptor.Decode_724()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return StringDecryptor.Decode_725();
		}
		flag = text.EndsWith(StringDecryptor.Decode_580()) || text.EndsWith(StringDecryptor.Decode_582()) || text.EndsWith(StringDecryptor.Decode_583());
		if (!flag)
		{
			bool flag2 = ((text == StringDecryptor.Decode_577() || text == StringDecryptor.Decode_570() || text == StringDecryptor.Decode_726()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return StringDecryptor.Decode_727();
		}
		if (text.Contains(StringDecryptor.Decode_515()))
		{
			return StringDecryptor.Decode_728();
		}
		flag = text.Contains(StringDecryptor.Decode_729());
		if (!flag)
		{
			bool flag2 = ((text == StringDecryptor.Decode_730() || text == StringDecryptor.Decode_731() || text == StringDecryptor.Decode_732() || text == StringDecryptor.Decode_733() || text == StringDecryptor.Decode_734()) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return StringDecryptor.Decode_241();
		}
		if (text.EndsWith(StringDecryptor.Decode_735()) || text.EndsWith(StringDecryptor.Decode_736()) || text.StartsWith(StringDecryptor.Decode_737()) || Array.IndexOf(array_0, text) >= 0)
		{
			return StringDecryptor.Decode_738();
		}
		if (Array.IndexOf(array_1, text) >= 0)
		{
			return StringDecryptor.Decode_739();
		}
		if (ClientCore.smethod_342(P_0))
		{
			return StringDecryptor.Decode_202();
		}
		return StringDecryptor.Decode_740();
	}

	internal static void smethod_1339()
	{
		smethod_1330(NotificationState.smethod_4609(StringDecryptor.Decode_741()));
	}
}
