using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class PlayerList : BaseModule
{
	[CompilerGenerated]
	internal static readonly PlayerList class804 = new PlayerList();

	[SpecialName]
	[CompilerGenerated]
	public static PlayerList smethod_3794()
	{
		return class804;
	}

	public PlayerList()
		: base(StringDecryptor.Decode_1308(), StringDecryptor.Decode_2007())
	{
	}

	protected override void method_939()
	{
		Class805.smethod_3797(true);
	}

	protected override void method_940()
	{
		Class805.smethod_3797(false);
	}
}
