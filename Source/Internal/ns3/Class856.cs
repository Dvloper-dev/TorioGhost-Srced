using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

public sealed class MemoryPool : IDisposable
{
	public const int @int = 1;

	public const int int_0 = 2;

	public const int int_1 = 4;

	public const int int_2 = 8;

	public const int int_3 = 16;

	public const ulong @ulong = 2882343476uL;

	internal const uint @uint = 0u;

	internal const uint uint_0 = 1u;

	internal const uint uint_1 = 2u;

	internal static readonly object @object = new object();

	internal static MemoryPool? class856;

	internal Class855 class855;

	internal PriorityQueue<Class854, (int Priority, long Seq)> priorityQueue_2 = new PriorityQueue<Class854, (int, long)>();

	internal object object_0 = new object();

	internal SemaphoreSlim semaphoreSlim = new SemaphoreSlim(0, 1);

	internal object object_1 = new object();

	internal CancellationTokenSource? cancellationTokenSource;

	internal Task? task;

	internal long @long;

	internal bool @bool;

	internal long long_0;

	internal double @double;

	internal const int int_4 = 16;

	public MemoryPool(Class855? P_0 = null)
	{
		class855 = P_0 ?? new Class855();
	}

	[SpecialName]
	public static MemoryPool smethod_4013()
	{
		lock (@object)
		{
			if (class856 == null)
			{
				class856 = new MemoryPool();
				class856.method_2112();
			}
			return class856;
		}
	}

	public static void smethod_4014()
	{
		lock (@object)
		{
			class856?.Dispose();
			class856 = null;
		}
	}

	public void method_2112()
	{
		if (!@bool)
		{
			@bool = true;
			cancellationTokenSource = new CancellationTokenSource();
			try
			{
				ProcessManager.smethod_4392(1u);
			}
			catch
			{
			}
			task = Task.Run(() => method_2116(cancellationTokenSource.Token));
		}
	}

	public void method_2113()
	{
		if (!@bool)
		{
			return;
		}
		@bool = false;
		cancellationTokenSource?.Cancel();
		try
		{
			task?.Wait(2000);
		}
		catch
		{
		}
		task = null;
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
		try
		{
			ProcessManager.smethod_4393(1u);
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		method_2113();
		GC.SuppressFinalize(this);
	}

	public void method_2114(int P_0, int P_1 = 0, int P_2 = 0, Enum41 P_3 = Enum41.enum41_0, Action? P_4 = null)
	{
		if (!@bool)
		{
			smethod_4015(P_0, P_1, P_2);
			P_4?.Invoke();
			return;
		}
		lock (object_0)
		{
			PriorityQueue<Class854, (int Priority, long Seq)> priorityQueue = priorityQueue_2;
			Class854 @class = new Class854();
			@class.method_2103(P_0);
			@class.method_2105(P_1);
			@class.method_2107(P_2);
			@class.method_2109(P_4);
			priorityQueue.Enqueue(@class, (0 - P_3, Interlocked.Increment(ref @long)));
		}
		if (semaphoreSlim.CurrentCount != 0)
		{
			return;
		}
		try
		{
			semaphoreSlim.Release();
		}
		catch (SemaphoreFullException)
		{
		}
	}

	public (double VSyncHz, double VSyncPeriodMs, long SendCount, bool IsActive) method_2115()
	{
		lock (object_1)
		{
			return (VSyncHz: class855.method_2111(), VSyncPeriodMs: class855.method_2110() * 1000.0, SendCount: long_0, IsActive: @bool);
		}
	}

	public static bool smethod_4015(int P_0, int P_1 = 0, int P_2 = 0)
	{
		if ((P_0 & 0x1E) != 0)
		{
			bool flag = false;
			if ((P_0 & 2) != 0 && Class879.smethod_4103(true, true))
			{
				P_0 &= -3;
				flag = true;
			}
			if ((P_0 & 4) != 0 && Class879.smethod_4103(true, false))
			{
				P_0 &= -5;
				flag = true;
			}
			if ((P_0 & 8) != 0 && Class879.smethod_4103(false, true))
			{
				P_0 &= -9;
				flag = true;
				Class874.smethod_4081(true);
			}
			if ((P_0 & 0x10) != 0 && Class879.smethod_4103(false, false))
			{
				P_0 &= -17;
				flag = true;
				Class874.smethod_4081(false);
			}
			if (flag && (P_0 & -32769) == 0)
			{
				return true;
			}
		}
		ProcessManager.Struct412 @struct = new ProcessManager.Struct412
		{
			@uint = 0u,
			struct411 = new ProcessManager.Struct411
			{
				struct408 = new ProcessManager.Struct408
				{
					@int = P_1,
					int_0 = P_2,
					@uint = 0u,
					uint_0 = (uint)P_0,
					uint_1 = 0u,
					nuint = 2882343476u
				}
			}
		};
		return ProcessManager.smethod_4324(1u, new ProcessManager.Struct412[1] { @struct }, Marshal.SizeOf<ProcessManager.Struct412>()) == 1;
	}

	public static bool smethod_4016(int P_0)
	{
		ProcessManager.Struct412 @struct = new ProcessManager.Struct412
		{
			@uint = 0u,
			struct411 = new ProcessManager.Struct411
			{
				struct408 = new ProcessManager.Struct408
				{
					@uint = (uint)P_0,
					uint_0 = 2048u,
					nuint = 2882343476u
				}
			}
		};
		return ProcessManager.smethod_4324(1u, new ProcessManager.Struct412[1] { @struct }, Marshal.SizeOf<ProcessManager.Struct412>()) == 1;
	}

	public static bool smethod_4017(short P_0, bool P_1)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (Class879.smethod_4102(P_0, P_1))
		{
			return true;
		}
		ushort ushort_ = (ushort)ProcessManager.smethod_4333((uint)P_0, 0u);
		ProcessManager.Struct412 @struct = new ProcessManager.Struct412
		{
			@uint = 1u,
			struct411 = new ProcessManager.Struct411
			{
				struct409 = new ProcessManager.Struct409
				{
					@ushort = (ushort)P_0,
					ushort_0 = ushort_,
					@uint = ((!P_1) ? 2u : 0u),
					uint_0 = 0u,
					nuint = 2882343476u
				}
			}
		};
		return ProcessManager.smethod_4324(1u, new ProcessManager.Struct412[1] { @struct }, Marshal.SizeOf<ProcessManager.Struct412>()) == 1;
	}

	public static async Task smethod_4018(string P_0, int P_1 = 10, CancellationToken P_2 = default(CancellationToken))
	{
		short num = UtilityHelper.smethod_4012(P_0);
		if (num == 0)
		{
			return;
		}
		bool flag = UtilityHelper.smethod_3984();
		UtilityHelper.smethod_3985(true);
		try
		{
			smethod_4017(num, true);
			try
			{
				await Task.Delay(Math.Clamp(P_1, 16, 250), P_2).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			smethod_4017(num, false);
		}
		finally
		{
			await Task.Delay(25).ConfigureAwait(continueOnCapturedContext: false);
			UtilityHelper.smethod_3985(flag);
		}
	}

	internal async Task method_2116(CancellationToken P_0)
	{
		double num;
		try
		{
			num = class855.method_2110();
		}
		catch
		{
			num = 1.0 / 60.0;
		}
		double num2 = smethod_4019() + num;
		while (!P_0.IsCancellationRequested)
		{
			bool flag;
			lock (object_0)
			{
				flag = priorityQueue_2.Count == 0;
			}
			if (flag)
			{
				try
				{
					await semaphoreSlim.WaitAsync(P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				double num3 = smethod_4019() - num2;
				if (num3 > 0.0)
				{
					num2 += Math.Ceiling(num3 / num) * num;
				}
			}
			double num4 = smethod_4019();
			double num5 = num2 - num4;
			if (num5 > 0.0001)
			{
				try
				{
					await Task.Delay(TimeSpan.FromSeconds(Math.Max(0.0, num5 - 0.0005)), P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				while (smethod_4019() < num2 && !P_0.IsCancellationRequested)
				{
				}
			}
			num2 += num;
			List<Class854> list = new List<Class854>(10);
			lock (object_0)
			{
				while (list.Count < 10 && priorityQueue_2.Count > 0)
				{
					list.Add(priorityQueue_2.Dequeue());
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			foreach (Class854 item in list)
			{
				try
				{
					smethod_4015(item.method_2102(), item.method_2104(), item.method_2106());
					item.method_2108()?.Invoke();
				}
				catch (Exception ex3)
				{
					MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3821(), 357, StringDecryptor.Decode_3822());
				}
			}
			lock (object_1)
			{
				long_0 += list.Count;
				@double = smethod_4019();
			}
		}
	}

	internal static double smethod_4019()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	[CompilerGenerated]
	internal Task? method_2117()
	{
		return method_2116(cancellationTokenSource.Token);
	}
}
