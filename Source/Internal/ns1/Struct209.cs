using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns1;

internal readonly struct Struct209 : IEquatable<Struct209>
{
	[CompilerGenerated]
	private readonly Struct208? nullable_1;

	[CompilerGenerated]
	private readonly Struct208? nullable_1_0;

	[CompilerGenerated]
	private readonly Struct208? nullable_1_1;

	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly float @float;

	[CompilerGenerated]
	private readonly bool @bool;

	[CompilerGenerated]
	private readonly bool bool_0;

	public Struct209(Struct208? P_0, Struct208? P_1, Struct208? P_2, string P_3 = "", float P_4 = float.NaN, bool P_5 = false, bool P_6 = false)
	{
		nullable_1 = P_0;
		nullable_1_0 = P_1;
		nullable_1_1 = P_2;
		@string = P_3;
		@float = P_4;
		@bool = P_5;
		bool_0 = P_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public Struct208? method_1340()
	{
		return nullable_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1341(Struct208? P_0)
	{
		nullable_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Struct208? method_1342()
	{
		return nullable_1_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1343(Struct208? P_0)
	{
		nullable_1_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Struct208? method_1344()
	{
		return nullable_1_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1345(Struct208? P_0)
	{
		nullable_1_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_1346()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1347(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float method_1348()
	{
		return @float;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1349(float P_0)
	{
		@float = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_1350()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1351(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_1352()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1353(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	public Struct208? method_1354()
	{
		return method_1340() ?? method_1342() ?? method_1344();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_1262());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_1355(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_1355(StringBuilder P_0)
	{
		P_0.Append(StringDecryptor.Decode_1263());
		P_0.Append(method_1340().ToString());
		P_0.Append(StringDecryptor.Decode_1264());
		P_0.Append(method_1342().ToString());
		P_0.Append(StringDecryptor.Decode_1265());
		P_0.Append(method_1344().ToString());
		P_0.Append(StringDecryptor.Decode_1266());
		P_0.Append((object?)method_1346());
		P_0.Append(StringDecryptor.Decode_1267());
		P_0.Append(method_1348().ToString());
		P_0.Append(StringDecryptor.Decode_1268());
		P_0.Append(method_1350().ToString());
		P_0.Append(StringDecryptor.Decode_1269());
		P_0.Append(method_1352().ToString());
		P_0.Append(StringDecryptor.Decode_1270());
		P_0.Append(method_1354().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct209 P_0, Struct209 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct209 P_0, Struct209 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Struct208?>.Default.GetHashCode(nullable_1) * -1521134295 + EqualityComparer<Struct208?>.Default.GetHashCode(nullable_1_0)) * -1521134295 + EqualityComparer<Struct208?>.Default.GetHashCode(nullable_1_1)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_0);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Struct209)
		{
			return Equals((Struct209)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct209 P_0)
	{
		if (EqualityComparer<Struct208?>.Default.Equals(nullable_1, P_0.nullable_1) && EqualityComparer<Struct208?>.Default.Equals(nullable_1_0, P_0.nullable_1_0) && EqualityComparer<Struct208?>.Default.Equals(nullable_1_1, P_0.nullable_1_1) && EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool))
		{
			return EqualityComparer<bool>.Default.Equals(bool_0, P_0.bool_0);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_1356(out Struct208? P_0, out Struct208? P_1, out Struct208? P_2, out string P_3, out float P_4, out bool P_5, out bool P_6)
	{
		P_0 = method_1340();
		P_1 = method_1342();
		P_2 = method_1344();
		P_3 = method_1346();
		P_4 = method_1348();
		P_5 = method_1350();
		P_6 = method_1352();
	}
}
