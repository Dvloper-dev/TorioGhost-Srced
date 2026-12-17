using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal sealed class Class710(string, float, Func<float, Struct325[]>, Enum31 = Enum31.enum31, Enum32 = Enum32.enum32) : IEquatable<Class710>
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly float @float;

	[CompilerGenerated]
	private readonly Func<float, Struct325[]> func_2;

	[CompilerGenerated]
	private readonly Enum31 enum31;

	[CompilerGenerated]
	private readonly Enum32 enum32;

	[CompilerGenerated]
	private readonly Enum30 enum30;

	[CompilerGenerated]
	private Type property_317
	{
		[CompilerGenerated]
		get
		{
			return typeof(Class710);
		}
	}

	public Class710(string P_0, float P_1, Func<float, Struct325[]> P_2, Enum31 P_3 = Enum31.enum31, Enum32 P_4 = Enum32.enum32)
	{
		@string = P_0;
		@float = P_1;
		func_2 = P_2;
		enum31 = P_3;
		enum32 = P_4;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_1831()
	{
		return P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1832(string P_0)
	{
		P_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float method_1833()
	{
		return @float;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1834(float P_0)
	{
		@float = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<float, Struct325[]> method_1835()
	{
		return func_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1836(Func<float, Struct325[]> P_0)
	{
		func_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum31 method_1837()
	{
		return enum31;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1838(Enum31 P_0)
	{
		enum31 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum32 method_1839()
	{
		return enum32;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1840(Enum32 P_0)
	{
		enum32 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum30 method_1841()
	{
		return enum30;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1842(Enum30 P_0)
	{
		enum30 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_1720());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_1843(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_1843(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(StringDecryptor.Decode_1721());
		P_0.Append((object?)method_1831());
		P_0.Append(StringDecryptor.Decode_1722());
		P_0.Append(method_1833().ToString());
		P_0.Append(StringDecryptor.Decode_1723());
		P_0.Append(method_1835());
		P_0.Append(StringDecryptor.Decode_1724());
		P_0.Append(method_1837().ToString());
		P_0.Append(StringDecryptor.Decode_1725());
		P_0.Append(method_1839().ToString());
		P_0.Append(StringDecryptor.Decode_1726());
		P_0.Append(method_1841().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Class710? P_0, Class710? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Class710? P_0, Class710? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(property_317) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float)) * -1521134295 + EqualityComparer<Func<float, Struct325[]>>.Default.GetHashCode(func_2)) * -1521134295 + EqualityComparer<Enum31>.Default.GetHashCode(enum31)) * -1521134295 + EqualityComparer<Enum32>.Default.GetHashCode(enum32)) * -1521134295 + EqualityComparer<Enum30>.Default.GetHashCode(enum30);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Class710);
	}

	[CompilerGenerated]
	public bool Equals(Class710? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && property_317 == P_0.property_317 && EqualityComparer<string>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<Func<float, Struct325[]>>.Default.Equals(func_2, P_0.func_2) && EqualityComparer<Enum31>.Default.Equals(enum31, P_0.enum31) && EqualityComparer<Enum32>.Default.Equals(enum32, P_0.enum32))
			{
				return EqualityComparer<Enum30>.Default.Equals(enum30, P_0.enum30);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Class710 method_1844()
	{
		return new Class710(this);
	}

	[CompilerGenerated]
	private Class710(Class710 P_0)
	{
		@string = P_0.@string;
		@float = P_0.@float;
		func_2 = P_0.func_2;
		enum31 = P_0.enum31;
		enum32 = P_0.enum32;
		enum30 = P_0.enum30;
	}

	[CompilerGenerated]
	public void method_1845(out string P_0, out float P_1, out Func<float, Struct325[]> P_2, out Enum31 P_3, out Enum32 P_4)
	{
		P_0 = method_1831();
		P_1 = method_1833();
		P_2 = method_1835();
		P_3 = method_1837();
		P_4 = method_1839();
	}
}
