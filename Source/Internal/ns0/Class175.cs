using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ns4;
using ns5;

namespace ns0;

public class Class175
{
	private readonly Dictionary<string, nint> dictionary_2 = new Dictionary<string, nint>();

	private readonly Dictionary<string, List<nint>> dictionary_2_0 = new Dictionary<string, List<nint>>();

	private readonly Dictionary<string, List<byte>> dictionary_2_1 = new Dictionary<string, List<byte>>();

	public void method_859(string P_0, nint P_1)
	{
		dictionary_2[P_0] = P_1;
	}

	public void method_860(string P_0, List<nint> P_1, List<byte> P_2 = null)
	{
		dictionary_2_0[P_0] = new List<nint>(P_1);
		if (P_2 != null)
		{
			dictionary_2_1[P_0] = new List<byte>(P_2);
		}
	}

	public nint method_861(string P_0)
	{
		Class1056.smethod_4780(2128074647L);
		if (!dictionary_2.TryGetValue(P_0, out var value))
		{
			return IntPtr.Zero;
		}
		return value;
	}

	public bool method_862(string P_0)
	{
		if (false)
		{
			_ = 1705468975;
		}
		if (dictionary_2.TryGetValue(P_0, out var value))
		{
			return value != IntPtr.Zero;
		}
		return false;
	}

	public List<nint> method_863()
	{
		Class1078.smethod_4834(2103410988L);
		if (!dictionary_2_0.TryGetValue(smethod_1204(new byte[10] { 251, 203, 211, 172, 131, 176, 170, 163, 173, 178 }, 189), out List<nint> value))
		{
			return new List<nint>();
		}
		return value;
	}

	public List<byte> method_864()
	{
		if (false)
		{
			_ = 1318524066;
		}
		Class1060.smethod_4792(1430401880L);
		if (!dictionary_2_1.TryGetValue(smethod_1204(new byte[10] { 18, 32, 58, 59, 26, 43, 51, 60, 52, 41 }, 84), out List<byte> value))
		{
			return new List<byte>();
		}
		return value;
	}

	[SpecialName]
	public IReadOnlyDictionary<string, nint> method_865()
	{
		return dictionary_2;
	}

	private static string smethod_1204(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
