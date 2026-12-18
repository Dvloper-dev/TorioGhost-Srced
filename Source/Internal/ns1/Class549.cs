using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay;
using ns0;
using ns11;
using ns3;
using ns4;

namespace ns1;

internal static class Class549
{
	[CompilerGenerated]
	internal static class Class550
	{
		public static Func<string, string> func_2;

		public static Func<IReadOnlyDictionary<string, Rect>> func_1;

		public static EventHandler eventHandler;

		public static Action<bool> action_1;

		public static Action<string, bool> action_2;

		public static Action<string, string> action_2_0;

		public static Action<bool> action_1_0;

		public static Action action;

		public static Func<char, bool> func_2_0;

		public static Func<char, char> func_2_1;

		public static Func<char, bool> func_2_2;

		public static Action action_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class551
	{
		public static readonly Class551 class551 = new Class551();

		public static Func<bool> func_1;

		public static Func<Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static Func<string, string> func_2;

		public static Func<string, (string n, bool)> func_2_0;

		public static Func<IReadOnlyList<(string Name, bool Shown)>> func_1_2;

		public static Action<string, bool> action_2;

		public static Func<string, FrameworkElement> func_2_1;

		public static Action action;

		public static Action action_0;

		public static Action action_1;

		public static Action action_3;

		public static Action action_4;

		public static Action action_5;

		public static EventHandler eventHandler;

		public static EventHandler eventHandler_0;

		public static EventHandler eventHandler_1;

		public static Func<string, string> func_2_2;

		public static Func<string, bool> func_2_3;

		public static Func<string, string> func_2_4;

		public static Func<KeyValuePair<string, FrameworkElement>, double> func_2_5;

		public static Func<KeyValuePair<string, FrameworkElement>, FrameworkElement> func_2_6;

		internal void method_1453(string P_0)
		{
			if (P_0 != StringDecryptor.Decode_112())
			{
				return;
			}
			Dispatcher dispatcher = Application.Current?.Dispatcher;
			if (dispatcher != null)
			{
				if (dispatcher.CheckAccess())
				{
					smethod_2445();
				}
				else
				{
					dispatcher.BeginInvoke(new Action(smethod_2445));
				}
			}
		}

		internal bool method_1454()
		{
			return @bool;
		}

		internal Size method_1455()
		{
			return HudLayout.Rescaled(StringDecryptor.Decode_112(), size, double_0);
		}

		internal (HudAnchor Anchor, double X, double Y) method_1456()
		{
			return (Anchor: HudAnchor.TopRight, X: 10.0, Y: 10.0);
		}

		internal IReadOnlyList<(string Name, bool Shown)> method_1457()
		{
			return (from P_0 in ConcurrentQueue.smethod_4625().method_2470().Select(smethod_2486)
					.Distinct<string>(StringComparer.OrdinalIgnoreCase)
					.OrderBy<string, string>((string P_0) => P_0, StringComparer.OrdinalIgnoreCase)
				select (n: P_0, !smethod_2491(P_0))).ToList();
		}

		internal string method_1458(string P_0)
		{
			return P_0;
		}

		internal (string n, bool) method_1459(string P_0)
		{
			return (n: P_0, !smethod_2491(P_0));
		}

		internal void method_1460(string P_0, bool P_1)
		{
			smethod_2492(P_0, !P_1);
		}

		internal FrameworkElement method_1461(string P_0)
		{
			return smethod_2496(P_0, 0.0);
		}

		internal void method_1462()
		{
			Class553 @class = new Class553();
			if (!@bool || stackPanel == null)
			{
				return;
			}
			@class.hashSet_1 = smethod_2489().ToHashSet();
			foreach (string item in dictionary_2.Keys.Where(@class.method_1477).ToList())
			{
				smethod_2497(item);
			}
			foreach (string item2 in @class.hashSet_1)
			{
				if (!dictionary_2.ContainsKey(item2))
				{
					smethod_2495(item2, false);
				}
			}
			smethod_2498();
			smethod_2477();
		}

		internal void method_1463()
		{
			smethod_2471();
			smethod_2470();
		}

		internal void method_1464()
		{
			smethod_2471();
			smethod_2478();
			smethod_2483();
			smethod_2470();
			foreach (string item in smethod_2489())
			{
				smethod_2495(item, false);
			}
			smethod_2464();
			smethod_2498();
			smethod_2477();
			smethod_2468();
		}

		internal void method_1465()
		{
			smethod_2479();
			dictionary_2.Clear();
			stackPanel?.Children.Clear();
			canvas?.Children.Clear();
			window?.Hide();
		}

		internal void method_1466()
		{
			smethod_2479();
			dictionary_2.Clear();
			stackPanel?.Children.Clear();
			canvas?.Children.Clear();
			window?.Hide();
		}

		internal void method_1467()
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		}

		internal void method_1468(object? _, EventArgs P_1)
		{
			smethod_2473();
		}

		internal void method_1469(object? s, EventArgs P_1)
		{
			OverlayZOrder.Register((Window)s);
		}

		internal void method_1470(object? s, EventArgs P_1)
		{
			smethod_2472();
		}

		internal string method_1471(string P_0)
		{
			return char.ToUpperInvariant(P_0[0]) + P_0.Substring(1);
		}

		internal bool method_1472(string P_0)
		{
			return !smethod_2491(P_0);
		}

		internal string method_1473(string P_0)
		{
			return P_0;
		}

		internal double method_1474(KeyValuePair<string, FrameworkElement> P_0)
		{
			return smethod_2499(P_0.Key);
		}

		internal FrameworkElement method_1475(KeyValuePair<string, FrameworkElement> P_0)
		{
			return P_0.Value;
		}
	}

	[CompilerGenerated]
	internal sealed class Class552
	{
		public string @string;

		internal void method_1476()
		{
			if (dictionary_2.TryGetValue(@string, out FrameworkElement value) && value is Border { Child: Grid child } && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock && textBlock.Inlines.Count == 2 && textBlock.Inlines.LastInline is Run run)
			{
				run.Foreground = smethod_2455(@string, run.Text?.Trim() ?? StringDecryptor.Decode_0());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class553
	{
		public HashSet<string> hashSet_1;

		internal bool method_1477(string P_0)
		{
			return !hashSet_1.Contains(P_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class554
	{
		public string @string;

		public string CardId;

		internal void method_1478()
		{
			if (dictionary_2.TryGetValue(@string, out FrameworkElement value) && value is Border { Child: Grid child } && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock && textBlock.Inlines.Count == 2 && textBlock.Inlines.LastInline is Run run)
			{
				run.Text = (string.IsNullOrEmpty(CardId) ? StringDecryptor.Decode_0() : (StringDecryptor.Decode_73() + CardId));
				run.Foreground = smethod_2455(@string, CardId?.Trim() ?? StringDecryptor.Decode_0());
			}
			smethod_2498();
		}
	}

	[CompilerGenerated]
	internal sealed class Class555
	{
		public string @string;

		internal bool method_1479(string P_0)
		{
			return string.Equals(smethod_2486(P_0), @string, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class556
	{
		public bool @bool;

		public string @string;

		internal void method_1480()
		{
			if (@bool && !smethod_2491(@string))
			{
				smethod_2495(@string);
			}
			else
			{
				smethod_2497(@string);
			}
			smethod_2498();
		}
	}

	[CompilerGenerated]
	internal sealed class Class557
	{
		public FrameworkElement frameworkElement;

		internal void method_1481(object? s, EventArgs P_1)
		{
			stackPanel.Children.Remove(frameworkElement);
			smethod_2498();
		}
	}

	internal static Window? window;

	internal static StackPanel? stackPanel;

	internal static Canvas? canvas;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static DispatcherTimer? dispatcherTimer;

	internal static string @string;

	internal const double @double = 18.0;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static bool bool_4;

	internal static bool bool_5;

	public const string CardId = "arraylist";

	internal static Size size;

	internal static double double_0;

	internal static int @int;

	internal static bool bool_6;

	internal static double double_1;

	internal static double double_2;

	internal const double double_3 = 16.0;

	internal static readonly Dictionary<string, FrameworkElement> dictionary_2;

	internal static readonly ConcurrentDictionary<string, Color> concurrentDictionary_2;

	internal static bool bool_7;

	internal static readonly Dictionary<string, string> dictionary_2_0;

	internal static readonly HashSet<string> hashSet_1;

	internal static bool bool_8;

	[SpecialName]
	public static bool smethod_2444()
	{
		return @bool;
	}

	static Class549()
	{
		@string = StringDecryptor.Decode_1322();
		bool_2 = false;
		bool_3 = false;
		bool_4 = false;
		bool_5 = false;
		size = new Size(160.0, 120.0);
		double_0 = 1.0;
		@int = 2;
		dictionary_2 = new Dictionary<string, FrameworkElement>();
		concurrentDictionary_2 = new ConcurrentDictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
		dictionary_2_0 = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			[StringDecryptor.Decode_117()] = StringDecryptor.Decode_1328(),
			[StringDecryptor.Decode_1055()] = StringDecryptor.Decode_1147(),
			[StringDecryptor.Decode_1329()] = StringDecryptor.Decode_797(),
			[StringDecryptor.Decode_109()] = StringDecryptor.Decode_1330(),
			[StringDecryptor.Decode_103()] = StringDecryptor.Decode_1331(),
			[StringDecryptor.Decode_1332()] = StringDecryptor.Decode_1333()
		};
		hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HudLayout.Changed += delegate(string P_0)
		{
			if (!(P_0 != StringDecryptor.Decode_112()))
			{
				Dispatcher dispatcher = Application.Current?.Dispatcher;
				if (dispatcher != null)
				{
					if (dispatcher.CheckAccess())
					{
						smethod_2445();
					}
					else
					{
						dispatcher.BeginInvoke(new Action(smethod_2445));
					}
				}
			}
		};
	}

	internal static void smethod_2445()
	{
		smethod_2470();
		if (stackPanel != null)
		{
			Window? obj = window;
			if (obj != null && obj.IsVisible)
			{
				stackPanel.UpdateLayout();
				smethod_2474();
			}
		}
	}

	public static void smethod_2446()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_112(),
			Name = StringDecryptor.Decode_1334(),
			IsEnabled = () => @bool,
			GetSize = () => HudLayout.Rescaled(StringDecryptor.Decode_112(), size, double_0),
			GetDefault = () => (Anchor: HudAnchor.TopRight, X: 10.0, Y: 10.0),
			EdgeRowsOnly = true,
			DrawsInEditor = true,
			GetItems = () => (from P_0 in ConcurrentQueue.smethod_4625().method_2470().Select(smethod_2486)
					.Distinct<string>(StringComparer.OrdinalIgnoreCase)
					.OrderBy<string, string>((string P_0) => P_0, StringComparer.OrdinalIgnoreCase)
				select (n: P_0, !smethod_2491(P_0))).ToList(),
			SetItemShown = delegate(string P_0, bool P_1)
			{
				smethod_2492(P_0, !P_1);
			},
			GetItemRects = smethod_2447,
			MakeItemRow = (string P_0) => smethod_2496(P_0, 0.0)
		});
	}

	internal static IReadOnlyDictionary<string, Rect> smethod_2447()
	{
		Dictionary<string, Rect> dictionary = new Dictionary<string, Rect>(StringComparer.OrdinalIgnoreCase);
		Window? obj = window;
		if (obj == null || !obj.IsVisible || !(window.Content is Visual ancestor))
		{
			return dictionary;
		}
		foreach (var (key, frameworkElement2) in dictionary_2)
		{
			if (!(frameworkElement2.ActualWidth <= 0.0) && frameworkElement2.IsDescendantOf(ancestor))
			{
				Rect value = frameworkElement2.TransformToAncestor(ancestor).TransformBounds(new Rect(0.0, 0.0, frameworkElement2.ActualWidth, frameworkElement2.ActualHeight));
				value.Offset(double_1, double_2);
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	[SpecialName]
	internal static double smethod_2448()
	{
		return (@int == 0) ? (-200) : 200;
	}

	internal static void smethod_2449(Border P_0)
	{
		HorizontalAlignment horizontalAlignment = (P_0.HorizontalAlignment = @int switch
		{
			0 => HorizontalAlignment.Left, 
			1 => HorizontalAlignment.Center, 
			_ => HorizontalAlignment.Right, 
		});
		P_0.Margin = new Thickness(0.0, 0.0, 0.0, 2.0);
		P_0.BorderThickness = ((@int == 0) ? new Thickness(3.0, 0.0, 0.0, 0.0) : new Thickness(0.0, 0.0, 3.0, 0.0));
		P_0.CornerRadius = ((@int == 0) ? new CornerRadius(0.0, 3.0, 3.0, 0.0) : new CornerRadius(3.0, 0.0, 0.0, 3.0));
		if (P_0.Child is Grid grid && grid.Children.Count > 0 && grid.Children[0] is TextBlock textBlock)
		{
			textBlock.HorizontalAlignment = horizontalAlignment;
			textBlock.Padding = ((@int == 0) ? new Thickness(8.0, 2.0, 6.0, 2.0) : new Thickness(6.0, 2.0, 8.0, 2.0));
		}
	}

	internal static void smethod_2450(FrameworkElement P_0, double P_1)
	{
		if (!(P_0.LayoutTransform is ScaleTransform scaleTransform) || !(Math.Abs(scaleTransform.ScaleX - P_1) < 0.001))
		{
			P_0.LayoutTransform = ((Math.Abs(P_1 - 1.0) < 0.001) ? Transform.Identity : new ScaleTransform(P_1, P_1));
		}
	}

	internal static Point smethod_2451(double P_0, double P_1)
	{
		if (stackPanel == null)
		{
			return default(Point);
		}
		HudAnchor item = HudLayout.Get(StringDecryptor.Decode_112()).Anchor;
		int num = (int)item % 3;
		bool flag = (int)item / 3 == 2;
		if (num != @int || flag != bool_6)
		{
			@int = default!;
			bool_6 = default!;
			foreach (object child in stackPanel.Children)
			{
				if (child is Border border)
				{
					smethod_2449(border);
				}
			}
			smethod_2498();
		}
		smethod_2450(stackPanel, HudLayout.GetScale(StringDecryptor.Decode_112()));
		stackPanel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Thickness margin = stackPanel.Margin;
		Size size = new Size(Math.Ceiling(Math.Max(0.0, stackPanel.DesiredSize.Width - margin.Left - margin.Right)), Math.Ceiling(Math.Max(0.0, stackPanel.DesiredSize.Height - margin.Top - margin.Bottom)));
		if (size.Width > 0.0 && size.Height > 0.0 && (Math.Abs(size.Width - Class549.size.Width) > 1.0 || Math.Abs(size.Height - Class549.size.Height) > 1.0))
		{
			Class549.size = size;
		}
		double_0 = HudLayout.GetScale(StringDecryptor.Decode_112());
		Point point = HudLayout.TopLeft(StringDecryptor.Decode_112(), P_0, P_1, Class549.size);
		return new Point(Math.Round(point.X), Math.Round(point.Y));
	}

	[SpecialName]
	public static bool smethod_2452()
	{
		return bool_3;
	}

	[SpecialName]
	public static void smethod_2453(bool P_0)
	{
		bool_3 = P_0;
		smethod_2464();
	}

	public static void smethod_2454(string P_0, Color? P_1)
	{
		string @string = smethod_2486(P_0);
		if (P_1.HasValue)
		{
			Color valueOrDefault = P_1.GetValueOrDefault();
			concurrentDictionary_2[@string] = valueOrDefault;
		}
		else
		{
			concurrentDictionary_2.TryRemove(@string, out var _);
		}
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			if (dictionary_2.TryGetValue(@string, out FrameworkElement value2) && value2 is Border { Child: Grid child } && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock && textBlock.Inlines.Count == 2 && textBlock.Inlines.LastInline is Run run)
			{
				run.Foreground = smethod_2455(@string, run.Text?.Trim() ?? StringDecryptor.Decode_0());
			}
		});
	}

	internal static Brush smethod_2455(string P_0, string P_1)
	{
		if (concurrentDictionary_2.TryGetValue(P_0, out var value))
		{
			return new SolidColorBrush(value);
		}
		if (P_0 == StringDecryptor.Decode_1227() || P_1.Equals(StringDecryptor.Decode_1229(), StringComparison.OrdinalIgnoreCase) || P_1.Equals(StringDecryptor.Decode_1228(), StringComparison.OrdinalIgnoreCase) || P_1.Equals(StringDecryptor.Decode_1230(), StringComparison.OrdinalIgnoreCase))
		{
			return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 68, 68));
		}
		return new SolidColorBrush(Color.FromRgb(160, 160, 160));
	}

	public static void smethod_2456(bool P_0, string P_1, bool P_2 = false, bool P_3 = false, bool P_4 = false, bool P_5 = false)
	{
		smethod_2446();
		@string = P_1;
		bool_2 = P_2;
		bool_3 = P_3;
		bool_5 = P_4;
		bool_4 = P_5;
		if (P_0)
		{
			smethod_2459();
			smethod_2457();
		}
		else
		{
			smethod_2460();
		}
		smethod_2464();
	}

	public static void smethod_2457()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			Class553 @class = new Class553();
			if (@bool && stackPanel != null)
			{
				@class.hashSet_1 = smethod_2489().ToHashSet();
				foreach (string item in dictionary_2.Keys.Where(@class.method_1477).ToList())
				{
					smethod_2497(item);
				}
				foreach (string item2 in @class.hashSet_1)
				{
					if (!dictionary_2.ContainsKey(item2))
					{
						smethod_2495(item2, false);
					}
				}
				smethod_2498();
				smethod_2477();
			}
		}, DispatcherPriority.Send);
	}

	public static void smethod_2458()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_2471();
			smethod_2470();
		}, DispatcherPriority.ApplicationIdle);
	}

	public static void smethod_2459()
	{
		if (@bool)
		{
			smethod_2457();
			return;
		}
		@bool = true;
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_2471();
			smethod_2478();
			smethod_2483();
			smethod_2470();
			foreach (string item in smethod_2489())
			{
				smethod_2495(item, false);
			}
			smethod_2464();
			smethod_2498();
			smethod_2477();
			smethod_2468();
		}, DispatcherPriority.Send);
	}

	public static void smethod_2460()
	{
		if (@bool)
		{
			@bool = false;
			smethod_2469();
			(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
			{
				smethod_2479();
				dictionary_2.Clear();
				stackPanel?.Children.Clear();
				canvas?.Children.Clear();
				window?.Hide();
			}, DispatcherPriority.Send);
		}
	}

	public static void smethod_2461()
	{
		@bool = false;
		smethod_2469();
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			smethod_2479();
			dictionary_2.Clear();
			stackPanel?.Children.Clear();
			canvas?.Children.Clear();
			window?.Hide();
			return;
		}
		dispatcher.Invoke(delegate
		{
			smethod_2479();
			dictionary_2.Clear();
			stackPanel?.Children.Clear();
			canvas?.Children.Clear();
			window?.Hide();
		});
	}

	[SpecialName]
	public static nint smethod_2462()
	{
		if (window == null)
		{
			return IntPtr.Zero;
		}
		return new WindowInteropHelper(window).Handle;
	}

	internal static double smethod_2463()
	{
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		double num = (double)WindowManager.sproperty_12.method_2252().DpiY / 96.0;
		double screenH = ((!tuple.HasValue || tuple.Value.Item4 < 200) ? SystemParameters.PrimaryScreenHeight : ((double)tuple.Value.Item4 / num));
		double num2 = HudLayout.ResScale(screenH);
		return 18.0 * num2;
	}

	internal static void smethod_2464()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || stackPanel == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			smethod_2501();
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			if (stackPanel != null)
			{
				foreach (object child2 in stackPanel.Children)
				{
					if (child2 is Border { Child: Grid child } border && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock)
					{
						smethod_2465(textBlock);
						smethod_2466(border);
						smethod_2449(border);
					}
				}
				smethod_2498();
			}
		});
	}

	internal static void smethod_2465(TextBlock P_0)
	{
		string uriString = StringDecryptor.Decode_380();
		string text = StringDecryptor.Decode_1335();
		string text2 = StringDecryptor.Decode_1336();
		string text3 = (@string ?? StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0());
		if (text3.Contains(StringDecryptor.Decode_1337(), StringComparison.OrdinalIgnoreCase) || text3.Equals(StringDecryptor.Decode_1338(), StringComparison.OrdinalIgnoreCase))
		{
			text = StringDecryptor.Decode_1338();
			text2 = StringDecryptor.Decode_1339();
		}
		else if (text3.Contains(StringDecryptor.Decode_1340(), StringComparison.OrdinalIgnoreCase))
		{
			text = StringDecryptor.Decode_1341();
			text2 = StringDecryptor.Decode_1342();
		}
		else if (text3.Contains(StringDecryptor.Decode_1343(), StringComparison.OrdinalIgnoreCase))
		{
			text = StringDecryptor.Decode_1322();
			text2 = StringDecryptor.Decode_1344();
		}
		P_0.FontFamily = new FontFamily(new Uri(uriString), StringDecryptor.Decode_1345() + text2 + StringDecryptor.Decode_484() + text);
		P_0.FontSize = smethod_2463();
	}

	internal static void smethod_2466(Border P_0, int P_1 = 0)
	{
		Color color = (bool_3 ? Class914.smethod_4222((double)((Environment.TickCount64 + P_1 * 150) % 4000) / 4000.0, 0.9, 0.6) : ((!bool_4) ? Class259.smethod_1407(Class558.smethod_2502().property_272) : Class259.smethod_1409((double)P_1 * 0.07, Class558.smethod_2502().property_272)));
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		if (solidColorBrush.CanFreeze)
		{
			solidColorBrush.Freeze();
		}
		if (P_0.Child is Grid grid && grid.Children.Count > 0 && grid.Children[0] is TextBlock textBlock)
		{
			Run run = textBlock.Inlines.FirstInline as Run;
			if (run != null)
			{
				run.Foreground = solidColorBrush;
			}
			if (textBlock.Inlines.LastInline is Run run2 && run2 != run)
			{
				run2.Foreground = smethod_2455(run?.Text ?? StringDecryptor.Decode_0(), run2.Text?.Trim() ?? StringDecryptor.Decode_0());
			}
			if (bool_2)
			{
				DropShadowEffect effect = new DropShadowEffect
				{
					Color = solidColorBrush.Color,
					BlurRadius = 10.0,
					ShadowDepth = 0.0,
					Opacity = 0.8
				};
				textBlock.Effect = effect;
			}
			else
			{
				textBlock.Effect = null;
			}
		}
		P_0.BorderBrush = solidColorBrush;
	}

	public static void smethod_2467()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		});
	}

	internal static void smethod_2468()
	{
		if (dispatcherTimer != null)
		{
			return;
		}
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null)
		{
			dispatcherTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(80L, 0L), DispatcherPriority.Input, delegate
			{
				smethod_2473();
			}, dispatcher);
			dispatcherTimer.Start();
		}
	}

	internal static void smethod_2469()
	{
		dispatcherTimer?.Stop();
		dispatcherTimer = null;
	}

	internal static void smethod_2470()
	{
		if (window == null)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
		double num = (double)tuple2.DpiX / 96.0;
		double num2 = (double)tuple2.DpiY / 96.0;
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return;
		}
		double num3 = (double)tuple.Value.Item3 / num;
		double num4 = (double)tuple.Value.Item4 / num2;
		double num5 = (double)tuple.Value.Item1 / num;
		double num6 = (double)tuple.Value.Item2 / num2;
		Point point = smethod_2451(num3, num4);
		double num7 = Math.Abs(smethod_2448()) * HudLayout.GetScale(StringDecryptor.Decode_112());
		double num8 = 0.0;
		double num9 = 0.0;
		double a = point.X + size.Width + 16.0 + ((@int != 0) ? num7 : 0.0);
		double a2 = point.Y + size.Height + 16.0;
		a = Math.Clamp(Math.Ceiling(a), 1.0, num3);
		a2 = Math.Clamp(Math.Ceiling(a2), 1.0, num4);
		if (HudEditor.IsOpen)
		{
			a = num3;
			a2 = num4;
		}
		double num10 = num5 + num8;
		double num11 = num6 + num9;
		double num12 = a - num8;
		double num13 = a2 - num9;
		double_1 = num8;
		double_2 = num9;
		if (Math.Abs(window.Left - num10) > 0.5 || Math.Abs(window.Top - num11) > 0.5 || Math.Abs(window.Width - num12) > 0.5 || Math.Abs(window.Height - num13) > 0.5)
		{
			window.Left = num10;
			window.Top = num11;
			window.Width = num12;
			window.Height = num13;
		}
		if (stackPanel != null)
		{
			Thickness margin = stackPanel.Margin;
			if (Math.Abs(margin.Left - (point.X - num8)) >= 1.0 || Math.Abs(margin.Top - (point.Y - num9)) >= 1.0)
			{
				stackPanel.Margin = new Thickness(point.X - num8, point.Y - num9, 0.0, 0.0);
				stackPanel.UpdateLayout();
			}
		}
	}

	internal static void smethod_2471()
	{
		if (window == null)
		{
			stackPanel = new StackPanel
			{
				Orientation = Orientation.Vertical,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Top,
				IsHitTestVisible = false
			};
			Grid grid = new Grid
			{
				Background = Brushes.Transparent,
				IsHitTestVisible = false
			};
			grid.Children.Add(stackPanel);
			canvas = new Canvas
			{
				IsHitTestVisible = false
			};
			CompositionTarget.Rendering += smethod_2475;
			grid.Children.Add(canvas);
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
			double num = (double)tuple2.DpiX / 96.0;
			double num2 = (double)tuple2.DpiY / 96.0;
			double left = 0.0;
			double top = 0.0;
			double width = 800.0;
			double height = 600.0;
			if (tuple.HasValue && tuple.Value.Item3 >= 200 && tuple.Value.Item4 >= 200)
			{
				left = (double)tuple.Value.Item1 / num;
				top = (double)tuple.Value.Item2 / num2;
				width = (double)tuple.Value.Item3 / num;
				height = (double)tuple.Value.Item4 / num2;
			}
			window = new Window
			{
				WindowStyle = WindowStyle.None,
				AllowsTransparency = true,
				WindowStartupLocation = WindowStartupLocation.Manual,
				Left = left,
				Top = top,
				Width = width,
				Height = height,
				Background = Brushes.Transparent,
				Topmost = true,
				ShowInTaskbar = false,
				ShowActivated = false,
				ResizeMode = ResizeMode.NoResize,
				Content = grid,
				Focusable = false,
				Opacity = 1.0,
				UseLayoutRounding = true,
				IsHitTestVisible = false
			};
			window.SourceInitialized += delegate(object? s, EventArgs P_1)
			{
				OverlayZOrder.Register((Window)s);
			};
			window.SourceInitialized += delegate
			{
				smethod_2472();
			};
			smethod_2470();
		}
	}

	internal static void smethod_2472()
	{
		if (window != null)
		{
			OverlayHelper.ConfigureClickThroughOverlay(window);
		}
	}

	internal static void smethod_2473()
	{
		if (!@bool || window == null || stackPanel == null || !window.IsVisible)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return;
		}
		smethod_2470();
		double num = smethod_2463();
		bool flag = false;
		foreach (object child2 in stackPanel.Children)
		{
			if (child2 is Border { Child: Grid child } && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock && Math.Abs(textBlock.FontSize - num) > 0.5)
			{
				textBlock.FontSize = default!;
				flag = true;
			}
		}
		if (flag)
		{
			smethod_2498();
		}
		if (bool_3 || bool_4)
		{
			int num2 = 0;
			foreach (object child3 in stackPanel.Children)
			{
				if (child3 is Border border2)
				{
					smethod_2466(border2, num2++);
				}
			}
		}
		smethod_2474();
	}

	internal static void smethod_2474()
	{
		if (canvas == null || stackPanel == null)
		{
			return;
		}
		canvas.Children.Clear();
		if (!bool_5 || !(canvas.Parent is Visual ancestor))
		{
			return;
		}
		List<(Rect, Brush, double)> list = new List<(Rect, Brush, double)>();
		foreach (object child in stackPanel.Children)
		{
			if (child is Border { ActualWidth: 0 } border && border.IsDescendantOf(ancestor))
			{
				Rect item = border.TransformToAncestor(ancestor).TransformBounds(new Rect(0.0, 0.0, border.ActualWidth, border.ActualHeight));
				double num = Math.Max(border.BorderThickness.Left, border.BorderThickness.Right);
				list.Add((item, border.BorderBrush, num * item.Width / border.ActualWidth));
			}
		}
		if (list.Count < 2)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			var (rect, brush, num2) = list[i];
			if (!(num2 <= 0.0))
			{
				double num3 = ((@int == 0) ? rect.Left : (rect.Right - num2));
				double val = ((i + 1 < list.Count) ? list[i + 1].Item1.Top : rect.Bottom);
				double num4 = Math.Floor(Math.Min(rect.Top, val));
				double num5 = Math.Ceiling(Math.Max(rect.Top, val));
				smethod_2476(Math.Floor(num3), Math.Ceiling(num3 + num2), num4, num5 - num4, brush);
			}
		}
	}

	internal static void smethod_2475(object? sender, EventArgs P_1)
	{
		if (!@bool || !bool_5 || stackPanel == null)
		{
			return;
		}
		Window? obj = window;
		if (obj == null || !obj.IsVisible)
		{
			return;
		}
		bool flag = false;
		foreach (object child in stackPanel.Children)
		{
			if (child is Border { RenderTransform: TranslateTransform { X: not 0.0 } })
			{
				flag = true;
				break;
			}
		}
		if (flag || bool_7)
		{
			smethod_2474();
		}
		bool_7 = default!;
	}

	internal static void smethod_2476(double P_0, double P_1, double P_2, double P_3, Brush? P_4)
	{
		if (canvas != null && !(P_1 - P_0 < 1.0) && P_3 > 0.0)
		{
			Rectangle element = new Rectangle
			{
				Width = P_1 - P_0,
				Height = P_3,
				Fill = P_4
			};
			Canvas.SetLeft(element, P_0);
			Canvas.SetTop(element, P_2);
			canvas.Children.Add(element);
		}
	}

	internal static void smethod_2477()
	{
		if (window == null)
		{
			return;
		}
		bool num = @bool && GuiOverlayManager.Instance.IsMainScreenActive && bool_1;
		bool isVisible = window.IsVisible;
		if (num)
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue && tuple.Value.Item3 >= 200 && tuple.Value.Item4 >= 200)
			{
				smethod_2470();
				smethod_2464();
				window.Show();
				smethod_2472();
				GuiOverlayManager.Instance.PlaceHudWindow(new WindowInteropHelper(window).Handle, overBackdrop: true);
				if (!isVisible)
				{
					GuiOverlayManager.Instance.RefreshZOrder();
				}
			}
			else if (window.IsVisible)
			{
				window.Hide();
			}
		}
		else if (window.IsVisible)
		{
			window.Hide();
		}
	}

	internal static void smethod_2478()
	{
		if (!bool_0)
		{
			WindowManager.sproperty_12.method_2240(smethod_2482);
			ConcurrentQueue.smethod_4625().method_2460(smethod_2494);
			ConcurrentQueue.smethod_4625().method_2462(smethod_2480);
			GuiOverlayManager.Instance.MainScreenStateChanged += smethod_2481;
			HudEditor.OpenChanged += smethod_2481;
			bool_0 = true;
		}
	}

	internal static void smethod_2479()
	{
		if (bool_0)
		{
			WindowManager.sproperty_12.method_2241(smethod_2482);
			ConcurrentQueue.smethod_4625().method_2461(smethod_2494);
			ConcurrentQueue.smethod_4625().method_2463(smethod_2480);
			GuiOverlayManager.Instance.MainScreenStateChanged -= smethod_2481;
			HudEditor.OpenChanged -= smethod_2481;
			bool_0 = false;
		}
	}

	internal static void smethod_2480(string P_0, string P_1)
	{
		if (!@bool)
		{
			return;
		}
		P_0 = smethod_2486(P_0);
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			if (dictionary_2.TryGetValue(P_0, out FrameworkElement value) && value is Border { Child: Grid child } && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock && textBlock.Inlines.Count == 2 && textBlock.Inlines.LastInline is Run run)
			{
				run.Text = (string.IsNullOrEmpty(P_1) ? StringDecryptor.Decode_0() : (StringDecryptor.Decode_73() + P_1));
				run.Foreground = smethod_2455(P_0, P_1?.Trim() ?? StringDecryptor.Decode_0());
			}
			smethod_2498();
		});
	}

	internal static void smethod_2481(bool P_0)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null)
		{
			if (dispatcher.CheckAccess())
			{
				smethod_2477();
			}
			else
			{
				dispatcher.BeginInvoke(new Action(smethod_2477), DispatcherPriority.Render);
			}
		}
	}

	internal static void smethod_2482(bool P_0)
	{
		bool_1 = P_0;
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null)
		{
			if (dispatcher.CheckAccess())
			{
				smethod_2477();
			}
			else
			{
				dispatcher.BeginInvoke(new Action(smethod_2477), DispatcherPriority.Render);
			}
		}
	}

	internal static void smethod_2483()
	{
		bool_1 = WindowManager.sproperty_12.method_2244();
	}

	internal static string smethod_2484(string P_0)
	{
		return new string(P_0.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}

	internal static bool smethod_2485(string P_0)
	{
		if (!P_0.Contains('_'))
		{
			return P_0.Any(char.IsUpper);
		}
		return false;
	}

	internal static string smethod_2486(string P_0)
	{
		string text = smethod_2484(P_0);
		if (dictionary_2_0.TryGetValue(text, out string value))
		{
			return value;
		}
		foreach (Interface16 item in ConcurrentQueue.smethod_4625().method_2467())
		{
			if (smethod_2485(item.method_2361()) && smethod_2484(item.method_2361()) == text)
			{
				return item.method_2361();
			}
		}
		if (smethod_2485(P_0))
		{
			return P_0;
		}
		foreach (string item2 in ConcurrentQueue.smethod_4625().method_2469())
		{
			if (smethod_2485(item2) && smethod_2484(item2) == text)
			{
				return item2;
			}
		}
		return string.Concat(from text2 in P_0.Split('_', 32, StringSplitOptions.RemoveEmptyEntries)
			select char.ToUpperInvariant(text2[0]) + text2.Substring(1));
	}

	internal static bool smethod_2487(string P_0)
	{
		return ConcurrentQueue.smethod_4625().method_2470().Any((string text) => string.Equals(smethod_2486(text), P_0, StringComparison.OrdinalIgnoreCase));
	}

	internal static string smethod_2488(string P_0)
	{
		string text = ConcurrentQueue.smethod_4625().method_2474(P_0);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		foreach (string item in ConcurrentQueue.smethod_4625().method_2470())
		{
			if (string.Equals(smethod_2486(item), P_0, StringComparison.OrdinalIgnoreCase))
			{
				text = ConcurrentQueue.smethod_4625().method_2474(item);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		return string.Empty;
	}

	internal static IEnumerable<string> smethod_2489()
	{
		return (from P_0 in ConcurrentQueue.smethod_4625().method_2470().Select(smethod_2486)
			where !smethod_2491(P_0)
			select P_0).Distinct<string>(StringComparer.OrdinalIgnoreCase);
	}

	internal static void smethod_2490()
	{
		if (!bool_8)
		{
			bool_8 = true;
			string[] array = (Class7.smethod_1().method_42(StringDecryptor.Decode_113(), StringDecryptor.Decode_1346(), StringDecryptor.Decode_0()) ?? StringDecryptor.Decode_0()).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			foreach (string item in array)
			{
				hashSet_1.Add(item);
			}
		}
	}

	public static bool smethod_2491(string P_0)
	{
		smethod_2490();
		return hashSet_1.Contains(P_0);
	}

	public static void smethod_2492(string P_0, bool P_1)
	{
		smethod_2490();
		if (P_1 ? hashSet_1.Add(P_0) : hashSet_1.Remove(P_0))
		{
			Class7.smethod_1().method_46(StringDecryptor.Decode_113(), StringDecryptor.Decode_1346(), string.Join(StringDecryptor.Decode_504(), hashSet_1.OrderBy<string, string>((string result) => result, StringComparer.OrdinalIgnoreCase)));
			smethod_2457();
		}
	}

	public static void smethod_2493()
	{
		hashSet_1.Clear();
		bool_8 = false;
		smethod_2457();
	}

	internal static void smethod_2494(string P_0, bool P_1)
	{
		if (!@bool)
		{
			return;
		}
		P_0 = smethod_2486(P_0);
		P_1 = smethod_2487(P_0);
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			if (P_1 && !smethod_2491(P_0))
			{
				smethod_2495(P_0);
			}
			else
			{
				smethod_2497(P_0);
			}
			smethod_2498();
		});
	}

	internal static void smethod_2495(string P_0, bool P_1 = true)
	{
		if (stackPanel != null && !dictionary_2.ContainsKey(P_0))
		{
			Border border = smethod_2496(P_0, P_1 ? smethod_2448() : 0.0);
			dictionary_2[P_0] = border;
			stackPanel.Children.Add(border);
			if (P_1)
			{
				DoubleAnimation animation = new DoubleAnimation
				{
					From = smethod_2448(),
					To = 0.0,
					Duration = TimeSpan.FromMilliseconds(300L, 0L),
					EasingFunction = new QuarticEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				border.RenderTransform.BeginAnimation(TranslateTransform.XProperty, animation);
			}
		}
	}

	internal static Border smethod_2496(string P_0, double P_1)
	{
		TextBlock textBlock = new TextBlock
		{
			Padding = new Thickness(6.0, 2.0, 8.0, 2.0),
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.Inlines.Add(new Run
		{
			Text = P_0
		});
		string text = smethod_2488(P_0);
		textBlock.Inlines.Add(new Run
		{
			Text = (string.IsNullOrEmpty(text) ? StringDecryptor.Decode_0() : (StringDecryptor.Decode_73() + text))
		});
		smethod_2465(textBlock);
		Border obj = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(140, 20, 20, 20)),
			RenderTransform = new TranslateTransform
			{
				X = P_1
			},
			Child = new Grid
			{
				Children = { (UIElement)textBlock }
			}
		};
		smethod_2449(obj);
		smethod_2466(obj);
		return obj;
	}

	internal static void smethod_2497(string P_0)
	{
		if (stackPanel != null && dictionary_2.TryGetValue(P_0, out FrameworkElement frameworkElement))
		{
			dictionary_2.Remove(P_0);
			TranslateTransform translateTransform = new TranslateTransform
			{
				X = 0.0
			};
			frameworkElement.RenderTransform = translateTransform;
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = 0.0,
				To = smethod_2448(),
				Duration = TimeSpan.FromMilliseconds(200L, 0L),
				EasingFunction = new QuarticEase
				{
					EasingMode = EasingMode.EaseIn
				}
			};
			doubleAnimation.Completed += delegate
			{
				stackPanel.Children.Remove(frameworkElement);
				smethod_2498();
			};
			translateTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimation);
		}
	}

	internal static void smethod_2498()
	{
		if (stackPanel == null)
		{
			return;
		}
		List<FrameworkElement> list = (from P_0 in dictionary_2
			orderby smethod_2499(P_0.Key) descending
			select P_0.Value).ToList();
		if (bool_6)
		{
			list.Reverse();
		}
		int num = 0;
		foreach (FrameworkElement item in list)
		{
			if (stackPanel.Children.Contains(item))
			{
				if (stackPanel.Children.IndexOf(item) != num)
				{
					stackPanel.Children.Remove(item);
					stackPanel.Children.Insert(num, item);
				}
				num++;
			}
		}
		stackPanel.Dispatcher.BeginInvoke(new Action(smethod_2474), DispatcherPriority.Loaded);
	}

	internal static double smethod_2499(string P_0)
	{
		if (dictionary_2.TryGetValue(P_0, out FrameworkElement value) && value is Border { Child: Grid child } && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock)
		{
			string text = P_0;
			if (textBlock.Inlines.Count == 2 && textBlock.Inlines.LastInline is Run run && !string.IsNullOrEmpty(run.Text))
			{
				text += run.Text;
			}
			return new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(textBlock.FontFamily, textBlock.FontStyle, textBlock.FontWeight, textBlock.FontStretch), textBlock.FontSize, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(textBlock).PixelsPerDip).Width;
		}
		string text2 = smethod_2488(P_0);
		int num = P_0.Length;
		if (!string.IsNullOrEmpty(text2))
		{
			num += text2.Length + 1;
		}
		return num * 10;
	}

	internal static void smethod_2500()
	{
		smethod_2493();
		Class558 @class = Class558.smethod_2502();
		smethod_2453(@class.property_270);
		smethod_2456(NotificationState.smethod_4609(StringDecryptor.Decode_113()), @class.property_268, @class.property_269, @class.property_270, @class.property_273, @class.property_271);
	}

	[CompilerGenerated]
	internal static void smethod_2501()
	{
		if (stackPanel == null)
		{
			return;
		}
		foreach (object child2 in stackPanel.Children)
		{
			if (child2 is Border { Child: Grid child } border && child.Children.Count > 0 && child.Children[0] is TextBlock textBlock)
			{
				smethod_2465(textBlock);
				smethod_2466(border);
				smethod_2449(border);
			}
		}
		smethod_2498();
	}
}
