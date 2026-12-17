using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

internal static class Class81
{
	public readonly struct Struct23 : IEquatable<Struct23>
	{
		[CompilerGenerated]
		private readonly int @int;

		[CompilerGenerated]
		private readonly Class83.Struct24? nullable_1;

		[CompilerGenerated]
		private readonly int int_0;

		public Struct23(int P_0, Class83.Struct24? P_1, int P_2)
		{
			@int = P_0;
			nullable_1 = P_1;
			int_0 = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_202()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_203(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Class83.Struct24? method_204()
		{
			return nullable_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_205(Class83.Struct24? P_0)
		{
			nullable_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_206()
		{
			return int_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_207(int P_0)
		{
			int_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3416());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_208(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_208(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3417());
			P_0.Append(method_202().ToString());
			P_0.Append(StringDecryptor.Decode_3418());
			P_0.Append(method_204().ToString());
			P_0.Append(StringDecryptor.Decode_3419());
			P_0.Append(method_206().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct23 P_0, Struct23 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct23 P_0, Struct23 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<Class83.Struct24?>.Default.GetHashCode(nullable_1)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct23)
			{
				return Equals((Struct23)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct23 P_0)
		{
			if (EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<Class83.Struct24?>.Default.Equals(nullable_1, P_0.nullable_1))
			{
				return EqualityComparer<int>.Default.Equals(int_0, P_0.int_0);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_209(out int P_0, out Class83.Struct24? P_1, out int P_2)
		{
			P_0 = method_202();
			P_1 = method_204();
			P_2 = method_206();
		}
	}

	public sealed class Class82
	{
		public int @int;

		public long @long;

		public Struct23[] array = Array.Empty<Struct23>();
	}

	private static readonly object @object = new object();

	private static int @int = -1;

	private static int int_0 = -1;

	private static long @long;

	private const int int_1 = 64;

	private static readonly Dictionary<int, Class82> dictionary_2 = new Dictionary<int, Class82>();

	private static nint nint;

	private static int int_2;

	public static (int Window, int Type, long Ms) sproperty_1
	{
		get
		{
			lock (@object)
			{
				return (Window: @int, Type: int_0, Ms: @long);
			}
		}
	}

	public static bool smethod_67(int P_0)
	{
		return P_0 == 46;
	}

	public static void smethod_68(int P_0, byte[] P_1)
	{
		if (P_0 != 46 || Math.Min(1024, BitConverter.ToInt32(P_1, 12) + 8) < 64)
		{
			return;
		}
		int num = 16;
		lock (@object)
		{
			@int = P_1[num + 48];
			int_0 = P_1[num + 49];
			@long = Environment.TickCount64;
		}
	}

	public static Class82? smethod_69(int P_0)
	{
		lock (@object)
		{
			Class82 value;
			return dictionary_2.TryGetValue(P_0, out value) ? value : null;
		}
	}

	public static void smethod_70()
	{
		nint num = Class103.smethod_712();
		if (num == IntPtr.Zero)
		{
			return;
		}
		if (num != nint)
		{
			nint = num;
			int_2 = 0;
			lock (@object)
			{
				dictionary_2.Clear();
			}
		}
		for (int i = 0; i < 16; i++)
		{
			nint num2 = num + (int_2 & 0xF) * 10256;
			byte[] array = Class103.smethod_160(num2, 16);
			if (array != null && BitConverter.ToInt32(array, 0) == 1)
			{
				byte[] array2 = Class103.smethod_160(num2, 10256);
				Class103.smethod_164(num2, new byte[4]);
				int_2++;
				if (array2 != null)
				{
					smethod_71(array2);
				}
				continue;
			}
			break;
		}
	}

	private static void smethod_71(byte[] P_0)
	{
		int num = P_0[4];
		int num2 = BitConverter.ToInt32(P_0, 8);
		if (num2 < 0 || num2 % 96 != 0)
		{
			return;
		}
		int num3 = num2 / 96;
		Struct23[] array = new Struct23[num3];
		for (int i = 0; i < num3; i++)
		{
			int num4 = 16 + i * 96;
			Class83.Struct24? @struct = ((BitConverter.ToInt64(P_0, num4 + 8) == 0) ? ((Class83.Struct24?)null) : Class83.smethod_75(P_0, 6160 + i * 64));
			array[i] = new Struct23(i, @struct, @struct.HasValue ? BitConverter.ToUInt16(P_0, num4 + 16) : 0);
		}
		Class82 value = new Class82
		{
			@int = num,
			@long = Environment.TickCount64,
			array = array
		};
		lock (@object)
		{
			dictionary_2[num] = value;
		}
	}
}
