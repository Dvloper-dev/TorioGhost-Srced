using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

public readonly struct Struct389 : IEquatable<Struct389>
{
	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly double @double;

	[CompilerGenerated]
	private readonly nint nint;

	public Struct389(int P_0, double P_1, nint P_2)
	{
		@int = P_0;
		@double = P_1;
		nint = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2273()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2274(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2275()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2276(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint method_2277()
	{
		return nint;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2278(nint P_0)
	{
		nint = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_3052());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_2279(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_2279(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_3053());
		P_0.Append(method_2273().ToString());
		P_0.Append(StringDecryptor.Decode_3054());
		P_0.Append(method_2275().ToString());
		P_0.Append(StringDecryptor.Decode_3055());
		P_0.Append(((object)method_2277()/*cast due to .constrained prefix*/).ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct389 P_0, Struct389 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct389 P_0, Struct389 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(@double)) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(nint);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct389)
		{
			return Equals((Struct389)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct389 P_0)
	{
		if (EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<double>.Default.Equals(@double, P_0.@double))
		{
			return EqualityComparer<nint>.Default.Equals(nint, P_0.nint);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_2280(out int P_0, out double P_1, out nint P_2)
	{
		P_0 = method_2273();
		P_1 = method_2275();
		P_2 = method_2277();
	}
}
