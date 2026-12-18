using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns17;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingEnum : SettingAttributeBase
{
	public SettingEnum(string P_0, string P_1, [CallerLineNumber] int line = 0)
		: base(P_0, P_1, line)
	{
	}
}
