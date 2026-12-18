using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class NameSpoofer : BaseModule
{
	[CompilerGenerated]
	internal static readonly NameSpoofer class792 = new NameSpoofer();

	[SpecialName]
	[CompilerGenerated]
	public static NameSpoofer smethod_3744()
	{
		return class792;
	}

	public NameSpoofer()
		: base(StringDecryptor.Decode_1986(), StringDecryptor.Decode_175())
	{
	}

	protected override void method_939()
	{
		Class793.smethod_3760(true);
	}

	protected override void method_940()
	{
		Class793.smethod_3760(false);
	}
}
