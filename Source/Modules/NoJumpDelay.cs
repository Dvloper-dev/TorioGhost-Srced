using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns17;

namespace ns19;

internal sealed class NoJumpDelay : BaseModule
{
	internal static string @string = StringDecryptor.Decode_3602();

	[CompilerGenerated]
	internal static readonly NoJumpDelay class366 = new NoJumpDelay();

	[SpecialName]
	[CompilerGenerated]
	public static NoJumpDelay smethod_1811()
	{
		return class366;
	}

	public NoJumpDelay()
		: base(StringDecryptor.Decode_1138())
	{
		method_1175();
	}

	[SpecialName]
	public static string smethod_1812()
	{
		return @string;
	}

	[SpecialName]
	public static void smethod_1813(string P_0)
	{
		@string = P_0 ?? StringDecryptor.Decode_3602();
		smethod_1811().method_1175();
	}

	internal void method_1175()
	{
		method_2374(string.Equals(@string, StringDecryptor.Decode_3907(), StringComparison.OrdinalIgnoreCase) ? StringDecryptor.Decode_3909() : StringDecryptor.Decode_3908());
	}

	protected override void method_939()
	{
		method_1176(true);
	}

	protected override void method_940()
	{
		method_1176(false);
	}

	public bool method_1176(bool P_0)
	{
		bool flag = string.Equals(smethod_1812(), StringDecryptor.Decode_3907(), StringComparison.OrdinalIgnoreCase);
		if (P_0 && flag)
		{
			ClientCore.smethod_762(false);
			Class368.smethod_1816();
			return true;
		}
		Class368.smethod_1817();
		return ClientCore.smethod_762(P_0);
	}
}
