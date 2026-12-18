using System;
using System.Runtime.CompilerServices;

namespace ns3;

public sealed class Class945
{
	[CompilerGenerated]
	internal string @string;

	[CompilerGenerated]
	internal string CardId;

	[CompilerGenerated]
	internal string? string_1;

	[CompilerGenerated]
	internal string? string_2;

	[CompilerGenerated]
	internal Uri? uri;

	[CompilerGenerated]
	internal Uri? uri_0;

	public string property_439
	{
		[CompilerGenerated]
		get
		{
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = value;
		}
	}

	public string property_440
	{
		[CompilerGenerated]
		get
		{
			return CardId;
		}
		[CompilerGenerated]
		set
		{
			CardId = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string? method_2334()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2335(string? P_0)
	{
		string_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? method_2336()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2337(string? P_0)
	{
		string_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Uri? method_2338()
	{
		return uri;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2339(Uri? P_0)
	{
		uri = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Uri? method_2340()
	{
		return uri_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2341(Uri? P_0)
	{
		uri_0 = P_0;
	}

	public Class945(string id, string name, string? P_2 = null, string? P_3 = null, Uri? P_4 = null, Uri? P_5 = null)
	{
		property_439 = id;
		property_440 = name;
		method_2335(P_2);
		method_2337(P_3);
		method_2339(P_4);
		method_2341(P_5);
	}

	public override string ToString()
	{
		return property_440;
	}
}
