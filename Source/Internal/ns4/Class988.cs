using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;

namespace ns4;

internal class ConcurrentQueue
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class989
	{
		public static readonly Class989 class989 = new Class989();

		public static Func<Interface16, bool> func_2;

		internal bool method_2478(Interface16 P_0)
		{
			return P_0.method_2364();
		}

		internal ConcurrentQueue method_2479()
		{
			return new ConcurrentQueue();
		}
	}

	[CompilerGenerated]
	internal sealed class Class990
	{
		public bool @bool;

		public bool bool_0;

		internal bool method_2480(string P_0, bool P_1)
		{
			if (P_1 != @bool)
			{
				bool_0 = true;
			}
			return @bool;
		}
	}

	[CompilerGenerated]
	internal sealed class Class991
	{
		public string @string;

		internal string method_2481(string P_0, string P_1)
		{
			return @string;
		}
	}

	internal static readonly Lazy<ConcurrentQueue> lazy_1 = new Lazy<ConcurrentQueue>(() => new ConcurrentQueue());

	internal ConcurrentDictionary<Type, Interface16> concurrentDictionary_2 = new ConcurrentDictionary<Type, Interface16>();

	internal ConcurrentDictionary<string, Interface16> concurrentDictionary_2_0 = new ConcurrentDictionary<string, Interface16>(StringComparer.OrdinalIgnoreCase);

	internal ConcurrentDictionary<string, bool> concurrentDictionary_2_1 = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	internal ConcurrentDictionary<string, string> concurrentDictionary_2_2 = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	internal ConcurrentDictionary<string, Interface16> concurrentDictionary_2_3 = new ConcurrentDictionary<string, Interface16>(StringComparer.OrdinalIgnoreCase);

	internal ConcurrentDictionary<string, byte> concurrentDictionary_2_4 = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	internal Action<Interface16, bool>? action_2;

	[CompilerGenerated]
	internal Action<Interface16, string>? action_2_0;

	[CompilerGenerated]
	internal Action<string, bool>? action_2_1;

	[CompilerGenerated]
	internal Action<string, string>? action_2_2;

	[SpecialName]
	public static ConcurrentQueue smethod_4625()
	{
		return lazy_1.Value;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2456(Action<Interface16, bool>? value)
	{
		Action<Interface16, bool> action = action_2;
		Action<Interface16, bool> action2;
		do
		{
			action2 = action;
			Action<Interface16, bool> value2 = (Action<Interface16, bool>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2457(Action<Interface16, bool>? value)
	{
		Action<Interface16, bool> action = action_2;
		Action<Interface16, bool> action2;
		do
		{
			action2 = action;
			Action<Interface16, bool> value2 = (Action<Interface16, bool>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2458(Action<Interface16, string>? value)
	{
		Action<Interface16, string> action = action_2_0;
		Action<Interface16, string> action2;
		do
		{
			action2 = action;
			Action<Interface16, string> value2 = (Action<Interface16, string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2_0, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2459(Action<Interface16, string>? value)
	{
		Action<Interface16, string> action = action_2_0;
		Action<Interface16, string> action2;
		do
		{
			action2 = action;
			Action<Interface16, string> value2 = (Action<Interface16, string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2_0, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2460(Action<string, bool>? value)
	{
		Action<string, bool> action = action_2_1;
		Action<string, bool> action2;
		do
		{
			action2 = action;
			Action<string, bool> value2 = (Action<string, bool>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2461(Action<string, bool>? value)
	{
		Action<string, bool> action = action_2_1;
		Action<string, bool> action2;
		do
		{
			action2 = action;
			Action<string, bool> value2 = (Action<string, bool>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2462(Action<string, string>? value)
	{
		Action<string, string> action = action_2_2;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2_2, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2463(Action<string, string>? value)
	{
		Action<string, string> action = action_2_2;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2_2, value2, action2);
		}
		while ((object)action != action2);
	}

	public void method_2464(Interface16 P_0)
	{
		if (P_0 == null)
		{
			throw new ArgumentNullException(StringDecryptor.Decode_3263());
		}
		concurrentDictionary_2[P_0.GetType()] = P_0;
		concurrentDictionary_2_0[P_0.method_2361()] = P_0;
		if (!string.IsNullOrEmpty(P_0.property_442))
		{
			concurrentDictionary_2_3[P_0.property_442] = P_0;
		}
		P_0.method_2366(delegate(Interface16 @interface, bool flag)
		{
			action_2?.Invoke(@interface, flag);
			method_2471(@interface.method_2361(), flag);
		});
		P_0.method_2368(delegate(Interface16 @interface, string arg)
		{
			action_2_0?.Invoke(@interface, arg);
			action_2_2?.Invoke(@interface.method_2361(), arg);
		});
	}

	public T0? method_2465<T0>() where T0 : class, Interface16
	{
		if (concurrentDictionary_2.TryGetValue(typeof(T0), out Interface16 value))
		{
			return value as T0;
		}
		return null;
	}

	public Interface16? method_2466(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		if (concurrentDictionary_2_0.TryGetValue(P_0, out Interface16 value))
		{
			return value;
		}
		if (!concurrentDictionary_2_3.TryGetValue(P_0, out value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<Interface16> method_2467()
	{
		return concurrentDictionary_2_0.Values;
	}

	public IEnumerable<Interface16> method_2468()
	{
		return concurrentDictionary_2_0.Values.Where((Interface16 P_0) => P_0.method_2364());
	}

	public IEnumerable<string> method_2469()
	{
		return concurrentDictionary_2_1.Keys.ToList();
	}

	public IEnumerable<string> method_2470()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, bool> item in concurrentDictionary_2_1)
		{
			if (item.Value)
			{
				list.Add(item.Key);
			}
		}
		list.Sort();
		return list;
	}

	public void method_2471(string P_0, bool P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return;
		}
		bool num = !concurrentDictionary_2_1.ContainsKey(P_0);
		bool bool_0 = false;
		concurrentDictionary_2_1.AddOrUpdate(P_0, P_1, delegate(string text, bool flag)
		{
			if (flag != P_1)
			{
				bool_0 = true;
			}
			return P_1;
		});
		if (num || bool_0)
		{
			action_2_1?.Invoke(P_0, P_1);
		}
	}

	public void method_2472(string P_0, bool P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return;
		}
		Interface16 @interface = method_2466(P_0);
		string text = @interface?.method_2361() ?? P_0;
		if (@interface != null)
		{
			if (P_1)
			{
				@interface.method_2370();
			}
			else
			{
				@interface.method_2371();
			}
		}
		else if (ModuleCatalog.Find(P_0) == null)
		{
			concurrentDictionary_2_4.TryAdd(P_0, 0);
		}
		method_2471(text, P_1);
	}

	public void method_2473(string P_0, string P_1)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			if (P_1 == null)
			{
				P_1 = string.Empty;
			}
			concurrentDictionary_2_2.AddOrUpdate(P_0, P_1, (string text, string text2) => P_1);
			action_2_2?.Invoke(P_0, P_1);
		}
	}

	public string method_2474(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return string.Empty;
		}
		Interface16 @interface = method_2466(P_0);
		if (@interface != null && !string.IsNullOrEmpty(@interface.method_2362()))
		{
			return @interface.method_2362();
		}
		if (concurrentDictionary_2_2.TryGetValue(P_0, out string value))
		{
			return value;
		}
		return string.Empty;
	}

	public void method_2475()
	{
		foreach (Interface16 value in concurrentDictionary_2_0.Values)
		{
			if (value.method_2364())
			{
				value.method_2371();
			}
		}
		foreach (string item in concurrentDictionary_2_1.Keys.ToList())
		{
			method_2471(item, false);
		}
	}

	[CompilerGenerated]
	internal void method_2476(Interface16 P_0, bool P_1)
	{
		action_2?.Invoke(P_0, P_1);
		method_2471(P_0.method_2361(), P_1);
	}

	[CompilerGenerated]
	internal void method_2477(Interface16 P_0, string P_1)
	{
		action_2_0?.Invoke(P_0, P_1);
		action_2_2?.Invoke(P_0.method_2361(), P_1);
	}
}
