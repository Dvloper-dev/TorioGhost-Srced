using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class NoCamReset : BaseModule
{
	[CompilerGenerated]
	internal static readonly NoCamReset class802 = new NoCamReset();

	[SpecialName]
	[CompilerGenerated]
	public static NoCamReset smethod_3791()
	{
		return class802;
	}

	public NoCamReset()
		: base(StringDecryptor.Decode_2236())
	{
	}

	protected override void method_939()
	{
		Class803.smethod_3792(true);
	}

	protected override void method_940()
	{
		Class803.smethod_3792(false);
	}
}
