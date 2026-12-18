using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;
using ns5;

namespace ns0;

internal static class Class99
{
	internal sealed class Class100
	{
		public nint nint;

		public long @long;

		public Dictionary<string, nint> dictionary_2;

		public List<(string Name, nint Pool)>? list_1;

		public long long_0;

		public int @int;

		public nint nint_0;

		public bool @bool;

		public Class100()
		{
			Class1070.smethod_4814(1186288609L);
			dictionary_2 = new Dictionary<string, nint>();
			long_0 = -4611686018427387904L;
		}
	}

	[CompilerGenerated]
	internal sealed class Class101
	{
		public nint nint;

		internal bool method_315(Class100 P_0)
		{
			return P_0.nint == nint;
		}
	}

	internal const int @int = 16;

	internal const int int_0 = 24;

	internal const int int_1 = 4096;

	internal const int int_2 = 128;

	internal const uint @uint = uint.MaxValue;

	internal static readonly int[] array;

	internal static readonly int[] array_0;

	internal static readonly uint[] array_1;

	internal const int int_3 = 4;

	internal static readonly List<Class100> list_1;

	internal static Class100? class100;

	internal static readonly object @object;

	internal static int int_4;

	internal static readonly int[] array_2;

	internal const int int_5 = 512;

	internal static readonly Dictionary<nint, int> dictionary_2;

	internal static void smethod_130(string P_0)
	{
	}

	internal static bool smethod_131(nint P_0)
	{
		if (((IntPtr)P_0).ToInt64() > 65536)
		{
			return ((IntPtr)P_0).ToInt64() < 140737488355327L;
		}
		return false;
	}

	public static nint smethod_132(nint P_0, string P_1, bool P_2)
	{
		return smethod_133(P_0, P_1, 8, P_2);
	}

	public static nint smethod_133(nint P_0, string P_1, int P_2, bool P_3)
	{
		Class1089.smethod_4857(1220812650L);
		lock (@object)
		{
			return smethod_134(P_0, P_1, P_2, P_3);
		}
	}

	internal static nint smethod_134(nint P_0, string P_1, int P_2, bool P_3)
	{
		if (false)
		{
			_ = 1998866133;
		}
		Class1074.smethod_4823(696986484L);
		if (!smethod_131(P_0))
		{
			return IntPtr.Zero;
		}
		nint num = ClientCore.smethod_163(P_0 + 16);
		uint? num2 = ClientCore.smethod_162(P_0 + 24);
		if (!smethod_131(num) || !num2.HasValue)
		{
			if (P_3)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
				defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[33]
				{
					138, 138, 198, 149, 141, 142, 131, 152, 152, 159,
					151, 207, 223, 209, 151, 157, 128, 156, 130, 142,
					216, 152, 142, 219, 140, 145, 159, 134, 101, 115,
					34, 51, 124
				}, 228));
				defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)P_0).ToInt64(), StringDecryptor.Decode_447());
				defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[13]
				{
					37, 46, 117, 109, 110, 99, 120, 120, 127, 119,
					50, 32, 105
				}, 5));
				defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num).ToInt64(), StringDecryptor.Decode_447());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
				smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return IntPtr.Zero;
		}
		Class100 @class = smethod_138(num);
		if (P_3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[11]
			{
				248, 238, 235, 228, 253, 251, 226, 232, 175, 163,
				236
			}, 138));
			defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num).ToInt64(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[10] { 179, 241, 251, 226, 254, 236, 224, 167, 171, 228 }, 147));
			defaultInterpolatedStringHandler.AppendFormatted(num2.Value, StringDecryptor.Decode_447());
			smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!@class.dictionary_2.TryGetValue(P_1, out var value))
		{
			value = smethod_140(@class, P_1, P_3);
			if (value == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			@class.dictionary_2[P_1] = value;
		}
		return smethod_144(value, num2.Value, P_2, P_3);
	}

	public static List<(uint Entity, nint Component)> smethod_135(nint P_0, string P_1, int P_2, int P_3 = 2048)
	{
		Class1055.smethod_4779(1839705423L);
		lock (@object)
		{
			List<(uint, nint)> list = new List<(uint, nint)>();
			if (!smethod_131(P_0))
			{
				return list;
			}
			nint num = ClientCore.smethod_163(P_0 + 16);
			if (!smethod_131(num))
			{
				return list;
			}
			Class100 @class = smethod_138(num);
			if (!@class.dictionary_2.TryGetValue(P_1, out var value))
			{
				value = smethod_140(@class, P_1, false);
				if (value == IntPtr.Zero)
				{
					return list;
				}
				@class.dictionary_2[P_1] = value;
			}
			nint num2 = ClientCore.smethod_163(value + 32);
			nint num3 = ClientCore.smethod_163(value + 40);
			if (!smethod_131(num2) || ((IntPtr)num3).ToInt64() < ((IntPtr)num2).ToInt64())
			{
				return list;
			}
			int num4 = (int)Math.Min((((IntPtr)num3).ToInt64() - ((IntPtr)num2).ToInt64()) / 4, P_3);
			if (num4 <= 0)
			{
				return list;
			}
			byte[] array = ClientCore.smethod_160(num2, num4 * 4);
			if (array == null)
			{
				return list;
			}
			int num5 = smethod_146(value);
			if (num5 < 0)
			{
				return list;
			}
			nint num6 = ClientCore.smethod_163(value + num5);
			int num7 = (num4 + 128 - 1) / 128;
			byte[] array2 = ClientCore.smethod_160(num6, num7 * 8);
			if (array2 == null)
			{
				return list;
			}
			for (int i = 0; i < num7; i++)
			{
				nint num8 = (nint)BitConverter.ToInt64(array2, i * 8);
				if (!smethod_131(num8))
				{
					continue;
				}
				int num9 = i * 128;
				int num10 = Math.Min(128, num4 - num9);
				for (int j = 0; j < num10; j++)
				{
					uint num11 = BitConverter.ToUInt32(array, (num9 + j) * 4);
					if (num11 != uint.MaxValue)
					{
						list.Add((num11, num8 + j * P_2));
					}
				}
			}
			return list;
		}
	}

	public static bool smethod_136(nint P_0, nint P_1, out uint P_2)
	{
		P_2 = 0u;
		if (!smethod_131(P_0) || !smethod_131(P_1))
		{
			return false;
		}
		nint num = ClientCore.smethod_163(P_0 + 16);
		if (!smethod_131(num) || num != ClientCore.smethod_163(P_1 + 16))
		{
			return false;
		}
		uint? num2 = ClientCore.smethod_162(P_0 + 24);
		if (!num2.HasValue || num2.Value == uint.MaxValue)
		{
			return false;
		}
		P_2 = num2.Value;
		return true;
	}

	internal static string? smethod_137(nint P_0, int P_1)
	{
		nint num = ClientCore.smethod_163(P_0 + P_1);
		if (!smethod_131(num))
		{
			return null;
		}
		nint num2 = ClientCore.smethod_163(num + 8);
		byte[] array = ClientCore.smethod_160(num + 16, 8);
		if (!smethod_131(num2) || array == null)
		{
			return null;
		}
		long num3 = BitConverter.ToInt64(array, 0);
		if (num3 <= 0 || num3 > 256)
		{
			return null;
		}
		byte[] array2 = ClientCore.smethod_160(num2, (int)num3);
		if (array2 == null)
		{
			return null;
		}
		byte[] array3 = array2;
		foreach (byte b in array3)
		{
			if (b < 32 || b > 126)
			{
				return null;
			}
		}
		return Encoding.ASCII.GetString(array2);
	}

	internal static Class100 smethod_138(nint P_0)
	{
		if (false)
		{
			_ = 443624992;
		}
		long tickCount = Environment.TickCount64;
		Class100 @class = class100;
		if (@class != null && @class.nint == P_0)
		{
			@class.@long = tickCount;
			return @class;
		}
		Class100 class2 = list_1.Find((Class100 class4) => class4.nint == P_0);
		if (class2 != null && !smethod_139(class2))
		{
			list_1.Remove(class2);
			class2 = null;
		}
		if (class2 == null)
		{
			if (list_1.Count >= 4)
			{
				Class100 class3 = list_1[0];
				foreach (Class100 item in list_1)
				{
					if (item.@long < class3.@long)
					{
						class3 = item;
					}
				}
				list_1.Remove(class3);
			}
			class2 = new Class100
			{
				nint = P_0
			};
			list_1.Add(class2);
		}
		class2.@long = tickCount;
		return class100 = class2;
	}

	internal static bool smethod_139(Class100 P_0)
	{
		Class1066.smethod_4804(223685656L);
		List<(string, nint)> list = P_0.list_1;
		if (list == null || list.Count <= 0)
		{
			return true;
		}
		if (ClientCore.smethod_163(P_0.nint + P_0.@int) == P_0.nint_0)
		{
			return smethod_137(list[0].Item2, int_4) == list[0].Item1;
		}
		return false;
	}

	internal static nint smethod_140(Class100 P_0, string P_1, bool P_2)
	{
		Class1061.smethod_4794(740716312L);
		nint num = smethod_141(P_0, P_1);
		if (num == IntPtr.Zero && Environment.TickCount64 - P_0.long_0 > ((P_0.list_1 == null) ? 200 : 2000))
		{
			smethod_142(P_0, P_2);
			num = smethod_141(P_0, P_1);
		}
		if (num != IntPtr.Zero)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[9] { 121, 100, 53, 41, 40, 36, 105, 122, 51 }, 67));
			defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num).ToInt64(), StringDecryptor.Decode_447());
			smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (P_2 && P_0.list_1 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[11]
			{
				94, 17, 239, 245, 162, 226, 233, 234, 232, 224,
				168
			}, 126));
			defaultInterpolatedStringHandler.AppendFormatted(P_0.list_1.Count);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[6] { 160, 241, 237, 236, 232, 246 }, 128));
			smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return num;
	}

	internal static nint smethod_141(Class100 P_0, string P_1)
	{
		if (P_0.list_1 == null)
		{
			return IntPtr.Zero;
		}
		foreach (var (text, result) in P_0.list_1)
		{
			if (text.Equals(P_1, StringComparison.Ordinal))
			{
				return result;
			}
		}
		foreach (var (text2, result2) in P_0.list_1)
		{
			if (text2.EndsWith(P_1, StringComparison.Ordinal))
			{
				return result2;
			}
		}
		return IntPtr.Zero;
	}

	internal static void smethod_142(Class100 P_0, bool P_1)
	{
		Class1079.smethod_4837(978015310L);
		P_0.long_0 = Environment.TickCount64;
		List<(string, nint)> list = smethod_143(P_0, P_1);
		if (list != null)
		{
			P_0.list_1 = list;
		}
	}

	internal static List<(string, nint)>? smethod_143(Class100 P_0, bool P_1)
	{
		nint nint = P_0.nint;
		Class171 @class = ClientCore.sproperty_5?.method_837();
		int num = @class?.method_822() ?? 0;
		int num2 = ((@class != null) ? (@class.method_822() + 8) : 512);
		int[] array = ((!(@class != null)) ? Class99.array : new int[1] { @class.method_824() });
		int[] array2 = ((!(@class != null)) ? array_2 : new int[1] { @class.method_826() });
		int[] array3 = ((!(@class != null)) ? array_0 : new int[1] { @class.method_828() });
		for (int i = default!; i < num2; i += 8)
		{
			nint num3 = ClientCore.smethod_163(nint + i);
			nint num4 = ClientCore.smethod_163(nint + i + 8);
			nint num5 = ClientCore.smethod_163(nint + i + 16);
			if (!smethod_131(num3) || ((IntPtr)num4).ToInt64() <= ((IntPtr)num3).ToInt64() || ((IntPtr)num5).ToInt64() < ((IntPtr)num4).ToInt64())
			{
				continue;
			}
			long num6 = ((IntPtr)num4).ToInt64() - ((IntPtr)num3).ToInt64();
			int[] array4 = array;
			foreach (int num7 in array4)
			{
				if (num6 % num7 != 0L)
				{
					continue;
				}
				long num8 = num6 / num7;
				if (num8 < 8 || num8 > 4096)
				{
					continue;
				}
				int[] array5 = array2;
				foreach (int num9 in array5)
				{
					int[] array6 = array3;
					foreach (int num10 in array6)
					{
						List<(string, nint)> list = new List<(string, nint)>();
						for (long num11 = 0L; num11 < num8; num11++)
						{
							nint num12 = ClientCore.smethod_163(num3 + (nint)(num11 * num7) + num9);
							if (smethod_131(num12))
							{
								string text = smethod_137(num12, num10);
								if (text != null)
								{
									list.Add((text, num12));
								}
							}
						}
						if (list.Count >= num8 / 2)
						{
							if (P_1)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 6);
								defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[20]
								{
									67, 91, 90, 90, 68, 24, 88, 78, 27, 78,
									88, 89, 86, 51, 53, 48, 58, 111, 117, 62
								}, 51));
								defaultInterpolatedStringHandler.AppendFormatted(i, StringDecryptor.Decode_447());
								defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[8] { 98, 121, 57, 52, 41, 51, 42, 98 }, 88));
								defaultInterpolatedStringHandler.AppendFormatted(num8);
								defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[10] { 164, 246, 242, 245, 225, 237, 239, 182, 188, 245 }, 132));
								defaultInterpolatedStringHandler.AppendFormatted(num7, StringDecryptor.Decode_447());
								defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[9] { 239, 160, 190, 189, 191, 233, 254, 230, 175 }, 207));
								defaultInterpolatedStringHandler.AppendFormatted(num9, StringDecryptor.Decode_447());
								defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[9] { 128, 200, 204, 197, 203, 152, 141, 151, 208 }, 160));
								defaultInterpolatedStringHandler.AppendFormatted(num10, StringDecryptor.Decode_447());
								defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[7] { 185, 244, 250, 241, 248, 250, 162 }, 153));
								defaultInterpolatedStringHandler.AppendFormatted(list.Count);
								smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							ClientCore.smethod_1085(smethod_149(new byte[15]
							{
								235, 225, 228, 229, 188, 227, 251, 250, 250, 193,
								253, 250, 238, 244, 238
							}, 142), i);
							ClientCore.smethod_1085(smethod_149(new byte[15]
							{
								180, 188, 167, 160, 251, 184, 184, 188, 188, 137,
								175, 174, 180, 186, 186
							}, 209), num7);
							ClientCore.smethod_1085(smethod_149(new byte[15]
							{
								185, 179, 170, 171, 206, 145, 141, 140, 136, 172,
								136, 169, 135, 141, 143
							}, 220), num9);
							ClientCore.smethod_1085(smethod_149(new byte[13]
							{
								145, 155, 130, 131, 214, 141, 131, 139, 153, 180,
								144, 153, 111
							}, 244), num10);
							int_4 = num10;
							P_0.@int = i;
							P_0.nint_0 = num3;
							return list;
						}
					}
				}
			}
		}
		if (P_0.@bool)
		{
			return null;
		}
		P_0.@bool = true;
		string text2;
		if (!(@class != null))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[36]
			{
				1, 31, 81, 2, 28, 27, 25, 86, 1, 29,
				26, 14, 20, 14, 93, 24, 16, 245, 239, 230,
				163, 237, 235, 166, 243, 224, 236, 170, 237, 229,
				255, 253, 251, 176, 161, 234
			}, 111));
			defaultInterpolatedStringHandler.AppendFormatted(512, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[22]
			{
				173, 236, 246, 228, 244, 225, 179, 251, 243, 182,
				227, 240, 252, 186, 233, 249, 250, 247, 236, 212,
				211, 219
			}, 141));
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 4);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[43]
			{
				12, 18, 17, 19, 160, 247, 231, 224, 240, 234,
				244, 167, 230, 230, 254, 171, 237, 249, 174, 251,
				248, 244, 178, 225, 241, 246, 249, 229, 252, 252,
				254, 187, 238, 248, 249, 246, 211, 213, 208, 218,
				143, 149, 222
			}, 124));
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_822(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[11]
			{
				148, 157, 197, 195, 202, 208, 222, 222, 156, 141,
				198
			}, 180));
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_824(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[10] { 19, 96, 49, 45, 44, 40, 101, 109, 119, 48 }, 63));
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_826(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[10] { 35, 48, 120, 124, 117, 123, 53, 61, 39, 96 }, 15));
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_828(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		smethod_130(text2);
		return null;
	}

	internal static nint smethod_144(nint P_0, uint P_1, int P_2, bool P_3)
	{
		nint num = ClientCore.smethod_163(P_0 + 8);
		nint num2 = ClientCore.smethod_163(P_0 + 32);
		nint num3 = ClientCore.smethod_163(P_0 + 40);
		if (!smethod_131(num) || !smethod_131(num2))
		{
			if (P_3)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
				defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[36]
				{
					142, 144, 111, 109, 34, 117, 97, 102, 114, 104,
					122, 122, 42, 101, 99, 121, 46, 125, 117, 112,
					118, 114, 118, 121, 115, 55, 48, 106, 106, 122,
					110, 110, 123, 34, 16, 89
				}, 254));
				defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num).ToInt64(), StringDecryptor.Decode_447());
				defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[10] { 65, 18, 2, 7, 14, 3, 3, 85, 89, 18 }, 97));
				defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num2).ToInt64(), StringDecryptor.Decode_447());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
				smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return IntPtr.Zero;
		}
		long num4 = (((IntPtr)num3).ToInt64() - ((IntPtr)num2).ToInt64()) / 4;
		Class171 @class = ClientCore.sproperty_5?.method_837();
		uint[] array = ((!(@class != null)) ? array_1 : new uint[1] { @class.method_832() });
		foreach (uint num5 in array)
		{
			uint num6 = P_1 & num5;
			nint num7 = ClientCore.smethod_163(num + (nint)(num6 / 4096 * 8));
			if (!smethod_131(num7))
			{
				continue;
			}
			uint? num8 = ClientCore.smethod_162(num7 + (nint)(num6 % 4096 * 4));
			if (!num8.HasValue || num8.Value == uint.MaxValue)
			{
				continue;
			}
			uint num9 = num8.Value & num5;
			if (num9 >= num4)
			{
				continue;
			}
			uint? num10 = ClientCore.smethod_162(num2 + (nint)(num9 * 4));
			if (num10.HasValue && num10.Value == P_1)
			{
				nint result = smethod_148(P_0, num9, P_2, P_3);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				if (P_3)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
					defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[14]
					{
						139, 129, 132, 152, 134, 138, 212, 152, 151, 132,
						147, 196, 202, 131
					}, 238));
					defaultInterpolatedStringHandler.AppendFormatted(num5, StringDecryptor.Decode_447());
					defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[7] { 100, 44, 40, 35, 45, 49, 119 }, 68));
					defaultInterpolatedStringHandler.AppendFormatted(num9);
					defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[13]
					{
						155, 223, 210, 211, 207, 175, 175, 167, 173, 176,
						248, 246, 191
					}, 187));
					defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)result).ToInt64(), StringDecryptor.Decode_447());
					smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				string text = smethod_149(new byte[15]
				{
					57, 51, 42, 43, 78, 4, 12, 23, 13, 17,
					31, 42, 9, 26, 1
				}, 92);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[2] { 176, 249 }, 128));
				defaultInterpolatedStringHandler.AppendFormatted(num5, StringDecryptor.Decode_447());
				ClientCore.smethod_1084(text, defaultInterpolatedStringHandler.ToStringAndClear());
				return result;
			}
		}
		if (P_3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[9] { 140, 132, 159, 133, 153, 151, 207, 192, 137 }, 233));
			defaultInterpolatedStringHandler.AppendFormatted(P_1, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[21]
			{
				66, 13, 11, 17, 70, 1, 7, 28, 4, 15,
				76, 4, 0, 79, 0, 30, 29, 31, 84, 69,
				14
			}, 98));
			defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)P_0).ToInt64(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[2] { 185, 178 }, 153));
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[9] { 109, 43, 33, 36, 35, 59, 54, 39, 124 }, 77));
			smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return IntPtr.Zero;
	}

	public static List<nint> smethod_145(nint P_0, string P_1, int P_2 = 2048)
	{
		List<nint> list = new List<nint>();
		List<(uint, nint)> list2 = smethod_135(P_0, P_1, 8, P_2);
		if (list2.Count == 0)
		{
			return list;
		}
		int j;
		for (int i = 0; i < list2.Count; i += j)
		{
			nint item = list2[i].Item2;
			for (j = 1; i + j < list2.Count && list2[i + j].Item2 == item + j * 8 && j < 128; j++)
			{
			}
			byte[] array = ClientCore.smethod_160(item, j * 8);
			if (array != null)
			{
				for (int k = 0; k < j; k++)
				{
					list.Add((nint)BitConverter.ToInt64(array, k * 8));
				}
			}
		}
		return list;
	}

	internal static int smethod_146(nint P_0)
	{
		Class1057.smethod_4784(1227903259L);
		if (dictionary_2.TryGetValue(P_0, out var value))
		{
			return value;
		}
		(int From, int To) tuple = smethod_147();
		int item = tuple.From;
		int item2 = tuple.To;
		for (int i = item; i <= item2; i += 8)
		{
			nint num = ClientCore.smethod_163(P_0 + i);
			nint num2 = ClientCore.smethod_163(P_0 + i + 8);
			nint num3 = ClientCore.smethod_163(P_0 + i + 16);
			if (smethod_131(num) && ((IntPtr)num2).ToInt64() > ((IntPtr)num).ToInt64() && ((IntPtr)num3).ToInt64() >= ((IntPtr)num2).ToInt64() && (((IntPtr)num2).ToInt64() - ((IntPtr)num).ToInt64()) / 8 <= 4096 && smethod_131(ClientCore.smethod_163(num)))
			{
				if (dictionary_2.Count > 64)
				{
					dictionary_2.Clear();
				}
				ClientCore.smethod_1085(smethod_149(new byte[12]
				{
					255, 245, 232, 233, 176, 239, 193, 216, 206, 204,
					197, 193
				}, 154), i);
				return dictionary_2[P_0] = i;
			}
		}
		return -1;
	}

	internal static (int From, int To) smethod_147()
	{
		Class1081.smethod_4841(894730292L);
		Class171 @class = ClientCore.sproperty_5?.method_837();
		if ((object)@class != null)
		{
			return (From: @class.method_830(), To: @class.method_830());
		}
		int num = ((int_4 > 0) ? int_4 : 56) + 8;
		return (From: num, To: num + 48);
	}

	internal static nint smethod_148(nint P_0, uint P_1, int P_2, bool P_3)
	{
		Class1067.smethod_4808(107668877L);
		(int From, int To) tuple = smethod_147();
		int item = tuple.From;
		int item2 = tuple.To;
		for (int i = item; i <= item2; i += 8)
		{
			nint num = ClientCore.smethod_163(P_0 + i);
			nint num2 = ClientCore.smethod_163(P_0 + i + 8);
			nint num3 = ClientCore.smethod_163(P_0 + i + 16);
			if (!smethod_131(num) || ((IntPtr)num2).ToInt64() < ((IntPtr)num).ToInt64() || ((IntPtr)num3).ToInt64() < ((IntPtr)num2).ToInt64())
			{
				continue;
			}
			long num4 = (((IntPtr)num2).ToInt64() - ((IntPtr)num).ToInt64()) / 8;
			if (num4 <= P_1 / 128 || num4 > 4096)
			{
				continue;
			}
			nint num5 = ClientCore.smethod_163(num + (nint)(P_1 / 128 * 8));
			if (smethod_131(num5))
			{
				if (P_3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
					defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[18]
					{
						38, 54, 33, 53, 53, 58, 56, 125, 63, 43,
						64, 17, 13, 12, 8, 78, 86, 31
					}, 86));
					defaultInterpolatedStringHandler.AppendFormatted(i, StringDecryptor.Decode_447());
					defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[2] { 31, 104 }, 63));
					defaultInterpolatedStringHandler.AppendFormatted(num4);
					defaultInterpolatedStringHandler.AppendLiteral(smethod_149(new byte[7] { 31, 48, 32, 37, 38, 55, 108 }, 63));
					smethod_130(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				ClientCore.smethod_1085(smethod_149(new byte[12]
				{
					27, 17, 244, 245, 172, 243, 229, 252, 234, 232,
					233, 237
				}, 126), i);
				return num5 + (nint)(P_1 % 128) * (nint)P_2;
			}
		}
		if (P_3)
		{
			smethod_130(smethod_149(new byte[24]
			{
				148, 132, 159, 139, 135, 136, 142, 203, 154, 136,
				141, 155, 159, 131, 210, 157, 155, 129, 214, 145,
				151, 140, 148, 159
			}, 228));
		}
		return IntPtr.Zero;
	}

	static Class99()
	{
		if (false)
		{
			_ = 1933081704;
		}
		array = new int[3] { 32, 40, 24 };
		array_0 = new int[5] { 56, 64, 72, 80, 48 };
		array_1 = new uint[3] { 262143u, 1048575u, 4294967295u };
		list_1 = new List<Class100>();
		@object = new object();
		int_4 = -1;
		array_2 = new int[2] { 16, 8 };
		dictionary_2 = new Dictionary<nint, int>();
	}

	internal static string smethod_149(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
