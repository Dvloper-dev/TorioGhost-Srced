using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ns4;
using ns5;

namespace ns0;

internal sealed class Class171 : IEquatable<Class171>
{
	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	[CompilerGenerated]
	private readonly int int_1;

	[CompilerGenerated]
	private readonly int int_2;

	[CompilerGenerated]
	private readonly int int_3;

	[CompilerGenerated]
	private readonly uint @uint;

	[CompilerGenerated]
	private Type property_10
	{
		[CompilerGenerated]
		get
		{
			return typeof(Class171);
		}
	}

	public Class171(int P_0, int P_1, int P_2, int P_3, int P_4, uint P_5)
	{
		Class1083.smethod_4844(2035739442L);
		@int = P_0;
		int_0 = P_1;
		int_1 = P_2;
		int_2 = P_3;
		int_3 = P_4;
		@uint = P_5;
		base._002Ector();
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_822()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_823(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_824()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_825(int P_0)
	{
		int_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_826()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_827(int P_0)
	{
		int_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_828()
	{
		return int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_829(int P_0)
	{
		int_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_830()
	{
		return int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_831(int P_0)
	{
		int_3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_832()
	{
		return @uint;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_833(uint P_0)
	{
		@uint = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(smethod_1199(new byte[10] { 123, 81, 52, 53, 14, 34, 61, 42, 51, 51 }, 62));
		stringBuilder.Append(smethod_1199(new byte[3] { 241, 169, 243 }, 209));
		if (method_834(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_834(StringBuilder P_0)
	{
		Class1082.smethod_4843(232865115L);
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(smethod_1199(new byte[13]
		{
			134, 184, 183, 181, 140, 190, 191, 169, 177, 173,
			192, 220, 194
		}, 214));
		P_0.Append(method_822().ToString());
		P_0.Append(smethod_1199(new byte[15]
		{
			247, 252, 147, 177, 187, 133, 178, 150, 145, 141,
			129, 131, 199, 213, 201
		}, 219));
		P_0.Append(method_824().ToString());
		P_0.Append(smethod_1199(new byte[15]
		{
			70, 75, 60, 2, 1, 3, 57, 31, 60, 28,
			16, 16, 86, 74, 88
		}, 106));
		P_0.Append(method_826().ToString());
		P_0.Append(smethod_1199(new byte[13]
		{
			183, 188, 201, 231, 239, 197, 232, 204, 197, 203,
			133, 155, 135
		}, 155));
		P_0.Append(method_828().ToString());
		P_0.Append(smethod_1199(new byte[12]
		{
			19, 96, 17, 35, 58, 40, 42, 39, 35, 104,
			116, 106
		}, 63));
		P_0.Append(method_830().ToString());
		P_0.Append(smethod_1199(new byte[15]
		{
			62, 51, 81, 123, 98, 126, 108, 96, 87, 122,
			111, 118, 62, 34, 0
		}, 18));
		P_0.Append(method_832().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Class171? P_0, Class171? P_1)
	{
		Class1081.smethod_4841(741696628L);
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Class171? P_0, Class171? P_1)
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
			_ = 1484927185;
		}
		return (((((EqualityComparer<Type>.Default.GetHashCode(property_10) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_1)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_2)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_3)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(@uint);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Class171);
	}

	[CompilerGenerated]
	public bool Equals(Class171? P_0)
	{
		Class1057.smethod_4783(6942869L);
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && property_10 == P_0.property_10 && EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0) && EqualityComparer<int>.Default.Equals(int_1, P_0.int_1) && EqualityComparer<int>.Default.Equals(int_2, P_0.int_2) && EqualityComparer<int>.Default.Equals(int_3, P_0.int_3))
			{
				return EqualityComparer<uint>.Default.Equals(@uint, P_0.@uint);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Class171 method_835()
	{
		return new Class171(this);
	}

	[CompilerGenerated]
	private Class171(Class171 P_0)
	{
		@int = P_0.@int;
		int_0 = P_0.int_0;
		int_1 = P_0.int_1;
		int_2 = P_0.int_2;
		int_3 = P_0.int_3;
		@uint = P_0.@uint;
	}

	[CompilerGenerated]
	public void method_836(out int P_0, out int P_1, out int P_2, out int P_3, out int P_4, out uint P_5)
	{
		if (false)
		{
			_ = 2020475178;
		}
		Class1068.smethod_4809(1390856318L);
		P_0 = method_822();
		P_1 = method_824();
		P_2 = method_826();
		P_3 = method_828();
		P_4 = method_830();
		P_5 = method_832();
	}

	private static string smethod_1199(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
