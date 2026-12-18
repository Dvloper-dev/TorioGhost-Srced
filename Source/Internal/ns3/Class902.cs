using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ns0;
using ns4;

namespace ns3;

public sealed class Class902
{
	[CompilerGenerated]
	internal static class Class903
	{
		public static Action<nint> action_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class904
	{
		public static readonly Class904 class904 = new Class904();

		internal Class902 method_2272()
		{
			return new Class902();
		}
	}

	internal static readonly Lazy<Class902> lazy_1 = new Lazy<Class902>(() => new Class902());

	internal object @object = new object();

	internal ResourceRegistry? class175;

	internal CancellationTokenSource? cancellationTokenSource;

	internal Task? task;

	internal int @int;

	internal double @double;

	[CompilerGenerated]
	internal Action<Struct389>? action_1;

	[CompilerGenerated]
	internal Action<nint>? action_1_0;

	public static Class902 sproperty_13 => lazy_1.Value;

	[SpecialName]
	[CompilerGenerated]
	public void method_2260(Action<Struct389>? P_0)
	{
		Action<Struct389> action = action_1;
		Action<Struct389> action2;
		do
		{
			action2 = action;
			Action<Struct389> value = (Action<Struct389>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2261(Action<Struct389>? P_0)
	{
		Action<Struct389> action = action_1;
		Action<Struct389> action2;
		do
		{
			action2 = action;
			Action<Struct389> value = (Action<Struct389>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2262(Action<nint>? P_0)
	{
		Action<nint> action = action_1_0;
		Action<nint> action2;
		do
		{
			action2 = action;
			Action<nint> value = (Action<nint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2263(Action<nint>? P_0)
	{
		Action<nint> action = action_1_0;
		Action<nint> action2;
		do
		{
			action2 = action;
			Action<nint> value = (Action<nint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public double method_2264()
	{
		lock (@object)
		{
			return @double;
		}
	}

	internal Class902()
	{
	}

	public void method_2265(ResourceRegistry? P_0)
	{
		if (P_0 != null)
		{
			lock (@object)
			{
				class175 = P_0;
			}
			if (@int > 0)
			{
				ClientCore.smethod_472(Class953.sproperty_16.method_2350());
			}
		}
	}

	public bool method_2266(ResourceRegistry? P_0 = null)
	{
		if (P_0 != null)
		{
			method_2265(P_0);
		}
		lock (@object)
		{
			if (@int > 0)
			{
				@int++;
				return true;
			}
			if (class175 == null)
			{
				return false;
			}
			if (!ClientCore.smethod_471(class175, Class953.sproperty_16.method_2350()))
			{
				return false;
			}
			Class953.sproperty_16.method_2348(smethod_4196);
			ClientCore.smethod_475();
			cancellationTokenSource = new CancellationTokenSource();
			task = Task.Run(() => method_2270(cancellationTokenSource.Token));
			@int = 1;
			return true;
		}
	}

	public void method_2267()
	{
		CancellationTokenSource cancellationTokenSource = null;
		Task task = null;
		lock (@object)
		{
			if (@int <= 0)
			{
				return;
			}
			@int--;
			if (@int > 0)
			{
				return;
			}
			Class953.sproperty_16.method_2349(smethod_4196);
			cancellationTokenSource = this.cancellationTokenSource;
			task = this.task;
			this.cancellationTokenSource = null;
			this.task = null;
			@double = 0.0;
		}
		cancellationTokenSource?.Cancel();
		try
		{
			task?.Wait(1000);
		}
		catch
		{
		}
		cancellationTokenSource?.Dispose();
		ClientCore.smethod_476();
	}

	public void method_2268()
	{
		CancellationTokenSource cancellationTokenSource;
		Task task;
		lock (@object)
		{
			@int = 0;
			Class953.sproperty_16.method_2349(smethod_4196);
			cancellationTokenSource = this.cancellationTokenSource;
			task = this.task;
			this.cancellationTokenSource = null;
			this.task = null;
			@double = 0.0;
		}
		cancellationTokenSource?.Cancel();
		try
		{
			task?.Wait(1000);
		}
		catch
		{
		}
		cancellationTokenSource?.Dispose();
		ClientCore.smethod_476();
	}

	public bool method_2269(double P_0)
	{
		double num;
		lock (@object)
		{
			num = @double;
		}
		if (num > 0.0)
		{
			return smethod_4197() - num <= Math.Max(0.0, P_0);
		}
		return false;
	}

	internal async Task method_2270(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				List<nint> list = ClientCore.smethod_473();
				Action<nint> action = action_1_0;
				if (action != null)
				{
					foreach (nint item in list)
					{
						action(item);
					}
				}
				int num = ClientCore.smethod_474();
				if (num > 0)
				{
					ClientCore.smethod_475();
					nint num2 = Class953.sproperty_16.method_2350();
					if (num2 != IntPtr.Zero)
					{
						double num3 = smethod_4197();
						lock (@object)
						{
							@double = num3;
						}
						action_1?.Invoke(new Struct389(num, num3, num2));
					}
				}
			}
			catch
			{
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

	internal static void smethod_4196(nint P_0)
	{
		ClientCore.smethod_472(P_0);
		if (P_0 == IntPtr.Zero)
		{
			ClientCore.smethod_475();
		}
	}

	internal static double smethod_4197()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	[CompilerGenerated]
	internal Task? method_2271()
	{
		return method_2270(cancellationTokenSource.Token);
	}
}
