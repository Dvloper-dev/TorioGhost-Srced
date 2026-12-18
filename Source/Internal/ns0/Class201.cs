using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;
using ns5;

namespace ns0;

internal static class Class201
{
	internal const string @string = "helper";

	internal const int @int = 3;

	internal static readonly Lazy<bool> lazy_1 = new Lazy<bool>(smethod_1238);

	[DllImport("helper", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Helper_Abi")]
	internal static extern int smethod_1232();

	[DllImport("helper", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Helper_HasPattern")]
	internal static extern int smethod_1233([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_1);

	[DllImport("helper", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Helper_Scan")]
	internal static extern int smethod_1234([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_1, byte[] P_2, int P_3, int P_4, out int P_5);

	[DllImport("helper", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Helper_Verify")]
	internal static extern int smethod_1235([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_1, byte[] P_2, int P_3);

	[DllImport("helper", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Helper_GetPatterns")]
	internal static extern int smethod_1236([MarshalAs(UnmanagedType.LPUTF8Str)] string P_0, [MarshalAs(UnmanagedType.LPUTF8Str)] string P_1, byte[] P_2, int P_3);

	[SpecialName]
	public static bool smethod_1237()
	{
		return lazy_1.Value;
	}

	internal static bool smethod_1238()
	{
		Class1077.smethod_4832(1307533170L);
		try
		{
			if (smethod_1232() != 3)
			{
				return false;
			}
			return true;
		}
		catch (DllNotFoundException)
		{
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool smethod_1239(string P_0, string? version)
	{
		if (false)
		{
			_ = 1089640598;
		}
		if (!smethod_1237())
		{
			return false;
		}
		try
		{
			return smethod_1233(P_0, version ?? StringDecryptor.Decode_0()) != 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static int smethod_1240(string P_0, string? version, byte[] P_2, int P_3, int P_4, out int P_5)
	{
		P_5 = 0;
		if (!smethod_1237())
		{
			return -1;
		}
		try
		{
			return smethod_1234(P_0, version ?? StringDecryptor.Decode_0(), P_2, P_3, P_4, out P_5);
		}
		catch (Exception)
		{
			return -1;
		}
	}

	public static bool smethod_1241(string P_0, string? version, byte[] P_2, int P_3)
	{
		Class1077.smethod_4831(375103260L);
		if (!smethod_1237())
		{
			return false;
		}
		try
		{
			return smethod_1235(P_0, version ?? StringDecryptor.Decode_0(), P_2, P_3) != 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string[] smethod_1242(string P_0, string? version)
	{
		Class1057.smethod_4784(1811172538L);
		if (!smethod_1237())
		{
			return Array.Empty<string>();
		}
		try
		{
			byte[] array = new byte[4096];
			int num = smethod_1236(P_0, version ?? StringDecryptor.Decode_0(), array, array.Length);
			if (num <= 0)
			{
				return Array.Empty<string>();
			}
			if (num >= array.Length)
			{
				array = new byte[num + 1];
				num = smethod_1236(P_0, version ?? StringDecryptor.Decode_0(), array, array.Length);
				if (num <= 0)
				{
					return Array.Empty<string>();
				}
			}
			return Encoding.UTF8.GetString(array, 0, Math.Min(num, array.Length)).Split('\n');
		}
		catch (Exception)
		{
			return Array.Empty<string>();
		}
	}

	public static string? smethod_1243(string name, string? P_1)
	{
		string[] array = smethod_1242(name, P_1);
		if (array.Length == 0)
		{
			return null;
		}
		return array[0];
	}
}
