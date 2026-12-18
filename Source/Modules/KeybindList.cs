using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class KeybindList : BaseModule
{
	[CompilerGenerated]
	internal static readonly KeybindList class762 = new KeybindList();

	[SpecialName]
	[CompilerGenerated]
	public static KeybindList smethod_3628()
	{
		return class762;
	}

	public KeybindList()
		: base(StringDecryptor.Decode_1312(), StringDecryptor.Decode_1898())
	{
	}

	protected override void method_939()
	{
		Class763.smethod_3632(true);
	}

	protected override void method_940()
	{
		Class763.smethod_3632(false);
	}
}
