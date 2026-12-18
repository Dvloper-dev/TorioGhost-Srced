using System;
using System.Runtime.CompilerServices;
using System.Threading;
using ns0;
using ns3;

namespace ns4;

internal static class Class963
{
	internal const long @long = 400L;

	internal const long long_0 = 1500L;

	internal static long long_1;

	internal static long long_2;

	internal static long long_3;

	internal static long long_4;

	public static void smethod_4577(nint P_0)
	{
		if (P_0 != IntPtr.Zero)
		{
			Interlocked.Exchange(ref long_3, P_0);
			Interlocked.Exchange(ref long_4, Environment.TickCount64);
		}
	}

	public static void smethod_4578(ref bool P_0)
	{
		bool flag = (ProcessManager.smethod_4325(1) & 0x8000) != 0;
		if (flag && !P_0)
		{
			smethod_4579();
		}
		P_0 = default!;
	}

	public static void smethod_4579()
	{
		nint num = ClientCore.smethod_202();
		if (num != IntPtr.Zero)
		{
			smethod_4577(num);
		}
	}

	[SpecialName]
	public static nint smethod_4580()
	{
		if (Environment.TickCount64 - Interlocked.Read(in long_4) > 1500)
		{
			return smethod_4585();
		}
		return (nint)Interlocked.Read(in long_3);
	}

	[SpecialName]
	public static nint smethod_4581()
	{
		if (Environment.TickCount64 - Interlocked.Read(in long_4) > 1500)
		{
			return IntPtr.Zero;
		}
		return (nint)Interlocked.Read(in long_3);
	}

	public static nint smethod_4582(long P_0)
	{
		if (Environment.TickCount64 - Interlocked.Read(in long_4) > P_0)
		{
			return IntPtr.Zero;
		}
		return (nint)Interlocked.Read(in long_3);
	}

	[SpecialName]
	public static long smethod_4583()
	{
		return Interlocked.Read(in long_4);
	}

	public static void smethod_4584(nint P_0)
	{
		if (P_0 != IntPtr.Zero)
		{
			Interlocked.Exchange(ref long_1, P_0);
			Interlocked.Exchange(ref long_2, Environment.TickCount64);
		}
	}

	[SpecialName]
	public static nint smethod_4585()
	{
		if (Environment.TickCount64 - Interlocked.Read(in long_2) > 400)
		{
			return IntPtr.Zero;
		}
		return (nint)Interlocked.Read(in long_1);
	}
}
