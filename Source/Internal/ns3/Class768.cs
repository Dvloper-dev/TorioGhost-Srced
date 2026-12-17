using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns2;
using ns4;

namespace ns3;

internal static class Class768
{
	private enum Enum34
	{
		enum34,
		enum34_0
	}

	private enum Enum35
	{
		enum35,
		enum35_0,
		enum35_1
	}

	private enum Enum36
	{
		enum36,
		enum36_0,
		enum36_1
	}

	private sealed class Class769(uint[], uint[], uint[], uint[], uint[], uint[], uint[]) : IEquatable<Class769>
	{
		[CompilerGenerated]
		private readonly uint[] array;

		[CompilerGenerated]
		private readonly uint[] array_0;

		[CompilerGenerated]
		private readonly uint[] array_1;

		[CompilerGenerated]
		private readonly uint[] array_2;

		[CompilerGenerated]
		private readonly uint[] array_3;

		[CompilerGenerated]
		private readonly uint[] array_4;

		[CompilerGenerated]
		private readonly uint[] array_5;

		[CompilerGenerated]
		private Type property_351
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class769);
			}
		}

		public Class769(uint[] P_0, uint[] P_1, uint[] P_2, uint[] P_3, uint[] P_4, uint[] P_5, uint[] P_6)
		{
			array = P_0;
			array_0 = P_1;
			array_1 = P_2;
			array_2 = P_3;
			array_3 = P_4;
			array_4 = P_5;
			array_5 = P_6;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1977()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1978(uint[] P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1979()
		{
			return array_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1980(uint[] P_0)
		{
			array_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1981()
		{
			return array_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1982(uint[] P_0)
		{
			array_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1983()
		{
			return array_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1984(uint[] P_0)
		{
			array_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1985()
		{
			return array_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1986(uint[] P_0)
		{
			array_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1987()
		{
			return array_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1988(uint[] P_0)
		{
			array_4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1989()
		{
			return array_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1990(uint[] P_0)
		{
			array_5 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3741());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1991(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_1991(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_3727());
			P_0.Append(method_1977());
			P_0.Append(StringDecryptor.Decode_3659());
			P_0.Append(method_1979());
			P_0.Append(StringDecryptor.Decode_3728());
			P_0.Append(method_1981());
			P_0.Append(StringDecryptor.Decode_3729());
			P_0.Append(method_1983());
			P_0.Append(StringDecryptor.Decode_3742());
			P_0.Append(method_1985());
			P_0.Append(StringDecryptor.Decode_3743());
			P_0.Append(method_1987());
			P_0.Append(StringDecryptor.Decode_3744());
			P_0.Append(method_1989());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class769? P_0, Class769? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class769? P_0, Class769? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(property_351) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_0)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_1)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_2)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_3)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_4)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_5);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class769);
		}

		[CompilerGenerated]
		public bool Equals(Class769? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_351 == P_0.property_351 && EqualityComparer<uint[]>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<uint[]>.Default.Equals(array_0, P_0.array_0) && EqualityComparer<uint[]>.Default.Equals(array_1, P_0.array_1) && EqualityComparer<uint[]>.Default.Equals(array_2, P_0.array_2) && EqualityComparer<uint[]>.Default.Equals(array_3, P_0.array_3) && EqualityComparer<uint[]>.Default.Equals(array_4, P_0.array_4))
				{
					return EqualityComparer<uint[]>.Default.Equals(array_5, P_0.array_5);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class769 method_1992()
		{
			return new Class769(this);
		}

		[CompilerGenerated]
		private Class769(Class769 P_0)
		{
			array = P_0.array;
			array_0 = P_0.array_0;
			array_1 = P_0.array_1;
			array_2 = P_0.array_2;
			array_3 = P_0.array_3;
			array_4 = P_0.array_4;
			array_5 = P_0.array_5;
		}

		[CompilerGenerated]
		public void method_1993(out uint[] P_0, out uint[] P_1, out uint[] P_2, out uint[] P_3, out uint[] P_4, out uint[] P_5, out uint[] P_6)
		{
			P_0 = method_1977();
			P_1 = method_1979();
			P_2 = method_1981();
			P_3 = method_1983();
			P_4 = method_1985();
			P_5 = method_1987();
			P_6 = method_1989();
		}
	}

	[CompilerGenerated]
	private static class Class770
	{
		public static Class868.Delegate2 delegate2;

		public static Class868.Delegate2 delegate2_0;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class771
	{
		public static readonly Class771 class771 = new Class771();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static Action action;

		internal bool method_1994()
		{
			return @bool;
		}

		internal System.Windows.Size method_1995()
		{
			(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
			(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
			double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_177());
			var (num2, num3) = smethod_3641();
			return new System.Windows.Size((double)num2 * num, (double)num3 * num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_1996()
		{
			return (Anchor: HudAnchor.Left, X: 10.0, Y: 80.0);
		}

		internal void method_1997()
		{
			if (@bool)
			{
				smethod_3644();
			}
		}
	}

	private static volatile bool @bool;

	private static bool bool_0 = true;

	private static bool bool_1 = true;

	private static bool bool_2;

	private static bool bool_3 = true;

	private static Enum34 enum34 = Enum34.enum34;

	private static Class259.Enum11 enum11;

	private const Enum35 enum35 = Enum35.enum35;

	private static Enum36 enum36 = Enum36.enum36;

	private static float @float = 0.45f;

	private static float float_0 = 3f;

	private static float float_1 = 1f;

	private static float float_2 = 12f;

	private const float float_3 = 2f;

	private static bool bool_4;

	private const string @string = "keystrokes";

	private const float float_4 = 26f;

	private const float float_5 = 0.6f;

	private const long @long = 1000L;

	private static readonly Class769 class769 = new Class769(new uint[1] { 87u }, new uint[1] { 65u }, new uint[1] { 83u }, new uint[1] { 68u }, new uint[1] { 32u }, new uint[3] { 16u, 160u, 161u }, new uint[3] { 17u, 162u, 163u });

	private static volatile Class769 class769_0 = class769;

	private static bool bool_5;

	private static readonly bool[] array = new bool[256];

	private static volatile bool bool_6;

	private static volatile bool bool_7;

	private static readonly Queue<long> queue_1 = new Queue<long>();

	private static readonly Queue<long> queue_1_0 = new Queue<long>();

	private static readonly object @object = new object();

	private const int @int = 0;

	private const int int_0 = 1;

	private const int int_1 = 2;

	private const int int_2 = 3;

	private const int int_3 = 4;

	private const int int_4 = 5;

	private const int int_5 = 6;

	private const int int_6 = 7;

	private const int int_7 = 8;

	private static readonly float[] array_0 = new float[9];

	private static long long_0;

	private static IDisposable? iDisposable;

	private static IDisposable? iDisposable_0;

	private const ulong @ulong = 8uL;

	private static bool bool_8;

	private static long long_1;

	private const int int_8 = 513;

	private const int int_9 = 514;

	private const int int_10 = 516;

	private const int int_11 = 517;

	private const int int_12 = 523;

	private const int int_13 = 524;

	[SpecialName]
	public static bool smethod_3639()
	{
		return @bool;
	}

	public static void smethod_3640()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_177(),
			Name = StringDecryptor.Decode_1311(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
				(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
				double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_177());
				var (num2, num3) = smethod_3641();
				return new System.Windows.Size((double)num2 * num, (double)num3 * num);
			},
			GetDefault = () => (Anchor: HudAnchor.Left, X: 10.0, Y: 80.0)
		});
	}

	private static (float W, float H) smethod_3641()
	{
		float num = 2f;
		float num2 = 52f + num;
		if (bool_0)
		{
			num2 += num + 26f;
		}
		if (bool_2)
		{
			num2 += num + 15.6f;
		}
		if (bool_1)
		{
			num2 += num + 13f;
		}
		return (W: 78f + 2f * num, H: num2);
	}

	public static bool smethod_3642(bool P_0, Class772 P_1)
	{
		bool_0 = P_1.property_353;
		bool_1 = P_1.property_355;
		bool_2 = P_1.property_356;
		enum34 = ((P_1.property_352 == StringDecryptor.Decode_1902()) ? Enum34.enum34_0 : Enum34.enum34);
		bool_3 = P_1.property_354;
		enum11 = Class259.smethod_1405(P_1.property_357);
		string property_ = P_1.property_363;
		Enum36 @enum = ((property_ == StringDecryptor.Decode_1903()) ? Enum36.enum36_0 : ((property_ == StringDecryptor.Decode_1904()) ? Enum36.enum36_1 : Enum36.enum36));
		enum36 = @enum;
		@float = Math.Clamp((float)P_1.property_359, 0f, 1f);
		float_0 = Math.Clamp((float)P_1.property_360, 0f, 13f);
		bool_4 = P_1.property_361;
		float_1 = Math.Clamp((float)P_1.property_362, 0.25f, 4f);
		float_2 = Math.Clamp((float)P_1.property_364, 1f, 60f);
		smethod_3644();
		return smethod_3643(P_0);
	}

	public static bool smethod_3643(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			smethod_3644();
			smethod_3658();
			Class532.smethod_2389(StringDecryptor.Decode_1311(), true);
			Class532.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			smethod_3659();
			Class532.smethod_2389(StringDecryptor.Decode_1311(), false);
			Class532.smethod_2391();
		}
		Class988.smethod_4625().method_2471(StringDecryptor.Decode_1311(), P_0);
		return true;
	}

	private static void smethod_3644()
	{
		if (!bool_5)
		{
			bool_5 = true;
			Class887.smethod_4170(delegate
			{
				if (@bool)
				{
					smethod_3644();
				}
			});
		}
		try
		{
			Class887.Class888 @class = Class887.smethod_4182();
			class769_0 = new Class769(@class.method_2166(), @class.method_2170(), @class.method_2168(), @class.method_2172(), @class.method_2174(), @class.method_2176(), @class.method_2178());
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_1905(), 155, StringDecryptor.Decode_1906());
			class769_0 = class769;
		}
	}

	private static bool smethod_3645(uint[] P_0)
	{
		foreach (uint num in P_0)
		{
			if (num < 256 && array[num])
			{
				return true;
			}
		}
		return false;
	}

	private static string smethod_3646(string P_0, uint[] P_1)
	{
		if (P_1.Length == 0)
		{
			return P_0;
		}
		return smethod_3649(P_1[0]);
	}

	private static string smethod_3647(string P_0, uint[] P_1)
	{
		if (enum34 != Enum34.enum34_0)
		{
			return smethod_3646(P_0, P_1);
		}
		return P_0;
	}

	private static bool smethod_3648(long P_0)
	{
		if (P_0 - long_1 < 50)
		{
			return bool_8;
		}
		long_1 = P_0;
		try
		{
			ulong? num = Class665.smethod_3167();
			int num2;
			if (num.HasValue)
			{
				ulong valueOrDefault = num.GetValueOrDefault();
				num2 = (((valueOrDefault & 8) != 0) ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
			bool_8 = (byte)num2 != 0;
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_1905(), 180, StringDecryptor.Decode_1907());
			bool_8 = false;
		}
		return bool_8;
	}

	private static string smethod_3649(uint P_0)
	{
		switch (P_0)
		{
		case 48u:
		case 49u:
		case 50u:
		case 51u:
		case 52u:
		case 53u:
		case 54u:
		case 55u:
		case 56u:
		case 57u:
		case 65u:
		case 66u:
		case 67u:
		case 68u:
		case 69u:
		case 70u:
		case 71u:
		case 72u:
		case 73u:
		case 74u:
		case 75u:
		case 76u:
		case 77u:
		case 78u:
		case 79u:
		case 80u:
		case 81u:
		case 82u:
		case 83u:
		case 84u:
		case 85u:
		case 86u:
		case 87u:
		case 88u:
		case 89u:
		case 90u:
			return ((char)P_0).ToString();
		case 112u:
		case 113u:
		case 114u:
		case 115u:
		case 116u:
		case 117u:
		case 118u:
		case 119u:
		case 120u:
		case 121u:
		case 122u:
		case 123u:
		case 124u:
		case 125u:
		case 126u:
		case 127u:
		case 128u:
		case 129u:
		case 130u:
		case 131u:
		case 132u:
		case 133u:
		case 134u:
		case 135u:
			return StringDecryptor.Decode_1908() + (P_0 - 111);
		case 32u:
			return StringDecryptor.Decode_1909();
		case 16u:
		case 160u:
		case 161u:
			return StringDecryptor.Decode_1910();
		case 17u:
		case 162u:
		case 163u:
			return StringDecryptor.Decode_1911();
		case 18u:
		case 164u:
		case 165u:
			return StringDecryptor.Decode_1912();
		case 9u:
			return StringDecryptor.Decode_1913();
		case 20u:
			return StringDecryptor.Decode_1914();
		case 13u:
			return StringDecryptor.Decode_1915();
		case 37u:
			return StringDecryptor.Decode_1916();
		case 38u:
			return StringDecryptor.Decode_1917();
		case 39u:
			return StringDecryptor.Decode_1918();
		case 40u:
			return StringDecryptor.Decode_1919();
		case 96u:
		case 97u:
		case 98u:
		case 99u:
		case 100u:
		case 101u:
		case 102u:
		case 103u:
		case 104u:
		case 105u:
			return StringDecryptor.Decode_1920() + (P_0 - 96);
		default:
			return StringDecryptor.Decode_484() + P_0;
		}
	}

	private static int smethod_3650(Queue<long> P_0, long P_1)
	{
		lock (@object)
		{
			while (P_0.Count > 0 && P_1 - P_0.Peek() > 1000)
			{
				P_0.Dequeue();
			}
			return P_0.Count;
		}
	}

	public static void smethod_3651(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
		float num = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num2 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		float num3 = (float)(HudLayout.ResScale(num2) * HudLayout.GetScale(StringDecryptor.Decode_177()));
		long timestamp = Stopwatch.GetTimestamp();
		float num4 = ((long_0 == 0L) ? 0f : ((float)Math.Min(0.1, (double)(timestamp - long_0) / (double)Stopwatch.Frequency)));
		long_0 = timestamp;
		(float W, float H) tuple3 = smethod_3641();
		float item = tuple3.W;
		float item2 = tuple3.H;
		Point point = HudLayout.TopLeft(StringDecryptor.Decode_177(), num, num2, new System.Windows.Size(item * num3, item2 * num3));
		float num5 = (float)point.X;
		float num6 = (float)point.Y;
		float num7 = 26f * num3;
		float num8 = 2f * num3;
		float num9 = float_0 * num3;
		float num10 = 3f * num7 + 2f * num8;
		float num11 = num7 * 0.6f;
		long tickCount = Environment.TickCount64;
		Class769 @class = class769_0;
		smethod_3657(P_0, 0, smethod_3645(@class.method_1977()), smethod_3647(StringDecryptor.Decode_1917(), @class.method_1977()), num5 + num7 + num8, num6, num7, num7, num9, 12f * num3, num3, num4);
		float num12 = num6 + num7 + num8;
		smethod_3657(P_0, 1, smethod_3645(@class.method_1979()), smethod_3647(StringDecryptor.Decode_1916(), @class.method_1979()), num5, num12, num7, num7, num9, 12f * num3, num3, num4);
		smethod_3657(P_0, 2, smethod_3645(@class.method_1981()), smethod_3647(StringDecryptor.Decode_1919(), @class.method_1981()), num5 + num7 + num8, num12, num7, num7, num9, 12f * num3, num3, num4);
		smethod_3657(P_0, 3, smethod_3645(@class.method_1983()), smethod_3647(StringDecryptor.Decode_1918(), @class.method_1983()), num5 + 2f * (num7 + num8), num12, num7, num7, num9, 12f * num3, num3, num4);
		num12 += num7 + num8;
		int value = smethod_3650(queue_1, tickCount);
		int value2 = smethod_3650(queue_1_0, tickCount);
		if (bool_0)
		{
			float num13 = (num10 - num8) / 2f;
			bool flag = bool_3;
			bool num14 = bool_6;
			string text;
			if (!flag)
			{
				text = StringDecryptor.Decode_1921();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1922());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1195());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			smethod_3657(P_0, 4, num14, text, num5, num12, num13, num7, num9, (flag ? 8.5f : 10f) * num3, num3, num4);
			bool num15 = bool_7;
			string text2;
			if (!flag)
			{
				text2 = StringDecryptor.Decode_1923();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1924());
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1195());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			smethod_3657(P_0, 5, num15, text2, num5 + num13 + num8, num12, num13, num7, num9, (flag ? 8.5f : 10f) * num3, num3, num4);
			num12 += num7 + num8;
		}
		if (bool_2)
		{
			float num16 = (num10 - num8) / 2f;
			smethod_3657(P_0, 7, smethod_3645(@class.method_1987()), smethod_3646(StringDecryptor.Decode_1925(), @class.method_1987()), num5, num12, num16, num11, num9, 8.5f * num3, num3, num4);
			smethod_3657(P_0, 8, smethod_3645(@class.method_1989()) || smethod_3648(tickCount), smethod_3646(StringDecryptor.Decode_26(), @class.method_1989()), num5 + num16 + num8, num12, num16, num11, num9, 8.5f * num3, num3, num4);
			num12 += num11 + num8;
		}
		if (bool_1)
		{
			float num17 = num7 * 0.5f;
			string text3 = ((@class.method_1985().Length != 0 && @class.method_1985()[0] != 32) ? smethod_3649(@class.method_1985()[0]) : StringDecryptor.Decode_0());
			smethod_3657(P_0, 6, smethod_3645(@class.method_1985()), text3, num5, num12, num10, num17, num9, 8.5f * num3, num3, num4);
			if (text3.Length == 0)
			{
				float num18 = num7 * 1.2f;
				float x = num5 + (num10 - num18) / 2f;
				float y = num12 + num17 / 2f - 0.75f * num3;
				P_0.FillRectangle(x, y, num18, Math.Max(1f, 1.5f * num3), smethod_3656(6, array_0[6]));
			}
			num12 += num17 + num8;
		}
	}

	private static Color4 smethod_3652(System.Windows.Media.Color P_0, float P_1)
	{
		return new Color4((float)(int)P_0.R / 255f, (float)(int)P_0.G / 255f, (float)(int)P_0.B / 255f, P_1);
	}

	private static Color4 smethod_3653(int P_0, float P_1)
	{
		return smethod_3652(Class259.smethod_1406(enum11, (double)P_0 * 0.05, (double)P_0 * 0.07, Class772.smethod_3663().property_358), P_1);
	}

	private static Color4 smethod_3654(Color4 P_0, Color4 P_1, float P_2)
	{
		return new Color4(P_0.R + (P_1.R - P_0.R) * P_2, P_0.G + (P_1.G - P_0.G) * P_2, P_0.B + (P_1.B - P_0.B) * P_2, P_0.A + (P_1.A - P_0.A) * P_2);
	}

	private static Color4 smethod_3655(Color4 P_0)
	{
		if (!(0.299f * P_0.R + 0.587f * P_0.G + 0.114f * P_0.B > 0.55f))
		{
			return new Color4(1f, 1f, 1f);
		}
		return new Color4(0f, 0f, 0f);
	}

	private static Color4 smethod_3656(int P_0, float P_1)
	{
		Color4 color = smethod_3653(P_0, 1f);
		float num = ((enum36 == Enum36.enum36_1) ? Math.Clamp((P_1 - 0.6f) / 0.4f, 0f, 1f) : P_1);
		return smethod_3654(new Color4(1f, 1f, 1f), smethod_3655(color), num);
	}

	private static void smethod_3657(DirectRenderContext P_0, int P_1, bool P_2, string P_3, float P_4, float P_5, float P_6, float P_7, float P_8, float P_9, float P_10, float P_11)
	{
		array_0[P_1] = Math.Clamp(array_0[P_1] + (float)(P_2 ? 1 : (-1)) * float_2 * P_11, 0f, 1f);
		float num = array_0[P_1];
		Color4 color = new Color4(0f, 0f, 0f, @float);
		Color4 color2 = smethod_3653(P_1, 0.85f);
		if (enum36 == Enum36.enum36_0 && num > 0f)
		{
			float num2 = 0.08f * num;
			float num3 = P_6 * num2 / 2f;
			float num4 = P_7 * num2 / 2f;
			P_4 += num3;
			P_5 += num4;
			P_6 -= 2f * num3;
			P_7 -= 2f * num4;
			P_8 *= 1f - num2;
		}
		float num5 = Math.Min(P_8, Math.Min(P_6, P_7) / 2f);
		if (enum36 == Enum36.enum36_1)
		{
			P_0.FillRoundedRectangle(P_4, P_5, P_6, P_7, num5, num5, color);
			if (num > 0f)
			{
				float num6 = P_6 * num;
				float num7 = P_7 * num;
				float num8 = Math.Min(num5, Math.Min(num6, num7) / 2f);
				P_0.FillRoundedRectangle(P_4 + (P_6 - num6) / 2f, P_5 + (P_7 - num7) / 2f, num6, num7, num8, num8, color2);
			}
		}
		else
		{
			P_0.FillRoundedRectangle(P_4, P_5, P_6, P_7, num5, num5, smethod_3654(color, color2, num));
		}
		if (bool_4)
		{
			float num9 = float_1 * P_10;
			float num10 = num9 / 2f;
			float num11 = Math.Max(0f, num5 - num10);
			P_0.DrawRoundedRectangle(P_4 + num10, P_5 + num10, P_6 - num9, P_7 - num9, num11, num11, smethod_3653(P_1, 0.5f + 0.5f * num), num9);
		}
		if (P_3.Length != 0)
		{
			string[] array = P_3.Split('\n');
			float num12 = 0f;
			(float, float)[] array2 = new(float, float)[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = P_0.MeasureText(array[i], P_9);
				num12 += array2[i].Item2;
			}
			float num13 = P_5 + (P_7 - num12) / 2f;
			Color4 color3 = smethod_3656(P_1, num);
			for (int j = 0; j < array.Length; j++)
			{
				P_0.DrawText(array[j], P_4 + (P_6 - array2[j].Item1) / 2f, num13, color3, P_9);
				num13 += array2[j].Item2;
			}
		}
	}

	private static void smethod_3658()
	{
		if (iDisposable == null)
		{
			Array.Clear(array);
			bool_6 = (bool_7 = false);
			lock (@object)
			{
				queue_1.Clear();
				queue_1_0.Clear();
			}
			iDisposable = Class868.smethod_4066(StringDecryptor.Decode_1311(), 1000, smethod_3660);
			iDisposable_0 = Class868.smethod_4067(StringDecryptor.Decode_1311(), 1000, smethod_3661);
		}
	}

	private static void smethod_3659()
	{
		if (iDisposable != null)
		{
			iDisposable.Dispose();
			iDisposable_0?.Dispose();
			iDisposable = (iDisposable_0 = null);
		}
	}

	private static bool smethod_3660(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			Class937.Struct394 @struct = Marshal.PtrToStructure<Class937.Struct394>(P_2);
			if (@struct.nint != 2882343476u)
			{
				uint num = (uint)P_1;
				if ((num == 256 || num == 260) ? true : false)
				{
					array[@struct.@uint & 0xFF] = true;
				}
				else if ((num == 257 || num == 261) ? true : false)
				{
					array[@struct.@uint & 0xFF] = false;
				}
			}
		}
		return false;
	}

	private static bool smethod_3661(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			long tickCount = Environment.TickCount64;
			switch ((int)P_1)
			{
			case 513:
				bool_6 = true;
				lock (@object)
				{
					queue_1.Enqueue(tickCount);
				}
				break;
			case 514:
				bool_6 = false;
				break;
			case 516:
				bool_7 = true;
				lock (@object)
				{
					queue_1_0.Enqueue(tickCount);
				}
				break;
			case 517:
				bool_7 = false;
				break;
			}
		}
		return false;
	}

	internal static void smethod_3662()
	{
		smethod_3642(Class975.smethod_4609(StringDecryptor.Decode_177()), Class772.smethod_3663());
	}
}
