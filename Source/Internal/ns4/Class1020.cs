using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using ns5;

namespace ns4;

public static class Class1020
{
	public static readonly ulong @ulong;

	public static readonly int @int;

	public static readonly byte @byte;

	internal static object[]? array;

	static Class1020()
	{
		Class1088.smethod_4856(2055036378L);
		byte[] obj = new byte[16];
		RandomNumberGenerator.Fill(obj);
		@ulong = BitConverter.ToUInt64(obj, 0);
		@int = BitConverter.ToInt32(obj, 8);
		@byte = obj[12];
		if (@ulong == 0L)
		{
			@ulong = 12059670143239545841uL;
		}
		if (@int == 0)
		{
			@int = 1529409959;
		}
		if (@byte == 0)
		{
			@byte = 126;
		}
	}

	public static void smethod_4724()
	{
		Class1076.smethod_4828(1609764858L);
		if (Class1020.array != null)
		{
			return;
		}
		try
		{
			Random random = new Random((int)@ulong);
			int num = random.Next(64, 180);
			Class1020.array = new object[num];
			for (int i = 0; i < num; i++)
			{
				byte[] array = new byte[random.Next(1024, 49152)];
				random.NextBytes(array);
				Class1020.array[i] = array;
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static nint smethod_4725(nint P_0)
	{
		return (nint)((long)P_0 ^ (long)@ulong);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static nint smethod_4726(nint P_0)
	{
		return (nint)((long)P_0 ^ (long)@ulong);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int smethod_4727(int P_0)
	{
		return P_0 ^ @int;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int smethod_4728(int P_0)
	{
		return P_0 ^ @int;
	}
}
