using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;
using ns8;

namespace ns0;

internal static class Class318
{
	[CompilerGenerated]
	internal sealed class Class319
	{
		public CancellationToken cancellationToken;

		internal Task? method_1086()
		{
			return smethod_1628(cancellationToken);
		}
	}

	internal static readonly object @object = new object();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static volatile bool @bool = false;

	internal static double @double = 3.0;

	internal static double double_0 = 90.0;

	internal static string @string = StringDecryptor.Decode_1026();

	internal static short @short = 83;

	internal static string CardId = StringDecryptor.Decode_1027();

	internal static short short_0 = 32;

	internal static bool bool_0 = true;

	internal static volatile bool bool_1 = false;

	public static bool smethod_1624(bool P_0)
	{
		Class320 @class = Class320.smethod_1630();
		lock (@object)
		{
			@double = @class.property_89;
			double_0 = @class.property_90;
			string text = Struct359.smethod_3927(StringDecryptor.Decode_76());
			@string = (string.IsNullOrWhiteSpace(text) ? StringDecryptor.Decode_1026() : text.Trim());
			@short = UtilityHelper.smethod_4012(@string);
			if (@short == 0)
			{
				@short = 83;
			}
			string text2 = Struct359.smethod_3927(StringDecryptor.Decode_75());
			CardId = (string.IsNullOrWhiteSpace(text2) ? StringDecryptor.Decode_1027() : text2.Trim());
			short_0 = UtilityHelper.smethod_4012(CardId);
			if (short_0 == 0)
			{
				short_0 = 32;
			}
			bool_0 = true;
		}
		if (P_0)
		{
			smethod_1625();
		}
		else
		{
			smethod_1626();
		}
		return true;
	}

	public static void smethod_1625()
	{
		lock (@object)
		{
			if (!@bool)
			{
				@bool = true;
				cancellationTokenSource = new CancellationTokenSource();
				CancellationToken cancellationToken = cancellationTokenSource.Token;
				task = Task.Run(() => smethod_1628(cancellationToken));
			}
		}
	}

	public static void smethod_1626()
	{
		lock (@object)
		{
			@bool = false;
			try
			{
				cancellationTokenSource?.Cancel();
				cancellationTokenSource = null;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1028(), 101, StringDecryptor.Decode_569());
			}
			smethod_1627();
		}
	}

	internal static void smethod_1627()
	{
		bool_1 = false;
		short num = (short)((@short != 0) ? @short : 83);
		try
		{
			MemoryPool.smethod_4017(num, false);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1028(), 114, StringDecryptor.Decode_1029());
		}
	}

	internal static async Task smethod_1628(CancellationToken P_0)
	{
		try
		{
			while (!P_0.IsCancellationRequested && @bool)
			{
				try
				{
					bool flag = false;
					bool num = WindowManager.sproperty_12.method_2244();
					bool flag2 = ThreadWorker.sproperty_11.method_2210();
					bool flag3 = bool_0 && short_0 != 0 && Class879.smethod_4116(short_0);
					if (num && !flag2 && !flag3 && @bool)
					{
						(float, float, float, nint)? tuple = ClientCore.smethod_690();
						(float, float)? tuple2 = ClientCore.smethod_691();
						if (tuple.HasValue && tuple2.HasValue)
						{
							float item = tuple.Value.Item1;
							float item2 = tuple.Value.Item2;
							float item3 = tuple.Value.Item3;
							float item4 = tuple2.Value.Item1;
							List<(float, float, float, nint, string)> item5 = ClientCore.smethod_836(tuple.Value.Item4).Entities;
							if (item5 != null && item5.Count > 0)
							{
								double num2 = double.MaxValue;
								bool flag4 = false;
								foreach (var item6 in item5)
								{
									if (Class964.smethod_4586(item6.Item4, item6.Item5))
									{
										continue;
									}
									double num3 = item6.Item1 - item;
									double num4 = item6.Item2 - item2;
									double num5 = item6.Item3 - item3;
									double num6 = num3 * num3 + num4 * num4 + num5 * num5;
									if (!(num6 < 0.001) && !(num6 > 64.0))
									{
										double num7 = Math.Sqrt(num6);
										if (Math.Abs(AimCalculator.smethod_4270(AimCalculator.smethod_4267(Math.Atan2(0.0 - num3, num5)) - (double)item4)) <= double_0 / 2.0 && num7 < num2)
										{
											num2 = num7;
											flag4 = true;
										}
									}
								}
								if (flag4)
								{
									flag = num2 < @double || (!(num2 > @double + 0.2) && bool_1);
								}
							}
						}
					}
					if (!@bool || P_0.IsCancellationRequested)
					{
						break;
					}
					if (flag)
					{
						if (!bool_1)
						{
							bool_1 = true;
							MemoryPool.smethod_4017(@short, true);
						}
					}
					else if (bool_1)
					{
						smethod_1627();
					}
				}
				catch
				{
					smethod_1627();
				}
				try
				{
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
			}
		}
		finally
		{
			smethod_1627();
		}
	}

	internal static void smethod_1629()
	{
		smethod_1624(NotificationState.smethod_4609(StringDecryptor.Decode_1030()));
	}
}
