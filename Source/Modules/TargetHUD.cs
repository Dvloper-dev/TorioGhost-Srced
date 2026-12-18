using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class TargetHUD : BaseModule
{
	[CompilerGenerated]
	internal static readonly TargetHUD class819 = new TargetHUD();

	[SpecialName]
	[CompilerGenerated]
	public static TargetHUD smethod_3850()
	{
		return class819;
	}

	public TargetHUD()
		: base(StringDecryptor.Decode_1307())
	{
	}

	protected override void method_939()
	{
		Class820.smethod_3859(true);
	}

	protected override void method_940()
	{
		Class820.smethod_3859(false);
	}
}
