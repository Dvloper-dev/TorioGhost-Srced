using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns4;

namespace ns3;

internal static class VectorHelper
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class886
	{
		public static readonly Class886 class886 = new Class886();

		public static Action<string> action_1;

		public static RoutedEventHandler routedEventHandler;

		public static SizeChangedEventHandler sizeChangedEventHandler;

		internal void method_2163(string P_0)
		{
			if (!(P_0 != StringDecryptor.Decode_514()) || !(P_0 != StringDecryptor.Decode_2999()))
			{
				string language = ClientSettings.Instance.Language;
				if (!string.IsNullOrWhiteSpace(language))
				{
					smethod_4147(language);
				}
			}
		}

		internal void method_2164(object P_0, RoutedEventArgs P_1)
		{
			if (!(P_0 is TextBlock textBlock) || conditionalWeakTable_2_0.TryGetValue(textBlock, out object _))
			{
				return;
			}
			string text = textBlock.Text;
			if (text == null || text.Length <= 0)
			{
				return;
			}
			if (conditionalWeakTable_2.TryGetValue(textBlock, out string value2))
			{
				string text2 = smethod_4148(value2);
				if (textBlock.Text != text2)
				{
					textBlock.Text = text2;
				}
			}
			else
			{
				smethod_4155(textBlock);
			}
		}

		internal void method_2165(object P_0, SizeChangedEventArgs P_1)
		{
			if (P_0 is TextBlock textBlock)
			{
				smethod_4155(textBlock);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct380
	{
		public string @string;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct381
	{
		public string @string;

		public string CardId;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct382
	{
		public HashSet<DependencyObject> hashSet_1;

		public HashSet<string> hashSet_1_0;

		public Dictionary<string, string> dictionary_2;
	}

	public static readonly (string Code, string Name)[] array = new(string, string)[10]
	{
		(StringDecryptor.Decode_3000(), StringDecryptor.Decode_3010()),
		(StringDecryptor.Decode_3011(), StringDecryptor.Decode_3012()),
		(StringDecryptor.Decode_3005(), StringDecryptor.Decode_3013()),
		(StringDecryptor.Decode_2436(), StringDecryptor.Decode_3014()),
		(StringDecryptor.Decode_2433(), StringDecryptor.Decode_3015()),
		(StringDecryptor.Decode_3016(), StringDecryptor.Decode_3017()),
		(StringDecryptor.Decode_3018(), StringDecryptor.Decode_3019()),
		(StringDecryptor.Decode_3020(), StringDecryptor.Decode_3021()),
		(StringDecryptor.Decode_3022(), StringDecryptor.Decode_3023()),
		(StringDecryptor.Decode_3006(), StringDecryptor.Decode_3024())
	};

	internal static readonly object @object = new object();

	internal static string @string = StringDecryptor.Decode_3000();

	internal static Dictionary<string, string> dictionary_2 = new Dictionary<string, string>(StringComparer.Ordinal);

	internal static volatile bool @bool;

	[CompilerGenerated]
	internal static Action? action;

	internal static Dictionary<string, string> dictionary_2_0 = new Dictionary<string, string>(StringComparer.Ordinal);

	internal static readonly ConditionalWeakTable<TextBlock, string> conditionalWeakTable_2 = new ConditionalWeakTable<TextBlock, string>();

	internal static bool bool_0;

	internal static HashSet<string>? hashSet_1;

	internal static readonly ConditionalWeakTable<TextBlock, object> conditionalWeakTable_2_0 = new ConditionalWeakTable<TextBlock, object>();

	[SpecialName]
	public static string smethod_4142()
	{
		smethod_4143();
		lock (@object)
		{
			return @string;
		}
	}

	internal static void smethod_4143()
	{
		if (@bool)
		{
			return;
		}
		@bool = true;
		smethod_4146(ClientSettings.Instance.Language);
		ClientSettings.Instance.method_2563(delegate(string P_0)
		{
			if (!(P_0 != StringDecryptor.Decode_514()) || !(P_0 != StringDecryptor.Decode_2999()))
			{
				string language = ClientSettings.Instance.Language;
				if (!string.IsNullOrWhiteSpace(language))
				{
					smethod_4147(language);
				}
			}
		});
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4144(Action? P_0)
	{
		Action action = VectorHelper.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref VectorHelper.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4145(Action? P_0)
	{
		Action action = VectorHelper.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref VectorHelper.action, value, action2);
		}
		while ((object)action != action2);
	}

	public static void smethod_4146(string? P_0)
	{
		@bool = true;
		smethod_4152(string.IsNullOrWhiteSpace(P_0) ? smethod_4165() : smethod_4164(P_0), false);
	}

	public static void smethod_4147(string P_0)
	{
		string text = smethod_4164(P_0);
		if (!(text == smethod_4142()))
		{
			smethod_4152(text, true);
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_2999(), text);
		}
	}

	public static string smethod_4148(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return P_0;
		}
		smethod_4143();
		lock (@object)
		{
			if (dictionary_2.TryGetValue(P_0, out string value) && value.Length > 0)
			{
				return value;
			}
			string key;
			string text;
			string value2;
			return (smethod_4149(P_0, out key, out text) && dictionary_2.TryGetValue(key, out value2) && value2.Length > 0) ? (value2 + text) : P_0;
		}
	}

	internal static bool smethod_4149(string P_0, out string P_1, out string P_2)
	{
		P_1 = P_0;
		P_2 = StringDecryptor.Decode_0();
		int num = P_0.Length;
		if (num > 1 && P_0[num - 1] == ':')
		{
			num--;
		}
		int num2 = P_0.LastIndexOf(StringDecryptor.Decode_16(), num - 1, StringComparison.Ordinal);
		if (num2 > 0 && num >= 2 && P_0[num - 1] == ')')
		{
			string text = P_0.Substring(num2 + 2, num - num2 - 3);
			int length = text.Length;
			if (length > 0 && length <= 6 && !text.Contains(' '))
			{
				num = num2;
			}
		}
		if (num == P_0.Length || num <= 0)
		{
			return false;
		}
		P_1 = P_0.Substring(0, num).TrimEnd();
		P_2 = P_0.Substring(P_1.Length);
		return P_1.Length > 0;
	}

	internal static bool smethod_4150(string P_0)
	{
		lock (@object)
		{
			string key;
			string text;
			return dictionary_2.ContainsKey(P_0) || (smethod_4149(P_0, out key, out text) && dictionary_2.ContainsKey(key));
		}
	}

	public static string smethod_4151(string P_0)
	{
		(string, string)[] array = VectorHelper.array;
		for (int i = 0; i < array.Length; i++)
		{
			var (text, result) = array[i];
			if (text == P_0)
			{
				return result;
			}
		}
		return P_0;
	}

	internal static void smethod_4152(string P_0, bool P_1)
	{
		Dictionary<string, string> dictionary = ((P_0 == StringDecryptor.Decode_3000()) ? new Dictionary<string, string>(StringComparer.Ordinal) : smethod_4166(P_0));
		lock (@object)
		{
			dictionary_2_0 = dictionary_2;
			@string = P_0;
			dictionary_2 = dictionary;
		}
		if (P_1)
		{
			action?.Invoke();
		}
	}

	public static void smethod_4153(TextBlock P_0, string P_1)
	{
		conditionalWeakTable_2.AddOrUpdate(P_0, P_1);
	}

	public static void smethod_4154()
	{
		if (bool_0)
		{
			return;
		}
		bool_0 = true;
		EventManager.RegisterClassHandler(typeof(TextBlock), FrameworkElement.LoadedEvent, (RoutedEventHandler)delegate(object P_0, RoutedEventArgs P_1)
		{
			if (P_0 is TextBlock textBlock && !conditionalWeakTable_2_0.TryGetValue(textBlock, out object _))
			{
				string text = textBlock.Text;
				if (text != null && text.Length > 0)
				{
					if (conditionalWeakTable_2.TryGetValue(textBlock, out string value2))
					{
						string text2 = smethod_4148(value2);
						if (textBlock.Text != text2)
						{
							textBlock.Text = text2;
						}
					}
					else
					{
						smethod_4155(textBlock);
					}
				}
			}
		});
		EventManager.RegisterClassHandler(typeof(TextBlock), FrameworkElement.SizeChangedEvent, (SizeChangedEventHandler)delegate(object P_0, SizeChangedEventArgs P_1)
		{
			if (P_0 is TextBlock textBlock)
			{
				smethod_4155(textBlock);
			}
		});
	}

	internal static void smethod_4155(TextBlock P_0)
	{
		if (conditionalWeakTable_2_0.TryGetValue(P_0, out object _))
		{
			return;
		}
		string text = P_0.Text;
		if (text != null && text.Length > 0 && !(smethod_4142() == StringDecryptor.Decode_3000()) && !smethod_4157().Contains(text) && smethod_4150(text))
		{
			string text2 = smethod_4148(text);
			smethod_4153(P_0, text);
			if (P_0.Text != text2)
			{
				P_0.Text = text2;
			}
		}
	}

	internal static bool smethod_4156(string P_0)
	{
		lock (@object)
		{
			return dictionary_2.ContainsKey(P_0);
		}
	}

	[SpecialName]
	internal static HashSet<string> smethod_4157()
	{
		return hashSet_1 ?? (hashSet_1 = smethod_4158());
	}

	internal static HashSet<string> smethod_4158()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		try
		{
			ModuleInfo[] all = ModuleCatalog.All;
			foreach (ModuleInfo moduleInfo in all)
			{
				hashSet.Add(moduleInfo.Name);
				if (moduleInfo.Header != null)
				{
					hashSet.Add(moduleInfo.Header);
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3001(), 192, StringDecryptor.Decode_3002());
		}
		return hashSet;
	}

	public static void smethod_4159(TextBlock P_0)
	{
		conditionalWeakTable_2_0.AddOrUpdate(P_0, true);
	}

	public static void smethod_4160(DependencyObject P_0, string P_1)
	{
		Struct380 @struct = default(Struct380);
		@struct.@string = P_1;
		smethod_4167(P_0, ref @struct);
	}

	public static void smethod_4161(DependencyObject P_0, string P_1, string P_2)
	{
		Struct381 @struct = default(Struct381);
		@struct.@string = P_2;
		@struct.CardId = P_1;
		smethod_4168(P_0, ref @struct);
	}

	public static void smethod_4162(TextBlock P_0, string P_1)
	{
		P_0.Text = smethod_4148(P_1);
		smethod_4153(P_0, P_1);
	}

	public static void smethod_4163(DependencyObject P_0)
	{
		Struct382 @struct = default(Struct382);
		lock (@object)
		{
			@struct.dictionary_2 = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (var (value, text3) in dictionary_2_0)
			{
				if (text3.Length > 0)
				{
					@struct.dictionary_2.TryAdd(text3, value);
				}
			}
			@struct.hashSet_1_0 = new HashSet<string>(dictionary_2_0.Keys, StringComparer.Ordinal);
			@struct.hashSet_1_0.UnionWith(dictionary_2.Keys);
		}
		@struct.hashSet_1 = new HashSet<DependencyObject>();
		smethod_4169(P_0, ref @struct);
	}

	internal static string smethod_4164(string P_0)
	{
		(string, string)[] array = VectorHelper.array;
		for (int i = 0; i < array.Length; i++)
		{
			string item = array[i].Item1;
			if (string.Equals(item, P_0, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return StringDecryptor.Decode_3000();
	}

	internal static string smethod_4165()
	{
		try
		{
			string text = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
			return (text == StringDecryptor.Decode_3003()) ? StringDecryptor.Decode_3005() : ((!(text == StringDecryptor.Decode_3004())) ? smethod_4164(text) : StringDecryptor.Decode_3006());
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3001(), 295, StringDecryptor.Decode_3007());
			return StringDecryptor.Decode_3000();
		}
	}

	internal static Dictionary<string, string> smethod_4166(string P_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		try
		{
			string text = StringDecryptor.Decode_3008() + P_0 + StringDecryptor.Decode_3009();
			if (Array.IndexOf(Assembly.GetExecutingAssembly().GetManifestResourceNames(), text) < 0)
			{
				return dictionary;
			}
			using Stream utf8Json = Class1019.smethod_4722(text);
			using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json, new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			});
			foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
			{
				if (item.Value.ValueKind == JsonValueKind.String)
				{
					dictionary[item.Name] = item.Value.GetString() ?? StringDecryptor.Decode_0();
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	[CompilerGenerated]
	internal static void smethod_4167(DependencyObject P_0, ref Struct380 P_1)
	{
		if (P_0 is TextBlock textBlock && textBlock.Text == P_1.@string)
		{
			smethod_4159(textBlock);
		}
		foreach (object child in LogicalTreeHelper.GetChildren(P_0))
		{
			if (child is DependencyObject dependencyObject)
			{
				smethod_4167(dependencyObject, ref P_1);
			}
		}
	}

	[CompilerGenerated]
	internal static void smethod_4168(DependencyObject P_0, ref Struct381 P_1)
	{
		if (P_0 is TextBlock textBlock && textBlock.Text == P_1.@string)
		{
			smethod_4153(textBlock, P_1.CardId);
		}
		foreach (object child in LogicalTreeHelper.GetChildren(P_0))
		{
			if (child is DependencyObject dependencyObject)
			{
				smethod_4168(dependencyObject, ref P_1);
			}
		}
	}

	[CompilerGenerated]
	internal static void smethod_4169(DependencyObject P_0, ref Struct382 P_1)
	{
		if (!P_1.hashSet_1.Add(P_0))
		{
			return;
		}
		if (P_0 is TextBlock { Text: { Length: >0 } text } textBlock && !conditionalWeakTable_2_0.TryGetValue(textBlock, out object _))
		{
			string value2;
			string value3;
			string text2 = (conditionalWeakTable_2.TryGetValue(textBlock, out value2) ? value2 : (smethod_4157().Contains(text) ? null : ((P_1.hashSet_1_0.Contains(text) || smethod_4150(text)) ? text : (P_1.dictionary_2.TryGetValue(text, out value3) ? value3 : null))));
			if (text2 != null)
			{
				smethod_4153(textBlock, text2);
				textBlock.Text = smethod_4148(text2);
			}
		}
		foreach (object child in LogicalTreeHelper.GetChildren(P_0))
		{
			if (child is DependencyObject dependencyObject)
			{
				smethod_4169(dependencyObject, ref P_1);
			}
		}
		if (P_0 is Visual || P_0 is Visual3D)
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(P_0);
			for (int i = 0; i < childrenCount; i++)
			{
				smethod_4169(VisualTreeHelper.GetChild(P_0, i), ref P_1);
			}
		}
	}
}
