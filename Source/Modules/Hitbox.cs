using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns17;

namespace ns20;

internal sealed class Hitbox : BaseModule
{
	[CompilerGenerated]
	internal static readonly Hitbox class474 = new Hitbox();

	[SpecialName]
	[CompilerGenerated]
	public static Hitbox smethod_2211()
	{
		return class474;
	}

	public Hitbox()
		: base(StringDecryptor.Decode_1242())
	{
	}

	protected override void method_939()
	{
		Class475.smethod_2214(true, Class475.smethod_2212(), Class475.smethod_2213());
	}

	protected override void method_940()
	{
		Class475.smethod_2214(false, Class475.smethod_2212(), Class475.smethod_2213());
	}
}
