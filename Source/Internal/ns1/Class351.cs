using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns2;
using ns3;
using ns4;
using ns8;

namespace ns1;

internal static class Class351
{
	internal sealed class Class352
	{
		public bool @bool;

		public float @float;

		public float float_0;

		public float float_1;

		public int @int;

		public double @double;

		public double double_0;

		public int int_0 = -1;

		public int int_1 = -1;

		public float float_2;

		public float float_3;

		public float float_4;

		public float float_5;

		public bool bool_0;

		public long @long;

		public long long_0;

		public int int_2;

		public int int_3;

		public long long_1;

		public int int_4;

		public bool bool_1;

		public int int_5;

		public short @short;

		public long long_2;

		public string @string = StringDecryptor.Decode_0();

		public bool bool_2;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class353
	{
		public static readonly Class353 class353 = new Class353();

		public static Predicate<(Struct125 Cell, int K)> predicate_1;

		public static Converter<Struct125, (int X, int Y, int Z)> converter_2;

		public static Converter<Struct125, (int X, int Y, int Z)> converter_2_0;

		public static Func<List<Struct125>, Dictionary<Struct125, Enum48>> func_2;

		internal bool method_1165((Struct125 Cell, int K) n)
		{
			return smethod_1768(n.Cell);
		}

		internal (int X, int Y, int Z) method_1166(Struct125 P_0)
		{
			return (X: P_0.method_1097(), Y: P_0.method_1099(), Z: P_0.method_1101());
		}

		internal Dictionary<Struct125, Enum48> method_1167(List<Struct125> P_0)
		{
			Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary = ClientCore.smethod_434(P_0.ConvertAll((Struct125 @struct) => (X: @struct.method_1097(), Y: @struct.method_1099(), Z: @struct.method_1101())));
			Dictionary<Struct125, Enum48> dictionary2 = new Dictionary<Struct125, Enum48>(dictionary.Count);
			foreach (var (tuple3, tuple4) in dictionary)
			{
				dictionary2[new Struct125(tuple3.Item1, tuple3.Item2, tuple3.Item3)] = Class960.smethod_4567(tuple4.Item1);
			}
			return dictionary2;
		}

		internal (int X, int Y, int Z) method_1168(Struct125 P_0)
		{
			return (X: P_0.method_1097(), Y: P_0.method_1099(), Z: P_0.method_1101());
		}
	}

	[CompilerGenerated]
	internal sealed class Class354
	{
		public CancellationToken cancellationToken;

		internal Task? method_1169()
		{
			return smethod_1748(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class355
	{
		public Struct125 struct125;

		internal bool method_1170((Struct125, int) P_0)
		{
			return P_0.Item1 == struct125;
		}
	}

	[CompilerGenerated]
	internal sealed class Class356
	{
		public HashSet<Struct125> hashSet_1;

		public Class338 class338;

		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		internal bool method_1171(Struct125 P_0)
		{
			if (!hashSet_1.Contains(P_0))
			{
				return smethod_1770(class338, P_0);
			}
			return true;
		}

		internal double method_1172(Struct125 P_0)
		{
			return Math.Abs(((double)P_0.method_1097() + 0.5 - @double) * double_0 - ((double)P_0.method_1101() + 0.5 - double_1) * double_2);
		}

		internal int method_1173(Struct125 P_0, Struct125 P_1)
		{
			return method_1172(P_0).CompareTo(method_1172(P_1));
		}
	}

	internal const int @int = 5;

	internal const long @long = 50L;

	internal const long long_0 = 10L;

	internal const int int_0 = 1;

	internal const int int_1 = 3;

	internal const double @double = 1.62;

	internal const double double_0 = 0.06;

	internal const float @float = 20f;

	internal const float float_0 = 30f;

	internal const float float_1 = 45f;

	internal const long long_1 = 300L;

	internal const long long_2 = 600L;

	internal const int int_2 = 30;

	internal const int int_3 = 20;

	internal const int int_4 = 30;

	internal const float float_2 = 72f;

	internal const float float_3 = 13f;

	internal const float float_4 = 64f;

	internal const float float_5 = 76f;

	internal const double double_1 = 35.0;

	internal const double double_2 = 45.0;

	internal const float float_6 = 6f;

	internal const double double_3 = 0.05;

	internal const int int_5 = 6;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static float float_7;

	internal static bool bool_0 = true;

	internal static bool bool_1 = true;

	internal static bool bool_2;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static readonly Random random = new Random();

	internal static readonly Dictionary<Struct125, long> dictionary_2 = new Dictionary<Struct125, long>();

	internal static long long_3 = -4611686018427387904L;

	internal static (double X, double Z, long Ms)? nullable_1;

	internal static long long_4 = -4611686018427387904L;

	internal static (double X, double Z) valueTuple_2;

	internal static string @string = StringDecryptor.Decode_0();

	internal static int int_6;

	internal const int int_7 = 4;

	internal static volatile bool bool_3;

	internal const float float_8 = 67.5f;

	internal static readonly (int Dx, int Dy, int Dz)[] array = new(int, int, int)[4]
	{
		(1, 0, 0),
		(-1, 0, 0),
		(0, 0, 1),
		(0, 0, -1)
	};

	internal static readonly (int Dx, int Dy, int Dz)[] array_0 = new(int, int, int)[5]
	{
		(1, 0, 0),
		(-1, 0, 0),
		(0, 0, 1),
		(0, 0, -1),
		(0, -1, 0)
	};

	internal static readonly HashSet<Struct125> hashSet_1 = new HashSet<Struct125>();

	internal const double double_4 = 1.5;

	internal const double double_5 = 5.0;

	internal const double double_6 = 0.25;

	[SpecialName]
	public static bool smethod_1742()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_1743()
	{
		return bool_3;
	}

	internal static void smethod_1744(string P_0)
	{
	}

	public static void smethod_1745(int P_0, bool P_1, bool P_2, bool P_3)
	{
		lock (@object)
		{
			float_7 = ((P_0 == 1) ? 180f : 0f);
			bool_1 = P_1;
			bool_0 = P_2;
			bool_2 = P_3;
		}
		if (P_3)
		{
			TimerHelper.smethod_4201();
		}
	}

	public static void smethod_1746()
	{
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1122(), true);
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			Task.Run(() => smethod_1748(cancellationToken));
		}
		smethod_1744(StringDecryptor.Decode_1123());
	}

	public static void smethod_1747()
	{
		lock (@object)
		{
			@bool = false;
			cancellationTokenSource?.Cancel();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1122(), false);
	}

	internal static async Task smethod_1748(CancellationToken P_0)
	{
		Class352 @class = null;
		long num = 0L;
		try
		{
			_ = 5;
			try
			{
				while (!P_0.IsCancellationRequested)
				{
					long tickCount = Environment.TickCount64;
					bool flag = WindowManager.sproperty_12.method_2244() && !ThreadWorker.sproperty_11.method_2210() && !GuiOverlayManager.Instance.OverlayShown;
					if (!flag && @class != null)
					{
						await smethod_1751(@class).ConfigureAwait(continueOnCapturedContext: false);
						@class = null;
					}
					if (@class != null)
					{
						if (!smethod_1754(@class))
						{
							await smethod_1751(@class).ConfigureAwait(continueOnCapturedContext: false);
							@class = null;
						}
						else if (@class.bool_0 && (!smethod_1752(@class) || smethod_1756(@class)))
						{
							await smethod_1751(@class).ConfigureAwait(continueOnCapturedContext: false);
							@class = null;
						}
					}
					if (flag && tickCount >= num)
					{
						num = tickCount + 10;
						try
						{
							@class = await smethod_1749(@class, tickCount, P_0).ConfigureAwait(continueOnCapturedContext: false);
						}
						catch (Exception ex) when (!(ex is OperationCanceledException))
						{
							smethod_1744(StringDecryptor.Decode_3578() + ex.Message);
							if (@class != null)
							{
								await smethod_1751(@class).ConfigureAwait(continueOnCapturedContext: false);
								@class = null;
							}
						}
					}
					bool_3 = @class != null;
					await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex3)
			{
				smethod_1744(StringDecryptor.Decode_1023() + ex3.Message);
			}
		}
		finally
		{
			bool_3 = false;
			if (@class != null)
			{
				await smethod_1751(@class).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static async Task<Class352?> smethod_1749(Class352? P_0, long P_1, CancellationToken P_2)
	{
		Class978.Struct424? @struct = Class978.smethod_4615();
		if (!@struct.HasValue)
		{
			return P_0;
		}
		Class978.Struct424 value = @struct.Value;
		(double, double, long)? tuple = nullable_1;
		int num;
		if (tuple.HasValue)
		{
			(double, double, long) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == value.@double)
			{
				num = ((valueOrDefault.Item2 != value.double_1) ? 1 : 0);
				goto IL_0074;
			}
		}
		num = 1;
		goto IL_0074;
		IL_0074:
		bool flag = (byte)num != 0;
		tuple = nullable_1;
		(double, double, long) valueOrDefault2 = default((double, double, long));
		int num2;
		if (tuple.HasValue)
		{
			valueOrDefault2 = tuple.GetValueOrDefault();
			num2 = 1;
		}
		else
		{
			num2 = 0;
		}
		if (((uint)num2 & (flag ? 1u : 0u)) != 0 && P_1 > valueOrDefault2.Item3)
		{
			double num3 = Math.Max(1.0, Math.Round((double)(P_1 - valueOrDefault2.Item3) / 50.0));
			valueTuple_2 = (X: (value.@double - valueOrDefault2.Item1) / num3, Z: (value.double_1 - valueOrDefault2.Item2) / num3);
		}
		if (flag)
		{
			nullable_1 = (value.@double, value.double_1, P_1);
		}
		if (!value.bool_0 || (value.double_2 == 0.0 && value.double_4 == 0.0))
		{
			ref double reference = ref value.double_2;
			ref double reference2 = ref value.double_4;
			(reference, reference2) = valueTuple_2;
		}
		value.@bool = Class978.smethod_4617(value);
		double num4 = Math.Sqrt(value.double_2 * value.double_2 + value.double_4 * value.double_4);
		(double, double)? tuple3 = null;
		float num5 = (float)(Math.Atan2(0.0 - value.double_2, value.double_4) * 180.0 / Math.PI);
		if (num4 >= 0.06)
		{
			float num6 = 45f + 90f * MathF.Round((num5 - 45f) / 90f);
			if (Math.Abs(AimCalculator.smethod_4269(num5 - num6)) <= ((P_0 == null) ? 30f : 20f))
			{
				double num7 = (double)num6 * Math.PI / 180.0;
				tuple3 = (0.0 - Math.Sin(num7), Math.Cos(num7));
			}
		}
		if (P_0 == null)
		{
			if (num4 < 0.06)
			{
				return null;
			}
			if (!tuple3.HasValue)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3579());
				defaultInterpolatedStringHandler.AppendFormatted(Math.Atan2(0.0 - value.double_2, value.double_4) * 180.0 / Math.PI, StringDecryptor.Decode_1093());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3580());
				smethod_1766(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			(float, float)? tuple4 = smethod_1753();
			if (tuple4.HasValue)
			{
				(float, float) valueOrDefault3 = tuple4.GetValueOrDefault();
				if (!smethod_1762(num5, valueOrDefault3.Item1))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 1);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3581());
					defaultInterpolatedStringHandler.AppendFormatted(AimCalculator.smethod_4269(num5 - valueOrDefault3.Item1), StringDecryptor.Decode_1093());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3582());
					smethod_1766(defaultInterpolatedStringHandler.ToStringAndClear());
					return null;
				}
			}
			if (!value.@bool)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3583());
				defaultInterpolatedStringHandler.AppendFormatted(value.double_0, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3584());
				defaultInterpolatedStringHandler.AppendFormatted(value.double_3, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
				smethod_1766(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			if (value.double_0 - Math.Floor(value.double_0) > 0.05)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3585());
				defaultInterpolatedStringHandler.AppendFormatted(value.double_0, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
				smethod_1766(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			int num8 = Class340.smethod_1703(value.double_0);
			Class338 @class = smethod_1767();
			List<(Struct125, int)> list = smethod_1758(@class, value, num8, tuple3.Value.Item1, tuple3.Value.Item2, num4, 6);
			if (list.Count == 0)
			{
				smethod_1766(StringDecryptor.Decode_3586());
				return null;
			}
			if (list.TrueForAll(((Struct125 Cell, int K) n) => smethod_1768(n.Cell)))
			{
				smethod_1766(StringDecryptor.Decode_3587());
				return null;
			}
			if (smethod_1769(@class, value, num8, tuple3.Value.Item1, tuple3.Value.Item2))
			{
				smethod_1766(StringDecryptor.Decode_3588());
				return null;
			}
			return await smethod_1750(value, num8, tuple3.Value, P_1, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (P_0.bool_0)
		{
			return P_0;
		}
		if (value.double_0 < (double)(P_0.@int + 1) - 0.6)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3589());
			defaultInterpolatedStringHandler.AppendFormatted(value.double_0, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3590());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.@int);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3591());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.@string);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
			P_0.bool_0 = true;
			return P_0;
		}
		if (P_0.@short != 0 && Class879.smethod_4116(P_0.@short))
		{
			smethod_1744(StringDecryptor.Decode_3592());
			P_0.bool_0 = true;
			return P_0;
		}
		if (Class1022.smethod_4740() && !Class1022.smethod_4741())
		{
			smethod_1744(StringDecryptor.Decode_3593());
			P_0.bool_0 = true;
			return P_0;
		}
		if (value.double_0 > (double)(P_0.@int + 1) + 0.05)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3594());
			defaultInterpolatedStringHandler.AppendFormatted(value.double_0, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
			defaultInterpolatedStringHandler.AppendFormatted(value.@bool ? StringDecryptor.Decode_3595() : StringDecryptor.Decode_1101());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3596());
			smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
			P_0.bool_0 = true;
			return P_0;
		}
		string text = StringDecryptor.Decode_0();
		if (!tuple3.HasValue)
		{
			string text2;
			if (!(num4 < 0.06))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3579());
				defaultInterpolatedStringHandler.AppendFormatted(num5, StringDecryptor.Decode_1093());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3597());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = StringDecryptor.Decode_3595();
			}
			text = text2;
		}
		else if (!smethod_1762(num5, P_0.@float))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3598());
			defaultInterpolatedStringHandler.AppendFormatted(AimCalculator.smethod_4269(num5 - P_0.@float), StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3599());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
			tuple3 = null;
		}
		if (tuple3.HasValue)
		{
			(double, double) value2 = tuple3.Value;
			P_0.@double = value2.Item1;
			P_0.double_0 = value2.Item2;
			P_0.long_2 = P_1;
		}
		bool flag2 = tuple3.HasValue || (num4 >= 0.06 && P_1 - P_0.long_2 < 300);
		Class338 class2 = smethod_1767();
		List<(Struct125, int)> list2 = (List<(Struct125, int)>)(flag2 ? ((IList)smethod_1758(class2, value, P_0.@int, P_0.@double, P_0.double_0, num4, 1)) : ((IList)new List<(Struct125, int)>()));
		if (list2.Count > 0)
		{
			P_0.long_0 = P_1;
			await smethod_1759(P_0, value, class2, list2, P_2).ConfigureAwait(continueOnCapturedContext: false);
			return P_0;
		}
		P_0.@string = (flag2 ? StringDecryptor.Decode_3600() : text);
		if (tuple3.HasValue)
		{
			if (smethod_1758(class2, value, P_0.@int, P_0.@double, P_0.double_0, num4, 6).Count > 0)
			{
				P_0.long_0 = P_1;
			}
			else if (P_0.int_2 > 0)
			{
				smethod_1744(StringDecryptor.Decode_3601());
				P_0.bool_0 = true;
				return P_0;
			}
		}
		if (P_1 - P_0.long_0 >= 300)
		{
			P_0.bool_0 = true;
		}
		return P_0;
	}

	internal static async Task<Class352?> smethod_1750(Class978.Struct424 P_0, int P_1, (double X, double Z) diag, long P_3, CancellationToken P_4)
	{
		(float, float)? tuple = smethod_1753();
		if (!tuple.HasValue)
		{
			return null;
		}
		Class352 @class = new Class352
		{
			@int = P_1,
			@double = diag.X,
			double_0 = diag.Z,
			@long = P_3,
			long_0 = P_3,
			@short = Class845.smethod_3960(StringDecryptor.Decode_77(), 32)
		};
		bool flag;
		lock (@object)
		{
			flag = bool_1;
			@class.@bool = bool_2;
		}
		@class.int_0 = Class327.smethod_1689();
		@class.int_1 = Class327.smethod_1688(out var _, out var num2, @class.int_0);
		if (!flag)
		{
			@class.int_1 = ((num2 > 0) ? @class.int_0 : (-1));
		}
		if (@class.int_1 < 0)
		{
			if (P_3 - long_3 > 3000)
			{
				long_3 = P_3;
				smethod_1776(flag ? StringDecryptor.Decode_3563() : StringDecryptor.Decode_3562());
			}
			return null;
		}
		@class.float_2 = (@class.@float = tuple.Value.Item1);
		@class.float_3 = (@class.float_0 = tuple.Value.Item2);
		float num3 = AimCalculator.smethod_4269(tuple.Value.Item1 - smethod_1763(@class));
		lock (@object)
		{
			@class.float_1 = ((num3 < 0f) ? (0f - float_7) : float_7);
		}
		@class.float_4 = smethod_1764(@class);
		@class.float_5 = 72f;
		if (@class.int_1 != @class.int_0)
		{
			try
			{
				await Class327.smethod_1691(@class.int_1, @class.int_0, P_4).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				ClientCore.smethod_630(-1);
				throw;
			}
		}
		int_6 = 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 5);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3564());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Atan2(0.0 - diag.X, diag.Z) * 180.0 / Math.PI, StringDecryptor.Decode_1093());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3565());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3566());
		defaultInterpolatedStringHandler.AppendFormatted(@class.int_1 + 1);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3567());
		defaultInterpolatedStringHandler.AppendFormatted(ClientCore.smethod_823());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
		defaultInterpolatedStringHandler.AppendFormatted(@class.@bool ? StringDecryptor.Decode_309() : StringDecryptor.Decode_308());
		smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
		return @class;
	}

	internal static async Task smethod_1751(Class352 P_0)
	{
		bool flag;
		lock (@object)
		{
			flag = bool_0 && bool_1;
		}
		Class1022.smethod_4746();
		if (smethod_1752(P_0))
		{
			smethod_1757(P_0.@float, P_0.float_0);
		}
		if (P_0.@bool)
		{
			TimerHelper.smethod_4208();
		}
		Class976.smethod_4613();
		MemoryPool.smethod_4015(16);
		try
		{
			if (flag && P_0.int_0 >= 0 && P_0.int_1 >= 0 && P_0.int_0 != P_0.int_1)
			{
				if (!Class327.smethod_1690())
				{
					await Class327.smethod_1691(P_0.int_0, P_0.int_1, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					Class327.smethod_1692(P_0.int_0, P_0.int_1);
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3556(), 393, StringDecryptor.Decode_3557());
		}
		finally
		{
			ClientCore.smethod_630(-1);
		}
		try
		{
			await Task.Delay(300).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
		lock (dictionary_2)
		{
			foreach (Struct125 item in new List<Struct125>(dictionary_2.Keys))
			{
				dictionary_2[item] = 0L;
			}
		}
		smethod_1767();
		lock (dictionary_2)
		{
			dictionary_2.Clear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 4);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3558());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.TickCount64 - P_0.@long);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3486());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.int_2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3559());
		defaultInterpolatedStringHandler.AppendFormatted(int_6);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3560());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.int_3);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3561());
		smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal static bool smethod_1752(Class352 P_0)
	{
		if (!P_0.@bool)
		{
			return P_0.float_1 != 0f;
		}
		return false;
	}

	internal static (float Yaw, float Pitch)? smethod_1753()
	{
		return Class733.sproperty_10 ?? ClientCore.smethod_691();
	}

	internal static bool smethod_1754(Class352 P_0)
	{
		if (P_0.bool_0 && !smethod_1752(P_0))
		{
			return true;
		}
		float num = (float)(1.0 - Math.Exp(-5.0 / ((P_0.bool_2 && !P_0.bool_0) ? 35.0 : 45.0)));
		if (P_0.bool_0)
		{
			P_0.float_4 = P_0.@float;
			P_0.float_5 = P_0.float_0;
		}
		P_0.float_2 = AimCalculator.smethod_4269(P_0.float_2 + AimCalculator.smethod_4269(P_0.float_4 - P_0.float_2) * num);
		P_0.float_3 += (P_0.float_5 - P_0.float_3) * num;
		if (P_0.@bool)
		{
			if (!TimerHelper.smethod_4203(P_0.float_3, P_0.float_2))
			{
				smethod_1776(StringDecryptor.Decode_1124());
				return false;
			}
			(float, float)? tuple = smethod_1753();
			if (tuple.HasValue)
			{
				(float, float) valueOrDefault = tuple.GetValueOrDefault();
				(P_0.@float, P_0.float_0) = valueOrDefault;
			}
			Class1022.smethod_4744(P_0.@float, TimerHelper.smethod_4209() ? P_0.float_2 : P_0.@float, smethod_1763(P_0), 45f);
			return true;
		}
		if (!smethod_1757(P_0.float_2, P_0.float_3))
		{
			smethod_1776(StringDecryptor.Decode_1125());
			return false;
		}
		if (P_0.bool_0)
		{
			Class1022.smethod_4743(P_0.@float, P_0.float_2);
		}
		else
		{
			Class1022.smethod_4744(P_0.@float, P_0.float_2, smethod_1763(P_0), 45f);
		}
		return true;
	}

	internal static async Task smethod_1755(Class352? b, int P_1, CancellationToken P_2)
	{
		if (b == null)
		{
			await Task.Delay(P_1, P_2).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		long num = Environment.TickCount64 + P_1;
		while (Environment.TickCount64 < num && !Class327.smethod_1690())
		{
			smethod_1754(b);
			await Task.Delay(5, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static bool smethod_1756(Class352 P_0, float P_1 = 6f)
	{
		if (Math.Abs(P_0.float_5 - P_0.float_3) <= P_1)
		{
			return Math.Abs(AimCalculator.smethod_4269(P_0.float_4 - P_0.float_2)) <= P_1;
		}
		return false;
	}

	internal static bool smethod_1757(float P_0, float P_1)
	{
		float num = AimCalculator.smethod_4260((float)(Math.PI - (double)P_0 * (Math.PI / 180.0)));
		float num2 = (float)((double)(0f - Math.Clamp(P_1, -89.5f, 89.5f)) * (Math.PI / 180.0));
		return ClientCore.smethod_412(num, num2);
	}

	internal static List<(Struct125 Cell, int K)> smethod_1758(Class338 P_0, Class978.Struct424 P_1, int P_2, double P_3, double P_4, double P_5, int P_6)
	{
		double num = Math.Max(0.06, P_5);
		List<(Struct125, int)> list = new List<(Struct125, int)>();
		for (int i = 0; i <= P_6; i++)
		{
			double d = P_1.@double + P_3 * num * (double)i;
			double d2 = P_1.double_1 + P_4 * num * (double)i;
			Struct125 struct125 = new Struct125((int)Math.Floor(d), P_2, (int)Math.Floor(d2));
			if (!smethod_1770(P_0, struct125) && smethod_1771(P_0, struct125) && !list.Exists(((Struct125, int) tuple) => tuple.Item1 == struct125))
			{
				list.Add((struct125, i));
			}
		}
		return list;
	}

	internal static async Task smethod_1759(Class352 P_0, Class978.Struct424 P_1, Class338 P_2, List<(Struct125 Cell, int K)> need, CancellationToken P_4)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - P_0.long_1 >= 50)
		{
			if (P_0.bool_1)
			{
				P_0.int_3++;
			}
			P_0.long_1 = tickCount;
			P_0.int_4 = 0;
			P_0.bool_1 = false;
		}
		double num = P_1.@double;
		double num2 = P_1.double_0 + 1.62;
		double num3 = P_1.double_1;
		HashSet<Struct125> hashSet = new HashSet<Struct125>();
		int num4 = P_0.int_4;
		foreach (var item6 in need)
		{
			Struct125 item = item6.Cell;
			if (hashSet.Contains(item) || num4 >= 3)
			{
				continue;
			}
			List<(Struct125, Struct125)> list = smethod_1773(P_2, hashSet, item, num, num2, num3, P_0.@double, P_0.double_0, P_1.@double, P_1.double_1);
			if (list == null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3568());
				defaultInterpolatedStringHandler.AppendFormatted(num, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(num3, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
				P_0.@string = defaultInterpolatedStringHandler.ToStringAndClear();
				continue;
			}
			foreach (var (@struct, struct2) in list)
			{
				if (num4 >= 3)
				{
					break;
				}
				(double, double, double, int) tuple2 = smethod_1774(struct2, @struct);
				double item2 = tuple2.Item1;
				double item3 = tuple2.Item2;
				double item4 = tuple2.Item3;
				int item5 = tuple2.Item4;
				float num5 = smethod_1764(P_0);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				if (!P_0.bool_2)
				{
					P_0.float_5 = 72f;
					P_0.float_4 = num5;
					if (!smethod_1756(P_0, 12f))
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3569());
						defaultInterpolatedStringHandler.AppendFormatted(P_0.float_2, StringDecryptor.Decode_1093());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3538());
						defaultInterpolatedStringHandler.AppendFormatted(P_0.float_4, StringDecryptor.Decode_1093());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
						P_0.@string = defaultInterpolatedStringHandler.ToStringAndClear();
						return;
					}
					P_0.bool_2 = true;
				}
				if (P_0.float_1 == 0f)
				{
					P_0.float_4 = smethod_1761(num5, @struct.method_1097() - struct2.method_1097(), @struct.method_1101() - struct2.method_1101());
					P_0.float_5 = Math.Clamp(Class340.smethod_1730(num, num2, num3, item2, item3, item4).Pitch, 64f, 76f);
				}
				else
				{
					P_0.float_4 = num5;
					P_0.float_5 = 72f;
				}
				if (!(await smethod_1765(P_0, P_4).ConfigureAwait(continueOnCapturedContext: false)))
				{
					return;
				}
				if (!(await smethod_1775(P_0, struct2, item5, item2, item3, item4, P_0.int_5 < 4 && Class17.smethod_62(StringDecryptor.Decode_1122()), P_4).ConfigureAwait(continueOnCapturedContext: false)))
				{
					break;
				}
				hashSet.Add(@struct);
				if (P_0.float_1 == 0f)
				{
					int num6 = Math.Sign(P_0.@double);
					int num7 = Math.Sign(P_0.double_0);
					bool flag = @struct.method_1097() != struct2.method_1097();
					P_0.float_4 = smethod_1761(num5, (!flag) ? num6 : 0, flag ? num7 : 0);
				}
				if (P_0.int_5 < 4 && Class17.smethod_62(StringDecryptor.Decode_1122()))
				{
					P_0.int_5++;
					(float, float)? tuple3 = ClientCore.smethod_692();
					(float, float)? tuple4 = ClientCore.smethod_693();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 13);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3570());
					defaultInterpolatedStringHandler.AppendFormatted(@struct);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3571());
					defaultInterpolatedStringHandler.AppendFormatted(struct2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1083());
					defaultInterpolatedStringHandler.AppendFormatted(item5);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3572());
					defaultInterpolatedStringHandler.AppendFormatted(P_0.float_2, StringDecryptor.Decode_1093());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
					defaultInterpolatedStringHandler.AppendFormatted(P_0.float_3, StringDecryptor.Decode_1093());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3538());
					defaultInterpolatedStringHandler.AppendFormatted(P_0.float_4, StringDecryptor.Decode_1093());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
					defaultInterpolatedStringHandler.AppendFormatted(P_0.float_5, StringDecryptor.Decode_1093());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3573());
					string value;
					if (tuple3.HasValue)
					{
						(float, float) valueOrDefault = tuple3.GetValueOrDefault();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.Item1, StringDecryptor.Decode_1093());
						defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_487());
						defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.Item2, StringDecryptor.Decode_1093());
						value = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					else
					{
						value = StringDecryptor.Decode_449();
					}
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3574());
					string value2;
					if (tuple4.HasValue)
					{
						(float, float) valueOrDefault2 = tuple4.GetValueOrDefault();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2.Item1, StringDecryptor.Decode_1093());
						defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_487());
						defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2.Item2, StringDecryptor.Decode_1093());
						value2 = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					else
					{
						value2 = StringDecryptor.Decode_449();
					}
					defaultInterpolatedStringHandler.AppendFormatted(value2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3575());
					defaultInterpolatedStringHandler.AppendFormatted(ClientCore.smethod_823());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3576());
					defaultInterpolatedStringHandler.AppendFormatted(num, StringDecryptor.Decode_1013());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
					defaultInterpolatedStringHandler.AppendFormatted(num2, StringDecryptor.Decode_1013());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
					defaultInterpolatedStringHandler.AppendFormatted(num3, StringDecryptor.Decode_1013());
					smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				lock (dictionary_2)
				{
					dictionary_2[@struct] = Environment.TickCount64 + 600;
				}
				lock (hashSet_1)
				{
					if (hashSet_1.Count > 2048)
					{
						hashSet_1.Clear();
					}
					hashSet_1.Add(@struct);
				}
				P_0.int_2++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1095());
				defaultInterpolatedStringHandler.AppendFormatted(@struct);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendFormatted(Environment.TickCount64 - P_0.@long);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3577());
				P_0.@string = defaultInterpolatedStringHandler.ToStringAndClear();
				num4++;
			}
		}
		P_0.int_4 = num4;
		double num8 = ((P_1.double_8 > 0.0) ? P_1.double_8 : 0.3);
		bool flag2 = false;
		for (int i = (int)Math.Floor(P_1.@double - num8 + 0.001); i <= (int)Math.Floor(P_1.@double + num8 - 0.001); i++)
		{
			if (flag2)
			{
				break;
			}
			for (int j = (int)Math.Floor(P_1.double_1 - num8 + 0.001); j <= (int)Math.Floor(P_1.double_1 + num8 - 0.001); j++)
			{
				if (flag2)
				{
					break;
				}
				Struct125 struct3 = new Struct125(i, P_0.@int, j);
				flag2 = hashSet.Contains(struct3) || smethod_1770(P_2, struct3);
			}
		}
		if (!flag2)
		{
			P_0.bool_1 = true;
		}
	}

	internal static float smethod_1760(Class352 P_0)
	{
		return (float)(Math.Atan2(P_0.@double, 0.0 - P_0.double_0) * 180.0 / Math.PI);
	}

	internal static float smethod_1761(float P_0, int P_1, int P_2)
	{
		if (P_1 == 0 && P_2 == 0)
		{
			return P_0;
		}
		float value = AimCalculator.smethod_4269((float)(Math.Atan2(-P_1, P_2) * 180.0 / Math.PI) - P_0);
		if (Math.Abs(value) < 1f)
		{
			return P_0;
		}
		return AimCalculator.smethod_4269(P_0 + (float)Math.Sign(value) * 13f);
	}

	internal static bool smethod_1762(float P_0, float P_1)
	{
		return Math.Abs(AimCalculator.smethod_4269(P_0 - P_1)) <= 67.5f;
	}

	internal static float smethod_1763(Class352 P_0)
	{
		return (float)(Math.Atan2(0.0 - P_0.@double, P_0.double_0) * 180.0 / Math.PI);
	}

	internal static float smethod_1764(Class352 P_0)
	{
		return AimCalculator.smethod_4269(smethod_1763(P_0) + P_0.float_1);
	}

	internal static async Task<bool> smethod_1765(Class352 P_0, CancellationToken P_1)
	{
		int num = Class327.smethod_1689();
		int num3;
		int num4;
		int num2 = Class327.smethod_1688(out num3, out num4, num);
		if (num4 > 0)
		{
			P_0.int_1 = default!;
			return true;
		}
		bool flag;
		lock (@object)
		{
			flag = bool_1;
		}
		if (num2 < 0 || !flag)
		{
			long tickCount = Environment.TickCount64;
			if (tickCount - long_3 > 3000)
			{
				long_3 = tickCount;
				smethod_1776(flag ? StringDecryptor.Decode_3563() : StringDecryptor.Decode_3562());
			}
			return false;
		}
		await Class327.smethod_1691(num2, num, P_1).ConfigureAwait(continueOnCapturedContext: false);
		await Task.Delay(30, P_1).ConfigureAwait(continueOnCapturedContext: false);
		P_0.int_1 = num2;
		return true;
	}

	internal static void smethod_1766(string P_0)
	{
		if (Class17.smethod_62(StringDecryptor.Decode_1122()))
		{
			long tickCount = Environment.TickCount64;
			if ((!(P_0 == @string) || tickCount - long_4 >= 2000) && tickCount - long_4 >= 500)
			{
				@string = P_0;
				long_4 = tickCount;
			}
		}
	}

	internal static Class338 smethod_1767()
	{
		Dictionary<Struct125, Enum48> dictionary = new Dictionary<Struct125, Enum48>();
		long tickCount = Environment.TickCount64;
		lock (dictionary_2)
		{
			List<Struct125> list = new List<Struct125>();
			foreach (var (struct2, num2) in dictionary_2)
			{
				if (tickCount > num2)
				{
					list.Add(struct2);
				}
				else
				{
					dictionary[struct2] = Enum48.enum48_0 | Enum48.enum48_2 | Enum48.enum48_3;
				}
			}
			foreach (Struct125 item in list)
			{
				dictionary_2.Remove(item);
			}
			if (list.Count > 0)
			{
				Dictionary<(int, int, int), (string, ulong)> dictionary2 = ClientCore.smethod_434(list.ConvertAll((Struct125 P_0) => (X: P_0.method_1097(), Y: P_0.method_1099(), Z: P_0.method_1101())), true);
				foreach (Struct125 item2 in list)
				{
					if (!dictionary2.TryGetValue((item2.method_1097(), item2.method_1099(), item2.method_1101()), out var value) || (Class960.smethod_4567(value.Item1) & Enum48.enum48_2) == 0)
					{
						int_6++;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1126());
						defaultInterpolatedStringHandler.AppendFormatted(item2);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1127());
						smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
		}
		return new Class338(delegate(List<Struct125> P_0)
		{
			Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary3 = ClientCore.smethod_434(P_0.ConvertAll((Struct125 struct3) => (X: struct3.method_1097(), Y: struct3.method_1099(), Z: struct3.method_1101())));
			Dictionary<Struct125, Enum48> dictionary4 = new Dictionary<Struct125, Enum48>(dictionary3.Count);
			foreach (var (tuple3, tuple4) in dictionary3)
			{
				dictionary4[new Struct125(tuple3.Item1, tuple3.Item2, tuple3.Item3)] = Class960.smethod_4567(tuple4.Item1);
			}
			return dictionary4;
		}, dictionary);
	}

	internal static bool smethod_1768(Struct125 P_0)
	{
		lock (hashSet_1)
		{
			return (hashSet_1.Contains(P_0.method_1103(1, 0, 0)) || hashSet_1.Contains(P_0.method_1103(-1, 0, 0))) && (hashSet_1.Contains(P_0.method_1103(0, 0, 1)) || hashSet_1.Contains(P_0.method_1103(0, 0, -1)));
		}
	}

	internal static bool smethod_1769(Class338 P_0, Class978.Struct424 P_1, int P_2, double P_3, double P_4)
	{
		double num = -1.0;
		for (double num2 = 0.0; num2 <= 5.0; num2 += 0.25)
		{
			Struct125 @struct = new Struct125((int)Math.Floor(P_1.@double + P_3 * num2), P_2, (int)Math.Floor(P_1.double_1 + P_4 * num2));
			bool flag = smethod_1770(P_0, @struct);
			if (num < 0.0)
			{
				if (!flag)
				{
					num = num2;
				}
			}
			else if (flag)
			{
				return num2 - num <= 1.5;
			}
		}
		return false;
	}

	internal static bool smethod_1770(Class338 P_0, Struct125 P_1)
	{
		return (P_0.method_1124(P_1) & Enum48.enum48_2) != 0;
	}

	internal static bool smethod_1771(Class338 P_0, Struct125 P_1)
	{
		return (P_0.method_1124(P_1) & Enum48.enum48_1) != 0;
	}

	internal static bool smethod_1772(Struct125 P_0, Struct125 P_1, double P_2, double P_3, double P_4)
	{
		int num = P_1.method_1097() - P_0.method_1097();
		int num2 = P_1.method_1099() - P_0.method_1099();
		int num3 = P_1.method_1101() - P_0.method_1101();
		if (num <= 0)
		{
			if (num >= 0)
			{
				if (num3 <= 0)
				{
					if (num3 >= 0)
					{
						if (num2 > 0)
						{
							return P_3 > (double)(P_0.method_1099() + 1);
						}
						return false;
					}
					return P_4 < (double)P_0.method_1101();
				}
				return P_4 > (double)(P_0.method_1101() + 1);
			}
			return P_2 < (double)P_0.method_1097();
		}
		return P_2 > (double)(P_0.method_1097() + 1);
	}

	internal static List<(Struct125 Target, Struct125 Support)>? smethod_1773(Class338 P_0, HashSet<Struct125> P_1, Struct125 P_2, double P_3, double P_4, double P_5, double P_6, double P_7, double P_8, double P_9)
	{
		Class356 CS_0024_003C_003E8__locals14 = new Class356();
		CS_0024_003C_003E8__locals14.hashSet_1 = P_1;
		CS_0024_003C_003E8__locals14.class338 = P_0;
		CS_0024_003C_003E8__locals14.@double = P_8;
		CS_0024_003C_003E8__locals14.double_0 = P_7;
		CS_0024_003C_003E8__locals14.double_1 = P_9;
		CS_0024_003C_003E8__locals14.double_2 = P_6;
		(int, int, int)[] array = array_0;
		for (int i = 0; i < array.Length; i++)
		{
			(int, int, int) tuple = array[i];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			Struct125 @struct = P_2.method_1103(-item, -item2, -item3);
			if (CS_0024_003C_003E8__locals14.method_1171(@struct) && smethod_1772(@struct, P_2, P_3, P_4, P_5))
			{
				return new List<(Struct125, Struct125)> { (P_2, @struct) };
			}
		}
		int num = Math.Sign(CS_0024_003C_003E8__locals14.double_2);
		int num2 = Math.Sign(CS_0024_003C_003E8__locals14.double_0);
		List<Struct125> list = new List<Struct125>(2);
		if (num != 0)
		{
			list.Add(P_2.method_1103(-num, 0, 0));
		}
		if (num2 != 0)
		{
			list.Add(P_2.method_1103(0, 0, -num2));
		}
		list.Sort((Struct125 struct3, Struct125 struct4) => CS_0024_003C_003E8__locals14.method_1172(struct3).CompareTo(CS_0024_003C_003E8__locals14.method_1172(struct4)));
		foreach (Struct125 item7 in list)
		{
			if (CS_0024_003C_003E8__locals14.method_1171(item7) || !smethod_1771(CS_0024_003C_003E8__locals14.class338, item7) || !smethod_1772(item7, P_2, P_3, P_4, P_5))
			{
				continue;
			}
			array = array_0;
			for (int i = 0; i < array.Length; i++)
			{
				(int, int, int) tuple2 = array[i];
				int item4 = tuple2.Item1;
				int item5 = tuple2.Item2;
				int item6 = tuple2.Item3;
				Struct125 struct2 = item7.method_1103(-item4, -item5, -item6);
				if (!(struct2 == P_2) && CS_0024_003C_003E8__locals14.method_1171(struct2) && smethod_1772(struct2, item7, P_3, P_4, P_5))
				{
					return new List<(Struct125, Struct125)>
					{
						(item7, struct2),
						(P_2, item7)
					};
				}
			}
		}
		return null;
	}

	internal static (double X, double Y, double Z, int Face) smethod_1774(Struct125 P_0, Struct125 P_1)
	{
		int num = Class340.smethod_1698(P_0, P_1);
		(int Dx, int Dy, int Dz) tuple = Class340.smethod_1699(num);
		int item = tuple.Dx;
		int item2 = tuple.Dy;
		int item3 = tuple.Dz;
		double item4 = ((item != 0) ? ((double)(P_0.method_1097() + ((item > 0) ? 1 : 0)) - (double)item * 0.01) : ((double)P_0.method_1097() + 0.5 + smethod_1778()));
		double item5 = ((item2 != 0) ? ((double)(P_0.method_1099() + ((item2 > 0) ? 1 : 0)) - (double)item2 * 0.01) : ((double)P_0.method_1099() + 0.6 + smethod_1778() * 0.8));
		double item6 = ((item3 != 0) ? ((double)(P_0.method_1101() + ((item3 > 0) ? 1 : 0)) - (double)item3 * 0.01) : ((double)P_0.method_1101() + 0.5 + smethod_1778()));
		return (X: item4, Y: item5, Z: item6, Face: num);
	}

	internal static async Task<bool> smethod_1775(Class352? b, Struct125 P_1, int P_2, double P_3, double P_4, double P_5, bool P_6, CancellationToken P_7)
	{
		if (P_2 < 0)
		{
			return false;
		}
		if (!Class976.smethod_4612(P_1.method_1097(), P_1.method_1099(), P_1.method_1101(), P_2, P_3, P_4, P_5, 80))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3552());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1084());
			smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		await smethod_1755(b, 20, P_7).ConfigureAwait(continueOnCapturedContext: false);
		if (P_6)
		{
			Struct75? @struct = ClientCore.smethod_589();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3553());
			string value;
			if (@struct.HasValue)
			{
				Struct75 valueOrDefault = @struct.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(14, 5);
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_3554());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.@int);
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.int_0);
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.int_1);
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.int_2);
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_1083());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.@byte);
				value = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				value = StringDecryptor.Decode_449();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3555());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1083());
			defaultInterpolatedStringHandler.AppendFormatted(P_2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			smethod_1744(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (Class327.smethod_1690())
		{
			Class976.smethod_4613();
			return false;
		}
		MemoryPool.smethod_4015(8);
		try
		{
			await smethod_1755(b, 30, P_7).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			MemoryPool.smethod_4015(16);
		}
		return true;
	}

	internal static void smethod_1776(string P_0)
	{
		NotificationManager.ShowNotification(StringDecryptor.Decode_1128() + P_0, 2.5);
	}

	internal static void smethod_1777()
	{
		Class357 @class = Class357.smethod_1779();
		smethod_1745(@class.property_102, @class.property_103, @class.property_104, @class.property_101 == StringDecryptor.Decode_309());
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1129()))
		{
			smethod_1746();
		}
		else
		{
			smethod_1747();
		}
	}

	[CompilerGenerated]
	internal static double smethod_1778()
	{
		return (random.NextDouble() * 2.0 - 1.0) * 0.2;
	}
}
