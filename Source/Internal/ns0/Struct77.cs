using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ns4;

namespace ns0;

public readonly struct Struct77 : IEquatable<Struct77>
{
	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly Struct76[] array;

	[CompilerGenerated]
	private readonly int int_1;

	[CompilerGenerated]
	private readonly string string_0;

	[CompilerGenerated]
	private readonly int int_2;

	[CompilerGenerated]
	private readonly nint nint;

	public Struct77(int P_0, int P_1, string P_2, Struct76[] P_3, int P_4 = 0, string P_5 = "", int P_6 = 0, nint P_7 = 0)
	{
		if (false)
		{
			_ = 1186427886;
		}
		@int = P_0;
		int_0 = P_1;
		@string = P_2;
		array = P_3;
		int_1 = P_4;
		string_0 = P_5;
		int_2 = P_6;
		nint = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_801()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_802(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_803()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_804(int P_0)
	{
		int_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_805()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_806(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Struct76[] method_807()
	{
		return array;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_808(Struct76[] P_0)
	{
		array = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_809()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_810(int P_0)
	{
		int_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_811()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_812(string P_0)
	{
		string_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_813()
	{
		return int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_814(int P_0)
	{
		int_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint method_815()
	{
		return nint;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_816(nint P_0)
	{
		nint = P_0;
	}

	[SpecialName]
	public bool method_817()
	{
		if (method_803() != 0)
		{
			return method_805() == smethod_1198(new byte[5] { 166, 137, 149, 146, 158 }, 227);
		}
		return true;
	}

	[SpecialName]
	public bool method_818()
	{
		if (method_807() == null || method_807().Length == 0)
		{
			return Class103.smethod_608((method_811().Length > 0) ? method_811() : method_805());
		}
		return true;
	}

	public bool method_819(int P_0)
	{
		Class1055.smethod_4779(1614247441L);
		if (method_807() == null)
		{
			return false;
		}
		Struct76[] array = method_807();
		foreach (Struct76 @struct in array)
		{
			if (@struct.method_795() == P_0)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		if (false)
		{
			_ = 1994178485;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(smethod_1198(new byte[13]
		{
			6, 62, 39, 55, 61, 32, 58, 36, 46, 11,
			53, 53, 47
		}, 79));
		stringBuilder.Append(smethod_1198(new byte[3] { 233, 177, 235 }, 201));
		if (method_820(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_820(StringBuilder P_0)
	{
		if (false)
		{
			_ = 1523581574;
		}
		P_0.Append(smethod_1198(new byte[8] { 90, 122, 113, 115, 111, 56, 36, 58 }, 19));
		P_0.Append(method_801().ToString());
		P_0.Append(smethod_1198(new byte[10] { 152, 149, 245, 216, 205, 215, 206, 155, 129, 157 }, 180));
		P_0.Append(method_803().ToString());
		P_0.Append(smethod_1198(new byte[9] { 46, 35, 74, 100, 107, 98, 40, 52, 42 }, 2));
		P_0.Append((object?)method_805());
		P_0.Append(smethod_1198(new byte[13]
		{
			194, 207, 181, 159, 145, 155, 149, 155, 130, 132,
			216, 196, 218
		}, 238));
		P_0.Append(method_807());
		P_0.Append(smethod_1198(new byte[8] { 84, 89, 59, 14, 4, 93, 67, 95 }, 120));
		P_0.Append(method_809().ToString());
		P_0.Append(smethod_1198(new byte[7] { 191, 180, 220, 242, 183, 165, 185 }, 147));
		P_0.Append((object?)method_811());
		P_0.Append(smethod_1198(new byte[11]
		{
			28, 17, 118, 82, 89, 84, 81, 82, 24, 4,
			26
		}, 48));
		P_0.Append(method_813().ToString());
		P_0.Append(smethod_1198(new byte[10] { 201, 198, 165, 132, 134, 137, 128, 204, 208, 206 }, 229));
		P_0.Append(((object)method_815()/*cast due to .constrained prefix*/).ToString());
		P_0.Append(smethod_1198(new byte[12]
		{
			116, 121, 19, 40, 25, 48, 46, 43, 25, 65,
			95, 67
		}, 88));
		P_0.Append(method_817().ToString());
		P_0.Append(smethod_1198(new byte[10] { 196, 201, 173, 135, 133, 131, 154, 207, 205, 209 }, 232));
		P_0.Append(method_818().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct77 P_0, Struct77 P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct77 P_0, Struct77 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		Class1060.smethod_4791(1448872236L);
		return ((((((EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string)) * -1521134295 + EqualityComparer<Struct76[]>.Default.GetHashCode(array)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_1)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(string_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_2)) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(nint);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (false)
		{
			_ = 1586135331;
		}
		Class1068.smethod_4809(2121496232L);
		if (P_0 is Struct77)
		{
			return Equals((Struct77)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct77 P_0)
	{
		if (EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0) && EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<Struct76[]>.Default.Equals(array, P_0.array) && EqualityComparer<int>.Default.Equals(int_1, P_0.int_1) && EqualityComparer<string>.Default.Equals(string_0, P_0.string_0) && EqualityComparer<int>.Default.Equals(int_2, P_0.int_2))
		{
			return EqualityComparer<nint>.Default.Equals(nint, P_0.nint);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_821(out int P_0, out int P_1, out string P_2, out Struct76[] P_3, out int P_4, out string P_5, out int P_6, out nint P_7)
	{
		P_0 = method_801();
		P_1 = method_803();
		P_2 = method_805();
		P_3 = method_807();
		P_4 = method_809();
		P_5 = method_811();
		P_6 = method_813();
		P_7 = method_815();
	}

	private static string smethod_1198(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
