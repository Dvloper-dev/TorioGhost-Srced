using System;
using System.Runtime.CompilerServices;
using TorioClient.GUI;
using ns4;

namespace ns18;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1048 : Class1037
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly ItemFilterPreset itemFilterPreset;

	public Class1048(string P_0, string P_1, string P_2, ItemFilterPreset P_3, [CallerLineNumber] int line = 0)
	{
		@string = P_1;
		itemFilterPreset = P_3;
		base._002Ector(P_0, P_2, line);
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
