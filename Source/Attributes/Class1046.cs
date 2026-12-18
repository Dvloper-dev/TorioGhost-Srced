using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingSimple : SettingAttributeBase
{
	public SettingSimple(string P_0, string P_1, [CallerLineNumber] int line = 0)
		: base(P_0, P_1, line)
	{
	}
}
