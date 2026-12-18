using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns4;

internal static class Class1034
{
	[CompilerGenerated]
	internal sealed class Class1035
	{
		public Class7 class7;

		internal void method_2582(string P_0)
		{
			smethod_4771(class7, P_0);
		}

		internal void method_2583(string P_0, string P_1, object P_2)
		{
			SettingBase[] array = smethod_4773();
			foreach (SettingBase @class in array)
			{
				if (string.Equals(@class.method_2561(), P_0, StringComparison.OrdinalIgnoreCase))
				{
					@class.method_2568(class7, P_1);
				}
			}
		}
	}

	internal static readonly List<SettingBase> list_1 = new List<SettingBase>();

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	public static void smethod_4767(SettingBase P_0)
	{
		lock (list_1)
		{
			list_1.Add(P_0);
		}
	}

	public static void smethod_4768()
	{
		if (@bool)
		{
			return;
		}
		lock (@object)
		{
			if (@bool || bool_0)
			{
				return;
			}
			bool_0 = true;
			try
			{
				Type[] types = typeof(SettingBase).Assembly.GetTypes();
				foreach (Type type in types)
				{
					if (!type.IsAbstract && typeof(SettingBase).IsAssignableFrom(type))
					{
						try
						{
							RuntimeHelpers.RunClassConstructor(type.TypeHandle);
						}
						catch (Exception)
						{
						}
					}
				}
			}
			finally
			{
				bool_0 = false;
				@bool = true;
			}
		}
	}

	public static void smethod_4769(Class7 P_0)
	{
		smethod_4768();
		if (!bool_1)
		{
			bool_1 = true;
			P_0.method_47(delegate(string text)
			{
				smethod_4771(P_0, text);
			});
			P_0.method_38(delegate(string b, string text, object obj)
			{
				SettingBase[] array2 = smethod_4773();
				foreach (SettingBase @class in array2)
				{
					if (string.Equals(@class.method_2561(), b, StringComparison.OrdinalIgnoreCase))
					{
						@class.method_2568(P_0, text);
					}
				}
			});
		}
		SettingBase[] array = smethod_4773();
		for (int num = 0; num < array.Length; num++)
		{
			smethod_4772(array[num], P_0);
		}
	}

	public static void smethod_4770(Class7 P_0)
	{
		SettingBase[] array = smethod_4773();
		for (int i = 0; i < array.Length; i++)
		{
			smethod_4772(array[i], P_0);
		}
	}

	internal static void smethod_4771(Class7 P_0, string P_1)
	{
		SettingBase[] array = smethod_4773();
		foreach (SettingBase @class in array)
		{
			if (smethod_4774(@class.method_2561()) == smethod_4774(P_1))
			{
				smethod_4772(@class, P_0);
			}
		}
	}

	internal static void smethod_4772(SettingBase P_0, Class7 P_1)
	{
		try
		{
			P_0.method_2566(P_1);
		}
		catch (Exception)
		{
		}
	}

	internal static SettingBase[] smethod_4773()
	{
		lock (list_1)
		{
			return list_1.ToArray();
		}
	}

	[CompilerGenerated]
	internal static string smethod_4774(string P_0)
	{
		return P_0.Trim().ToLowerInvariant().Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0())
			.Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0());
	}
}
