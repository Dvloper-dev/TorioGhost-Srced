using System;
using System.Runtime.CompilerServices;
using TorioClient.GUI;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1049 : Class1037
{
	[CompilerGenerated]
	private readonly ItemFilterPreset itemFilterPreset;

	public Class1049(string P_0, string P_1, ItemFilterPreset P_2, [CallerLineNumber] int line = 0)
	{
		itemFilterPreset = P_2;
		base._002Ector(P_0, P_1, line);
	}

	[SpecialName]
	[CompilerGenerated]
	public ItemFilterPreset method_2634()
	{
		return itemFilterPreset;
	}
}
