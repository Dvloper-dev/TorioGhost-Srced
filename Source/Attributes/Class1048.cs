using System;
using System.Runtime.CompilerServices;
using TorioClient.GUI;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingFilter : SettingAttributeBase
{
	[CompilerGenerated]
	internal string @string;

	[CompilerGenerated]
	internal ItemFilterPreset itemFilterPreset;

	public SettingFilter(string P_0, string P_1, string P_2, ItemFilterPreset P_3, [CallerLineNumber] int line = 0)
	{
		@string = P_1;
		itemFilterPreset = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2632()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public ItemFilterPreset method_2633()
	{
		return itemFilterPreset;
	}
}
