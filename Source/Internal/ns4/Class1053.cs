using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns4;

internal sealed class Class1053(bool, string) : IEquatable<Class1053>
{
	[CompilerGenerated]
	private readonly bool @bool;

	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private Type property_451
	{
		[CompilerGenerated]
		get
		{
			return typeof(Class1053);
		}
	}

	public Class1053(bool P_0, string P_1)
	{
		@bool = P_0;
		@string = P_1;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2651()
	{
		return P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2652(bool P_0)
	{
		P_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2653()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2654(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	public string[] method_2655()
	{
		return method_2653().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_3327());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (method_2656(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_2656(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(StringDecryptor.Decode_3325());
		P_0.Append(method_2651().ToString());
		P_0.Append(StringDecryptor.Decode_3328());
		P_0.Append((object?)method_2653());
		P_0.Append(StringDecryptor.Decode_3329());
		P_0.Append(method_2655());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Class1053? P_0, Class1053? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Class1053? P_0, Class1053? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(property_451) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Class1053);
	}

	[CompilerGenerated]
	public bool Equals(Class1053? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && property_451 == P_0.property_451 && EqualityComparer<bool>.Default.Equals(P_0, P_0.P_0))
			{
				return EqualityComparer<string>.Default.Equals(@string, P_0.@string);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Class1053 method_2657()
	{
		return new Class1053(this);
	}

	[CompilerGenerated]
	private Class1053(Class1053 P_0)
	{
		@bool = P_0.@bool;
		@string = P_0.@string;
	}

	[CompilerGenerated]
	public void method_2658(out bool P_0, out string P_1)
	{
		P_0 = method_2651();
		P_1 = method_2653();
	}
}
