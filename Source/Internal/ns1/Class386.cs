using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;
using ns4;
using ns8;

namespace ns1;

internal static class Class386
{
	[CompilerGenerated]
	internal static class Class387
	{
		public static Action<Struct389> action_1;
	}

	internal static float @float = 1f;

	internal static float float_0 = 1f;

	internal static bool @bool;

	internal static bool bool_0;

	internal static float float_1 = 1.5f;

	internal static ResourceRegistry? class175;

	internal static readonly object @object = new object();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static float float_2 = 1f;

	internal static long @long;

	public const int @int = 0;

	public const int int_0 = 1;

	public const int int_1 = 2;

	internal static int int_2 = 0;

	internal static bool bool_3;

	internal static int int_3 = 150;

	internal static int int_4 = 150;

	internal static int int_5 = 100;

	[SpecialName]
	public static float smethod_1871()
	{
		return @float;
	}

	[SpecialName]
	public static float smethod_1872()
	{
		return float_0;
	}

	[SpecialName]
	public static float smethod_1873()
	{
		return float_1;
	}

	[SpecialName]
	public static ResourceRegistry? smethod_1874()
	{
		return class175;
	}

	[SpecialName]
	public static bool smethod_1875()
	{
		return @bool;
	}

	public static bool smethod_1876(bool P_0, float P_1, float P_2, float P_3 = 1.5f, ResourceRegistry? P_4 = null)
	{
		@bool = P_0;
		@float = P_1;
		float_0 = P_2;
		bool_0 = int_2 == 1;
		float_1 = Math.Clamp(P_3, 0.1f, 3f);
		if (P_4 != null)
		{
			class175 = P_4;
		}
		if (P_0)
		{
			ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_182(), smethod_1879());
			if (int_2 == 1)
			{
				smethod_1882(class175);
			}
			else
			{
				smethod_1883();
			}
		}
		else
		{
			smethod_1883();
		}
		bool flag = P_0 && int_2 == 2;
		if (flag)
		{
			Class89.smethod_107().method_278();
		}
		Class89.smethod_107().method_285(flag, int_3, int_3 < int_4, int_3, int_4, int_5);
		return ClientCore.smethod_1040(P_0 && int_2 == 0, P_1, P_2);
	}

	[SpecialName]
	public static int smethod_1877()
	{
		return int_2;
	}

	public static void smethod_1878(int P_0)
	{
		int_2 = Math.Clamp(P_0, 0, 2);
	}

	internal static string smethod_1879()
	{
		switch (int_2)
		{
		case 1:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1152());
			defaultInterpolatedStringHandler.AppendFormatted(float_1, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		case 2:
		{
			string text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (int_3 >= int_4)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1153());
				defaultInterpolatedStringHandler.AppendFormatted(int_3);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1154());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1153());
				defaultInterpolatedStringHandler.AppendFormatted(int_3);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_449());
				defaultInterpolatedStringHandler.AppendFormatted(int_4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1154());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text2 = default!;
			if (int_5 >= 100)
			{
				return text2;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
			defaultInterpolatedStringHandler.AppendFormatted(int_5);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		default:
		{
			int num = (int)Math.Round(@float * 100f);
			int num2 = (int)Math.Round(float_0 * 100f);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (num != num2)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1155());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		}
	}

	[SpecialName]
	public static bool smethod_1880()
	{
		return bool_3;
	}

	public static void smethod_1881(bool P_0, int P_1, int P_2, int P_3)
	{
		int_5 = Math.Clamp(P_3, 0, 100);
		bool_3 = P_0;
		int_3 = Math.Clamp(Math.Min(P_1, P_2), 50, 5000);
		int_4 = Math.Clamp(Math.Max(P_1, P_2), 50, 5000);
	}

	internal static void smethod_1882(ResourceRegistry? P_0)
	{
		if (P_0 != null)
		{
			Class902.sproperty_13.method_2261(smethod_1885);
			Class902.sproperty_13.method_2260(smethod_1885);
			Class902.sproperty_13.method_2266(P_0);
		}
	}

	internal static void smethod_1883()
	{
		Class902.sproperty_13.method_2261(smethod_1885);
		Class902.sproperty_13.method_2267();
		smethod_1884();
	}

	internal static void smethod_1884()
	{
		lock (@object)
		{
			cancellationTokenSource?.Cancel();
			cancellationTokenSource = null;
			if (bool_1)
			{
				bool_1 = false;
				if (bool_2)
				{
					ClientCore.smethod_1025(true, float_2);
				}
				else
				{
					ClientCore.smethod_1025(false, 1f);
				}
			}
		}
	}

	internal static void smethod_1885(Struct389 P_0)
	{
		if (@bool && bool_0 && WindowManager.sproperty_12.method_2244() && !ThreadWorker.sproperty_11.method_2210())
		{
			smethod_1886();
		}
	}

	internal static async Task smethod_1886()
	{
		CancellationToken token;
		lock (@object)
		{
			@long = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			if (bool_1)
			{
				return;
			}
			cancellationTokenSource?.Cancel();
			cancellationTokenSource = new CancellationTokenSource();
			token = cancellationTokenSource.Token;
			bool_1 = true;
			bool_2 = ClientCore.smethod_1030();
			float_2 = Class382.smethod_1864();
		}
		try
		{
			ClientCore.smethod_1025(true, float_1);
			await Task.Delay(35, token).ConfigureAwait(continueOnCapturedContext: false);
			long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			float num2 = ClientCore.smethod_690()?.Y ?? 0f;
			int num3 = 0;
			bool flag = false;
			bool flag2 = false;
			while (!token.IsCancellationRequested)
			{
				long num4 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				if (num4 - @long > 800 || num4 - num > 1500)
				{
					break;
				}
				Class978.Struct424? @struct = Class978.smethod_4615();
				int num5;
				if (@struct.HasValue)
				{
					Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
					num5 = (Class978.smethod_4617(valueOrDefault) ? 1 : 0);
				}
				else
				{
					num5 = 0;
				}
				if (num5 == 0)
				{
					flag2 = true;
				}
				else if (flag2)
				{
					break;
				}
				(float, float, float, nint)? tuple = ClientCore.smethod_690();
				if (tuple.HasValue)
				{
					float item = tuple.Value.Item2;
					float num6 = item - num2;
					if (Math.Abs(num6) > 0.02f)
					{
						flag = true;
					}
					if (flag)
					{
						if (num6 >= -0.005f)
						{
							num3++;
							if (num3 >= 2)
							{
								break;
							}
						}
						else
						{
							num3 = 0;
						}
					}
					else if (num4 - num > 80 && Math.Abs(item - num2) < 0.005f)
					{
						num3++;
						if (num3 >= 3)
						{
							break;
						}
					}
					num2 = item;
				}
				await Task.Delay(8, token).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3603(), 276, StringDecryptor.Decode_3604());
		}
		finally
		{
			lock (@object)
			{
				if (bool_1)
				{
					bool_1 = false;
					if (bool_2)
					{
						ClientCore.smethod_1025(true, float_2);
					}
					else
					{
						ClientCore.smethod_1025(false, 1f);
					}
				}
			}
		}
	}

	internal static void smethod_1887()
	{
		Class388 @class = Class388.smethod_1888();
		smethod_1878(@class.property_114);
		smethod_1881(int_2 == 2, (int)@class.property_118.method_2637(), (int)@class.property_118.method_2639(), @class.property_119);
		smethod_1876(NotificationState.smethod_4609(StringDecryptor.Decode_182()), (float)@class.property_115, (float)@class.property_116, (float)@class.property_117, NotificationState.smethod_4605());
	}
}
