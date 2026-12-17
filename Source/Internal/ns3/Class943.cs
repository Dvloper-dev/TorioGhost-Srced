using System;
using System.Collections.Generic;

namespace ns3;

public class Class943 : IDisposable
{
	private readonly Dictionary<string, Class942> dictionary_2 = new Dictionary<string, Class942>();

	private readonly object @object = new object();

	private bool @bool;

	public void method_2330(string P_0, double P_1, double P_2, int P_3, Action<double> P_4)
	{
		lock (@object)
		{
			if (dictionary_2.TryGetValue(P_0, out Class942 value))
			{
				value.method_2326();
				value.Dispose();
			}
			Class942 @class = new Class942();
			@class.method_2325(P_1, P_2, P_3, P_4);
			dictionary_2[P_0] = @class;
		}
	}

	public void method_2331(string P_0)
	{
		lock (@object)
		{
			if (dictionary_2.TryGetValue(P_0, out Class942 value))
			{
				value.method_2326();
				value.Dispose();
				dictionary_2.Remove(P_0);
			}
		}
	}

	public void method_2332(string P_0, double P_1, double P_2, int P_3)
	{
		lock (@object)
		{
			if (dictionary_2.TryGetValue(P_0, out Class942 value))
			{
				value.method_2328(P_1, P_2, P_3);
			}
		}
	}

	public void method_2333()
	{
		lock (@object)
		{
			foreach (Class942 value in dictionary_2.Values)
			{
				value.method_2326();
				value.Dispose();
			}
			dictionary_2.Clear();
		}
	}

	public void Dispose()
	{
		if (!@bool)
		{
			@bool = true;
			method_2333();
		}
	}
}
