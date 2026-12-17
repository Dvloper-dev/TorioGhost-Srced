using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns19;
using ns3;
using ns4;
using ns8;

namespace ns1;

internal static class Class359
{
	[CompilerGenerated]
	private static class Class360
	{
		public static Action<Struct389> action_1;
	}

	[CompilerGenerated]
	private sealed class Class361
	{
		public CancellationToken cancellationToken;

		internal async Task? method_1174()
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				try
				{
					Class978.Struct424? @struct = Class978.smethod_4615();
					int num;
					if (@struct.HasValue)
					{
						Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
						num = (Class978.smethod_4617(valueOrDefault) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					bool_2 = (byte)num != 0;
					if (num != 0)
					{
						long_0 = Environment.TickCount64;
					}
				}
				catch (Exception ex)
				{
					Class918.smethod_4230(ex, StringDecryptor.Decode_3905(), 287, StringDecryptor.Decode_3906());
				}
				try
				{
					await Task.Delay(15, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
		}
	}

	private static Class175? class175;

	private static bool @bool;

	private static string @string = StringDecryptor.Decode_1132();

	private static readonly object @object = new object();

	private static int @int;

	private static double @double;

	private const double double_0 = 1.5;

	private static int int_0 = 100;

	private static double double_1 = 90.0;

	private static bool bool_0;

	private static bool bool_1 = true;

	private const int int_1 = 15;

	private const long @long = 120L;

	private static long long_0 = -4611686018427387904L;

	private static volatile bool bool_2;

	private static CancellationTokenSource? cancellationTokenSource;

	public static Class175? sproperty_7 => class175;

	[SpecialName]
	public static string smethod_1781()
	{
		return @string;
	}

	[SpecialName]
	public static int smethod_1782()
	{
		return int_0;
	}

	[SpecialName]
	public static double smethod_1783()
	{
		return double_1;
	}

	[SpecialName]
	public static bool smethod_1784()
	{
		return bool_0;
	}

	[SpecialName]
	public static bool smethod_1785()
	{
		return bool_1;
	}

	public static void smethod_1786(string P_0)
	{
		lock (@object)
		{
			@string = P_0;
		}
	}

	public static bool smethod_1787(bool P_0, Class175? scanResults, string P_2, int P_3 = 100, double P_4 = 90.0, bool P_5 = false, bool P_6 = true)
	{
		lock (@object)
		{
			class175 = scanResults;
			@string = P_2;
			int_0 = Math.Clamp(P_3, 0, 100);
			double_1 = Math.Clamp(P_4, 30.0, 180.0);
			bool_0 = P_5;
			bool_1 = P_6;
		}
		if (P_0)
		{
			Class988.smethod_4625().method_2473(StringDecryptor.Decode_1130(), StringDecryptor.Decode_0());
			return smethod_1788();
		}
		smethod_1789();
		return true;
	}

	public static bool smethod_1788()
	{
		if (@bool)
		{
			return true;
		}
		Class175 @class;
		lock (@object)
		{
			@class = class175;
		}
		if (@class == null)
		{
			return false;
		}
		Class902.sproperty_13.method_2260(smethod_1791);
		if (!Class902.sproperty_13.method_2266(@class))
		{
			Class902.sproperty_13.method_2261(smethod_1791);
			return false;
		}
		Class896.sproperty_11.method_2219();
		Class891.smethod_4185().method_2189();
		if (!Class103.smethod_644() && @class.method_862(Class197.class195_11.method_931()))
		{
			Class103.smethod_647(@class);
		}
		smethod_1793();
		lock (@object)
		{
			@bool = true;
			@int = 0;
			@double = 0.0;
		}
		return true;
	}

	public static void smethod_1789()
	{
		if (!@bool)
		{
			return;
		}
		Class902.sproperty_13.method_2261(smethod_1791);
		Class902.sproperty_13.method_2267();
		Class891.smethod_4185().method_2190();
		cancellationTokenSource?.Cancel();
		cancellationTokenSource = null;
		lock (@object)
		{
			@bool = false;
		}
	}

	public static void smethod_1790()
	{
		smethod_1789();
		Class902.sproperty_13.method_2268();
	}

	private static void smethod_1791(Struct389 P_0)
	{
		smethod_1792();
	}

	private static async Task smethod_1792()
	{
		try
		{
			string text;
			double num2;
			bool flag;
			bool flag2;
			lock (@object)
			{
				if (!@bool)
				{
					return;
				}
				double num = smethod_1794();
				if (num - @double > 1.5)
				{
					@int = 0;
				}
				@int++;
				@double = num;
				text = @string;
				num2 = double_1;
				flag = bool_1;
				flag2 = @int >= 2;
				if (bool_0 && !Class891.smethod_4185().method_2185())
				{
					flag2 = false;
				}
			}
			if (flag && Class103.smethod_649())
			{
				flag2 = false;
			}
			if (Environment.TickCount64 - long_0 > 120)
			{
				flag2 = false;
			}
			if (!flag2 || Class953.sproperty_16.method_2350() == IntPtr.Zero || !Class900.sproperty_12.method_2244() || Class896.sproperty_11.method_2210() || Class103.smethod_226() || Class306.smethod_1588().method_2364() || (int_0 < 100 && Random.Shared.Next(0, 100) >= int_0))
			{
				return;
			}
			if (num2 < 180.0)
			{
				(float, float, float, nint)? tuple = Class103.smethod_690();
				(float, float)? tuple2 = Class103.smethod_691();
				if (tuple.HasValue && tuple2.HasValue)
				{
					float item = tuple.Value.Item1;
					float item2 = tuple.Value.Item2;
					float item3 = tuple.Value.Item3;
					float item4 = tuple2.Value.Item1;
					List<(float, float, float, nint, string)> item5 = Class103.smethod_836(tuple.Value.Item4).Entities;
					if (item5 == null || item5.Count <= 0)
					{
						return;
					}
					bool flag3 = false;
					foreach (var item6 in item5)
					{
						double num3 = item6.Item1 - item;
						double num4 = item6.Item2 - item2;
						double num5 = item6.Item3 - item3;
						double num6 = num3 * num3 + num4 * num4 + num5 * num5;
						if (!(num6 < 0.001) && !(num6 > 64.0) && Math.Abs(Class936.smethod_4270(Class936.smethod_4267(Math.Atan2(0.0 - num3, num5)) - (double)item4)) <= num2 / 2.0)
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						return;
					}
				}
			}
			short num7 = Class848.smethod_4012(text);
			if (num7 == 0)
			{
				return;
			}
			Class848.smethod_4003(num7, false);
			int num8 = 0;
			while (num8 < 150)
			{
				await Task.Delay(10).ConfigureAwait(continueOnCapturedContext: false);
				num8 += 10;
				if (!bool_2)
				{
					break;
				}
			}
			Class848.smethod_4003(num7, true);
		}
		catch (Exception)
		{
		}
	}

	private static void smethod_1793()
	{
		cancellationTokenSource?.Cancel();
		CancellationToken cancellationToken = (cancellationTokenSource = new CancellationTokenSource()).Token;
		Task.Run(async delegate
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				try
				{
					Class978.Struct424? @struct = Class978.smethod_4615();
					int num;
					if (@struct.HasValue)
					{
						Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
						num = (Class978.smethod_4617(valueOrDefault) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					bool_2 = (byte)num != 0;
					if (num != 0)
					{
						long_0 = Environment.TickCount64;
					}
				}
				catch (Exception ex)
				{
					Class918.smethod_4230(ex, StringDecryptor.Decode_3905(), 287, StringDecryptor.Decode_3906());
				}
				try
				{
					await Task.Delay(15, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
		});
	}

	private static double smethod_1794()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	internal static void smethod_1795()
	{
		Class362 @class = Class362.smethod_1796();
		smethod_1787(Class975.smethod_4609(StringDecryptor.Decode_1131()), Class975.smethod_4605(), Class975.smethod_4610(StringDecryptor.Decode_77()), @class.property_105, @class.property_106, @class.property_107, @class.property_108);
	}
}
