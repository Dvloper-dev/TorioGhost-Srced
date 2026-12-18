using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay;
using ns0;
using ns13;
using ns3;
using ns4;

namespace ns2;

internal static class Class694
{
	[CompilerGenerated]
	internal static class Class695
	{
		public static Action<bool> action_1;

		public static Action<bool> action_1_0;

		public static Action action;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class696
	{
		public static readonly Class696 class696 = new Class696();

		public static Action action;

		public static Action action_0;

		public static Action action_1;

		public static Action action_2;

		public static EventHandler eventHandler;

		public static Func<bool> func_1;

		public static Func<Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static EventHandler eventHandler_0;

		public static EventHandler eventHandler_1;

		public static Action action_3;

		internal void method_1801()
		{
			smethod_3335();
			smethod_3333();
		}

		internal void method_1802()
		{
			smethod_3335();
			smethod_3343();
			smethod_3347();
			smethod_3333();
			smethod_3329();
			smethod_3341();
			smethod_3331();
		}

		internal void method_1803()
		{
			smethod_3344();
			window?.Hide();
		}

		internal void method_1804()
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		}

		internal void method_1805(object? _, EventArgs P_1)
		{
			smethod_3337();
		}

		internal void method_1806(string P_0)
		{
			if (P_0 == StringDecryptor.Decode_1332())
			{
				Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3333));
			}
		}

		internal bool method_1807()
		{
			return @bool;
		}

		internal Size method_1808()
		{
			return HudLayout.Rescaled(StringDecryptor.Decode_1332(), size, double_1);
		}

		internal (HudAnchor Anchor, double X, double Y) method_1809()
		{
			return (Anchor: HudAnchor.TopLeft, X: 8.0 * double_2, Y: 8.0 * double_2);
		}

		internal void method_1810(object? s, EventArgs P_1)
		{
			OverlayZOrder.Register((Window)s);
		}

		internal void method_1811(object? s, EventArgs P_1)
		{
			smethod_3336();
		}

		internal void method_1812()
		{
			if (window != null && window.IsVisible)
			{
				window.Topmost = false;
				window.Topmost = true;
				nint handle = new WindowInteropHelper(window).Handle;
				if (handle != IntPtr.Zero)
				{
					ProcessManager.smethod_4289(handle, ProcessManager.nint, 0, 0, 0, 0, 19u);
				}
			}
		}
	}

	internal static Window? window;

	internal static TextBlock? textBlock;

	internal static DropShadowEffect? dropShadowEffect;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static DispatcherTimer? dispatcherTimer;

	internal static string @string;

	internal static string CardId;

	internal static double @double;

	internal static string? string_1;

	internal static bool bool_2;

	internal static bool bool_3;

	internal const int @int = 5;

	internal const double double_0 = 16.0;

	public const string string_2 = "watermark";

	internal static Size size;

	internal static double double_1;

	internal static double double_2;

	internal const double double_3 = 8000.0;

	internal const double double_4 = 0.25;

	internal const double double_5 = 0.65;

	internal const double double_6 = 0.68;

	[SpecialName]
	public static nint smethod_3320()
	{
		if (window == null)
		{
			return IntPtr.Zero;
		}
		return new WindowInteropHelper(window).Handle;
	}

	[SpecialName]
	public static bool smethod_3321()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3322()
	{
		return bool_2;
	}

	[SpecialName]
	public static void smethod_3323(bool P_0)
	{
		bool_2 = P_0;
		smethod_3329();
	}

	public static void smethod_3324(bool P_0, string P_1, string P_2, double P_3, string? accentColorHex = null, bool P_5 = false, bool P_6 = false)
	{
		smethod_3334();
		@string = P_1;
		CardId = P_2;
		@double = P_3;
		bool_2 = P_5;
		bool_3 = P_6;
		if (!string.IsNullOrWhiteSpace(accentColorHex))
		{
			string_1 = accentColorHex;
		}
		if (P_0)
		{
			smethod_3326();
		}
		else
		{
			smethod_3327();
		}
		smethod_3329();
	}

	public static void smethod_3325()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_3335();
			smethod_3333();
		}, DispatcherPriority.ApplicationIdle);
	}

	public static void smethod_3326()
	{
		@bool = true;
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_3335();
			smethod_3343();
			smethod_3347();
			smethod_3333();
			smethod_3329();
			smethod_3341();
			smethod_3331();
		}, DispatcherPriority.Send);
	}

	public static void smethod_3327()
	{
		@bool = false;
		smethod_3332();
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_3344();
			window?.Hide();
		}, DispatcherPriority.Send);
	}

	public static void smethod_3328(string P_0, string P_1, double P_2)
	{
		@string = P_0;
		CardId = P_1;
		@double = P_2;
		smethod_3329();
	}

	internal static void smethod_3329()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || textBlock == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			smethod_3349();
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			if (textBlock != null)
			{
				textBlock.Text = @string;
				if (bool_2)
				{
					textBlock.Foreground = smethod_3339(null);
					if (dropShadowEffect != null)
					{
						dropShadowEffect.Color = smethod_3338(0.5);
						dropShadowEffect.BlurRadius = 10.0;
						textBlock.Effect = dropShadowEffect;
					}
				}
				else if (bool_3)
				{
					textBlock.Foreground = smethod_3340(null);
					if (dropShadowEffect != null)
					{
						dropShadowEffect.Color = Class259.smethod_1407(Class697.smethod_3350().property_315);
						dropShadowEffect.BlurRadius = 10.0;
						textBlock.Effect = dropShadowEffect;
					}
				}
				else
				{
					Color color = Class259.smethod_1407(Class697.smethod_3350().property_315);
					SolidColorBrush solidColorBrush = new SolidColorBrush(color);
					if (solidColorBrush.CanFreeze)
					{
						solidColorBrush.Freeze();
					}
					textBlock.Foreground = solidColorBrush;
					if (dropShadowEffect != null)
					{
						dropShadowEffect.Color = color;
						dropShadowEffect.BlurRadius = 10.0;
						textBlock.Effect = dropShadowEffect;
					}
				}
				string uriString = StringDecryptor.Decode_380();
				string text = StringDecryptor.Decode_1335();
				string text2 = StringDecryptor.Decode_1336();
				string text3 = (CardId ?? StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0());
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
				textBlock.FontFamily = new FontFamily(new Uri(uriString), StringDecryptor.Decode_1345() + text2 + StringDecryptor.Decode_484() + text);
			}
		});
	}

	public static void smethod_3330()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		});
	}

	internal static void smethod_3331()
	{
		if (dispatcherTimer != null)
		{
			return;
		}
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null)
		{
			dispatcherTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(25L, 0L), DispatcherPriority.Input, delegate
			{
				smethod_3337();
			}, dispatcher);
			dispatcherTimer.Start();
		}
	}

	internal static void smethod_3332()
	{
		dispatcherTimer?.Stop();
		dispatcherTimer = null;
	}

	internal static void smethod_3333()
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
		double screenW = (double)tuple.Value.Item3 / num;
		double screenH = (double)tuple.Value.Item4 / num2;
		double num3 = (double)tuple.Value.Item1 / num;
		double num4 = (double)tuple.Value.Item2 / num2;
		double num5 = HudLayout.ResScale(screenH);
		double num6 = @double * num5 * HudLayout.GetScale(StringDecryptor.Decode_1332());
		if (textBlock != null)
		{
			if (Math.Abs(textBlock.FontSize - num6) > 0.5)
			{
				textBlock.FontSize = num6;
			}
			double_2 = num5;
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			if (textBlock.DesiredSize.Width > 0.0)
			{
				size = new Size(Math.Ceiling(textBlock.DesiredSize.Width), Math.Ceiling(textBlock.DesiredSize.Height));
				double_1 = HudLayout.GetScale(StringDecryptor.Decode_1332());
			}
			Point point = HudLayout.TopLeft(StringDecryptor.Decode_1332(), screenW, screenH, size);
			double num7 = num3 + Math.Round(point.X) - 16.0;
			double num8 = num4 + Math.Round(point.Y) - 16.0;
			double num9 = size.Width + 32.0;
			double num10 = size.Height + 32.0;
			if (Math.Abs(window.Left - num7) > 0.5 || Math.Abs(window.Top - num8) > 0.5 || Math.Abs(window.Width - num9) > 0.5 || Math.Abs(window.Height - num10) > 0.5)
			{
				window.Left = num7;
				window.Top = num8;
				window.Width = num9;
				window.Height = num10;
			}
			Canvas.SetLeft(textBlock, 16.0);
			Canvas.SetTop(textBlock, 16.0);
		}
	}

	static Class694()
	{
		@string = StringDecryptor.Decode_371();
		CardId = StringDecryptor.Decode_1336();
		@double = 72.0;
		bool_2 = false;
		bool_3 = false;
		size = new Size(420.0, 90.0);
		double_1 = 1.0;
		double_2 = 1.0;
		HudLayout.Changed += delegate(string P_0)
		{
			if (P_0 == StringDecryptor.Decode_1332())
			{
				Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3333));
			}
		};
	}

	public static void smethod_3334()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_1332(),
			Name = StringDecryptor.Decode_1703(),
			IsEnabled = () => @bool,
			GetSize = () => HudLayout.Rescaled(StringDecryptor.Decode_1332(), size, double_1),
			GetDefault = () => (Anchor: HudAnchor.TopLeft, X: 8.0 * double_2, Y: 8.0 * double_2)
		});
	}

	internal static void smethod_3335()
	{
		if (window == null)
		{
			textBlock = new TextBlock
			{
				IsHitTestVisible = false
			};
			VectorHelper.smethod_4159(textBlock);
			TextOptions.SetTextFormattingMode(textBlock, TextFormattingMode.Display);
			TextOptions.SetTextRenderingMode(textBlock, TextRenderingMode.ClearType);
			dropShadowEffect = new DropShadowEffect
			{
				BlurRadius = 10.0,
				ShadowDepth = 0.0,
				Opacity = 1.0
			};
			Canvas canvas = new Canvas
			{
				Background = Brushes.Transparent,
				IsHitTestVisible = false
			};
			canvas.Children.Add(textBlock);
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
				Content = canvas,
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
				smethod_3336();
			};
			smethod_3333();
		}
	}

	internal static void smethod_3336()
	{
		if (window != null)
		{
			OverlayHelper.ConfigureClickThroughOverlay(window);
		}
	}

	internal static void smethod_3337()
	{
		if (!@bool || window == null || textBlock == null || !window.IsVisible)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return;
		}
		smethod_3333();
		if (bool_2)
		{
			LinearGradientBrush linearGradientBrush = smethod_3339(textBlock.Foreground as LinearGradientBrush);
			if (linearGradientBrush != textBlock.Foreground)
			{
				textBlock.Foreground = linearGradientBrush;
			}
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Color = smethod_3338(0.5);
			}
		}
		else if (bool_3)
		{
			LinearGradientBrush linearGradientBrush2 = smethod_3340(textBlock.Foreground as LinearGradientBrush);
			if (linearGradientBrush2 != textBlock.Foreground)
			{
				textBlock.Foreground = linearGradientBrush2;
			}
		}
	}

	internal static Color smethod_3338(double P_0)
	{
		return Class914.smethod_4222(((double)(Environment.TickCount64 % 8000) / 8000.0 + P_0 * 0.25) % 1.0, 0.65, 0.68);
	}

	internal static LinearGradientBrush smethod_3339(LinearGradientBrush? brush)
	{
		if (brush == null || brush.IsFrozen || brush.GradientStops.Count != 5)
		{
			brush = new LinearGradientBrush
			{
				StartPoint = new Point(0.0, 0.5),
				EndPoint = new Point(1.0, 0.5)
			};
			for (int i = 0; i < 5; i++)
			{
				brush.GradientStops.Add(new GradientStop(Colors.White, (double)i / 4.0));
			}
		}
		for (int j = 0; j < 5; j++)
		{
			brush.GradientStops[j].Color = smethod_3338((double)j / 4.0);
		}
		return brush;
	}

	internal static LinearGradientBrush smethod_3340(LinearGradientBrush? brush)
	{
		if (brush == null || brush.IsFrozen || brush.GradientStops.Count != 5)
		{
			brush = new LinearGradientBrush
			{
				StartPoint = new Point(0.0, 0.5),
				EndPoint = new Point(1.0, 0.5)
			};
			for (int i = 0; i < 5; i++)
			{
				brush.GradientStops.Add(new GradientStop(Class259.smethod_1407(Class697.smethod_3350().property_315), (double)i / 4.0));
			}
		}
		for (int j = 0; j < 5; j++)
		{
			brush.GradientStops[j].Color = Class259.smethod_1409((double)j / 4.0 * 0.5, Class697.smethod_3350().property_315);
		}
		return brush;
	}

	internal static void smethod_3341()
	{
		if (window == null)
		{
			return;
		}
		bool num = @bool && GuiOverlayManager.Instance.IsMainScreenActive && bool_1 && !HudEditor.IsOpen;
		bool isVisible = window.IsVisible;
		if (num)
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue && tuple.Value.Item3 >= 200 && tuple.Value.Item4 >= 200)
			{
				smethod_3333();
				window.Show();
				smethod_3336();
				GuiOverlayManager.Instance.PlaceHudWindow(new WindowInteropHelper(window).Handle);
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

	public static void smethod_3342()
	{
		if (window == null || !window.IsVisible)
		{
			return;
		}
		window.Dispatcher.BeginInvoke((Action)delegate
		{
			if (window != null && window.IsVisible)
			{
				window.Topmost = false;
				window.Topmost = true;
				nint handle = new WindowInteropHelper(window).Handle;
				if (handle != IntPtr.Zero)
				{
					ProcessManager.smethod_4289(handle, ProcessManager.nint, 0, 0, 0, 0, 19u);
				}
			}
		});
	}

	internal static void smethod_3343()
	{
		if (!bool_0)
		{
			WindowManager.sproperty_12.method_2240(smethod_3346);
			GuiOverlayManager.Instance.MainScreenStateChanged += smethod_3345;
			HudEditor.OpenChanged += smethod_3345;
			bool_0 = true;
		}
	}

	internal static void smethod_3344()
	{
		if (bool_0)
		{
			WindowManager.sproperty_12.method_2241(smethod_3346);
			GuiOverlayManager.Instance.MainScreenStateChanged -= smethod_3345;
			HudEditor.OpenChanged -= smethod_3345;
			bool_0 = false;
		}
	}

	internal static void smethod_3345(bool P_0)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null)
		{
			if (dispatcher.CheckAccess())
			{
				smethod_3341();
			}
			else
			{
				dispatcher.BeginInvoke(new Action(smethod_3341), DispatcherPriority.Render);
			}
		}
	}

	internal static void smethod_3346(bool P_0)
	{
		bool_1 = P_0;
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null)
		{
			if (dispatcher.CheckAccess())
			{
				smethod_3341();
			}
			else
			{
				dispatcher.BeginInvoke(new Action(smethod_3341), DispatcherPriority.Render);
			}
		}
	}

	internal static void smethod_3347()
	{
		bool_1 = WindowManager.sproperty_12.method_2244();
	}

	internal static void smethod_3348()
	{
		Class697 @class = Class697.smethod_3350();
		smethod_3323(@class.property_313);
		smethod_3324(NotificationState.smethod_4609(StringDecryptor.Decode_1704()), @class.property_310, @class.property_311, @class.property_312, ClientSettings.Instance.Accent, @class.property_313, @class.property_314);
	}

	[CompilerGenerated]
	internal static void smethod_3349()
	{
		if (textBlock == null)
		{
			return;
		}
		textBlock.Text = @string;
		if (bool_2)
		{
			textBlock.Foreground = smethod_3339(null);
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Color = smethod_3338(0.5);
				dropShadowEffect.BlurRadius = 10.0;
				textBlock.Effect = dropShadowEffect;
			}
		}
		else if (bool_3)
		{
			textBlock.Foreground = smethod_3340(null);
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Color = Class259.smethod_1407(Class697.smethod_3350().property_315);
				dropShadowEffect.BlurRadius = 10.0;
				textBlock.Effect = dropShadowEffect;
			}
		}
		else
		{
			Color color = Class259.smethod_1407(Class697.smethod_3350().property_315);
			SolidColorBrush solidColorBrush = new SolidColorBrush(color);
			if (solidColorBrush.CanFreeze)
			{
				solidColorBrush.Freeze();
			}
			textBlock.Foreground = solidColorBrush;
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Color = color;
				dropShadowEffect.BlurRadius = 10.0;
				textBlock.Effect = dropShadowEffect;
			}
		}
		string uriString = StringDecryptor.Decode_380();
		string text = StringDecryptor.Decode_1335();
		string text2 = StringDecryptor.Decode_1336();
		string text3 = (CardId ?? StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0());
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
		textBlock.FontFamily = new FontFamily(new Uri(uriString), StringDecryptor.Decode_1345() + text2 + StringDecryptor.Decode_484() + text);
	}
}
