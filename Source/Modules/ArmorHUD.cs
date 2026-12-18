using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns20;

internal sealed class ArmorHUD : BaseModule
{
	[CompilerGenerated]
	internal static readonly ArmorHUD class545 = new ArmorHUD();

	[SpecialName]
	[CompilerGenerated]
	public static ArmorHUD smethod_2432()
	{
		return class545;
	}

	public ArmorHUD()
		: base(StringDecryptor.Decode_1309(), StringDecryptor.Decode_1317())
	{
	}

	protected override void method_939()
	{
		Class546.smethod_2438(true);
	}

	protected override void method_940()
	{
		Class546.smethod_2438(false);
	}
}
