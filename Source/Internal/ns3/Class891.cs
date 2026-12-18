using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns3;

public sealed class Class891
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class892
	{
		public static readonly Class892 class892 = new Class892();

		internal Class891 method_2195()
		{
			return new Class891();
		}
	}

	[CompilerGenerated]
	internal sealed class Class893
	{
		public Class891 class891;

		public CancellationToken cancellationToken;

		internal Task? method_2196()
		{
			return class891.method_2193(cancellationToken);
		}
	}

	internal const int @int = 1;

	internal const int int_0 = 2;

	internal const int int_1 = 8;

	internal static readonly long @long = Stopwatch.Frequency * 55 / 1000;

	internal long long_0 = -4611686018427387904L;

	internal static readonly Lazy<Class891> lazy_1 = new Lazy<Class891>(() => new Class891());

	internal object @object = new object();

	internal int int_2;

	internal CancellationTokenSource? cancellationTokenSource;

	internal bool @bool;

	[CompilerGenerated]
	internal Action<bool>? action_1;

	[SpecialName]
	public static Class891 smethod_4185()
	{
		return lazy_1.Value;
	}

	[SpecialName]
	public bool method_2185()
	{
		if (int_2 > 0)
		{
			return method_2186();
		}
		return false;
	}

	internal static bool smethod_4186(int? P_0)
	{
		if (P_0.HasValue)
		{
			int valueOrDefault = P_0.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	internal bool method_2186()
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (smethod_4186(ClientCore.smethod_585()))
		{
			Interlocked.Exchange(ref long_0, timestamp);
			return true;
		}
		return timestamp - Interlocked.Read(in long_0) <= @long;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2187(Action<bool>? P_0)
	{
		Action<bool> action = action_1;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2188(Action<bool>? P_0)
	{
		Action<bool> action = action_1;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	internal Class891()
	{
	}

	public bool method_2189()
	{
		lock (@object)
		{
			if (int_2 > 0)
			{
				int_2++;
				return true;
			}
			if (!ClientCore.smethod_573())
			{
				return false;
			}
			int_2 = 1;
			cancellationTokenSource = new CancellationTokenSource();
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			Task.Run(() => method_2193(cancellationToken));
			return true;
		}
	}

	public void method_2190()
	{
		lock (@object)
		{
			if (int_2 <= 0 || --int_2 > 0)
			{
				return;
			}
			cancellationTokenSource?.Cancel();
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = null;
		}
		method_2194(false);
	}

	public void method_2191(Action<bool> P_0)
	{
		method_2187(P_0);
	}

	public void method_2192(Action<bool> P_0)
	{
		method_2188(P_0);
	}

	internal async Task method_2193(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			method_2194(method_2186());
			try
			{
				await Task.Delay(8, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	internal void method_2194(bool P_0)
	{
		if (P_0 == @bool)
		{
			return;
		}
		@bool = P_0;
		try
		{
			action_1?.Invoke(P_0);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3050(), 93, StringDecryptor.Decode_3051());
		}
	}
}
