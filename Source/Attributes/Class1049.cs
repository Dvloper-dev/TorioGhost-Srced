using System;
using System.Runtime.CompilerServices;
using TorioClient.GUI;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class SettingItems : SettingAttributeBase
{
	[CompilerGenerated]
	internal ItemFilterPreset itemFilterPreset;

	public SettingItems(string P_0, string P_1, ItemFilterPreset P_2, [CallerLineNumber] int line = 0)
	{
		itemFilterPreset = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public ItemFilterPreset method_2634()
	{
		return itemFilterPreset;
	}
}
