using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns20;

internal sealed class GhostHand : BaseModule
{
	[CompilerGenerated]
	internal static readonly GhostHand class472 = new GhostHand();

	[SpecialName]
	[CompilerGenerated]
	public static GhostHand smethod_2206()
	{
		return class472;
	}

	public GhostHand()
		: base(StringDecryptor.Decode_2250(), StringDecryptor.Decode_1241())
	{
	}

	protected override void method_939()
	{
		Class473.smethod_2208(true);
	}

	protected override void method_940()
	{
		Class473.smethod_2208(false);
	}
}
