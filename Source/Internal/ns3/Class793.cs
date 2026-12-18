using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns4;

namespace ns3;

internal static class Class793
{
	public sealed class Class794
	{
		[CompilerGenerated]
		internal string @string = StringDecryptor.Decode_0();

		[CompilerGenerated]
		internal string CardId = StringDecryptor.Decode_0();

		[SpecialName]
		[CompilerGenerated]
		public string method_2023()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2024(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2025()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2026(string P_0)
		{
			CardId = P_0;
		}
	}

	[CompilerGenerated]
	internal static class Class795
	{
		public static Action action;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class796
	{
		public static readonly Class796 class796 = new Class796();

		public static Func<KeyValuePair<string, string>, Class794> func_2;

		public static Func<Class794, string> func_2_0;

		public static TimerCallback timerCallback;

		internal Class794 method_2027(KeyValuePair<string, string> P_0)
		{
			Class794 @class = new Class794();
			@class.method_2024(P_0.Key);
			@class.method_2026(P_0.Value);
			return @class;
		}

		internal string method_2028(Class794 P_0)
		{
			return P_0.method_2023();
		}

		internal void method_2029(object? P_0)
		{
			smethod_3763();
		}
	}

	public const string @string = "namespoofer_target";

	internal const string CardId = "namespoofer";

	internal const string string_1 = "list";

	internal const int @int = 250;

	internal const long @long = 5000L;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<string, string> dictionary_2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	internal static volatile bool @bool;

	internal static Timer? timer;

	internal static int int_0;

	internal static readonly Dictionary<nint, long> dictionary_2_0 = new Dictionary<nint, long>();

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	internal static readonly HashSet<string> hashSet_1_0 = new HashSet<string>();

	[CompilerGenerated]
	internal static Action? action;

	internal static bool bool_0;

	[SpecialName]
	public static bool smethod_3745()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3746(Action? P_0)
	{
		Action action = Class793.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Class793.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3747(Action? P_0)
	{
		Action action = Class793.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Class793.action, value, action2);
		}
		while ((object)action != action2);
	}

	public static string smethod_3748(string? name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name ?? StringDecryptor.Decode_0();
		}
		if (!@bool)
		{
			return name;
		}
		string key = Class841.smethod_3929(name);
		lock (@object)
		{
			string value;
			return (dictionary_2.TryGetValue(key, out value) && value.Length > 0) ? value : name;
		}
	}

	public static List<Class794> smethod_3749()
	{
		lock (@object)
		{
			return dictionary_2.Select<KeyValuePair<string, string>, Class794>(delegate(KeyValuePair<string, string> P_0)
			{
				Class794 @class = new Class794();
				@class.method_2024(P_0.Key);
				@class.method_2026(P_0.Value);
				return @class;
			}).OrderBy<Class794, string>((Class794 P_0) => P_0.method_2023(), StringComparer.OrdinalIgnoreCase).ToList();
		}
	}

	public static bool smethod_3750(string P_0, string P_1)
	{
		string text = Class841.smethod_3929(P_0);
		string text2 = P_1.Trim();
		if (text.Length == 0 || text2.Length == 0)
		{
			return false;
		}
		lock (@object)
		{
			dictionary_2[text] = text2;
			hashSet_1.Remove(text);
		}
		smethod_3757();
		return true;
	}

	public static bool smethod_3751(string P_0)
	{
		string text = Class841.smethod_3929(P_0);
		bool flag;
		lock (@object)
		{
			flag = dictionary_2.Remove(text);
		}
		if (!flag)
		{
			return false;
		}
		foreach (var item in ClientCore.smethod_751())
		{
			var (num, _) = item;
			if (string.Equals(item.Original, text, StringComparison.OrdinalIgnoreCase))
			{
				ClientCore.smethod_748(num);
			}
		}
		smethod_3757();
		return true;
	}

	public static void smethod_3752()
	{
		lock (@object)
		{
			dictionary_2.Clear();
		}
		ClientCore.smethod_750();
		smethod_3757();
	}

	public static bool smethod_3753(string P_0)
	{
		string text = Class841.smethod_3929(P_0);
		if (text.Length == 0)
		{
			return false;
		}
		lock (@object)
		{
			if (dictionary_2.ContainsKey(text))
			{
				return false;
			}
			dictionary_2[text] = StringDecryptor.Decode_0();
		}
		smethod_3757();
		return true;
	}

	public static bool smethod_3754(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		string key = Class841.smethod_3929(P_0);
		lock (@object)
		{
			return dictionary_2.ContainsKey(key);
		}
	}

	public static string? smethod_3755(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		string key = Class841.smethod_3929(P_0);
		lock (@object)
		{
			string value;
			return (dictionary_2.TryGetValue(key, out value) && value.Length > 0) ? value : null;
		}
	}

	internal static string smethod_3756()
	{
		lock (@object)
		{
			int num = 1;
			string text;
			while (true)
			{
				text = StringDecryptor.Decode_1887() + num;
				if (!dictionary_2.Values.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
				{
					break;
				}
				num++;
			}
			return text;
		}
	}

	internal static void smethod_3757()
	{
		JsonArray jsonArray = new JsonArray();
		foreach (Class794 item in smethod_3749())
		{
			jsonArray.Add(new JsonObject
			{
				[StringDecryptor.Decode_328()] = item.method_2023(),
				[StringDecryptor.Decode_329()] = item.method_2025()
			});
		}
		Class7.smethod_1().method_20(StringDecryptor.Decode_175(), StringDecryptor.Decode_223(), jsonArray);
		action?.Invoke();
	}

	internal static void smethod_3758()
	{
		JsonArray jsonArray = Class7.smethod_1().method_19(StringDecryptor.Decode_175(), StringDecryptor.Decode_223(), new JsonArray()) ?? new JsonArray();
		lock (@object)
		{
			dictionary_2.Clear();
			foreach (JsonNode item in jsonArray)
			{
				if (item is JsonObject jsonObject)
				{
					string text = Class841.smethod_3929(smethod_3759(jsonObject[StringDecryptor.Decode_328()]));
					string value = smethod_3759(jsonObject[StringDecryptor.Decode_329()]).Trim();
					if (text.Length > 0)
					{
						dictionary_2[text] = value;
					}
				}
			}
		}
		action?.Invoke();
	}

	internal static string smethod_3759(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return StringDecryptor.Decode_0();
		}
		return value;
	}

	public static void smethod_3760(bool P_0)
	{
		if (P_0 == @bool)
		{
			return;
		}
		@bool = P_0;
		if (P_0)
		{
			if (timer == null)
			{
				timer = new Timer(delegate
				{
					smethod_3763();
				}, null, 0, 250);
			}
		}
		else
		{
			timer?.Dispose();
			timer = null;
			ClientCore.smethod_750();
			lock (dictionary_2_0)
			{
				dictionary_2_0.Clear();
			}
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1986(), P_0);
	}

	internal static void smethod_3761()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1987());
		string text = NotificationState.smethod_4610(StringDecryptor.Decode_1988());
		if (!string.IsNullOrWhiteSpace(text) && !text.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1987(), text, smethod_3762));
		}
	}

	internal static void smethod_3762()
	{
		if (!@bool || !WindowManager.sproperty_12.method_2244() || ThreadWorker.sproperty_11.method_2210() || GuiOverlayManager.Instance.OverlayShown)
		{
			return;
		}
		try
		{
			string text;
			switch (Class841.smethod_3930(out text))
			{
			case Class841.Enum40.enum40:
				if (text != null)
				{
					bool flag;
					lock (@object)
					{
						flag = dictionary_2.ContainsKey(text);
					}
					if (flag)
					{
						smethod_3751(text);
						NotificationManager.ShowNotification(StringDecryptor.Decode_1989() + text + StringDecryptor.Decode_1990(), 2.5);
					}
					else
					{
						string text2 = smethod_3756();
						smethod_3750(text, text2);
						NotificationManager.ShowNotification(StringDecryptor.Decode_1989() + text + StringDecryptor.Decode_1991() + text2, 2.5);
					}
					return;
				}
				break;
			case Class841.Enum40.enum40_0:
				NotificationManager.ShowNotification(StringDecryptor.Decode_1992(), 2.0);
				return;
			}
			NotificationManager.ShowNotification(StringDecryptor.Decode_1993(), 2.0);
		}
		catch (Exception)
		{
		}
	}

	internal static void smethod_3763()
	{
		if (!@bool || Interlocked.Exchange(ref int_0, 1) == 1)
		{
			return;
		}
		try
		{
			long tickCount = Environment.TickCount64;
			foreach (var item in ClientCore.smethod_838().Entities)
			{
				if (item.Ptr == IntPtr.Zero || string.IsNullOrEmpty(item.Name))
				{
					continue;
				}
				string text = Class841.smethod_3929(item.Name);
				string value;
				lock (@object)
				{
					dictionary_2.TryGetValue(text, out value);
				}
				if (string.IsNullOrEmpty(value))
				{
					continue;
				}
				lock (dictionary_2_0)
				{
					dictionary_2_0[item.Ptr] = tickCount;
				}
				ClientCore.Enum4 @enum = ClientCore.smethod_747(item.Ptr, text, value);
				lock (hashSet_1_0)
				{
					HashSet<string> hashSet = hashSet_1_0;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_488());
					defaultInterpolatedStringHandler.AppendFormatted(item.Ptr);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_488());
					defaultInterpolatedStringHandler.AppendFormatted(@enum);
					hashSet.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (@enum == ClientCore.Enum4.enum4_1)
				{
					bool flag;
					lock (@object)
					{
						flag = hashSet_1.Add(text);
					}
					if (flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 2);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1994());
						defaultInterpolatedStringHandler.AppendFormatted(value);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1995());
						defaultInterpolatedStringHandler.AppendFormatted(text);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1996());
						NotificationManager.ShowNotification(defaultInterpolatedStringHandler.ToStringAndClear(), 4.0);
					}
				}
			}
			foreach (var (num, key) in ClientCore.smethod_751())
			{
				bool flag2;
				lock (@object)
				{
					flag2 = dictionary_2.TryGetValue(key, out string value2) && value2.Length > 0;
				}
				long num2;
				lock (dictionary_2_0)
				{
					num2 = (dictionary_2_0.TryGetValue(num, out var value3) ? value3 : 0);
				}
				if (!flag2)
				{
					ClientCore.smethod_748(num);
				}
				else if (tickCount - num2 > 5000)
				{
					ClientCore.smethod_749(num);
					lock (dictionary_2_0)
					{
						dictionary_2_0.Remove(num);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Interlocked.Exchange(ref int_0, 0);
		}
	}

	internal static string smethod_3764(ClientCore.Enum4 P_0)
	{
		return P_0 switch
		{
			ClientCore.Enum4.enum4 => StringDecryptor.Decode_1997(), 
			ClientCore.Enum4.enum4_0 => StringDecryptor.Decode_1998(), 
			ClientCore.Enum4.enum4_1 => StringDecryptor.Decode_1999(), 
			ClientCore.Enum4.enum4_2 => StringDecryptor.Decode_2000(), 
			_ => StringDecryptor.Decode_2001(), 
		};
	}

	internal static void smethod_3765()
	{
		foreach (var item in ClientCore.smethod_751())
		{
			ClientCore.smethod_749(item.Actor);
		}
		lock (dictionary_2_0)
		{
			dictionary_2_0.Clear();
		}
	}

	internal static void smethod_3766()
	{
		if (!bool_0)
		{
			bool_0 = true;
			smethod_3758();
		}
		smethod_3761();
		smethod_3760(NotificationState.smethod_4609(StringDecryptor.Decode_175()));
	}
}
