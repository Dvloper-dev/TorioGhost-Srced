using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace ns4;

public static class Class1007
{
	[CompilerGenerated]
	internal static Action<string>? action_1;

	[CompilerGenerated]
	internal static string @string = string.Empty;

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4670(Action<string>? value)
	{
		Action<string> action = action_1;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4671(Action<string>? value)
	{
		Action<string> action = action_1;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static string smethod_4672()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_4673(string P_0)
	{
		@string = P_0;
	}

	public static void smethod_4674(string P_0)
	{
		smethod_4673(P_0);
		action_1?.Invoke(P_0);
	}
}
