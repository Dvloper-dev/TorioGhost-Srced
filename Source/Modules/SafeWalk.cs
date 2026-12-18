using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns19;

internal sealed class SafeWalk : BaseModule
{
	[CompilerGenerated]
	internal static readonly SafeWalk class373 = new SafeWalk();

	[SpecialName]
	[CompilerGenerated]
	public static SafeWalk smethod_1831()
	{
		return class373;
	}

	public SafeWalk()
		: base(StringDecryptor.Decode_1144(), StringDecryptor.Decode_1145())
	{
	}

	protected override void method_939()
	{
		Class374.smethod_1834(true);
	}

	protected override void method_940()
	{
		Class374.smethod_1834(false);
	}
}
