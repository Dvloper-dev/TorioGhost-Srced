using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns20;

internal sealed class TrueSight : BaseModule
{
	[CompilerGenerated]
	internal static readonly TrueSight class524 = new TrueSight();

	[SpecialName]
	[CompilerGenerated]
	public static TrueSight smethod_2360()
	{
		return class524;
	}

	public TrueSight()
		: base(StringDecryptor.Decode_2226())
	{
	}

	protected override void method_939()
	{
		Class525.smethod_2361(true);
	}

	protected override void method_940()
	{
		Class525.smethod_2361(false);
	}
}
