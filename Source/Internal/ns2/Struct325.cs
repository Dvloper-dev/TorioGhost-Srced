using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal readonly struct Struct325 : IEquatable<Struct325>
{
	[CompilerGenerated]
	private readonly Enum29 enum29;

	[CompilerGenerated]
	private readonly bool @bool;

	[CompilerGenerated]
	private readonly Vector3 vector3;

	public Struct325(Enum29 P_0, bool P_1, Vector3 P_2)
	{
		enum29 = P_0;
		@bool = P_1;
		vector3 = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum29 method_1823()
	{
		return enum29;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1824(Enum29 P_0)
	{
		enum29 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_1825()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1826(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 method_1827()
	{
		return vector3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1828(Vector3 P_0)
	{
		vector3 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_1716());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_1829(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_1829(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_1717());
		P_0.Append(method_1823().ToString());
		P_0.Append(StringDecryptor.Decode_1718());
		P_0.Append(method_1825().ToString());
		P_0.Append(StringDecryptor.Decode_1719());
		P_0.Append(method_1827().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct325 P_0, Struct325 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct325 P_0, Struct325 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Enum29>.Default.GetHashCode(enum29) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(vector3);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct325)
		{
			return Equals((Struct325)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct325 P_0)
	{
		if (EqualityComparer<Enum29>.Default.Equals(enum29, P_0.enum29) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool))
		{
			return EqualityComparer<Vector3>.Default.Equals(vector3, P_0.vector3);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_1830(out Enum29 P_0, out bool P_1, out Vector3 P_2)
	{
		P_0 = method_1823();
		P_1 = method_1825();
		P_2 = method_1827();
	}
}
