using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns1;
using ns3;
using ns4;
using ns6;

namespace ns0;

internal static class Class207
{
	public enum Enum8
	{
		enum8,
		enum8_0,
		enum8_1,
		enum8_2
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class208
	{
		public static readonly Class208 class208 = new Class208();

		public static Action action;

		internal void method_942()
		{
			if (@bool || (!Class973.sproperty_17.method_2388() && !WindowManager.sproperty_12.method_2244()) || ThreadWorker.sproperty_11.method_2210() || !ClientCore.smethod_387() || (!ClientCore.smethod_389() && !ClientCore.smethod_388()) || !ClientCore.smethod_690().HasValue)
			{
				return;
			}
			float? num = ClientCore.smethod_403();
			float? num2 = ClientCore.smethod_404();
			if (num.HasValue || num2.HasValue)
			{
				@bool = true;
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_550(), true);
				Class946.smethod_4531(true);
				bool flag = enum8 == Enum8.enum8_0;
				if (enum8 == Enum8.enum8_1)
				{
					flag = bool_0;
					bool_0 = !bool_0;
				}
				else if (enum8 == Enum8.enum8_2)
				{
					flag = Random.Shared.Next(2) == 0;
				}
				Class913.smethod_4218(ref cancellationTokenSource);
				smethod_1258(num, num2, flag, cancellationTokenSource.Token);
			}
		}
	}

	internal static string @string = StringDecryptor.Decode_554();

	internal static int @int = 10;

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Enum8 enum8 = Enum8.enum8;

	internal static bool bool_0;

	internal static double @double = 0.085;

	internal static double double_0 = 0.085;

	internal static bool bool_1;

	public static void smethod_1255(string P_0, double P_1, Enum8 P_2, double P_3, double P_4)
	{
		bool num = bool_1;
		if (num)
		{
			smethod_1257();
		}
		@string = P_0;
		@int = Math.Clamp((int)P_1, 1, 20);
		enum8 = P_2;
		@double = P_3;
		double_0 = P_4;
		if (num)
		{
			smethod_1256();
		}
	}

	public static void smethod_1256()
	{
		bool_1 = true;
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_550(), @string, delegate
		{
			if (!@bool && (Class973.sproperty_17.method_2388() || WindowManager.sproperty_12.method_2244()) && !ThreadWorker.sproperty_11.method_2210() && ClientCore.smethod_387() && (ClientCore.smethod_389() || ClientCore.smethod_388()) && ClientCore.smethod_690().HasValue)
			{
				float? num = ClientCore.smethod_403();
				float? num2 = ClientCore.smethod_404();
				if (num.HasValue || num2.HasValue)
				{
					@bool = true;
					ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_550(), true);
					Class946.smethod_4531(true);
					bool flag = enum8 == Enum8.enum8_0;
					if (enum8 == Enum8.enum8_1)
					{
						flag = bool_0;
						bool_0 = !bool_0;
					}
					else if (enum8 == Enum8.enum8_2)
					{
						flag = Random.Shared.Next(2) == 0;
					}
					Class913.smethod_4218(ref cancellationTokenSource);
					smethod_1258(num, num2, flag, cancellationTokenSource.Token);
				}
			}
		}));
	}

	public static void smethod_1257()
	{
		bool_1 = false;
		UtilityHelper.smethod_3993(StringDecryptor.Decode_550());
		cancellationTokenSource?.Cancel();
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
	}

	internal static async Task smethod_1258(float? P_0, float? P_1, bool P_2, CancellationToken P_3)
	{
		try
		{
			Class396.smethod_1908();
			double x = (20.0 - (double)Math.Clamp(@int, 1, 20)) / 19.0;
			double num = 50.0 + Math.Pow(x, 1.5) * 500.0;
			double num2 = Math.PI * 2.0;
			double num3 = (P_2 ? (-1.0) : 1.0);
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (!P_3.IsCancellationRequested)
			{
				double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
				if (totalMilliseconds >= num || GuiOverlayManager.Instance.OverlayShown || !WindowManager.sproperty_12.method_2244())
				{
					break;
				}
				double num4 = Math.Clamp(totalMilliseconds / num, 0.0, 1.0);
				double num5 = num4 * num4 * (3.0 - 2.0 * num4);
				double num6 = num3 * num2 * num5;
				if (P_0.HasValue)
				{
					ClientCore.smethod_407(AimCalculator.smethod_4260((float)((double)P_0.Value + num6)));
				}
				if (P_1.HasValue)
				{
					ClientCore.smethod_408(AimCalculator.smethod_4260((float)((double)P_1.Value + num6)));
				}
				await Task.Delay(4, P_3).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!P_3.IsCancellationRequested && WindowManager.sproperty_12.method_2244())
			{
				if (P_0.HasValue)
				{
					ClientCore.smethod_407(P_0.Value);
				}
				if (P_1.HasValue)
				{
					ClientCore.smethod_408(P_1.Value);
				}
			}
			if (!P_3.IsCancellationRequested && double_0 > 0.0)
			{
				ClientCore.smethod_999(@double + Random.Shared.NextDouble() * (double_0 - @double), P_3);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3429(), 178, StringDecryptor.Decode_3430());
		}
		finally
		{
			Class396.smethod_1909();
			@bool = false;
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_550(), false);
			Class946.smethod_4531(false);
		}
	}

	internal static void smethod_1259()
	{
		Class209 @class = Class209.smethod_1260();
		string property_ = @class.property_35;
		Enum8 @enum = ((property_ == StringDecryptor.Decode_551()) ? Enum8.enum8_0 : ((property_ == StringDecryptor.Decode_552()) ? Enum8.enum8_1 : ((property_ == StringDecryptor.Decode_553()) ? Enum8.enum8_2 : Enum8.enum8)));
		Enum8 enum2 = @enum;
		smethod_1255(NotificationState.smethod_4610(StringDecryptor.Decode_290()), @class.property_33, enum2, @class.property_34.method_2637(), @class.property_34.method_2639());
		if (NotificationState.smethod_4609(StringDecryptor.Decode_290()))
		{
			smethod_1256();
		}
		else
		{
			smethod_1257();
		}
	}
}
