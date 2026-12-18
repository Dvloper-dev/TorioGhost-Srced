using System;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns3;

public static class Class884
{
	public static bool smethod_4135(bool P_0, string[]? allowedItems)
	{
		if (!P_0)
		{
			return true;
		}
		if (allowedItems == null || allowedItems.Length == 0)
		{
			return true;
		}
		string text = ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_839();
		foreach (string text2 in allowedItems)
		{
			if (string.IsNullOrWhiteSpace(text2))
			{
				continue;
			}
			string text3 = text2.Trim().ToLowerInvariant();
			if (text3 == StringDecryptor.Decode_839() || text3 == StringDecryptor.Decode_1550() || text3 == StringDecryptor.Decode_2982() || text3 == StringDecryptor.Decode_2983())
			{
				if (text == StringDecryptor.Decode_839() || text.Contains(StringDecryptor.Decode_839()) || text.Contains(StringDecryptor.Decode_1550()) || text.Length == 0)
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_725())
			{
				if (text.Contains(StringDecryptor.Decode_578()) || smethod_4136(text) || text.Contains(StringDecryptor.Decode_721()) || text.Contains(StringDecryptor.Decode_722()) || text.Contains(StringDecryptor.Decode_1283()))
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_574())
			{
				if (smethod_4136(text))
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_727())
			{
				if (text.Contains(StringDecryptor.Decode_573()) || text.Contains(StringDecryptor.Decode_575()) || text.Contains(StringDecryptor.Decode_2984()) || text.Contains(StringDecryptor.Decode_576()) || text.Contains(StringDecryptor.Decode_577()))
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_2084() || text3 == StringDecryptor.Decode_202() || text3 == StringDecryptor.Decode_668())
			{
				if (smethod_4137(text))
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_740())
			{
				if (!text.Contains(StringDecryptor.Decode_578()) && !smethod_4136(text) && !text.Contains(StringDecryptor.Decode_721()) && !text.Contains(StringDecryptor.Decode_722()) && !text.Contains(StringDecryptor.Decode_1283()))
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_723())
			{
				if (text.Contains(StringDecryptor.Decode_723()) && !text.Contains(StringDecryptor.Decode_724()))
				{
					return true;
				}
			}
			else if (text3 == StringDecryptor.Decode_738() || text3 == StringDecryptor.Decode_2985())
			{
				if (text.Contains(StringDecryptor.Decode_519()) || text.Contains(StringDecryptor.Decode_521()) || text.Contains(StringDecryptor.Decode_2986()) || text.Contains(StringDecryptor.Decode_841()) || text.Contains(StringDecryptor.Decode_523()) || text.Contains(StringDecryptor.Decode_524()) || text.Contains(StringDecryptor.Decode_520()) || text.Contains(StringDecryptor.Decode_530()) || text.Contains(StringDecryptor.Decode_531()) || text.Contains(StringDecryptor.Decode_533()) || text.Contains(StringDecryptor.Decode_534()) || text.Contains(StringDecryptor.Decode_535()) || text.Contains(StringDecryptor.Decode_606()) || text.Contains(StringDecryptor.Decode_842()) || text.Contains(StringDecryptor.Decode_527()) || text.Contains(StringDecryptor.Decode_844()) || text.Contains(StringDecryptor.Decode_843()) || text.Contains(StringDecryptor.Decode_538()) || text.Contains(StringDecryptor.Decode_2987()) || text.Contains(StringDecryptor.Decode_750()) || text.Contains(StringDecryptor.Decode_738()))
				{
					return true;
				}
			}
			else if (text.Contains(text3))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool smethod_4136(string P_0)
	{
		if (P_0.Contains(StringDecryptor.Decode_574()))
		{
			return !P_0.Contains(StringDecryptor.Decode_573());
		}
		return false;
	}

	public static bool smethod_4137(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = P_0.ToLowerInvariant();
		if (text == StringDecryptor.Decode_839() || text.Contains(StringDecryptor.Decode_1550()) || text.Length == 0)
		{
			return false;
		}
		if (!text.Contains(StringDecryptor.Decode_2084()) && !text.Contains(StringDecryptor.Decode_588()) && !text.Contains(StringDecryptor.Decode_597()) && !text.Contains(StringDecryptor.Decode_2988()) && !text.Contains(StringDecryptor.Decode_644()) && !text.Contains(StringDecryptor.Decode_668()) && !text.Contains(StringDecryptor.Decode_666()) && !text.Contains(StringDecryptor.Decode_670()) && !text.Contains(StringDecryptor.Decode_593()) && !text.Contains(StringDecryptor.Decode_671()) && !text.Contains(StringDecryptor.Decode_672()) && !text.Contains(StringDecryptor.Decode_646()) && !text.Contains(StringDecryptor.Decode_647()) && !text.Contains(StringDecryptor.Decode_596()) && !text.Contains(StringDecryptor.Decode_665()) && !text.Contains(StringDecryptor.Decode_1544()) && !text.Contains(StringDecryptor.Decode_1546()) && !text.Contains(StringDecryptor.Decode_1547()) && !text.Contains(StringDecryptor.Decode_675()) && !text.Contains(StringDecryptor.Decode_676()) && !text.Contains(StringDecryptor.Decode_674()) && !text.Contains(StringDecryptor.Decode_667()) && !text.Contains(StringDecryptor.Decode_690()) && !text.Contains(StringDecryptor.Decode_678()) && !text.Contains(StringDecryptor.Decode_677()) && !text.Contains(StringDecryptor.Decode_669()) && !text.Contains(StringDecryptor.Decode_673()) && !text.Contains(StringDecryptor.Decode_686()) && !text.Contains(StringDecryptor.Decode_688()) && !text.Contains(StringDecryptor.Decode_687()) && !text.Contains(StringDecryptor.Decode_656()) && !text.Contains(StringDecryptor.Decode_594()) && !text.Contains(StringDecryptor.Decode_683()) && !text.Contains(StringDecryptor.Decode_648()) && !text.Contains(StringDecryptor.Decode_659()) && !text.Contains(StringDecryptor.Decode_658()) && !text.Contains(StringDecryptor.Decode_2989()) && !text.Contains(StringDecryptor.Decode_684()) && !text.Contains(StringDecryptor.Decode_1594()) && !text.Contains(StringDecryptor.Decode_1193()) && !text.Contains(StringDecryptor.Decode_2990()) && !text.Contains(StringDecryptor.Decode_1171()) && !text.Contains(StringDecryptor.Decode_2991()) && !text.Contains(StringDecryptor.Decode_151()) && !text.Contains(StringDecryptor.Decode_148()) && !text.Contains(StringDecryptor.Decode_150()) && !text.Contains(StringDecryptor.Decode_680()) && !text.Contains(StringDecryptor.Decode_681()) && !text.Contains(StringDecryptor.Decode_693()) && !text.Contains(StringDecryptor.Decode_697()) && !text.Contains(StringDecryptor.Decode_698()) && !text.Contains(StringDecryptor.Decode_2992()) && !text.Contains(StringDecryptor.Decode_245()) && !text.Contains(StringDecryptor.Decode_603()) && !text.Contains(StringDecryptor.Decode_1616()) && !text.Contains(StringDecryptor.Decode_700()) && !text.Contains(StringDecryptor.Decode_1604()) && !text.Contains(StringDecryptor.Decode_2993()) && !text.Contains(StringDecryptor.Decode_2994()) && !text.Contains(StringDecryptor.Decode_2995()) && !text.Contains(StringDecryptor.Decode_1598()) && !text.Contains(StringDecryptor.Decode_1548()) && !text.Contains(StringDecryptor.Decode_655()) && !text.Contains(StringDecryptor.Decode_1526()) && !text.Contains(StringDecryptor.Decode_1581()) && !text.Contains(StringDecryptor.Decode_1560()) && !text.Contains(StringDecryptor.Decode_685()) && !text.Contains(StringDecryptor.Decode_689()) && !text.Contains(StringDecryptor.Decode_691()) && !text.Contains(StringDecryptor.Decode_663()) && !text.Contains(StringDecryptor.Decode_705()) && !text.Contains(StringDecryptor.Decode_660()) && !text.Contains(StringDecryptor.Decode_2996()) && !text.Contains(StringDecryptor.Decode_639()) && !text.Contains(StringDecryptor.Decode_640()) && !text.Contains(StringDecryptor.Decode_608()) && !text.Contains(StringDecryptor.Decode_2997()) && !text.Contains(StringDecryptor.Decode_2998()))
		{
			return text.Contains(StringDecryptor.Decode_692());
		}
		return true;
	}

	public static bool smethod_4138(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0) || P_0 == StringDecryptor.Decode_839() || P_0.Contains(StringDecryptor.Decode_1550()))
		{
			return false;
		}
		string text = P_0.ToLowerInvariant();
		if (!text.Contains(StringDecryptor.Decode_578()) && !text.Contains(StringDecryptor.Decode_574()) && !text.Contains(StringDecryptor.Decode_721()) && !text.Contains(StringDecryptor.Decode_1283()) && !text.Contains(StringDecryptor.Decode_722()) && !text.Contains(StringDecryptor.Decode_573()) && !text.Contains(StringDecryptor.Decode_575()) && !text.Contains(StringDecryptor.Decode_2984()) && !text.Contains(StringDecryptor.Decode_576()) && !text.Contains(StringDecryptor.Decode_577()) && !text.Contains(StringDecryptor.Decode_723()))
		{
			return text.Contains(StringDecryptor.Decode_724());
		}
		return true;
	}

	public static bool smethod_4139(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0) || P_0 == StringDecryptor.Decode_839() || P_0.Contains(StringDecryptor.Decode_1550()))
		{
			return false;
		}
		string text = P_0.ToLowerInvariant();
		if (!text.Contains(StringDecryptor.Decode_573()) && !text.Contains(StringDecryptor.Decode_574()) && !text.Contains(StringDecryptor.Decode_575()) && !text.Contains(StringDecryptor.Decode_2984()) && !text.Contains(StringDecryptor.Decode_576()))
		{
			return text.Contains(StringDecryptor.Decode_577());
		}
		return true;
	}

	public static bool smethod_4140(bool P_0, string? P_1)
	{
		if (!P_0 || string.IsNullOrWhiteSpace(P_1))
		{
			return false;
		}
		string[] allowedItems = P_1.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		return smethod_4135(P_0, allowedItems);
	}

	public static string[] smethod_4141(string? input, string P_1 = "sword, axe")
	{
		return (string.IsNullOrWhiteSpace(input) ? P_1 : input).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}
}
