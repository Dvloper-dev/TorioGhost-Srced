using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

public class Class195
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly Enum7 enum7;

	[CompilerGenerated]
	private readonly int @int;

	[SpecialName]
	[CompilerGenerated]
	public string method_931()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum7 method_932()
	{
		return enum7;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_933()
	{
		return @int;
	}

	public Class195(string P_0, Enum7 P_1 = Enum7.enum7, int P_2 = 0)
	{
		@string = P_0;
		enum7 = P_1;
		@int = P_2;
	}

	public bool method_934(string? version, out string P_1)
	{
		P_1 = Class201.smethod_1243(method_931(), version) ?? StringDecryptor.Decode_0();
		return P_1.Length > 0;
	}
}
