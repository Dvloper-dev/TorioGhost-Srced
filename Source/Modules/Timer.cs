using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns19;

internal sealed class Timer : BaseModule
{
	[CompilerGenerated]
	internal static readonly Timer class381 = new Timer();

	[SpecialName]
	[CompilerGenerated]
	public static Timer smethod_1858()
	{
		return class381;
	}

	public Timer()
		: base(StringDecryptor.Decode_1149())
	{
	}

	protected override void method_939()
	{
		Class382.smethod_1859(true, Class382.smethod_1864(), Class382.smethod_1863());
	}

	protected override void method_940()
	{
		Class382.smethod_1859(false, Class382.smethod_1864());
	}
}
