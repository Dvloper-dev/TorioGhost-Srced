using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns1;

internal sealed class Class510
{
	private sealed class Class511
	{
		public Struct209 struct209;

		public long @long;

		public bool @bool;

		public bool bool_0;

		public int @int;

		public Enum17 enum17;
	}

	private const long @long = 30000L;

	private const long long_0 = 2500L;

	private const float @float = 15f;

	private const int @int = 2;

	private const int int_0 = 3;

	private const int int_1 = 2;

	private const long long_1 = 2000L;

	private const int int_2 = 2;

	private readonly Dictionary<nint, Class511> dictionary_2 = new Dictionary<nint, Class511>();

	private readonly HashSet<Enum17> hashSet_1 = new HashSet<Enum17>();

	private readonly HashSet<Enum17> hashSet_1_0 = new HashSet<Enum17>();

	private readonly HashSet<string> hashSet_1_1 = new HashSet<string>();

	private Struct209 struct209;

	private long long_2;

	private Enum17 enum17;

	private bool? nullable_1;

	private bool? nullable_1_0;

	private long long_3 = -4611686018427387904L;

	private bool @bool = true;

	private long long_4 = -4611686018427387904L;

	private readonly Dictionary<nint, Enum17> dictionary_2_0 = new Dictionary<nint, Enum17>();

	private readonly HashSet<nint> hashSet_1_2 = new HashSet<nint>();

	[SpecialName]
	public Enum17 method_1357()
	{
		return struct209.method_1354()?.method_1336() ?? enum17;
	}

	[SpecialName]
	public bool method_1358()
	{
		return hashSet_1.Count >= 2;
	}

	public void method_1359()
	{
		dictionary_2.Clear();
		hashSet_1.Clear();
		hashSet_1_0.Clear();
		hashSet_1_1.Clear();
		struct209 = default(Struct209);
		nullable_1 = null;
		nullable_1_0 = null;
		method_1360();
	}

	private void method_1360()
	{
		enum17 = Enum17.enum17;
		dictionary_2_0.Clear();
		long_4 = -4611686018427387904L;
		hashSet_1_2.Clear();
	}

	public void method_1361(Struct209 P_0, IReadOnlyDictionary<nint, Struct209> P_1, long P_2)
	{
		bool? flag = nullable_1_0;
		if (flag.HasValue)
		{
			bool valueOrDefault = flag == true;
			if (valueOrDefault != P_0.method_1352())
			{
				method_1359();
				long_3 = P_2;
			}
		}
		nullable_1_0 = P_0.method_1352();
		@bool = P_2 - long_3 > 2000;
		P_0 = smethod_2310(P_0);
		method_1366(P_0);
		foreach (Struct209 value2 in P_1.Values)
		{
			method_1366(value2);
		}
		Struct209 @struct;
		if (hashSet_1_1.Count > 1)
		{
			@struct = P_0;
			@struct.method_1343(null);
			P_0 = @struct;
			@struct = struct209;
			@struct.method_1343(null);
			struct209 = @struct;
			foreach (Class511 value3 in dictionary_2.Values)
			{
				@struct = value3.struct209;
				@struct.method_1343(null);
				value3.struct209 = @struct;
			}
		}
		Enum17 @enum = struct209.method_1354()?.method_1336() ?? Enum17.enum17;
		struct209 = smethod_2311(struct209, P_0, ref long_2, P_2);
		if (@enum != Enum17.enum17)
		{
			Struct208? struct2 = struct209.method_1354();
			if (struct2.HasValue && struct2.GetValueOrDefault().method_1336() != @enum)
			{
				dictionary_2.Clear();
				hashSet_1.Clear();
				hashSet_1_0.Clear();
				method_1360();
			}
		}
		method_1365(P_0);
		foreach (nint item in new List<nint>(dictionary_2.Keys))
		{
			if (!P_1.ContainsKey(item))
			{
				dictionary_2.Remove(item);
			}
		}
		foreach (KeyValuePair<nint, Struct209> item2 in P_1)
		{
			item2.Deconstruct(out var key, out @struct);
			nint num = key;
			Struct209 struct3 = @struct;
			Struct209 obj;
			if (hashSet_1_1.Count <= 1)
			{
				obj = struct3;
			}
			else
			{
				@struct = struct3;
				@struct.method_1343(null);
				obj = @struct;
			}
			Struct209 struct4 = smethod_2310(obj);
			if (!dictionary_2.TryGetValue(num, out Class511 value))
			{
				value = (dictionary_2[num] = new Class511());
			}
			value.struct209 = smethod_2311(value.struct209, struct4, ref value.@long, P_2);
			method_1365(struct4);
			Enum17? enum2 = (struct4.method_1344() ?? struct4.method_1354())?.method_1336();
			if (enum2.HasValue)
			{
				Enum17 valueOrDefault2 = enum2.GetValueOrDefault();
				if (value.enum17 != Enum17.enum17 && value.enum17 != valueOrDefault2)
				{
					hashSet_1_2.Add(num);
				}
				value.enum17 = valueOrDefault2;
			}
		}
		if (hashSet_1_2.Count >= 2)
		{
			bool num2 = P_2 - long_4 <= 2500;
			long num3 = long_4;
			method_1360();
			if (num2)
			{
				long_4 = num3;
			}
		}
		method_1362(P_0, P_1, P_2);
		foreach (Class511 value4 in dictionary_2.Values)
		{
			bool flag2 = method_1358() && (struct209.method_1354().HasValue ? smethod_2312(struct209, value4.struct209, hashSet_1_0.Count >= 2) : (enum17 != Enum17.enum17 && value4.struct209.method_1354()?.method_1336() == enum17));
			if (flag2 != value4.bool_0)
			{
				value4.bool_0 = flag2;
				value4.@int = 0;
			}
			if (value4.@int < 2 && ++value4.@int == 2)
			{
				value4.@bool = flag2;
			}
		}
	}

	private void method_1362(Struct209 P_0, IReadOnlyDictionary<nint, Struct209> P_1, long P_2)
	{
		if (P_0.method_1350() && nullable_1 == false)
		{
			long_4 = P_2;
			dictionary_2_0.Clear();
		}
		nullable_1 = P_0.method_1350();
		if (P_2 - long_4 <= 2500)
		{
			foreach (var (key, struct2) in P_1)
			{
				if (struct2.method_1348() <= 15f)
				{
					dictionary_2_0.TryAdd(key, Enum17.enum17);
				}
			}
		}
		Struct208? struct3 = struct209.method_1354();
		if (struct3.HasValue)
		{
			enum17 = struct3.GetValueOrDefault().method_1336();
		}
		else
		{
			if (dictionary_2_0.Count == 0)
			{
				return;
			}
			Dictionary<Enum17, int> dictionary = new Dictionary<Enum17, int>();
			foreach (nint item in new List<nint>(dictionary_2_0.Keys))
			{
				if (dictionary_2.TryGetValue(item, out Class511 value))
				{
					struct3 = value.struct209.method_1354();
					if (struct3.HasValue)
					{
						Struct208 valueOrDefault = struct3.GetValueOrDefault();
						dictionary_2_0[item] = valueOrDefault.method_1336();
					}
				}
				Enum17 @enum = dictionary_2_0[item];
				if (@enum != Enum17.enum17)
				{
					dictionary[@enum] = dictionary.GetValueOrDefault(@enum) + 1;
				}
			}
			Enum17 enum2 = Enum17.enum17;
			int num2 = 0;
			int num3 = 0;
			foreach (var (enum4, num5) in dictionary)
			{
				if (num5 > num2)
				{
					num3 += num2;
					num2 = num5;
					enum2 = enum4;
				}
				else
				{
					num3 += num5;
				}
			}
			if (num2 >= 2 && num2 >= num3 * 3)
			{
				enum17 = enum2;
			}
		}
	}

	public bool method_1363(nint P_0)
	{
		if (dictionary_2.TryGetValue(P_0, out Class511 value))
		{
			return value.@bool;
		}
		return false;
	}

	public Enum17 method_1364(nint P_0)
	{
		if (!method_1358() || !dictionary_2.TryGetValue(P_0, out Class511 value))
		{
			return Enum17.enum17;
		}
		return value.struct209.method_1354()?.method_1336() ?? Enum17.enum17;
	}

	private void method_1365(Struct209 P_0)
	{
		if (@bool)
		{
			Struct208? @struct = P_0.method_1354();
			if (@struct.HasValue)
			{
				Struct208 valueOrDefault = @struct.GetValueOrDefault();
				hashSet_1.Add(valueOrDefault.method_1336());
			}
			@struct = P_0.method_1344();
			if (@struct.HasValue)
			{
				Struct208 valueOrDefault2 = @struct.GetValueOrDefault();
				hashSet_1_0.Add(valueOrDefault2.method_1336());
			}
		}
	}

	private static Struct209 smethod_2310(Struct209 P_0)
	{
		Struct208? @struct = P_0.method_1344();
		if (@struct.HasValue)
		{
			Struct208 valueOrDefault = @struct.GetValueOrDefault();
			@struct = P_0.method_1340() ?? P_0.method_1342();
			if (@struct.HasValue && @struct.GetValueOrDefault().method_1336() != valueOrDefault.method_1336())
			{
				Struct209 result = P_0;
				result.method_1341(null);
				result.method_1343(null);
				return result;
			}
		}
		return P_0;
	}

	private void method_1366(Struct209 P_0)
	{
		if (P_0.method_1342().HasValue && P_0.method_1346().Length > 0)
		{
			hashSet_1_1.Add(P_0.method_1346());
		}
	}

	private static Struct209 smethod_2311(Struct209 P_0, Struct209 P_1, ref long P_2, long P_3)
	{
		Struct208? @struct = P_1.method_1344() ?? P_0.method_1344();
		if (P_1.method_1340().HasValue || P_1.method_1342().HasValue)
		{
			P_2 = P_3;
			if (!P_1.method_1344().HasValue && @struct.HasValue && @struct.GetValueOrDefault().method_1336() != (P_1.method_1340() ?? P_1.method_1342()).Value.method_1336())
			{
				@struct = null;
			}
			Struct209 result = P_1;
			result.method_1345(@struct);
			return result;
		}
		int num;
		if (P_3 - P_2 < 30000)
		{
			Struct208? struct2 = P_1.method_1344();
			if (struct2.HasValue)
			{
				Struct208 valueOrDefault = struct2.GetValueOrDefault();
				struct2 = P_0.method_1340() ?? P_0.method_1342();
				if (struct2.HasValue)
				{
					num = ((struct2.GetValueOrDefault().method_1336() == valueOrDefault.method_1336()) ? 1 : 0);
					goto IL_0123;
				}
			}
			num = 1;
		}
		else
		{
			num = 0;
		}
		goto IL_0123;
		IL_0123:
		bool flag = (byte)num != 0;
		return new Struct209(flag ? P_0.method_1340() : ((Struct208?)null), flag ? P_0.method_1342() : ((Struct208?)null), @struct, StringDecryptor.Decode_0());
	}

	internal static bool smethod_2312(Struct209 P_0, Struct209 P_1, bool P_2)
	{
		Struct208? @struct = P_0.method_1340();
		if (@struct.HasValue)
		{
			Struct208 valueOrDefault = @struct.GetValueOrDefault();
			@struct = P_1.method_1340();
			if (@struct.HasValue)
			{
				Struct208 valueOrDefault2 = @struct.GetValueOrDefault();
				return valueOrDefault.method_1334() == valueOrDefault2.method_1334();
			}
		}
		@struct = P_0.method_1342();
		if (@struct.HasValue)
		{
			Struct208 valueOrDefault3 = @struct.GetValueOrDefault();
			@struct = P_1.method_1342();
			if (@struct.HasValue)
			{
				Struct208 valueOrDefault4 = @struct.GetValueOrDefault();
				return valueOrDefault3.method_1334() == valueOrDefault4.method_1334();
			}
		}
		@struct = P_0.method_1344();
		if (@struct.HasValue)
		{
			Struct208 valueOrDefault5 = @struct.GetValueOrDefault();
			@struct = P_1.method_1344();
			if (@struct.HasValue)
			{
				Struct208 valueOrDefault6 = @struct.GetValueOrDefault();
				if (P_2)
				{
					return valueOrDefault5.method_1334() == valueOrDefault6.method_1334();
				}
				return false;
			}
		}
		@struct = P_0.method_1354();
		if (@struct.HasValue)
		{
			Struct208 valueOrDefault7 = @struct.GetValueOrDefault();
			@struct = P_1.method_1354();
			if (@struct.HasValue)
			{
				Struct208 valueOrDefault8 = @struct.GetValueOrDefault();
				if (valueOrDefault7.method_1336() != Enum17.enum17)
				{
					return valueOrDefault7.method_1336() == valueOrDefault8.method_1336();
				}
			}
		}
		return false;
	}

	public static Struct208? smethod_2313(IEnumerable<int> P_0)
	{
		int? num = null;
		foreach (int item in P_0)
		{
			int num2 = item & 0xFFFFFF;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault != num2)
				{
					return null;
				}
			}
			num = num2;
		}
		if (num.HasValue)
		{
			int valueOrDefault2 = num.GetValueOrDefault();
			return new Struct208(valueOrDefault2.ToString(StringDecryptor.Decode_1271()), smethod_2319(valueOrDefault2));
		}
		return null;
	}

	public static Struct208? smethod_2314(IEnumerable<string> P_0)
	{
		string text = null;
		foreach (string item in P_0)
		{
			if (text != null && text != item)
			{
				return null;
			}
			text = item;
		}
		if (text == null)
		{
			return null;
		}
		if (text == null)
		{
			goto IL_021f;
		}
		switch (text.Length)
		{
		case 8:
			break;
		case 6:
			goto IL_00a7;
		case 5:
			goto IL_00c7;
		case 4:
			goto IL_00e7;
		case 7:
			goto IL_0107;
		case 9:
			goto IL_01db;
		default:
			goto IL_021f;
		}
		char c = text[0];
		Enum17 @enum;
		if (c != 'a')
		{
			if (c != 'r' || !(text == StringDecryptor.Decode_972()))
			{
				goto IL_021f;
			}
			@enum = Enum17.enum17_0;
		}
		else
		{
			if (!(text == StringDecryptor.Decode_685()))
			{
				goto IL_021f;
			}
			@enum = Enum17.enum17_6;
		}
		goto IL_0222;
		IL_01db:
		if (!(text == StringDecryptor.Decode_585()))
		{
			goto IL_021f;
		}
		@enum = Enum17.enum17_10;
		goto IL_0222;
		IL_0222:
		Enum17 enum2 = @enum;
		if (enum2 != Enum17.enum17)
		{
			return new Struct208(text, enum2);
		}
		return null;
		IL_00c7:
		c = text[0];
		if (c != 'l')
		{
			if (c == 'r' && text == StringDecryptor.Decode_1272())
			{
				goto IL_01ef;
			}
		}
		else if (text == StringDecryptor.Decode_971())
		{
			@enum = Enum17.enum17_5;
			goto IL_0222;
		}
		goto IL_021f;
		IL_01ef:
		@enum = Enum17.enum17_1;
		goto IL_0222;
		IL_00e7:
		c = text[0];
		if (c != 'g')
		{
			if (c != 'i' || !(text == StringDecryptor.Decode_587()))
			{
				goto IL_021f;
			}
			@enum = Enum17.enum17_9;
		}
		else
		{
			if (!(text == StringDecryptor.Decode_970()))
			{
				goto IL_021f;
			}
			@enum = Enum17.enum17_2;
		}
		goto IL_0222;
		IL_0107:
		c = text[0];
		if (c != 'd')
		{
			if (c != 'e' || !(text == StringDecryptor.Decode_757()))
			{
				goto IL_021f;
			}
			@enum = Enum17.enum17_3;
		}
		else
		{
			if (!(text == StringDecryptor.Decode_586()))
			{
				goto IL_021f;
			}
			@enum = Enum17.enum17_4;
		}
		goto IL_0222;
		IL_00a7:
		c = text[0];
		if (c != 'c')
		{
			if (c == 'q' && text == StringDecryptor.Decode_687())
			{
				@enum = Enum17.enum17_8;
				goto IL_0222;
			}
		}
		else if (text == StringDecryptor.Decode_684())
		{
			goto IL_01ef;
		}
		goto IL_021f;
		IL_021f:
		@enum = Enum17.enum17;
		goto IL_0222;
	}

	public static Struct208? smethod_2315(string P_0, string P_1)
	{
		char? c = smethod_2317(P_0, P_1);
		char valueOrDefault = default(char);
		Enum17 @enum = default(Enum17);
		int num;
		if (c.HasValue)
		{
			valueOrDefault = c.GetValueOrDefault();
			@enum = smethod_2318(valueOrDefault);
			num = 1;
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		if (flag)
		{
			bool flag2 = (uint)(@enum - 9) <= 1u;
			flag = !flag2;
		}
		if (!flag)
		{
			return null;
		}
		return new Struct208(valueOrDefault.ToString(), @enum);
	}

	public static bool smethod_2316(string P_0, string P_1)
	{
		char? c = smethod_2317(P_0, P_1);
		char valueOrDefault = default(char);
		int num;
		if (c.HasValue)
		{
			valueOrDefault = c.GetValueOrDefault();
			num = 1;
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		if (flag)
		{
			Enum17 @enum = smethod_2318(valueOrDefault);
			bool flag2 = (uint)(@enum - 9) <= 1u;
			flag = flag2;
		}
		return flag;
	}

	private static char? smethod_2317(string P_0, string P_1)
	{
		if (P_0.Length == 0 || P_1.Length == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		List<char> list = new List<char>(P_0.Length);
		char item = 'f';
		for (int i = 0; i < P_0.Length; i++)
		{
			if (P_0[i] == '§')
			{
				if (++i >= P_0.Length)
				{
					break;
				}
				char c = char.ToLowerInvariant(P_0[i]);
				if (c == 'r')
				{
					item = 'f';
				}
				else if (smethod_2318(c) != Enum17.enum17)
				{
					item = c;
				}
			}
			else
			{
				stringBuilder.Append(P_0[i]);
				list.Add(item);
			}
		}
		int num = stringBuilder.ToString().LastIndexOf(P_1, StringComparison.Ordinal);
		if (num >= 0)
		{
			return list[num];
		}
		return null;
	}

	private static Enum17 smethod_2318(char P_0)
	{
		switch (P_0)
		{
		case '0':
		case 'j':
			return Enum17.enum17_10;
		case '1':
		case '9':
		case 't':
			return Enum17.enum17_5;
		case '2':
		case 'a':
		case 'q':
			return Enum17.enum17_3;
		case '3':
		case 'b':
		case 's':
			return Enum17.enum17_4;
		case '4':
		case 'c':
		case 'm':
			return Enum17.enum17_0;
		case '5':
		case 'u':
			return Enum17.enum17_6;
		case '6':
		case 'n':
		case 'v':
			return Enum17.enum17_1;
		case '7':
		case '8':
		case 'i':
			return Enum17.enum17_9;
		case 'd':
			return Enum17.enum17_7;
		case 'e':
		case 'g':
		case 'p':
			return Enum17.enum17_2;
		case 'f':
		case 'h':
			return Enum17.enum17_8;
		default:
			return Enum17.enum17;
		}
	}

	internal static Enum17 smethod_2319(int P_0)
	{
		double num = (double)((P_0 >> 16) & 0xFF) / 255.0;
		double num2 = (double)((P_0 >> 8) & 0xFF) / 255.0;
		double num3 = (double)(P_0 & 0xFF) / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = num4 - num5;
		if (num4 < 0.15 || (num6 / num4 < 0.25 && num4 < 0.35))
		{
			return Enum17.enum17_10;
		}
		if (num6 / num4 < 0.25)
		{
			if (!(num4 > 0.8))
			{
				return Enum17.enum17_9;
			}
			return Enum17.enum17_8;
		}
		double num7 = ((num4 == num) ? (60.0 * ((num2 - num3) / num6)) : ((num4 == num2) ? (60.0 * (2.0 + (num3 - num) / num6)) : (60.0 * (4.0 + (num - num2) / num6))));
		if (num7 < 0.0)
		{
			num7 += 360.0;
		}
		if (!(num7 < 18.0) && !(num7 >= 347.0))
		{
			if (!(num7 < 42.0))
			{
				if (!(num7 < 70.0))
				{
					if (!(num7 < 160.0))
					{
						if (!(num7 < 205.0))
						{
							if (!(num7 < 258.0))
							{
								if (!(num7 < 292.0))
								{
									return Enum17.enum17_7;
								}
								return Enum17.enum17_6;
							}
							return Enum17.enum17_5;
						}
						return Enum17.enum17_4;
					}
					return Enum17.enum17_3;
				}
				return Enum17.enum17_2;
			}
			return Enum17.enum17_1;
		}
		return Enum17.enum17_0;
	}
}
