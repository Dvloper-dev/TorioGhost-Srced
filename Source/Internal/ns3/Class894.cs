using System;
using System.Runtime.CompilerServices;
using System.Threading;
using ns0;

namespace ns3;

public sealed class Class894
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class895
	{
		public static readonly Class895 class895 = new Class895();

		internal Class894 method_2206()
		{
			return new Class894();
		}
	}

	internal static readonly Lazy<Class894> lazy_1 = new Lazy<Class894>(() => new Class894());

	internal object @object = new object();

	internal int @int;

	[CompilerGenerated]
	internal Action<bool>? action_1;

	[SpecialName]
	public static Class894 smethod_4187()
	{
		return lazy_1.Value;
	}

	[SpecialName]
	public bool method_2197()
	{
		return @int > 0;
	}

	[SpecialName]
	public bool method_2198()
	{
		return ClientCore.smethod_285();
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2199(Action<bool>? P_0)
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
	public void method_2200(Action<bool>? P_0)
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

	internal Class894()
	{
		ClientCore.smethod_286(method_2205);
	}

	public bool method_2201()
	{
		lock (@object)
		{
			if (@int > 0)
			{
				@int++;
				return true;
			}
			if (!ClientCore.smethod_289())
			{
				return false;
			}
			@int = 1;
			return true;
		}
	}

	public void method_2202()
	{
		lock (@object)
		{
			if (@int > 0)
			{
				@int--;
				if (@int <= 0)
				{
					ClientCore.smethod_290();
				}
			}
		}
	}

	public void method_2203(Action<bool> P_0)
	{
		method_2199(P_0);
	}

	public void method_2204(Action<bool> P_0)
	{
		method_2200(P_0);
	}

	internal void method_2205(bool P_0)
	{
		action_1?.Invoke(P_0);
	}
}
