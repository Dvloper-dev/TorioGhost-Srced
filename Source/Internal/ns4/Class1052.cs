using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns4;

internal sealed class Class1052(bool, bool[]) : IEquatable<Class1052>
{
	[CompilerGenerated]
	private readonly bool @bool;

	[CompilerGenerated]
	private readonly bool[] array;

	[CompilerGenerated]
	private Type property_450
	{
		[CompilerGenerated]
		get
		{
			return typeof(Class1052);
		}
	}

	public Class1052(bool P_0, bool[] P_1)
	{
		@bool = P_0;
		array = P_1;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2643()
	{
		return P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2644(bool P_0)
	{
		P_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool[] method_2645()
	{
		return array;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2646(bool[] P_0)
	{
		array = P_0;
	}

	public bool method_2647(int P_0)
	{
		if (method_2643())
		{
			if (P_0 >= 0 && P_0 < method_2645().Length)
			{
				return method_2645()[P_0];
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_3324());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_2648(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_2648(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(StringDecryptor.Decode_3325());
		P_0.Append(method_2643().ToString());
		P_0.Append(StringDecryptor.Decode_3326());
		P_0.Append(method_2645());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Class1052? P_0, Class1052? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Class1052? P_0, Class1052? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(property_450) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<bool[]>.Default.GetHashCode(array);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Class1052);
	}

	[CompilerGenerated]
	public bool Equals(Class1052? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && property_450 == P_0.property_450 && EqualityComparer<bool>.Default.Equals(P_0, P_0.P_0))
			{
				return EqualityComparer<bool[]>.Default.Equals(array, P_0.array);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Class1052 method_2649()
	{
		return new Class1052(this);
	}

	[CompilerGenerated]
	private Class1052(Class1052 P_0)
	{
		@bool = P_0.@bool;
		array = P_0.array;
	}

	[CompilerGenerated]
	public void method_2650(out bool P_0, out bool[] P_1)
	{
		P_0 = method_2643();
		P_1 = method_2645();
	}
}
