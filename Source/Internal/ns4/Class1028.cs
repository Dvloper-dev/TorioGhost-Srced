using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using ns18;

namespace ns4;

internal sealed class Class1028
{
	[CompilerGenerated]
	private readonly Class1037 class1037;

	[CompilerGenerated]
	private readonly PropertyInfo propertyInfo;

	[CompilerGenerated]
	private readonly Class1050[] array;

	public required Class1037 property_447
	{
		[CompilerGenerated]
		get
		{
			return class1037;
		}
		[CompilerGenerated]
		init
		{
			class1037 = @class;
		}
	}

	public required PropertyInfo property_448
	{
		[CompilerGenerated]
		get
		{
			return propertyInfo;
		}
		[CompilerGenerated]
		init
		{
			this.propertyInfo = propertyInfo;
		}
	}

	public required Class1050[] property_449
	{
		[CompilerGenerated]
		get
		{
			return array;
		}
		[CompilerGenerated]
		init
		{
			this.array = array;
		}
	}

	[SpecialName]
	public string method_2558()
	{
		return property_447.method_2585();
	}

	[SpecialName]
	public IEnumerable<string> method_2559()
	{
		Class1037 @class = property_447;
		if (!(@class is Class1045 class2))
		{
			if (!(@class is Class1047 class3))
			{
				if (@class is Class1048 class4)
				{
					return new string[2]
					{
						class4.method_2585(),
						class4.method_2632()
					};
				}
				return new string[1] { property_447.method_2585() };
			}
			return new string[2]
			{
				class3.method_2585(),
				class3.method_2631()
			};
		}
		return new string[2]
		{
			class2.method_2585(),
			class2.method_2620()
		};
	}

	public bool method_2560(string P_0)
	{
		return !string.Equals(P_0, property_447.method_2585(), StringComparison.OrdinalIgnoreCase);
	}
}
