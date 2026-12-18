using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns3;

namespace ns20;

internal sealed class Tracers : BaseModule
{
	[CompilerGenerated]
	internal static readonly Tracers class827 = new Tracers();

	[SpecialName]
	[CompilerGenerated]
	public static Tracers smethod_3870()
	{
		return class827;
	}

	public Tracers()
		: base(StringDecryptor.Decode_1287())
	{
	}

	protected override void method_939()
	{
		Class828.smethod_3875(true);
	}

	protected override void method_940()
	{
		Class828.smethod_3875(false);
	}
}
