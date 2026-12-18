using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class941
{
	internal struct Struct417
	{
		public uint @uint;

		public uint uint_0;

		public uint uint_1;
	}

	internal const uint @uint = 2u;

	internal const uint uint_0 = 2031619u;

	[ThreadStatic]
	internal static nint nint;

	internal const double @double = 0.001;

	internal const double double_0 = 0.05;

	internal const int @int = 4;

	internal const uint uint_1 = 4u;

	[DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerExW", SetLastError = true)]
	internal static extern nint smethod_4499(nint P_0, nint P_1, uint P_2, uint P_3);

	[DllImport("kernel32.dll", EntryPoint = "SetWaitableTimer", SetLastError = true)]
	internal static extern bool smethod_4500(nint P_0, ref long P_1, int P_2, nint P_3, nint P_4, bool P_5);

	[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject")]
	internal static extern uint smethod_4501(nint P_0, uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	internal static extern bool smethod_4502(nint P_0);

	public static double smethod_4503()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	public static void smethod_4504(double P_0)
	{
		if (P_0 <= 0.0)
		{
			return;
		}
		if (nint == IntPtr.Zero)
		{
			nint = smethod_4499(IntPtr.Zero, IntPtr.Zero, 2u, 2031619u);
		}
		if (nint != IntPtr.Zero)
		{
			long num = -(long)(P_0 * 10000.0);
			if (smethod_4500(nint, ref num, 0, IntPtr.Zero, IntPtr.Zero, false))
			{
				smethod_4501(nint, (uint)Math.Min(2147483647.0, Math.Ceiling(P_0) + 100.0));
				return;
			}
		}
		Thread.Sleep(Math.Max(1, (int)P_0));
	}

	public static void smethod_4505(double P_0, CancellationToken P_1 = default(CancellationToken))
	{
		while (!P_1.IsCancellationRequested)
		{
			double num = P_0 - smethod_4503();
			if (num <= 0.001)
			{
				break;
			}
			smethod_4504(Math.Min(num - 0.001, 0.05) * 1000.0);
		}
		while (smethod_4503() < P_0 && !P_1.IsCancellationRequested)
		{
			Thread.SpinWait(10);
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "SetProcessInformation", SetLastError = true)]
	internal static extern bool smethod_4506(nint P_0, int P_1, ref Struct417 P_2, int P_3);

	public static void smethod_4507()
	{
		try
		{
			ProcessManager.smethod_4392(1u);
			Struct417 @struct = new Struct417
			{
				@uint = 1u,
				uint_0 = 4u,
				uint_1 = 0u
			};
			smethod_4506(Process.GetCurrentProcess().Handle, 4, ref @struct, Marshal.SizeOf<Struct417>());
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3113(), 79, StringDecryptor.Decode_3114());
		}
	}

	public static void smethod_4508()
	{
		if (nint != IntPtr.Zero)
		{
			smethod_4502(nint);
			nint = IntPtr.Zero;
		}
	}
}
