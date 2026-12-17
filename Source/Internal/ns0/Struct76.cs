using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ns4;
using ns5;

namespace ns0;

public readonly struct Struct76 : IEquatable<Struct76>
{
	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	public Struct76(int P_0, int P_1)
	{
		@int = P_0;
		int_0 = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_795()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_796(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_797()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_798(int P_0)
	{
		int_0 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(smethod_1197(new byte[7] { 161, 139, 133, 143, 137, 135, 158 }, 228));
		stringBuilder.Append(smethod_1197(new byte[3] { 205, 149, 207 }, 237));
		if (method_799(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool method_799(StringBuilder P_0)
	{
		Class1075.smethod_4826(949190308L);
		P_0.Append(smethod_1197(new byte[5] { 47, 3, 72, 84, 74 }, 102));
		P_0.Append(method_795().ToString());
		P_0.Append(smethod_1197(new byte[10] { 255, 244, 153, 179, 161, 189, 181, 250, 230, 252 }, 211));
		P_0.Append(method_797().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Struct76 P_0, Struct76 P_1)
	{
		Class1083.smethod_4845(1439416272L);
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Struct76 P_0, Struct76 P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		if (false)
		{
			_ = 1814972168;
		}
		Class1055.smethod_4778(421749317L);
		return EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		Class1062.smethod_4795(1676548236L);
		if (P_0 is Struct76)
		{
			return Equals((Struct76)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Struct76 P_0)
	{
		Class1077.smethod_4832(717607712L);
		if (EqualityComparer<int>.Default.Equals(@int, P_0.@int))
		{
			return EqualityComparer<int>.Default.Equals(int_0, P_0.int_0);
		}
		return false;
	}

	[CompilerGenerated]
	public void method_800(out int P_0, out int P_1)
	{
		Class1057.smethod_4785(480857071L);
		P_0 = method_795();
		P_1 = method_797();
	}

	private static string smethod_1197(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
