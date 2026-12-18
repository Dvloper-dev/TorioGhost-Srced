using System;
using System.Diagnostics;
using System.IO;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns2;
using ns3;

namespace ns4;

public static class Class955
{
	[CompilerGenerated]
	internal static class Class956
	{
		public static Action action;

		public static Action action_0;

		public static Action action_1;

		public static Action action_2;

		public static Action action_3;

		public static Action action_4;

		public static Action action_5;

		public static Action action_6;

		public static Action action_7;

		public static Action action_8;

		public static Action action_9;

		public static Action action_10;

		public static Action action_11;

		public static Action action_12;

		public static Action action_13;

		public static Action action_14;

		public static Action action_15;

		public static Action action_16;

		public static Action action_17;

		public static Action action_18;

		public static Action action_19;

		public static Action action_20;

		public static Action action_21;

		public static Action action_22;

		public static Action action_23;

		public static Action action_24;

		public static Action action_25;

		public static Action action_26;

		public static Action action_27;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class957
	{
		public static readonly Class957 class957 = new Class957();

		public static TimerCallback timerCallback;

		public static TimerCallback timerCallback_0;

		internal void method_2358(object? P_0)
		{
			try
			{
				using Process process = Process.GetCurrentProcess();
				if (process.WorkingSet64 > 83886080)
				{
					GC.Collect(1, GCCollectionMode.Optimized, blocking: false, compacting: false);
				}
				smethod_4553(process);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3151(), 113, StringDecryptor.Decode_3847());
			}
		}

		internal void method_2359(object? P_0)
		{
			smethod_4556();
		}
	}

	[CompilerGenerated]
	internal sealed class Class958
	{
		public string @string;

		internal async Task? method_2360()
		{
			for (int i = 0; i < 10; i++)
			{
				try
				{
					if (File.Exists(@string))
					{
						File.Delete(@string);
					}
					break;
				}
				catch
				{
					await Task.Delay(500);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct421
	{
		public GCGenerationInfo[] array;
	}

	internal static int @int;

	internal static Timer? timer;

	internal const long @long = 157286400L;

	internal const long long_0 = 67108864L;

	internal static long long_1 = -4611686018427387904L;

	internal static Timer? timer_0;

	internal static readonly object @object = new object();

	public static void smethod_4548()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (!(commandLineArgs[i] == StringDecryptor.Decode_3143()) || i + 1 >= commandLineArgs.Length)
			{
				continue;
			}
			string @string = commandLineArgs[i + 1];
			Task.Run(async delegate
			{
				for (int j = 0; j < 10; j++)
				{
					try
					{
						if (File.Exists(@string))
						{
							File.Delete(@string);
						}
						break;
					}
					catch
					{
						await Task.Delay(500);
					}
				}
			});
			break;
		}
	}

	[SpecialName]
	public static bool smethod_4549()
	{
		return Volatile.Read(in @int) > 0;
	}

	public static void smethod_4550()
	{
		Interlocked.Increment(ref @int);
		try
		{
			smethod_4551();
		}
		finally
		{
			Interlocked.Decrement(ref @int);
		}
	}

	internal static void smethod_4551()
	{
		smethod_4564(StringDecryptor.Decode_1189(), Class419.smethod_2008);
		smethod_4564(StringDecryptor.Decode_1280(), Class520.smethod_2337);
		smethod_4564(StringDecryptor.Decode_2261(), Class427.smethod_2036);
		smethod_4564(StringDecryptor.Decode_2284(), Class465.smethod_2186);
		smethod_4564(StringDecryptor.Decode_2375(), Class220.smethod_1287);
		smethod_4564(StringDecryptor.Decode_2379(), Class233.smethod_1333);
		smethod_4564(StringDecryptor.Decode_2384(), Class263.smethod_1432);
		smethod_4564(StringDecryptor.Decode_1164(), Class396.smethod_1913);
		smethod_4564(StringDecryptor.Decode_1258(), Class506.smethod_2303);
		smethod_4564(StringDecryptor.Decode_1130(), Class359.smethod_1790);
		smethod_4564(StringDecryptor.Decode_3144(), Class902.sproperty_13.method_2268);
		smethod_4564(StringDecryptor.Decode_2241(), Class699.smethod_3357);
		smethod_4564(StringDecryptor.Decode_1289(), Class720.smethod_3485);
		smethod_4564(StringDecryptor.Decode_105(), Class448.smethod_2138);
		smethod_4564(StringDecryptor.Decode_1184(), Class415.smethod_1997);
		smethod_4564(StringDecryptor.Decode_1034(), Class327.smethod_1657);
		smethod_4564(StringDecryptor.Decode_1882(), Class733.smethod_3541);
		smethod_4564(StringDecryptor.Decode_1256(), Class500.smethod_2285);
		smethod_4564(StringDecryptor.Decode_1333(), Class694.smethod_3327);
		smethod_4564(StringDecryptor.Decode_2371(), Class238.smethod_1348);
		smethod_4564(StringDecryptor.Decode_1134(), Class364.smethod_1799);
		smethod_4564(StringDecryptor.Decode_1009(), Class310.smethod_1601);
		smethod_4564(StringDecryptor.Decode_1231(), Class461.smethod_2173);
		smethod_4564(StringDecryptor.Decode_2250(), Class473.smethod_2209);
		smethod_4564(StringDecryptor.Decode_3145(), Class89.smethod_107().method_279);
		smethod_4564(StringDecryptor.Decode_3146(), MemoryPool.smethod_4014);
		smethod_4564(StringDecryptor.Decode_3147(), ClientCore.smethod_156);
		smethod_4564(StringDecryptor.Decode_31(), Class294.smethod_1559);
		smethod_4564(StringDecryptor.Decode_1986(), Class793.smethod_3765);
		smethod_4564(StringDecryptor.Decode_1294(), Class565.smethod_2588);
		smethod_4564(StringDecryptor.Decode_3148(), BitHelper.smethod_1203);
	}

	public static void smethod_4552()
	{
		if (timer != null)
		{
			return;
		}
		timer = new Timer(delegate
		{
			try
			{
				using Process process = Process.GetCurrentProcess();
				if (process.WorkingSet64 > 83886080)
				{
					GC.Collect(1, GCCollectionMode.Optimized, blocking: false, compacting: false);
				}
				smethod_4553(process);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3151(), 113, StringDecryptor.Decode_3847());
			}
		}, null, TimeSpan.FromSeconds(15L), TimeSpan.FromSeconds(30L));
	}

	internal static void smethod_4553(Process P_0)
	{
		if (Environment.TickCount64 - long_1 >= 600000)
		{
			GCMemoryInfo gCMemoryInfo = GC.GetGCMemoryInfo(GCKind.Any);
			bool flag = ThreadWorker.sproperty_11.method_2210() || !WindowManager.sproperty_12.method_2244();
			if (gCMemoryInfo.FragmentedBytes >= (flag ? 67108864 : 157286400))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
				defaultInterpolatedStringHandler.AppendFormatted(gCMemoryInfo.FragmentedBytes / 1048576);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3149());
				defaultInterpolatedStringHandler.AppendFormatted(flag ? StringDecryptor.Decode_3150() : StringDecryptor.Decode_0());
				smethod_4554(defaultInterpolatedStringHandler.ToStringAndClear(), P_0);
			}
		}
	}

	public static void smethod_4554(string P_0, Process? proc = null)
	{
		long_1 = Environment.TickCount64;
		Stopwatch.StartNew();
		GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
		GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
	}

	public static void smethod_4555()
	{
		lock (@object)
		{
			if (timer_0 == null)
			{
				timer_0 = new Timer(delegate
				{
					smethod_4556();
				}, null, -1, -1);
			}
			timer_0.Change(3000, -1);
		}
	}

	internal static void smethod_4556()
	{
		try
		{
			Stopwatch.StartNew();
			smethod_4558();
			smethod_4557();
			GC.WaitForPendingFinalizers();
			smethod_4557();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3151(), 179, StringDecryptor.Decode_3152());
		}
	}

	internal static void smethod_4557()
	{
		long index = GC.GetGCMemoryInfo(GCKind.Background).Index;
		long index2 = GC.GetGCMemoryInfo(GCKind.FullBlocking).Index;
		GC.Collect(2, GCCollectionMode.Forced, blocking: false);
		long num = Environment.TickCount64 + 5000;
		while (Environment.TickCount64 < num && GC.GetGCMemoryInfo(GCKind.Background).Index == index && GC.GetGCMemoryInfo(GCKind.FullBlocking).Index == index2)
		{
			Thread.Sleep(20);
		}
	}

	internal static long smethod_4558()
	{
		using Process process = Process.GetCurrentProcess();
		return process.PrivateMemorySize64;
	}

	[Conditional("DEBUG")]
	internal static void smethod_4559(long P_0, long P_1)
	{
	}

	[Conditional("DEBUG")]
	internal static void smethod_4560(string P_0, long P_1, Process? proc)
	{
		using Process process = ((proc == null) ? Process.GetCurrentProcess() : null);
		(proc ?? process).Refresh();
	}

	[Conditional("DEBUG")]
	internal static void smethod_4561(Process P_0)
	{
	}

	[Conditional("DEBUG")]
	internal static void smethod_4562(Process P_0, string P_1)
	{
		GCMemoryInfo gCMemoryInfo = GC.GetGCMemoryInfo();
		GCGenerationInfo[] array = gCMemoryInfo.GenerationInfo.ToArray();
		_ = gCMemoryInfo.TotalCommittedBytes;
	}

	internal static string smethod_4563(long P_0)
	{
		try
		{
			(long Heaps, long BigBlocks, int BigCount, long Small, string BigSizes) tuple = Class992.smethod_4627();
			long item = tuple.Heaps;
			long item2 = tuple.BigBlocks;
			int item3 = tuple.BigCount;
			long item4 = tuple.Small;
			string item5 = tuple.BigSizes;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 6);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3153());
			defaultInterpolatedStringHandler.AppendFormatted((double)item / 1048576.0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3154());
			defaultInterpolatedStringHandler.AppendFormatted((double)item2 / 1048576.0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3155());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_368());
			defaultInterpolatedStringHandler.AppendFormatted(item5);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3156());
			defaultInterpolatedStringHandler.AppendFormatted((double)item4 / 1048576.0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3157());
			defaultInterpolatedStringHandler.AppendFormatted((double)P_0 / 1048576.0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		catch
		{
			return StringDecryptor.Decode_0();
		}
	}

	public static void smethod_4564(string P_0, Action P_1)
	{
		try
		{
			P_1();
		}
		catch (Exception)
		{
		}
	}

	[CompilerGenerated]
	internal static string smethod_4565(int P_0, ref Struct421 P_1)
	{
		if (P_0 >= P_1.array.Length)
		{
			return StringDecryptor.Decode_490();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
		defaultInterpolatedStringHandler.AppendFormatted((double)P_1.array[P_0].SizeAfterBytes / 1048576.0, StringDecryptor.Decode_1093());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
