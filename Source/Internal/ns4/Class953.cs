using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ns0;
using ns3;

namespace ns4;

public class Class953 : IDisposable
{
	[CompilerGenerated]
	internal sealed class Class954
	{
		public Class953 class953;

		public CancellationTokenSource cancellationTokenSource;

		internal Task? method_2357()
		{
			return class953.method_2356(cancellationTokenSource.Token);
		}
	}

	internal static Class953? class953;

	internal static readonly object @object = new object();

	internal const int @int = 50;

	internal const int int_0 = 300;

	internal Class177? class177;

	internal ResourceRegistry? class175;

	internal string? @string;

	internal object object_0 = new object();

	internal CancellationTokenSource? cancellationTokenSource;

	internal bool @bool;

	[CompilerGenerated]
	internal Action<nint>? action_1;

	[CompilerGenerated]
	internal nint nint = IntPtr.Zero;

	internal int int_1 = -1;

	internal object object_1 = new object();

	public static Class953 sproperty_16
	{
		get
		{
			lock (@object)
			{
				return class953 ?? (class953 = new Class953());
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2348(Action<nint>? P_0)
	{
		Action<nint> action = action_1;
		Action<nint> action2;
		do
		{
			action2 = action;
			Action<nint> value = (Action<nint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2349(Action<nint>? P_0)
	{
		Action<nint> action = action_1;
		Action<nint> action2;
		do
		{
			action2 = action;
			Action<nint> value = (Action<nint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public nint method_2350()
	{
		return nint;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_2351(nint P_0)
	{
		nint = P_0;
	}

	internal Class953()
	{
		ClientCore.smethod_1073(method_2352);
	}

	internal void method_2352(int P_0)
	{
		lock (object_1)
		{
			if (int_1 != P_0)
			{
				int_1 = P_0;
				if (P_0 != 1)
				{
					method_2354();
					method_2351(IntPtr.Zero);
					ClientCore.smethod_213(IntPtr.Zero);
					ClientCore.smethod_472(IntPtr.Zero);
					action_1?.Invoke(IntPtr.Zero);
				}
				else
				{
					method_2355();
				}
			}
		}
	}

	public void method_2353(Class177 P_0, ResourceRegistry P_1, string P_2)
	{
		class177 = P_0;
		class175 = P_1;
		@string = P_2;
		method_2351(P_1.method_861(ClassRegistry.class195_20.method_931()));
		ClientCore.smethod_213(method_2350());
		ClientCore.smethod_472(method_2350());
		action_1?.Invoke(method_2350());
		if (method_2350() != IntPtr.Zero)
		{
			DisposableResource.sproperty_14.method_2287(1);
		}
	}

	internal void method_2354()
	{
		lock (object_0)
		{
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				cancellationTokenSource.Dispose();
				cancellationTokenSource = null;
			}
		}
	}

	internal void method_2355()
	{
		method_2354();
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		lock (object_0)
		{
			this.cancellationTokenSource = cancellationTokenSource;
		}
		Task.Run(() => method_2356(cancellationTokenSource.Token));
	}

	public async Task method_2356(CancellationToken P_0)
	{
		if (class177 == null || class175 == null || @string == null)
		{
			return;
		}
		try
		{
			nint num = IntPtr.Zero;
			for (int i = 1; i <= 50; i++)
			{
				if (P_0.IsCancellationRequested)
				{
					break;
				}
				num = await class177.method_889(@string, P_0);
				if (num != IntPtr.Zero)
				{
					break;
				}
				if (i < 50)
				{
					await Task.Delay(300, P_0);
				}
			}
			if (!P_0.IsCancellationRequested)
			{
				if (num != IntPtr.Zero)
				{
					method_2351(num);
					class175.method_859(ClassRegistry.class195_20.method_931(), num);
					ClientCore.smethod_213(num);
					ClientCore.smethod_472(num);
				}
				action_1?.Invoke(num);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (!@bool)
		{
			method_2354();
			ClientCore.smethod_1074(method_2352);
			@bool = true;
			GC.SuppressFinalize(this);
		}
	}
}
