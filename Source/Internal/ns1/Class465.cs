using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns10;
using ns2;
using ns3;
using ns4;

namespace ns1;

internal static class Class465
{
	[CompilerGenerated]
	internal sealed class Class466
	{
		public CancellationToken cancellationToken;

		internal Task? method_1312()
		{
			return smethod_2187(cancellationToken);
		}
	}

	internal const int @int = 0;

	internal const int int_0 = 1;

	internal const long @long = 50L;

	internal const long long_0 = 120L;

	internal const float @float = 0.012f;

	internal const float float_0 = 0.7f;

	internal const float float_1 = 0.1f;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static int int_1 = 0;

	internal static double @double = 6.0;

	internal static double double_0 = 90.0;

	internal static double double_1 = 60.0;

	internal static bool bool_0 = true;

	internal static bool bool_1;

	internal static bool bool_2 = true;

	internal static double double_2 = 20.0;

	internal static string @string = StringDecryptor.Decode_0();

	internal static nint nint;

	internal static long long_1;

	internal static long long_2;

	internal static bool bool_3;

	[SpecialName]
	public static bool smethod_2182()
	{
		return @bool;
	}

	public static bool smethod_2183(bool P_0)
	{
		Class467 @class = Class467.smethod_2196();
		lock (@object)
		{
			int_1 = ((@class.property_210 == 1) ? 1 : 0);
			@double = @class.property_211;
			double_0 = @class.property_212;
			double_1 = @class.property_213;
			bool_0 = @class.property_215;
			bool_1 = @class.property_216;
			double_2 = @class.property_214;
			bool_2 = double_2 > 0.0;
		}
		if (P_0)
		{
			smethod_2184();
		}
		else
		{
			smethod_2185();
		}
		return true;
	}

	public static void smethod_2184()
	{
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
			Class913.smethod_4218(ref cancellationTokenSource);
		}
		ThreadWorker.sproperty_11.method_2219();
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		Task.Run(() => smethod_2187(cancellationToken), cancellationToken);
	}

	public static void smethod_2185()
	{
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			@bool = false;
			try
			{
				cancellationTokenSource?.Cancel();
				cancellationTokenSource?.Dispose();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1240(), 93, StringDecryptor.Decode_569());
			}
			cancellationTokenSource = null;
		}
		TimerHelper.smethod_4208();
	}

	public static void smethod_2186()
	{
		smethod_2185();
	}

	internal static async Task smethod_2187(CancellationToken P_0)
	{
		long num = -1L;
		bool flag = false;
		long num2 = 0L;
		(float Pitch, float Yaw)? lastSilent = null;
		nint num3 = 0;
		string text = StringDecryptor.Decode_0();
		long num4 = 0L;
		Dictionary<nint, Vector3> dictionary = new Dictionary<nint, Vector3>();
		long num5 = 0L;
		long num6 = Environment.TickCount64;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(4, P_0).ConfigureAwait(continueOnCapturedContext: false);
				long tickCount = Environment.TickCount64;
				float num7 = Math.Clamp((float)(tickCount - num6) / 1000f, 0.001f, 0.05f);
				num6 = tickCount;
				int num8;
				double num9;
				double num10;
				double num11;
				bool flag2;
				bool flag3;
				bool flag4;
				double num12;
				lock (@object)
				{
					num8 = int_1;
					num9 = @double;
					num10 = double_0;
					num11 = double_1;
					flag2 = bool_0;
					flag3 = bool_1;
					flag4 = bool_2;
					num12 = double_2;
				}
				if (lastSilent.HasValue)
				{
					(float, float) valueOrDefault = lastSilent.GetValueOrDefault();
					if (tickCount < num2)
					{
						TimerHelper.smethod_4203(valueOrDefault.Item1, valueOrDefault.Item2);
					}
					else if (num2 != 0L)
					{
						TimerHelper.smethod_4208();
						lastSilent = null;
						num2 = 0L;
					}
				}
				if (!WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || Class726.smethod_3517())
				{
					num = -1L;
					num3 = 0;
					continue;
				}
				if (flag4)
				{
					smethod_2189();
				}
				if (tickCount - num4 > 100)
				{
					num4 = tickCount;
					text = Class1001.smethod_4655();
				}
				if (!smethod_2193() || (!(text == StringDecryptor.Decode_723()) && num < 0))
				{
					if (num >= 0 && lastSilent.HasValue && num2 == 0L)
					{
						num2 = tickCount + 120;
					}
					if (num >= 0 && num3 != 0 && num3 == nint)
					{
						long_1 = tickCount;
					}
					num = -1L;
					flag = false;
					num3 = 0;
					continue;
				}
				if (num < 0)
				{
					num = tickCount;
					num2 = 0L;
				}
				if (flag)
				{
					continue;
				}
				float num13 = Class1001.smethod_4657(tickCount - num);
				if (num13 < 0.1f)
				{
					continue;
				}
				(float, float, float, nint)? tuple = ClientCore.smethod_690();
				(float, float)? tuple2 = ClientCore.smethod_691();
				if (!tuple.HasValue || !tuple2.HasValue)
				{
					continue;
				}
				double num14 = 1.62;
				Vector3 vector = new Vector3(tuple.Value.Item1, (float)((double)tuple.Value.Item2 - num14 + 1.62), tuple.Value.Item3);
				if (flag2 && tickCount - num5 >= 50)
				{
					num5 = tickCount;
					dictionary.Clear();
					foreach (ClientCore.Struct28 item in ClientCore.smethod_196())
					{
						dictionary[item.method_338()] = new Vector3(item.method_348(), item.method_350(), item.method_352());
					}
				}
				(nint, Vector3)? tuple3 = smethod_2190(tuple.Value.Item4, vector, tuple2.Value.Item2, tuple2.Value.Item1, num10, num11, num3, num14, flag4 && long_1 != 0L && (double)(tickCount - long_1) <= num12 * 1000.0);
				if (tuple3.HasValue)
				{
					(nint, Vector3) valueOrDefault2 = tuple3.GetValueOrDefault();
					num3 = valueOrDefault2.Item1;
					Class1001.Struct439 @struct = Class1001.dictionary_2[StringDecryptor.Decode_729()];
					float num15 = 3f * num13;
					Vector3 vector2 = valueOrDefault2.Item2;
					(float, float, int, double)? tuple4 = null;
					for (int i = 0; i < 3; i++)
					{
						(float, float, int, double)? tuple5 = Class1001.smethod_4658(vector, vector2, num15, @struct);
						if (!tuple5.HasValue)
						{
							break;
						}
						tuple4 = tuple5;
						if (!flag2 || !dictionary.TryGetValue(valueOrDefault2.Item1, out var value))
						{
							break;
						}
						vector2 = valueOrDefault2.Item2 + new Vector3(value.X, 0f, value.Z) * tuple5.Value.Item3;
					}
					if (!tuple4.HasValue)
					{
						goto IL_054d;
					}
					(float, float, int, double) valueOrDefault3 = tuple4.GetValueOrDefault();
					if (valueOrDefault3.Item4 > 1.5)
					{
						goto IL_054d;
					}
					bool flag5;
					if (num8 == 0)
					{
						TimerHelper.smethod_4203(valueOrDefault3.Item1, valueOrDefault3.Item2);
						lastSilent = (valueOrDefault3.Item1, valueOrDefault3.Item2);
						flag5 = TimerHelper.smethod_4209() && TimerHelper.smethod_4200(valueOrDefault3.Item1, valueOrDefault3.Item2) < 0.7f;
					}
					else
					{
						flag5 = smethod_2191(valueOrDefault3.Item1, valueOrDefault3.Item2, num9, num7);
					}
					if (flag3 && num13 >= 1f && flag5)
					{
						smethod_2194();
						flag = true;
						if (num8 == 0)
						{
							num2 = tickCount + 120;
						}
					}
				}
				else
				{
					num3 = 0;
					smethod_2188(ref lastSilent);
				}
				goto end_IL_006f;
				IL_054d:
				smethod_2188(ref lastSilent);
				end_IL_006f:;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
		TimerHelper.smethod_4208();
	}

	internal static void smethod_2188(ref (float Pitch, float Yaw)? lastSilent)
	{
		if (lastSilent.HasValue)
		{
			TimerHelper.smethod_4208();
			lastSilent = null;
		}
	}

	internal static void smethod_2189()
	{
		Class963.smethod_4578(ref bool_3);
		long num = Class963.smethod_4583();
		if (num == long_2)
		{
			return;
		}
		long_2 = default!;
		nint num2 = Class963.smethod_4581();
		if (num2 == IntPtr.Zero)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		foreach (var item in ClientCore.smethod_838(tuple.GetValueOrDefault().Item4).Entities)
		{
			if (item.Ptr == num2)
			{
				if (!Class964.smethod_4586(item.Ptr, item.Name))
				{
					nint = item.Ptr;
					@string = item.Name ?? StringDecryptor.Decode_0();
					long_1 = default!;
				}
				break;
			}
		}
	}

	internal static (nint Ptr, Vector3 Pos)? smethod_2190(nint P_0, Vector3 P_1, float P_2, float P_3, double P_4, double P_5, nint P_6, double P_7, bool P_8)
	{
		List<(float, float, float, nint, string)> item = Class964.smethod_4589(P_0, StringDecryptor.Decode_295(), true, true).Entities;
		if (item == null || item.Count == 0)
		{
			return null;
		}
		(nint, Vector3)? tuple = null;
		(nint, Vector3)? tuple2 = null;
		(nint, Vector3)? tuple3 = null;
		double num = double.MaxValue;
		foreach (var item3 in item)
		{
			if (Class964.smethod_4586(item3.Item4, item3.Item5))
			{
				continue;
			}
			Vector3 vector = new Vector3(item3.Item1, (float)((double)item3.Item2 - P_7 + Class964.smethod_4590(item3.Item4).H * 0.5), item3.Item3);
			if ((double)Vector3.Distance(vector, P_1) > P_5)
			{
				continue;
			}
			(float Pitch, float Yaw) tuple4 = TimerHelper.smethod_4204(P_1.X, P_1.Y, P_1.Z, vector.X, vector.Y, vector.Z);
			float item2 = tuple4.Pitch;
			double num2 = AimCalculator.smethod_4269(tuple4.Yaw - P_3);
			double num3 = item2 - P_2;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (!(P_4 < 359.0) || !(num4 > P_4 * 0.5))
			{
				if (P_8 && ((@string.Length > 0) ? (item3.Item5 == @string) : (item3.Item4 == nint)) && (!tuple3.HasValue || item3.Item4 == nint))
				{
					tuple3 = (item3.Item4, vector);
				}
				if (item3.Item4 == P_6)
				{
					tuple2 = (item3.Item4, vector);
				}
				if (num4 < num)
				{
					num = num4;
					tuple = (item3.Item4, vector);
				}
			}
		}
		if (tuple3.HasValue)
		{
			(nint, Vector3) valueOrDefault = tuple3.GetValueOrDefault();
			(nint, _) = valueOrDefault;
			return valueOrDefault;
		}
		return tuple2 ?? tuple;
	}

	internal static bool smethod_2191(float P_0, float P_1, double P_2, float P_3)
	{
		(float, float)? tuple = Class962.smethod_4576(P_0, P_1);
		if (tuple.HasValue)
		{
			(float, float) valueOrDefault = tuple.GetValueOrDefault();
			tuple = Class962.smethod_4574();
			if (tuple.HasValue)
			{
				(float, float) valueOrDefault2 = tuple.GetValueOrDefault();
				Class396.smethod_1903(0.1);
				float num = AimCalculator.smethod_4271(valueOrDefault.Item1 - valueOrDefault2.Item1);
				float num2 = valueOrDefault.Item2 - valueOrDefault2.Item2;
				float num3 = 35f / Math.Max(1f, (float)P_2);
				float num4 = 1f - MathF.Exp((0f - P_3) * num3);
				Class962.smethod_4575((Yaw: AimCalculator.smethod_4271(valueOrDefault2.Item1 + num * num4), Pitch: valueOrDefault2.Item2 + num2 * num4));
				if (MathF.Abs(num) < 0.012f)
				{
					return MathF.Abs(num2) < 0.012f;
				}
				return false;
			}
		}
		return false;
	}

	internal static string smethod_2192()
	{
		string text = Struct359.smethod_3927(StringDecryptor.Decode_85());
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return StringDecryptor.Decode_966();
	}

	internal static bool smethod_2193()
	{
		string text = smethod_2192();
		if (text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase))
		{
			return Class879.smethod_4116(2);
		}
		return Class879.smethod_4117(text);
	}

	internal static void smethod_2194()
	{
		string text = smethod_2192();
		if (text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase))
		{
			MemoryPool.smethod_4015(16);
			return;
		}
		short num = UtilityHelper.smethod_4012(text);
		if (num != 0)
		{
			UtilityHelper.smethod_4003(num, true);
		}
	}

	internal static void smethod_2195()
	{
		smethod_2183(NotificationState.smethod_4609(StringDecryptor.Decode_295()));
	}
}
