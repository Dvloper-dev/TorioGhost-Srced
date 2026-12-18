using System;
using System.Runtime.InteropServices;
using System.Text;
using ns5;

namespace ns4;

public static class Class1021
{
	internal unsafe delegate int Delegate12(nint P_0, nint P_1, void* P_2, nuint P_3, nuint* P_4);

	internal unsafe delegate int Delegate13(nint P_0, nint P_1, void* P_2, nuint P_3, nuint* P_4);

	internal unsafe delegate int Delegate14(nint P_0, nint* P_1, nuint P_2, nuint* P_3, uint P_4, uint P_5);

	internal unsafe delegate int Delegate15(nint P_0, nint* P_1, nuint* P_2, uint P_3, uint* P_4);

	internal static readonly Delegate12? delegate12;

	internal static readonly Delegate13? delegate13;

	internal static readonly Delegate14? delegate14;

	internal static readonly Delegate15? delegate15;

	static Class1021()
	{
		Class1077.smethod_4831(1348188076L);
		try
		{
			nint num = smethod_4733(smethod_4739(new byte[9] { 61, 32, 49, 58, 59, 118, 61, 54, 55 }, 83));
			if (num != IntPtr.Zero)
			{
				nint num2 = smethod_4734(num, smethod_4739(new byte[19]
				{
					193, 228, 195, 247, 242, 240, 195, 255, 229, 236,
					236, 251, 247, 209, 248, 243, 240, 210, 216
				}, 143));
				nint num3 = smethod_4734(num, smethod_4739(new byte[20]
				{
					144, 171, 183, 147, 139, 151, 129, 179, 143, 149,
					156, 156, 139, 135, 161, 136, 131, 128, 130, 136
				}, 222));
				nint num4 = smethod_4734(num, smethod_4739(new byte[23]
				{
					47, 22, 34, 8, 9, 9, 4, 9, 29, 15,
					61, 5, 31, 26, 26, 17, 29, 63, 22, 25,
					26, 4, 14
				}, 97));
				nint num5 = smethod_4734(num, smethod_4739(new byte[22]
				{
					154, 161, 134, 165, 183, 173, 191, 184, 168, 139,
					183, 173, 148, 148, 131, 143, 169, 128, 139, 136,
					154, 144
				}, 212));
				if (num2 != IntPtr.Zero)
				{
					delegate12 = Marshal.GetDelegateForFunctionPointer<Delegate12>(num2);
				}
				if (num3 != IntPtr.Zero)
				{
					delegate13 = Marshal.GetDelegateForFunctionPointer<Delegate13>(num3);
				}
				if (num4 != IntPtr.Zero)
				{
					delegate14 = Marshal.GetDelegateForFunctionPointer<Delegate14>(num4);
				}
				if (num5 != IntPtr.Zero)
				{
					delegate15 = Marshal.GetDelegateForFunctionPointer<Delegate15>(num5);
				}
			}
		}
		catch
		{
		}
	}

	public unsafe static bool smethod_4729(nint P_0, nint P_1, byte[] P_2, nuint P_3, out nuint P_4)
	{
		P_4 = 0u;
		if (P_2 == null || P_2.Length == 0)
		{
			return false;
		}
		if (delegate12 != null)
		{
			fixed (byte* ptr = P_2)
			{
				nuint num = 0u;
				int num2 = delegate12(P_0, P_1, ptr, P_3, &num);
				P_4 = default!;
				return num2 == 0;
			}
		}
		return smethod_4735(P_0, P_1, P_2, P_3, out P_4);
	}

	public unsafe static bool smethod_4730(nint P_0, nint P_1, byte[] P_2, nuint P_3, out nuint P_4)
	{
		P_4 = 0u;
		if (P_2 == null || P_2.Length == 0)
		{
			return false;
		}
		if (delegate13 != null)
		{
			fixed (byte* ptr = P_2)
			{
				nuint num = 0u;
				int num2 = delegate13(P_0, P_1, ptr, P_3, &num);
				P_4 = default!;
				return num2 == 0;
			}
		}
		return smethod_4736(P_0, P_1, P_2, P_3, out P_4);
	}

	public unsafe static nint smethod_4731(nint P_0, nint P_1, nuint P_2, uint P_3, uint P_4)
	{
		Class1056.smethod_4780(1386135430L);
		if (delegate14 != null)
		{
			nint result = P_1;
			nuint num = P_2;
			if (delegate14(P_0, &result, 0u, &num, P_3, P_4) == 0)
			{
				return result;
			}
			return IntPtr.Zero;
		}
		return smethod_4737(P_0, P_1, P_2, P_3, P_4);
	}

	public unsafe static bool smethod_4732(nint P_0, nint P_1, nuint P_2, uint P_3, out uint P_4)
	{
		P_4 = 0u;
		if (delegate15 != null)
		{
			nint num = P_1;
			nuint num2 = P_2;
			uint num3 = 0u;
			int num4 = delegate15(P_0, &num, &num2, P_3, &num3);
			P_4 = num3;
			return num4 == 0;
		}
		return smethod_4738(P_0, P_1, P_2, P_3, out P_4);
	}

	[DllImport("kernel32.dll", EntryPoint = "GetModuleHandleA", SetLastError = true)]
	internal static extern nint smethod_4733(string P_0);

	[DllImport("kernel32.dll", EntryPoint = "GetProcAddress", SetLastError = true)]
	internal static extern nint smethod_4734(nint P_0, string P_1);

	[DllImport("kernel32.dll", EntryPoint = "ReadProcessMemory", SetLastError = true)]
	internal static extern bool smethod_4735(nint P_0, nint P_1, byte[] P_2, nuint P_3, out nuint P_4);

	[DllImport("kernel32.dll", EntryPoint = "WriteProcessMemory", SetLastError = true)]
	internal static extern bool smethod_4736(nint P_0, nint P_1, byte[] P_2, nuint P_3, out nuint P_4);

	[DllImport("kernel32.dll", EntryPoint = "VirtualAllocEx", SetLastError = true)]
	internal static extern nint smethod_4737(nint P_0, nint P_1, nuint P_2, uint P_3, uint P_4);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtectEx", SetLastError = true)]
	internal static extern bool smethod_4738(nint P_0, nint P_1, nuint P_2, uint P_3, out uint P_4);

	internal static string smethod_4739(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
