using System.Runtime.CompilerServices;

namespace ns0;

public class Class15
{
	[CompilerGenerated]
	internal string? @string;

	[CompilerGenerated]
	internal bool @bool;

	[CompilerGenerated]
	internal string CardId = string.Empty;

	public string? property_4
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

	[SpecialName]
	[CompilerGenerated]
	public bool method_58()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_59(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_60()
	{
		return CardId;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_61(string P_0)
	{
		CardId = P_0;
	}
}
