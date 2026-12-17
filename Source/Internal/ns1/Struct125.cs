using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns1;

internal readonly struct Struct125 : IEquatable<Struct125>
{
	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	[CompilerGenerated]
	private readonly int int_1;

	public Struct125(int P_0, int P_1, int P_2)
	{
		@int = P_0;
		int_0 = P_1;
		int_1 = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_1097()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1098(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_1099()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1100(int P_0)
	{
		int_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_1101()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1102(int P_0)
	{
		int_1 = P_0;
	}

	public Struct125 method_1103(int P_0, int P_1, int P_2)
	{
		return new Struct125(method_1097() + P_0, method_1099() + P_1, method_1101() + P_2);
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(method_1097());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(method_1099());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(method_1101());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	private bool method_1104(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_1109());
		P_0.Append(method_1097().ToString());
		P_0.Append(StringDecryptor.Decode_1110());
		P_0.Append(method_1099().ToString());
		P_0.Append(StringDecryptor.Decode_1111());
		P_0.Append(method_1101().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct125 P_0, Struct125 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct125 P_0, Struct125 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_1);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct125)
		{
			return Equals((Struct125)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct125 P_0)
	{
		if (EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0))
		{
			return EqualityComparer<int>.Default.Equals(int_1, P_0.int_1);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_1105(out int P_0, out int P_1, out int P_2)
	{
		P_0 = method_1097();
		P_1 = method_1099();
		P_2 = method_1101();
	}
}
