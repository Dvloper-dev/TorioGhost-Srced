using System;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns17;

internal abstract class Class959 : Interface16
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private readonly string? string_0;

	[CompilerGenerated]
	private string string_1 = string.Empty;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private Action<Interface16, bool>? action_2;

	[CompilerGenerated]
	private Action<Interface16, string>? action_2_0;

	public string? property_442
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2361()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2362()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_2363(string P_0)
	{
		string_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2364()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_2365(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2366(Action<Interface16, bool>? value)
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
	public void method_2367(Action<Interface16, bool>? value)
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
	public void method_2368(Action<Interface16, string>? value)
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
	public void method_2369(Action<Interface16, string>? value)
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

	protected Class959(string P_0, string? cardId = null)
	{
		@string = P_0 ?? throw new ArgumentNullException(StringDecryptor.Decode_46());
		string_0 = cardId;
	}

	public void method_2370()
	{
		if (!method_2364())
		{
			method_2365(true);
			try
			{
				method_939();
			}
			catch (Exception)
			{
			}
			action_2?.Invoke(this, arg2: true);
		}
	}

	public void method_2371()
	{
		if (method_2364())
		{
			method_2365(false);
			try
			{
				method_940();
			}
			catch (Exception)
			{
			}
			action_2?.Invoke(this, arg2: false);
		}
	}

	public void method_2372()
	{
		if (method_2364())
		{
			method_2371();
		}
		else
		{
			method_2370();
		}
	}

	public void method_2373(bool P_0)
	{
		if (P_0)
		{
			method_2370();
		}
		else
		{
			method_2371();
		}
	}

	protected void method_2374(string P_0)
	{
		if (P_0 == null)
		{
			P_0 = string.Empty;
		}
		if (!(method_2362() == P_0))
		{
			method_2363(P_0);
			action_2_0?.Invoke(this, P_0);
		}
	}

	protected abstract void method_939();

	protected abstract void method_940();
}
