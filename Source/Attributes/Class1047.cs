using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingSlots : SettingAttributeBase
{
	[CompilerGenerated]
	internal string @string;

	public SettingSlots(string P_0, string P_1, string P_2, [CallerLineNumber] int line = 0)
	{
		@string = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2631()
	{
		return @string;
	}
}
