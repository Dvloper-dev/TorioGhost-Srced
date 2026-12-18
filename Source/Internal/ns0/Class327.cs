using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns2;
using ns3;
using ns4;
using ns8;

namespace ns0;

internal static class Class327
{
	internal sealed class Class328
	{
		public bool @bool;

		public int @int = -1;

		public int int_0 = -1;

		public long @long = -4611686018427387904L;

		public int int_1 = int.MinValue;

		public int int_2;

		public Class340.Struct130? nullable_1;

		public Struct126? nullable_1_0;

		public int int_3;

		public int int_4 = int.MinValue;

		public long long_0;

		public long long_1;

		public bool bool_0;

		public Class340.Struct131 struct131;

		public int int_5;

		public int int_6;

		public int int_7;

		public int int_8;

		public long long_2;

		public bool bool_1;

		public bool bool_2;

		public bool bool_3;
	}

	internal sealed class Class329
	{
		public Struct125 struct125;

		public double @double;

		public bool @bool;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class330
	{
		public static readonly Class330 class330 = new Class330();

		public static Converter<Struct125, (int X, int Y, int Z)> converter_2;

		public static Func<List<Struct125>, Dictionary<Struct125, Enum48>> func_2;

		internal Dictionary<Struct125, Enum48> method_1088(List<Struct125> P_0)
		{
			Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary = ClientCore.smethod_434(P_0.ConvertAll((Struct125 @struct) => (X: @struct.method_1097(), Y: @struct.method_1099(), Z: @struct.method_1101())));
			Dictionary<Struct125, Enum48> dictionary2 = new Dictionary<Struct125, Enum48>(dictionary.Count);
			foreach (var (tuple3, tuple4) in dictionary)
			{
				dictionary2[new Struct125(tuple3.Item1, tuple3.Item2, tuple3.Item3)] = Class960.smethod_4567(tuple4.Item1);
			}
			foreach (Struct125 item in P_0)
			{
				if (!dictionary2.TryGetValue(item, out var value) || (value & Enum48.enum48_0) == 0)
				{
					list_1_0.Add(item);
				}
			}
			return dictionary2;
		}

		internal (int X, int Y, int Z) method_1089(Struct125 P_0)
		{
			return (X: P_0.method_1097(), Y: P_0.method_1099(), Z: P_0.method_1101());
		}
	}

	[CompilerGenerated]
	internal sealed class Class331
	{
		public Struct126 struct126;

		internal bool method_1090(Class329 P_0)
		{
			return P_0.struct125 == struct126.method_1106();
		}
	}

	[CompilerGenerated]
	internal sealed class Class332
	{
		public short @short;

		internal bool method_1091(Task P_0)
		{
			return MemoryPool.smethod_4017(@short, false);
		}
	}

	[CompilerGenerated]
	internal sealed class Class333
	{
		public int @int;

		public int int_0;

		internal async Task? method_1092()
		{
			long num = Environment.TickCount64 + 30000;
			while (smethod_1690() && Environment.TickCount64 < num)
			{
				await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!smethod_1690() && smethod_1689() == @int)
			{
				await Task.Delay(80).ConfigureAwait(continueOnCapturedContext: false);
				if (!smethod_1690() && smethod_1689() == @int)
				{
					await smethod_1691(int_0, @int, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class334
	{
		public Thread thread;

		public CancellationToken cancellationToken;

		internal void method_1093()
		{
			thread?.Join(2000);
			smethod_1661(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class335
	{
		public short @short;

		internal bool method_1094(Task P_0)
		{
			return MemoryPool.smethod_4017(@short, true);
		}

		internal bool method_1095(Task P_0)
		{
			return MemoryPool.smethod_4017(@short, false);
		}
	}

	[CompilerGenerated]
	internal sealed class Class336
	{
		public short @short;

		internal bool method_1096(Task P_0)
		{
			return MemoryPool.smethod_4017(@short, false);
		}
	}

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static bool bool_0 = true;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static bool bool_4;

	internal static bool bool_5;

	internal static int @int = 16;

	internal const int int_0 = 3;

	public const int int_1 = 64;

	internal const long @long = 50L;

	internal const long long_0 = 80L;

	internal const long long_1 = 250L;

	internal const double @double = 8.0;

	internal const long long_2 = 120L;

	internal const int int_2 = 3;

	internal const int int_3 = 2;

	internal const long long_3 = 50L;

	internal const long long_4 = 25L;

	internal const long long_5 = 250L;

	internal const long long_6 = 1000L;

	internal const long long_7 = 300L;

	internal const long long_8 = 400L;

	internal const long long_9 = 400L;

	internal const int int_4 = 12;

	internal const int int_5 = 5;

	internal const int int_6 = 35;

	internal const int int_7 = 20;

	internal const int int_8 = 10;

	internal const ulong @ulong = 2uL;

	internal const ulong ulong_0 = 8uL;

	internal const ulong ulong_1 = 4294967296uL;

	[CompilerGenerated]
	internal static string @string = StringDecryptor.Decode_0();

	internal static Thread? thread;

	internal const long long_10 = 400L;

	internal static long long_11 = -4611686018427387904L;

	internal static long long_12 = -4611686018427387904L;

	internal const int int_9 = 12;

	internal const int int_10 = 24;

	internal const double double_0 = 0.05;

	internal static long long_13;

	internal static readonly Random random = new Random();

	internal static int? nullable_1;

	internal static double double_1 = double.NegativeInfinity;

	internal static int int_11;

	internal static long long_14 = -4611686018427387904L;

	internal static long long_15 = -4611686018427387904L;

	internal static (double X, double Y, double Z)? nullable_1_0;

	internal static bool bool_6;

	internal const int int_12 = 40;

	internal const double double_2 = 4.0;

	internal static readonly Queue<string> queue_1 = new Queue<string>();

	internal static string CardId = StringDecryptor.Decode_0();

	internal static string string_1 = StringDecryptor.Decode_0();

	internal static bool bool_7;

	internal static int int_13 = -1073741824;

	internal const int int_14 = 6;

	internal static int int_15 = -1;

	internal static int int_16 = -1;

	internal static long long_16;

	internal const long long_17 = 1500L;

	internal static bool bool_8;

	internal static double? nullable_1_1;

	internal static int int_17;

	internal static int int_18 = -1073741824;

	internal const int int_19 = 3;

	internal const int int_20 = 2;

	internal static readonly List<string> list_1 = new List<string>();

	internal static long long_18;

	internal const long long_19 = 90L;

	internal static readonly List<Struct125> list_1_0 = new List<Struct125>();

	internal static long long_20 = -4611686018427387904L;

	internal const long long_21 = 1000L;

	internal static readonly Dictionary<Struct125, Enum48> dictionary_2 = new Dictionary<Struct125, Enum48>();

	internal static long long_22 = -4611686018427387904L;

	internal static readonly Queue<string> queue_1_0 = new Queue<string>();

	internal static readonly List<(uint Packets, float Pitch, float Yaw)> list_1_1 = new List<(uint, float, float)>();

	internal static readonly List<Class329> list_1_2 = new List<Class329>();

	internal const double double_3 = 1500.0;

	internal static double double_4 = 250.0;

	internal const double double_5 = 120.0;

	internal const double double_6 = 350.0;

	internal const double double_7 = 60.0;

	internal static int int_21;

	internal const int int_22 = 3;

	internal const long long_23 = 30000L;

	[SpecialName]
	public static bool smethod_1647()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string smethod_1648()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_1649(string P_0)
	{
		@string = P_0;
	}

	public static void smethod_1650(bool P_0, bool P_1, bool P_2, int P_3, bool P_4, bool P_5 = false, bool P_6 = false)
	{
		lock (@object)
		{
			bool_4 = P_5;
			bool_5 = P_6;
			bool_3 = P_4;
			bool_0 = P_0;
			bool_1 = P_1;
			bool_2 = P_2;
			@int = Math.Clamp(P_3, 0, 64);
		}
	}

	public static void smethod_1651()
	{
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1034(), true);
		if (!@bool)
		{
			@bool = true;
			ClientCore.smethod_453();
			TimerHelper.smethod_4201();
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Thread thread = Class327.thread;
			Class327.thread = new Thread((ThreadStart)delegate
			{
				thread?.Join(2000);
				smethod_1661(cancellationToken);
			})
			{
				IsBackground = true,
				Name = StringDecryptor.Decode_1035(),
				Priority = ThreadPriority.AboveNormal
			};
			Class327.thread.Start();
		}
	}

	[SpecialName]
	internal static bool smethod_1652()
	{
		if (@bool)
		{
			return Environment.TickCount64 - Volatile.Read(in long_11) < 400;
		}
		return false;
	}

	[SpecialName]
	internal static bool smethod_1653()
	{
		if (!smethod_1652())
		{
			if (@bool)
			{
				return Environment.TickCount64 - Volatile.Read(in long_12) < 400;
			}
			return false;
		}
		return true;
	}

	internal static void smethod_1654(Class339? plan, Class338 P_1, Class978.Struct424 P_2, bool P_3)
	{
		long tickCount = Environment.TickCount64;
		bool flag = P_3;
		if (!flag)
		{
			bool flag2 = plan != null;
			if (flag2)
			{
				Enum13 @enum = plan.enum13;
				bool flag3 = (uint)(@enum - 2) <= 1u;
				flag2 = flag3 || (plan.enum13 == Enum13.enum13_3 && !P_2.@bool);
			}
			flag = flag2;
		}
		bool num = default!;
		if (num)
		{
			Volatile.Write(ref long_11, tickCount);
		}
		if (num || !P_2.@bool || smethod_1655(P_1, P_2))
		{
			Volatile.Write(ref long_12, tickCount);
		}
	}

	internal static bool smethod_1655(Class338 P_0, Class978.Struct424 P_1)
	{
		if (Math.Sqrt(P_1.double_2 * P_1.double_2 + P_1.double_4 * P_1.double_4) < 0.05)
		{
			return false;
		}
		int num;
		lock (@object)
		{
			num = (bool_2 ? 5 : ((@int > 0) ? @int : 24));
		}
		int num2 = Class340.smethod_1703(P_1.double_0);
		int num3 = int.MinValue;
		int num4 = int.MinValue;
		for (int i = 2; i <= 12; i += 2)
		{
			int num5 = (int)Math.Floor(P_1.@double + P_1.double_2 * (double)i);
			int num6 = (int)Math.Floor(P_1.double_1 + P_1.double_4 * (double)i);
			if (num5 != num3 || num6 != num4)
			{
				num4 = num6;
				num3 = num5;
				P_0.method_1127(num5, num2 - num + 1, num6, num5, num2 + 1, num6);
				bool flag = false;
				int num7 = num2 + 1;
				while (num7 > num2 - num && !flag)
				{
					flag = (P_0.method_1125(num5, num7, num6) & (Enum48.enum48_3 | Enum48.enum48_4)) != 0;
					num7--;
				}
				if (!flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static void smethod_1656(Class978.Struct424 P_0, long P_1)
	{
		bool flag;
		int num;
		bool flag2;
		lock (@object)
		{
			flag = bool_2;
			num = @int;
			flag2 = bool_3;
		}
		Class338 @class = smethod_1670(P_1);
		Class339 class2 = Class340.smethod_1708(@class, new Struct127
		{
			@double = P_0.@double,
			double_0 = P_0.double_0,
			double_1 = P_0.double_1,
			double_2 = P_0.double_2,
			double_3 = P_0.double_3,
			double_4 = P_0.double_4,
			@bool = P_0.@bool,
			double_5 = P_0.double_8,
			double_6 = P_0.double_9,
			double_7 = Math.Max(0.4, P_0.double_9 - 0.18),
			@float = (smethod_1695()?.Yaw ?? 0f),
			nullable_1 = nullable_1,
			double_8 = double_1,
			bool_3 = flag,
			@int = num,
			bool_6 = flag2
		});
		if (class2.enum13 == Enum13.enum13_3)
		{
			smethod_1671();
		}
		smethod_1654(class2, @class, P_0, false);
		if (smethod_1652() && MathUtility.smethod_4033())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 5);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1036());
			defaultInterpolatedStringHandler.AppendFormatted(smethod_1673(class2.enum13));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1037());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.@double, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.double_0, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.double_1, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1038());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.double_3, StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public static void smethod_1657()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
	}

	internal static void smethod_1658(string P_0)
	{
	}

	internal static void smethod_1659(string P_0)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_13 >= 250)
		{
			long_13 = tickCount;
			smethod_1658(P_0);
		}
	}

	internal static void smethod_1660(string P_0)
	{
		CardId = P_0;
		if (!(P_0 == smethod_1648()))
		{
			smethod_1649(P_0);
			smethod_1658(StringDecryptor.Decode_1040() + P_0);
		}
	}

	internal static void smethod_1661(CancellationToken P_0)
	{
		Class328 @class = null;
		int num = 0;
		long num2 = 0L;
		(double, double, double) tuple = default((double, double, double));
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				Class941.smethod_4504((@class != null || !bool_6) ? 1.5 : 4.0);
				int num3;
				int num4;
				if (WindowManager.sproperty_12.method_2244())
				{
					num3 = ((DisposableResource.sproperty_14.method_2281() == 1) ? 1 : 0);
					if (num3 != 0)
					{
						num4 = (ThreadWorker.sproperty_11.method_2210() ? 1 : 0);
						goto IL_0064;
					}
				}
				else
				{
					num3 = 0;
				}
				num4 = 0;
				goto IL_0064;
				IL_0064:
				bool flag = (byte)num4 != 0;
				bool flag2 = num3 != 0 && MathUtility.smethod_4031();
				Class978.Struct424? @struct = ((num3 != 0) ? Class978.smethod_4615() : ((Class978.Struct424?)null));
				if (@struct.HasValue && (!flag || flag2))
				{
					goto IL_00cf;
				}
				if (@class != null)
				{
					smethod_1687(@class, StringDecryptor.Decode_1041()).GetAwaiter().GetResult();
					@class = null;
				}
				if (@struct.HasValue)
				{
					goto IL_00cf;
				}
				goto end_IL_0015;
				IL_00cf:
				if (flag2 && @class != null)
				{
					Volatile.Write(ref long_11, Environment.TickCount64);
					MathUtility.smethod_4033();
				}
				Class978.Struct424 value = @struct.Value;
				long tickCount = Environment.TickCount64;
				if ((!value.bool_0 || (!(Math.Abs(value.double_5 - tuple.Item1) > 1E-06) && !(Math.Abs(value.double_6 - tuple.Item2) > 1E-06) && !(Math.Abs(value.double_7 - tuple.Item3) > 1E-06))) && tickCount - num2 < ((!value.bool_0) ? 50 : ((!bool_6 && Math.Abs(value.double_3) > 0.0005) ? 250 : 80)))
				{
					if (@class != null)
					{
						smethod_1679(@class);
					}
					continue;
				}
				tuple = (value.double_5, value.double_6, value.double_7);
				num2 = tickCount;
				num++;
				(double, double, double)? tuple2;
				if (!value.bool_0)
				{
					tuple2 = nullable_1_0;
					if (tuple2.HasValue)
					{
						(double, double, double) valueOrDefault = tuple2.GetValueOrDefault();
						value.double_2 = value.@double - valueOrDefault.Item1;
						value.double_3 = value.double_0 - valueOrDefault.Item2;
						value.double_4 = value.double_1 - valueOrDefault.Item3;
					}
				}
				value.@bool = Class978.smethod_4617(value);
				bool_6 = value.@bool;
				ulong? num5 = value.nullable_1;
				if (num5.HasValue)
				{
					ulong valueOrDefault2 = num5.GetValueOrDefault();
					if ((valueOrDefault2 & 8) != 0L)
					{
						long_15 = tickCount;
					}
				}
				tuple2 = nullable_1_0;
				if (tuple2.HasValue)
				{
					(double, double, double) valueOrDefault3 = tuple2.GetValueOrDefault();
					if (Math.Sqrt((value.@double - valueOrDefault3.Item1) * (value.@double - valueOrDefault3.Item1) + (value.double_0 - valueOrDefault3.Item2) * (value.double_0 - valueOrDefault3.Item2) + (value.double_1 - valueOrDefault3.Item3) * (value.double_1 - valueOrDefault3.Item3)) > 8.0)
					{
						smethod_1658(StringDecryptor.Decode_1042());
						nullable_1 = null;
						double_1 = double.NegativeInfinity;
						long_14 = tickCount;
						Class979.smethod_4621();
						list_1_2.Clear();
						if (@class != null)
						{
							smethod_1687(@class, StringDecryptor.Decode_1043()).GetAwaiter().GetResult();
							@class = null;
						}
					}
				}
				nullable_1_0 = (value.@double, value.double_0, value.double_1);
				if (value.@bool)
				{
					nullable_1 = (int)Math.Floor(value.double_0 + 0.001) - 1;
					double_1 = value.double_0;
					int_11 = 0;
					bool_7 = false;
				}
				else
				{
					double_1 = Math.Max(double_1, value.double_0);
					int_11 = ((Math.Abs(value.double_3) < 0.0005) ? (int_11 + 1) : 0);
				}
				string text = smethod_1669(value, tickCount);
				if (text != null)
				{
					smethod_1660(text);
					if (@class != null)
					{
						smethod_1687(@class, text).GetAwaiter().GetResult();
						@class = null;
					}
					continue;
				}
				smethod_1685(@class, tickCount);
				if (flag2 && @class == null)
				{
					smethod_1656(value, tickCount);
				}
				if (!flag)
				{
					list_1.Clear();
					long_18 = Environment.TickCount64;
					CardId = StringDecryptor.Decode_0();
					@class = smethod_1672(@class, value, num, tickCount, P_0).GetAwaiter().GetResult();
					smethod_1662(value, @class != null);
					long num6 = Environment.TickCount64 - tickCount;
					if (num6 > 40)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1044());
						defaultInterpolatedStringHandler.AppendFormatted(num6);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1019());
						defaultInterpolatedStringHandler.AppendFormatted(string.Join(StringDecryptor.Decode_248(), list_1));
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
						smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				end_IL_0015:;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				smethod_1658(StringDecryptor.Decode_1045() + ex2.Message);
			}
		}
		if (@class != null)
		{
			smethod_1687(@class, StringDecryptor.Decode_1046()).GetAwaiter().GetResult();
		}
		Class941.smethod_4508();
	}

	internal static void smethod_1662(Class978.Struct424 P_0, bool P_1)
	{
		Queue<string> queue = queue_1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 4);
		defaultInterpolatedStringHandler.AppendFormatted(P_0.double_0, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.@bool ? StringDecryptor.Decode_713() : StringDecryptor.Decode_0());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendFormatted(string_1);
		defaultInterpolatedStringHandler.AppendFormatted((CardId.Length > 0) ? (StringDecryptor.Decode_368() + CardId + StringDecryptor.Decode_494()) : StringDecryptor.Decode_0());
		queue.Enqueue(defaultInterpolatedStringHandler.ToStringAndClear());
		while (queue_1.Count > 40)
		{
			queue_1.Dequeue();
		}
		if (bool_7 || P_0.@bool || P_0.double_3 >= 0.0 || !P_1)
		{
			return;
		}
		int? num = nullable_1;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (!(P_0.double_0 > (double)(valueOrDefault + 1) - 4.0))
			{
				bool_7 = true;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1047());
				defaultInterpolatedStringHandler.AppendFormatted((double)(valueOrDefault + 1) - P_0.double_0, StringDecryptor.Decode_1048());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1049());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.double_2, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.double_3, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.double_4, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1050());
				smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(StringDecryptor.Decode_1050(), queue_1));
			}
		}
	}

	internal static void smethod_1663(string P_0, Class978.Struct424 P_1)
	{
		int num = Class340.smethod_1703(P_1.double_0);
		List<(int, int, int)> list = new List<(int, int, int)>();
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				list.Add(((int)Math.Floor(P_1.@double) + i, num, (int)Math.Floor(P_1.double_1) + j));
			}
		}
		List<string> list2 = new List<string>();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (KeyValuePair<(int, int, int), (string, ulong)> item in ClientCore.smethod_434(list))
		{
			item.Deconstruct(out var key, out var value);
			(int, int, int) tuple = key;
			(string, ulong) tuple2 = value;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_505());
			defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1 ?? StringDecryptor.Decode_490());
			list2.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 7);
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1051());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.@double, StringDecryptor.Decode_1039());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.double_0, StringDecryptor.Decode_1052());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.double_1, StringDecryptor.Decode_1039());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1038());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.double_3, StringDecryptor.Decode_1052());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1053());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1054());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(StringDecryptor.Decode_73(), list2));
		smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal static void smethod_1664()
	{
		if (smethod_1690())
		{
			return;
		}
		short @short = Class845.smethod_3960(StringDecryptor.Decode_1055(), 17);
		if (smethod_1693(@short))
		{
			MemoryPool.smethod_4017(@short, false);
			Task.Delay(25).ContinueWith((Task P_0) => MemoryPool.smethod_4017(@short, true));
		}
		else
		{
			MemoryPool.smethod_4017(@short, true);
			Task.Delay(60).ContinueWith((Task P_0) => MemoryPool.smethod_4017(@short, false));
		}
	}

	internal static bool smethod_1665(double P_0, double P_1)
	{
		for (int i = 0; i <= 2; i++)
		{
			P_0 = (P_0 - 0.08) * 0.98;
			if (Math.Abs(P_1 - P_0) < 0.03)
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_1666()
	{
		if (!smethod_1690())
		{
			short @short = Class845.smethod_3960(StringDecryptor.Decode_77(), 32);
			MemoryPool.smethod_4017(@short, true);
			Task.Delay(60).ContinueWith((Task P_0) => MemoryPool.smethod_4017(@short, false));
		}
	}

	internal static string smethod_1667(Enum15 P_0)
	{
		if (P_0 != Enum15.enum15)
		{
			return StringDecryptor.Decode_1056();
		}
		return StringDecryptor.Decode_1057();
	}

	internal static void smethod_1668(string P_0)
	{
		long tickCount = Environment.TickCount64;
		List<string> list = list_1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendFormatted(tickCount - long_18);
		list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		long_18 = tickCount;
	}

	internal static string? smethod_1669(Class978.Struct424 P_0, long P_1)
	{
		ulong valueOrDefault = P_0.nullable_1.GetValueOrDefault();
		if ((valueOrDefault & 0x100000000L) != 0L)
		{
			return StringDecryptor.Decode_1058();
		}
		if (!P_0.@bool && P_0.double_2 == 0.0 && P_0.double_3 == 0.0 && P_0.double_4 == 0.0 && P_0.bool_0 && P_1 - long_14 > 120)
		{
			return StringDecryptor.Decode_1059();
		}
		if (!P_0.@bool && int_11 >= 3)
		{
			if (int_11 == 3)
			{
				smethod_1663(StringDecryptor.Decode_1060(), P_0);
			}
			return StringDecryptor.Decode_1060();
		}
		if (P_0.@bool && ((valueOrDefault & 2) != 0L || (P_0.double_9 > 0.5 && P_0.double_9 < 1.7)))
		{
			return StringDecryptor.Decode_1061();
		}
		foreach (KeyValuePair<(int, int, int), (string, ulong)> item in ClientCore.smethod_434(new(int, int, int)[1] { ((int)Math.Floor(P_0.@double), (int)Math.Floor(P_0.double_0), (int)Math.Floor(P_0.double_1)) }))
		{
			item.Deconstruct(out var _, out var value);
			if ((Class960.smethod_4567(value.Item1) & Enum48.enum48_5) != Enum48.enum48)
			{
				double_1 = P_0.double_0;
				return StringDecryptor.Decode_1062();
			}
		}
		return null;
	}

	internal static Class338 smethod_1670(long P_0)
	{
		Dictionary<Struct125, Enum48> dictionary = new Dictionary<Struct125, Enum48>();
		List<Struct125> list = new List<Struct125>();
		foreach (var item3 in Class979.sproperty_18)
		{
			(int, int, int) item = item3.Pos;
			long item2 = item3.Until;
			Struct125 @struct = new Struct125(item.Item1, item.Item2, item.Item3);
			if (P_0 > item2)
			{
				list.Add(@struct);
			}
			else
			{
				dictionary[@struct] = Enum48.enum48_0 | Enum48.enum48_2 | Enum48.enum48_3;
			}
		}
		foreach (Struct125 item4 in list)
		{
			Class979.smethod_4620(item4.method_1097(), item4.method_1099(), item4.method_1101());
			dictionary_2.Remove(item4);
		}
		if (P_0 - long_22 > 1000)
		{
			dictionary_2.Clear();
			long_22 = P_0;
		}
		if (P_0 - long_20 >= 90)
		{
			smethod_1671();
		}
		return new Class338(delegate(List<Struct125> list2)
		{
			Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary2 = ClientCore.smethod_434(list2.ConvertAll((Struct125 struct2) => (X: struct2.method_1097(), Y: struct2.method_1099(), Z: struct2.method_1101())));
			Dictionary<Struct125, Enum48> dictionary3 = new Dictionary<Struct125, Enum48>(dictionary2.Count);
			foreach (var (tuple3, tuple4) in dictionary2)
			{
				dictionary3[new Struct125(tuple3.Item1, tuple3.Item2, tuple3.Item3)] = Class960.smethod_4567(tuple4.Item1);
			}
			foreach (Struct125 item5 in list2)
			{
				if (!dictionary3.TryGetValue(item5, out var value) || (value & Enum48.enum48_0) == 0)
				{
					list_1_0.Add(item5);
				}
			}
			return dictionary3;
		}, dictionary, dictionary_2);
	}

	internal static void smethod_1671()
	{
		foreach (Struct125 item in list_1_0)
		{
			if (dictionary_2.TryGetValue(item, out var value) && (value & Enum48.enum48_0) == 0)
			{
				dictionary_2.Remove(item);
			}
		}
		list_1_0.Clear();
		long_20 = Environment.TickCount64;
	}

	internal static async Task<Class328?> smethod_1672(Class328? P_0, Class978.Struct424 P_1, int P_2, long P_3, CancellationToken P_4)
	{
		bool flag;
		bool flag2;
		bool flag3;
		int num;
		bool flag4;
		bool flag5;
		bool flag6;
		lock (@object)
		{
			flag = bool_0;
			flag2 = bool_1;
			flag3 = bool_2;
			num = @int;
			flag4 = bool_3;
			flag5 = bool_4 || bool_5;
			flag6 = bool_5;
		}
		float num2 = smethod_1695()?.Yaw ?? 0f;
		double num3 = Math.Max(0.4, P_1.double_9 - 0.18);
		Struct127 @struct = new Struct127
		{
			@double = P_1.@double,
			double_0 = P_1.double_0,
			double_1 = P_1.double_1,
			double_2 = P_1.double_2,
			double_3 = P_1.double_3,
			double_4 = P_1.double_4,
			@bool = P_1.@bool,
			double_5 = P_1.double_8,
			double_6 = P_1.double_9,
			double_7 = num3,
			bool_0 = smethod_1694(),
			bool_1 = smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_77(), 32))
		};
		ulong? num4 = P_1.nullable_1;
		int num5;
		if (num4.HasValue)
		{
			ulong valueOrDefault = num4.GetValueOrDefault();
			num5 = (((valueOrDefault & 8) != 0) ? 1 : 0);
		}
		else
		{
			num5 = 0;
		}
		@struct.bool_2 = (byte)num5 != 0;
		@struct.@float = num2;
		@struct.nullable_1 = nullable_1;
		@struct.double_8 = double_1;
		@struct.bool_3 = flag3;
		@struct.@int = default!;
		@struct.bool_6 = flag4;
		@struct.nullable_1_0 = ((P_0 != null) ? smethod_1681() : (((float, float)?)null));
		@struct.bool_5 = P_0 != null && P_0.int_3 >= 2;
		@struct.bool_7 = P_0?.bool_2 ?? false;
		Struct127 struct2 = default!;
		long tickCount = Environment.TickCount64;
		Class338 @class = smethod_1670(P_3);
		if (P_1.@bool && struct2.bool_0)
		{
			int num6 = (int)Math.Floor(P_1.@double);
			int num7 = (int)Math.Floor(P_1.double_0);
			int num8 = (int)Math.Floor(P_1.double_1);
			@class.method_1127(num6 - 3, num7 - Math.Max(4, num + 1), num8 - 3, num6 + 3, num7 + 1, num8 + 3);
		}
		if (flag6 && !struct2.bool_2 && !TimerHelper.smethod_4199() && smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_1107(), 87)) && P_2 - int_18 >= 3)
		{
			int_18 = P_2;
			smethod_1664();
		}
		if (flag5 && P_1.@bool && !struct2.bool_1 && P_2 - int_13 > 6 && Class340.smethod_1711(@class, struct2))
		{
			int_13 = P_2;
			smethod_1666();
			if (flag6 && P_0 == null)
			{
				int num9 = smethod_1689();
				int num11;
				int num12;
				int num10 = smethod_1688(out num11, out num12, num9);
				if (num10 >= 0 && num12 < num11)
				{
					await smethod_1691(num10, num9, P_4).ConfigureAwait(continueOnCapturedContext: false);
					int_15 = num9;
					int_16 = num10;
					long_16 = P_3;
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 7);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3493());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.@double, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_0, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_1, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3494());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_2, StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_4, StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3495());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Sqrt(P_1.double_2 * P_1.double_2 + P_1.double_4 * P_1.double_4), StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3496());
			defaultInterpolatedStringHandler.AppendFormatted(struct2.bool_2 ? StringDecryptor.Decode_3142() : StringDecryptor.Decode_275());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		bool_8 = false;
		int_17 = ((!P_1.@bool && nullable_1_1.HasValue && !smethod_1665(nullable_1_1.Value, P_1.double_3)) ? (int_17 + 1) : 0);
		nullable_1_1 = P_1.double_3;
		bool flag7 = int_17 < 2;
		bool flag8 = flag5;
		bool flag9 = false;
		Class339 class2;
		if (flag5 && P_1.@bool && struct2.bool_0)
		{
			class2 = new Class339
			{
				enum13 = Enum13.enum13_0
			};
		}
		else if (flag8 && flag7)
		{
			Class339 class3 = Class340.smethod_1712(@class, struct2, 3);
			flag9 = class3.enum13 == Enum13.enum13_1;
			if (!flag9 && Class340.smethod_1713(@class, struct2))
			{
				class2 = new Class339
				{
					enum13 = Enum13.enum13_0
				};
				bool_8 = true;
			}
			else
			{
				class2 = (flag9 ? class3 : Class340.smethod_1708(@class, struct2));
			}
		}
		else
		{
			class2 = Class340.smethod_1708(@class, struct2);
		}
		if (class2.enum13 == Enum13.enum13_3)
		{
			smethod_1671();
			if (!flag9 && Environment.TickCount64 - tickCount < 15)
			{
				@class = smethod_1670(P_3);
				class2 = Class340.smethod_1708(@class, struct2);
			}
		}
		smethod_1654(class2, @class, P_1, P_0 != null);
		if (P_0 != null && (flag6 || flag9))
		{
			P_0.bool_2 = true;
		}
		smethod_1668(StringDecryptor.Decode_3497());
		long num13 = Environment.TickCount64 - tickCount;
		if (num13 > 30)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 8);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3498());
			defaultInterpolatedStringHandler.AppendFormatted(num13);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3499());
			defaultInterpolatedStringHandler.AppendFormatted(class2.double_0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3500());
			defaultInterpolatedStringHandler.AppendFormatted(class2.double_1, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3501());
			defaultInterpolatedStringHandler.AppendFormatted(class2.double_2, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1091());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3502());
			defaultInterpolatedStringHandler.AppendFormatted(@class.int_1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3503());
			defaultInterpolatedStringHandler.AppendFormatted(@class.int_2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3504());
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_1129(), StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3505());
			defaultInterpolatedStringHandler.AppendFormatted(dictionary_2.Count);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3506());
			smethod_1659(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		smethod_1674(class2, P_1);
		if (class2.enum13 != Enum13.enum13_1)
		{
			if (class2.enum13 == Enum13.enum13_2)
			{
				smethod_1660(StringDecryptor.Decode_3507());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 9);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3508());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.@double, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_0, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_1, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3494());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_2, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_3, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_4, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3509());
				defaultInterpolatedStringHandler.AppendFormatted(nullable_1?.ToString() ?? StringDecryptor.Decode_3510());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.@bool ? StringDecryptor.Decode_1102() : StringDecryptor.Decode_1101());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3511());
				defaultInterpolatedStringHandler.AppendFormatted(smethod_1675());
				smethod_1659(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else if (class2.enum13 == Enum13.enum13_3)
			{
				smethod_1660(StringDecryptor.Decode_3512());
			}
			if (P_0 == null)
			{
				if (int_15 >= 0 && P_3 - long_16 > 1500)
				{
					bool flag10;
					lock (@object)
					{
						flag10 = bool_0;
					}
					int num14 = int_15;
					int_15 = -1;
					if (flag10 && smethod_1689() == int_16)
					{
						await smethod_1691(num14, int_16, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					}
					ClientCore.smethod_630(-1);
				}
				return null;
			}
			if (class2.enum13 == Enum13.enum13_2 || class2.enum13 == Enum13.enum13_3)
			{
				P_0.long_0 = 0L;
				if (P_0.long_1 == 0L)
				{
					P_0.long_1 = P_3;
				}
				if (P_3 - P_0.long_1 < 300)
				{
					return P_0;
				}
				await smethod_1687(P_0, StringDecryptor.Decode_3513(), flag).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			}
			return await smethod_1686(P_0, P_1, P_3, flag).ConfigureAwait(continueOnCapturedContext: false);
		}
		Struct126 struct3 = class2.list_1[0];
		if (P_0 == null)
		{
			int num15 = smethod_1689();
			if (int_15 >= 0 && num15 != int_16)
			{
				int_15 = -1;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (flag2 && !flag9 && !smethod_1676(P_1, num2))
			{
				smethod_1660(StringDecryptor.Decode_3514());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3515());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_2, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_4, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3516());
				defaultInterpolatedStringHandler.AppendFormatted(num2, StringDecryptor.Decode_1048());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3517());
				defaultInterpolatedStringHandler.AppendFormatted(struct3.method_1112());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1077());
				smethod_1659(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			int num16 = smethod_1689();
			int num17;
			int num18;
			int num10 = smethod_1688(out num17, out num18, num16);
			if (num10 < 0)
			{
				smethod_1660(StringDecryptor.Decode_3518());
				return null;
			}
			bool flag11 = num18 >= num17;
			int num19 = (flag11 ? 2 : 3);
			if (struct3.method_1112() > num19)
			{
				smethod_1660(StringDecryptor.Decode_3519());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 11);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3520());
				defaultInterpolatedStringHandler.AppendFormatted(smethod_1667(class2.enum15));
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3521());
				defaultInterpolatedStringHandler.AppendFormatted(class2.@int);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3517());
				defaultInterpolatedStringHandler.AppendFormatted(struct3.method_1112());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3522());
				defaultInterpolatedStringHandler.AppendFormatted(class2.int_0);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3523());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.@double, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_0, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_1, StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3494());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_2, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_3, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.double_4, StringDecryptor.Decode_1039());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.@bool ? StringDecryptor.Decode_1102() : StringDecryptor.Decode_1101());
				smethod_1659(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			P_0 = new Class328
			{
				struct131 = Class340.Struct131.smethod_1740(random),
				long_2 = P_3,
				bool_1 = (P_3 - long_15 <= 400),
				bool_2 = (flag6 || flag9)
			};
			smethod_1668(StringDecryptor.Decode_3524());
			TimerHelper.smethod_4201();
			smethod_1668(StringDecryptor.Decode_3525());
			string value = (flag9 ? StringDecryptor.Decode_3531() : ((class2.enum14 == Enum14.enum14_1) ? StringDecryptor.Decode_3530() : ((!class2.@bool) ? (P_1.@bool ? StringDecryptor.Decode_3527() : StringDecryptor.Decode_3526()) : (P_1.@bool ? StringDecryptor.Decode_3529() : StringDecryptor.Decode_3528()))));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 11);
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1051());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.@double, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_0, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_1, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3494());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_2, StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_3, StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(P_1.double_4, StringDecryptor.Decode_1039());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3532());
			defaultInterpolatedStringHandler.AppendFormatted(double_1, StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3509());
			defaultInterpolatedStringHandler.AppendFormatted(nullable_1?.ToString() ?? StringDecryptor.Decode_3510());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3533());
			defaultInterpolatedStringHandler.AppendFormatted(struct2.bool_0 ? StringDecryptor.Decode_3534() : StringDecryptor.Decode_1017());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3511());
			defaultInterpolatedStringHandler.AppendFormatted(smethod_1675());
			smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
			P_0.@bool = true;
			P_0.@int = (P_0.int_0 = num16);
			if (int_15 >= 0 && num16 == int_16 && P_3 - long_16 <= 1500)
			{
				P_0.@int = int_15;
			}
			int_15 = -1;
			if (!flag11)
			{
				await smethod_1691(num10, num16, P_4).ConfigureAwait(continueOnCapturedContext: false);
				smethod_1668(StringDecryptor.Decode_3535());
				P_0.int_0 = num10;
				P_0.@long = Environment.TickCount64;
				P_0.int_1 = P_2;
			}
		}
		P_0.long_0 = 0L;
		P_0.long_1 = 0L;
		P_0.bool_0 = false;
		P_0.int_3 = ((struct3.method_1112() <= 1) ? (P_0.int_3 + 1) : 0);
		if (P_0.int_1 != P_2)
		{
			int num20 = ((P_0.int_0 >= 0) ? P_0.int_0 : smethod_1689());
			int num21;
			int num22;
			int num10 = smethod_1688(out num21, out num22, num20);
			if (num10 < 0)
			{
				smethod_1660(StringDecryptor.Decode_3518());
				await smethod_1687(P_0, StringDecryptor.Decode_3536(), flag).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			}
			if (num22 < num21)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3537());
				defaultInterpolatedStringHandler.AppendFormatted(num20);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3538());
				defaultInterpolatedStringHandler.AppendFormatted(num10);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3539());
				smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
				await smethod_1691(num10, num20, P_4).ConfigureAwait(continueOnCapturedContext: false);
				P_0.int_0 = num10;
				P_0.@long = Environment.TickCount64;
				P_0.int_1 = P_2;
			}
		}
		bool num23 = smethod_1677(P_0, class2, struct3, num2, num3, P_2);
		smethod_1668(StringDecryptor.Decode_307());
		if (!num23)
		{
			return P_0;
		}
		if (struct3.method_1112() > 0)
		{
			smethod_1660(StringDecryptor.Decode_3540());
			return P_0;
		}
		if (P_0.int_4 == P_2)
		{
			return P_0;
		}
		if (!class2.bool_1 && (!flag9 || !P_0.bool_3) && !smethod_1682(struct3, P_1, num3))
		{
			smethod_1660(StringDecryptor.Decode_3540());
			return P_0;
		}
		if (P_0.int_0 >= 0 && smethod_1689() != P_0.int_0)
		{
			double num24 = Class941.smethod_4503();
			while ((Class941.smethod_4503() - num24) * 1000.0 < 25.0 && smethod_1689() != P_0.int_0)
			{
				Class941.smethod_4504(1.5);
			}
			smethod_1668(StringDecryptor.Decode_2983());
		}
		if (P_0.int_0 >= 0 && smethod_1689() != P_0.int_0)
		{
			if (Environment.TickCount64 - P_0.@long < 50)
			{
				smethod_1660(StringDecryptor.Decode_3541());
				return P_0;
			}
			if (P_0.int_2 < 2)
			{
				P_0.int_2++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3542());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.int_0 + 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3543());
				defaultInterpolatedStringHandler.AppendFormatted(smethod_1689() + 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3544());
				smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
				await smethod_1691(P_0.int_0, smethod_1689(), P_4).ConfigureAwait(continueOnCapturedContext: false);
				P_0.@long = Environment.TickCount64;
				smethod_1660(StringDecryptor.Decode_3545());
				return P_0;
			}
		}
		smethod_1683(P_0, class2, struct3, P_1, num3, P_2);
		smethod_1668(StringDecryptor.Decode_3546());
		if (flag9)
		{
			P_0.bool_3 = true;
		}
		if (class2.list_1.Count > 1 && (flag9 || class2.list_1[1].method_1112() == 0) && smethod_1677(P_0, class2, class2.list_1[1], num2, num3, P_2))
		{
			smethod_1683(P_0, class2, class2.list_1[1], P_1, num3, P_2);
			smethod_1668(StringDecryptor.Decode_3547());
		}
		else if (class2.list_1.Count > 1)
		{
			smethod_1677(P_0, class2, class2.list_1[1], num2, num3, P_2);
		}
		return P_0;
	}

	internal static string smethod_1673(Enum13 P_0)
	{
		return P_0 switch
		{
			Enum13.enum13 => StringDecryptor.Decode_1063(), 
			Enum13.enum13_0 => StringDecryptor.Decode_1064(), 
			Enum13.enum13_1 => StringDecryptor.Decode_1065(), 
			Enum13.enum13_2 => StringDecryptor.Decode_1066(), 
			Enum13.enum13_3 => StringDecryptor.Decode_1067(), 
			_ => StringDecryptor.Decode_1068(), 
		};
	}

	internal static void smethod_1674(Class339 P_0, Class978.Struct424 P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendFormatted(smethod_1673(P_0.enum13));
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1069());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.double_0, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.@bool ? StringDecryptor.Decode_713() : StringDecryptor.Decode_1070());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (P_0.enum13 == Enum13.enum13_1)
		{
			string text2 = default!;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1071());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.list_1[0].method_1112());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text3 = text.Substring(0, text.IndexOf('@'));
		string text4;
		if (P_0.enum13 != Enum13.enum13_1)
		{
			text4 = StringDecryptor.Decode_0();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 5);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1072());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.list_1[0].method_1112());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.int_0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.list_1[0].method_1106());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.list_1.Count);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.bool_1 ? StringDecryptor.Decode_1073() : StringDecryptor.Decode_0());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string_1 = text3 + text4;
		queue_1_0.Enqueue(text);
		while (queue_1_0.Count > 6)
		{
			queue_1_0.Dequeue();
		}
	}

	internal static string smethod_1675()
	{
		return string.Join(StringDecryptor.Decode_73(), queue_1_0);
	}

	internal static bool smethod_1676(Class978.Struct424 P_0, float P_1)
	{
		double num = Math.Sqrt(P_0.double_2 * P_0.double_2 + P_0.double_4 * P_0.double_4);
		if (num < 0.03)
		{
			return false;
		}
		double num2 = (double)P_1 * Math.PI / 180.0;
		double num3 = 0.0 - Math.Sin(num2);
		double num4 = Math.Cos(num2);
		return (P_0.double_2 * num3 + P_0.double_4 * num4) / num < -0.17;
	}

	internal static bool smethod_1677(Class328 P_0, Class339 P_1, Struct126 P_2, float P_3, double P_4, int P_5)
	{
		Class340.Struct130 value = Class340.smethod_1734(P_0.nullable_1, P_3, P_1.list_1_0, P_4, P_2, P_0.struct131);
		if (!P_0.nullable_1.HasValue)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1074());
			defaultInterpolatedStringHandler.AppendFormatted(value.method_1130(), StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1075());
			defaultInterpolatedStringHandler.AppendFormatted(value.method_1132(), StringDecryptor.Decode_1013());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1076());
			defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1112());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1077());
			smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear() + (value.method_1134() ? StringDecryptor.Decode_1078() : StringDecryptor.Decode_0()));
		}
		P_0.nullable_1 = value;
		P_0.nullable_1_0 = P_2;
		if (!smethod_1678(P_0, P_3))
		{
			smethod_1660(StringDecryptor.Decode_1079() + TimerHelper.smethod_4202() + StringDecryptor.Decode_49());
			return false;
		}
		return true;
	}

	internal static bool smethod_1678(Class328 P_0, float P_1)
	{
		Class340.Struct130? @struct = P_0.nullable_1;
		if (@struct.HasValue)
		{
			Class340.Struct130 valueOrDefault = @struct.GetValueOrDefault();
			float num = Math.Clamp(valueOrDefault.method_1132() + (float)((random.NextDouble() * 2.0 - 1.0) * 0.05), -89.9f, 89.9f);
			float num2 = AimCalculator.smethod_4269(P_1 + valueOrDefault.method_1130() + (float)((random.NextDouble() * 2.0 - 1.0) * 0.04));
			uint num3 = ClientCore.smethod_942();
			if (!TimerHelper.smethod_4203(num, num2))
			{
				return false;
			}
			smethod_1680(num3, num, num2);
			if (TimerHelper.smethod_4209())
			{
				(float, float)? tuple = smethod_1695();
				if (tuple.HasValue)
				{
					Class1022.smethod_4743(tuple.GetValueOrDefault().Item1, num2);
				}
			}
			return true;
		}
		return false;
	}

	internal static void smethod_1679(Class328 P_0)
	{
		if (P_0.nullable_1.HasValue && !P_0.bool_0)
		{
			(float, float)? tuple = smethod_1695();
			if (tuple.HasValue)
			{
				smethod_1678(P_0, tuple.Value.Item1);
			}
		}
	}

	internal static void smethod_1680(uint P_0, float P_1, float P_2)
	{
		if (list_1_1.Count > 0)
		{
			List<(uint Packets, float Pitch, float Yaw)> list = list_1_1;
			if (list[list.Count - 1].Packets == P_0)
			{
				List<(uint Packets, float Pitch, float Yaw)> list2 = list_1_1;
				list2[list2.Count - 1] = (P_0, P_1, P_2);
				goto IL_0055;
			}
		}
		list_1_1.Add((P_0, P_1, P_2));
		goto IL_0055;
		IL_0055:
		if (list_1_1.Count > 16)
		{
			list_1_1.RemoveRange(0, 8);
		}
	}

	internal static (float Pitch, float Yaw)? smethod_1681()
	{
		if (list_1_1.Count == 0)
		{
			return null;
		}
		uint num = ClientCore.smethod_942();
		for (int num2 = list_1_1.Count - 1; num2 >= 0; num2--)
		{
			if (list_1_1[num2].Packets < num)
			{
				return (list_1_1[num2].Pitch, list_1_1[num2].Yaw);
			}
		}
		return null;
	}

	internal static bool smethod_1682(Struct126 P_0, Class978.Struct424 P_1, double P_2)
	{
		(float, float)? tuple = smethod_1681();
		if (tuple.HasValue)
		{
			(float, float) valueOrDefault = tuple.GetValueOrDefault();
			return Class340.smethod_1728(P_1.@double, P_1.double_0 + P_2, P_1.double_1, valueOrDefault.Item1, valueOrDefault.Item2, P_0.method_1108(), 0.15, 6.5);
		}
		return false;
	}

	internal static void smethod_1683(Class328 P_0, Class339 P_1, Struct126 P_2, Class978.Struct424 P_3, double P_4, int P_5)
	{
		(float, float)? sproperty_ = TimerHelper.sproperty_15;
		double num = P_3.@double;
		double num2 = P_3.double_0 + P_4;
		double num3 = P_3.double_1;
		double num4;
		double num5;
		double num6;
		if (sproperty_.HasValue)
		{
			(num4, num5, num6) = Class340.smethod_1735(P_2, num, num2, num3, sproperty_.Value.Item1, sproperty_.Value.Item2, P_0.struct131);
		}
		else
		{
			(num4, num5, num6) = Class340.smethod_1735(P_2, num, num2, num3, 90f, 0f, P_0.struct131);
		}
		int num7 = ((int_21 >= 3) ? 20 : 35);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!Class976.smethod_4612(P_2.method_1108().method_1097(), P_2.method_1108().method_1099(), P_2.method_1108().method_1101(), P_2.method_1110(), num4, num5, num6, 12 + num7 + 10))
		{
			P_0.int_6++;
			smethod_1660(StringDecryptor.Decode_1080());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1081());
			defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1106());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1082());
			defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1108());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1083());
			defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1110());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1084());
			smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
			return;
		}
		double num8 = -1.0;
		double num9;
		try
		{
			Class941.smethod_4504(12.0);
			if (smethod_1690())
			{
				smethod_1660(StringDecryptor.Decode_1085());
				return;
			}
			num9 = Class941.smethod_4503();
			MemoryPool.smethod_4015(8);
			double num10;
			do
			{
				Class941.smethod_4504(1.5);
				num10 = (Class941.smethod_4503() - num9) * 1000.0;
				if (num8 < 0.0 && smethod_1684(P_2.method_1106()) == true)
				{
					num8 = num10;
				}
			}
			while (!(num10 >= (double)num7) && (!(num8 >= 0.0) || !(num10 >= 5.0)));
			MemoryPool.smethod_4015(16);
		}
		finally
		{
			Class976.smethod_4613();
		}
		int_21 = ((!(num8 >= 0.0)) ? (int_21 + 1) : 0);
		list_1_2.RemoveAll((Class329 @class) => @class.struct125 == P_2.method_1106());
		list_1_2.Add(new Class329
		{
			struct125 = P_2.method_1106(),
			@double = num9,
			@bool = (num8 >= 0.0)
		});
		P_0.int_4 = P_5;
		P_0.int_5++;
		P_0.int_3 = 0;
		if (P_1.bool_1)
		{
			P_0.int_7++;
		}
		Class979.smethod_4618(P_2.method_1106().method_1097(), P_2.method_1106().method_1099(), P_2.method_1106().method_1101(), 400L);
		smethod_1660(StringDecryptor.Decode_1086());
		string text = (P_1.bool_1 ? StringDecryptor.Decode_1087() : StringDecryptor.Decode_0());
		if (P_1.bool_0)
		{
			text += StringDecryptor.Decode_1088();
		}
		string text2 = default!;
		string text3;
		if (!(num8 >= 0.0))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1089());
			defaultInterpolatedStringHandler.AppendFormatted(smethod_1689() + 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1090());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.int_0 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1091());
			defaultInterpolatedStringHandler.AppendFormatted(Class976.smethod_4611());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
			text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1092());
			defaultInterpolatedStringHandler.AppendFormatted(num8, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1094());
			text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		text = text2 + text3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 15);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1095());
		defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1106());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1082());
		defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1108());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1083());
		defaultInterpolatedStringHandler.AppendFormatted(P_2.method_1110());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1096());
		defaultInterpolatedStringHandler.AppendFormatted(num4, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(num5, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(num6, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1050());
		defaultInterpolatedStringHandler.AppendFormatted((P_1.enum15 == Enum15.enum15) ? StringDecryptor.Decode_1097() : StringDecryptor.Decode_1056());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1098());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.@int);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1099());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.int_0);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.list_1.Count);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1100());
		defaultInterpolatedStringHandler.AppendFormatted(P_3.@double, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(P_3.double_0, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(P_3.double_1, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendFormatted(P_3.@bool ? StringDecryptor.Decode_1102() : StringDecryptor.Decode_1101());
		smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal static bool? smethod_1684(Struct125 P_0)
	{
		using (Dictionary<(int, int, int), (string, ulong)>.Enumerator enumerator = ClientCore.smethod_434(new(int, int, int)[1] { (P_0.method_1097(), P_0.method_1099(), P_0.method_1101()) }, true).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out var _, out var value);
				Enum48 @enum = Class960.smethod_4567(value.Item1);
				return ((@enum & Enum48.enum48_0) == 0) ? ((bool?)null) : new bool?((@enum & Enum48.enum48_1) == 0);
			}
		}
		return null;
	}

	internal static void smethod_1685(Class328? P_0, long P_1)
	{
		if (list_1_2.Count == 0)
		{
			return;
		}
		double num = Class941.smethod_4503();
		for (int num2 = list_1_2.Count - 1; num2 >= 0; num2--)
		{
			Class329 @class = list_1_2[num2];
			double num3 = (num - @class.@double) * 1000.0;
			if (num3 > 1500.0)
			{
				list_1_2.RemoveAt(num2);
			}
			else
			{
				bool? flag = smethod_1684(@class.struct125);
				if (flag.HasValue)
				{
					if (flag == true)
					{
						if (!@class.@bool)
						{
							@class.@bool = true;
							double_4 = Math.Clamp(Math.Max(double_4 * 0.9, num3 + 60.0), 120.0, 350.0);
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
							defaultInterpolatedStringHandler.AppendFormatted(@class.struct125);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1103());
							defaultInterpolatedStringHandler.AppendFormatted(num3, StringDecryptor.Decode_1093());
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1094());
							smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
						}
					}
					else if (@class.@bool || !(num3 < double_4))
					{
						list_1_2.RemoveAt(num2);
						Class979.smethod_4620(@class.struct125.method_1097(), @class.struct125.method_1099(), @class.struct125.method_1101());
						dictionary_2.Remove(@class.struct125);
						if (P_0 != null)
						{
							P_0.int_8++;
						}
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
						defaultInterpolatedStringHandler.AppendFormatted(@class.struct125);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
						defaultInterpolatedStringHandler.AppendFormatted(@class.@bool ? StringDecryptor.Decode_1105() : StringDecryptor.Decode_1104());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1018());
						defaultInterpolatedStringHandler.AppendFormatted(num3, StringDecryptor.Decode_1093());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1106());
						smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
		}
	}

	internal static async Task<Class328?> smethod_1686(Class328 P_0, Class978.Struct424 P_1, long P_2, bool P_3)
	{
		if (P_0.long_0 == 0L)
		{
			P_0.long_0 = P_2;
		}
		long num = P_2 - P_0.long_0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		string value;
		if (!P_0.bool_0 && (num >= P_0.struct131.@int || (P_0.bool_2 && (P_1.@bool || bool_8))))
		{
			P_0.bool_0 = true;
			P_0.bool_3 = false;
			TimerHelper.smethod_4208();
			list_1_1.Clear();
			Class1022.smethod_4746();
			if (P_0.bool_2 && smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_1107(), 87)))
			{
				smethod_1664();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3490());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.@bool ? StringDecryptor.Decode_1102() : StringDecryptor.Decode_3491());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3492());
				ulong? num2 = P_1.nullable_1;
				if (num2.HasValue)
				{
					ulong valueOrDefault = num2.GetValueOrDefault();
					if ((valueOrDefault & 8) != 0L)
					{
						value = StringDecryptor.Decode_3142();
						goto IL_0162;
					}
				}
				value = StringDecryptor.Decode_275();
				goto IL_0162;
			}
			if (P_0.bool_1 && !smethod_1690() && smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_1107(), 87)) && !smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_1108(), 83)))
			{
				short @short = Class845.smethod_3960(StringDecryptor.Decode_1055(), 17);
				MemoryPool.smethod_4017(@short, true);
				Task.Delay(30).ContinueWith((Task task) => MemoryPool.smethod_4017(@short, false));
			}
		}
		goto IL_01fd;
		IL_01fd:
		bool flag = P_1.@bool && Math.Sqrt(P_1.double_2 * P_1.double_2 + P_1.double_4 * P_1.double_4) < 0.05;
		if (num >= (flag ? 250 : 1000))
		{
			await smethod_1687(P_0, null, P_3).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		return P_0;
		IL_0162:
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
		smethod_1658(defaultInterpolatedStringHandler.ToStringAndClear());
		goto IL_01fd;
	}

	internal static async Task smethod_1687(Class328 P_0, string? why, bool? P_2 = null)
	{
		bool flag;
		lock (@object)
		{
			flag = P_2 ?? bool_0;
		}
		TimerHelper.smethod_4208();
		Class1022.smethod_4746();
		list_1_1.Clear();
		Class976.smethod_4613();
		MemoryPool.smethod_4015(16);
		try
		{
			if (flag && P_0.@int >= 0 && P_0.@int != P_0.int_0)
			{
				if (!smethod_1690())
				{
					await smethod_1691(P_0.@int, P_0.int_0, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					smethod_1692(P_0.@int, P_0.int_0);
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3483(), 1097, StringDecryptor.Decode_3484());
		}
		finally
		{
			ClientCore.smethod_630(-1);
		}
		string[] array = new string[5];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3485());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.TickCount64 - P_0.long_2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3486());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.int_5);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3487());
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		string text;
		if (P_0.int_7 <= 0)
		{
			text = StringDecryptor.Decode_0();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.int_7);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1073());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[1] = default!;
		string text2;
		if (P_0.int_6 <= 0)
		{
			text2 = StringDecryptor.Decode_0();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.int_6);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3488());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[2] = text2;
		string text3;
		if (P_0.int_8 <= 0)
		{
			text3 = StringDecryptor.Decode_0();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.int_8);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3489());
			text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[3] = text3;
		array[4] = ((why != null) ? (StringDecryptor.Decode_16() + why + StringDecryptor.Decode_49()) : StringDecryptor.Decode_0());
		smethod_1658(string.Concat(array));
	}

	internal static int smethod_1688(out int P_0, out int P_1, int P_2)
	{
		P_0 = 0;
		P_1 = 0;
		Struct77[] array = Class881.smethod_4121();
		if (array == null)
		{
			return -1;
		}
		int result = -1;
		int num = 0;
		for (int i = 0; i < 9 && i < array.Length; i++)
		{
			if (!array[i].method_817())
			{
				int num2 = Class960.smethod_4572(array[i].method_805());
				if (i == P_2)
				{
					P_1 = num2;
				}
				if (num2 != 0 && (num2 > P_0 || (num2 == P_0 && array[i].method_803() > num)))
				{
					P_0 = num2;
					result = i;
					num = array[i].method_803();
				}
			}
		}
		return result;
	}

	internal static int smethod_1689()
	{
		int num = ClientCore.smethod_969();
		if (num < 0 || num > 8)
		{
			num = ClientCore.smethod_631();
		}
		return num;
	}

	[SpecialName]
	internal static bool smethod_1690()
	{
		return ThreadWorker.sproperty_11.method_2210();
	}

	internal static async Task smethod_1691(int P_0, int P_1, CancellationToken P_2)
	{
		if (P_0 != P_1 && !smethod_1690())
		{
			ClientCore.smethod_630(P_0);
			Task task = MemoryPool.smethod_4018((P_0 + 1).ToString(), 12, P_2);
			if (P_2 == CancellationToken.None)
			{
				await task.ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal static void smethod_1692(int P_0, int P_1)
	{
		if (P_0 < 0 || P_0 == P_1)
		{
			return;
		}
		Task.Run(async delegate
		{
			long num = Environment.TickCount64 + 30000;
			while (smethod_1690() && Environment.TickCount64 < num)
			{
				await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!smethod_1690() && smethod_1689() == P_1)
			{
				await Task.Delay(80).ConfigureAwait(continueOnCapturedContext: false);
				if (!smethod_1690() && smethod_1689() == P_1)
				{
					await smethod_1691(P_0, P_1, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		});
	}

	internal static bool smethod_1693(short P_0)
	{
		return Class879.smethod_4116(P_0);
	}

	internal static bool smethod_1694()
	{
		if (!smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_1107(), 87)) && !smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_1108(), 83)) && !smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_259(), 65)))
		{
			return smethod_1693(Class845.smethod_3960(StringDecryptor.Decode_260(), 68));
		}
		return true;
	}

	internal static (float Yaw, float Pitch)? smethod_1695()
	{
		return Class733.sproperty_10 ?? ClientCore.smethod_691();
	}

	internal static void smethod_1696()
	{
		Class337 @class = Class337.smethod_1697();
		smethod_1650(@class.property_94, @class.property_95, @class.property_96, @class.property_98, @class.property_97, @class.property_99, @class.property_100);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_169()))
		{
			smethod_1651();
		}
		else
		{
			smethod_1657();
		}
	}
}
