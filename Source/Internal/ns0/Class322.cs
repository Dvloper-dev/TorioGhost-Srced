using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;
using ns8;

namespace ns0;

internal static class Class322
{
	[CompilerGenerated]
	internal static class Class323
	{
		public static Class868.Delegate2 delegate2;
	}

	[CompilerGenerated]
	internal sealed class Class324
	{
		public CancellationToken cancellationToken;

		internal Task? method_1087()
		{
			return smethod_1643(cancellationToken);
		}
	}

	internal static volatile short @short = 65;

	internal static volatile short short_0 = 68;

	internal const int @int = 350;

	internal static readonly object @object = new object();

	internal static readonly object object_0 = new object();

	internal static bool @bool = false;

	internal static double @double = 250.0;

	internal static double double_0 = 550.0;

	internal static bool bool_0 = true;

	internal static bool bool_1 = true;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static volatile bool bool_2;

	internal static volatile bool bool_3;

	internal static short short_1;

	internal static bool bool_4;

	internal static IDisposable? iDisposable;

	[SpecialName]
	public static bool smethod_1632()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	public static bool smethod_1633(bool P_0)
	{
		Class325 @class = Class325.smethod_1645();
		lock (@object)
		{
			@double = @class.property_91.method_2637();
			double_0 = @class.property_91.method_2639();
			bool_0 = @class.property_92;
			bool_1 = @class.property_93;
			if (@bool && bool_0)
			{
				try
				{
					Class891.smethod_4185().method_2189();
				}
				catch
				{
				}
			}
		}
		if (P_0)
		{
			smethod_1634();
		}
		else
		{
			smethod_1635();
		}
		return true;
	}

	public static void smethod_1634()
	{
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
			try
			{
				Class874.smethod_4086();
			}
			catch
			{
			}
			if (bool_0)
			{
				try
				{
					Class891.smethod_4185().method_2189();
				}
				catch
				{
				}
			}
			@short = Class845.smethod_3960(StringDecryptor.Decode_259(), 65);
			short_0 = Class845.smethod_3960(StringDecryptor.Decode_260(), 68);
			bool_2 = Class879.smethod_4116(@short);
			bool_3 = Class879.smethod_4116(short_0);
			if (iDisposable == null)
			{
				iDisposable = Class868.smethod_4066(StringDecryptor.Decode_1031(), 1000, smethod_1636);
			}
			cancellationTokenSource = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			Task.Run(() => smethod_1643(cancellationToken));
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1031(), true);
		}
	}

	public static void smethod_1635()
	{
		lock (@object)
		{
			if (@bool)
			{
				@bool = false;
				try
				{
					cancellationTokenSource?.Cancel();
					cancellationTokenSource?.Dispose();
					cancellationTokenSource = null;
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1032(), 132, StringDecryptor.Decode_569());
				}
				smethod_1640();
				iDisposable?.Dispose();
				iDisposable = null;
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1031(), false);
			}
		}
	}

	internal static bool smethod_1636(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			ProcessManager.Struct394 @struct = Marshal.PtrToStructure<ProcessManager.Struct394>(P_2);
			if (@struct.nint != 2882343476u && (smethod_1637(@struct.@uint, @short) || smethod_1637(@struct.@uint, short_0)))
			{
				uint num = (uint)P_1;
				bool flag = num == 256 || num == 260;
				bool flag2 = num == 257 || num == 261;
				if (flag || flag2)
				{
					if (smethod_1637(@struct.@uint, @short))
					{
						bool_2 = default!;
					}
					else
					{
						bool_3 = default!;
					}
				}
			}
		}
		return false;
	}

	internal static bool smethod_1637(uint P_0, short P_1)
	{
		bool flag = P_0 == (uint)P_1;
		if (!flag)
		{
			bool flag2;
			switch (P_1)
			{
			case 16:
			{
				bool flag3 = P_0 - 160 <= 1;
				flag2 = flag3;
				break;
			}
			case 17:
			{
				bool flag3 = P_0 - 162 <= 1;
				flag2 = flag3;
				break;
			}
			case 18:
			{
				bool flag3 = P_0 - 164 <= 1;
				flag2 = flag3;
				break;
			}
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	internal static void smethod_1638()
	{
		short num = Class845.smethod_3960(StringDecryptor.Decode_259(), 65);
		short num2 = Class845.smethod_3960(StringDecryptor.Decode_260(), 68);
		if (num != @short || num2 != short_0)
		{
			smethod_1640();
			@short = default!;
			short_0 = num2;
			bool_2 = Class879.smethod_4116(num);
			bool_3 = Class879.smethod_4116(num2);
		}
	}

	internal static void smethod_1639(bool P_0)
	{
		short num = (P_0 ? @short : short_0);
		lock (object_0)
		{
			if (short_1 != num)
			{
				smethod_1641();
				try
				{
					MemoryPool.smethod_4017(num, true);
				}
				catch
				{
				}
				short_1 = default!;
				bool_4 = P_0;
			}
		}
	}

	internal static void smethod_1640()
	{
		lock (object_0)
		{
			smethod_1641();
		}
	}

	internal static void smethod_1641()
	{
		if (short_1 == 0)
		{
			return;
		}
		if (!(bool_4 ? bool_2 : bool_3))
		{
			try
			{
				MemoryPool.smethod_4017(short_1, false);
			}
			catch
			{
			}
		}
		short_1 = 0;
	}

	internal static int smethod_1642()
	{
		double num = @double;
		double num2 = double_0;
		return (int)Math.Round(num + Random.Shared.NextDouble() * (num2 - num));
	}

	internal static async Task smethod_1643(CancellationToken P_0)
	{
		bool flag = Random.Shared.Next(2) == 0;
		long num = 0L;
		long num2 = -4611686018427387904L;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				long tickCount = Environment.TickCount64;
				smethod_1638();
				bool num3 = WindowManager.sproperty_12.method_2244() && !ThreadWorker.sproperty_11.method_2210() && !GuiOverlayManager.Instance.OverlayShown;
				bool flag2 = Class874.smethod_4077() || Class879.smethod_4116(1);
				bool flag3 = !bool_0 || Class891.smethod_4185().method_2185();
				bool flag4 = !bool_1 || flag2;
				if (num3 && flag3 && flag4)
				{
					num2 = tickCount;
				}
				if (!num3 || tickCount - num2 > 350 || bool_2 || bool_3)
				{
					smethod_1640();
					num = 0L;
				}
				else
				{
					if (num == 0L || tickCount >= num)
					{
						if (num != 0L)
						{
							flag = !flag;
						}
						num = tickCount + smethod_1642();
					}
					smethod_1639(flag);
				}
			}
			catch
			{
				smethod_1640();
			}
			try
			{
				await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
		smethod_1640();
	}

	internal static void smethod_1644()
	{
		smethod_1633(NotificationState.smethod_4609(StringDecryptor.Decode_1033()));
	}
}
