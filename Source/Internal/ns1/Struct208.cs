using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns1;

internal readonly struct Struct208 : IEquatable<Struct208>
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly Enum17 enum17;

	public Struct208(string P_0, Enum17 P_1)
	{
		@string = P_0;
		enum17 = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_1334()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1335(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum17 method_1336()
	{
		return enum17;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1337(Enum17 P_0)
	{
		enum17 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_1259());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_1338(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_1338(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_1260());
		P_0.Append((object?)method_1334());
		P_0.Append(StringDecryptor.Decode_1261());
		P_0.Append(method_1336().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct208 P_0, Struct208 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct208 P_0, Struct208 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<Enum17>.Default.GetHashCode(enum17);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct208)
		{
			return Equals((Struct208)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct208 P_0)
	{
		if (EqualityComparer<string>.Default.Equals(@string, P_0.@string))
		{
			return EqualityComparer<Enum17>.Default.Equals(enum17, P_0.enum17);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_1339(out string P_0, out Enum17 P_1)
	{
		P_0 = method_1334();
		P_1 = method_1336();
	}
}
