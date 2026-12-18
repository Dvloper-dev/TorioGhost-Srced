using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class846
{
	internal struct Struct360 : IEquatable<Struct360>
	{
		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal string CardId;

		[CompilerGenerated]
		internal ushort @ushort;

		public Struct360(string P_0, string P_1, ushort P_2)
		{
			@string = P_0;
			CardId = P_1;
			@ushort = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2086()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2087(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2088()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2089(string P_0)
		{
			CardId = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort method_2090()
		{
			return @ushort;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2091(ushort P_0)
		{
			@ushort = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3817());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2092(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_2092(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_1721());
			P_0.Append((object?)method_2086());
			P_0.Append(StringDecryptor.Decode_3750());
			P_0.Append((object?)method_2088());
			P_0.Append(StringDecryptor.Decode_3818());
			P_0.Append(method_2090().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct360 P_0, Struct360 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct360 P_0, Struct360 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CardId)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(@ushort);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct360)
			{
				return Equals((Struct360)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct360 P_0)
		{
			if (EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<string>.Default.Equals(CardId, P_0.CardId))
			{
				return EqualityComparer<ushort>.Default.Equals(@ushort, P_0.@ushort);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_2093(out string P_0, out string P_1, out ushort P_2)
		{
			P_0 = method_2086();
			P_1 = method_2088();
			P_2 = method_2090();
		}
	}

	internal struct Struct361
	{
		public ushort @ushort;

		public byte @byte;

		public byte byte_0;

		public short @short;

		public short short_0;

		public short short_1;

		public short short_2;
	}

	internal struct Struct362
	{
		public uint @uint;

		public Struct361 struct361;
	}

	internal static readonly Struct360[] array = new Struct360[16]
	{
		new Struct360(StringDecryptor.Decode_2045(), StringDecryptor.Decode_2826(), 4096),
		new Struct360(StringDecryptor.Decode_2044(), StringDecryptor.Decode_2827(), 8192),
		new Struct360(StringDecryptor.Decode_2046(), StringDecryptor.Decode_2828(), 16384),
		new Struct360(StringDecryptor.Decode_2047(), StringDecryptor.Decode_2829(), 32768),
		new Struct360(StringDecryptor.Decode_1711(), StringDecryptor.Decode_2830(), 256),
		new Struct360(StringDecryptor.Decode_1709(), StringDecryptor.Decode_2831(), 512),
		new Struct360(StringDecryptor.Decode_2049(), StringDecryptor.Decode_2832(), 0),
		new Struct360(StringDecryptor.Decode_2824(), StringDecryptor.Decode_2833(), 0),
		new Struct360(StringDecryptor.Decode_2050(), StringDecryptor.Decode_2834(), 64),
		new Struct360(StringDecryptor.Decode_2823(), StringDecryptor.Decode_2835(), 128),
		new Struct360(StringDecryptor.Decode_2051(), StringDecryptor.Decode_2836(), 1),
		new Struct360(StringDecryptor.Decode_2052(), StringDecryptor.Decode_2837(), 2),
		new Struct360(StringDecryptor.Decode_1712(), StringDecryptor.Decode_2838(), 4),
		new Struct360(StringDecryptor.Decode_1710(), StringDecryptor.Decode_2839(), 8),
		new Struct360(StringDecryptor.Decode_2840(), StringDecryptor.Decode_2841(), 32),
		new Struct360(StringDecryptor.Decode_2048(), StringDecryptor.Decode_2842(), 16)
	};

	internal const int @int = 6;

	internal const int int_0 = 7;

	internal const byte @byte = 30;

	internal const long @long = 2L;

	internal const long long_0 = 1000L;

	internal const uint @uint = 1167u;

	internal static readonly object @object = new object();

	internal static readonly long[] array_0 = new long[4];

	internal static long long_1;

	internal static ushort @ushort;

	internal static byte byte_0;

	internal static byte byte_1;

	internal static bool @bool;

	internal static readonly bool[] array_1 = new bool[4];

	internal static short @short;

	internal static short short_0;

	internal static short short_1;

	internal static short short_2;

	internal static int int_1;

	internal static long long_2;

	public static volatile bool bool_0;

	public static volatile bool bool_1;

	internal static int int_2;

	internal const int int_3 = 7849;

	internal const int int_4 = 8689;

	internal const long long_3 = 200L;

	[SpecialName]
	public static bool smethod_3967()
	{
		if (!bool_0)
		{
			return bool_1;
		}
		return true;
	}

	public static bool smethod_3968(string? P_0)
	{
		int num = smethod_3978(P_0);
		if (num < 0)
		{
			return false;
		}
		bool flag = smethod_3967();
		smethod_3981();
		lock (@object)
		{
			int num2 = smethod_3969();
			if (flag)
			{
				int_2 |= num2;
				return false;
			}
			int_2 &= num2;
			return (num2 & (1 << num)) != 0 && (int_2 & (1 << num)) == 0;
		}
	}

	internal static int smethod_3969()
	{
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (i switch
			{
				6 => byte_0 > 30, 
				7 => byte_1 > 30, 
				_ => (@ushort & array[i].method_2090()) != 0, 
			})
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	public static (float LX, float LY, float RX, float RY) smethod_3970()
	{
		smethod_3981();
		lock (@object)
		{
			var (item, item2) = smethod_3971(@short, short_0, 7849);
			var (item3, item4) = smethod_3971(short_1, short_2, 8689);
			return (LX: item, LY: item2, RX: item3, RY: item4);
		}
	}

	internal static (float X, float Y) smethod_3971(short P_0, short P_1, int P_2)
	{
		double num = Math.Sqrt((double)P_0 * (double)P_0 + (double)P_1 * (double)P_1);
		if (num <= (double)P_2)
		{
			return (X: 0f, Y: 0f);
		}
		double num2 = Math.Min(1.0, (num - (double)P_2) / (32767.0 - (double)P_2));
		return (X: (float)((double)P_0 / num * num2), Y: (float)((double)P_1 / num * num2));
	}

	public static bool smethod_3972(string? P_0)
	{
		return smethod_3978(P_0) >= 0;
	}

	public static string? smethod_3973(string? P_0)
	{
		int num = smethod_3978(P_0);
		if (num < 0)
		{
			return null;
		}
		return array[num].method_2088();
	}

	public static bool smethod_3974(string? P_0)
	{
		int num = smethod_3978(P_0);
		if (num >= 0)
		{
			return smethod_3979(num);
		}
		return false;
	}

	public static bool smethod_3975()
	{
		smethod_3981();
		lock (@object)
		{
			return smethod_3969() != 0;
		}
	}

	public static bool smethod_3976()
	{
		smethod_3981();
		lock (@object)
		{
			if (@ushort != 0 || byte_0 > 30 || byte_1 > 30)
			{
				return true;
			}
		}
		var (value, value2, value3, value4) = smethod_3970();
		return Math.Max(Math.Max(Math.Abs(value), Math.Abs(value2)), Math.Max(Math.Abs(value3), Math.Abs(value4))) > 0.5f;
	}

	public static string? smethod_3977()
	{
		smethod_3981();
		long num = Stopwatch.GetTimestamp() * 1000 / Stopwatch.Frequency;
		int num2 = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (smethod_3980(i))
			{
				num2 |= 1 << i;
			}
		}
		lock (@object)
		{
			if (num - long_2 > 200)
			{
				int_1 = num2;
			}
			long_2 = default!;
			int_1 &= num2;
			int num3 = num2 & ~int_1;
			for (int j = 0; j < array.Length; j++)
			{
				if ((num3 & (1 << j)) != 0)
				{
					return array[j].method_2086();
				}
			}
		}
		return null;
	}

	internal static int smethod_3978(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0) || !P_0.StartsWith(StringDecryptor.Decode_2825(), StringComparison.OrdinalIgnoreCase))
		{
			return -1;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (string.Equals(array[i].method_2086(), P_0.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return -1;
	}

	internal static bool smethod_3979(int P_0)
	{
		smethod_3981();
		return smethod_3980(P_0);
	}

	internal static bool smethod_3980(int P_0)
	{
		lock (@object)
		{
			return P_0 switch
			{
				6 => byte_0 > 30, 
				7 => byte_1 > 30, 
				_ => (@ushort & array[P_0].method_2090()) != 0, 
			};
		}
	}

	internal static void smethod_3981()
	{
		long num = Stopwatch.GetTimestamp() * 1000 / Stopwatch.Frequency;
		lock (@object)
		{
			if (@bool || num - long_1 < 2)
			{
				return;
			}
			long_1 = default!;
			ushort num2 = 0;
			byte val = 0;
			byte val2 = 0;
			short num3 = 0;
			short num4 = 0;
			short num5 = 0;
			short num6 = 0;
			for (uint num7 = 0u; num7 < 4; num7++)
			{
				if (num < array_0[num7])
				{
					continue;
				}
				uint num8;
				Struct362 @struct;
				try
				{
					num8 = smethod_3983(num7, out @struct);
				}
				catch (Exception ex) when (((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? 1 : 0) != 0)
				{
					@bool = true;
					return;
				}
				bool flag = num8 == 0;
				if (flag != array_1[num7])
				{
					array_1[num7] = default!;
				}
				switch (num8)
				{
				case 1167u:
					array_0[num7] = num + 1000;
					break;
				case 0u:
					num2 |= @struct.struct361.@ushort;
					val = Math.Max(val, @struct.struct361.@byte);
					val2 = Math.Max(val2, @struct.struct361.byte_0);
					if (smethod_3982(@struct.struct361.@short, @struct.struct361.short_0) > smethod_3982(num3, num4))
					{
						num3 = @struct.struct361.@short;
						num4 = @struct.struct361.short_0;
					}
					if (smethod_3982(@struct.struct361.short_1, @struct.struct361.short_2) > smethod_3982(num5, num6))
					{
						num5 = @struct.struct361.short_1;
						num6 = @struct.struct361.short_2;
					}
					break;
				}
			}
			@short = num3;
			short_0 = num4;
			short_1 = num5;
			short_2 = num6;
			@ushort = num2;
			byte_0 = val;
			byte_1 = val2;
		}
	}

	internal static long smethod_3982(short P_0, short P_1)
	{
		return (long)P_0 * (long)P_0 + (long)P_1 * (long)P_1;
	}

	[DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
	internal static extern uint smethod_3983(uint P_0, out Struct362 P_1);
}
