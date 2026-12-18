using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace TorioClient.GUI.Hud;

internal static class HudEditor
{
	internal sealed class ItemUi
	{
		public StackPanel Extra = new StackPanel
		{
			Visibility = Visibility.Collapsed
		};

		public Dictionary<string, Border> Buttons = new Dictionary<string, Border>(StringComparer.OrdinalIgnoreCase);

		public List<(string Name, bool Shown)> Items = new List<(string, bool)>();

		public bool Stale = true;

		public string Key = StringDecryptor.Decode_0();
	}

	internal const double SnapDistance = 6.0;

	internal static Window? _window;

	internal static Canvas? _canvas;

	internal static ScaleTransform _toolbarScale = new ScaleTransform(1.0, 1.0);

	internal const double ToolbarRefHeight = 1080.0;

	internal static Line? _guideV;

	internal static Line? _guideH;

	internal static DispatcherTimer? _timer;

	internal static Action? _onClosed;

	internal static IDisposable? _keySub;

	internal static readonly Dictionary<string, Border> _boxes = new Dictionary<string, Border>();

	internal static readonly Dictionary<string, Rect> _hudRects = new Dictionary<string, Rect>();

	internal static readonly Dictionary<string, (double L, double R)> _pads = new Dictionary<string, (double, double)>();

	internal static readonly Dictionary<string, ItemUi> _itemUis = new Dictionary<string, ItemUi>();

	internal static int _itemPoll;

	internal static TextBlock? _emptyHint;

	internal static string? _dragId;

	internal static Point _dragStartMouse;

	internal static Point _dragStartBox;

	internal static int _resizeCorner = -1;

	internal static Point _resizeFixed;

	internal static Size _resizeBase;

	internal static bool _closing;

	internal static bool _hiddenForFocus;

	internal const double ItemButtonGap = 6.0;

	internal const double BoxButtonPad = 4.0;

	public static bool IsOpen
	{
		get
		{
			if (_window != null)
			{
				return !_closing;
			}
			return false;
		}
	}

	public static nint WindowHandle
	{
		get
		{
			if (_window == null)
			{
				return IntPtr.Zero;
			}
			return new WindowInteropHelper(_window).Handle;
		}
	}

	public static event Action<bool>? OpenChanged;

	public static void Open(Action? onClosed = null)
	{
		if (_window != null)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		Rect? rect = GameBounds();
		if (!rect.HasValue)
		{
			onClosed?.Invoke();
			return;
		}
		_onClosed = onClosed;
		HudLayout.EnsureRegistered();
		double num = Math.Clamp(rect.Value.Height / 1080.0, 0.4, 2.0);
		_toolbarScale = new ScaleTransform(num, num);
		_canvas = new Canvas
		{
			Background = new SolidColorBrush(Color.FromArgb(89, 0, 0, 0))
		};
		SolidColorBrush solidColorBrush = new SolidColorBrush(Class259.smethod_1404());
		_guideV = new Line
		{
			Stroke = solidColorBrush,
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			Visibility = Visibility.Collapsed
		};
		_guideH = new Line
		{
			Stroke = solidColorBrush,
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			Visibility = Visibility.Collapsed
		};
		_canvas.Children.Add(_guideV);
		_canvas.Children.Add(_guideH);
		foreach (HudElement element in HudLayout.Elements)
		{
			Border border = MakeBox(element, solidColorBrush);
			_boxes[element.Id] = border;
			_canvas.Children.Add(border);
			if (element.GetItems != null)
			{
				ItemUi itemUi = new ItemUi();
				_itemUis[element.Id] = itemUi;
				_canvas.Children.Add(itemUi.Extra);
			}
		}
		_itemPoll = 0;
		_emptyHint = new TextBlock
		{
			Text = StringDecryptor.Decode_2557(),
			Foreground = Brushes.White,
			FontSize = 18.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Top,
			IsHitTestVisible = false,
			Visibility = Visibility.Collapsed,
			LayoutTransform = _toolbarScale
		};
		Grid grid = new Grid();
		grid.Children.Add(_canvas);
		grid.Children.Add(_emptyHint);
		grid.Children.Add(MakeToolbar());
		Rect value = rect.Value;
		_window = new Window
		{
			WindowStyle = WindowStyle.None,
			AllowsTransparency = true,
			Background = Brushes.Transparent,
			ResizeMode = ResizeMode.NoResize,
			ShowInTaskbar = false,
			Topmost = true,
			WindowStartupLocation = WindowStartupLocation.Manual,
			Left = value.X,
			Top = value.Y,
			Width = value.Width,
			Height = value.Height,
			Content = grid,
			UseLayoutRounding = true,
			ShowActivated = false
		};
		_window.SourceInitialized += delegate
		{
			nint handle = new WindowInteropHelper(_window).Handle;
			long num2 = ProcessManager.smethod_4286(handle, -20);
			ProcessManager.smethod_4287(handle, -20, (nint)(num2 | 0x8000000 | 0x80));
			OverlayHelper.ApplyStreamProtection(handle, Class283.smethod_1536());
		};
		_window.Closed += delegate
		{
			OnWindowClosed();
		};
		_canvas.MouseMove += OnMouseMove;
		_canvas.MouseLeftButtonUp += OnMouseUp;
		_timer = new DispatcherTimer(DispatcherPriority.Render)
		{
			Interval = TimeSpan.FromMilliseconds(100L, 0L)
		};
		_timer.Tick += delegate
		{
			Refresh();
		};
		_timer.Start();
		ClientCore.smethod_469(true);
		if (!ClientCore.smethod_458())
		{
			ClientCore.smethod_1000(true);
		}
		ProcessManager.smethod_4310(IntPtr.Zero);
		if (_keySub == null)
		{
			_keySub = Class868.smethod_4066(StringDecryptor.Decode_2558(), 450, KeyboardHook);
		}
		_ = stopwatch.Elapsed.TotalMilliseconds;
		HudEditor.OpenChanged?.Invoke(obj: true);
		_ = stopwatch.Elapsed.TotalMilliseconds;
		Refresh();
		_ = stopwatch.Elapsed.TotalMilliseconds;
	}

	[Conditional("DEBUG")]
	internal static void LogFirstFrame(Stopwatch sw, double built, double huds, double shown)
	{
		EventHandler onFrame = null;
		onFrame = delegate
		{
			CompositionTarget.Rendering -= onFrame;
		};
		CompositionTarget.Rendering += onFrame;
	}

	internal static bool KeyboardHook(int nCode, nint wParam, nint lParam)
	{
		if (nCode >= 0 && (wParam == 256 || wParam == 260) && Marshal.PtrToStructure<ProcessManager.Struct394>(lParam).@uint == 27)
		{
			_window?.Dispatcher.BeginInvoke(new Action(Close));
			return true;
		}
		return false;
	}

	public static void Close()
	{
		if (_window == null || _closing)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		_closing = true;
		Window window = _window;
		window.IsHitTestVisible = false;
		EndSession();
		_ = stopwatch.Elapsed.TotalMilliseconds;
		int frames = 0;
		EventHandler onFrame = null;
		onFrame = delegate
		{
			if (++frames >= 2)
			{
				CompositionTarget.Rendering -= onFrame;
				window.Close();
			}
		};
		CompositionTarget.Rendering += onFrame;
	}

	[Conditional("DEBUG")]
	internal static void LogClose(double ended, double closed)
	{
	}

	internal static void OnWindowClosed()
	{
		if (!_closing)
		{
			EndSession();
		}
		_window = null;
		_canvas = null;
		_emptyHint = null;
		_closing = false;
	}

	internal static void EndSession()
	{
		_closing = true;
		_timer?.Stop();
		_timer = null;
		_keySub?.Dispose();
		_keySub = null;
		ClientCore.smethod_1001(true);
		if (_dragId != null)
		{
			HudLayout.Commit(_dragId);
			_dragId = null;
		}
		_boxes.Clear();
		_itemUis.Clear();
		_hudRects.Clear();
		_pads.Clear();
		_hiddenForFocus = false;
		Action? onClosed = _onClosed;
		_onClosed = null;
		onClosed?.Invoke();
		HudEditor.OpenChanged?.Invoke(obj: false);
		if (!GuiOverlayManager.Instance.OverlayShown)
		{
			ClientCore.smethod_469(false);
		}
	}

	internal static Rect? GameBounds()
	{
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return null;
		}
		(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
		double num = (double)tuple2.DpiX / 96.0;
		double num2 = (double)tuple2.DpiY / 96.0;
		return new Rect((double)tuple.Value.Item1 / num, (double)tuple.Value.Item2 / num2, (double)tuple.Value.Item3 / num, (double)tuple.Value.Item4 / num2);
	}

	internal static Border MakeBox(HudElement element, Brush accent)
	{
		Border box = new Border
		{
			BorderBrush = accent,
			BorderThickness = new Thickness(1.5),
			Background = new SolidColorBrush(Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			CornerRadius = new CornerRadius(4.0),
			Cursor = Cursors.SizeAll
		};
		Grid grid = new Grid();
		grid.Children.Add(new TextBlock
		{
			Text = element.Name,
			Foreground = Brushes.White,
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		for (int i = 0; i < 4; i++)
		{
			int c = i;
			Rectangle rectangle = new Rectangle();
			rectangle.Width = 9.0;
			rectangle.Height = 9.0;
			rectangle.Fill = accent;
			rectangle.Stroke = Brushes.White;
			rectangle.StrokeThickness = 1.0;
			rectangle.Margin = new Thickness(-5.0);
			rectangle.HorizontalAlignment = ((c % 2 != 0) ? HorizontalAlignment.Right : HorizontalAlignment.Left);
			rectangle.VerticalAlignment = ((c >= 2) ? VerticalAlignment.Bottom : VerticalAlignment.Top);
			Rectangle rectangle2 = rectangle;
			int num = c;
			bool flag = ((num == 0 || num == 3) ? true : false);
			rectangle2.Cursor = (flag ? Cursors.SizeNWSE : Cursors.SizeNESW);
			Rectangle rectangle3 = rectangle;
			rectangle3.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
			{
				Rect rect = HudRect(element.Id, box);
				double scale = HudLayout.GetScale(element.Id);
				_dragId = element.Id;
				_resizeCorner = c;
				_resizeFixed = new Point((c % 2 == 0) ? rect.Right : rect.Left, (c < 2) ? rect.Bottom : rect.Top);
				_resizeBase = new Size(rect.Width / scale, rect.Height / scale);
				box.CaptureMouse();
				e.Handled = true;
			};
			grid.Children.Add(rectangle3);
		}
		box.Child = grid;
		box.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			_dragId = element.Id;
			_resizeCorner = -1;
			_dragStartMouse = e.GetPosition(_canvas);
			_dragStartBox = new Point(Canvas.GetLeft(box), Canvas.GetTop(box));
			box.CaptureMouse();
			e.Handled = true;
		};
		box.MouseRightButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			HudLayout.Reset(element.Id);
			Refresh();
			e.Handled = true;
		};
		return box;
	}

	internal static UIElement MakeToolbar()
	{
		Button obj = new Button
		{
			Content = StringDecryptor.Decode_2559(),
			Padding = new Thickness(72.0, 20.0, 72.0, 20.0),
			FontSize = 26.0,
			Foreground = Brushes.White,
			Background = Class259.smethod_1413(Class259.smethod_1404()),
			BorderThickness = new Thickness(0.0),
			FontWeight = FontWeights.SemiBold,
			Cursor = Cursors.Hand
		};
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(14.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button))
		{
			VisualTree = frameworkElementFactory
		};
		obj.RenderTransformOrigin = new Point(0.5, 0.5);
		controlTemplate.Triggers.Add(new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true,
			Setters = { (SetterBase)new Setter(UIElement.RenderTransformProperty, new ScaleTransform(1.04, 1.04)) }
		});
		obj.Template = controlTemplate;
		obj.Click += delegate
		{
			Close();
		};
		obj.HorizontalAlignment = HorizontalAlignment.Center;
		obj.VerticalAlignment = VerticalAlignment.Center;
		obj.LayoutTransform = _toolbarScale;
		return obj;
	}

	internal static bool GameInFront()
	{
		nint num = ProcessManager.smethod_4298();
		ProcessManager.smethod_4300(num, out var num2);
		nint num3 = WindowManager.sproperty_12.method_2250();
		uint num4 = 0u;
		if (num3 != IntPtr.Zero)
		{
			ProcessManager.smethod_4300(num3, out num4);
		}
		if (num2 != (uint)Environment.ProcessId && num != num3)
		{
			if (num4 != 0)
			{
				return num2 == num4;
			}
			return false;
		}
		return true;
	}

	internal static void Refresh()
	{
		if (_window == null || _canvas == null || _closing)
		{
			return;
		}
		Rect? rect = GameBounds();
		if (!rect.HasValue || !GameInFront())
		{
			if (_window.IsVisible)
			{
				_window.Hide();
				_hiddenForFocus = true;
			}
			return;
		}
		Layout(rect.Value);
		if (!_window.IsVisible)
		{
			_window.Show();
			if (_hiddenForFocus)
			{
				_window.Activate();
			}
			_hiddenForFocus = false;
		}
	}

	internal static void Layout(Rect b)
	{
		if (Math.Abs(_window.Left - b.X) > 0.5 || Math.Abs(_window.Top - b.Y) > 0.5 || Math.Abs(_window.Width - b.Width) > 0.5 || Math.Abs(_window.Height - b.Height) > 0.5)
		{
			_window.Left = b.X;
			_window.Top = b.Y;
			_window.Width = b.Width;
			_window.Height = b.Height;
		}
		double width = _window.Width;
		double height = _window.Height;
		double num = Math.Clamp(height / 1080.0, 0.4, 2.0);
		if (Math.Abs(_toolbarScale.ScaleX - num) > 0.001)
		{
			ScaleTransform toolbarScale = _toolbarScale;
			double scaleX = (_toolbarScale.ScaleY = num);
			toolbarScale.ScaleX = scaleX;
		}
		int num3 = 0;
		foreach (HudElement element in HudLayout.Elements)
		{
			if (!_boxes.TryGetValue(element.Id, out Border value))
			{
				continue;
			}
			Func<bool>? isEnabled = element.IsEnabled;
			int num4;
			if (isEnabled == null)
			{
				num4 = 1;
			}
			else
			{
				num4 = (isEnabled() ? 1 : 0);
				if (num4 == 0)
				{
					goto IL_0189;
				}
			}
			num3++;
			goto IL_0189;
			IL_0189:
			Visibility visibility = ((num4 == 0) ? Visibility.Collapsed : Visibility.Visible);
			if (value.Visibility != visibility)
			{
				value.Visibility = visibility;
			}
			if (num4 != 0 && !(element.Id == _dragId))
			{
				Size size = element.GetSize();
				Size size2 = new Size(Math.Max(24.0, size.Width), Math.Max(16.0, size.Height));
				PlaceBox(element.Id, value, new Rect(HudLayout.TopLeft(element.Id, width, height, size2), size2));
			}
		}
		bool reread = _itemPoll++ % 5 == 0;
		foreach (HudElement element2 in HudLayout.Elements)
		{
			if (_itemUis.ContainsKey(element2.Id))
			{
				UpdateItems(element2, reread, width, height);
			}
		}
		if (_emptyHint != null)
		{
			_emptyHint.Visibility = ((num3 != 0) ? Visibility.Collapsed : Visibility.Visible);
			_emptyHint.Margin = new Thickness(0.0, height * 0.5 - 90.0 * _toolbarScale.ScaleY, 0.0, 0.0);
		}
	}

	internal static void OnMouseMove(object sender, MouseEventArgs e)
	{
		if (_dragId == null || _canvas == null || _window == null || !_boxes.TryGetValue(_dragId, out Border value))
		{
			return;
		}
		double w = _window.Width;
		double h = _window.Height;
		double bw = value.Width;
		double bh = value.Height;
		Point position = e.GetPosition(_canvas);
		if (_resizeCorner >= 0)
		{
			double value2 = Math.Max(Math.Abs(position.X - _resizeFixed.X) / _resizeBase.Width, Math.Abs(position.Y - _resizeFixed.Y) / _resizeBase.Height);
			value2 = Math.Clamp(value2, 0.5, 3.0);
			value2 = Math.Min(value2, Math.Max(0.5, Math.Min(((_resizeCorner % 2 == 0) ? _resizeFixed.X : (w - _resizeFixed.X)) / _resizeBase.Width, ((_resizeCorner < 2) ? _resizeFixed.Y : (h - _resizeFixed.Y)) / _resizeBase.Height)));
			double num = _resizeBase.Width * value2;
			double num2 = _resizeBase.Height * value2;
			double num3 = ((_resizeCorner % 2 == 0) ? (_resizeFixed.X - num) : _resizeFixed.X);
			double num4 = ((_resizeCorner < 2) ? (_resizeFixed.Y - num2) : _resizeFixed.Y);
			PlaceBox(_dragId, value, new Rect(num3, num4, num, num2));
			Border box = value;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(ElementName(_dragId));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2018());
			defaultInterpolatedStringHandler.AppendFormatted(value2 * 100.0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
			SetLabel(box, defaultInterpolatedStringHandler.ToStringAndClear());
			HudLayout.Preview(_dragId, HudLayout.FromTopLeft(num3, num4, new Size(num, num2), w, h, _dragId), value2);
			{
				foreach (HudElement element in HudLayout.Elements)
				{
					if (element.Id == _dragId && _itemUis.ContainsKey(element.Id))
					{
						UpdateItems(element, reread: false, w, h);
					}
				}
				return;
			}
		}
		double v = Math.Clamp(_dragStartBox.X + position.X - _dragStartMouse.X, 0.0, Math.Max(0.0, w - bw));
		double v2 = Math.Clamp(_dragStartBox.Y + position.Y - _dragStartMouse.Y, 0.0, Math.Max(0.0, h - bh));
		double? guide = null;
		double? guide2 = null;
		double num5 = 8.0 * HudLayout.ResScale(h);
		v = Snap(v, new double[3]
		{
			num5,
			w - bw - num5,
			(w - bw) / 2.0
		}, (double c) => (c != (w - bw) / 2.0) ? ((!(c < w / 2.0)) ? (c + bw) : c) : (w / 2.0), ref guide);
		v2 = Snap(v2, new double[3]
		{
			num5,
			h - bh - num5,
			(h - bh) / 2.0
		}, (double c) => (c != (h - bh) / 2.0) ? ((!(c < h / 2.0)) ? (c + bh) : c) : (h / 2.0), ref guide2);
		ShowGuide(_guideV, guide, vertical: true, w, h);
		ShowGuide(_guideH, guide2, vertical: false, w, h);
		Canvas.SetLeft(value, v);
		Canvas.SetTop(value, v2);
		(double, double) value3;
		(double, double) tuple = (_pads.TryGetValue(_dragId, out value3) ? value3 : (0.0, 0.0));
		Rect value4 = new Rect(v + tuple.Item1, v2, Math.Max(0.0, bw - tuple.Item1 - tuple.Item2), bh);
		_hudRects[_dragId] = value4;
		HudLayout.Preview(_dragId, HudLayout.FromTopLeft(value4.X, value4.Y, value4.Size, w, h, _dragId));
		foreach (HudElement element2 in HudLayout.Elements)
		{
			if (element2.Id == _dragId && _itemUis.ContainsKey(element2.Id))
			{
				UpdateItems(element2, reread: false, w, h);
			}
		}
	}

	internal static void UpdateItems(HudElement element, bool reread, double w, double h)
	{
		ItemUi itemUi = _itemUis[element.Id];
		if (!_boxes.TryGetValue(element.Id, out Border value) || value.Visibility != Visibility.Visible || _canvas == null)
		{
			itemUi.Extra.Visibility = Visibility.Collapsed;
			{
				foreach (Border value7 in itemUi.Buttons.Values)
				{
					value7.Visibility = Visibility.Collapsed;
				}
				return;
			}
		}
		if (!_hudRects.TryGetValue(element.Id, out var value2))
		{
			return;
		}
		double left = value2.Left;
		double top = value2.Top;
		if (reread || itemUi.Stale)
		{
			itemUi.Items = element.GetItems().ToList();
			itemUi.Stale = false;
		}
		IReadOnlyDictionary<string, Rect> rects = element.GetItemRects?.Invoke() ?? new Dictionary<string, Rect>();
		double scale = HudLayout.GetScale(element.Id);
		bool flag = left + value2.Width / 2.0 > w / 2.0;
		double num = Math.Round(Math.Clamp(((rects.Count > 0) ? rects.Values.First().Height : (26.0 * HudLayout.ResScale(h) * scale)) * 0.9, 14.0, 44.0));
		string text = (flag ? StringDecryptor.Decode_2450() : StringDecryptor.Decode_2560()) + num + StringDecryptor.Decode_488() + string.Join(StringDecryptor.Decode_2561(), itemUi.Items.Select<(string, bool), string>(((string Name, bool Shown) i) => (i.Shown ? StringDecryptor.Decode_2699() : StringDecryptor.Decode_449()) + (rects.ContainsKey(i.Name) ? StringDecryptor.Decode_514() : StringDecryptor.Decode_0()) + i.Name));
		if (text != itemUi.Key)
		{
			RebuildItems(element, itemUi, rects, flag, num, num / scale);
			itemUi.Key = default!;
		}
		double num2 = left;
		double num3 = value2.Right;
		foreach (var (key, border2) in itemUi.Buttons)
		{
			if (!rects.TryGetValue(key, out var value3))
			{
				border2.Visibility = Visibility.Collapsed;
				continue;
			}
			border2.Visibility = Visibility.Visible;
			double num4 = (flag ? (value3.Left - num - 6.0) : (value3.Right + 6.0));
			Canvas.SetLeft(border2, num4);
			Canvas.SetTop(border2, value3.Top + (value3.Height - num) / 2.0);
			num2 = Math.Min(num2, num4 - 4.0);
			num3 = Math.Max(num3, num4 + num + 4.0);
		}
		if (element.Id != _dragId)
		{
			(double, double) tuple = (Math.Round(left - num2, 1), Math.Round(num3 - value2.Right, 1));
			if (_pads.TryGetValue(element.Id, out (double, double) value4))
			{
				(double, double) tuple2 = value4;
				(double, double) tuple3 = tuple;
				if (tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2)
				{
					goto IL_0388;
				}
			}
			_pads[element.Id] = tuple;
			PlaceBox(element.Id, value, value2);
		}
		goto IL_0388;
		IL_0388:
		if (itemUi.Extra.Children.Count == 0)
		{
			itemUi.Extra.Visibility = Visibility.Collapsed;
			return;
		}
		itemUi.Extra.Visibility = Visibility.Visible;
		if (!(itemUi.Extra.LayoutTransform is ScaleTransform scaleTransform) || Math.Abs(scaleTransform.ScaleX - scale) > 0.001)
		{
			itemUi.Extra.LayoutTransform = new ScaleTransform(scale, scale);
		}
		itemUi.Extra.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double width = itemUi.Extra.DesiredSize.Width;
		double height = itemUi.Extra.DesiredSize.Height;
		double value5 = (flag ? (value2.Right - width) : left);
		double value6 = ((top + value2.Height / 2.0 > h / 2.0) ? (top - 6.0 - height) : (top + value2.Height + 6.0));
		Canvas.SetLeft(itemUi.Extra, Math.Clamp(value5, 0.0, Math.Max(0.0, w - width)));
		Canvas.SetTop(itemUi.Extra, Math.Clamp(value6, 0.0, Math.Max(0.0, h - height)));
	}

	internal static void RebuildItems(HudElement element, ItemUi ui, IReadOnlyDictionary<string, Rect> rects, bool buttonsLeft, double rowButton, double extraButton)
	{
		foreach (Border value in ui.Buttons.Values)
		{
			_canvas.Children.Remove(value);
		}
		ui.Buttons.Clear();
		ui.Extra.Children.Clear();
		foreach (var (text, flag) in ui.Items)
		{
			if (rects.ContainsKey(text))
			{
				Border border = MakeItemButton(element, ui, text, flag, rowButton);
				ui.Buttons[text] = border;
				_canvas.Children.Add(border);
				continue;
			}
			FrameworkElement frameworkElement = element.MakeItemRow?.Invoke(text) ?? new TextBlock
			{
				Text = text,
				Foreground = Brushes.White,
				FontSize = 13.0
			};
			frameworkElement.Opacity = (flag ? 0.7 : 0.3);
			Border border2 = MakeItemButton(element, ui, text, flag, extraButton);
			border2.VerticalAlignment = VerticalAlignment.Center;
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				HorizontalAlignment = (buttonsLeft ? HorizontalAlignment.Right : HorizontalAlignment.Left)
			};
			if (buttonsLeft)
			{
				border2.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
				stackPanel.Children.Add(border2);
				stackPanel.Children.Add(frameworkElement);
			}
			else
			{
				border2.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
				stackPanel.Children.Add(frameworkElement);
				stackPanel.Children.Add(border2);
			}
			ui.Extra.Children.Add(stackPanel);
		}
	}

	internal static void PlaceBox(string id, Border box, Rect hud)
	{
		_hudRects[id] = hud;
		(double, double) value;
		(double, double) tuple = (_pads.TryGetValue(id, out value) ? value : (0.0, 0.0));
		box.Width = hud.Width + tuple.Item1 + tuple.Item2;
		box.Height = hud.Height;
		Canvas.SetLeft(box, hud.Left - tuple.Item1);
		Canvas.SetTop(box, hud.Top);
	}

	internal static Rect HudRect(string id, Border box)
	{
		if (!_hudRects.TryGetValue(id, out var value))
		{
			return new Rect(Canvas.GetLeft(box), Canvas.GetTop(box), box.Width, box.Height);
		}
		return value;
	}

	internal static Border MakeItemButton(HudElement element, ItemUi ui, string name, bool shown, double size)
	{
		Color color = Class259.smethod_1404();
		Color idle = (shown ? Color.FromArgb(200, 34, 34, 40) : Color.FromArgb(230, color.R, color.G, color.B));
		Color hover = (shown ? Color.FromArgb(230, 58, 58, 68) : Color.FromArgb(byte.MaxValue, color.R, color.G, color.B));
		SolidColorBrush background = new SolidColorBrush(idle);
		double num = size / 2.0;
		double num2 = size * 0.24;
		double strokeThickness = Math.Max(1.6, size * 0.13);
		GeometryGroup geometryGroup = new GeometryGroup();
		geometryGroup.Children.Add(new LineGeometry(new Point(num - num2, num), new Point(num + num2, num)));
		if (!shown)
		{
			geometryGroup.Children.Add(new LineGeometry(new Point(num, num - num2), new Point(num, num + num2)));
		}
		geometryGroup.Freeze();
		Path element2 = new Path
		{
			Data = geometryGroup,
			Stroke = Brushes.White,
			StrokeThickness = strokeThickness,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			Width = size,
			Height = size,
			UseLayoutRounding = false,
			SnapsToDevicePixels = false,
			IsHitTestVisible = false
		};
		Grid grid = new Grid
		{
			Width = size,
			Height = size
		};
		grid.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(size * 0.28),
			BorderBrush = new SolidColorBrush(Color.FromArgb((byte)(shown ? 80 : 0), byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false
		});
		grid.Children.Add(element2);
		Border border = new Border();
		border.Width = size;
		border.Height = size;
		border.CornerRadius = new CornerRadius(size * 0.28);
		border.Background = background;
		border.Cursor = Cursors.Hand;
		border.Child = grid;
		border.MouseEnter += delegate
		{
			background.Color = hover;
		};
		border.MouseLeave += delegate
		{
			background.Color = idle;
		};
		border.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
			element.SetItemShown(name, !shown);
			ui.Stale = true;
			ui.Key = StringDecryptor.Decode_0();
		};
		return border;
	}

	internal static string ElementName(string id)
	{
		foreach (HudElement element in HudLayout.Elements)
		{
			if (element.Id == id)
			{
				return element.Name;
			}
		}
		return id;
	}

	internal static void SetLabel(Border box, string text)
	{
		if (box.Child is Grid grid && grid.Children.Count > 0 && grid.Children[0] is TextBlock textBlock)
		{
			textBlock.Text = default!;
		}
	}

	internal static double Snap(double v, double[] targets, Func<double, double> guideAt, ref double? guide)
	{
		foreach (double num in targets)
		{
			if (Math.Abs(v - num) <= 6.0)
			{
				guide = guideAt(num);
				return num;
			}
		}
		return v;
	}

	internal static void ShowGuide(Line line, double? at, bool vertical, double w, double h)
	{
		if (!at.HasValue)
		{
			line.Visibility = Visibility.Collapsed;
			return;
		}
		if (vertical)
		{
			double x = (line.X2 = at.Value);
			line.X1 = x;
			line.Y1 = 0.0;
			line.Y2 = h;
		}
		else
		{
			double x = (line.Y2 = at.Value);
			line.Y1 = x;
			line.X1 = 0.0;
			line.X2 = w;
		}
		line.Visibility = Visibility.Visible;
	}

	internal static void OnMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (_dragId != null)
		{
			if (_boxes.TryGetValue(_dragId, out Border value))
			{
				value.ReleaseMouseCapture();
				SetLabel(value, ElementName(_dragId));
			}
			HudLayout.Commit(_dragId);
			_dragId = null;
			_resizeCorner = -1;
			Line? guideV = _guideV;
			Visibility visibility = (_guideH.Visibility = Visibility.Collapsed);
			guideV.Visibility = visibility;
		}
	}
}
