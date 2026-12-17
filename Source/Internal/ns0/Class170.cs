using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ns4;
using ns5;

namespace ns0;

public sealed class Class170 : IEquatable<Class170>
{
	[CompilerGenerated]
	private readonly bool @bool;

	[CompilerGenerated]
	private readonly bool bool_0;

	[CompilerGenerated]
	private readonly bool bool_1;

	[CompilerGenerated]
	private readonly bool bool_2;

	[CompilerGenerated]
	private Type property_9
	{
		[CompilerGenerated]
		get
		{
			return typeof(Class170);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_781()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_782(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_783()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_784(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_785()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_786(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_787()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_788(bool P_0)
	{
		bool_2 = P_0;
	}

	[SpecialName]
	public bool method_789()
	{
		Class1075.smethod_4826(2113982096L);
		if (method_785())
		{
			return method_787();
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(smethod_1196(new byte[13]
		{
			140, 167, 162, 152, 190, 189, 184, 134, 176, 165,
			162, 180, 173
		}, 205));
		stringBuilder.Append(smethod_1196(new byte[3] { 41, 113, 43 }, 9));
		if (method_790(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_790(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(smethod_1196(new byte[21]
		{
			111, 44, 32, 59, 38, 54, 0, 40, 51, 33,
			61, 51, 3, 35, 34, 37, 0, 59, 113, 111,
			115
		}, 63));
		P_0.Append(method_781().ToString());
		P_0.Append(smethod_1196(new byte[22]
		{
			245, 250, 148, 168, 181, 187, 173, 165, 143, 150,
			138, 144, 156, 174, 136, 135, 130, 165, 128, 204,
			208, 206
		}, 217));
		P_0.Append(method_783().ToString());
		P_0.Append(smethod_1196(new byte[22]
		{
			4, 9, 102, 68, 79, 76, 66, 127, 92, 80,
			75, 86, 70, 125, 89, 88, 83, 118, 81, 27,
			1, 29
		}, 40));
		P_0.Append(method_785().ToString());
		P_0.Append(smethod_1196(new byte[19]
		{
			123, 120, 0, 59, 44, 12, 52, 42, 60, 8,
			41, 13, 12, 15, 42, 13, 71, 85, 73
		}, 87));
		P_0.Append(method_787().ToString());
		P_0.Append(smethod_1196(new byte[14]
		{
			97, 110, 12, 63, 35, 55, 1, 49, 52, 50,
			46, 120, 100, 122
		}, 77));
		P_0.Append(method_789().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Class170? P_0, Class170? P_1)
	{
		Class1080.smethod_4839(320427617L);
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Class170? P_0, Class170? P_1)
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
		if (false)
		{
			_ = 1020029333;
		}
		return (((EqualityComparer<Type>.Default.GetHashCode(property_9) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_0)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_1)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_2);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Class170);
	}

	[CompilerGenerated]
	public bool Equals(Class170? P_0)
	{
		Class1077.smethod_4831(804457037L);
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && property_9 == P_0.property_9 && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool) && EqualityComparer<bool>.Default.Equals(bool_0, P_0.bool_0) && EqualityComparer<bool>.Default.Equals(bool_1, P_0.bool_1))
			{
				return EqualityComparer<bool>.Default.Equals(bool_2, P_0.bool_2);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Class170 method_791()
	{
		return new Class170(this);
	}

	[CompilerGenerated]
	private Class170(Class170 P_0)
	{
		@bool = P_0.@bool;
		bool_0 = P_0.bool_0;
		bool_1 = P_0.bool_1;
		bool_2 = P_0.bool_2;
	}

	public Class170()
	{
	}

	private static string smethod_1196(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
