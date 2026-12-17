using System;
using System.Runtime.CompilerServices;

namespace ns3;

public sealed class Class847
{
	[CompilerGenerated]
	private readonly string @string;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private readonly Action action;

	[CompilerGenerated]
	private readonly Action? action_0;

	[CompilerGenerated]
	private readonly Action? action_1;

	public Action? property_434
	{
		[CompilerGenerated]
		get
		{
			return action_0;
		}
	}

	public Action? property_435
	{
		[CompilerGenerated]
		get
		{
			return action_1;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2094()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2095()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2096(string P_0)
	{
		string_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Action method_2097()
	{
		return action;
	}

	public Class847(string P_0, string P_1, Action P_2, Action? onHeld = null, Action? onReleased = null)
	{
		@string = P_0;
		method_2096(P_1);
		action = P_2;
		action_0 = onHeld;
		action_1 = onReleased;
	}
}
