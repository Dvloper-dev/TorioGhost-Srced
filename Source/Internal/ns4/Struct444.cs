using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns4;

internal readonly struct Struct444 : IEquatable<Struct444>
{
	[CompilerGenerated]
	private readonly double @double;

	[CompilerGenerated]
	private readonly double double_0;

	public Struct444(double P_0, double P_1)
	{
		@double = P_0;
		double_0 = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2637()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2638(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2639()
	{
		return double_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2640(double P_0)
	{
		double_0 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_3321());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_2641(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_2641(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_3322());
		P_0.Append(method_2637().ToString());
		P_0.Append(StringDecryptor.Decode_3323());
		P_0.Append(method_2639().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct444 P_0, Struct444 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct444 P_0, Struct444 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<double>.Default.GetHashCode(@double) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(double_0);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct444)
		{
			return Equals((Struct444)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct444 P_0)
	{
		if (EqualityComparer<double>.Default.Equals(@double, P_0.@double))
		{
			return EqualityComparer<double>.Default.Equals(double_0, P_0.double_0);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_2642(out double P_0, out double P_1)
	{
		P_0 = method_2637();
		P_1 = method_2639();
	}
}
