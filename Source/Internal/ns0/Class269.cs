using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns1;
using ns3;
using ns4;
using ns7;

namespace ns0;

internal static class Class269
{
	internal enum Enum12
	{
		enum12,
		enum12_0,
		enum12_1
	}

	[CompilerGenerated]
	internal static class Class270
	{
		public static Action<bool> action_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class271
	{
		public static readonly Class271 class271 = new Class271();

		public static Func<Task?> func_1;

		public static Comparison<(int X, int Y, int Z, Enum6 Type, double Distance)> comparison_1;

		public static Comparison<(double X, double Y, double Z, double DistSq)> comparison_1_0;

		public static Comparison<(double X, double Y, double Z, double DistSq)> comparison_1_1;

		internal async Task? method_1036()
		{
			if (Interlocked.CompareExchange(ref @int, 1, 0) != 0)
			{
				return;
			}
			CancellationToken cancellationToken = Class913.smethod_4218(ref cancellationTokenSource);
			try
			{
				await smethod_1482(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
			}
			finally
			{
				smethod_1477(false);
				Interlocked.Exchange(ref @int, 0);
				try
				{
					ClientCore.smethod_630(-1);
				}
				catch
				{
				}
			}
		}

		internal int method_1037((int X, int Y, int Z, Enum6 Type, double Distance) a, (int X, int Y, int Z, Enum6 Type, double Distance) b)
		{
			return a.Distance.CompareTo(b.Distance);
		}

		internal int method_1038((double X, double Y, double Z, double DistSq) a, (double X, double Y, double Z, double DistSq) b)
		{
			return a.DistSq.CompareTo(b.DistSq);
		}

		internal int method_1039((double X, double Y, double Z, double DistSq) a, (double X, double Y, double Z, double DistSq) b)
		{
			return a.DistSq.CompareTo(b.DistSq);
		}
	}

	[CompilerGenerated]
	internal sealed class Class272
	{
		public (int X, int Y, int Z, Enum6 Type, double Distance) valueTuple_5;

		public (double X, double Y, double Z) valueTuple_3;

		public float @float;

		public float float_0;

		public bool @bool;

		internal bool method_1040(int P_0)
		{
			return Class976.smethod_4612(valueTuple_5.X, valueTuple_5.Y, valueTuple_5.Z, smethod_1483(valueTuple_5.X, valueTuple_5.Y, valueTuple_5.Z, valueTuple_3.X, valueTuple_3.Y, valueTuple_3.Z), valueTuple_3.X, valueTuple_3.Y, valueTuple_3.Z, P_0);
		}

		internal void method_1041(bool P_0)
		{
			if (P_0 != @bool)
			{
				smethod_1477(P_0);
				@bool = P_0;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class273
	{
		public uint @uint;

		public Class272 class272;

		internal bool method_1042()
		{
			if (TimerHelper.smethod_4203(class272.@float, class272.float_0) && ClientCore.smethod_942() != @uint)
			{
				return TimerHelper.smethod_4209();
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class274
	{
		public (int X, int Y, int Z, Enum6 Type, double Distance) valueTuple_5;

		internal bool method_1043()
		{
			Struct75? @struct = ClientCore.smethod_589();
			if (@struct.HasValue && @struct.Value.method_792() && @struct.Value.int_0 == valueTuple_5.X && @struct.Value.int_1 == valueTuple_5.Y)
			{
				return @struct.Value.int_2 == valueTuple_5.Z;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct107
	{
		public long @long;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct108
	{
		public double @double;

		public double double_0;

		public double double_1;

		public List<(double X, double Y, double Z, double DistSq)> list_1;
	}

	[CompilerGenerated]
	internal sealed class Class275
	{
		public CancellationToken cancellationToken;

		internal void method_1044()
		{
			smethod_1497(cancellationToken);
		}
	}

	internal static volatile bool @bool;

	internal static int @int = 0;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static readonly object @object = new object();

	[CompilerGenerated]
	internal static string @string = StringDecryptor.Decode_960();

	[CompilerGenerated]
	internal static int int_0 = 0;

	[CompilerGenerated]
	internal static double @double = 4.5;

	[CompilerGenerated]
	internal static bool bool_0 = true;

	[CompilerGenerated]
	internal static bool bool_1 = true;

	[CompilerGenerated]
	internal static bool bool_2 = false;

	[CompilerGenerated]
	internal static double double_0 = 270.0;

	[CompilerGenerated]
	internal static bool bool_3 = false;

	[CompilerGenerated]
	internal static bool bool_4 = false;

	[CompilerGenerated]
	internal static double double_1 = 360.0;

	internal static string CardId = StringDecryptor.Decode_965();

	internal static readonly (int X, int Y, int Z)[] array = new(int, int, int)[6]
	{
		(1, 0, 0),
		(-1, 0, 0),
		(0, 1, 0),
		(0, -1, 0),
		(0, 0, 1),
		(0, 0, -1)
	};

	internal const double double_2 = 0.3;

	internal const int int_1 = 4;

	internal const int int_2 = 50;

	internal static CancellationTokenSource? cancellationTokenSource_0;

	[SpecialName]
	[CompilerGenerated]
	public static string smethod_1448()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1449(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static int smethod_1450()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1451(int P_0)
	{
		int_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_1452()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1453(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_1454()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1455(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_1456()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1457(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_1458()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1459(bool P_0)
	{
		bool_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_1460()
	{
		return double_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1461(double P_0)
	{
		double_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_1462()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1463(bool P_0)
	{
		bool_3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_1464()
	{
		return bool_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1465(bool P_0)
	{
		bool_4 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_1466()
	{
		return double_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1467(double P_0)
	{
		double_1 = P_0;
	}

	[SpecialName]
	public static bool smethod_1468()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_1469()
	{
		return @int != 0;
	}

	public static void smethod_1470(string P_0, int P_1, double P_2, bool P_3, bool P_4, bool P_5, double P_6, bool P_7)
	{
		lock (@object)
		{
			smethod_1449(string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_960() : P_0.Trim());
			smethod_1451(Math.Clamp(P_1, 0, 8));
			smethod_1453(Math.Clamp(P_2, 1.0, 10.0));
			smethod_1455(P_3);
			smethod_1457(P_4);
			smethod_1459(P_5);
			smethod_1461(Math.Clamp(P_6, 30.0, 1080.0));
			smethod_1463(P_7);
		}
		if (P_7)
		{
			TimerHelper.smethod_4201();
		}
		if (@bool)
		{
			smethod_1474();
		}
	}

	public static void smethod_1471()
	{
		@bool = true;
		ThreadWorker.sproperty_11.method_2215(smethod_1479);
		ThreadWorker.sproperty_11.method_2214(smethod_1479);
		ClientCore.smethod_289();
		ClientCore.smethod_453();
		Class874.smethod_4086();
		CardId = smethod_1475();
		smethod_1474();
		smethod_1496();
	}

	public static void smethod_1472()
	{
		@bool = false;
		ThreadWorker.sproperty_11.method_2215(smethod_1479);
		smethod_1478();
		smethod_1496();
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_961(), StringDecryptor.Decode_0());
		Class549.smethod_2454(StringDecryptor.Decode_961(), null);
	}

	public static void smethod_1473()
	{
		if (@bool && !smethod_1464())
		{
			if (smethod_1469())
			{
				smethod_1478();
				NotificationManager.ShowNotification(StringDecryptor.Decode_962(), 1.0);
			}
			else if (!ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244() && DisposableResource.sproperty_14.method_2281() == 1)
			{
				smethod_1480();
			}
		}
	}

	internal static void smethod_1474()
	{
		string text;
		lock (@object)
		{
			text = smethod_1448();
		}
		Enum6 @enum = smethod_1481(text);
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_961(), text);
		Class549.smethod_2454(StringDecryptor.Decode_961(), (@enum == Enum6.enum6) ? ((Color?)null) : Class565.smethod_2590(@enum));
	}

	internal static string smethod_1475()
	{
		try
		{
			if (Class887.smethod_4178().TryGetValue(StringDecryptor.Decode_82(), out string value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_963(), 130, StringDecryptor.Decode_964());
		}
		return StringDecryptor.Decode_965();
	}

	internal static bool smethod_1476()
	{
		string text = CardId.ToLowerInvariant();
		if (!(text == StringDecryptor.Decode_965()))
		{
			if (text == StringDecryptor.Decode_966())
			{
				return Class874.smethod_4079();
			}
			return false;
		}
		return Class874.smethod_4077();
	}

	internal static void smethod_1477(bool P_0)
	{
		string text = CardId.ToLowerInvariant();
		if (!(text == StringDecryptor.Decode_965()))
		{
			if (!(text == StringDecryptor.Decode_966()))
			{
				if (text == StringDecryptor.Decode_967())
				{
					MemoryPool.smethod_4015(P_0 ? 32 : 64);
					return;
				}
				short num = UtilityHelper.smethod_4012(CardId);
				if (num != 0)
				{
					MemoryPool.smethod_4017(num, P_0);
				}
				else
				{
					MemoryPool.smethod_4015(P_0 ? 2 : 4);
				}
			}
			else
			{
				MemoryPool.smethod_4015(P_0 ? 8 : 16);
			}
		}
		else
		{
			MemoryPool.smethod_4015(P_0 ? 2 : 4);
		}
	}

	internal static void smethod_1478()
	{
		cancellationTokenSource?.Cancel();
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
		if (@int != 0)
		{
			smethod_1477(false);
		}
		Interlocked.Exchange(ref @int, 0);
		try
		{
			ClientCore.smethod_630(-1);
		}
		catch
		{
		}
	}

	internal static void smethod_1479(bool P_0)
	{
		if (P_0 && @int != 0)
		{
			smethod_1478();
		}
	}

	public static void smethod_1480()
	{
		Task.Run(async delegate
		{
			if (Interlocked.CompareExchange(ref @int, 1, 0) != 0)
			{
				return;
			}
			CancellationToken cancellationToken = Class913.smethod_4218(ref cancellationTokenSource);
			try
			{
				await smethod_1482(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
			}
			finally
			{
				smethod_1477(false);
				Interlocked.Exchange(ref @int, 0);
				try
				{
					ClientCore.smethod_630(-1);
				}
				catch
				{
				}
			}
		});
	}

	internal static Enum6 smethod_1481(string P_0)
	{
		string text = P_0.ToLowerInvariant();
		if (text.Contains(StringDecryptor.Decode_586()))
		{
			return Enum6.enum6_0;
		}
		if (text.Contains(StringDecryptor.Decode_968()) || text.Contains(StringDecryptor.Decode_969()))
		{
			return Enum6.enum6_1;
		}
		if (text.Contains(StringDecryptor.Decode_970()))
		{
			return Enum6.enum6_2;
		}
		if (text.Contains(StringDecryptor.Decode_587()))
		{
			return Enum6.enum6_3;
		}
		if (text.Contains(StringDecryptor.Decode_757()))
		{
			return Enum6.enum6_4;
		}
		if (text.Contains(StringDecryptor.Decode_971()))
		{
			return Enum6.enum6_5;
		}
		if (text.Contains(StringDecryptor.Decode_972()))
		{
			return Enum6.enum6_6;
		}
		if (text.Contains(StringDecryptor.Decode_973()))
		{
			return Enum6.enum6_7;
		}
		if (text.Contains(StringDecryptor.Decode_684()))
		{
			return Enum6.enum6_8;
		}
		return Enum6.enum6;
	}

	internal static async Task smethod_1482(CancellationToken P_0)
	{
		Class272 @class = new Class272();
		if (!WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || DisposableResource.sproperty_14.method_2281() != 1)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_3465(), 1.5);
			return;
		}
		double num = 1.62;
		double num2 = tuple.Value.Item1;
		double num3 = (double)tuple.Value.Item2 - num;
		double num4 = tuple.Value.Item3;
		double num5 = num2;
		double num6 = num3 + 1.62;
		double num7 = num4;
		ClientCore.smethod_289();
		string text;
		double num8;
		bool flag;
		bool flag2;
		bool flag3;
		double num9;
		bool flag4;
		lock (@object)
		{
			text = smethod_1448();
			num8 = smethod_1452();
			flag = smethod_1454();
			flag2 = smethod_1456();
			flag3 = smethod_1458();
			num9 = smethod_1460();
			flag4 = smethod_1462();
		}
		int num10 = Class881.smethod_4130();
		if (num10 < 0)
		{
			Class881.smethod_4133(StringDecryptor.Decode_961(), StringDecryptor.Decode_573());
			return;
		}
		Enum6 @enum = smethod_1481(text);
		Dictionary<(int, int, int), string> world;
		List<(int, int, int, Enum6, double)> list = smethod_1485(num5, num6, num7, num8, @enum, out world);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (list.Count == 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3466());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3467());
			defaultInterpolatedStringHandler.AppendFormatted(num8, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1202());
			NotificationManager.ShowNotification(defaultInterpolatedStringHandler.ToStringAndClear(), 1.5);
			return;
		}
		if (!smethod_1487(list, world, num5, num6, num7, out @class.valueTuple_5, out List<(double X, double Y, double Z)> aimPoints))
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_3468() + text + StringDecryptor.Decode_3469(), 2.0);
			return;
		}
		(float Yaw, float Pitch)? orig = ClientCore.smethod_411();
		int num11 = ClientCore.smethod_969();
		if (num11 < 0 || num11 > 8)
		{
			num11 = ClientCore.smethod_631();
		}
		float num12 = 0f;
		float num13 = 0f;
		bool flag5 = false;
		bool flag6 = false;
		@class.@float = 0f;
		@class.float_0 = 0f;
		@class.valueTuple_3 = default((double, double, double));
		if (flag4 && aimPoints.Count > 0)
		{
			Class272 class272 = default!;
			var (num14, num15, num16) = aimPoints[0];
			class272.valueTuple_3 = (X: num14, Y: num15, Z: num16);
			(float, float) tuple3 = TimerHelper.smethod_4204(num5, num6, num7, num14, num15, num16);
			class272.@float = tuple3.Item1;
			class272.float_0 = tuple3.Item2;
			uint @uint = ClientCore.smethod_942();
			if (TimerHelper.smethod_4203(class272.@float, class272.float_0))
			{
				if (await smethod_1484(() => TimerHelper.smethod_4203(class272.@float, class272.float_0) && ClientCore.smethod_942() != @uint && TimerHelper.smethod_4209(), 300, P_0).ConfigureAwait(continueOnCapturedContext: false) && class272.method_1040(500))
				{
					flag6 = true;
					flag5 = true;
				}
				else
				{
					TimerHelper.smethod_4208();
				}
			}
		}
		foreach (var item4 in (List<(double, double, double)>)(flag6 ? ((IList)new List<(double, double, double)>()) : ((IList)aimPoints)))
		{
			double item = item4.Item1;
			double item2 = item4.Item2;
			double item3 = item4.Item3;
			P_0.ThrowIfCancellationRequested();
			var (num17, num18) = AimCalculator.smethod_4256(num5, num6, num7, item, item2, item3);
			if (float.IsFinite(num17) && float.IsFinite(num18))
			{
				if (flag3)
				{
					await smethod_1494(num17, num18, num9, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					ClientCore.smethod_412(num17, num18);
				}
				(int X, int Y, int Z, Enum6 Type, double Distance) valueTuple_5 = @class.valueTuple_5;
				if (await smethod_1484(delegate
				{
					Struct75? struct3 = ClientCore.smethod_589();
					return struct3.HasValue && struct3.Value.method_792() && struct3.Value.int_0 == valueTuple_5.X && struct3.Value.int_1 == valueTuple_5.Y && struct3.Value.int_2 == valueTuple_5.Z;
				}, 200, P_0).ConfigureAwait(continueOnCapturedContext: false))
				{
					num12 = num17;
					num13 = num18;
					flag5 = true;
					break;
				}
			}
		}
		if (!flag5)
		{
			if (flag2)
			{
				await smethod_1493(orig, flag3, num9, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			NotificationManager.ShowNotification(StringDecryptor.Decode_3470() + text + StringDecryptor.Decode_3471(), 1.5);
			return;
		}
		string text2 = @class.valueTuple_5.Type.ToString();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3472());
		defaultInterpolatedStringHandler.AppendFormatted(text2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_16());
		defaultInterpolatedStringHandler.AppendFormatted(@class.valueTuple_5.Distance, StringDecryptor.Decode_1048());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3473());
		NotificationManager.ShowNotification(defaultInterpolatedStringHandler.ToStringAndClear(), 1.2);
		if (num11 != num10)
		{
			ClientCore.smethod_630(num10);
			await MemoryPool.smethod_4018((num10 + 1).ToString(), 10, P_0).ConfigureAwait(continueOnCapturedContext: false);
			await Task.Delay(25, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		bool flag11 = false;
		@class.@bool = false;
		CardId = smethod_1475();
		smethod_1477(false);
		try
		{
			Struct107 @struct = default(Struct107);
			@struct.@long = Stopwatch.GetTimestamp();
			int num19 = ClientCore.smethod_823();
			(float Yaw, float Pitch)? tuple5 = ClientCore.smethod_411();
			double num20 = -1.0;
			Class874.smethod_4086();
			bool flag12 = smethod_1476();
			bool flag13 = false;
			double num21 = -1.0;
			int num22 = 0;
			while (smethod_1500(ref @struct) < 6.0)
			{
				P_0.ThrowIfCancellationRequested();
				if (flag6)
				{
					TimerHelper.smethod_4203(@class.@float, @class.float_0);
					@class.method_1040(150);
				}
				int num23 = ClientCore.smethod_823();
				if (!flag6 && num23 != num19)
				{
					num19 = num23;
					@class.method_1041(false);
					ClientCore.smethod_412(num12, num13);
					await Task.Delay(35, P_0).ConfigureAwait(continueOnCapturedContext: false);
					tuple5 = ClientCore.smethod_411();
					continue;
				}
				string text3 = ClientCore.smethod_430(@class.valueTuple_5.X, @class.valueTuple_5.Y, @class.valueTuple_5.Z);
				if (text3 != null && ClientCore.smethod_446(text3))
				{
					flag7 = true;
					break;
				}
				if (text3 != null && smethod_1486(text3) != @class.valueTuple_5.Type)
				{
					flag9 = true;
					break;
				}
				(float, float, float, nint)? tuple6 = ClientCore.smethod_690();
				if (tuple6.HasValue)
				{
					double num24 = tuple6.Value.Item1;
					double num25 = (double)tuple6.Value.Item2 - num + 1.62;
					double num26 = tuple6.Value.Item3;
					double num27 = (double)@class.valueTuple_5.X + 0.5 - num24;
					double num28 = (double)@class.valueTuple_5.Y + 0.5 - num25;
					double num29 = (double)@class.valueTuple_5.Z + 0.5 - num26;
					double num30 = num8 + 1.0;
					if (num27 * num27 + num28 * num28 + num29 * num29 > num30 * num30)
					{
						flag11 = true;
						break;
					}
				}
				Struct75? struct2 = ClientCore.smethod_589();
				if (flag6 || (struct2.HasValue && struct2.Value.method_792() && struct2.Value.int_0 == @class.valueTuple_5.X && struct2.Value.int_1 == @class.valueTuple_5.Y && struct2.Value.int_2 == @class.valueTuple_5.Z))
				{
					num20 = -1.0;
					@class.method_1041(true);
					if (!flag13 && ClientCore.smethod_285())
					{
						flag13 = true;
						num21 = -1.0;
					}
					bool flag14 = smethod_1476();
					if (flag12 && !flag14)
					{
						smethod_1477(true);
					}
					flag12 = flag14;
					if (!flag13)
					{
						if (num21 < 0.0)
						{
							num21 = smethod_1500(ref @struct);
						}
						else if (smethod_1500(ref @struct) - num21 > 0.6 && num22 < 3)
						{
							smethod_1477(false);
							await Task.Delay(30, P_0).ConfigureAwait(continueOnCapturedContext: false);
							smethod_1477(true);
							num21 = smethod_1500(ref @struct);
							num22++;
						}
					}
				}
				else
				{
					flag12 = smethod_1476();
					@class.method_1041(false);
					if (num20 < 0.0)
					{
						num20 = smethod_1500(ref @struct);
					}
				}
				(float, float)? tuple7 = ClientCore.smethod_411();
				if (!flag6)
				{
					if (smethod_1500(ref @struct) < 0.15 || !tuple5.HasValue)
					{
						(float, float)? tuple8 = tuple5;
						if (!tuple8.HasValue)
						{
							tuple5 = tuple7;
						}
					}
					else if (tuple7.HasValue && (Math.Abs(AimCalculator.smethod_4260(tuple7.Value.Item1 - tuple5.Value.Yaw)) > MathF.PI / 45f || Math.Abs(tuple7.Value.Item2 - tuple5.Value.Pitch) > MathF.PI / 45f))
					{
						flag8 = true;
						break;
					}
				}
				if (num20 >= 0.0 && smethod_1500(ref @struct) - num20 > 0.5)
				{
					flag10 = true;
					break;
				}
				await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		finally
		{
			if (@class.@bool)
			{
				smethod_1477(false);
			}
			if (flag6)
			{
				Class976.smethod_4613();
				TimerHelper.smethod_4208();
			}
		}
		if (flag7)
		{
			Class565.smethod_2599(@class.valueTuple_5.X, @class.valueTuple_5.Y, @class.valueTuple_5.Z);
		}
		await Task.Delay(25, P_0).ConfigureAwait(continueOnCapturedContext: false);
		if (flag && num11 >= 0 && num11 <= 8 && num11 != num10)
		{
			ClientCore.smethod_630(num11);
			await MemoryPool.smethod_4018((num11 + 1).ToString(), 10, P_0).ConfigureAwait(continueOnCapturedContext: false);
			await Task.Delay(50, P_0).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				ClientCore.smethod_630(-1);
			}
			catch
			{
			}
		}
		else
		{
			try
			{
				ClientCore.smethod_630(-1);
			}
			catch
			{
			}
		}
		if (flag2 && !flag8 && !flag6)
		{
			await smethod_1493(orig, flag3, num9, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		NotificationManager.ShowNotification(flag7 ? (StringDecryptor.Decode_3468() + text2 + StringDecryptor.Decode_3479()) : (flag8 ? StringDecryptor.Decode_3478() : (flag9 ? StringDecryptor.Decode_3477() : (flag11 ? StringDecryptor.Decode_3476() : (flag10 ? StringDecryptor.Decode_3475() : (StringDecryptor.Decode_3468() + text2 + StringDecryptor.Decode_3474()))))), 1.5);
	}

	internal static int smethod_1483(int P_0, int P_1, int P_2, double P_3, double P_4, double P_5)
	{
		double num = P_3 - ((double)P_0 + 0.5);
		double num2 = P_4 - ((double)P_1 + 0.5);
		double num3 = P_5 - ((double)P_2 + 0.5);
		double num4 = Math.Abs(num);
		double num5 = Math.Abs(num2);
		double num6 = Math.Abs(num3);
		if (num5 >= num4 && num5 >= num6)
		{
			return (!(num2 < 0.0)) ? 1 : 0;
		}
		if (num6 >= num4)
		{
			if (!(num3 < 0.0))
			{
				return 3;
			}
			return 2;
		}
		if (!(num < 0.0))
		{
			return 5;
		}
		return 4;
	}

	internal static async Task<bool> smethod_1484(Func<bool> P_0, int P_1, CancellationToken P_2)
	{
		long num = Environment.TickCount64 + P_1;
		while (Environment.TickCount64 < num)
		{
			if (P_0())
			{
				return true;
			}
			await Task.Delay(10, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		return P_0();
	}

	internal static List<(int X, int Y, int Z, Enum6 Type, double Distance)> smethod_1485(double P_0, double P_1, double P_2, double P_3, Enum6 P_4, out Dictionary<(int X, int Y, int Z), string?> world)
	{
		int num = (int)Math.Ceiling(P_3) + 1;
		int num2 = (int)Math.Floor(P_0);
		int num3 = (int)Math.Floor(P_1);
		int num4 = (int)Math.Floor(P_2);
		List<(int, int, int)> list = new List<(int, int, int)>((2 * num + 1) * (2 * num + 1) * (2 * num + 1));
		for (int i = num2 - num; i <= num2 + num; i++)
		{
			for (int j = num3 - num; j <= num3 + num; j++)
			{
				for (int k = num4 - num; k <= num4 + num; k++)
				{
					list.Add((i, j, k));
				}
			}
		}
		world = new Dictionary<(int, int, int), string>(list.Count);
		List<(int, int, int, Enum6, double)> list2 = new List<(int, int, int, Enum6, double)>();
		foreach (var (key, tuple3) in ClientCore.smethod_434(list))
		{
			world[key] = tuple3.Item1;
			if (tuple3.Item1 == null)
			{
				continue;
			}
			Enum6 @enum = smethod_1486(tuple3.Item1);
			if (@enum != Enum6.enum6 && (P_4 == Enum6.enum6 || @enum == P_4))
			{
				double num5 = (double)key.Item1 + 0.5 - P_0;
				double num6 = (double)key.Item2 + 0.5 - P_1;
				double num7 = (double)key.Item3 + 0.5 - P_2;
				double num8 = Math.Sqrt(num5 * num5 + num6 * num6 + num7 * num7);
				if (num8 <= P_3)
				{
					list2.Add((key.Item1, key.Item2, key.Item3, @enum, num8));
				}
			}
		}
		list2.Sort(((int X, int Y, int Z, Enum6 Type, double Distance) a, (int X, int Y, int Z, Enum6 Type, double Distance) b) => a.Distance.CompareTo(b.Distance));
		return list2;
	}

	internal static Enum6 smethod_1486(string P_0)
	{
		string text = P_0.ToLowerInvariant();
		if (!text.Contains(StringDecryptor.Decode_974()) && !text.Contains(StringDecryptor.Decode_695()))
		{
			return Enum6.enum6;
		}
		if (text.Contains(StringDecryptor.Decode_695()))
		{
			return Enum6.enum6_1;
		}
		if (text.Contains(StringDecryptor.Decode_586()))
		{
			return Enum6.enum6_0;
		}
		if (text.Contains(StringDecryptor.Decode_757()))
		{
			return Enum6.enum6_4;
		}
		if (text.Contains(StringDecryptor.Decode_970()))
		{
			return Enum6.enum6_2;
		}
		if (text.Contains(StringDecryptor.Decode_587()))
		{
			return Enum6.enum6_3;
		}
		if (text.Contains(StringDecryptor.Decode_971()))
		{
			return Enum6.enum6_5;
		}
		if (text.Contains(StringDecryptor.Decode_972()))
		{
			return Enum6.enum6_6;
		}
		if (text.Contains(StringDecryptor.Decode_973()))
		{
			return Enum6.enum6_7;
		}
		if (text.Contains(StringDecryptor.Decode_684()))
		{
			return Enum6.enum6_8;
		}
		return Enum6.enum6;
	}

	internal static bool smethod_1487(List<(int X, int Y, int Z, Enum6 Type, double Distance)> candidates, Dictionary<(int X, int Y, int Z), string?> world, double P_2, double P_3, double P_4, out (int X, int Y, int Z, Enum6 Type, double Distance) chosen, out List<(double X, double Y, double Z)> aimPoints)
	{
		chosen = default((int, int, int, Enum6, double));
		aimPoints = new List<(double, double, double)>();
		string value;
		bool flag = world.TryGetValue(((int)Math.Floor(P_2), (int)Math.Floor(P_3), (int)Math.Floor(P_4)), out value) && value != null;
		foreach (var candidate in candidates)
		{
			if (!flag)
			{
				chosen = candidate;
				aimPoints = smethod_1491(candidate.X, candidate.Y, candidate.Z, P_2, P_3, P_4);
				return true;
			}
			List<(double, double, double)> list = new List<(double, double, double)>(3);
			foreach (var item in smethod_1490(world, candidate.X, candidate.Y, candidate.Z, P_2, P_3, P_4))
			{
				if (smethod_1492(world, P_2, P_3, P_4, item.X, item.Y, item.Z, candidate.X, candidate.Y, candidate.Z) == Enum12.enum12)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				chosen = candidate;
				aimPoints = list;
				return true;
			}
		}
		return false;
	}

	internal static string? smethod_1488(Dictionary<(int X, int Y, int Z), string?> world, int P_1, int P_2, int P_3)
	{
		if (!world.TryGetValue((P_1, P_2, P_3), out string value))
		{
			return ClientCore.smethod_430(P_1, P_2, P_3);
		}
		return value;
	}

	internal static bool smethod_1489(string? P_0)
	{
		if (P_0 != null)
		{
			if (!ClientCore.smethod_446(P_0) && !P_0.Contains(StringDecryptor.Decode_975(), StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Contains(StringDecryptor.Decode_976(), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal static List<(double X, double Y, double Z)> smethod_1490(Dictionary<(int X, int Y, int Z), string?> world, int P_1, int P_2, int P_3, double P_4, double P_5, double P_6)
	{
		List<(double, double, double, double)> list = new List<(double, double, double, double)>(3);
		(int, int, int)[] array = Class269.array;
		for (int i = 0; i < array.Length; i++)
		{
			var (num, num2, num3) = array[i];
			if (((num > 0) ? (P_4 > (double)(P_1 + 1)) : ((num < 0) ? (P_4 < (double)P_1) : ((num2 > 0) ? (P_5 > (double)(P_2 + 1)) : ((num2 < 0) ? (P_5 < (double)P_2) : ((num3 > 0) ? (P_6 > (double)(P_3 + 1)) : (P_6 < (double)P_3)))))) && smethod_1489(smethod_1488(world, P_1 + num, P_2 + num2, P_3 + num3)))
			{
				double num4 = (double)P_1 + 0.5 + (double)num * 0.45;
				double num5 = (double)P_2 + 0.5 + (double)num2 * 0.45;
				double num6 = (double)P_3 + 0.5 + (double)num3 * 0.45;
				double num7 = num4 - P_4;
				double num8 = num5 - P_5;
				double num9 = num6 - P_6;
				list.Add((num4, num5, num6, num7 * num7 + num8 * num8 + num9 * num9));
			}
		}
		list.Sort(((double X, double Y, double Z, double DistSq) a, (double X, double Y, double Z, double DistSq) b) => a.DistSq.CompareTo(b.DistSq));
		List<(double, double, double)> list2 = new List<(double, double, double)>(list.Count);
		foreach (var item in list)
		{
			list2.Add((item.Item1, item.Item2, item.Item3));
		}
		return list2;
	}

	internal static List<(double X, double Y, double Z)> smethod_1491(int P_0, int P_1, int P_2, double P_3, double P_4, double P_5)
	{
		Struct108 @struct = default(Struct108);
		@struct.@double = P_3;
		@struct.double_0 = P_4;
		@struct.double_1 = P_5;
		@struct.list_1 = new List<(double, double, double, double)>(3);
		if (@struct.double_0 > (double)(P_1 + 1))
		{
			smethod_1501((double)P_0 + 0.5, (double)P_1 + 0.95, (double)P_2 + 0.5, ref @struct);
		}
		if (@struct.double_0 < (double)P_1)
		{
			smethod_1501((double)P_0 + 0.5, (double)P_1 + 0.05, (double)P_2 + 0.5, ref @struct);
		}
		if (@struct.@double > (double)(P_0 + 1))
		{
			smethod_1501((double)P_0 + 0.95, (double)P_1 + 0.5, (double)P_2 + 0.5, ref @struct);
		}
		if (@struct.@double < (double)P_0)
		{
			smethod_1501((double)P_0 + 0.05, (double)P_1 + 0.5, (double)P_2 + 0.5, ref @struct);
		}
		if (@struct.double_1 > (double)(P_2 + 1))
		{
			smethod_1501((double)P_0 + 0.5, (double)P_1 + 0.5, (double)P_2 + 0.95, ref @struct);
		}
		if (@struct.double_1 < (double)P_2)
		{
			smethod_1501((double)P_0 + 0.5, (double)P_1 + 0.5, (double)P_2 + 0.05, ref @struct);
		}
		if (@struct.list_1.Count == 0)
		{
			smethod_1501((double)P_0 + 0.5, (double)P_1 + 0.5, (double)P_2 + 0.5, ref @struct);
		}
		@struct.list_1.Sort(((double X, double Y, double Z, double DistSq) a, (double X, double Y, double Z, double DistSq) b) => a.DistSq.CompareTo(b.DistSq));
		List<(double, double, double)> list = new List<(double, double, double)>(@struct.list_1.Count);
		foreach (var item in @struct.list_1)
		{
			list.Add((item.X, item.Y, item.Z));
		}
		return list;
	}

	internal static Enum12 smethod_1492(Dictionary<(int X, int Y, int Z), string?> world, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, int P_7, int P_8, int P_9)
	{
		double num = P_4 - P_1;
		double num2 = P_5 - P_2;
		double num3 = P_6 - P_3;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (num4 < 1E-06)
		{
			return Enum12.enum12;
		}
		num /= num4;
		num2 /= num4;
		num3 /= num4;
		int num5 = (int)Math.Floor(P_1);
		int num6 = (int)Math.Floor(P_2);
		int num7 = (int)Math.Floor(P_3);
		int num8 = Math.Sign(num);
		int num9 = Math.Sign(num2);
		int num10 = Math.Sign(num3);
		double num11 = ((num > 0.0) ? (((double)(num5 + 1) - P_1) / num) : ((num < 0.0) ? ((P_1 - (double)num5) / (0.0 - num)) : double.PositiveInfinity));
		double num12 = ((num2 > 0.0) ? (((double)(num6 + 1) - P_2) / num2) : ((num2 < 0.0) ? ((P_2 - (double)num6) / (0.0 - num2)) : double.PositiveInfinity));
		double num13 = ((num3 > 0.0) ? (((double)(num7 + 1) - P_3) / num3) : ((num3 < 0.0) ? ((P_3 - (double)num7) / (0.0 - num3)) : double.PositiveInfinity));
		double num14 = ((num != 0.0) ? (1.0 / Math.Abs(num)) : double.PositiveInfinity);
		double num15 = ((num2 != 0.0) ? (1.0 / Math.Abs(num2)) : double.PositiveInfinity);
		double num16 = ((num3 != 0.0) ? (1.0 / Math.Abs(num3)) : double.PositiveInfinity);
		bool flag = false;
		for (int i = 0; i < 64; i++)
		{
			if (num5 == P_7 && num6 == P_8 && num7 == P_9)
			{
				if (!flag)
				{
					return Enum12.enum12;
				}
				return Enum12.enum12_0;
			}
			if (num11 < num12 && num11 < num13)
			{
				if (num11 > num4)
				{
					break;
				}
				num5 += num8;
				num11 += num14;
			}
			else if (num12 < num13)
			{
				if (num12 > num4)
				{
					break;
				}
				num6 += num9;
				num12 += num15;
			}
			else
			{
				if (num13 > num4)
				{
					break;
				}
				num7 += num10;
				num13 += num16;
			}
			if (num5 == P_7 && num6 == P_8 && num7 == P_9)
			{
				if (!flag)
				{
					return Enum12.enum12;
				}
				return Enum12.enum12_0;
			}
			string text = smethod_1488(world, num5, num6, num7);
			if (text == null)
			{
				flag = true;
			}
			else if (!smethod_1489(text))
			{
				return Enum12.enum12_1;
			}
		}
		if (!flag)
		{
			return Enum12.enum12;
		}
		return Enum12.enum12_0;
	}

	internal static async Task smethod_1493((float Yaw, float Pitch)? orig, bool P_1, double P_2, CancellationToken P_3)
	{
		if (orig.HasValue && float.IsFinite(orig.Value.Yaw) && float.IsFinite(orig.Value.Pitch))
		{
			if (P_1)
			{
				await smethod_1494(orig.Value.Yaw, orig.Value.Pitch, P_2, P_3).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				ClientCore.smethod_412(orig.Value.Yaw, orig.Value.Pitch);
			}
		}
	}

	internal static async Task smethod_1494(float P_0, float P_1, double P_2, CancellationToken P_3)
	{
		(float, float)? tuple = ClientCore.smethod_411();
		if (!tuple.HasValue || !float.IsFinite(tuple.Value.Item1) || !float.IsFinite(tuple.Value.Item2))
		{
			ClientCore.smethod_412(P_0, P_1);
			return;
		}
		float item = tuple.Value.Item1;
		float item2 = tuple.Value.Item2;
		float num = AimCalculator.smethod_4260(P_0 - item);
		float num2 = P_1 - item2;
		double num3 = Math.Sqrt(num * num + num2 * num2) * (180.0 / Math.PI);
		if (num3 < 0.3)
		{
			ClientCore.smethod_412(item + num, P_1);
			return;
		}
		double num4 = P_2 * (0.85 + Random.Shared.NextDouble() * 0.3);
		double num5 = Math.Clamp(num3 / num4 * 1.5, 0.08, 2.5);
		long timestamp = Stopwatch.GetTimestamp();
		double num6 = Stopwatch.Frequency;
		while (true)
		{
			P_3.ThrowIfCancellationRequested();
			double num7 = Math.Min(1.0, (double)(Stopwatch.GetTimestamp() - timestamp) / num6 / num5);
			double num8 = num7 * num7 * (3.0 - 2.0 * num7);
			double num9 = num7 * num7 * num7 * (num7 * (num7 * 6.0 - 15.0) + 10.0);
			ClientCore.smethod_412(item + (float)((double)num * num8), item2 + (float)((double)num2 * num9));
			if (num7 >= 1.0)
			{
				break;
			}
			await Task.Delay(5, P_3).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public static void smethod_1495(bool P_0, double P_1)
	{
		smethod_1465(P_0);
		smethod_1467(Math.Clamp(P_1, 60.0, 1440.0));
		if (P_0)
		{
			smethod_1478();
		}
		smethod_1496();
	}

	internal static void smethod_1496()
	{
		bool flag = @bool && smethod_1464();
		lock (@object)
		{
			if (flag == (cancellationTokenSource_0 != null))
			{
				return;
			}
			if (!flag)
			{
				cancellationTokenSource_0.Cancel();
				cancellationTokenSource_0.Dispose();
				cancellationTokenSource_0 = null;
				return;
			}
			cancellationTokenSource_0 = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource_0.Token;
			Thread thread = new Thread((ThreadStart)delegate
			{
				smethod_1497(cancellationToken);
			});
			thread.IsBackground = true;
			thread.Name = StringDecryptor.Decode_977();
			thread.Priority = ThreadPriority.AboveNormal;
			thread.Start();
		}
	}

	internal static void smethod_1497(CancellationToken P_0)
	{
		(int, int, int)? tuple = null;
		long num = 0L;
		long num2 = Stopwatch.GetTimestamp();
		while (!P_0.IsCancellationRequested)
		{
			Thread.Sleep(4);
			long timestamp = Stopwatch.GetTimestamp();
			double num3 = Math.Min(0.05, (double)(timestamp - num2) / (double)Stopwatch.Frequency);
			num2 = timestamp;
			try
			{
				if (smethod_1469() || !smethod_1476() || ThreadWorker.sproperty_11.method_2210() || !WindowManager.sproperty_12.method_2244() || DisposableResource.sproperty_14.method_2281() != 1)
				{
					tuple = null;
					continue;
				}
				Struct75? @struct = ClientCore.smethod_589();
				bool flag = @struct?.method_794() ?? false;
				long tickCount = Environment.TickCount64;
				if (!tuple.HasValue)
				{
					if (flag && tickCount >= num)
					{
						num = tickCount + 50;
						Struct75 value = @struct.Value;
						if (smethod_1498(value.int_0, value.int_1, value.int_2))
						{
							tuple = (value.int_0, value.int_1, value.int_2);
							num = tickCount + 50;
						}
					}
					continue;
				}
				(int, int, int) value2 = tuple.Value;
				if (tickCount < num)
				{
					goto IL_015d;
				}
				num = tickCount + 50;
				if (smethod_1498(value2.Item1, value2.Item2, value2.Item3))
				{
					goto IL_015d;
				}
				tuple = null;
				goto end_IL_003f;
				IL_015d:
				if (flag && @struct.Value.int_0 == value2.Item1 && @struct.Value.int_1 == value2.Item2 && @struct.Value.int_2 == value2.Item3)
				{
					continue;
				}
				(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
				(float, float)? tuple3 = ClientCore.smethod_411();
				if (!tuple2.HasValue || !tuple3.HasValue || !float.IsFinite(tuple3.Value.Item1) || !float.IsFinite(tuple3.Value.Item2))
				{
					continue;
				}
				double num4 = tuple2.Value.Item1;
				double num5 = (double)tuple2.Value.Item2 - 1.62 + 1.62;
				double num6 = tuple2.Value.Item3;
				double num7 = (double)value2.Item1 + 0.5;
				double num8 = (double)value2.Item2 + 0.5;
				double num9 = (double)value2.Item3 + 0.5;
				double num10 = Math.Sqrt((num7 - num4) * (num7 - num4) + (num8 - num5) * (num8 - num5) + (num9 - num6) * (num9 - num6));
				double num11;
				lock (@object)
				{
					num11 = smethod_1452();
				}
				if (num10 > num11 + 1.0 || num10 < 0.6)
				{
					tuple = null;
					continue;
				}
				var (num12, num13) = AimCalculator.smethod_4256(num4, num5, num6, num7, num8, num9);
				if (!float.IsFinite(num12) || !float.IsFinite(num13))
				{
					continue;
				}
				double num14 = Math.Atan2(0.3, num10);
				double val = Math.Sqrt((num7 - num4) * (num7 - num4) + (num9 - num6) * (num9 - num6));
				double num15 = Math.Atan2(0.3, Math.Max(val, 0.3));
				double value3 = AimCalculator.smethod_4260(tuple3.Value.Item1 - num12);
				double value4 = tuple3.Value.Item2 - num13;
				double num16 = (double)num12 + Math.Clamp(value3, 0.0 - num15, num15);
				double num17 = (double)num13 + Math.Clamp(value4, 0.0 - num14, num14);
				double num18 = AimCalculator.smethod_4260((float)(num16 - (double)tuple3.Value.Item1));
				double num19 = num17 - (double)tuple3.Value.Item2;
				double num20 = Math.Sqrt(num18 * num18 + num19 * num19);
				if (!(num20 < 0.0001))
				{
					double num21;
					lock (@object)
					{
						num21 = smethod_1466();
					}
					double num22 = num21 * (Math.PI / 180.0) * num3;
					double num23 = ((num20 <= num22) ? 1.0 : (num22 / num20));
					ClientCore.smethod_412((float)((double)tuple3.Value.Item1 + num18 * num23), (float)((double)tuple3.Value.Item2 + num19 * num23));
				}
				end_IL_003f:;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_963(), 926, StringDecryptor.Decode_978());
			}
		}
	}

	internal static bool smethod_1498(int P_0, int P_1, int P_2)
	{
		string text = ClientCore.smethod_430(P_0, P_1, P_2);
		if (text == null)
		{
			return false;
		}
		Enum6 @enum = smethod_1486(text);
		if (@enum == Enum6.enum6)
		{
			return false;
		}
		string text2;
		lock (@object)
		{
			text2 = smethod_1448();
		}
		Enum6 enum2 = smethod_1481(text2);
		if (enum2 != Enum6.enum6)
		{
			return @enum == enum2;
		}
		return true;
	}

	internal static void smethod_1499()
	{
		Class276 @class = Class276.smethod_1502();
		smethod_1470(@class.property_74, @class.property_81, @class.property_75, @class.property_78, @class.property_79, @class.property_77 < 730, @class.property_77, @class.property_76);
		smethod_1495(@class.property_73, @class.property_80);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_54()))
		{
			smethod_1471();
		}
		else
		{
			smethod_1472();
		}
	}

	[CompilerGenerated]
	internal static double smethod_1500(ref Struct107 P_0)
	{
		return (double)(Stopwatch.GetTimestamp() - P_0.@long) / (double)Stopwatch.Frequency;
	}

	[CompilerGenerated]
	internal static void smethod_1501(double P_0, double P_1, double P_2, ref Struct108 P_3)
	{
		double num = P_0 - P_3.@double;
		double num2 = P_1 - P_3.double_0;
		double num3 = P_2 - P_3.double_1;
		P_3.list_1.Add((P_0, P_1, P_2, num * num + num2 * num2 + num3 * num3));
	}
}
