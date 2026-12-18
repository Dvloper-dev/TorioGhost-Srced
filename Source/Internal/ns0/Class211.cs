using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;
using ns6;

namespace ns0;

internal static class Class211
{
	internal struct Struct83 : IEquatable<Struct83>
	{
		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal int int_0;

		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal bool @bool;

		public Struct83(int P_0, int P_1, string P_2, bool P_3)
		{
			@int = P_0;
			int_0 = P_1;
			@string = P_2;
			@bool = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_943()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_944(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_945()
		{
			return int_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_946(int P_0)
		{
			int_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_947()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_948(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_949()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_950(bool P_0)
		{
			@bool = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3431());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_951(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_951(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3432());
			P_0.Append(method_943().ToString());
			P_0.Append(StringDecryptor.Decode_3433());
			P_0.Append(method_945().ToString());
			P_0.Append(StringDecryptor.Decode_1265());
			P_0.Append((object?)method_947());
			P_0.Append(StringDecryptor.Decode_3434());
			P_0.Append(method_949().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct83 P_0, Struct83 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct83 P_0, Struct83 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct83)
			{
				return Equals((Struct83)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct83 P_0)
		{
			if (EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0) && EqualityComparer<string>.Default.Equals(@string, P_0.@string))
			{
				return EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_952(out int P_0, out int P_1, out string P_2, out bool P_3)
		{
			P_0 = method_943();
			P_1 = method_945();
			P_2 = method_947();
			P_3 = method_949();
		}
	}

	[CompilerGenerated]
	internal static class Class212
	{
		public static Func<bool> func_1;

		public static Func<CancellationToken, Task<bool>> func_2;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class213
	{
		public static readonly Class213 class213 = new Class213();

		public static Func<CancellationToken, Task<bool>> func_2;

		internal async Task<bool> method_953(CancellationToken P_0)
		{
			await Task.Delay(smethod_1264(), P_0).ConfigureAwait(continueOnCapturedContext: false);
			return await smethod_1270(P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[CompilerGenerated]
	internal sealed class Class214
	{
		public CancellationToken cancellationToken;

		internal Task? method_954()
		{
			return smethod_1267(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class215
	{
		public List<Struct83> list_1;

		internal bool method_955()
		{
			Class216 @class = new Class216
			{
				array = ClientCore.smethod_236()
			};
			if (@class.array != null && @class.array.Length >= 4)
			{
				return list_1.TrueForAll(@class.method_956);
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class216
	{
		public ClientCore.Struct29[] array;

		internal bool method_956(Struct83 P_0)
		{
			return smethod_1277(array[P_0.method_943()].method_362()) == P_0.method_947();
		}
	}

	[CompilerGenerated]
	internal sealed class Class217
	{
		public int @int;

		internal bool method_957()
		{
			ClientCore.Struct29[] array = ClientCore.smethod_236();
			if (array != null && array.Length >= 4)
			{
				return array[@int].method_362().method_817();
			}
			return false;
		}
	}

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static int @int = 10;

	internal static int int_0 = 30;

	internal static bool bool_0;

	internal static bool bool_1 = true;

	internal static bool bool_2 = true;

	internal static readonly Random random = new Random();

	internal const int int_1 = 1500;

	internal const int int_2 = 400;

	internal const int int_3 = 0;

	internal const int int_4 = 1;

	internal const int int_5 = 3;

	internal const int int_6 = 4;

	internal const int int_7 = 17;

	internal const int int_8 = 27;

	internal static bool bool_3;

	internal static int int_9;

	internal const string @string = "autoarmor";

	internal const int int_10 = 40;

	internal const int int_11 = 30;

	internal const int int_12 = 300;

	internal const int int_13 = 25;

	[SpecialName]
	public static bool smethod_1262()
	{
		return @bool;
	}

	public static void smethod_1263(int P_0, int P_1, bool P_2, bool P_3, bool P_4)
	{
		lock (@object)
		{
			@int = Math.Clamp(Math.Min(P_0, P_1), 0, 300);
			int_0 = Math.Clamp(Math.Max(P_0, P_1), 0, 300);
			bool_0 = P_2;
			bool_1 = P_3;
			bool_2 = P_4;
		}
	}

	internal static int smethod_1264()
	{
		lock (@object)
		{
			return random.Next(@int, int_0 + 1);
		}
	}

	public static void smethod_1265()
	{
		if (!@bool)
		{
			@bool = true;
			MathUtility.smethod_4029(new MathUtility.Class858(StringDecryptor.Decode_555(), 1, smethod_1272, smethod_1270));
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Task.Run(() => smethod_1267(cancellationToken));
		}
	}

	public static void smethod_1266()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
		MathUtility.smethod_4030(StringDecryptor.Decode_555());
	}

	internal static async Task smethod_1267(CancellationToken P_0)
	{
		long num = 0L;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(50, P_0).ConfigureAwait(continueOnCapturedContext: false);
				bool flag = ThreadWorker.sproperty_11.method_2210();
				MathUtility.smethod_4026(flag);
				if (MathUtility.smethod_4024() || Environment.TickCount64 < num || !WindowManager.sproperty_12.method_2244() || DisposableResource.sproperty_14.method_2281() != 1 || (flag && (!MathUtility.smethod_4023() || MathUtility.smethod_4027())) || (flag && !MathUtility.smethod_4022()))
				{
					continue;
				}
				bool flag2;
				lock (@object)
				{
					flag2 = bool_0;
				}
				if ((!flag && flag2) || (!flag && Class327.smethod_1653()) || !smethod_1268().HasValue)
				{
					continue;
				}
				if (!MathUtility.smethod_4050())
				{
					if (!bool_3)
					{
						NotificationManager.ShowNotification(StringDecryptor.Decode_3435(), 2.0);
					}
					bool_3 = true;
					num = Environment.TickCount64 + 1500;
					continue;
				}
				bool_3 = false;
				if (!(await MathUtility.semaphoreSlim.WaitAsync(0, P_0).ConfigureAwait(continueOnCapturedContext: false)))
				{
					continue;
				}
				bool flag4;
				try
				{
					if (!smethod_1268().HasValue)
					{
						continue;
					}
					bool flag3 = ((!flag) ? (await smethod_1271(P_0).ConfigureAwait(continueOnCapturedContext: false)) : (await smethod_1273(P_0).ConfigureAwait(continueOnCapturedContext: false)));
					flag4 = flag3;
					goto IL_0365;
				}
				finally
				{
					MathUtility.semaphoreSlim.Release();
				}
				IL_0365:
				if (!flag4 && !flag && MathUtility.smethod_4032())
				{
					continue;
				}
				if (flag4)
				{
					int_9 = 0;
					num = Environment.TickCount64 + smethod_1264();
					continue;
				}
				if (++int_9 == 3)
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_3436(), 1.5);
				}
				num = Environment.TickCount64 + 1500;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
	}

	internal static Struct83? smethod_1268()
	{
		List<Struct83> list = smethod_1269();
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	internal static List<Struct83> smethod_1269()
	{
		List<Struct83> list = new List<Struct83>(4);
		ClientCore.Struct29[] array = ClientCore.smethod_236();
		Struct77[] array2 = ClientCore.smethod_602();
		if (array == null || array.Length < 4 || array2 == null || array2.Length < 36)
		{
			return list;
		}
		bool flag;
		bool flag2;
		lock (@object)
		{
			flag = bool_1;
			flag2 = bool_2;
		}
		for (int i = 0; i < 4; i++)
		{
			Struct77 @struct = array[i].method_362();
			string text = smethod_1277(@struct);
			if (!@struct.method_817() && (@struct.method_819(27) || (flag && text == StringDecryptor.Decode_455())))
			{
				continue;
			}
			double num = (@struct.method_817() ? double.NegativeInfinity : smethod_1279(@struct, text));
			int num2 = -1;
			double num3 = default!;
			for (int j = ((!flag2) ? 9 : 0); j < 36; j++)
			{
				Struct77 struct2 = array2[j];
				if (struct2.method_817() || struct2.method_819(27))
				{
					continue;
				}
				string text2 = smethod_1277(struct2);
				if (smethod_1278(text2) == i)
				{
					double num4 = smethod_1279(struct2, text2);
					if (num4 > num3)
					{
						num3 = num4;
						num2 = j;
					}
				}
			}
			if (num2 >= 0)
			{
				list.Add(new Struct83(i, num2, smethod_1277(array2[num2]), !@struct.method_817()));
			}
		}
		return list;
	}

	internal static async Task<bool> smethod_1270(CancellationToken P_0)
	{
		List<Struct83> list_1 = smethod_1269();
		if (list_1.Count == 0)
		{
			return false;
		}
		bool flag = true;
		foreach (Struct83 item in list_1)
		{
			if (!flag)
			{
				int num = smethod_1264();
				if (num > 0)
				{
					await Task.Delay(num, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			if (!(await smethod_1274(item, flag, P_0).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return false;
			}
			flag = false;
		}
		bool flag2 = await MathUtility.smethod_4053(delegate
		{
			Class216 @class = new Class216();
			@class.array = ClientCore.smethod_236();
			return @class.array != null && @class.array.Length >= 4 && list_1.TrueForAll(@class.method_956);
		}, 400, P_0).ConfigureAwait(continueOnCapturedContext: false);
		if (!flag2)
		{
			foreach (Struct83 item2 in list_1)
			{
				_ = item2;
			}
		}
		return flag2;
	}

	internal static Task<bool> smethod_1271(CancellationToken P_0)
	{
		return MathUtility.smethod_4034(StringDecryptor.Decode_555(), async delegate(CancellationToken cancellationToken)
		{
			await Task.Delay(smethod_1264(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return await smethod_1270(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}, P_0);
	}

	internal static bool smethod_1272()
	{
		if (!@bool)
		{
			return false;
		}
		bool flag;
		lock (@object)
		{
			flag = bool_0;
		}
		if (!flag)
		{
			return smethod_1268().HasValue;
		}
		return false;
	}

	internal static async Task<bool> smethod_1273(CancellationToken P_0)
	{
		ProcessManager.smethod_4326(out var @struct);
		bool result;
		try
		{
			result = await smethod_1270(P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			if (ThreadWorker.sproperty_11.method_2210())
			{
				await MathUtility.smethod_4043(@struct.@int, @struct.int_0, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return result;
	}

	internal static async Task<bool> smethod_1274(Struct83 P_0, bool P_1, CancellationToken P_2)
	{
		if (!ThreadWorker.sproperty_11.method_2210())
		{
			return false;
		}
		if (!MathUtility.smethod_4046(P_0.method_945(), out var num, out var num2))
		{
			return false;
		}
		MathUtility.Enum42 @enum = MathUtility.Enum42.enum42;
		if (!P_0.method_949())
		{
			return await MathUtility.smethod_4040(num, num2, @enum, true, smethod_1264(), P_1, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!(await smethod_1275(P_0, P_2).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		return await MathUtility.smethod_4040(num, num2, @enum, true, Math.Max(25, smethod_1264()), false, P_2).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<bool> smethod_1275(Struct83 P_0, CancellationToken P_1)
	{
		Struct77[] array = ClientCore.smethod_602();
		if (array == null || P_0.method_945() >= array.Length || smethod_1277(array[P_0.method_945()]) != P_0.method_947())
		{
			return false;
		}
		if (!MathUtility.smethod_4047(P_0.method_943(), out var num, out var num2))
		{
			return false;
		}
		if (!(await MathUtility.smethod_4037(num, num2, P_1).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		await Task.Delay(Math.Max(40, smethod_1264()), P_1).ConfigureAwait(continueOnCapturedContext: false);
		if (!ThreadWorker.sproperty_11.method_2210())
		{
			return false;
		}
		short num3 = Class845.smethod_3960(StringDecryptor.Decode_2962(), 81);
		MemoryPool.smethod_4017(num3, true);
		try
		{
			await Task.Delay(30, P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			MemoryPool.smethod_4017(num3, false);
		}
		if (await smethod_1276(P_0.method_943(), P_1).ConfigureAwait(continueOnCapturedContext: false))
		{
			return true;
		}
		if (!ThreadWorker.sproperty_11.method_2210() || !MathUtility.smethod_4048(out var num4, out var num5))
		{
			return false;
		}
		if (!(await MathUtility.smethod_4040(num, num2, MathUtility.Enum42.enum42, false, Math.Max(25, smethod_1264()), false, P_1).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		await MathUtility.smethod_4040(num4, num5, MathUtility.Enum42.enum42, false, 25, false, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		return await smethod_1276(P_0.method_943(), P_1).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static Task<bool> smethod_1276(int P_0, CancellationToken P_1)
	{
		return MathUtility.smethod_4053(delegate
		{
			ClientCore.Struct29[] array = ClientCore.smethod_236();
			return array != null && array.Length >= 4 && array[P_0].method_362().method_817();
		}, 300, P_1);
	}

	internal static string smethod_1277(Struct77 P_0)
	{
		if (!P_0.method_817())
		{
			return Class1001.smethod_4654((P_0.method_811().Length > 0) ? P_0.method_811() : P_0.method_805());
		}
		return StringDecryptor.Decode_0();
	}

	internal static int smethod_1278(string P_0)
	{
		if (P_0.EndsWith(StringDecryptor.Decode_556()))
		{
			return 0;
		}
		if (P_0.EndsWith(StringDecryptor.Decode_557()))
		{
			return 1;
		}
		if (P_0.EndsWith(StringDecryptor.Decode_558()))
		{
			return 2;
		}
		if (P_0.EndsWith(StringDecryptor.Decode_559()))
		{
			return 3;
		}
		return -1;
	}

	internal static double smethod_1279(Struct77 P_0, string P_1)
	{
		double num = (P_1.StartsWith(StringDecryptor.Decode_560()) ? 6.0 : (P_1.StartsWith(StringDecryptor.Decode_561()) ? 5.0 : (P_1.StartsWith(StringDecryptor.Decode_562()) ? 4.0 : ((P_1 == StringDecryptor.Decode_563()) ? 4.0 : (P_1.StartsWith(StringDecryptor.Decode_564()) ? 3.0 : (P_1.StartsWith(StringDecryptor.Decode_565()) ? 2.5 : ((double)(P_1.StartsWith(StringDecryptor.Decode_566()) ? 2 : (P_1.StartsWith(StringDecryptor.Decode_567()) ? 1 : 0))))))))) * 100.0;
		if (P_0.method_807() != null)
		{
			Struct76[] array = P_0.method_807();
			for (int i = 0; i < array.Length; i++)
			{
				Struct76 @struct = array[i];
				double num2 = default!;
				int num3;
				switch (@struct.method_795())
				{
				case 0:
					num3 = @struct.method_797() * 8;
					break;
				case 1:
				case 3:
				case 4:
					num3 = @struct.method_797() * 3;
					break;
				case 17:
					num3 = @struct.method_797();
					break;
				default:
					num3 = 0;
					break;
				}
				num = num2 + (double)num3;
			}
		}
		return num;
	}

	internal static void smethod_1280()
	{
		Class218 @class = Class218.smethod_1281();
		smethod_1263((int)@class.property_36.method_2637(), (int)@class.property_36.method_2639(), @class.property_37, @class.property_38, @class.property_39);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_555()))
		{
			smethod_1265();
		}
		else
		{
			smethod_1266();
		}
	}
}
