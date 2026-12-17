using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns17;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class Class1041 : Class1037
{
	[CompilerGenerated]
	private sealed class Class1042
	{
		public string @string;

		internal bool method_2612(string P_0)
		{
			return string.Equals(P_0, @string, StringComparison.OrdinalIgnoreCase);
		}

		internal bool method_2613(string P_0)
		{
			return @string.Contains(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	private readonly string[] array;

	private string[]? array_0;

	[CompilerGenerated]
	private string? @string;

	public string? Source
	{
		[CompilerGenerated]
		get
		{
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = text;
		}
	}

	public string[]? Values
	{
		get
		{
			if (Source == null)
			{
				return array_0;
			}
			if (!Class1051.smethod_4775(Source).StoreText)
			{
				return null;
			}
			return Class1051.smethod_4775(Source).Options;
		}
		set
		{
			array_0 = value;
		}
	}

	public Class1041(string P_0, string P_1, string[] P_2, [CallerLineNumber] int line = 0)
	{
		array = P_2;
		base._002Ector(P_0, P_1, line);
	}

	[SpecialName]
	public string[] method_2607()
	{
		if (Source == null)
		{
			return array;
		}
		return Class1051.smethod_4775(Source).Options;
	}

	public int method_2610(object? P_0)
	{
		if (Values == null)
		{
			try
			{
				return Math.Clamp(Convert.ToInt32(P_0), 0, method_2607().Length - 1);
			}
			catch
			{
				return 0;
			}
		}
		string @string = P_0?.ToString() ?? StringDecryptor.Decode_0();
		int num = Array.FindIndex(Values, (string a) => string.Equals(a, @string, StringComparison.OrdinalIgnoreCase));
		if (num >= 0)
		{
			return num;
		}
		int num2 = Array.FindIndex(Values, (string value) => @string.Contains(value, StringComparison.OrdinalIgnoreCase));
		if (num2 < 0)
		{
			return 0;
		}
		return num2;
	}

	public object method_2611(int P_0)
	{
		if (Values == null)
		{
			return Math.Clamp(P_0, 0, method_2607().Length - 1);
		}
		return Values[Math.Clamp(P_0, 0, Values.Length - 1)];
	}
}
