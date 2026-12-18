using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;

namespace ns19;

internal sealed class ReachDisplaySpoof : BaseModule
{
	[CompilerGenerated]
	internal static readonly ReachDisplaySpoof class277 = new ReachDisplaySpoof();

	[SpecialName]
	[CompilerGenerated]
	public static ReachDisplaySpoof smethod_1503()
	{
		return class277;
	}

	public ReachDisplaySpoof()
		: base(StringDecryptor.Decode_979(), StringDecryptor.Decode_980())
	{
	}

	protected override void method_939()
	{
		Class278.smethod_1505(true, Class278.smethod_1504());
	}

	protected override void method_940()
	{
		Class278.smethod_1505(false, Class278.smethod_1504());
	}
}
