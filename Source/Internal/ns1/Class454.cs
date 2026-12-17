using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class454
{
	[CompilerGenerated]
	private static class Class455
	{
		public static Func<bool> func_1;

		public static Func<CancellationToken, Task<bool>> func_2;

		public static Func<string, bool> func_2_0;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class456
	{
		public static readonly Class456 class456 = new Class456();

		public static Func<bool> func_1;

		internal bool method_1309()
		{
			Struct77? @struct = Class103.smethod_607();
			if (@struct.HasValue)
			{
				Struct77 valueOrDefault = @struct.GetValueOrDefault();
				if (!valueOrDefault.method_817())
				{
					return smethod_2163(valueOrDefault.method_805());
				}
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class457
	{
		public CancellationToken cancellationToken;

		internal Task? method_1310()
		{
			return smethod_2156(cancellationToken);
		}
	}

	[CompilerGenerated]
	private sealed class Class458
	{
		public int @int;

		internal Task<bool> method_1311(CancellationToken P_0)
		{
			return smethod_2161(@int, 0, P_0);
		}
	}

	private static readonly object @object = new object();

	private static volatile bool @bool;

	private static CancellationTokenSource? cancellationTokenSource;

	private static int @int = 10;

	private static int int_0 = 30;

	private static bool bool_0;

	private static bool bool_1;

	private static bool bool_2;

	private static readonly Random random = new Random();

	private const int int_1 = 1500;

	private const int int_2 = 80;

	private const int int_3 = 300;

	private const int int_4 = 0;

	private static long @long;

	private static string? @string;

	private static int int_5;

	private static bool bool_3;

	private static bool bool_4;

	private const string string_0 = "autototem";

	private static int int_6 = -1;

	[SpecialName]
	public static bool smethod_2148()
	{
		return @bool;
	}

	public static void smethod_2149(int P_0, int P_1, bool P_2, bool P_3, bool P_4)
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

	private static int smethod_2150()
	{
		lock (@object)
		{
			return random.Next(@int, int_0 + 1);
		}
	}

	public static void smethod_2151()
	{
		if (!@bool)
		{
			@bool = true;
			Class857.smethod_4029(new Class857.Class858(StringDecryptor.Decode_1220(), 0, smethod_2158, smethod_2159));
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Task.Run(() => smethod_2156(cancellationToken));
		}
	}

	public static void smethod_2152()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
		int_6 = -1;
		Class857.smethod_4030(StringDecryptor.Decode_1220());
		Class988.smethod_4625().method_2473(StringDecryptor.Decode_1221(), StringDecryptor.Decode_0());
	}

	private static long smethod_2153()
	{
		if (@long != 0L)
		{
			return Environment.TickCount64 - @long;
		}
		return 0L;
	}

	private static void smethod_2154(Struct77? P_0)
	{
		if (!P_0.HasValue)
		{
			return;
		}
		if (P_0.Value.method_817())
		{
			if (@long == 0L)
			{
				@long = Environment.TickCount64;
				@string = null;
			}
		}
		else if (@long != 0L)
		{
			@long = 0L;
		}
	}

	private static void smethod_2155(string? P_0, string? P_1 = null)
	{
		if (@long != 0L && !(P_0 == @string))
		{
			@string = P_0;
		}
	}

	private static async Task smethod_2156(CancellationToken P_0)
	{
		long num = 0L;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				smethod_2162();
				bool flag = Class900.sproperty_12.method_2244();
				bool flag2 = Class896.sproperty_11.method_2210();
				Class857.smethod_4026(flag2);
				if (Class857.smethod_4024())
				{
					continue;
				}
				int num2 = Class905.sproperty_14.method_2281();
				Struct77? @struct = Class103.smethod_607();
				bool flag3;
				bool flag4;
				lock (@object)
				{
					flag3 = bool_0;
					flag4 = bool_1;
				}
				int num3 = Class881.smethod_4123(smethod_2163, flag4 ? 9 : 0, 35);
				smethod_2154(@struct);
				if (!flag2)
				{
					bool_3 = false;
				}
				if (Environment.TickCount64 < num)
				{
					smethod_2155(StringDecryptor.Decode_3633());
				}
				else if (flag2 && bool_3)
				{
					smethod_2155(StringDecryptor.Decode_3634());
				}
				else if (!flag || num2 != 1)
				{
					string text;
					if (flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3635());
						defaultInterpolatedStringHandler.AppendFormatted(num2);
						text = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						text = StringDecryptor.Decode_2506();
					}
					smethod_2155(text);
				}
				else if (flag2 && (!Class857.smethod_4023() || Class857.smethod_4027()))
				{
					smethod_2155((!Class857.smethod_4023()) ? StringDecryptor.Decode_3637() : StringDecryptor.Decode_3636());
				}
				else if (flag2 && !Class857.smethod_4022())
				{
					smethod_2155(StringDecryptor.Decode_3638(), Class857.smethod_4021());
				}
				else if (!flag2 && Class327.smethod_1652())
				{
					smethod_2155(StringDecryptor.Decode_3639());
				}
				else if (!flag2 && flag3)
				{
					smethod_2155(StringDecryptor.Decode_3640());
				}
				else
				{
					if (!@struct.HasValue || !@struct.Value.method_817())
					{
						continue;
					}
					if (num3 < 0)
					{
						smethod_2155(StringDecryptor.Decode_3641());
						continue;
					}
					smethod_2155(null);
					if (!Class857.smethod_4050())
					{
						if (!bool_4)
						{
							NotificationManager.ShowNotification(StringDecryptor.Decode_3642(), 2.0);
						}
						bool_4 = true;
						num = Environment.TickCount64 + 1500;
						continue;
					}
					bool_4 = false;
					if (!(await Class857.semaphoreSlim.WaitAsync(0, P_0).ConfigureAwait(continueOnCapturedContext: false)))
					{
						continue;
					}
					bool flag6;
					try
					{
						bool flag5 = ((!flag2) ? (await smethod_2157(num3, P_0).ConfigureAwait(continueOnCapturedContext: false)) : (await smethod_2160(num3, P_0).ConfigureAwait(continueOnCapturedContext: false)));
						flag6 = flag5;
					}
					finally
					{
						Class857.semaphoreSlim.Release();
					}
					if (flag6)
					{
						int_5 = 0;
					}
					else
					{
						if (!flag2 && Class857.smethod_4032())
						{
							continue;
						}
						if (flag2 && Class896.sproperty_11.method_2210())
						{
							bool_3 = true;
						}
						else if (!flag2)
						{
							if (++int_5 == 3)
							{
								NotificationManager.ShowNotification(StringDecryptor.Decode_3643(), 1.5);
							}
							num = Environment.TickCount64 + ((int_5 == 1) ? 80 : 1500);
						}
					}
					continue;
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

	private static Task<bool> smethod_2157(int P_0, CancellationToken P_1)
	{
		int num;
		int num2;
		IDisposable preAim = (Class857.smethod_4046(P_0, out num, out num2) ? Class857.smethod_4044(num, num2) : null);
		return Class857.smethod_4034(StringDecryptor.Decode_1220(), (CancellationToken cancellationToken) => smethod_2161(P_0, 0, cancellationToken), P_1, preAim);
	}

	private static bool smethod_2158()
	{
		if (!@bool)
		{
			return false;
		}
		bool flag;
		bool flag2;
		lock (@object)
		{
			flag = bool_0;
			flag2 = bool_1;
		}
		if (!flag)
		{
			Struct77? @struct = Class103.smethod_607();
			if (@struct.HasValue && @struct.GetValueOrDefault().method_817())
			{
				return Class881.smethod_4123(smethod_2163, flag2 ? 9 : 0, 35) >= 0;
			}
		}
		return false;
	}

	private static Task<bool> smethod_2159(CancellationToken P_0)
	{
		bool flag;
		lock (@object)
		{
			flag = bool_1;
		}
		int num = Class881.smethod_4123(smethod_2163, flag ? 9 : 0, 35);
		if (num >= 0)
		{
			return smethod_2161(num, 0, P_0);
		}
		return Task.FromResult(result: false);
	}

	private static Task<bool> smethod_2160(int P_0, CancellationToken P_1)
	{
		return smethod_2161(P_0, 0, P_1, 1);
	}

	private static async Task<bool> smethod_2161(int P_0, int P_1, CancellationToken P_2, int P_3 = 3)
	{
		if (!Class857.smethod_4046(P_0, out var num, out var num2))
		{
			return false;
		}
		Class900.sproperty_12.method_2245();
		for (int i = 0; i < P_3; i++)
		{
			if (!Class896.sproperty_11.method_2210())
			{
				return false;
			}
			int num3 = smethod_2150();
			int num4 = ((i == 0) ? Math.Max(num3, P_1) : num3);
			_ = Environment.TickCount64;
			if (await Class857.smethod_4040(num, num2, Class857.Enum42.enum42_0, true, num4, i == 0, P_2).ConfigureAwait(continueOnCapturedContext: false) && await Class857.smethod_4053(delegate
			{
				Struct77? @struct = Class103.smethod_607();
				if (@struct.HasValue)
				{
					Struct77 valueOrDefault = @struct.GetValueOrDefault();
					if (!valueOrDefault.method_817())
					{
						return smethod_2163(valueOrDefault.method_805());
					}
				}
				return false;
			}, Math.Max(300, num3 * 2), P_2).ConfigureAwait(continueOnCapturedContext: false))
			{
				return true;
			}
		}
		return false;
	}

	private static void smethod_2162()
	{
		Struct77[] array = Class881.smethod_4121();
		if (array == null)
		{
			return;
		}
		int num = 0;
		Struct77[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Struct77 @struct = array2[i];
			if (!@struct.method_817() && smethod_2163(@struct.method_805()))
			{
				num += @struct.method_803();
			}
		}
		Struct77? struct2 = Class103.smethod_607();
		if (struct2.HasValue)
		{
			Struct77 valueOrDefault = struct2.GetValueOrDefault();
			if (!valueOrDefault.method_817() && smethod_2163(valueOrDefault.method_805()))
			{
				num += valueOrDefault.method_803();
			}
		}
		if (num == int_6)
		{
			return;
		}
		bool flag;
		lock (@object)
		{
			flag = bool_2;
		}
		if (flag && int_6 >= 0 && num < int_6)
		{
			string message;
			if (num != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1222());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1223());
				defaultInterpolatedStringHandler.AppendFormatted((num == 1) ? StringDecryptor.Decode_0() : StringDecryptor.Decode_510());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1224());
				message = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				message = StringDecryptor.Decode_1225();
			}
			NotificationManager.ShowNotification(message, 2.0);
		}
		int_6 = num;
		Class988.smethod_4625().method_2473(StringDecryptor.Decode_1221(), num.ToString());
	}

	private static bool smethod_2163(string P_0)
	{
		return P_0.Contains(StringDecryptor.Decode_1226(), StringComparison.OrdinalIgnoreCase);
	}

	internal static void smethod_2164()
	{
		Class459 @class = Class459.smethod_2165();
		smethod_2149((int)@class.property_196.method_2637(), (int)@class.property_196.method_2639(), @class.property_198, @class.property_199, @class.property_197);
		if (Class975.smethod_4609(StringDecryptor.Decode_1220()))
		{
			smethod_2151();
		}
		else
		{
			smethod_2152();
		}
	}
}
