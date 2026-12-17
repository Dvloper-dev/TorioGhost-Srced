using System.Runtime.CompilerServices;
using ns5;

namespace ns0;

public class Class196
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly Enum7 enum7;

	[CompilerGenerated]
	private readonly int @int;

	[SpecialName]
	[CompilerGenerated]
	public string method_935()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum7 method_936()
	{
		return enum7;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_937()
	{
		return @int;
	}

	public Class196(string P_0, Enum7 P_1 = Enum7.enum7, int P_2 = 0)
	{
		@string = P_0;
		enum7 = P_1;
		@int = P_2;
	}

	public bool method_938(string? version, out string[] P_1)
	{
		if (false)
		{
			_ = 945114258;
		}
		Class1084.smethod_4846(1743010813L);
		P_1 = Class201.smethod_1242(method_935(), version);
		return P_1.Length != 0;
	}
}
