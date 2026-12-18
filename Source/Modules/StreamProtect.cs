using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;

namespace ns19;

internal sealed class StreamProtect : BaseModule
{
	[CompilerGenerated]
	internal static readonly StreamProtect class282 = new StreamProtect();

	[SpecialName]
	[CompilerGenerated]
	public static StreamProtect smethod_1513()
	{
		return class282;
	}

	public StreamProtect()
		: base(StringDecryptor.Decode_35())
	{
	}

	protected override void method_939()
	{
		Class283.smethod_1517(true);
	}

	protected override void method_940()
	{
		Class283.smethod_1517(false);
	}
}
