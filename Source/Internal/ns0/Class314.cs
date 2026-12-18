using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns3;
using ns4;
using ns8;

namespace ns0;

internal static class Class314
{
	[CompilerGenerated]
	internal static class Class315
	{
		public static Action<Struct389> action_1;
	}

	internal static ResourceRegistry? class175;

	internal static bool @bool;

	internal static readonly object @object = new object();

	internal static int @int = 100;

	internal static long @long = 0L;

	internal static int int_0;

	internal const long long_0 = 200L;

	internal const int int_1 = 800;

	internal const int int_2 = 5;

	internal const int int_3 = 80;

	internal const int int_4 = 20;

	internal const int int_5 = 16;

	internal const int int_6 = 40;

	internal const int int_7 = 20;

	internal const int int_8 = 3;

	internal const int int_9 = 3;

	internal const float @float = 0.08f;

	internal const float float_0 = 0.98f;

	internal const float float_1 = 89.9f;

	internal const int int_10 = 1;

	[SpecialName]
	public static bool smethod_1609()
	{
		return @bool;
	}

	public static bool smethod_1610(bool P_0, ResourceRegistry? P_1 = null)
	{
		lock (@object)
		{
			if (P_1 != null)
			{
				class175 = P_1;
			}
			@int = Class316.smethod_1622().property_88;
		}
		if (P_0)
		{
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1025(), StringDecryptor.Decode_0());
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1025(), true);
			return smethod_1611();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1025(), false);
		smethod_1612();
		return true;
	}

	public static bool smethod_1611()
	{
		lock (@object)
		{
			if (@bool)
			{
				return true;
			}
			ResourceRegistry @class = class175;
			if (@class == null)
			{
				return false;
			}
			Class902.sproperty_13.method_2261(smethod_1614);
			Class902.sproperty_13.method_2260(smethod_1614);
			if (!Class902.sproperty_13.method_2266(@class))
			{
				Class902.sproperty_13.method_2261(smethod_1614);
				return false;
			}
			ThreadWorker.sproperty_11.method_2219();
			if (Class316.smethod_1622().method_1085())
			{
				TimerHelper.smethod_4201();
			}
			if (!ClientCore.smethod_644() && @class.method_862(ClassRegistry.class195_11.method_931()))
			{
				ClientCore.smethod_647(@class);
			}
			if (!ClientCore.smethod_555() && @class.method_862(ClassRegistry.class195_12.method_931()))
			{
				ClientCore.smethod_558(@class);
			}
			@bool = true;
			@long = 0L;
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1025(), true);
			return true;
		}
	}

	public static void smethod_1612()
	{
		lock (@object)
		{
			if (@bool)
			{
				Class902.sproperty_13.method_2261(smethod_1614);
				Class902.sproperty_13.method_2267();
				@bool = false;
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1025(), false);
			}
		}
	}

	public static void smethod_1613()
	{
		smethod_1612();
	}

	internal static void smethod_1614(Struct389 P_0)
	{
		smethod_1619();
	}

	internal static async Task smethod_1615(float P_0, float P_1, int P_2)
	{
		if (!ClientCore.smethod_387() || P_2 <= 5)
		{
			if (ClientCore.smethod_387())
			{
				ClientCore.smethod_409(P_1);
			}
			return;
		}
		int num = Math.Clamp(P_2 / 8, 3, 15);
		int millisecondsDelay = Math.Max(1, P_2 / num);
		for (int i = 1; i <= num; i++)
		{
			float num2 = (float)i / (float)num;
			float num3 = num2 * num2 * (3f - 2f * num2);
			ClientCore.smethod_409(P_0 + (P_1 - P_0) * num3);
			await Task.Delay(millisecondsDelay).ConfigureAwait(continueOnCapturedContext: false);
		}
		ClientCore.smethod_409(P_1);
	}

	internal static int smethod_1616(float P_0, float P_1, float P_2)
	{
		float num = P_0;
		float num2 = P_1;
		for (int i = 1; i <= 40; i++)
		{
			num += num2;
			if (num <= P_2)
			{
				return i;
			}
			num2 = (num2 - 0.08f) * 0.98f;
		}
		return 40;
	}

	internal static (int X, int Y, int Z)? smethod_1617(float P_0, float P_1, float P_2)
	{
		int item = (int)MathF.Floor(P_0);
		int item2 = (int)MathF.Floor(P_2);
		int num = (int)MathF.Floor(P_1) - 1;
		Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary = ClientCore.smethod_434(new(int, int, int)[2]
		{
			(item, num, item2),
			(item, num - 1, item2)
		});
		string item3 = dictionary[(item, num, item2)].Name;
		string item4 = dictionary[(item, num - 1, item2)].Name;
		if (item3 == null || item4 == null)
		{
			return null;
		}
		if (!ClientCore.smethod_447(item3) || ClientCore.smethod_447(item4))
		{
			return null;
		}
		return (item, num, item2);
	}

	internal static async Task<bool> smethod_1618((int X, int Y, int Z) cell)
	{
		double num = Class941.smethod_4503();
		double num2;
		bool flag;
		do
		{
			await Task.Delay(5).ConfigureAwait(continueOnCapturedContext: false);
			num2 = (Class941.smethod_4503() - num) * 1000.0;
			string item = ClientCore.smethod_434(new(int, int, int)[1] { cell }, true)[cell].Name;
			flag = item != null && !ClientCore.smethod_447(item);
		}
		while (!(num2 >= (double)(flag ? 16 : 40)));
		return flag;
	}

	internal static async Task smethod_1619()
	{
		if (Interlocked.CompareExchange(ref int_0, 1, 0) != 0)
		{
			return;
		}
		try
		{
			int num;
			lock (@object)
			{
				if (!@bool)
				{
					return;
				}
				num = @int;
			}
			bool flag = Class316.smethod_1622().method_1085();
			if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - Interlocked.Read(in @long) < 200 || (num < 100 && Random.Shared.Next(0, 100) >= num) || ClientCore.smethod_649() || !smethod_1620())
			{
				return;
			}
			(int X, int Y, int Z)? tuple = null;
			long num2 = Environment.TickCount64 + 800;
			while (!tuple.HasValue)
			{
				if (Environment.TickCount64 > num2 || !smethod_1620())
				{
					return;
				}
				await Task.Delay(5).ConfigureAwait(continueOnCapturedContext: false);
				(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
				if (!tuple2.HasValue)
				{
					continue;
				}
				(float, float, float, nint) valueOrDefault = tuple2.GetValueOrDefault();
				(float, float)? tuple3 = Class440.smethod_2108();
				if (tuple3.HasValue)
				{
					(float, float) valueOrDefault2 = tuple3.GetValueOrDefault();
					(int, int, int)? tuple4 = smethod_1617(valueOrDefault.Item1, valueOrDefault2.Item1, valueOrDefault.Item3);
					if (tuple4.HasValue && smethod_1616(valueOrDefault2.Item1, valueOrDefault2.Item2, (float)tuple4.Value.Item2 + 1f) > 3)
					{
						tuple = tuple4;
					}
				}
			}
			int num3 = Class881.smethod_4131();
			if (num3 < 0)
			{
				Class881.smethod_4133(StringDecryptor.Decode_1025(), StringDecryptor.Decode_2084());
				return;
			}
			Interlocked.Exchange(ref @long, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
			int num4 = ClientCore.smethod_969();
			if (num4 != num3)
			{
				ClientCore.smethod_630(num3);
				await MemoryPool.smethod_4018((num3 + 1).ToString()).ConfigureAwait(continueOnCapturedContext: false);
				await Task.Delay(10).ConfigureAwait(continueOnCapturedContext: false);
			}
			bool flag2 = false;
			float? num5 = ClientCore.smethod_405();
			float num6 = -1.5393804f;
			try
			{
				float num7 = ClientCore.smethod_691()?.Yaw ?? 0f;
				if (flag)
				{
					if (!TimerHelper.smethod_4203(89.9f, num7))
					{
						return;
					}
					await Task.Delay(80).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					if (!num5.HasValue)
					{
						return;
					}
					await smethod_1615(num5.Value, num6, 80).ConfigureAwait(continueOnCapturedContext: false);
				}
				for (int i = 0; i < 3; i++)
				{
					if (!smethod_1620())
					{
						break;
					}
					(float, float, float, nint)? tuple2 = ClientCore.smethod_690();
					if (!tuple2.HasValue)
					{
						break;
					}
					(float, float, float, nint) valueOrDefault3 = tuple2.GetValueOrDefault();
					(float, float)? tuple3 = Class440.smethod_2108();
					if (!tuple3.HasValue)
					{
						break;
					}
					(float, float) valueOrDefault4 = tuple3.GetValueOrDefault();
					(int, int, int)? tuple5 = smethod_1617(valueOrDefault3.Item1, valueOrDefault4.Item1, valueOrDefault3.Item3);
					if (tuple5.HasValue)
					{
						(int X, int Y, int Z) valueOrDefault5 = tuple5.GetValueOrDefault();
						if (flag)
						{
							TimerHelper.smethod_4203(89.9f, num7);
							if (!Class976.smethod_4612(valueOrDefault5.X, valueOrDefault5.Y - 1, valueOrDefault5.Z, 1, (float)valueOrDefault5.X + 0.5f, valueOrDefault5.Y, (float)valueOrDefault5.Z + 0.5f, 80))
							{
								break;
							}
							flag2 = true;
							await Task.Delay(20).ConfigureAwait(continueOnCapturedContext: false);
						}
						MemoryPool.smethod_4015(8);
						bool num8 = await smethod_1618(valueOrDefault5).ConfigureAwait(continueOnCapturedContext: false);
						MemoryPool.smethod_4015(16);
						if (num8)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3482());
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault5.X);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault5.Y);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault5.Z);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
							defaultInterpolatedStringHandler.ToStringAndClear();
							break;
						}
						continue;
					}
					if (i == 0)
					{
					}
					break;
				}
			}
			finally
			{
				MemoryPool.smethod_4015(16);
				if (flag)
				{
					if (flag2)
					{
						Class976.smethod_4613();
					}
					TimerHelper.smethod_4208();
				}
				else if (num5.HasValue)
				{
					await smethod_1615(num6, num5.Value, 80).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (num4 >= 0 && num4 <= 8 && num4 != num3)
				{
					ClientCore.smethod_630(num4);
					await MemoryPool.smethod_4018((num4 + 1).ToString()).ConfigureAwait(continueOnCapturedContext: false);
				}
				ClientCore.smethod_630(-1);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Interlocked.Exchange(ref int_0, 0);
		}
	}

	internal static bool smethod_1620()
	{
		if (@bool && WindowManager.sproperty_12.method_2244())
		{
			return !ThreadWorker.sproperty_11.method_2210();
		}
		return false;
	}

	internal static void smethod_1621()
	{
		if (Class316.smethod_1622().method_1085())
		{
			TimerHelper.smethod_4201();
		}
		smethod_1610(NotificationState.smethod_4609(StringDecryptor.Decode_128()), NotificationState.smethod_4605());
	}
}
