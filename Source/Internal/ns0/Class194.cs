using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns0;

public class Class194
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly Enum7 enum7;

	[CompilerGenerated]
	private readonly int @int;

	private readonly string? string_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_927()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum7 method_928()
	{
		return enum7;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_929()
	{
		return @int;
	}

	public Class194(string P_0, Enum7 P_1 = Enum7.enum7, int P_2 = 0)
	{
		Class1057.smethod_4783(1067170844L);
		base._002Ector();
		@string = P_0;
		enum7 = P_1;
		@int = P_2;
	}

	public Class194(string P_0, string P_1, Enum7 P_2 = Enum7.enum7, int P_3 = 0)
	{
		Class1070.smethod_4815(652948418L);
		this._002Ector(P_0, P_2, P_3);
		string_0 = P_1;
	}

	[SpecialName]
	public string method_930()
	{
		if (false)
		{
			_ = 271901505;
		}
		return string_0 ?? Class201.smethod_1243(method_927(), StringDecryptor.Decode_503()) ?? StringDecryptor.Decode_0();
	}
}
