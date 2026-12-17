using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Interop;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class877
{
	private struct Struct378
	{
		public ushort @ushort;

		public ushort ushort_0;

		public uint @uint;

		public nint nint;
	}

	[CompilerGenerated]
	private static class Class878
	{
		public static ThreadStart threadStart;

		public static HwndSourceHook hwndSourceHook;
	}

	private const int @int = 255;

	private const uint @uint = 268435459u;

	private const uint uint_0 = 0u;

	private const uint uint_1 = 256u;

	private const ushort @ushort = 1;

	private const int int_0 = 24;

	private const int int_1 = 36;

	private const int int_2 = 40;

	private static readonly object @object = new object();

	private static int int_3;

	private static long @long;

	private static long long_0;

	private static long long_1;

	[CompilerGenerated]
	private static bool @bool;

	[DllImport("user32.dll", EntryPoint = "RegisterRawInputDevices", SetLastError = true)]
	private static extern bool smethod_4092(Struct378[] P_0, uint P_1, uint P_2);

	[DllImport("user32.dll", EntryPoint = "GetRawInputData")]
	private unsafe static extern uint smethod_4093(nint P_0, uint P_1, byte* P_2, ref uint P_3, uint P_4);

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_4094()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_4095(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	public static long smethod_4096()
	{
		return Interlocked.Read(in long_1);
	}

	public static void smethod_4097()
	{
		if (Interlocked.Exchange(ref int_3, 1) != 1)
		{
			Thread thread = new Thread(smethod_4099);
			thread.IsBackground = true;
			thread.Name = StringDecryptor.Decode_2959();
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
		}
	}

	public static (int Dx, int Dy) smethod_4098()
	{
		lock (@object)
		{
			(int, int) result = ((int)@long, (int)long_0);
			@long = (long_0 = 0L);
			return result;
		}
	}

	private static void smethod_4099()
	{
		try
		{
			HwndSourceParameters parameters = new HwndSourceParameters(StringDecryptor.Decode_2960());
			parameters.ParentWindow = new IntPtr(-3);
			parameters.WindowStyle = 0;
			HwndSource hwndSource = new HwndSource(parameters);
			hwndSource.AddHook(smethod_4100);
			if (smethod_4092(new Struct378[1]
			{
				new Struct378
				{
					@ushort = 1,
					ushort_0 = 2,
					@uint = 256u,
					nint = hwndSource.Handle
				}
			}, 1u, (uint)Marshal.SizeOf<Struct378>()))
			{
				smethod_4095(true);
				Dispatcher.Run();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			smethod_4095(false);
		}
	}

	private unsafe static nint smethod_4100(nint P_0, int P_1, nint P_2, nint P_3, ref bool P_4)
	{
		if (P_1 != 255)
		{
			return IntPtr.Zero;
		}
		byte* ptr = stackalloc byte[64];
		uint num = 64u;
		if (smethod_4093(P_3, 268435459u, ptr, ref num, 24u) == uint.MaxValue || num < 44)
		{
			return IntPtr.Zero;
		}
		if (*(uint*)ptr != 0)
		{
			return IntPtr.Zero;
		}
		if (*(IntPtr*)(ptr + 8) == (IntPtr)IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		if ((((ushort*)ptr)[12] & 1) != 0)
		{
			return IntPtr.Zero;
		}
		int num2 = ((int*)ptr)[9];
		int num3 = ((int*)ptr)[10];
		if (num2 == 0 && num3 == 0)
		{
			return IntPtr.Zero;
		}
		lock (@object)
		{
			@long += num2;
			long_0 += num3;
		}
		Interlocked.Exchange(ref long_1, Environment.TickCount64);
		return IntPtr.Zero;
	}
}
