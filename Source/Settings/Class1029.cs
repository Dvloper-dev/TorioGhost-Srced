using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;
using ns18;

namespace ns4;

internal abstract class SettingBase
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class1030
	{
		public static readonly Class1030 class1030 = new Class1030();

		public static Func<PropertyInfo, (PropertyInfo p, SettingAttributeBase attr)> func_2;

		public static Func<(PropertyInfo p, SettingAttributeBase attr), bool> func_2_0;

		public static Func<(PropertyInfo p, SettingAttributeBase attr), Class1028> func_2_1;

		public static Func<Class1028, int> func_2_2;

		public static Func<Class1028, IEnumerable<string>> func_2_3;

		internal (PropertyInfo p, SettingAttributeBase attr) method_2574(PropertyInfo P_0)
		{
			return (p: P_0, attr: P_0.GetCustomAttribute<SettingAttributeBase>());
		}

		internal bool method_2575((PropertyInfo p, SettingAttributeBase attr) x)
		{
			return x.attr != null;
		}

		internal Class1028 method_2576((PropertyInfo p, SettingAttributeBase attr) x)
		{
			return new Class1028
			{
				property_447 = x.attr,
				property_448 = x.p,
				property_449 = x.p.GetCustomAttributes<SettingValues>().ToArray()
			};
		}

		internal int method_2577(Class1028 P_0)
		{
			return P_0.property_447.method_2587();
		}

		internal IEnumerable<string> method_2578(Class1028 P_0)
		{
			return P_0.method_2559();
		}
	}

	[CompilerGenerated]
	internal sealed class Class1031
	{
		public string @string;

		internal bool method_2579(Class1028 P_0)
		{
			return P_0.method_2559().Contains<string>(@string, StringComparer.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class1032
	{
		public SettingBase class1029;

		public string @string;

		internal void method_2580()
		{
			class1029.action_1?.Invoke(@string);
		}
	}

	[CompilerGenerated]
	internal sealed class Class1033
	{
		public object @object;

		internal bool method_2581(object P_0)
		{
			return smethod_4766(@object, P_0);
		}
	}

	[CompilerGenerated]
	internal string @string;

	[CompilerGenerated]
	internal IReadOnlyList<Class1028> iReadOnlyList_1;

	[CompilerGenerated]
	internal Action<string>? action_1;

	public const string CardId = "*";

	internal Class7? class7;

	internal bool @bool;

	[SpecialName]
	[CompilerGenerated]
	public string method_2561()
	{
		return @string;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Class1028> method_2562()
	{
		return iReadOnlyList_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2563(Action<string>? value)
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
	public void method_2564(Action<string>? value)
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

	protected SettingBase()
	{
		@string = GetType().GetCustomAttribute<SettingCategoryAttribute>()?.method_2584() ?? throw new InvalidOperationException(GetType().Name + StringDecryptor.Decode_3315());
		iReadOnlyList_1 = (from P_0 in GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			select (p: P_0, attr: P_0.GetCustomAttribute<SettingAttributeBase>()) into x
			where x.attr != null
			select new Class1028
			{
				property_447 = x.attr,
				property_448 = x.p,
				property_449 = x.p.GetCustomAttributes<SettingValues>().ToArray()
			} into P_0
			orderby P_0.property_447.method_2587()
			select P_0).ToList();
		Class1034.smethod_4767(this);
		Class7.smethod_17(method_2561(), from P_0 in method_2562().SelectMany((Class1028 P_0) => P_0.method_2559())
			select (k: P_0, method_2567(P_0)));
		Class7 sproperty_ = Class7.sproperty_0;
		if (sproperty_ != null)
		{
			try
			{
				method_2566(sproperty_);
			}
			catch (Exception)
			{
			}
		}
	}

	public Class1028? method_2565(string P_0)
	{
		return method_2562().FirstOrDefault((Class1028 @class) => @class.method_2559().Contains<string>(P_0, StringComparer.OrdinalIgnoreCase));
	}

	public void method_2566(Class7 P_0)
	{
		class7 = P_0;
		foreach (Class1028 item in method_2562())
		{
			item.property_448.SetValue(this, method_2572(P_0, item));
		}
		action_1?.Invoke(StringDecryptor.Decode_514());
	}

	public object? method_2567(string P_0)
	{
		Class1028 @class = method_2565(P_0);
		if (@class == null)
		{
			return null;
		}
		bool flag = @class.method_2560(P_0);
		object value = @class.property_448.GetValue(this);
		if (!(value is Struct444 @struct))
		{
			if (!(value is Class1052 class2))
			{
				if (value is Class1053 class3)
				{
					return flag ? class3.method_2653() : ((object)class3.method_2651());
				}
				return value;
			}
			return flag ? class2.method_2645().ToList() : ((object)class2.method_2643());
		}
		return flag ? @struct.method_2639() : @struct.method_2637();
	}

	internal void method_2568(Class7 P_0, string P_1)
	{
		if (@bool)
		{
			return;
		}
		Class1028 @class = method_2565(P_1);
		if (@class == null)
		{
			return;
		}
		object obj = method_2572(P_0, @class);
		if (object.Equals(@class.property_448.GetValue(this), obj))
		{
			return;
		}
		@class.property_448.SetValue(this, obj);
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.BeginInvoke((Action)delegate
			{
				action_1?.Invoke(P_1);
			});
		}
		else
		{
			action_1?.Invoke(P_1);
		}
	}

	public void method_2569(string P_0, object P_1)
	{
		@bool = true;
		try
		{
			method_2570(P_0, P_1);
		}
		finally
		{
			@bool = false;
		}
	}

	internal void method_2570(string P_0, object P_1)
	{
		Class1028 @class = method_2565(P_0);
		if (@class == null)
		{
			return;
		}
		Class7 class2 = this.class7 ?? Class7.smethod_1();
		if (@class.property_447 is SettingRange3 class3 && P_1 is Struct444 @struct)
		{
			double num = smethod_4764(Math.Min(@struct.method_2637(), @struct.method_2639()), class3.method_2621(), class3.method_2622(), class3.Step);
			double num2 = smethod_4764(Math.Max(@struct.method_2637(), @struct.method_2639()), class3.method_2621(), class3.method_2622(), class3.Step);
			@class.property_448.SetValue(this, new Struct444(num, num2));
			class2.method_46(method_2561(), class3.method_2585(), smethod_4765(num, class3.Step));
			class2.method_46(method_2561(), class3.method_2620(), smethod_4765(num2, class3.Step));
			action_1?.Invoke(class3.method_2585());
			action_1?.Invoke(class3.method_2620());
			return;
		}
		Class1052 class5;
		Class1052 class8;
		if (@class.property_447 is SettingSlots class4)
		{
			class5 = (Class1052)@class.property_448.GetValue(this);
			object obj = P_1;
			if (!(obj is Class1052 class6))
			{
				if (!(obj is bool flag))
				{
					if (!(obj is IEnumerable<bool> enumerable))
					{
						goto IL_01b2;
					}
					Class1052 class7 = class5.method_2649();
					class7.method_2646(smethod_4763(enumerable));
					class8 = class7;
				}
				else
				{
					if (@class.method_2560(P_0))
					{
						goto IL_01b2;
					}
					Class1052 class9 = class5.method_2649();
					class9.method_2644(flag);
					class8 = class9;
				}
			}
			else
			{
				class8 = class6;
			}
			goto IL_01b6;
		}
		Class1053 class11;
		Class1053 class14;
		if (@class.property_447 is SettingFilter class10)
		{
			class11 = (Class1053)@class.property_448.GetValue(this);
			object obj = P_1;
			if (!(obj is Class1053 class12))
			{
				if (!(obj is bool flag2))
				{
					if (!(obj is string text))
					{
						goto IL_02e0;
					}
					Class1053 class13 = class11.method_2657();
					class13.method_2654(text);
					class14 = class13;
				}
				else
				{
					if (@class.method_2560(P_0))
					{
						goto IL_02e0;
					}
					Class1053 class15 = class11.method_2657();
					class15.method_2652(flag2);
					class14 = class15;
				}
			}
			else
			{
				class14 = class12;
			}
			goto IL_02e4;
		}
		object obj2 = smethod_4762(@class, P_1);
		@class.property_448.SetValue(this, obj2);
		class2.method_46(method_2561(), @class.method_2558(), obj2);
		action_1?.Invoke(@class.method_2558());
		return;
		IL_02e0:
		class14 = class11;
		goto IL_02e4;
		IL_01b2:
		class8 = class5;
		goto IL_01b6;
		IL_01b6:
		Class1052 class16 = class8;
		Class1052 class17 = class16.method_2649();
		class17.method_2646(smethod_4763(class16.method_2645()));
		class16 = class17;
		@class.property_448.SetValue(this, class16);
		class2.method_46(method_2561(), class4.method_2585(), class16.method_2643());
		class2.method_46(method_2561(), class4.method_2631(), class16.method_2645().ToList());
		action_1?.Invoke(class4.method_2585());
		action_1?.Invoke(class4.method_2631());
		return;
		IL_02e4:
		Class1053 class18 = class14;
		@class.property_448.SetValue(this, class18);
		class2.method_46(method_2561(), class10.method_2585(), class18.method_2651());
		class2.method_46(method_2561(), class10.method_2632(), class18.method_2653());
		action_1?.Invoke(class10.method_2585());
		action_1?.Invoke(class10.method_2632());
	}

	public bool method_2571(Class1028 P_0)
	{
		SettingValues[] property_ = P_0.property_449;
		foreach (SettingValues @class in property_)
		{
			object @object = method_2567(@class.method_2635());
			if (@object == null || !@class.method_2636().Any((object obj) => smethod_4766(@object, obj)))
			{
				return false;
			}
		}
		return true;
	}

	internal object method_2572(Class7 P_0, Class1028 P_1)
	{
		SettingAttributeBase property_ = P_1.property_447;
		if (!(property_ is SettingRange3 @class))
		{
			if (!(property_ is SettingRange) && !(property_ is SettingColor))
			{
				if (!(property_ is SettingChoice class2))
				{
					if (!(property_ is SettingEnum) && !(property_ is SettingRange2))
					{
						if (!(property_ is SettingOptions))
						{
							if (!(property_ is SettingSlots class3))
							{
								if (property_ is SettingFilter class4)
								{
									return new Class1053(P_0.method_42(method_2561(), class4.method_2585(), false), P_0.method_42<string>(method_2561(), class4.method_2632()) ?? StringDecryptor.Decode_0());
								}
								return smethod_4762(P_1, P_0.method_42<string>(method_2561(), P_1.method_2558()));
							}
							return new Class1052(P_0.method_42(method_2561(), class3.method_2585(), false), smethod_4763(P_0.method_42<List<bool>>(method_2561(), class3.method_2631()) ?? new List<bool>()));
						}
						if (P_1.property_448.PropertyType == typeof(bool))
						{
							return P_0.method_42(method_2561(), P_1.method_2558(), false);
						}
						if (P_1.property_448.PropertyType == typeof(string))
						{
							return P_0.method_42<string>(method_2561(), P_1.method_2558()) ?? StringDecryptor.Decode_0();
						}
						return smethod_4762(P_1, P_0.method_42(method_2561(), P_1.method_2558(), 0.0));
					}
					return smethod_4762(P_1, P_0.method_42(method_2561(), P_1.method_2558(), false));
				}
				if (class2.Values != null)
				{
					return smethod_4762(P_1, P_0.method_42<string>(method_2561(), P_1.method_2558()));
				}
				return smethod_4762(P_1, P_0.method_42(method_2561(), P_1.method_2558(), 0.0));
			}
			return smethod_4762(P_1, P_0.method_42(method_2561(), P_1.method_2558(), 0.0));
		}
		double val = P_0.method_42(method_2561(), @class.method_2585(), 0.0);
		double val2 = P_0.method_42(method_2561(), @class.method_2620(), 0.0);
		return new Struct444(smethod_4764(Math.Min(val, val2), @class.method_2621(), @class.method_2622(), @class.Step), smethod_4764(Math.Max(val, val2), @class.method_2621(), @class.method_2622(), @class.Step));
	}

	internal static object smethod_4762(Class1028 P_0, object? value)
	{
		Type propertyType = P_0.property_448.PropertyType;
		SettingAttributeBase property_ = P_0.property_447;
		if (!(property_ is SettingRange @class))
		{
			if (!(property_ is SettingColor))
			{
				if (!(property_ is SettingChoice class2))
				{
					if (!(property_ is SettingEnum))
					{
						if (!(property_ is SettingOptions class3))
						{
							if (property_ is SettingRange2)
							{
								return (value is int num) ? (num == 0) : (value != null && Convert.ToBoolean(value));
							}
						}
						else
						{
							if (propertyType == typeof(int) || propertyType == typeof(double) || propertyType == typeof(float))
							{
								double num2 = Math.Clamp(Convert.ToDouble(value ?? ((object)0.0)), class3.Min, class3.Max);
								if (propertyType == typeof(int))
								{
									return (int)Math.Round(num2);
								}
								if (propertyType == typeof(float))
								{
									return (float)num2;
								}
								return num2;
							}
							if (propertyType == typeof(bool))
							{
								return value != null && Convert.ToBoolean(value);
							}
						}
						return value?.ToString() ?? StringDecryptor.Decode_0();
					}
					return value != null && Convert.ToBoolean(value);
				}
				return class2.method_2611((value is int num3) ? num3 : class2.method_2610(value));
			}
			int num4 = ((value == null) ? (-1) : ((int)Math.Round(Convert.ToDouble(value))));
			return (num4 < 0) ? (-1) : Math.Min(num4, 360);
		}
		double num5 = ((value == null) ? @class.method_2588() : Convert.ToDouble(value));
		num5 = smethod_4764(num5, @class.method_2588(), @class.method_2589(), @class.Step);
		if (propertyType == typeof(int))
		{
			return (int)Math.Round(num5);
		}
		if (propertyType == typeof(float))
		{
			return (float)num5;
		}
		return num5;
	}

	internal static bool[] smethod_4763(IEnumerable<bool> P_0)
	{
		bool[] array = new bool[9];
		int num = 0;
		foreach (bool item in P_0)
		{
			if (num >= 9)
			{
				break;
			}
			array[num++] = item;
		}
		return array;
	}

	internal static double smethod_4764(double P_0, double P_1, double P_2, double P_3)
	{
		if (double.IsNaN(P_0))
		{
			P_0 = P_1;
		}
		if (P_3 > 0.0)
		{
			P_0 = P_1 + Math.Round((P_0 - P_1) / P_3) * P_3;
		}
		P_0 = Math.Round(P_0, 6);
		return Math.Clamp(P_0, P_1, P_2);
	}

	internal static object smethod_4765(double P_0, double P_1)
	{
		return (P_1 >= 1.0 && P_1 % 1.0 == 0.0) ? ((double)(int)Math.Round(P_0)) : P_0;
	}

	internal static bool smethod_4766(object P_0, object P_1)
	{
		try
		{
			return (P_0 is bool flag) ? (flag == Convert.ToBoolean(P_1)) : ((!(P_0 is string a)) ? (Math.Abs(Convert.ToDouble(P_0) - Convert.ToDouble(P_1)) < 1E-09) : string.Equals(a, Convert.ToString(P_1), StringComparison.OrdinalIgnoreCase));
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	internal (string k, object) method_2573(string P_0)
	{
		return (k: P_0, method_2567(P_0));
	}
}
