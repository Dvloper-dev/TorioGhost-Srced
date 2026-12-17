using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace ns3;

internal sealed class Class897 : IDisposable
{
	[CompilerGenerated]
	private sealed class Class898
	{
		public Class897 class897;

		public int @int;

		internal Task? method_2236()
		{
			return class897.method_2235(@int, class897.cancellationTokenSource.Token);
		}
	}

	[CompilerGenerated]
	private sealed class Class899
	{
		public int @int;

		public nint nint;

		internal bool method_2237(nint P_0, nint P_1)
		{
			Class937.smethod_4300(P_0, out var num);
			if (num == @int && Class937.smethod_4304(P_0))
			{
				nint = P_0;
				return false;
			}
			return true;
		}
	}

	private const int @int = 100;

	private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

	private readonly object @object = new object();

	private readonly Task task;

	private Process? process;

	private nint nint = IntPtr.Zero;

	private bool @bool;

	private Class937.Struct393 struct393;

	[CompilerGenerated]
	private EventHandler? eventHandler;

	[CompilerGenerated]
	private EventHandler? eventHandler_0;

	[CompilerGenerated]
	private EventHandler<bool>? eventHandler_1;

	[SpecialName]
	[CompilerGenerated]
	public void method_2223(EventHandler? P_0)
	{
		EventHandler eventHandler = this.eventHandler;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref this.eventHandler, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2224(EventHandler? P_0)
	{
		EventHandler eventHandler = this.eventHandler;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref this.eventHandler, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2225(EventHandler? P_0)
	{
		EventHandler eventHandler = eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2226(EventHandler? P_0)
	{
		EventHandler eventHandler = eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2227(EventHandler<bool>? P_0)
	{
		EventHandler<bool> eventHandler = eventHandler_1;
		EventHandler<bool> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<bool> value = (EventHandler<bool>)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2228(EventHandler<bool>? P_0)
	{
		EventHandler<bool> eventHandler = eventHandler_1;
		EventHandler<bool> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<bool> value = (EventHandler<bool>)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public Class897(int P_0 = 100)
	{
		Class897 class897 = this;
		task = Task.Run(() => class897.method_2235(P_0, class897.cancellationTokenSource.Token), cancellationTokenSource.Token);
	}

	public Process? method_2229()
	{
		lock (@object)
		{
			if (this.process != null)
			{
				try
				{
					if (!this.process.HasExited)
					{
						return this.process;
					}
				}
				catch
				{
				}
				try
				{
					this.process.Dispose();
				}
				catch
				{
				}
				this.process = null;
				nint = IntPtr.Zero;
				@bool = false;
			}
		}
		Process process = smethod_4191();
		if (process != null)
		{
			lock (@object)
			{
				this.process = process;
				nint = smethod_4192(process);
			}
		}
		return process;
	}

	[SpecialName]
	public bool method_2230()
	{
		return method_2229() != null;
	}

	public void method_2231()
	{
		lock (@object)
		{
			if (process != null)
			{
				try
				{
					process.Dispose();
				}
				catch
				{
				}
			}
			process = null;
			nint = IntPtr.Zero;
			@bool = false;
			struct393 = default(Class937.Struct393);
		}
	}

	[SpecialName]
	public bool method_2232()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	[SpecialName]
	public nint method_2233()
	{
		lock (@object)
		{
			return nint;
		}
	}

	[SpecialName]
	public Class937.Struct393 method_2234()
	{
		lock (@object)
		{
			return struct393;
		}
	}

	public void Dispose()
	{
		cancellationTokenSource.Cancel();
		try
		{
			task.Wait(500);
		}
		catch (AggregateException)
		{
		}
		cancellationTokenSource.Dispose();
	}

	private async Task method_2235(int P_0, CancellationToken P_1)
	{
		bool flag = false;
		bool flag2 = false;
		while (!P_1.IsCancellationRequested)
		{
			try
			{
				bool flag3 = method_2229() != null;
				bool flag4 = false;
				if (flag3)
				{
					lock (@object)
					{
						nint = smethod_4192(process);
						struct393 = smethod_4193(nint);
						flag4 = (@bool = nint != IntPtr.Zero && struct393.method_2316() > 0 && struct393.method_2317() > 0 && Class937.smethod_4298() == nint);
					}
				}
				if (flag3 && !flag)
				{
					eventHandler?.Invoke(this, EventArgs.Empty);
				}
				if (!flag3 && flag)
				{
					eventHandler_0?.Invoke(this, EventArgs.Empty);
				}
				if (flag4 != flag2)
				{
					eventHandler_1?.Invoke(this, flag4);
				}
				flag = flag3;
				flag2 = flag4;
			}
			catch
			{
			}
			await Task.Delay(P_0, P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static Process? smethod_4191()
	{
		return Class937.smethod_4407();
	}

	private static nint smethod_4192(Process P_0)
	{
		try
		{
			int @int = P_0.Id;
			nint nint = IntPtr.Zero;
			Class937.smethod_4316(delegate(nint num, nint num3)
			{
				Class937.smethod_4300(num, out var num2);
				if (num2 == @int && Class937.smethod_4304(num))
				{
					nint = num;
					return false;
				}
				return true;
			}, IntPtr.Zero);
			return nint;
		}
		catch
		{
			return IntPtr.Zero;
		}
	}

	private static Class937.Struct393 smethod_4193(nint P_0)
	{
		Class937.Struct393 result = default(Class937.Struct393);
		if (P_0 == IntPtr.Zero)
		{
			return result;
		}
		if (!Class937.smethod_4306(P_0, out var @struct) || @struct.method_2316() <= 0 || @struct.method_2317() <= 0)
		{
			return result;
		}
		Class937.Struct392 struct2 = new Class937.Struct392
		{
			@int = 0,
			int_0 = 0
		};
		if (!Class937.smethod_4307(P_0, ref struct2))
		{
			return result;
		}
		result.@int = struct2.@int;
		result.int_0 = struct2.int_0;
		result.int_1 = struct2.@int + @struct.method_2316();
		result.int_2 = struct2.int_0 + @struct.method_2317();
		return result;
	}
}
