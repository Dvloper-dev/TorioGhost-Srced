using System;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace ns4;

public sealed class Class981
{
	[CompilerGenerated]
	private string @string = string.Empty;

	[CompilerGenerated]
	private string string_0 = string.Empty;

	[CompilerGenerated]
	private string string_1 = string.Empty;

	[CompilerGenerated]
	private string string_2 = string.Empty;

	[CompilerGenerated]
	private string string_3 = string.Empty;

	[CompilerGenerated]
	private BitmapSource? bitmapSource;

	[CompilerGenerated]
	private bool @bool;

	[CompilerGenerated]
	private TimeSpan timeSpan;

	[CompilerGenerated]
	private TimeSpan timeSpan_0;

	public BitmapSource? property_444
	{
		[CompilerGenerated]
		get
		{
			return bitmapSource;
		}
		[CompilerGenerated]
		set
		{
			this.bitmapSource = bitmapSource;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2404()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2405(string P_0)
	{
		@string = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2406()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2407(string P_0)
	{
		string_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2408()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2409(string P_0)
	{
		string_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2410()
	{
		return string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2411(string P_0)
	{
		string_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2412()
	{
		return string_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2413(string P_0)
	{
		string_3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2414()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2415(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan method_2416()
	{
		return timeSpan;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2417(TimeSpan P_0)
	{
		timeSpan = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan method_2418()
	{
		return timeSpan_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2419(TimeSpan P_0)
	{
		timeSpan_0 = P_0;
	}

	[SpecialName]
	public bool method_2420()
	{
		return !string.IsNullOrWhiteSpace(method_2404());
	}

	[SpecialName]
	public double method_2421()
	{
		if (!(method_2418().TotalSeconds > 0.0))
		{
			return 0.0;
		}
		return Math.Clamp(method_2416().TotalSeconds / method_2418().TotalSeconds, 0.0, 1.0);
	}
}
