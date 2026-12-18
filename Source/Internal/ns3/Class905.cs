using System;
using System.Runtime.CompilerServices;
using System.Threading;
using ns0;
using ns4;

namespace ns3;

public class DisposableResource : IDisposable
{
	internal static DisposableResource? class905;

	internal static readonly object @object = new object();

	internal object object_0 = new object();

	[CompilerGenerated]
	internal int @int;

	[CompilerGenerated]
	internal Action? action;

	[CompilerGenerated]
	internal Action? action_0;

	internal bool @bool;

	internal bool bool_0 = true;

	public static DisposableResource sproperty_14
	{
		get
		{
			lock (@object)
			{
				return class905 ?? (class905 = new DisposableResource());
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2281()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_2282(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2283(Action? P_0)
	{
		Action action = this.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref this.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2284(Action? P_0)
	{
		Action action = this.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref this.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2285(Action? P_0)
	{
		Action action = action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2286(Action? P_0)
	{
		Action action = action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	internal DisposableResource()
	{
		ClientCore.smethod_1073(method_2289);
	}

	public void method_2287(int P_0)
	{
		method_2289(P_0);
	}

	public void method_2288()
	{
		method_2287(0);
		Class1007.smethod_4674(string.Empty);
		lock (object_0)
		{
			bool_0 = true;
		}
	}

	internal void method_2289(int P_0)
	{
		lock (object_0)
		{
			if (method_2281() == P_0)
			{
				if (P_0 != 1)
				{
					method_2290(P_0);
				}
				return;
			}
			method_2282(P_0);
			if (P_0 == 1)
			{
				action?.Invoke();
				bool_0 = false;
				Class238.smethod_1360();
				if (!ThreadWorker.sproperty_11.method_2213())
				{
					ThreadWorker.sproperty_11.method_2217(false);
				}
			}
			else
			{
				action_0?.Invoke();
				method_2290(P_0);
			}
		}
	}

	internal void method_2290(int P_0)
	{
		if (bool_0 && P_0 != 1)
		{
			bool_0 = false;
			if (!ThreadWorker.sproperty_11.method_2213())
			{
				ThreadWorker.sproperty_11.method_2217(true);
			}
		}
	}

	public void Dispose()
	{
		if (!@bool)
		{
			ClientCore.smethod_1074(method_2289);
			@bool = true;
			GC.SuppressFinalize(this);
		}
	}
}
