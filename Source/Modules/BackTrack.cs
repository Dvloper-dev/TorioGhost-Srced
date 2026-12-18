using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;
using ns4;

namespace ns20;

internal sealed class BackTrack : BaseModule
{
	[CompilerGenerated]
	internal static readonly BackTrack class460 = new BackTrack();

	[SpecialName]
	[CompilerGenerated]
	public static BackTrack smethod_2166()
	{
		return class460;
	}

	public BackTrack()
		: base(StringDecryptor.Decode_1227())
	{
	}

	protected override void method_939()
	{
		Class461.smethod_2172();
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1227(), true);
	}

	protected override void method_940()
	{
		Class461.smethod_2173();
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1227(), false);
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1227(), StringDecryptor.Decode_0());
	}
}
