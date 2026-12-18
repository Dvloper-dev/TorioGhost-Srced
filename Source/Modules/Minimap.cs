using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class Minimap : BaseModule
{
	[CompilerGenerated]
	internal static readonly Minimap class776 = new Minimap();

	[SpecialName]
	[CompilerGenerated]
	public static Minimap smethod_3682()
	{
		return class776;
	}

	public Minimap()
		: base(StringDecryptor.Decode_1306())
	{
	}

	protected override void method_939()
	{
		Class777.smethod_3684(true);
	}

	protected override void method_940()
	{
		Class777.smethod_3684(false);
	}
}
