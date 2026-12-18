using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class TargetAura : BaseModule
{
	[CompilerGenerated]
	internal static readonly TargetAura class816 = new TargetAura();

	[SpecialName]
	[CompilerGenerated]
	public static TargetAura smethod_3835()
	{
		return class816;
	}

	public TargetAura()
		: base(StringDecryptor.Decode_1298())
	{
	}

	protected override void method_939()
	{
		Class817.smethod_3838(true);
	}

	protected override void method_940()
	{
		Class817.smethod_3838(false);
	}
}
