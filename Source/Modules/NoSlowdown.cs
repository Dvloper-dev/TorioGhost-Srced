using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;
using ns4;

namespace ns19;

internal sealed class NoSlowdown : BaseModule
{
	[CompilerGenerated]
	internal static readonly NoSlowdown class371 = new NoSlowdown();

	[SpecialName]
	[CompilerGenerated]
	public static NoSlowdown smethod_1828()
	{
		return class371;
	}

	public NoSlowdown()
		: base(StringDecryptor.Decode_2319())
	{
	}

	protected override void method_939()
	{
		method_1177(true);
	}

	protected override void method_940()
	{
		method_1177(false);
	}

	public bool method_1177(bool P_0)
	{
		return ClientCore.smethod_766(P_0);
	}

	internal static void smethod_1829()
	{
		if (NotificationState.smethod_4605() != null)
		{
			smethod_1828().method_2373(NotificationState.smethod_4609(StringDecryptor.Decode_2318()));
		}
	}
}
