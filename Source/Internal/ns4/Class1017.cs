using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Microsoft.Win32;
using TorioClient;

namespace ns4;

public static class Class1017
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal delegate bool Delegate8();

	[UnmanagedFunctionPointer(CallingConvention.StdCall, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal delegate bool Delegate9(nint P_0, [MarshalAs(UnmanagedType.Bool)] out bool P_1);

	[UnmanagedFunctionPointer(CallingConvention.StdCall, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal delegate bool Delegate10(nint P_0, ref Struct442 P_1);

	[UnmanagedFunctionPointer(CallingConvention.StdCall, SetLastError = true)]
	internal delegate int Delegate11(nint P_0, int P_1, out nint P_2, uint P_3, out uint P_4);

	internal struct Struct442
	{
		public ulong @ulong;

		public ulong ulong_0;

		public ulong ulong_1;

		public ulong ulong_2;

		public ulong ulong_3;

		public ulong ulong_4;

		public uint @uint;

		public uint uint_0;

		public ushort @ushort;

		public ushort ushort_0;

		public ushort ushort_1;

		public ushort ushort_2;

		public ushort ushort_3;

		public ushort ushort_4;

		public uint uint_1;

		public ulong ulong_5;

		public ulong ulong_6;

		public ulong ulong_7;

		public ulong ulong_8;

		public ulong ulong_9;

		public ulong ulong_10;

		public ulong ulong_11;

		public ulong ulong_12;

		public ulong ulong_13;

		public ulong ulong_14;

		public ulong ulong_15;

		public ulong ulong_16;

		public ulong ulong_17;

		public ulong ulong_18;

		public ulong ulong_19;

		public ulong ulong_20;

		public ulong ulong_21;

		public ulong ulong_22;

		public ulong ulong_23;

		public ulong ulong_24;

		public ulong ulong_25;

		public ulong ulong_26;

		public ulong ulong_27;
	}

	[CompilerGenerated]
	internal static class Class1018
	{
		public static ThreadStart threadStart;
	}

	internal static Thread? thread;

	internal static volatile bool @bool = false;

	internal static byte[]? array;

	internal static readonly string[] array_0 = new string[27]
	{
		smethod_4721(new byte[5] { 196, 207, 209, 211, 221 }, 160),
		smethod_4721(new byte[5] { 151, 147, 115, 113, 123 }, 254),
		smethod_4721(new byte[6] { 220, 147, 146, 195, 202, 206 }, 164),
		smethod_4721(new byte[6] { 51, 127, 127, 42, 45, 55 }, 75),
		smethod_4721(new byte[3] { 171, 167, 165 }, 194),
		smethod_4721(new byte[5] { 63, 51, 57, 111, 110 }, 86),
		smethod_4721(new byte[6] { 38, 42, 42, 32, 55, 39 }, 65),
		smethod_4721(new byte[11]
		{
			251, 241, 255, 250, 232, 248, 240, 248, 201, 207,
			199
		}, 152),
		smethod_4721(new byte[18]
		{
			28, 232, 228, 227, 247, 225, 235, 225, 238, 230,
			236, 167, 243, 180, 187, 209, 185, 164
		}, 127),
		smethod_4721(new byte[16]
		{
			182, 190, 178, 185, 173, 191, 181, 187, 180, 176,
			186, 205, 136, 209, 219, 210
		}, 213),
		smethod_4721(new byte[13]
		{
			164, 167, 185, 180, 189, 170, 169, 179, 189, 190,
			181, 186, 146
		}, 212),
		smethod_4721(new byte[14]
		{
			14, 7, 12, 244, 228, 239, 234, 234, 227, 233,
			245, 229, 236, 248
		}, 125),
		smethod_4721(new byte[7] { 228, 231, 249, 244, 245, 246, 244 }, 148),
		smethod_4721(new byte[9] { 1, 0, 28, 23, 24, 25, 25, 78, 77 }, 113),
		smethod_4721(new byte[7] { 119, 122, 102, 105, 110, 116, 125 }, 7),
		smethod_4721(new byte[9] { 141, 140, 144, 99, 100, 122, 115, 50, 49 }, 253),
		smethod_4721(new byte[9] { 162, 191, 165, 189, 170, 178, 186, 174, 182 }, 213),
		smethod_4721(new byte[7] { 219, 215, 219, 164, 173, 167, 177 }, 189),
		smethod_4721(new byte[12]
		{
			6, 27, 4, 1, 22, 22, 22, 0, 17, 16,
			29, 11
		}, 110),
		smethod_4721(new byte[14]
		{
			208, 205, 206, 203, 216, 216, 220, 202, 167, 166,
			167, 177, 177, 172
		}, 184),
		smethod_4721(new byte[7] { 29, 23, 225, 243, 238, 230, 247 }, 126),
		smethod_4721(new byte[6] { 64, 87, 76, 90, 91, 89 }, 51),
		smethod_4721(new byte[6] { 23, 17, 65, 18, 24, 12 }, 115),
		smethod_4721(new byte[10] { 128, 139, 136, 145, 149, 135, 158, 132, 144, 132 }, 237),
		smethod_4721(new byte[22]
		{
			206, 215, 210, 176, 173, 167, 162, 183, 182, 163,
			170, 170, 165, 179, 174, 180, 189, 162, 160, 162,
			180, 160
		}, 189),
		smethod_4721(new byte[9] { 175, 167, 183, 162, 172, 170, 179, 173, 187 }, 193),
		smethod_4721(new byte[11]
		{
			154, 140, 137, 135, 141, 158, 157, 193, 158, 148,
			134
		}, 232)
	};

	internal static readonly string[] array_1 = new string[9]
	{
		smethod_4721(new byte[6] { 194, 141, 136, 217, 220, 216 }, 186),
		smethod_4721(new byte[6] { 197, 141, 141, 164, 163, 165 }, 189),
		smethod_4721(new byte[5] { 108, 103, 121, 123, 117 }, 8),
		smethod_4721(new byte[12]
		{
			152, 148, 152, 159, 139, 32, 100, 108, 100, 109,
			107, 99
		}, 251),
		smethod_4721(new byte[14]
		{
			144, 147, 141, 128, 129, 150, 149, 199, 128, 136,
			137, 128, 137, 159
		}, 224),
		smethod_4721(new byte[15]
		{
			252, 233, 226, 230, 246, 249, 181, 255, 249, 254,
			246, 232, 246, 249, 239
		}, 143),
		smethod_4721(new byte[9] { 148, 141, 151, 131, 148, 128, 136, 152, 128 }, 227),
		smethod_4721(new byte[6] { 83, 93, 95, 83, 74, 88 }, 52),
		smethod_4721(new byte[7] { 194, 200, 204, 142, 223, 194, 222 }, 171)
	};

	internal static readonly string[] array_2 = new string[6]
	{
		smethod_4721(new byte[11]
		{
			214, 204, 207, 204, 209, 214, 195, 137, 219, 208,
			217
		}, 160),
		smethod_4721(new byte[10] { 59, 35, 124, 52, 54, 62, 125, 48, 57, 58 }, 77),
		smethod_4721(new byte[13]
		{
			69, 86, 90, 78, 90, 87, 76, 73, 94, 18,
			78, 71, 76
		}, 51),
		smethod_4721(new byte[13]
		{
			211, 196, 200, 208, 206, 223, 206, 223, 217, 128,
			220, 201, 194
		}, 165),
		smethod_4721(new byte[13]
		{
			95, 72, 68, 84, 64, 92, 87, 94, 65, 28,
			87, 88, 89
		}, 41),
		smethod_4721(new byte[11]
		{
			168, 191, 182, 169, 240, 185, 190, 206, 132, 154,
			134
		}, 217)
	};

	internal static readonly string[] array_3 = new string[7]
	{
		smethod_4721(new byte[6] { 42, 48, 41, 62, 18, 4 }, 92),
		smethod_4721(new byte[10] { 74, 84, 76, 75, 53, 32, 46, 33, 43, 61 }, 60),
		smethod_4721(new byte[4] { 102, 115, 125, 107 }, 16),
		smethod_4721(new byte[4] { 121, 108, 103, 126 }, 8),
		smethod_4721(new byte[3] { 242, 238, 226 }, 138),
		smethod_4721(new byte[9] { 172, 188, 172, 190, 140, 141, 135, 143, 151 }, 220),
		smethod_4721(new byte[7] { 147, 128, 140, 135, 134, 138, 158 }, 224)
	};

	internal static Delegate8? delegate8;

	internal static Delegate9? delegate9;

	internal static Delegate10? delegate10;

	internal static Delegate11? delegate11;

	public static void smethod_4704()
	{
		if (!@bool)
		{
			@bool = true;
			smethod_4710();
			if (smethod_4709() || smethod_4706() || smethod_4707() || smethod_4711() || smethod_4708())
			{
				smethod_4712();
				return;
			}
			thread = new Thread(smethod_4705)
			{
				IsBackground = true,
				Name = smethod_4721(new byte[16]
				{
					108, 83, 79, 85, 90, 50, 108, 22, 38, 40,
					32, 43, 34, 60, 59, 51
				}, 59),
				Priority = ThreadPriority.Lowest
			};
			thread.Start();
		}
	}

	internal static void smethod_4705()
	{
		if (false)
		{
			_ = 1420815107;
		}
		Class1069.smethod_4813(1287665845L);
		int num = 0;
		while (@bool)
		{
			try
			{
				if (smethod_4706() || smethod_4709() || smethod_4707())
				{
					smethod_4712();
					break;
				}
				if (++num % 5 == 0 && (smethod_4711() || smethod_4708()))
				{
					smethod_4712();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1500);
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool smethod_4706()
	{
		Class1070.smethod_4815(1493194293L);
		if (Debugger.IsAttached)
		{
			return true;
		}
		if (smethod_4717())
		{
			return true;
		}
		try
		{
			if (smethod_4718(Process.GetCurrentProcess().Handle, out var flag) && flag)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (smethod_4720(Process.GetCurrentProcess().Handle, 7, out var num, (uint)IntPtr.Size, out var _) == 0 && num != IntPtr.Zero)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool smethod_4707()
	{
		try
		{
			Struct442 @struct = new Struct442
			{
				@uint = 1048592u
			};
			if (smethod_4719(-1, ref @struct) && (@struct.ulong_5 != 0L || @struct.ulong_6 != 0L || @struct.ulong_7 != 0L || @struct.ulong_8 != 0L))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool smethod_4708()
	{
		if (false)
		{
			_ = 1947335146;
		}
		Class1056.smethod_4781(1625855981L);
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.System);
			string path = Path.Combine(folderPath, smethod_4721(new byte[7] { 89, 76, 86, 54, 36, 48, 48 }, 61));
			string[] array = array_2;
			foreach (string path2 in array)
			{
				if (File.Exists(Path.Combine(path, path2)) || File.Exists(Path.Combine(folderPath, path2)))
				{
					return true;
				}
			}
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(smethod_4721(new byte[50]
			{
				224, 237, 230, 226, 242, 245, 229, 249, 206, 206,
				207, 219, 209, 180, 130, 173, 173, 176, 183, 169,
				171, 155, 172, 190, 151, 143, 162, 160, 187, 162,
				190, 190, 143, 135, 172, 165, 163, 189, 180, 147,
				181, 186, 178, 172, 178, 129, 149, 139, 140, 138
			}, 179)))
			{
				if (registryKey != null)
				{
					string text = (registryKey.GetValue(smethod_4721(new byte[18]
					{
						32, 13, 6, 2, 18, 21, 52, 27, 21, 9,
						27, 31, 28, 244, 244, 240, 230, 246
					}, 115)) as string) + StringDecryptor.Decode_73() + (registryKey.GetValue(smethod_4721(new byte[17]
					{
						234, 195, 200, 200, 216, 211, 239, 178, 174, 166,
						182, 167, 177, 136, 166, 165, 172
					}, 185)) as string);
					text = text.ToLowerInvariant();
					for (int j = 0; j < array_3.Length; j++)
					{
						if (text.Contains(array_3[j]))
						{
							return true;
						}
					}
				}
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(smethod_4721(new byte[32]
			{
				236, 228, 244, 227, 255, 232, 248, 238, 240, 233,
				203, 220, 211, 195, 219, 195, 192, 220, 217, 217,
				228, 234, 195, 200, 200, 216, 211, 227, 130, 136,
				141, 144
			}, 164)))
			{
				if (registryKey2 != null)
				{
					string text2 = (registryKey2.GetValue(smethod_4721(new byte[18]
					{
						36, 1, 10, 14, 30, 17, 48, 31, 17, 245,
						231, 227, 224, 240, 240, 244, 226, 250
					}, 119)) as string) + StringDecryptor.Decode_73() + (registryKey2.GetValue(smethod_4721(new byte[17]
					{
						100, 65, 74, 78, 94, 81, 109, 76, 80, 36,
						52, 33, 55, 10, 36, 43, 34
					}, 55)) as string) + StringDecryptor.Decode_73() + (registryKey2.GetValue(smethod_4721(new byte[11]
					{
						33, 45, 42, 53, 49, 13, 27, 25, 2, 3,
						3
					}, 99)) as string);
					text2 = text2.ToLowerInvariant();
					for (int k = 0; k < array_3.Length; k++)
					{
						if (text2.Contains(array_3[k]))
						{
							return true;
						}
					}
				}
			}
			if (Environment.ProcessorCount < 2)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool smethod_4709()
	{
		try
		{
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				try
				{
					string text = process.ProcessName.ToLowerInvariant();
					for (int j = 0; j < array_0.Length; j++)
					{
						if (text.Contains(array_0[j]))
						{
							return true;
						}
					}
					if (string.IsNullOrEmpty(process.MainWindowTitle))
					{
						continue;
					}
					string text2 = process.MainWindowTitle.ToLowerInvariant();
					for (int k = 0; k < array_1.Length; k++)
					{
						if (text2.Contains(array_1[k]))
						{
							return true;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return false;
	}

	internal static void smethod_4710()
	{
		Class1073.smethod_4821(1998023018L);
		try
		{
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath) || !File.Exists(processPath))
			{
				return;
			}
			using SHA256 sHA = SHA256.Create();
			using FileStream inputStream = new FileStream(processPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			array = sHA.ComputeHash(inputStream);
		}
		catch
		{
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static bool smethod_4711()
	{
		Class1075.smethod_4827(2034614125L);
		if (array == null)
		{
			return false;
		}
		try
		{
			string processPath = Environment.ProcessPath;
			if (!string.IsNullOrEmpty(processPath) && File.Exists(processPath))
			{
				using SHA256 sHA = SHA256.Create();
				using FileStream inputStream = new FileStream(processPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				if (!sHA.ComputeHash(inputStream).SequenceEqual(array))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	internal static void smethod_4712()
	{
		try
		{
			App.RunEmergencyMemoryCleanup(smethod_4721(new byte[17]
			{
				6, 51, 52, 45, 43, 51, 47, 37, 11, 55,
				48, 12, 0, 22, 10, 11, 11
			}, 85));
		}
		catch
		{
		}
		try
		{
			Process.GetCurrentProcess().Kill();
		}
		catch
		{
			Environment.Exit(0);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetModuleHandle", SetLastError = true)]
	internal static extern nint smethod_4713(string P_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress", SetLastError = true)]
	internal static extern nint smethod_4714(nint P_0, string P_1);

	internal static nint smethod_4715(string P_0, string P_1)
	{
		nint num = smethod_4713(P_0);
		if (num != IntPtr.Zero)
		{
			return smethod_4714(num, P_1);
		}
		return IntPtr.Zero;
	}

	internal static nint smethod_4716(string P_0)
	{
		return smethod_4715(smethod_4721(new byte[12]
		{
			0, 9, 31, 0, 10, 28, 66, 64, 93, 16,
			25, 26
		}, 107), P_0);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	internal static bool smethod_4717()
	{
		if (false)
		{
			_ = 1759332014;
		}
		try
		{
			if (delegate8 == null)
			{
				nint num = smethod_4716(smethod_4721(new byte[17]
				{
					153, 162, 150, 182, 182, 160, 177, 176, 189, 171,
					138, 169, 185, 174, 187, 177, 148
				}, 208));
				if (num == IntPtr.Zero)
				{
					return false;
				}
				delegate8 = Marshal.GetDelegateForFunctionPointer<Delegate8>(num);
			}
			return delegate8();
		}
		catch
		{
			return false;
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	internal static bool smethod_4718(nint P_0, out bool P_1)
	{
		P_1 = false;
		try
		{
			if (delegate9 == null)
			{
				nint num = smethod_4716(smethod_4721(new byte[26]
				{
					82, 122, 118, 119, 126, 68, 114, 117, 118, 110,
					126, 88, 120, 124, 106, 71, 70, 71, 81, 116,
					87, 67, 84, 77, 71, 94
				}, 17));
				if (num == IntPtr.Zero)
				{
					return false;
				}
				delegate9 = Marshal.GetDelegateForFunctionPointer<Delegate9>(num);
			}
			return delegate9(P_0, out P_1);
		}
		catch
		{
			return false;
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	internal static bool smethod_4719(nint P_0, ref Struct442 P_1)
	{
		try
		{
			if (delegate10 == null)
			{
				nint num = smethod_4716(smethod_4721(new byte[16]
				{
					70, 103, 119, 80, 109, 116, 98, 105, 109, 73,
					100, 98, 121, 107, 119, 100
				}, 1));
				if (num == IntPtr.Zero)
				{
					return false;
				}
				delegate10 = Marshal.GetDelegateForFunctionPointer<Delegate10>(num);
			}
			return delegate10(P_0, ref P_1);
		}
		catch
		{
			return false;
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	internal static int smethod_4720(nint P_0, int P_1, out nint P_2, uint P_3, out uint P_4)
	{
		if (false)
		{
			_ = 1442045616;
		}
		Class1063.smethod_4797(58826380L);
		P_2 = IntPtr.Zero;
		P_4 = 0u;
		try
		{
			if (delegate11 == null)
			{
				nint num = smethod_4715(smethod_4721(new byte[9] { 221, 192, 209, 218, 219, 150, 221, 214, 215 }, 179), smethod_4721(new byte[25]
				{
					92, 103, 69, 96, 115, 101, 97, 80, 116, 125,
					115, 111, 115, 126, 84, 72, 77, 77, 116, 87,
					73, 68, 77, 90, 89
				}, 18));
				if (num == IntPtr.Zero)
				{
					return -1;
				}
				delegate11 = Marshal.GetDelegateForFunctionPointer<Delegate11>(num);
			}
			return delegate11(P_0, P_1, out P_2, P_3, out P_4);
		}
		catch
		{
			return -1;
		}
	}

	internal static string smethod_4721(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
