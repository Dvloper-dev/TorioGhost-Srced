using System;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;

namespace ns0;

internal static class Class310
{
	[CompilerGenerated]
	internal static class Class311
	{
		public static Action action;

		public static Action action_0;
	}

	[CompilerGenerated]
	internal sealed class Class312
	{
		public nint nint;

		public nint nint_0;

		public nint nint_1;

		public byte[] array;

		public byte[] array_0;

		public CancellationToken cancellationToken;

		internal void method_1084()
		{
			smethod_1607(nint, nint_0, nint_1, array, array_0, cancellationToken);
		}
	}

	internal const string @string = "AirStuckHold";

	internal const int @int = 1;

	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static string CardId = StringDecryptor.Decode_55();

	internal static bool bool_0;

	internal static volatile bool bool_1;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static long @long;

	[SpecialName]
	public static bool smethod_1596()
	{
		return bool_1;
	}

	internal static void smethod_1597(string P_0)
	{
	}

	internal static void smethod_1598()
	{
		lock (@object)
		{
			CardId = NotificationState.smethod_4610(StringDecryptor.Decode_1008()) ?? StringDecryptor.Decode_55();
		}
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1008()))
		{
			smethod_1600();
		}
		else
		{
			smethod_1601();
		}
	}

	public static void smethod_1599(string P_0)
	{
		lock (@object)
		{
			CardId = P_0 ?? StringDecryptor.Decode_55();
		}
		if (@bool)
		{
			smethod_1602();
		}
	}

	internal static void smethod_1600()
	{
		@bool = true;
		Class89.smethod_107().method_278();
		smethod_1602();
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1009(), false);
	}

	public static void smethod_1601()
	{
		@bool = false;
		if (bool_0)
		{
			UtilityHelper.smethod_3993(StringDecryptor.Decode_1010());
			bool_0 = false;
		}
		smethod_1605(StringDecryptor.Decode_275());
	}

	internal static void smethod_1602()
	{
		if (bool_0)
		{
			UtilityHelper.smethod_3993(StringDecryptor.Decode_1010());
		}
		string text;
		lock (@object)
		{
			text = CardId;
		}
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1010(), text, smethod_1603, null, smethod_1604));
		bool_0 = true;
	}

	internal static void smethod_1603()
	{
		if (!@bool || bool_1 || !WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || DisposableResource.sproperty_14.method_2281() != 1)
		{
			return;
		}
		Class978.Struct424? @struct = Class978.smethod_4615();
		if (!@struct.HasValue || Class978.smethod_4617(@struct.Value))
		{
			return;
		}
		nint nint = ClientCore.smethod_604();
		byte[] array = ((nint == IntPtr.Zero) ? null : ClientCore.smethod_160(nint + ClientCore.smethod_192(), 16));
		if (array == null)
		{
			return;
		}
		nint nint_0 = (nint)BitConverter.ToInt64(array, 0);
		nint nint_1 = (nint)BitConverter.ToInt64(array, 8);
		byte[] array2 = ClientCore.smethod_160(nint_0, 12);
		byte[] array_0 = ClientCore.smethod_160(nint_1, 24);
		if (array2 == null || array_0 == null)
		{
			return;
		}
		byte[] array3 = new byte[36];
		Buffer.BlockCopy(array2, 0, array3, 0, 12);
		Buffer.BlockCopy(array2, 0, array3, 12, 12);
		lock (@object)
		{
			bool_1 = true;
			@long = Environment.TickCount64;
			smethod_1606(true);
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			Thread thread = new Thread((ThreadStart)delegate
			{
				smethod_1607(nint, nint_0, nint_1, array3, array_0, cancellationToken);
			});
			thread.IsBackground = true;
			thread.Name = StringDecryptor.Decode_1011();
			thread.Priority = ThreadPriority.AboveNormal;
			thread.Start();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1009(), true);
		Class946.smethod_4531(true);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 4);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1012());
		defaultInterpolatedStringHandler.AppendFormatted(@struct.Value.@double, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(@struct.Value.double_0, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
		defaultInterpolatedStringHandler.AppendFormatted(@struct.Value.double_1, StringDecryptor.Decode_1013());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1014());
		defaultInterpolatedStringHandler.AppendFormatted(ClientCore.smethod_906() ? StringDecryptor.Decode_1016() : StringDecryptor.Decode_1015());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
		smethod_1597(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal static void smethod_1604()
	{
		smethod_1605(StringDecryptor.Decode_1017());
	}

	internal static void smethod_1605(string P_0)
	{
		lock (@object)
		{
			if (!bool_1)
			{
				return;
			}
			bool_1 = false;
			cancellationTokenSource?.Cancel();
			int value = smethod_1606(false);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1018());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.TickCount64 - @long);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1019());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1020());
			smethod_1597(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1009(), false);
		Class946.smethod_4531(false);
	}

	internal static int smethod_1606(bool P_0)
	{
		if (P_0)
		{
			if (!ClientCore.smethod_906())
			{
				return 0;
			}
			bool_3 = !Class89.smethod_107().method_273();
			if (bool_3)
			{
				ClientCore.smethod_910(true);
			}
			else
			{
				Class89.smethod_107().method_288(true);
			}
			bool_2 = true;
			return 0;
		}
		if (!bool_2)
		{
			return 0;
		}
		bool_2 = false;
		int result = ((!Class89.smethod_107().method_276().method_241()) ? ClientCore.smethod_911() : 0);
		if (bool_3)
		{
			ClientCore.smethod_910(false);
			return result;
		}
		Class89.smethod_107().method_288(false);
		return result;
	}

	internal static void smethod_1607(nint P_0, nint P_1, nint P_2, byte[] P_3, byte[] P_4, CancellationToken P_5)
	{
		try
		{
			ProcessManager.smethod_4392(1u);
		}
		catch
		{
		}
		try
		{
			int num = 0;
			while (!P_5.IsCancellationRequested)
			{
				if (num % 50 == 0 && ClientCore.smethod_604() != P_0)
				{
					smethod_1605(StringDecryptor.Decode_1021());
					break;
				}
				if (!ClientCore.smethod_164(P_1, P_3) || !ClientCore.smethod_164(P_2, P_4))
				{
					smethod_1605(StringDecryptor.Decode_1022());
					break;
				}
				Thread.Sleep(1);
				num++;
			}
		}
		catch (Exception ex)
		{
			smethod_1597(StringDecryptor.Decode_1023() + ex.Message);
			smethod_1605(StringDecryptor.Decode_1024());
		}
		finally
		{
			try
			{
				ProcessManager.smethod_4393(1u);
			}
			catch
			{
			}
		}
	}
}
