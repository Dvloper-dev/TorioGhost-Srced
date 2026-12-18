using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class PotCounter : BaseModule
{
	[CompilerGenerated]
	internal static readonly PotCounter class812 = new PotCounter();

	[SpecialName]
	[CompilerGenerated]
	public static PotCounter smethod_3826()
	{
		return class812;
	}

	public PotCounter()
		: base(StringDecryptor.Decode_1310(), StringDecryptor.Decode_2012())
	{
	}

	protected override void method_939()
	{
		Class813.smethod_3829(true);
	}

	protected override void method_940()
	{
		Class813.smethod_3829(false);
	}
}
