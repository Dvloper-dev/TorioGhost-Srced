using System;
using System.Runtime.CompilerServices;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingRange2 : SettingAttributeBase
{
	[CompilerGenerated]
	internal string[] array = new string[2] { default!, default! };

	public SettingRange2(string P_0, string P_1, string P_2, string P_3, [CallerLineNumber] int line = 0)
		: base(P_0, P_1, line)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string[] method_2618()
	{
		return array;
	}

	public int method_2619(object? P_0)
	{
		try
		{
			return (!Convert.ToBoolean(P_0)) ? 1 : 0;
		}
		catch
		{
			return 0;
		}
	}
}
