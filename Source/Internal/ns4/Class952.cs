using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns5;

namespace ns4;

public static class CryptoHelper
{
	internal static readonly byte[][] array;

	public static void smethod_4535(List<byte> P_0, int P_1 = 3)
	{
		if (false)
		{
			_ = 610656791;
		}
		Class1074.smethod_4823(1412590581L);
		int @int = RandomNumberGenerator.GetInt32(1, P_1 + 1);
		for (int i = 0; i < @int; i++)
		{
			int int2 = RandomNumberGenerator.GetInt32(0, array.Length);
			P_0.AddRange(array[int2]);
		}
	}

	public static void smethod_4536(List<byte> P_0, nint P_1, nint P_2)
	{
		smethod_4535(P_0, 2);
		P_0.AddRange(new byte[2] { 139, 5 });
		P_0.AddRange(smethod_4542(P_0.Count, P_1, P_2, 4));
	}

	public static void smethod_4537(List<byte> P_0, nint P_1, nint P_2)
	{
		Class1066.smethod_4803(383875935L);
		smethod_4535(P_0, 2);
		P_0.AddRange(new byte[2] { 137, 5 });
		P_0.AddRange(smethod_4542(P_0.Count, P_1, P_2, 4));
	}

	public static void smethod_4538(List<byte> P_0, nint P_1, nint P_2)
	{
		smethod_4535(P_0, 2);
		P_0.AddRange(new byte[3] { 72, 137, 5 });
		P_0.AddRange(smethod_4542(P_0.Count, P_1, P_2, 4));
	}

	public static void smethod_4539(List<byte> P_0, nint P_1, nint P_2)
	{
		Class1067.smethod_4807(251799653L);
		smethod_4535(P_0, 2);
		P_0.AddRange(new byte[4] { 243, 15, 17, 5 });
		P_0.AddRange(smethod_4542(P_0.Count, P_1, P_2, 4));
	}

	public static void smethod_4540(List<byte> P_0, nint P_1, nint P_2)
	{
		if (false)
		{
			_ = 1607119346;
		}
		Class1083.smethod_4844(1910593209L);
		smethod_4535(P_0, 2);
		P_0.AddRange(new byte[2] { 59, 13 });
		P_0.AddRange(smethod_4542(P_0.Count, P_1, P_2, 4));
	}

	public static void smethod_4541(List<byte> P_0, nint P_1, nint P_2)
	{
		smethod_4535(P_0, 2);
		P_0.AddRange(new byte[3] { 72, 141, 21 });
		P_0.AddRange(smethod_4542(P_0.Count, P_1, P_2, 4));
	}

	public static byte[] smethod_4542(int P_0, nint P_1, nint P_2, int P_3)
	{
		long num = ((IntPtr)P_1).ToInt64() + P_0 + P_3;
		long num2 = ((IntPtr)P_2).ToInt64() - num;
		if (num2 < int.MinValue || num2 > int.MaxValue)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_4547(new byte[29]
			{
				151, 140, 167, 162, 152, 190, 189, 184, 137, 245,
				132, 190, 168, 237, 250, 148, 147, 159, 228, 255,
				142, 132, 149, 142, 129, 136, 219, 215, 144
			}, 204));
			defaultInterpolatedStringHandler.AppendFormatted(P_1, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_4547(new byte[10] { 192, 149, 131, 145, 131, 128, 146, 218, 216, 145 }, 224));
			defaultInterpolatedStringHandler.AppendFormatted(P_2, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_4547(new byte[6] { 171, 232, 228, 253, 255, 173 }, 139));
			defaultInterpolatedStringHandler.AppendFormatted(num2, StringDecryptor.Decode_447());
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return BitConverter.GetBytes((int)num2);
	}

	public static nint smethod_4543(byte[]? P_0, nint P_1)
	{
		if (P_0 == null || P_0.Length < 5 || P_0[0] != 233)
		{
			return IntPtr.Zero;
		}
		return P_1 + 5 + BitConverter.ToInt32(P_0, 1);
	}

	public static void smethod_4544(List<byte> P_0, nint P_1, nint P_2, byte[] P_3, nint P_4)
	{
		if (false)
		{
			_ = 684701554;
		}
		Class1085.smethod_4850(1375482663L);
		if (P_4 != IntPtr.Zero)
		{
			smethod_4546(P_0, P_1, P_4);
			return;
		}
		P_0.AddRange(P_3);
		smethod_4546(P_0, P_1, P_2 + P_3.Length);
	}

	public static byte[] smethod_4545(nint P_0, nint P_1, int P_2)
	{
		byte[] array = new byte[P_2];
		array[0] = 233;
		BitConverter.GetBytes((int)(((IntPtr)P_1).ToInt64() - (((IntPtr)P_0).ToInt64() + 5))).CopyTo(array, 1);
		for (int i = 5; i < P_2; i++)
		{
			array[i] = 144;
		}
		return array;
	}

	public static void smethod_4546(List<byte> P_0, nint P_1, nint P_2)
	{
		smethod_4535(P_0, 2);
		long num = ((IntPtr)P_2).ToInt64() - (((IntPtr)P_1).ToInt64() + P_0.Count + 5);
		if (num >= int.MinValue && num <= int.MaxValue)
		{
			P_0.Add(233);
			P_0.AddRange(BitConverter.GetBytes((int)num));
			return;
		}
		P_0.AddRange(new byte[2] { 72, 184 });
		P_0.AddRange(BitConverter.GetBytes(((IntPtr)P_2).ToInt64()));
		P_0.AddRange(new byte[2] { 255, 224 });
	}

	static CryptoHelper()
	{
		Class1058.smethod_4787(730413144L);
		array = new byte[8][]
		{
			new byte[1] { 144 },
			new byte[2] { 102, 144 },
			new byte[3] { 15, 31, 0 },
			new byte[4] { 15, 31, 64, 0 },
			new byte[3] { 72, 135, 192 },
			new byte[3] { 72, 135, 201 },
			new byte[4] { 72, 141, 73, 0 },
			new byte[4] { 72, 141, 82, 0 }
		};
	}

	internal static string smethod_4547(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
