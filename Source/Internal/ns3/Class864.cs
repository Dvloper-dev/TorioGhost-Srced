using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class864
{
	internal const char @char = '|';

	public static bool smethod_4054(string? P_0)
	{
		return P_0?.StartsWith(StringDecryptor.Decode_2825(), StringComparison.OrdinalIgnoreCase) ?? false;
	}

	public static IEnumerable<string> smethod_4055(string? key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			yield break;
		}
		string[] array = key.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length > 0 && !text.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
			{
				yield return text;
			}
		}
	}

	public static string? smethod_4056(string? P_0)
	{
		foreach (string item in smethod_4055(P_0))
		{
			if (!smethod_4054(item))
			{
				return item;
			}
		}
		return null;
	}

	public static string? smethod_4057(string? P_0)
	{
		foreach (string item in smethod_4055(P_0))
		{
			if (smethod_4054(item))
			{
				return item;
			}
		}
		return null;
	}

	public static string smethod_4058(string? P_0, string? P_1, bool P_2)
	{
		if (P_1 != null && P_1.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			P_1 = null;
		}
		string text = (P_2 ? smethod_4056(P_0) : P_1);
		string text2 = (P_2 ? P_1 : smethod_4057(P_0));
		if (text != null && text2 != null)
		{
			return text + StringDecryptor.Decode_488() + text2;
		}
		return text ?? text2 ?? StringDecryptor.Decode_55();
	}

	public static string smethod_4059(string? key)
	{
		return (Class866.smethod_4061() ? smethod_4057(key) : smethod_4056(key)) ?? StringDecryptor.Decode_55();
	}

	public static bool smethod_4060(string? P_0, string? P_1)
	{
		foreach (string item in smethod_4055(P_0))
		{
			foreach (string item2 in smethod_4055(P_1))
			{
				if (item.Equals(item2, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}
}
