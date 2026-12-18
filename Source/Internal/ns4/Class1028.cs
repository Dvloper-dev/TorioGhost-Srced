using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using ns18;

namespace ns4;

internal sealed class Class1028
{
	[CompilerGenerated]
	internal SettingAttributeBase class1037;

	[CompilerGenerated]
	internal PropertyInfo propertyInfo;

	[CompilerGenerated]
	internal SettingValues[] array;

	public SettingAttributeBase property_447
	{
		[CompilerGenerated]
		get
		{
			return class1037;
		}
		[CompilerGenerated]
		set
		{
			class1037 = value;
		}
	}

	public PropertyInfo property_448
	{
		[CompilerGenerated]
		get
		{
			return propertyInfo;
		}
		[CompilerGenerated]
		set
		{
			this.propertyInfo = propertyInfo;
		}
	}

	public SettingValues[] property_449
	{
		[CompilerGenerated]
		get
		{
			return array;
		}
		[CompilerGenerated]
		set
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
		SettingAttributeBase @class = property_447;
		if (!(@class is SettingRange3 class2))
		{
			if (!(@class is SettingSlots class3))
			{
				if (@class is SettingFilter class4)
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
