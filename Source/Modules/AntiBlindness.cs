using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns20;

internal sealed class AntiBlindness : BaseModule
{
	[CompilerGenerated]
	internal static readonly AntiBlindness class543 = new AntiBlindness();

	[SpecialName]
	[CompilerGenerated]
	public static AntiBlindness smethod_2429()
	{
		return class543;
	}

	public AntiBlindness()
		: base(StringDecryptor.Decode_2233())
	{
	}

	protected override void method_939()
	{
		Class544.smethod_2430(true);
	}

	protected override void method_940()
	{
		Class544.smethod_2430(false);
	}
}
