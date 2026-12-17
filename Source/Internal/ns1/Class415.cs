using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class415
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Class416
	{
		public static readonly Class416 class416 = new Class416();

		public static Action action;

		public static Func<Task, int> func_2;

		internal void method_1202()
		{
			smethod_1999();
		}

		internal int method_1203(Task P_0)
		{
			return Interlocked.Exchange(ref int_4, 0);
		}
	}

	private static readonly object @object = new object();

	private static bool @bool;

	private static string @string = StringDecryptor.Decode_1183();

	private static int @int = 150;

	private static int int_0 = 650;

	private static bool bool_0 = true;

	private static CancellationTokenSource? cancellationTokenSource;

	private const int int_1 = 150;

	private const int int_2 = 60;

	private const int int_3 = 70;

	private static int int_4 = 0;

	public static void smethod_1995(bool P_0, string P_1, int P_2, int P_3, bool P_4 = true)
	{
		lock (@object)
		{
			@bool = P_0;
			@string = (string.IsNullOrWhiteSpace(P_1) ? StringDecryptor.Decode_1183() : P_1.Trim().ToLowerInvariant());
			@int = Math.Clamp(P_2, 50, 500);
			int_0 = Math.Clamp(P_3, 80, 2000);
			bool_0 = P_4;
		}
		if (P_0)
		{
			Class988 @class = Class988.smethod_4625();
			string text = StringDecryptor.Decode_1184();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendFormatted(@int);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1154());
			@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
			smethod_1996();
		}
		else
		{
			smethod_1997();
		}
	}

	public static void smethod_1996()
	{
		Class848.smethod_3993(StringDecryptor.Decode_1184());
		Class848.smethod_3990(new Class847(StringDecryptor.Decode_1184(), @string, delegate
		{
			smethod_1999();
		}));
	}

	public static void smethod_1997()
	{
		Class848.smethod_3993(StringDecryptor.Decode_1184());
		cancellationTokenSource?.Cancel();
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
		Interlocked.Exchange(ref int_4, 0);
		Class103.smethod_630(-1);
	}

	public static void smethod_1998(string P_0)
	{
		lock (@object)
		{
			@string = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_1183() : P_0.Trim().ToLowerInvariant());
		}
		if (@bool)
		{
			smethod_1996();
		}
	}

	private static async Task smethod_1999()
	{
		if (Interlocked.CompareExchange(ref int_4, 1, 0) != 0)
		{
			return;
		}
		bool flag;
		int num;
		int num2;
		bool flag2;
		lock (@object)
		{
			flag = @bool;
			num = @int;
			num2 = int_0;
			flag2 = bool_0;
		}
		int num3 = Class881.smethod_4128();
		if (flag && num3 < 0)
		{
			Class881.smethod_4133(StringDecryptor.Decode_1184(), StringDecryptor.Decode_723());
			Interlocked.Exchange(ref int_4, 0);
			return;
		}
		if (!flag || Class896.sproperty_11.method_2210() || !Class900.sproperty_12.method_2244())
		{
			Interlocked.Exchange(ref int_4, 0);
			return;
		}
		CancellationToken cancellationToken = Class913.smethod_4218(ref cancellationTokenSource);
		int num4 = Class103.smethod_969();
		if (num4 < 0 || num4 > 8)
		{
			num4 = Class103.smethod_631();
		}
		try
		{
			_ = 5;
			try
			{
				if (num4 != num3)
				{
					Class103.smethod_630(num3);
					await Class856.smethod_4018((num3 + 1).ToString(), 12, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					long num5 = Environment.TickCount64 + 150;
					while (true)
					{
						int num6 = Class103.smethod_969();
						if (num6 < 0 || num6 == num3 || Environment.TickCount64 >= num5)
						{
							break;
						}
						await Task.Delay(5, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					int num7 = Class103.smethod_969();
					if (num7 >= 0 && num7 != num3)
					{
						return;
					}
					await Task.Delay(Math.Max(60, num), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					goto IL_039c;
				}
				if (num > 0)
				{
					await Task.Delay(num, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				goto IL_039c;
				IL_039c:
				Class946.smethod_4531(true);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3608());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_494());
				NotificationManager.ShowNotification(defaultInterpolatedStringHandler.ToStringAndClear(), 1.5);
				await smethod_2000(num2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				await Task.Delay(70, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				Class946.smethod_4531(false);
				goto end_IL_011b;
			}
			catch (OperationCanceledException)
			{
				goto end_IL_011b;
			}
			catch (Exception)
			{
				goto end_IL_011b;
			}
			end_IL_011b:;
		}
		finally
		{
			try
			{
				if (flag2 && num4 >= 0 && num4 != num3)
				{
					Class103.smethod_630(num4);
					await Class856.smethod_4018((num4 + 1).ToString(), 12, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					await Task.Delay(25, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex3)
			{
				Class918.smethod_4230(ex3, StringDecryptor.Decode_3609(), 194, StringDecryptor.Decode_3610());
			}
			finally
			{
				Class103.smethod_630(-1);
				Task.Delay(60).ContinueWith((Task P_0) => Interlocked.Exchange(ref int_4, 0));
			}
		}
	}

	private static async Task smethod_2000(int P_0, CancellationToken P_1)
	{
		string text = Struct359.smethod_3927(StringDecryptor.Decode_85());
		short num = (short)((!string.IsNullOrEmpty(text) && !text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase)) ? Class848.smethod_4012(text) : 0);
		if (num == 0)
		{
			Class856.smethod_4015(8);
			try
			{
				await Task.Delay(P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			finally
			{
				Class856.smethod_4015(16);
			}
		}
		Class856.smethod_4017(num, true);
		try
		{
			await Task.Delay(P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			Class856.smethod_4017(num, false);
		}
	}

	internal static void smethod_2001()
	{
		Class417 @class = Class417.smethod_2002();
		smethod_1995(Class975.smethod_4609(StringDecryptor.Decode_100()), Class975.smethod_4610(StringDecryptor.Decode_1185()), @class.property_145, @class.property_146, @class.property_147);
	}
}
