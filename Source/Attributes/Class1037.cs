using System;
using System.Runtime.CompilerServices;

namespace ns4;

internal abstract class SettingAttributeBase(string P_0 = "", string P_1 = "", int P_2 = 0) : Attribute()
{
	[CompilerGenerated]
	internal string @string = P_0;

	[CompilerGenerated]
	internal string CardId = P_1;

	[CompilerGenerated]
	internal int @int = P_2;

	[SpecialName]
	[CompilerGenerated]
	public string method_2585()
	{
		return P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2586()
	{
		return P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2587()
	{
		return P_2;
	}
}
