using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;
using ns7;

namespace ns0;

internal static class Class255
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class256
	{
		public static readonly Class256 class256 = new Class256();

		public static Func<Task?> func_1;

		internal Task? method_995()
		{
			return smethod_1397(cancellationTokenSource.Token);
		}
	}

	[CompilerGenerated]
	internal sealed class Class257
	{
		public bool @bool;

		public bool bool_0;

		internal bool method_996()
		{
			return smethod_1396(@bool, bool_0);
		}
	}

	internal static readonly string[] array = new string[27]
	{
		StringDecryptor.Decode_841(),
		StringDecryptor.Decode_521(),
		StringDecryptor.Decode_522(),
		StringDecryptor.Decode_523(),
		StringDecryptor.Decode_524(),
		StringDecryptor.Decode_525(),
		StringDecryptor.Decode_842(),
		StringDecryptor.Decode_527(),
		StringDecryptor.Decode_526(),
		StringDecryptor.Decode_520(),
		StringDecryptor.Decode_519(),
		StringDecryptor.Decode_530(),
		StringDecryptor.Decode_531(),
		StringDecryptor.Decode_532(),
		StringDecryptor.Decode_606(),
		StringDecryptor.Decode_843(),
		StringDecryptor.Decode_538(),
		StringDecryptor.Decode_535(),
		StringDecryptor.Decode_844(),
		StringDecryptor.Decode_752(),
		StringDecryptor.Decode_533(),
		StringDecryptor.Decode_534(),
		StringDecryptor.Decode_845(),
		StringDecryptor.Decode_846(),
		StringDecryptor.Decode_847(),
		StringDecryptor.Decode_848(),
		StringDecryptor.Decode_849()
	};

	internal static bool @bool;

	internal static bool bool_0;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static readonly object @object = new object();

	[SpecialName]
	public static bool smethod_1394()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_1395()
	{
		return bool_0;
	}

	public static bool smethod_1396(bool P_0, bool P_1 = false)
	{
		lock (@object)
		{
			bool_0 = P_1;
			@bool = P_0;
		}
		cancellationTokenSource?.Cancel();
		task = null;
		cancellationTokenSource = null;
		if (!P_0)
		{
			ClientCore.smethod_480(false);
			return true;
		}
		cancellationTokenSource = new CancellationTokenSource();
		task = Task.Run(() => smethod_1397(cancellationTokenSource.Token));
		return true;
	}

	internal static async Task smethod_1397(CancellationToken P_0)
	{
		bool flag = false;
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				bool flag2;
				lock (@object)
				{
					flag2 = bool_0;
				}
				bool flag3 = smethod_1398(ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_839(), flag2);
				if (flag3 && !flag)
				{
					ClientCore.smethod_480(true);
					flag = true;
				}
				else if (!flag3 && flag)
				{
					ClientCore.smethod_480(false);
					flag = false;
				}
				await Task.Delay(50, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch
			{
				await Task.Delay(100, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		if (flag)
		{
			ClientCore.smethod_480(false);
		}
	}

	internal static bool smethod_1398(string P_0, bool P_1)
	{
		if (smethod_1399(P_0))
		{
			return false;
		}
		if (P_1)
		{
			return smethod_1400(P_0);
		}
		return true;
	}

	internal static bool smethod_1399(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0) || P_0 == StringDecryptor.Decode_839())
		{
			return false;
		}
		if (!P_0.Contains(StringDecryptor.Decode_723()))
		{
			return P_0.Contains(StringDecryptor.Decode_724());
		}
		return true;
	}

	internal static bool smethod_1400(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0) || P_0 == StringDecryptor.Decode_839())
		{
			return false;
		}
		if (smethod_1399(P_0))
		{
			return false;
		}
		string[] array = Class255.array;
		foreach (string value in array)
		{
			if (P_0.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_1401()
	{
		bool @bool = NotificationState.smethod_4609(StringDecryptor.Decode_840());
		bool bool_0 = Class258.smethod_1402().property_58;
		Task.Run(() => smethod_1396(@bool, bool_0));
	}
}
