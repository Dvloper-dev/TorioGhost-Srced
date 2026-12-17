using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns1;

internal readonly struct Struct126 : IEquatable<Struct126>
{
	[CompilerGenerated]
	private readonly Struct125 struct125;

	[CompilerGenerated]
	private readonly Struct125 struct125_0;

	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	[CompilerGenerated]
	private readonly double @double;

	[CompilerGenerated]
	private readonly double double_0;

	[CompilerGenerated]
	private readonly double double_1;

	[CompilerGenerated]
	private readonly double double_2;

	public Struct126(Struct125 P_0, Struct125 P_1, int P_2, int P_3, double P_4, double P_5, double P_6, double P_7)
	{
		struct125 = P_0;
		struct125_0 = P_1;
		@int = P_2;
		int_0 = P_3;
		@double = P_4;
		double_0 = P_5;
		double_1 = P_6;
		double_2 = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public Struct125 method_1106()
	{
		return struct125;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1107(Struct125 P_0)
	{
		struct125 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Struct125 method_1108()
	{
		return struct125_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1109(Struct125 P_0)
	{
		struct125_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_1110()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1111(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_1112()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1113(int P_0)
	{
		int_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_1114()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1115(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_1116()
	{
		return double_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1117(double P_0)
	{
		double_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_1118()
	{
		return double_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1119(double P_0)
	{
		double_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_1120()
	{
		return double_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1121(double P_0)
	{
		double_2 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_1112());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_1122(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_1122(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_1114());
		P_0.Append(method_1106().ToString());
		P_0.Append(StringDecryptor.Decode_1115());
		P_0.Append(method_1108().ToString());
		P_0.Append(StringDecryptor.Decode_1116());
		P_0.Append(method_1110().ToString());
		P_0.Append(StringDecryptor.Decode_1117());
		P_0.Append(method_1112().ToString());
		P_0.Append(StringDecryptor.Decode_1118());
		P_0.Append(method_1114().ToString());
		P_0.Append(StringDecryptor.Decode_1119());
		P_0.Append(method_1116().ToString());
		P_0.Append(StringDecryptor.Decode_1120());
		P_0.Append(method_1118().ToString());
		P_0.Append(StringDecryptor.Decode_1121());
		P_0.Append(method_1120().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct126 P_0, Struct126 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct126 P_0, Struct126 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<Struct125>.Default.GetHashCode(struct125) * -1521134295 + EqualityComparer<Struct125>.Default.GetHashCode(struct125_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(@double)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(double_0)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(double_1)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(double_2);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct126)
		{
			return Equals((Struct126)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct126 P_0)
	{
		if (EqualityComparer<Struct125>.Default.Equals(struct125, P_0.struct125) && EqualityComparer<Struct125>.Default.Equals(struct125_0, P_0.struct125_0) && EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0) && EqualityComparer<double>.Default.Equals(@double, P_0.@double) && EqualityComparer<double>.Default.Equals(double_0, P_0.double_0) && EqualityComparer<double>.Default.Equals(double_1, P_0.double_1))
		{
			return EqualityComparer<double>.Default.Equals(double_2, P_0.double_2);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_1123(out Struct125 P_0, out Struct125 P_1, out int P_2, out int P_3, out double P_4, out double P_5, out double P_6, out double P_7)
	{
		P_0 = method_1106();
		P_1 = method_1108();
		P_2 = method_1110();
		P_3 = method_1112();
		P_4 = method_1114();
		P_5 = method_1116();
		P_6 = method_1118();
		P_7 = method_1120();
	}
}
