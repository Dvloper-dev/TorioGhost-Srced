using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace ns0;

internal static class Class85
{
	public enum Enum2
	{
		enum2,
		enum2_0,
		enum2_1
	}

	public enum Enum3
	{
		enum3,
		enum3_0,
		enum3_1
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class86
	{
		public static readonly Class86 class86 = new Class86();

		internal void method_222()
		{
			smethod_102(StringDecryptor.Decode_3425(), Enum3.enum3);
		}
	}

	public const char @char = '\ue182';

	public const char char_0 = '\ue18c';

	public const char char_1 = '\ue1ae';

	public const char char_2 = '\ue171';

	internal const string @string = "hive_ui";

	internal static readonly object @object;

	internal static readonly Dictionary<long, string> dictionary_2;

	internal static Enum3 enum3;

	internal static Enum2 enum2;

	internal static Enum2 enum2_0;

	[CompilerGenerated]
	internal static Action? action;

	[CompilerGenerated]
	internal static Action<Enum2>? action_1;

	[CompilerGenerated]
	internal static Action<Enum2>? action_1_0;

	[CompilerGenerated]
	internal static Action? action_0;

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_82(Action? P_0)
	{
		Action action = Class85.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Class85.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_83(Action? P_0)
	{
		Action action = Class85.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Class85.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_84(Action<Enum2>? P_0)
	{
		Action<Enum2> action = action_1;
		Action<Enum2> action2;
		do
		{
			action2 = action;
			Action<Enum2> value = (Action<Enum2>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_85(Action<Enum2>? P_0)
	{
		Action<Enum2> action = action_1;
		Action<Enum2> action2;
		do
		{
			action2 = action;
			Action<Enum2> value = (Action<Enum2>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_86(Action<Enum2>? P_0)
	{
		Action<Enum2> action = action_1_0;
		Action<Enum2> action2;
		do
		{
			action2 = action;
			Action<Enum2> value = (Action<Enum2>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_87(Action<Enum2>? P_0)
	{
		Action<Enum2> action = action_1_0;
		Action<Enum2> action2;
		do
		{
			action2 = action;
			Action<Enum2> value = (Action<Enum2>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_88(Action? P_0)
	{
		Action action = action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_89(Action? P_0)
	{
		Action action = action_0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public static Enum3 smethod_90()
	{
		lock (@object)
		{
			return enum3;
		}
	}

	[SpecialName]
	public static Enum2 smethod_91()
	{
		lock (@object)
		{
			return (enum3 == Enum3.enum3_1) ? enum2 : Enum2.enum2;
		}
	}

	static Class85()
	{
		@object = new object();
		dictionary_2 = new Dictionary<long, string>();
		DisposableResource.sproperty_14.method_2285(delegate
		{
			smethod_102(StringDecryptor.Decode_3425(), Enum3.enum3);
		});
	}

	public static string? smethod_92(char P_0)
	{
		lock (@object)
		{
			foreach (string value in dictionary_2.Values)
			{
				if (value.Length > 0 && value[0] == P_0)
				{
					return value.Substring(1).Trim();
				}
			}
		}
		return null;
	}

	public static void smethod_93(Enum2 P_0, string P_1)
	{
		smethod_100(P_1);
		smethod_95(P_0, P_1);
	}

	public static void smethod_94(Enum2 P_0, string P_1)
	{
		lock (@object)
		{
			if (enum3 != Enum3.enum3_1 || enum2_0 == P_0)
			{
				return;
			}
			enum2_0 = P_0;
			if (enum2 == P_0)
			{
				enum2 = Enum2.enum2;
			}
		}
		action_1_0?.Invoke(P_0);
	}

	internal static void smethod_95(Enum2 P_0, string P_1)
	{
		lock (@object)
		{
			if (enum3 != Enum3.enum3_1 || enum2 == P_0 || enum2_0 == P_0)
			{
				return;
			}
			enum2 = P_0;
		}
		action_1?.Invoke(P_0);
	}

	internal static void smethod_96(string P_0)
	{
		string text = smethod_104(P_0);
		if (text.Contains(StringDecryptor.Decode_459(), StringComparison.OrdinalIgnoreCase) || text.StartsWith(StringDecryptor.Decode_460(), StringComparison.OrdinalIgnoreCase))
		{
			smethod_101(StringDecryptor.Decode_461());
		}
		else if (text.StartsWith(StringDecryptor.Decode_462(), StringComparison.OrdinalIgnoreCase) || text.Contains(StringDecryptor.Decode_463(), StringComparison.OrdinalIgnoreCase) || text.Contains(StringDecryptor.Decode_464(), StringComparison.OrdinalIgnoreCase) || text.Contains(StringDecryptor.Decode_465(), StringComparison.OrdinalIgnoreCase))
		{
			smethod_102(StringDecryptor.Decode_466() + smethod_103(text) + StringDecryptor.Decode_339(), Enum3.enum3_0);
		}
		else if (text.StartsWith(StringDecryptor.Decode_467(), StringComparison.OrdinalIgnoreCase))
		{
			smethod_100(StringDecryptor.Decode_467());
		}
		else if (text.StartsWith(StringDecryptor.Decode_468(), StringComparison.OrdinalIgnoreCase) || text == StringDecryptor.Decode_469() || text == StringDecryptor.Decode_470() || text.Contains(StringDecryptor.Decode_471(), StringComparison.OrdinalIgnoreCase))
		{
			smethod_93(Enum2.enum2_0, StringDecryptor.Decode_466() + text + StringDecryptor.Decode_339());
		}
		else if (smethod_97(text) || text.StartsWith(StringDecryptor.Decode_472(), StringComparison.OrdinalIgnoreCase))
		{
			smethod_93(Enum2.enum2_1, StringDecryptor.Decode_466() + text + StringDecryptor.Decode_339());
		}
	}

	internal static bool smethod_97(string P_0)
	{
		if (P_0 == StringDecryptor.Decode_473() || P_0 == StringDecryptor.Decode_474() || P_0 == StringDecryptor.Decode_475())
		{
			return true;
		}
		return false;
	}

	internal static void smethod_98(long P_0, string? P_1, string? P_2)
	{
		if (P_1 != StringDecryptor.Decode_476())
		{
			return;
		}
		if (P_2 == null)
		{
			lock (@object)
			{
				dictionary_2.Remove(P_0);
				return;
			}
		}
		string text = smethod_104(P_2).Trim();
		lock (@object)
		{
			dictionary_2[P_0] = default!;
		}
		if (text.Length == 0)
		{
			return;
		}
		if (text[0] == '\ue18c')
		{
			smethod_101(StringDecryptor.Decode_477());
			return;
		}
		if (text[0] == '\ue182')
		{
			smethod_100(StringDecryptor.Decode_478());
			return;
		}
		if (text[0] == '\ue1ae')
		{
			smethod_93(Enum2.enum2_0, StringDecryptor.Decode_479());
			return;
		}
		char c = text[0];
		if ((c >= '\ue1d0' && c <= '\ue1df') || text.EndsWith(StringDecryptor.Decode_480(), StringComparison.Ordinal))
		{
			smethod_100(StringDecryptor.Decode_481());
			smethod_94(Enum2.enum2_1, StringDecryptor.Decode_481());
		}
		else if (text[0] == '\ue171')
		{
			string text2 = text.Substring(1).Trim();
			if (smethod_97(text2) || text2.EndsWith(StringDecryptor.Decode_482(), StringComparison.Ordinal))
			{
				smethod_93(Enum2.enum2_1, StringDecryptor.Decode_483() + text2 + StringDecryptor.Decode_339());
			}
		}
	}

	internal static void smethod_99(string? P_0)
	{
		if (P_0 != StringDecryptor.Decode_476())
		{
			return;
		}
		lock (@object)
		{
			dictionary_2.Clear();
		}
	}

	internal static void smethod_100(string P_0)
	{
		lock (@object)
		{
			if (enum3 == Enum3.enum3_1)
			{
				return;
			}
			enum3 = Enum3.enum3_1;
			enum2 = Enum2.enum2;
			enum2_0 = Enum2.enum2;
		}
		action?.Invoke();
	}

	internal static void smethod_101(string P_0)
	{
		smethod_102(P_0, Enum3.enum3_0);
	}

	internal static void smethod_102(string P_0, Enum3 P_1)
	{
		bool flag;
		lock (@object)
		{
			flag = enum3 == Enum3.enum3_1;
			if (!flag && enum3 == P_1)
			{
				return;
			}
			_ = enum2;
			enum3 = P_1;
			enum2 = Enum2.enum2;
			if (P_1 == Enum3.enum3)
			{
				dictionary_2.Clear();
			}
		}
		if (flag)
		{
			action_0?.Invoke();
		}
	}

	internal static string smethod_103(string P_0)
	{
		int num = P_0.IndexOf('\n');
		return ((num < 0) ? P_0 : P_0.Substring(0, num)).Replace(StringDecryptor.Decode_484(), StringDecryptor.Decode_0()).Trim();
	}

	internal static string smethod_104(string P_0)
	{
		if (P_0.IndexOf('§') < 0)
		{
			return P_0;
		}
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		for (int i = 0; i < P_0.Length; i++)
		{
			if (P_0[i] == '§')
			{
				i++;
			}
			else
			{
				stringBuilder.Append(P_0[i]);
			}
		}
		return stringBuilder.ToString();
	}
}
