using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns4;

internal sealed class Class994(string, string, double, nint) : IEquatable<Class994>
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly string string_0;

	[CompilerGenerated]
	private readonly double @double;

	[CompilerGenerated]
	private readonly nint nint;

	[CompilerGenerated]
	private Type property_445
	{
		[CompilerGenerated]
		get
		{
			return typeof(Class994);
		}
	}

	public Class994(string P_0, string P_1, double P_2, nint P_3)
	{
		@string = P_0;
		string_0 = P_1;
		@double = P_2;
		nint = P_3;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2483()
	{
		return P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2484(string P_0)
	{
		P_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2485()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2486(string P_0)
	{
		string_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double method_2487()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2488(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint method_2489()
	{
		return nint;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2490(nint P_0)
	{
		nint = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_3264());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_2491(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_2491(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(StringDecryptor.Decode_1721());
		P_0.Append((object?)method_2483());
		P_0.Append(StringDecryptor.Decode_3265());
		P_0.Append((object?)method_2485());
		P_0.Append(StringDecryptor.Decode_1267());
		P_0.Append(method_2487().ToString());
		P_0.Append(StringDecryptor.Decode_3266());
		P_0.Append(((object)method_2489()/*cast due to .constrained prefix*/).ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Class994? P_0, Class994? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Class994? P_0, Class994? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(property_445) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(string_0)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(@double)) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(nint);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Class994);
	}

	[CompilerGenerated]
	public bool Equals(Class994? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && property_445 == P_0.property_445 && EqualityComparer<string>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<string>.Default.Equals(string_0, P_0.string_0) && EqualityComparer<double>.Default.Equals(@double, P_0.@double))
			{
				return EqualityComparer<nint>.Default.Equals(nint, P_0.nint);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Class994 method_2492()
	{
		return new Class994(this);
	}

	[CompilerGenerated]
	private Class994(Class994 P_0)
	{
		@string = P_0.@string;
		string_0 = P_0.string_0;
		@double = P_0.@double;
		nint = P_0.nint;
	}

	[CompilerGenerated]
	public void method_2493(out string P_0, out string P_1, out double P_2, out nint P_3)
	{
		P_0 = method_2483();
		P_1 = method_2485();
		P_2 = method_2487();
		P_3 = method_2489();
	}
}
