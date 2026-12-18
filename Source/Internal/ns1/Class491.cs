using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class491
{
	internal struct Struct195 : IEquatable<Struct195>
	{
		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal bool @bool;

		public Struct195(int P_0, bool P_1)
		{
			@int = P_0;
			@bool = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1317()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1318(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1319()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1320(bool P_0)
		{
			@bool = P_0;
		}

		public bool method_1321(Struct77 P_0)
		{
			if (!P_0.method_817())
			{
				return smethod_2274(P_0, method_1317());
			}
			return false;
		}

		public bool method_1322(Struct77 P_0)
		{
			if (!P_0.method_817())
			{
				if (method_1317() == 1 && method_1319())
				{
					return smethod_2277(P_0);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3644());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1323(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1323(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3645());
			P_0.Append(method_1317().ToString());
			P_0.Append(StringDecryptor.Decode_3646());
			P_0.Append(method_1319().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct195 P_0, Struct195 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct195 P_0, Struct195 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(@int) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct195)
			{
				return Equals((Struct195)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct195 P_0)
		{
			if (EqualityComparer<int>.Default.Equals(@int, P_0.@int))
			{
				return EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1324(out int P_0, out bool P_1)
		{
			P_0 = method_1317();
			P_1 = method_1319();
		}
	}

	[CompilerGenerated]
	internal static class Class492
	{
		public static Func<bool> func_1;

		public static Func<CancellationToken, Task<bool>> func_2;

		public static Func<int> func_1_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class493
	{
		public static readonly Class493 class493 = new Class493();

		public static Func<bool> func_1;

		internal bool method_1325()
		{
			Struct77[] array = ClientCore.smethod_602();
			if (array != null)
			{
				return smethod_2272(array) == 0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class494
	{
		public CancellationToken cancellationToken;

		internal Task? method_1326()
		{
			return smethod_2262(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class495
	{
		public Struct195 struct195;

		public int @int;

		internal async Task<bool> method_1327(CancellationToken P_0)
		{
			await Task.Delay(40, P_0).ConfigureAwait(continueOnCapturedContext: false);
			@int = await smethod_2267(struct195, 40, P_0).ConfigureAwait(continueOnCapturedContext: false);
			return @int > 0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class496
	{
		public Struct195 struct195;
	}

	[CompilerGenerated]
	internal sealed class Class497
	{
		public int @int;

		public List<(int X, int Y)> list_1;

		public Class496 class496;

		internal bool method_1328()
		{
			Struct77[] array = ClientCore.smethod_602();
			if (array != null)
			{
				return smethod_2271(array, class496.struct195) >= @int + list_1.Count;
			}
			return false;
		}
	}

	public const int @int = 0;

	public const int int_0 = 1;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static int int_1 = 15;

	internal static int int_2 = 30;

	internal static bool bool_0;

	internal static int int_3 = 0;

	internal static bool bool_1 = true;

	internal static readonly Random random = new Random();

	internal const int int_4 = 21;

	internal const int int_5 = 22;

	internal const int int_6 = 1500;

	internal const int int_7 = 40;

	internal const int int_8 = 25;

	internal const int int_9 = 500;

	internal const int int_10 = 25;

	internal const int int_11 = 20;

	internal static readonly string[] array = new string[4]
	{
		StringDecryptor.Decode_1252(),
		StringDecryptor.Decode_1253(),
		StringDecryptor.Decode_1254(),
		StringDecryptor.Decode_1255()
	};

	internal static bool bool_2;

	internal const string @string = "refill";

	internal static int int_12 = -1;

	[SpecialName]
	public static bool smethod_2256()
	{
		return @bool;
	}

	public static void smethod_2257(int P_0, int P_1, bool P_2, int P_3, bool P_4)
	{
		lock (@object)
		{
			int_1 = Math.Clamp(Math.Min(P_0, P_1), 5, 150);
			int_2 = Math.Clamp(Math.Max(P_0, P_1), 5, 150);
			bool_0 = P_2;
			int_3 = ((P_3 == 1) ? 1 : 0);
			bool_1 = P_4;
		}
	}

	internal static int smethod_2258()
	{
		lock (@object)
		{
			return random.Next(int_1, int_2 + 1);
		}
	}

	public static void smethod_2259()
	{
		if (!@bool)
		{
			@bool = true;
			MathUtility.smethod_4029(new MathUtility.Class858(StringDecryptor.Decode_1250(), 2, smethod_2264, smethod_2265));
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Task.Run(() => smethod_2262(cancellationToken));
		}
	}

	public static void smethod_2260()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
		int_12 = -1;
		MathUtility.smethod_4030(StringDecryptor.Decode_1250());
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1251(), StringDecryptor.Decode_0());
	}

	internal static Struct195 smethod_2261()
	{
		lock (@object)
		{
			return new Struct195(int_3, bool_1);
		}
	}

	internal static async Task smethod_2262(CancellationToken P_0)
	{
		long num = 0L;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
				bool flag = ThreadWorker.sproperty_11.method_2210();
				MathUtility.smethod_4026(flag);
				if (MathUtility.smethod_4024())
				{
					continue;
				}
				Struct77[] array = Class881.smethod_4121();
				if (array == null || array.Length < 36)
				{
					continue;
				}
				bool flag2;
				lock (@object)
				{
					flag2 = bool_0;
				}
				Struct195 @struct = smethod_2261();
				int num2 = smethod_2270(array, @struct);
				int num3 = smethod_2271(array, @struct);
				List<int> list = smethod_2273(array, @struct);
				smethod_2278(list.Count + num3);
				if (Environment.TickCount64 < num || !WindowManager.sproperty_12.method_2244() || DisposableResource.sproperty_14.method_2281() != 1 || (flag && (!MathUtility.smethod_4023() || MathUtility.smethod_4027())) || (flag && !MathUtility.smethod_4022()) || (!flag && flag2) || (!flag && Class327.smethod_1653()) || list.Count == 0 || num2 == 0 || (!flag && num3 > 0))
				{
					continue;
				}
				if (!MathUtility.smethod_4050())
				{
					if (!bool_2)
					{
						NotificationManager.ShowNotification(StringDecryptor.Decode_3647(), 2.0);
					}
					bool_2 = true;
					num = Environment.TickCount64 + 1500;
					continue;
				}
				bool_2 = false;
				if (await MathUtility.semaphoreSlim.WaitAsync(0, P_0).ConfigureAwait(continueOnCapturedContext: false))
				{
					int num5;
					try
					{
						int num4 = ((!flag) ? (await smethod_2263(@struct, P_0).ConfigureAwait(continueOnCapturedContext: false)) : (await smethod_2266(@struct, P_0).ConfigureAwait(continueOnCapturedContext: false)));
						num5 = num4;
					}
					finally
					{
						MathUtility.semaphoreSlim.Release();
					}
					if (num5 == 0 && (flag || !MathUtility.smethod_4032()))
					{
						num = Environment.TickCount64 + 1500;
					}
				}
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

	internal static async Task<int> smethod_2263(Struct195 P_0, CancellationToken P_1)
	{
		IDisposable preAim = null;
		Struct77[] array = ClientCore.smethod_602();
		if (array != null)
		{
			List<int> list = smethod_2273(array, P_0);
			if (list != null && list.Count > 0 && MathUtility.smethod_4046(list[0], out var num, out var num2))
			{
				preAim = MathUtility.smethod_4044(num, num2);
			}
		}
		int @int = 0;
		await MathUtility.smethod_4034(StringDecryptor.Decode_1250(), async delegate(CancellationToken cancellationToken)
		{
			await Task.Delay(40, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			@int = await smethod_2267(P_0, 40, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return @int > 0;
		}, P_1, preAim).ConfigureAwait(continueOnCapturedContext: false);
		return @int;
	}

	internal static bool smethod_2264()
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
			Struct77[] array = ClientCore.smethod_602();
			if (array != null && array.Length >= 36)
			{
				Struct195 @struct = smethod_2261();
				if (smethod_2273(array, @struct).Count > 0)
				{
					return smethod_2270(array, @struct) > 0;
				}
				return false;
			}
		}
		return false;
	}

	internal static async Task<bool> smethod_2265(CancellationToken P_0)
	{
		return await smethod_2267(smethod_2261(), 40, P_0).ConfigureAwait(continueOnCapturedContext: false) > 0;
	}

	internal static async Task<int> smethod_2266(Struct195 P_0, CancellationToken P_1)
	{
		ProcessManager.smethod_4326(out var @struct);
		int result;
		try
		{
			result = await smethod_2267(P_0, 25, P_1).ConfigureAwait(continueOnCapturedContext: false);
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

	internal static async Task<int> smethod_2267(Struct195 P_0, int P_1, CancellationToken P_2)
	{
		if (P_0.method_1317() == 1 && P_0.method_1319())
		{
			await smethod_2268(P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			if (!ThreadWorker.sproperty_11.method_2210())
			{
				break;
			}
			Struct77[] array = ClientCore.smethod_602();
			if (array == null)
			{
				break;
			}
			int num2 = smethod_2269(array);
			List<int> list = smethod_2273(array, P_0);
			if (num2 == 0 || list.Count == 0)
			{
				break;
			}
			List<int> range = list.GetRange(0, Math.Min(num2, list.Count));
			List<(int X, int Y)> list_1 = new List<(int, int)>(range.Count);
			foreach (int item3 in range)
			{
				if (MathUtility.smethod_4046(item3, out var item, out var item2))
				{
					list_1.Add((item, item2));
				}
			}
			if (list_1.Count == 0)
			{
				break;
			}
			int @int = smethod_2271(array, P_0);
			await MathUtility.smethod_4041(list_1, MathUtility.Enum42.enum42, smethod_2258, (i == 0) ? P_1 : 25, P_2).ConfigureAwait(continueOnCapturedContext: false);
			await MathUtility.smethod_4053(delegate
			{
				Struct77[] array3 = ClientCore.smethod_602();
				return array3 != null && smethod_2271(array3, P_0) >= @int + list_1.Count;
			}, 500, P_2).ConfigureAwait(continueOnCapturedContext: false);
			Struct77[] array2 = ClientCore.smethod_602();
			int num3 = ((array2 != null) ? Math.Max(0, smethod_2271(array2, P_0) - @int) : 0);
			num += num3;
			if (num3 >= list_1.Count)
			{
				break;
			}
			_ = i;
		}
		return num;
	}

	internal static async Task smethod_2268(CancellationToken P_0)
	{
		Struct77[] array = ClientCore.smethod_602();
		if (array == null)
		{
			return;
		}
		short num = Class845.smethod_3960(StringDecryptor.Decode_2962(), 81);
		int num2 = 0;
		for (int i = 0; i < 9 && i < array.Length; i++)
		{
			if (smethod_2277(array[i]) && ThreadWorker.sproperty_11.method_2210() && MathUtility.smethod_4046(i, out var num3, out var num4) && await MathUtility.smethod_4037(num3, num4, P_0).ConfigureAwait(continueOnCapturedContext: false))
			{
				await Task.Delay(Math.Max(25, smethod_2258()), P_0).ConfigureAwait(continueOnCapturedContext: false);
				MemoryPool.smethod_4017(num, true);
				try
				{
					await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					MemoryPool.smethod_4017(num, false);
				}
				num2++;
			}
		}
		if (num2 > 0)
		{
			await MathUtility.smethod_4053(delegate
			{
				Struct77[] array2 = ClientCore.smethod_602();
				return array2 != null && smethod_2272(array2) == 0;
			}, 500, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	internal static int smethod_2269(Struct77[] P_0)
	{
		int num = 0;
		for (int i = 0; i < 9 && i < P_0.Length; i++)
		{
			if (P_0[i].method_817())
			{
				num++;
			}
		}
		return num;
	}

	internal static int smethod_2270(Struct77[] P_0, Struct195 P_1)
	{
		int num = 0;
		for (int i = 0; i < 9 && i < P_0.Length; i++)
		{
			if (P_1.method_1322(P_0[i]))
			{
				num++;
			}
		}
		return num;
	}

	internal static int smethod_2271(Struct77[] P_0, Struct195 P_1)
	{
		int num = 0;
		for (int i = 0; i < 9 && i < P_0.Length; i++)
		{
			if (P_1.method_1321(P_0[i]))
			{
				num++;
			}
		}
		return num;
	}

	internal static int smethod_2272(Struct77[] P_0)
	{
		int num = 0;
		for (int i = 0; i < 9 && i < P_0.Length; i++)
		{
			if (smethod_2277(P_0[i]))
			{
				num++;
			}
		}
		return num;
	}

	internal static List<int> smethod_2273(Struct77[] P_0, Struct195 P_1)
	{
		List<int> list = new List<int>();
		for (int i = 9; i < 36 && i < P_0.Length; i++)
		{
			if (P_1.method_1321(P_0[i]))
			{
				list.Add(i);
			}
		}
		return list;
	}

	internal static bool smethod_2274(Struct77 P_0, int P_1)
	{
		if (P_1 != 1)
		{
			return smethod_2275(P_0);
		}
		return smethod_2276(P_0);
	}

	internal static bool smethod_2275(Struct77 P_0)
	{
		if (!P_0.method_817() && P_0.method_805().Contains(StringDecryptor.Decode_922(), StringComparison.OrdinalIgnoreCase))
		{
			if (P_0.method_809() != 21)
			{
				return P_0.method_809() == 22;
			}
			return true;
		}
		return false;
	}

	internal static bool smethod_2276(Struct77 P_0)
	{
		if (P_0.method_817())
		{
			return false;
		}
		string text = Class1001.smethod_4654((P_0.method_811().Length > 0) ? P_0.method_811() : P_0.method_805());
		string[] array = Class491.array;
		foreach (string text2 in array)
		{
			if (text == text2)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool smethod_2277(Struct77 P_0)
	{
		if (!P_0.method_817())
		{
			return Class1001.smethod_4654((P_0.method_811().Length > 0) ? P_0.method_811() : P_0.method_805()) == StringDecryptor.Decode_900();
		}
		return false;
	}

	internal static void smethod_2278(int P_0)
	{
		if (P_0 != int_12)
		{
			int_12 = P_0;
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1251(), P_0.ToString());
		}
	}

	internal static void smethod_2279()
	{
		Class498 @class = Class498.smethod_2280();
		smethod_2257((int)@class.property_235.method_2637(), (int)@class.property_235.method_2639(), @class.property_236, @class.property_234, @class.property_237);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1250()))
		{
			smethod_2259();
		}
		else
		{
			smethod_2260();
		}
	}
}
