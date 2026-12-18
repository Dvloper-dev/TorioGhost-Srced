using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;

namespace ns19;

internal sealed class AutoBlockReset : BaseModule
{
	[CompilerGenerated]
	internal static readonly AutoBlockReset class313 = new AutoBlockReset();

	[SpecialName]
	[CompilerGenerated]
	public static AutoBlockReset smethod_1608()
	{
		return class313;
	}

	public AutoBlockReset()
		: base(StringDecryptor.Decode_1025())
	{
	}

	protected override void method_939()
	{
		Class314.smethod_1610(true);
	}

	protected override void method_940()
	{
		Class314.smethod_1610(false);
	}
}
