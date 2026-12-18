using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns4;

internal static class Class995
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class996
	{
		public static readonly Class996 class996 = new Class996();

		public static TimerCallback timerCallback;

		public static Func<Class994, string> func_2;

		public static Comparison<Class994> comparison_1;

		internal void method_2494(object? P_0)
		{
			smethod_4635();
		}

		internal string method_2495(Class994 P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.method_2483());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
			defaultInterpolatedStringHandler.AppendFormatted((int)P_0.method_2487());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
			defaultInterpolatedStringHandler.AppendFormatted(Class997.smethod_4640(P_0.method_2483()) ? 1 : 0);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal int method_2496(Class994 P_0, Class994 P_1)
		{
			return P_0.method_2487().CompareTo(P_1.method_2487());
		}
	}

	internal const int @int = 500;

	internal static readonly object @object = new object();

	internal static int int_0;

	internal static Timer? timer;

	internal static int int_1;

	internal static IReadOnlyList<Class994> iReadOnlyList_1 = Array.Empty<Class994>();

	internal static string @string = StringDecryptor.Decode_0();

	[CompilerGenerated]
	internal static Action? action;

	[SpecialName]
	public static IReadOnlyList<Class994> smethod_4629()
	{
		lock (@object)
		{
			return iReadOnlyList_1;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4630(Action? P_0)
	{
		Action action = Class995.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Class995.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4631(Action? P_0)
	{
		Action action = Class995.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Class995.action, value, action2);
		}
		while ((object)action != action2);
	}

	public static Class994? smethod_4632(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		foreach (Class994 item in smethod_4629())
		{
			if (string.Equals(item.method_2483(), P_0, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return null;
	}

	public static void smethod_4633()
	{
		lock (@object)
		{
			if (++int_0 == 1)
			{
				timer = new Timer(delegate
				{
					smethod_4635();
				}, null, 0, 500);
			}
		}
	}

	public static void smethod_4634()
	{
		lock (@object)
		{
			if (int_0 != 0 && --int_0 <= 0)
			{
				timer?.Dispose();
				timer = null;
			}
		}
	}

	internal static void smethod_4635()
	{
		if (Interlocked.Exchange(ref int_1, 1) == 1)
		{
			return;
		}
		try
		{
			List<Class994> source = smethod_4636();
			string text = string.Join(StringDecryptor.Decode_488(), source.Select(delegate(Class994 P_0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.method_2483());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
				defaultInterpolatedStringHandler.AppendFormatted((int)P_0.method_2487());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
				defaultInterpolatedStringHandler.AppendFormatted(Class997.smethod_4640(P_0.method_2483()) ? 1 : 0);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}));
			bool flag;
			lock (@object)
			{
				iReadOnlyList_1 = source;
				flag = text != @string;
				@string = default!;
			}
			if (flag)
			{
				action?.Invoke();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Interlocked.Exchange(ref int_1, 0);
		}
	}

	internal static List<Class994> smethod_4636()
	{
		List<Class994> list = new List<Class994>();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (var item in ClientCore.smethod_838(tuple.Value.Item4).Entities)
		{
			if (item.Ptr != IntPtr.Zero && !string.IsNullOrWhiteSpace(item.Name))
			{
				string text = smethod_4637(item.Name);
				string text2 = Class841.smethod_3929(text);
				if (text2.Length != 0 && hashSet.Add(text2))
				{
					double num = item.X - tuple.Value.Item1;
					double num2 = item.Y - tuple.Value.Item2;
					double num3 = item.Z - tuple.Value.Item3;
					list.Add(new Class994(text2, text, Math.Sqrt(num * num + num2 * num2 + num3 * num3), item.Ptr));
					Class997.smethod_4645(text2, text, ClientCore.smethod_950(item.Ptr));
				}
			}
		}
		list.Sort((Class994 P_0, Class994 P_1) => P_0.method_2487().CompareTo(P_1.method_2487()));
		return list;
	}

	internal static string smethod_4637(string P_0)
	{
		P_0 = P_0.Trim();
		int num = P_0.IndexOfAny(new char[2] { '\r', '\n' });
		if (num < 0)
		{
			return P_0;
		}
		return P_0.Substring(0, num).Trim();
	}
}
