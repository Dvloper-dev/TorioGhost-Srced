using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

internal static class Class83
{
	public struct Struct24 : IEquatable<Struct24>
	{
		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal string CardId;

		[CompilerGenerated]
		internal bool @bool;

		[CompilerGenerated]
		internal nint nint;

		[CompilerGenerated]
		internal int @int;

		public Struct24(string P_0, string P_1, bool P_2 = false, nint P_3 = 0, int P_4 = 0)
		{
			@string = P_0;
			CardId = P_1;
			@bool = P_2;
			nint = P_3;
			@int = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_210()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_211(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_212()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_213(string P_0)
		{
			CardId = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_214()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_215(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public nint method_216()
		{
			return nint;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_217(nint P_0)
		{
			nint = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_218()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_219(int P_0)
		{
			@int = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3420());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_220(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_220(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_2141());
			P_0.Append((object?)method_210());
			P_0.Append(StringDecryptor.Decode_3421());
			P_0.Append((object?)method_212());
			P_0.Append(StringDecryptor.Decode_3422());
			P_0.Append(method_214().ToString());
			P_0.Append(StringDecryptor.Decode_3423());
			P_0.Append(((object)method_216()/*cast due to .constrained prefix*/).ToString());
			P_0.Append(StringDecryptor.Decode_3424());
			P_0.Append(method_218().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct24 P_0, Struct24 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct24 P_0, Struct24 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CardId)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(nint)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct24)
			{
				return Equals((Struct24)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct24 P_0)
		{
			if (EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<string>.Default.Equals(CardId, P_0.CardId) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool) && EqualityComparer<nint>.Default.Equals(nint, P_0.nint))
			{
				return EqualityComparer<int>.Default.Equals(@int, P_0.@int);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_221(out string P_0, out string P_1, out bool P_2, out nint P_3, out int P_4)
		{
			P_0 = method_210();
			P_1 = method_212();
			P_2 = method_214();
			P_3 = method_216();
			P_4 = method_218();
		}
	}

	public sealed class Class84
	{
		public Struct24? nullable_1;

		public Struct24?[] array = new Struct24?[4];

		public long @long;
	}

	internal const int @int = 48;

	internal const long @long = 600000L;

	internal const int int_0 = 2;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<long, Class84> dictionary_2 = new Dictionary<long, Class84>();

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static nint nint;

	internal static int int_1;

	internal static int int_2;

	internal static int int_3;

	internal const int int_4 = 119;

	internal static readonly int[] array = new int[2] { 160, 163 };

	internal const int int_5 = 32767;

	internal static readonly Dictionary<nint, (long Ms, Struct24? Hand)> dictionary_2_0 = new Dictionary<nint, (long, Struct24?)>();

	internal const string @string = "ActorEquipmentComponent";

	internal const int int_6 = 16;

	internal const int int_7 = 416;

	internal const int int_8 = 152;

	internal const int int_9 = 24;

	internal const int int_10 = 32;

	internal const long long_0 = 250L;

	internal static readonly Dictionary<nint, (long Ms, (Struct24? Hand, Struct24?[]? Armor)? Worn)> dictionary_2_1 = new Dictionary<nint, (long, (Struct24?, Struct24?[])?)>();

	internal const long long_1 = 1000L;

	internal const long long_2 = 10000L;

	internal static int int_11;

	internal static long long_3;

	internal static long long_4 = -10000L;

	public static void smethod_72()
	{
		Class81.smethod_70();
		nint num = ClientCore.smethod_714();
		if (num == IntPtr.Zero)
		{
			return;
		}
		if (num != nint)
		{
			nint = default!;
			int_1 = 0;
			lock (@object)
			{
				dictionary_2.Clear();
			}
		}
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		for (int i = 0; i < 256; i++)
		{
			nint num2 = num + (int_1 & 0xFF) * 1520;
			byte[] array = ClientCore.smethod_160(num2, 8);
			if (array == null || BitConverter.ToInt32(array, 0) != 1)
			{
				break;
			}
			byte[] array2 = ClientCore.smethod_160(num2, 1520);
			ClientCore.smethod_164(num2, new byte[4]);
			int_1++;
			if (array2 != null)
			{
				int num3 = BitConverter.ToInt32(array2, 4);
				if (Class81.smethod_67(num3))
				{
					Class81.smethod_68(num3, array2);
				}
				else
				{
					smethod_73(num3, array2, elapsedMilliseconds);
				}
			}
		}
		if (elapsedMilliseconds % 60000 >= 50)
		{
			return;
		}
		lock (@object)
		{
			List<long> list = new List<long>();
			foreach (KeyValuePair<long, Class84> item in dictionary_2)
			{
				if (elapsedMilliseconds - item.Value.@long > 600000)
				{
					list.Add(item.Key);
				}
			}
			foreach (long item2 in list)
			{
				dictionary_2.Remove(item2);
			}
		}
	}

	internal static void smethod_73(int P_0, byte[] P_1, long P_2)
	{
		long key = BitConverter.ToInt64(P_1, 64);
		int num = Math.Min(BitConverter.ToInt32(P_1, 8), 6);
		Struct24?[] array = new Struct24?[num];
		int[] array2 = new int[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = 1040 + i * 80;
			array2[i] = (int)BitConverter.ToInt64(P_1, num2);
			if (BitConverter.ToInt64(P_1, num2 + 8) != 0L)
			{
				array[i] = smethod_76(P_1, num2 + 16);
			}
		}
		ref int reference = ref P_0 == 31 ? ref int_2 : ref int_3;
		if (reference < 2)
		{
			reference++;
			List<string> list = new List<string>();
			for (int j = 0; j < num; j++)
			{
				int num3 = 1040 + j * 80;
				bool flag = BitConverter.ToInt64(P_1, num3 + 8) == 0;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_446());
				defaultInterpolatedStringHandler.AppendFormatted(array2[j], StringDecryptor.Decode_447());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear() + (array[j]?.method_212() ?? (flag ? StringDecryptor.Decode_449() : (StringDecryptor.Decode_448() + BitConverter.ToString(P_1, num3 + 16, 64)))));
			}
		}
		lock (@object)
		{
			if (!dictionary_2.TryGetValue(key, out Class84 value))
			{
				value = (dictionary_2[key] = new Class84());
			}
			value.@long = P_2;
			if (P_0 == 31)
			{
				if (!smethod_74(P_1))
				{
					value.nullable_1 = ((num > 0) ? array[0] : ((Struct24?)null));
				}
				return;
			}
			Struct24?[] array3 = new Struct24?[4];
			for (int k = 0; k < num && k < 4; k++)
			{
				Struct24? @struct = array[k];
				if (@struct.HasValue)
				{
					Struct24 valueOrDefault = @struct.GetValueOrDefault();
					int num4 = smethod_77(valueOrDefault.method_212());
					array3[(num4 >= 0) ? num4 : k] = valueOrDefault;
				}
			}
			value.array = array3;
		}
	}

	internal static bool smethod_74(byte[] P_0)
	{
		int[] array = Class83.array;
		foreach (int num in array)
		{
			int num2 = 16 + num;
			if (num2 < P_0.Length && P_0[num2] == 119)
			{
				return true;
			}
		}
		return false;
	}

	public static Struct24? smethod_75(byte[] P_0, int P_1)
	{
		if (P_1 + 64 > P_0.Length)
		{
			return null;
		}
		return smethod_76(P_0, P_1);
	}

	internal static Struct24? smethod_76(byte[] P_0, int P_1)
	{
		for (int i = 0; i < 64; i += 8)
		{
			nint num = (nint)BitConverter.ToInt64(P_0, P_1 + i);
			if (((ulong)num & 7uL) == 0L && num >= 1099511627776L && num <= 140737488355327L)
			{
				int num2 = ((P_1 + i + 10 <= P_0.Length) ? BitConverter.ToUInt16(P_0, P_1 + i + 8) : 0);
				if (num2 > 32767)
				{
					num2 = 0;
				}
				if (ClientCore.smethod_614(num, out string text, out string text2))
				{
					return new Struct24(text, text2, false, 0, num2);
				}
				if (ClientCore.smethod_614(ClientCore.smethod_163(num), out text, out text2))
				{
					return new Struct24(text, text2, false, 0, num2);
				}
			}
		}
		return null;
	}

	internal static int smethod_77(string P_0)
	{
		if (P_0.EndsWith(StringDecryptor.Decode_450()) || P_0.Contains(StringDecryptor.Decode_451()) || P_0.EndsWith(StringDecryptor.Decode_452()) || P_0 == StringDecryptor.Decode_453())
		{
			return 0;
		}
		if (P_0.EndsWith(StringDecryptor.Decode_454()) || P_0 == StringDecryptor.Decode_455())
		{
			return 1;
		}
		if (P_0.EndsWith(StringDecryptor.Decode_456()))
		{
			return 2;
		}
		if (P_0.EndsWith(StringDecryptor.Decode_457()))
		{
			return 3;
		}
		return -1;
	}

	public static Class84? smethod_78(nint P_0, Vector3 P_1)
	{
		Class84 value = null;
		if (Class95.smethod_128(P_0, P_1, out var key))
		{
			lock (@object)
			{
				dictionary_2.TryGetValue(key, out value);
			}
		}
		(Struct24?, Struct24?[])? tuple = smethod_80(P_0);
		Struct24? nullable_ = tuple?.Item1 ?? smethod_79(P_0) ?? value?.nullable_1;
		Struct24?[] array = tuple?.Item2 ?? value?.array;
		if (!nullable_.HasValue && array == null)
		{
			return value;
		}
		return new Class84
		{
			nullable_1 = nullable_,
			array = (array ?? new Struct24?[4]),
			@long = (value?.@long ?? stopwatch.ElapsedMilliseconds)
		};
	}

	internal static Struct24? smethod_79(nint P_0)
	{
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		lock (dictionary_2_0)
		{
			if (dictionary_2_0.TryGetValue(P_0, out (long, Struct24?) value) && elapsedMilliseconds - value.Item1 < 250)
			{
				return value.Item2;
			}
			if (dictionary_2_0.Count > 512)
			{
				dictionary_2_0.Clear();
			}
		}
		(string, string, int, nint)? tuple = ClientCore.smethod_612(P_0);
		Struct24? obj;
		if (tuple.HasValue)
		{
			(string, string, int, nint) valueOrDefault = tuple.GetValueOrDefault();
			obj = new Struct24(valueOrDefault.Item1, valueOrDefault.Item2, false, valueOrDefault.Item4, (valueOrDefault.Item3 <= 32767) ? valueOrDefault.Item3 : 0);
		}
		else
		{
			obj = null;
		}
		Struct24? @struct = obj;
		lock (dictionary_2_0)
		{
			dictionary_2_0[P_0] = (elapsedMilliseconds, @struct);
			return @struct;
		}
	}

	internal static (Struct24? Hand, Struct24?[]? Armor)? smethod_80(nint P_0)
	{
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		lock (dictionary_2_1)
		{
			if (dictionary_2_1.TryGetValue(P_0, out (long, (Struct24?, Struct24?[])?) value) && elapsedMilliseconds - value.Item1 < ((!value.Item2.HasValue) ? 1000 : 250))
			{
				return value.Item2;
			}
			if (dictionary_2_1.Count > 512)
			{
				dictionary_2_1.Clear();
			}
		}
		(Struct24?, Struct24?[])? tuple = null;
		if (elapsedMilliseconds < long_3)
		{
			return null;
		}
		nint num = Class99.smethod_133(P_0, StringDecryptor.Decode_458(), 16, false);
		if (num != IntPtr.Zero)
		{
			int_11 = 0;
			long_4 = elapsedMilliseconds;
		}
		else if (++int_11 >= 8 && elapsedMilliseconds - long_4 > 10000)
		{
			int_11 = 0;
			long_3 = elapsedMilliseconds + 10000;
		}
		if (num != IntPtr.Zero)
		{
			Struct24?[] array = smethod_81(ClientCore.smethod_163(num + 8), 4, 6);
			Struct24?[] array2 = smethod_81(ClientCore.smethod_163(num), 2, 2);
			Struct24?[] array3 = null;
			if (array != null)
			{
				array3 = new Struct24?[4];
				Array.Copy(array, array3, Math.Min(4, array.Length));
			}
			if (array != null || array2 != null)
			{
				tuple = ((array2 != null) ? array2[0] : ((Struct24?)null), array3);
			}
		}
		lock (dictionary_2_1)
		{
			dictionary_2_1[P_0] = (elapsedMilliseconds, tuple);
			return tuple;
		}
	}

	internal static Struct24?[]? smethod_81(nint P_0, int P_1, int P_2)
	{
		if ((long)P_0 < 65536L || P_0 > 140737488355327L)
		{
			return null;
		}
		byte[] array = ClientCore.smethod_160(P_0 + 416, 16);
		if (array == null)
		{
			return null;
		}
		long num = BitConverter.ToInt64(array, 0);
		long num2 = BitConverter.ToInt64(array, 8) - num;
		if (num < 65536 || num2 <= 0 || num2 % 152 != 0L)
		{
			return null;
		}
		int num3 = (int)(num2 / 152);
		if (num3 < P_1 || num3 > P_2)
		{
			return null;
		}
		Struct24?[] array2 = new Struct24?[num3];
		for (int i = 0; i < num3; i++)
		{
			nint num4 = (nint)(num + i * 152);
			nint num5 = ClientCore.smethod_163(num4 + 8);
			if (num5 != IntPtr.Zero && ClientCore.smethod_614(ClientCore.smethod_163(num5), out string text, out string text2))
			{
				int num6 = i;
				string text3 = default!;
				string text4 = text2;
				bool num7 = ClientCore.smethod_609(ClientCore.smethod_163(num4 + 16), text);
				nint num8 = ClientCore.smethod_163(num4 + 24);
				byte[] array3 = ClientCore.smethod_160(num4 + 32, 2);
				array2[num6] = new Struct24(text3, text4, num7, num8, (array3 != null) ? BitConverter.ToUInt16(array3, 0) : 0);
			}
		}
		return array2;
	}
}
