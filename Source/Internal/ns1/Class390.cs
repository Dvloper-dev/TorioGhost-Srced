using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class390
{
	[CompilerGenerated]
	internal static class Class391
	{
		public static Class868.Delegate2 delegate2;
	}

	[CompilerGenerated]
	internal sealed class Class392
	{
		public CancellationToken cancellationToken;

		internal Task? method_1180()
		{
			return smethod_1897(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class393
	{
		public int @int;

		internal async Task? method_1181()
		{
			try
			{
				await Task.Delay(Math.Max(5, @int)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1156(), 196, StringDecryptor.Decode_1160());
			}
			finally
			{
				smethod_1895();
			}
		}
	}

	internal static readonly object @object = new object();

	internal static readonly object object_0 = new object();

	internal static bool @bool = false;

	internal static double @double = 55.0;

	internal static double double_0 = 85.0;

	internal static double double_1 = 100.0;

	internal static bool bool_0 = true;

	internal static string @string = StringDecryptor.Decode_1146();

	internal static short @short = 87;

	internal static volatile bool bool_1 = false;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static volatile bool bool_2;

	internal static IDisposable? iDisposable;

	[SpecialName]
	public static bool smethod_1890()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	public static bool smethod_1891(bool P_0)
	{
		Class394 @class = Class394.smethod_1899();
		lock (@object)
		{
			@double = @class.property_120.method_2637();
			double_0 = @class.property_120.method_2639();
			double_1 = @class.property_121;
			bool_0 = @class.property_122;
			string text = Struct359.smethod_3927(StringDecryptor.Decode_79());
			@string = (string.IsNullOrWhiteSpace(text) ? StringDecryptor.Decode_1146() : text.Trim().ToLowerInvariant());
			@short = UtilityHelper.smethod_4012(@string);
			if (@short == 0)
			{
				@short = 87;
			}
		}
		if (P_0)
		{
			smethod_1892();
		}
		else
		{
			smethod_1893();
		}
		return true;
	}

	public static void smethod_1892()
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
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1156(), 95, StringDecryptor.Decode_1157());
			}
			if (bool_0)
			{
				try
				{
					Class891.smethod_4185().method_2189();
				}
				catch (Exception ex2)
				{
					MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_1156(), 103, StringDecryptor.Decode_1157());
				}
			}
			bool_2 = Class879.smethod_4117(@string);
			if (iDisposable == null)
			{
				iDisposable = Class868.smethod_4066(StringDecryptor.Decode_1158(), 1000, smethod_1894);
			}
			cancellationTokenSource = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			task = Task.Run(() => smethod_1897(cancellationToken));
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1158(), true);
		}
	}

	public static void smethod_1893()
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
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1156(), 130, StringDecryptor.Decode_569());
				}
				smethod_1895();
				iDisposable?.Dispose();
				iDisposable = null;
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1158(), false);
			}
		}
	}

	internal static bool smethod_1894(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			ProcessManager.Struct394 @struct = Marshal.PtrToStructure<ProcessManager.Struct394>(P_2);
			if (@struct.nint != 2882343476u && @struct.@uint == (uint)@short)
			{
				switch ((uint)P_1)
				{
				case 256u:
				case 260u:
					bool_2 = true;
					break;
				case 257u:
				case 261u:
					bool_2 = false;
					break;
				}
			}
		}
		return false;
	}

	internal static void smethod_1895()
	{
		lock (object_0)
		{
			if (!bool_1)
			{
				return;
			}
			try
			{
				if (bool_2)
				{
					MemoryPool.smethod_4017(@short, true);
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1156(), 169, StringDecryptor.Decode_1159());
			}
			bool_1 = false;
		}
	}

	internal static void smethod_1896(int P_0)
	{
		lock (object_0)
		{
			if (bool_1)
			{
				return;
			}
			try
			{
				MemoryPool.smethod_4017(@short, false);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1156(), 185, StringDecryptor.Decode_1160());
			}
			bool_1 = true;
		}
		Task.Run(async delegate
		{
			try
			{
				await Task.Delay(Math.Max(5, P_0)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_1156(), 196, StringDecryptor.Decode_1160());
			}
			finally
			{
				smethod_1895();
			}
		});
	}

	internal static async Task smethod_1897(CancellationToken P_0)
	{
		bool flag = false;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				bool flag2 = Class874.smethod_4077() || Class879.smethod_4116(1);
				bool num = flag2 && !flag;
				flag = flag2;
				if (num && !bool_1)
				{
					bool num2 = WindowManager.sproperty_12.method_2244();
					bool flag3 = ThreadWorker.sproperty_11.method_2210();
					bool overlayShown = GuiOverlayManager.Instance.OverlayShown;
					if (num2 && !flag3 && !overlayShown && bool_2)
					{
						bool flag4 = true;
						if (bool_0)
						{
							flag4 = Class891.smethod_4185().method_2185();
						}
						if (flag4 && (double_1 >= 100.0 || Random.Shared.NextDouble() * 100.0 <= double_1))
						{
							double num3 = @double;
							double num4 = double_0;
							smethod_1896((int)Math.Round(num3 + Random.Shared.NextDouble() * (num4 - num3)));
						}
					}
				}
				if ((!WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210()) && bool_1)
				{
					smethod_1895();
				}
			}
			catch
			{
				if (bool_1)
				{
					smethod_1895();
				}
			}
			try
			{
				await Task.Delay(2, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
		smethod_1895();
	}

	internal static void smethod_1898()
	{
		smethod_1891(NotificationState.smethod_4609(StringDecryptor.Decode_1161()));
	}
}
