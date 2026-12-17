using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns3;

internal static class Class937
{
	public struct Struct392
	{
		public int @int;

		public int int_0;
	}

	public struct Struct393
	{
		public int @int;

		public int int_0;

		public int int_1;

		public int int_2;

		[SpecialName]
		public int method_2316()
		{
			return int_1 - @int;
		}

		[SpecialName]
		public int method_2317()
		{
			return int_2 - int_0;
		}
	}

	public struct Struct394
	{
		public uint @uint;

		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public nint nint;
	}

	public struct Struct395
	{
		public Struct392 struct392;

		public uint @uint;

		public uint uint_0;

		public uint uint_1;

		public nint nint;
	}

	public struct Struct396
	{
		public nint nint;

		public uint @uint;

		public nint nint_0;

		public nint nint_1;

		public uint uint_0;

		public Struct392 struct392;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct Struct397
	{
		public uint @uint;

		public nint nint;

		public int @int;

		public int int_0;

		public nint nint_0;

		public nint nint_1;

		public nint nint_2;

		public nint nint_3;

		public string? @string;

		public string string_0;
	}

	public struct Struct398
	{
		public int @int;

		public int int_0;

		public int int_1;

		public int int_2;
	}

	public struct Struct399
	{
		public int @int;

		public nint nint;

		public int int_0;
	}

	public enum Enum47
	{
		enum47,
		enum47_0,
		enum47_1,
		enum47_2,
		enum47_3,
		enum47_4
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct Struct400
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string @string;

		public short @short;

		public short short_0;

		public short short_1;

		public short short_2;

		public uint @uint;

		public int @int;

		public int int_0;

		public uint uint_0;

		public uint uint_1;

		public short short_3;

		public short short_4;

		public short short_5;

		public short short_6;

		public short short_7;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string string_0;

		public ushort @ushort;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		public uint uint_6;

		public uint uint_7;

		public uint uint_8;

		public uint uint_9;

		public uint uint_10;

		public uint uint_11;

		public uint uint_12;

		public uint uint_13;

		public uint uint_14;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct Struct401
	{
		public int @int;

		public nint nint;

		public int int_0;

		public int int_1;

		public int int_2;

		public nint nint_0;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string @string;

		public int int_3;

		public int int_4;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string string_0;

		public int int_5;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string string_1;

		public int int_6;

		public Guid guid;

		public nint nint_1;
	}

	public struct Struct402
	{
		[MarshalAs(UnmanagedType.Bool)]
		public bool @bool;

		public int @int;

		public int int_0;

		public nint nint;

		public nint nint_0;
	}

	public struct Struct403
	{
		public uint @uint;

		public int @int;

		public int int_0;

		public ushort @ushort;

		public ushort ushort_0;

		public uint uint_0;

		public uint uint_1;

		public int int_1;

		public int int_2;

		public uint uint_2;

		public uint uint_3;
	}

	public struct Struct404
	{
		public byte @byte;

		public byte byte_0;

		public byte byte_1;

		public byte byte_2;
	}

	public struct Struct405
	{
		public Struct403 struct403;

		public Struct404 struct404;
	}

	public struct Struct406
	{
		public nint nint;

		public nint nint_0;

		public uint @uint;

		public nuint nuint;

		public uint uint_0;

		public uint uint_1;

		public uint uint_2;
	}

	public struct Struct407
	{
		public nint nint;

		public uint @uint;

		public nint nint_0;
	}

	public struct Struct408
	{
		public int @int;

		public int int_0;

		public uint @uint;

		public uint uint_0;

		public uint uint_1;

		public nuint nuint;
	}

	public struct Struct409
	{
		public ushort @ushort;

		public ushort ushort_0;

		public uint @uint;

		public uint uint_0;

		public nuint nuint;
	}

	public struct Struct410
	{
		public uint @uint;

		public ushort @ushort;

		public ushort ushort_0;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct Struct411
	{
		[FieldOffset(0)]
		public Struct408 struct408;

		[FieldOffset(0)]
		public Struct409 struct409;

		[FieldOffset(0)]
		public Struct410 struct410;
	}

	public struct Struct412
	{
		public uint @uint;

		public Struct411 struct411;
	}

	public delegate nint Delegate3(int P_0, nint P_1, nint P_2);

	public delegate nint Delegate4(int P_0, nint P_1, nint P_2);

	public delegate nint Delegate5(int P_0, nuint P_1, nint P_2);

	public delegate bool Delegate6(nint P_0, nint P_1);

	public delegate bool Delegate7(uint P_0);

	public struct Struct413
	{
		public int @int;

		public int int_0;

		public int int_1;

		public Struct392 struct392;

		public Struct392 struct392_0;

		public Struct393 struct393;
	}

	public struct Struct414
	{
		public short @short;

		public short short_0;
	}

	[ComImport]
	[Guid("56FDF344-FD6D-11d0-958A-006097C9A090")]
	[ClassInterface(ClassInterfaceType.None)]
	public class Class938
	{
	}

	[ComImport]
	[Guid("56FDF342-FD6D-11d0-958A-006097C9A090")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface Interface15
	{
		[PreserveSig]
		int method_2318();

		[PreserveSig]
		int method_2319(nint P_0);

		[PreserveSig]
		int method_2320(nint P_0);

		[PreserveSig]
		int method_2321(nint P_0);

		[PreserveSig]
		int method_2322(nint P_0);
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class939
	{
		public static readonly Class939 class939 = new Class939();

		public static Func<Process, long> func_2;

		internal long method_2323(Process P_0)
		{
			try
			{
				return P_0.WorkingSet64;
			}
			catch
			{
				return 0L;
			}
		}
	}

	public const int @int = -16;

	public const int int_0 = -20;

	public const int int_1 = -8;

	public const uint @uint = 131072u;

	public const uint uint_0 = 524288u;

	public const uint uint_1 = 32u;

	public const uint uint_2 = 2097152u;

	public const uint uint_3 = 524288u;

	public const uint uint_4 = 128u;

	public const uint uint_5 = 134217728u;

	public const uint uint_6 = 262144u;

	public const uint uint_7 = 8u;

	public const uint uint_8 = 2147483648u;

	public const uint uint_9 = 268435456u;

	public const uint uint_10 = 0u;

	public const uint uint_11 = 17u;

	public static readonly nint nint = new IntPtr(-1);

	public static readonly nint nint_0 = new IntPtr(-2);

	public const uint uint_12 = 1u;

	public const uint uint_13 = 2u;

	public const uint uint_14 = 4u;

	public const uint uint_15 = 16u;

	public const uint uint_16 = 32u;

	public const int int_2 = 0;

	public const int int_3 = 4;

	public const int int_4 = 9;

	public const int int_5 = 13;

	public const int int_6 = 14;

	public const int int_7 = 256;

	public const int int_8 = 257;

	public const int int_9 = 260;

	public const int int_10 = 261;

	public const int int_11 = 512;

	public const int int_12 = 513;

	public const int int_13 = 514;

	public const int int_14 = 516;

	public const int int_15 = 517;

	public const int int_16 = 519;

	public const int int_17 = 520;

	public const int int_18 = 522;

	public const int int_19 = 523;

	public const int int_20 = 524;

	public const uint uint_17 = 132u;

	public const uint uint_18 = 2u;

	public const int int_21 = 1;

	public const uint uint_19 = 2u;

	public const uint uint_20 = 128u;

	public const nint nint_1 = 0;

	public const nint nint_2 = 1;

	public const int int_22 = -14;

	public const int int_23 = -34;

	public const uint uint_21 = 2u;

	public const int int_24 = 19;

	public const uint uint_22 = 33u;

	public const int int_25 = 1;

	public const int int_26 = 2;

	public const uint uint_23 = 34u;

	public const uint uint_24 = 13u;

	public const uint uint_25 = 2u;

	public const uint uint_26 = 5u;

	public const uint uint_27 = uint.MaxValue;

	public const uint uint_28 = 4294967294u;

	public const uint uint_29 = 61536u;

	public const uint uint_30 = 0u;

	public const uint uint_31 = 2u;

	public const uint uint_32 = 1u;

	public const uint uint_33 = 2u;

	public const uint uint_34 = 4u;

	public const uint uint_35 = 8u;

	public const uint uint_36 = 16u;

	public const uint uint_37 = 4u;

	private static Interface15? interface15;

	private static readonly object @object = new object();

	public const int int_27 = 4;

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4280(nint P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1)
	{
		int num = (P_1 ? 1 : 0);
		return smethod_4408(P_0, num);
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4281(nint P_0, uint P_1, uint P_2)
	{
		return smethod_4409(P_0, P_1, P_2) != 0;
	}

	[LibraryImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	private static nint smethod_4282(nint P_0, int P_1)
	{
		Marshal.SetLastSystemError(0);
		nint result = smethod_4410(P_0, P_1);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	private static int smethod_4283(nint P_0, int P_1)
	{
		Marshal.SetLastSystemError(0);
		int result = smethod_4411(P_0, P_1);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	private static nint smethod_4284(nint P_0, int P_1, nint P_2)
	{
		Marshal.SetLastSystemError(0);
		nint result = smethod_4412(P_0, P_1, P_2);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	private static int smethod_4285(nint P_0, int P_1, int P_2)
	{
		Marshal.SetLastSystemError(0);
		int result = smethod_4413(P_0, P_1, P_2);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	public static nint smethod_4286(nint P_0, int P_1)
	{
		if (IntPtr.Size != 8)
		{
			return new IntPtr(smethod_4283(P_0, P_1));
		}
		return smethod_4282(P_0, P_1);
	}

	public static nint smethod_4287(nint P_0, int P_1, nint P_2)
	{
		if (IntPtr.Size != 8)
		{
			return new IntPtr(smethod_4285(P_0, P_1, ((IntPtr)P_2).ToInt32()));
		}
		return smethod_4284(P_0, P_1, P_2);
	}

	[LibraryImport("user32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4288(nint P_0, uint P_1)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4414(P_0, P_1);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("user32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4289(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4415(P_0, P_1, P_2, P_3, P_4, P_5, P_6);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4290(nint P_0, int P_1)
	{
		return smethod_4416(P_0, P_1) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4291(nint P_0)
	{
		return smethod_4417(P_0) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4292(nint P_0, ref Struct413 P_1)
	{
		int num;
		fixed (Struct413* ptr = &P_1)
		{
			num = smethod_4418(P_0, ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4293(nint P_0, ref Struct413 P_1)
	{
		int num;
		fixed (Struct413* ptr = &P_1)
		{
			num = smethod_4419(P_0, ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4294(nint P_0, uint P_1)
	{
		Marshal.SetLastSystemError(0);
		nint result = smethod_4420(P_0, P_1);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4295(nint P_0)
	{
		return smethod_4421(P_0) != 0;
	}

	[DllImport("user32.dll", EntryPoint = "GetAncestor", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4296(nint P_0, uint P_1);

	[LibraryImport("user32.dll", EntryPoint = "GetWindowRect")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4297(nint P_0, out Struct393 P_1)
	{
		P_1 = default(Struct393);
		int num;
		fixed (Struct393* ptr = &P_1)
		{
			num = smethod_4422(P_0, ptr);
		}
		return num != 0;
	}

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4298();

	[DllImport("user32.dll", EntryPoint = "WindowFromPoint", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4299(Struct392 P_0);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static uint smethod_4300(nint P_0, out uint P_1)
	{
		P_1 = 0u;
		uint result;
		fixed (uint* ptr = &P_1)
		{
			result = smethod_4423(P_0, ptr);
		}
		return result;
	}

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern uint smethod_4301(nint P_0, nint P_1);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4302(uint P_0, uint P_1, [MarshalAs(UnmanagedType.Bool)] bool P_2)
	{
		int num = (P_2 ? 1 : 0);
		return smethod_4424(P_0, P_1, num) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4303(nint P_0)
	{
		return smethod_4425(P_0) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4304(nint P_0)
	{
		return smethod_4426(P_0) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4305(nint P_0)
	{
		return smethod_4427(P_0) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4306(nint P_0, out Struct393 P_1)
	{
		P_1 = default(Struct393);
		int num;
		fixed (Struct393* ptr = &P_1)
		{
			num = smethod_4428(P_0, ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4307(nint P_0, ref Struct392 P_1)
	{
		int num;
		fixed (Struct392* ptr = &P_1)
		{
			num = smethod_4429(P_0, ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4308(nint P_0, uint P_1, nint P_2, nint P_3, uint P_4, uint P_5, out nuint P_6)
	{
		P_6 = 0u;
		nint result;
		fixed (nuint* ptr = &P_6)
		{
			result = smethod_4430(P_0, P_1, P_2, P_3, P_4, P_5, ptr);
		}
		return result;
	}

	[DllImport("user32.dll", EntryPoint = "MonitorFromWindow", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4309(nint P_0, uint P_1);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4310(nint P_0)
	{
		return smethod_4431(P_0) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4311(ref Struct393 P_0)
	{
		int num;
		fixed (Struct393* ptr = &P_0)
		{
			num = smethod_4432(ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4312(out Struct393 P_0)
	{
		P_0 = default(Struct393);
		int num;
		fixed (Struct393* ptr = &P_0)
		{
			num = smethod_4433(ptr);
		}
		return num != 0;
	}

	[DllImport("user32.dll", EntryPoint = "GetSystemMetrics", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern int smethod_4313(int P_0);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4314(int P_0, int P_1)
	{
		return smethod_4434(P_0, P_1) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4315(nint P_0)
	{
		return smethod_4435(P_0) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4316(Delegate6 P_0, nint P_1)
	{
		int num = smethod_4436((P_0 != null) ? Marshal.GetFunctionPointerForDelegate(P_0) : 0, P_1);
		GC.KeepAlive(P_0);
		return num != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static int smethod_4317(nint P_0, ref Struct399 P_1)
	{
		int result;
		fixed (Struct399* ptr = &P_1)
		{
			result = smethod_4437(P_0, ptr);
		}
		return result;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4318(nint P_0, uint P_1, byte P_2, uint P_3)
	{
		return smethod_4438(P_0, P_1, P_2, P_3) != 0;
	}

	[LibraryImport("dwmapi.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static int smethod_4319(nint P_0, uint P_1, ref int P_2, uint P_3)
	{
		int result;
		fixed (int* ptr = &P_2)
		{
			result = smethod_4439(P_0, P_1, ptr, P_3);
		}
		return result;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterClassW", SetLastError = true)]
	public static extern ushort smethod_4320(ref Struct397 P_0);

	[LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4321(uint P_0, string P_1, string? lpWindowName, uint P_3, int P_4, int P_5, int P_6, int P_7, nint P_8, nint P_9, nint P_10, nint P_11)
	{
		nint result;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpWindowName))
		{
			void* ptr2 = ptr;
			fixed (char* ptr3 = &Utf16StringMarshaller.GetPinnableReference(P_1))
			{
				void* ptr4 = ptr3;
				Marshal.SetLastSystemError(0);
				result = smethod_4440(P_0, (ushort*)ptr4, (ushort*)ptr2, P_3, P_4, P_5, P_6, P_7, P_8, P_9, P_10, P_11);
				lastSystemError = Marshal.GetLastSystemError();
			}
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[DllImport("user32.dll", EntryPoint = "DefWindowProcW", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4322(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "mouse_event", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern void smethod_4323(uint P_0, int P_1, int P_2, uint P_3, nuint P_4);

	[LibraryImport("user32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static uint smethod_4324(uint P_0, [In] Struct412[] P_1, int P_2)
	{
		uint result;
		int lastSystemError;
		fixed (Struct412* ptr = &ArrayMarshaller<Struct412, Struct412>.ManagedToUnmanagedIn.GetPinnableReference(P_1))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			result = smethod_4441(P_0, (Struct412*)ptr2, P_2);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern short smethod_4325(int P_0);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4326(out Struct392 P_0)
	{
		P_0 = default(Struct392);
		int num;
		fixed (Struct392* ptr = &P_0)
		{
			num = smethod_4442(ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4327(int P_0, Delegate3 P_1, nint P_2, uint P_3)
	{
		nint num = ((P_1 != null) ? Marshal.GetFunctionPointerForDelegate(P_1) : 0);
		Marshal.SetLastSystemError(0);
		nint result = smethod_4443(P_0, num, P_2, P_3);
		int lastSystemError = Marshal.GetLastSystemError();
		GC.KeepAlive(P_1);
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4328(int P_0, Delegate4 P_1, nint P_2, uint P_3)
	{
		nint num = ((P_1 != null) ? Marshal.GetFunctionPointerForDelegate(P_1) : 0);
		Marshal.SetLastSystemError(0);
		nint result = smethod_4444(P_0, num, P_2, P_3);
		int lastSystemError = Marshal.GetLastSystemError();
		GC.KeepAlive(P_1);
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4329(int P_0, Delegate5 P_1, nint P_2, uint P_3)
	{
		nint num = ((P_1 != null) ? Marshal.GetFunctionPointerForDelegate(P_1) : 0);
		Marshal.SetLastSystemError(0);
		nint result = smethod_4445(P_0, num, P_2, P_3);
		int lastSystemError = Marshal.GetLastSystemError();
		GC.KeepAlive(P_1);
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4330(nint P_0)
	{
		return smethod_4446(P_0) != 0;
	}

	[DllImport("user32.dll", EntryPoint = "CallNextHookEx", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4331(nint P_0, int P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "CallNextHookEx", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4332(nint P_0, int P_1, nuint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "MapVirtualKeyW", ExactSpelling = true)]
	[LibraryImport("user32.dll", EntryPoint = "MapVirtualKeyW")]
	public static extern uint smethod_4333(uint P_0, uint P_1);

	[LibraryImport("user32.dll", EntryPoint = "GetMessageW")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static int smethod_4334(out Struct396 P_0, nint P_1, uint P_2, uint P_3)
	{
		P_0 = default(Struct396);
		int result;
		fixed (Struct396* ptr = &P_0)
		{
			result = smethod_4447(ptr, P_1, P_2, P_3);
		}
		return result;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4335(ref Struct396 P_0)
	{
		int num;
		fixed (Struct396* ptr = &P_0)
		{
			num = smethod_4448(ptr);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll", EntryPoint = "DispatchMessageW")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4336(ref Struct396 P_0)
	{
		nint result;
		fixed (Struct396* ptr = &P_0)
		{
			result = smethod_4449(ptr);
		}
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "PeekMessageW")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4337(out Struct396 P_0, nint P_1, uint P_2, uint P_3, uint P_4)
	{
		P_0 = default(Struct396);
		int num;
		fixed (Struct396* ptr = &P_0)
		{
			num = smethod_4450(ptr, P_1, P_2, P_3, P_4);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4338(nint P_0, uint P_1, nint P_2, nint P_3)
	{
		return smethod_4451(P_0, P_1, P_2, P_3) != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4339(nint P_0, nint P_1)
	{
		return smethod_4452(P_0, P_1) != 0;
	}

	[LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4340(string P_0, nint P_1)
	{
		int num;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_0))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			num = smethod_4453((ushort*)ptr2, P_1);
			lastSystemError = Marshal.GetLastSystemError();
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("user32.dll", EntryPoint = "PostThreadMessageW")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4341(uint P_0, int P_1, nuint P_2, nint P_3)
	{
		return smethod_4454(P_0, P_1, P_2, P_3) != 0;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "EnumDisplaySettings")]
	public static extern bool smethod_4342(string? P_0, int P_1, ref Struct400 P_2);

	[DllImport("user32.dll", EntryPoint = "LoadIconW", ExactSpelling = true)]
	[LibraryImport("user32.dll", EntryPoint = "LoadIconW")]
	public static extern nint smethod_4343(nint P_0, nint P_1);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4344(nint P_0)
	{
		return smethod_4455(P_0) != 0;
	}

	[DllImport("user32.dll", EntryPoint = "CreatePopupMenu", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4345();

	[LibraryImport("user32.dll", EntryPoint = "AppendMenuW", StringMarshalling = StringMarshalling.Utf16)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4346(nint P_0, uint P_1, nint P_2, string? P_3)
	{
		int num;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_3))
		{
			void* ptr2 = ptr;
			num = smethod_4456(P_0, P_1, P_2, (ushort*)ptr2);
		}
		return num != 0;
	}

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4347(nint P_0)
	{
		return smethod_4457(P_0) != 0;
	}

	[DllImport("user32.dll", EntryPoint = "TrackPopupMenu", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern int smethod_4348(nint P_0, uint P_1, int P_2, int P_3, int P_4, nint P_5, nint P_6);

	[DllImport("user32.dll", EntryPoint = "CreateIconIndirect")]
	public static extern nint smethod_4349(ref Struct402 P_0);

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
	[LibraryImport("kernel32.dll")]
	public static extern uint smethod_4350();

	[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4351(string? P_0)
	{
		nint result;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_0))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			result = smethod_4458((ushort*)ptr2);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4352()
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4459();
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[DllImport("kernel32.dll", EntryPoint = "GetConsoleWindow", ExactSpelling = true)]
	[LibraryImport("kernel32.dll")]
	public static extern nint smethod_4353();

	[LibraryImport("kernel32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4354(Delegate7 P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1)
	{
		int num = (P_1 ? 1 : 0);
		int num2 = smethod_4460((P_0 != null) ? Marshal.GetFunctionPointerForDelegate(P_0) : 0, num);
		GC.KeepAlive(P_0);
		return num2 != 0;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4355()
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4461();
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", EntryPoint = "SetConsoleTitleW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4356(string P_0)
	{
		int num;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_0))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			num = smethod_4462((ushort*)ptr2);
			lastSystemError = Marshal.GetLastSystemError();
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4357(int P_0)
	{
		Marshal.SetLastSystemError(0);
		nint result = smethod_4463(P_0);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4358(nint P_0, Struct414 P_1)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4464(P_0, P_1);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4359(nint P_0, out uint P_1)
	{
		P_1 = 0u;
		int num;
		int lastSystemError;
		fixed (uint* ptr = &P_1)
		{
			Marshal.SetLastSystemError(0);
			num = smethod_4465(P_0, ptr);
			lastSystemError = Marshal.GetLastSystemError();
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4360(nint P_0, uint P_1)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4466(P_0, P_1);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", EntryPoint = "CreateFileW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4361(string P_0, uint P_1, uint P_2, nint P_3, uint P_4, uint P_5, nint P_6)
	{
		nint result;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_0))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			result = smethod_4467((ushort*)ptr2, P_1, P_2, P_3, P_4, P_5, P_6);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", EntryPoint = "SetDllDirectoryW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4362(string P_0)
	{
		int num;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_0))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			num = smethod_4468((ushort*)ptr2);
			lastSystemError = Marshal.GetLastSystemError();
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", EntryPoint = "MoveFileExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4363(string P_0, string? lpNewFileName, uint P_2)
	{
		int num;
		int lastSystemError;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpNewFileName))
		{
			void* ptr2 = ptr;
			fixed (char* ptr3 = &Utf16StringMarshaller.GetPinnableReference(P_0))
			{
				void* ptr4 = ptr3;
				Marshal.SetLastSystemError(0);
				num = smethod_4469((ushort*)ptr4, (ushort*)ptr2, P_2);
				lastSystemError = Marshal.GetLastSystemError();
			}
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static nint smethod_4364(uint P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1, int P_2)
	{
		int num = (P_1 ? 1 : 0);
		Marshal.SetLastSystemError(0);
		nint result = smethod_4470(P_0, num, P_2);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4365(nint P_0)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4471(P_0);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	public static bool smethod_4366(nint P_0, nint P_1, byte[] P_2, nuint P_3, out nuint P_4)
	{
		return Class1021.smethod_4729(P_0, P_1, P_2, P_3, out P_4);
	}

	public static bool smethod_4367(nint P_0, nint P_1, byte[] P_2, nuint P_3, out nuint P_4)
	{
		return Class1021.smethod_4730(P_0, P_1, P_2, P_3, out P_4);
	}

	public static nint smethod_4368(nint P_0, nint P_1, nuint P_2, uint P_3, uint P_4)
	{
		return Class1021.smethod_4731(P_0, P_1, P_2, P_3, P_4);
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4369(nint P_0, nint P_1, nuint P_2, nint P_3, nint P_4, uint P_5, out uint P_6)
	{
		P_6 = 0u;
		nint result;
		int lastSystemError;
		fixed (uint* ptr = &P_6)
		{
			Marshal.SetLastSystemError(0);
			result = smethod_4472(P_0, P_1, P_2, P_3, P_4, P_5, ptr);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static uint smethod_4370(nint P_0, uint P_1)
	{
		Marshal.SetLastSystemError(0);
		uint result = smethod_4473(P_0, P_1);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4371(nint P_0, nint P_1, nuint P_2)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4474(P_0, P_1, P_2);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4372(nint P_0, nint P_1, nuint P_2, uint P_3)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4475(P_0, P_1, P_2, P_3);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	public static bool smethod_4373(nint P_0, nint P_1, nuint P_2, uint P_3, out uint P_4)
	{
		return Class1021.smethod_4732(P_0, P_1, P_2, P_3, out P_4);
	}

	[LibraryImport("kernel32.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nuint smethod_4374(nint P_0, nint P_1, out Struct406 P_2, nuint P_3)
	{
		P_2 = default(Struct406);
		nuint result;
		int lastSystemError;
		fixed (Struct406* ptr = &P_2)
		{
			Marshal.SetLastSystemError(0);
			result = smethod_4476(P_0, P_1, ptr, P_3);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("kernel32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4375(nint P_0, nint P_1, nint P_2)
	{
		return smethod_4477(P_0, P_1, P_2) != 0;
	}

	[LibraryImport("psapi.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4376(nint P_0, [Out] nint[] P_1, uint P_2, out uint P_3, uint P_4)
	{
		P_3 = 0u;
		int num;
		int lastSystemError;
		fixed (uint* ptr = &P_3)
		{
			fixed (nint* ptr2 = &ArrayMarshaller<nint, nint>.ManagedToUnmanagedIn.GetPinnableReference(P_1))
			{
				void* ptr3 = ptr2;
				Marshal.SetLastSystemError(0);
				num = smethod_4478(P_0, (nint*)ptr3, P_2, ptr, P_4);
				lastSystemError = Marshal.GetLastSystemError();
			}
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("psapi.dll", EntryPoint = "GetModuleFileNameExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static uint smethod_4377(nint P_0, nint P_1, [Out] char[] P_2, uint P_3)
	{
		uint result;
		int lastSystemError;
		fixed (char* ptr = &ArrayMarshaller<char, char>.ManagedToUnmanagedIn.GetPinnableReference(P_2))
		{
			void* ptr2 = ptr;
			Marshal.SetLastSystemError(0);
			result = smethod_4479(P_0, P_1, (char*)ptr2, P_3);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[LibraryImport("shell32.dll", EntryPoint = "SetCurrentProcessExplicitAppUserModelID", StringMarshalling = StringMarshalling.Utf16)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static int smethod_4378(string P_0)
	{
		int result;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(P_0))
		{
			void* ptr2 = ptr;
			result = smethod_4480((ushort*)ptr2);
		}
		return result;
	}

	[LibraryImport("psapi.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool smethod_4379(nint P_0, nint P_1, out Struct407 P_2, uint P_3)
	{
		P_2 = default(Struct407);
		int num;
		int lastSystemError;
		fixed (Struct407* ptr = &P_2)
		{
			Marshal.SetLastSystemError(0);
			num = smethod_4481(P_0, P_1, ptr, P_3);
			lastSystemError = Marshal.GetLastSystemError();
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "Shell_NotifyIcon")]
	public static extern bool smethod_4380(int P_0, ref Struct401 P_1);

	[LibraryImport("gdi32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static nint smethod_4381(nint P_0, ref Struct405 P_1, uint P_2, out nint P_3, nint P_4, uint P_5)
	{
		P_3 = 0;
		nint result;
		fixed (nint* ptr = &P_3)
		{
			fixed (Struct405* ptr2 = &P_1)
			{
				result = smethod_4482(P_0, ptr2, P_2, ptr, P_4, P_5);
			}
		}
		return result;
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateBitmap", ExactSpelling = true)]
	[LibraryImport("gdi32.dll")]
	public static extern nint smethod_4382(int P_0, int P_1, uint P_2, uint P_3, nint P_4);

	[LibraryImport("gdi32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4383(nint P_0)
	{
		return smethod_4483(P_0) != 0;
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC", ExactSpelling = true)]
	[LibraryImport("gdi32.dll")]
	public static extern nint smethod_4384(nint P_0);

	[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleBitmap", ExactSpelling = true)]
	[LibraryImport("gdi32.dll")]
	public static extern nint smethod_4385(nint P_0, int P_1, int P_2);

	[DllImport("gdi32.dll", EntryPoint = "SelectObject", ExactSpelling = true)]
	[LibraryImport("gdi32.dll")]
	public static extern nint smethod_4386(nint P_0, nint P_1);

	[LibraryImport("gdi32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4387(nint P_0)
	{
		return smethod_4484(P_0) != 0;
	}

	[DllImport("user32.dll", EntryPoint = "GetDC", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern nint smethod_4388(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ReleaseDC", ExactSpelling = true)]
	[LibraryImport("user32.dll")]
	public static extern int smethod_4389(nint P_0, nint P_1);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4390(nint P_0, nint P_1, uint P_2)
	{
		return smethod_4485(P_0, P_1, P_2) != 0;
	}

	[LibraryImport("shcore.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public unsafe static int smethod_4391(nint P_0, int P_1, out uint P_2, out uint P_3)
	{
		P_2 = 0u;
		P_3 = 0u;
		int result;
		fixed (uint* ptr = &P_3)
		{
			fixed (uint* ptr2 = &P_2)
			{
				result = smethod_4486(P_0, P_1, ptr2, ptr);
			}
		}
		return result;
	}

	[DllImport("winmm.dll", EntryPoint = "timeBeginPeriod", ExactSpelling = true)]
	[LibraryImport("winmm.dll")]
	public static extern uint smethod_4392(uint P_0);

	[DllImport("winmm.dll", EntryPoint = "timeEndPeriod", ExactSpelling = true)]
	[LibraryImport("winmm.dll")]
	public static extern uint smethod_4393(uint P_0);

	[DllImport("user32.dll", EntryPoint = "SetClassLongPtrW")]
	public static extern nint smethod_4394(nint P_0, int P_1, nint P_2);

	[DllImport("user32.dll", EntryPoint = "SetClassLongW")]
	public static extern int smethod_4395(nint P_0, int P_1, int P_2);

	public static nint smethod_4396(nint P_0, int P_1, nint P_2)
	{
		if (IntPtr.Size == 8)
		{
			return smethod_4394(P_0, P_1, P_2);
		}
		return new IntPtr(smethod_4395(P_0, P_1, ((IntPtr)P_2).ToInt32()));
	}

	[DllImport("user32.dll", EntryPoint = "SendMessage", SetLastError = true)]
	public static extern nint smethod_4397(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "ExtractIconW")]
	public static extern nint smethod_4398(nint P_0, string P_1, uint P_2);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "ExtractIconExW")]
	public static extern uint smethod_4399(string P_0, int P_1, out nint P_2, out nint P_3, uint P_4);

	public static void smethod_4400(nint P_0)
	{
		if (P_0 == IntPtr.Zero)
		{
			return;
		}
		try
		{
			lock (@object)
			{
				if (interface15 == null)
				{
					interface15 = (Interface15)new Class938();
				}
				interface15.method_2318();
				interface15.method_2319(P_0);
			}
		}
		catch (Exception)
		{
		}
	}

	public static void smethod_4401(nint P_0)
	{
		if (P_0 == IntPtr.Zero)
		{
			return;
		}
		try
		{
			lock (@object)
			{
				if (interface15 == null)
				{
					interface15 = (Interface15)new Class938();
				}
				interface15.method_2318();
				interface15.method_2320(P_0);
			}
		}
		catch
		{
		}
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn", ExactSpelling = true)]
	[LibraryImport("gdi32.dll")]
	public static extern nint smethod_4402(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5);

	[DllImport("gdi32.dll", EntryPoint = "GetStockObject", ExactSpelling = true)]
	[LibraryImport("gdi32.dll")]
	public static extern nint smethod_4403(int P_0);

	[LibraryImport("user32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	public static int smethod_4404(nint P_0, nint P_1, [MarshalAs(UnmanagedType.Bool)] bool P_2)
	{
		int num = (P_2 ? 1 : 0);
		return smethod_4487(P_0, P_1, num);
	}

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess", ExactSpelling = true)]
	[LibraryImport("kernel32.dll")]
	public static extern nint smethod_4405();

	[LibraryImport("psapi.dll", SetLastError = true)]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool smethod_4406(nint P_0)
	{
		Marshal.SetLastSystemError(0);
		int num = smethod_4488(P_0);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
	}

	public static Process? smethod_4407()
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName(StringDecryptor.Decode_3112());
			if (processesByName.Length == 0)
			{
				return null;
			}
			List<Process> list = processesByName.OrderByDescending(delegate(Process P_0)
			{
				try
				{
					return P_0.WorkingSet64;
				}
				catch
				{
					return 0L;
				}
			}).ToList();
			Process process = null;
			foreach (Process item in list)
			{
				if (process == null)
				{
					try
					{
						if (!item.HasExited && item.WorkingSet64 >= 52428800)
						{
							nint num = smethod_4364(4096u, false, item.Id);
							if (num != IntPtr.Zero)
							{
								smethod_4365(num);
								process = item;
								continue;
							}
						}
					}
					catch
					{
					}
				}
				if (item != process)
				{
					try
					{
						item.Dispose();
					}
					catch
					{
					}
				}
			}
			if (process != null)
			{
				return process;
			}
			Process[] processesByName2 = Process.GetProcessesByName(StringDecryptor.Decode_3112());
			foreach (Process process2 in processesByName2)
			{
				try
				{
					if (process == null && !process2.HasExited && process2.WorkingSet64 > 1048576)
					{
						process = process2;
						continue;
					}
				}
				catch
				{
				}
				try
				{
					process2.Dispose();
				}
				catch
				{
				}
			}
			return process;
		}
		catch
		{
			return null;
		}
	}

	[DllImport("user32.dll", EntryPoint = "GetSystemMenu", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4408(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "DeleteMenu", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4409(nint P_0, uint P_1, uint P_2);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4410(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4411(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4412(nint P_0, int P_1, nint P_2);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4413(nint P_0, int P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "SetWindowDisplayAffinity", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4414(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowPos", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4415(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

	[DllImport("user32.dll", EntryPoint = "ShowWindow", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4416(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "IsIconic", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4417(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowPlacement", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4418(nint P_0, Struct413* P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowPlacement", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4419(nint P_0, Struct413* P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindow", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4420(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4421(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4422(nint P_0, Struct393* P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern uint smethod_4423(nint P_0, uint* P_1);

	[DllImport("user32.dll", EntryPoint = "AttachThreadInput", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4424(uint P_0, uint P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "BringWindowToTop", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4425(nint P_0);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4426(nint P_0);

	[DllImport("user32.dll", EntryPoint = "IsWindow", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4427(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetClientRect", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4428(nint P_0, Struct393* P_1);

	[DllImport("user32.dll", EntryPoint = "ClientToScreen", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4429(nint P_0, Struct392* P_1);

	[DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4430(nint P_0, uint P_1, nint P_2, nint P_3, uint P_4, uint P_5, nuint* P_6);

	[DllImport("user32.dll", EntryPoint = "ClipCursor", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4431(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ClipCursor", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4432(Struct393* P_0);

	[DllImport("user32.dll", EntryPoint = "GetClipCursor", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4433(Struct393* P_0);

	[DllImport("user32.dll", EntryPoint = "SetCursorPos", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4434(int P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "DestroyWindow", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4435(nint P_0);

	[DllImport("user32.dll", EntryPoint = "EnumWindows", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4436(nint P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowCompositionAttribute", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4437(nint P_0, Struct399* P_1);

	[DllImport("user32.dll", EntryPoint = "SetLayeredWindowAttributes", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4438(nint P_0, uint P_1, byte P_2, uint P_3);

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4439(nint P_0, uint P_1, int* P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "CreateWindowExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4440(uint P_0, ushort* P_1, ushort* P_2, uint P_3, int P_4, int P_5, int P_6, int P_7, nint P_8, nint P_9, nint P_10, nint P_11);

	[DllImport("user32.dll", EntryPoint = "SendInput", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern uint smethod_4441(uint P_0, Struct412* P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "GetCursorPos", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4442(Struct392* P_0);

	[DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4443(int P_0, nint P_1, nint P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4444(int P_0, nint P_1, nint P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "SetWindowsHookExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4445(int P_0, nint P_1, nint P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4446(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetMessageW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4447(Struct396* P_0, nint P_1, uint P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "TranslateMessage", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4448(Struct396* P_0);

	[DllImport("user32.dll", EntryPoint = "DispatchMessageW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4449(Struct396* P_0);

	[DllImport("user32.dll", EntryPoint = "PeekMessageW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4450(Struct396* P_0, nint P_1, uint P_2, uint P_3, uint P_4);

	[DllImport("user32.dll", EntryPoint = "PostMessageW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4451(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "ValidateRect", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4452(nint P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "UnregisterClassW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4453(ushort* P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "PostThreadMessageW", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4454(uint P_0, int P_1, nuint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "DestroyIcon", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4455(nint P_0);

	[DllImport("user32.dll", EntryPoint = "AppendMenuW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4456(nint P_0, uint P_1, nint P_2, ushort* P_3);

	[DllImport("user32.dll", EntryPoint = "DestroyMenu", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4457(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GetModuleHandleW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4458(ushort* P_0);

	[DllImport("kernel32.dll", EntryPoint = "AllocConsole", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4459();

	[DllImport("kernel32.dll", EntryPoint = "SetConsoleCtrlHandler", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4460(nint P_0, int P_1);

	[DllImport("kernel32.dll", EntryPoint = "FreeConsole", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4461();

	[DllImport("kernel32.dll", EntryPoint = "SetConsoleTitleW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4462(ushort* P_0);

	[DllImport("kernel32.dll", EntryPoint = "GetStdHandle", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4463(int P_0);

	[DllImport("kernel32.dll", EntryPoint = "SetConsoleScreenBufferSize", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4464(nint P_0, Struct414 P_1);

	[DllImport("kernel32.dll", EntryPoint = "GetConsoleMode", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4465(nint P_0, uint* P_1);

	[DllImport("kernel32.dll", EntryPoint = "SetConsoleMode", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4466(nint P_0, uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "CreateFileW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4467(ushort* P_0, uint P_1, uint P_2, nint P_3, uint P_4, uint P_5, nint P_6);

	[DllImport("kernel32.dll", EntryPoint = "SetDllDirectoryW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4468(ushort* P_0);

	[DllImport("kernel32.dll", EntryPoint = "MoveFileExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4469(ushort* P_0, ushort* P_1, uint P_2);

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern nint smethod_4470(uint P_0, int P_1, int P_2);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4471(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "CreateRemoteThread", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4472(nint P_0, nint P_1, nuint P_2, nint P_3, nint P_4, uint P_5, uint* P_6);

	[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern uint smethod_4473(nint P_0, uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "FlushInstructionCache", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4474(nint P_0, nint P_1, nuint P_2);

	[DllImport("kernel32.dll", EntryPoint = "VirtualFreeEx", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4475(nint P_0, nint P_1, nuint P_2, uint P_3);

	[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nuint smethod_4476(nint P_0, nint P_1, Struct406* P_2, nuint P_3);

	[DllImport("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4477(nint P_0, nint P_1, nint P_2);

	[DllImport("psapi.dll", EntryPoint = "EnumProcessModulesEx", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4478(nint P_0, nint* P_1, uint P_2, uint* P_3, uint P_4);

	[DllImport("psapi.dll", EntryPoint = "GetModuleFileNameExW", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern uint smethod_4479(nint P_0, nint P_1, char* P_2, uint P_3);

	[DllImport("shell32.dll", EntryPoint = "SetCurrentProcessExplicitAppUserModelID", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4480(ushort* P_0);

	[DllImport("psapi.dll", EntryPoint = "GetModuleInformation", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4481(nint P_0, nint P_1, Struct407* P_2, uint P_3);

	[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern nint smethod_4482(nint P_0, Struct405* P_1, uint P_2, nint* P_3, nint P_4, uint P_5);

	[DllImport("gdi32.dll", EntryPoint = "DeleteObject", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4483(nint P_0);

	[DllImport("gdi32.dll", EntryPoint = "DeleteDC", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4484(nint P_0);

	[DllImport("user32.dll", EntryPoint = "PrintWindow", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4485(nint P_0, nint P_1, uint P_2);

	[DllImport("shcore.dll", EntryPoint = "GetDpiForMonitor", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern int smethod_4486(nint P_0, int P_1, uint* P_2, uint* P_3);

	[DllImport("user32.dll", EntryPoint = "SetWindowRgn", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4487(nint P_0, nint P_1, int P_2);

	[DllImport("psapi.dll", EntryPoint = "EmptyWorkingSet", ExactSpelling = true)]
	[CompilerGenerated]
	internal static extern int smethod_4488(nint P_0);
}
