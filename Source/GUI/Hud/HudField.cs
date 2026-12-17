using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Players;
using ns3;

namespace TorioClient.GUI.Hud;

internal sealed class HudField : Grid
{
	private const double SnapPx = 6.0;

	private readonly Grid _screen = new Grid
	{
		ClipToBounds = true
	};

	private readonly Image _picture = new Image
	{
		Stretch = Stretch.Fill,
		Opacity = 0.65
	};

	private readonly Canvas _canvas = new Canvas
	{
		Background = Brushes.Transparent
	};

	private readonly Line _guideV = Guide();

	private readonly Line _guideH = Guide();

	private readonly TextBlock _empty;

	private readonly TextBlock _hint;

	private readonly Grid _selectedBar = new Grid
	{
		Visibility = Visibility.Collapsed
	};

	private readonly TextBlock _selectedName = new TextBlock
	{
		FontSize = 13.0,
		FontWeight = FontWeights.SemiBold,
		VerticalAlignment = VerticalAlignment.Center
	};

	private readonly TextBlock _sizeText = new TextBlock
	{
		FontSize = 12.0,
		Width = 42.0,
		TextAlignment = TextAlignment.Right,
		VerticalAlignment = VerticalAlignment.Center
	};

	private readonly Slider _size = new Slider
	{
		Minimum = 50.0,
		Maximum = 300.0,
		SmallChange = 5.0,
		LargeChange = 10.0,
		Width = 190.0,
		Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
		VerticalAlignment = VerticalAlignment.Center
	};

	private readonly WrapPanel _items = new WrapPanel();

	private readonly ScrollViewer _itemsScroll;

	private string _itemsKey = StringDecryptor.Decode_0();

	private readonly Dictionary<string, Border> _boxes = new Dictionary<string, Border>();

	private readonly DispatcherTimer _timer;

	private double _w = 1920.0;

	private double _h = 1080.0;

	private double _k = 0.3;

	private string? _selected;

	private string? _dragId;

	private Point _dragMouse;

	private Point _dragBox;

	private bool _moved;

	private bool _settingSize;

	private readonly Grid _area;

	private const double BoxLine = 1.2;

	public bool IsOpen { get; private set; }

	public static bool AnyOpen { get; private set; }

	public event Action? CloseRequested;

	public HudField()
	{
		base.Focusable = true;
		base.FocusVisualStyle = null;
		base.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		base.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		_empty = new TextBlock
		{
			Text = StringDecryptor.Decode_2557(),
			Foreground = Brushes.White,
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false,
			Visibility = Visibility.Collapsed
		};
		_screen.Background = new LinearGradientBrush(Color.FromRgb(42, 48, 62), Color.FromRgb(22, 24, 32), 90.0);
		_screen.Children.Add(_picture);
		_screen.Children.Add(_canvas);
		_screen.Children.Add(_empty);
		_canvas.Children.Add(_guideV);
		_canvas.Children.Add(_guideH);
		Border border = new Border
		{
			Child = _screen,
			BorderThickness = new Thickness(1.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		border.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
		Grid area = new Grid();
		area.Children.Add(border);
		area.SizeChanged += delegate
		{
			Fit(area);
		};
		base.Children.Add(area);
		_area = area;
		_hint = new TextBlock
		{
			Text = StringDecryptor.Decode_2562(),
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		_hint.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		_selectedName.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
		_sizeText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		_size.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2072());
		_size.ValueChanged += delegate(object _, RoutedPropertyChangedEventArgs<double> e)
		{
			if (!_settingSize)
			{
				Resize(e.NewValue / 100.0);
			}
		};
		TextBlock textBlock = new TextBlock
		{
			Text = StringDecryptor.Decode_2563(),
			FontSize = 12.0,
			Margin = new Thickness(18.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		Button button = PlayerUi.SmallButton(StringDecryptor.Decode_2564(), Brushes.White);
		button.SetResourceReference(Control.ForegroundProperty, StringDecryptor.Decode_384());
		button.Padding = new Thickness(12.0, 4.0, 12.0, 4.0);
		button.Margin = new Thickness(14.0, 0.0, 0.0, 0.0);
		button.Click += delegate
		{
			if (_selected != null)
			{
				ResetElement(_selected);
			}
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		UIElement[] array = new UIElement[5] { _selectedName, textBlock, _size, _sizeText, button };
		foreach (UIElement element in array)
		{
			stackPanel.Children.Add(element);
		}
		_selectedBar.Children.Add(stackPanel);
		Button button2 = new Button
		{
			Content = StringDecryptor.Decode_2559(),
			Padding = new Thickness(22.0, 8.0, 22.0, 8.0),
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		button2.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2565());
		button2.Click += delegate
		{
			this.CloseRequested?.Invoke();
		};
		Grid grid = new Grid
		{
			Margin = new Thickness(2.0, 8.0, 2.0, 0.0),
			MinHeight = 36.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(_hint);
		grid.Children.Add(_selectedBar);
		Grid.SetColumn(button2, 1);
		grid.Children.Add(button2);
		_itemsScroll = new ScrollViewer
		{
			Content = _items,
			MaxHeight = 54.0,
			Margin = new Thickness(2.0, 6.0, 2.0, 0.0),
			Visibility = Visibility.Collapsed,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		};
		if (PlayerUi.ThinScroll != null)
		{
			_itemsScroll.Style = PlayerUi.ThinScroll;
		}
		StackPanel element2 = new StackPanel
		{
			Children = 
			{
				(UIElement)grid,
				(UIElement)_itemsScroll
			}
		};
		Grid.SetRow(element2, 1);
		base.Children.Add(element2);
		_canvas.MouseLeftButtonDown += delegate
		{
			Select(null);
		};
		_canvas.MouseMove += OnMove;
		base.KeyDown += delegate(object _, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				e.Handled = true;
				this.CloseRequested?.Invoke();
			}
		};
		_timer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromMilliseconds(200L, 0L)
		};
		_timer.Tick += delegate
		{
			Refresh();
		};
	}

	private static Line Guide()
	{
		Line obj = new Line
		{
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			Visibility = Visibility.Collapsed,
			IsHitTestVisible = false
		};
		Panel.SetZIndex(obj, 5);
		obj.SetResourceReference(Shape.StrokeProperty, StringDecryptor.Decode_856());
		return obj;
	}

	public void Open()
	{
		if (!IsOpen)
		{
			IsOpen = (AnyOpen = true);
			Select(null);
			Fit(_area);
			_timer.Start();
			Focus();
			LoadPictureAsync();
		}
	}

	public void Close()
	{
		if (IsOpen)
		{
			EndDrag();
			IsOpen = (AnyOpen = false);
			_timer.Stop();
			_picture.Source = null;
		}
	}

	private async Task LoadPictureAsync()
	{
		BitmapSource source = await Task.Run(() => GamePicture.Take(1456));
		if (IsOpen)
		{
			_picture.Source = source;
		}
	}

	private static Size GameSize()
	{
		(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return new Size(1920.0, 1080.0);
		}
		(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
		return new Size((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0), (double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
	}

	private void Fit(FrameworkElement area)
	{
		if (IsOpen && !(area.ActualWidth < 50.0) && !(area.ActualHeight < 50.0))
		{
			Size size = GameSize();
			_w = size.Width;
			_h = size.Height;
			_k = Math.Min((area.ActualWidth - 2.0) / _w, (area.ActualHeight - 2.0) / _h);
			_screen.Width = _w * _k;
			_screen.Height = _h * _k;
			Refresh();
		}
	}

	private void Refresh()
	{
		if (!IsOpen)
		{
			return;
		}
		Size size = GameSize();
		if (_dragId == null && (Math.Abs(size.Width - _w) > 0.5 || Math.Abs(size.Height - _h) > 0.5))
		{
			Fit(_area);
			return;
		}
		int num = 0;
		foreach (HudElement element in HudLayout.Elements)
		{
			bool flag = element.IsEnabled?.Invoke() ?? true;
			if (!_boxes.TryGetValue(element.Id, out Border value))
			{
				if (!flag)
				{
					continue;
				}
				value = (_boxes[element.Id] = MakeBox(element));
				_canvas.Children.Add(value);
			}
			if (flag)
			{
				num++;
			}
			value.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			if (!flag && _selected == element.Id)
			{
				Select(null);
			}
			if (flag && element.Id != _dragId)
			{
				Place(element, value);
			}
		}
		_empty.Visibility = ((num != 0) ? Visibility.Collapsed : Visibility.Visible);
		UpdateItems();
	}

	private static Size SizeOf(HudElement e)
	{
		Size size = e.GetSize();
		return new Size(Math.Max(24.0, size.Width), Math.Max(16.0, size.Height));
	}

	private void Place(HudElement element, Border box)
	{
		Size size = SizeOf(element);
		Point point = HudLayout.TopLeft(element.Id, _w, _h, size);
		SetBox(box, point.X, point.Y, size);
	}

	private void SetBox(Border box, double x, double y, Size size)
	{
		Canvas.SetLeft(box, x * _k);
		Canvas.SetTop(box, y * _k);
		box.Width = size.Width * _k;
		box.Height = size.Height * _k;
		if (box.Child is Canvas { Children: { Count: 1 } children } && children[0] is TextBlock textBlock)
		{
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double width = textBlock.DesiredSize.Width;
			double height = textBlock.DesiredSize.Height;
			double num = box.Width - 2.4;
			double num2 = box.Height - 2.4;
			bool flag = width + 4.0 <= num;
			bool flag2 = x + size.Width / 2.0 > _w / 2.0;
			Canvas.SetLeft(textBlock, flag ? ((num - width) / 2.0) : (flag2 ? (0.0 - width - 4.0) : (num + 4.0)));
			Canvas.SetTop(textBlock, (num2 - height) / 2.0);
		}
	}

	private Border MakeBox(HudElement element)
	{
		string id = element.Id;
		Border box = new Border
		{
			BorderThickness = new Thickness(1.2),
			CornerRadius = new CornerRadius(3.0),
			Cursor = Cursors.SizeAll,
			Background = new SolidColorBrush(Color.FromArgb(89, 0, 0, 0)),
			ToolTip = element.Name,
			Child = new Canvas
			{
				IsHitTestVisible = false
			}
		};
		((Canvas)box.Child).Children.Add(new TextBlock
		{
			Text = element.Name,
			Foreground = Brushes.White,
			FontSize = 10.0,
			FontWeight = FontWeights.SemiBold
		});
		box.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_856());
		box.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			Select(id);
			_dragId = id;
			_moved = false;
			_dragMouse = e.GetPosition(_canvas);
			_dragBox = new Point(Canvas.GetLeft(box), Canvas.GetTop(box));
			box.CaptureMouse();
			Focus();
			e.Handled = true;
		};
		box.MouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			EndDrag();
			e.Handled = true;
		};
		box.LostMouseCapture += delegate
		{
			EndDrag();
		};
		box.MouseRightButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			Select(id);
			ResetElement(id);
			e.Handled = true;
		};
		box.MouseWheel += delegate(object _, MouseWheelEventArgs e)
		{
			Select(id);
			_size.Value = Math.Round(_size.Value / 5.0) * 5.0 + (double)(Math.Sign(e.Delta) * 5);
			e.Handled = true;
		};
		return box;
	}

	private static HudElement? Find(string? id)
	{
		if (id != null)
		{
			return HudLayout.Elements.FirstOrDefault((HudElement e) => e.Id == id);
		}
		return null;
	}

	private void Select(string? id)
	{
		if (_selected != null && _boxes.TryGetValue(_selected, out Border value))
		{
			value.Background = new SolidColorBrush(Color.FromArgb(89, 0, 0, 0));
			Panel.SetZIndex(value, 0);
		}
		_selected = id;
		HudElement hudElement = Find(id);
		_selectedBar.Visibility = ((hudElement == null) ? Visibility.Collapsed : Visibility.Visible);
		_hint.Visibility = ((hudElement != null) ? Visibility.Collapsed : Visibility.Visible);
		if (hudElement != null)
		{
			if (_boxes.TryGetValue(hudElement.Id, out Border value2))
			{
				value2.Background = new SolidColorBrush(Color.FromArgb(102, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				Panel.SetZIndex(value2, 1);
			}
			_selectedName.Text = hudElement.Name;
			ShowSize(hudElement.Id);
		}
		UpdateItems();
	}

	private void ShowSize(string id)
	{
		double value = HudLayout.GetScale(id) * 100.0;
		_settingSize = true;
		_size.Value = value;
		_settingSize = false;
		TextBlock sizeText = _sizeText;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(value, StringDecryptor.Decode_1093());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
		sizeText.Text = defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void Resize(double scale)
	{
		HudElement hudElement = Find(_selected);
		if (hudElement != null)
		{
			scale = Math.Round(scale, 2);
			HudLayout.Preview(hudElement.Id, HudLayout.Get(hudElement.Id), scale);
			HudLayout.Commit(hudElement.Id);
			TextBlock sizeText = _sizeText;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(scale * 100.0, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
			sizeText.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (_boxes.TryGetValue(hudElement.Id, out Border value))
			{
				Place(hudElement, value);
			}
		}
	}

	private void ResetElement(string id)
	{
		HudLayout.Reset(id);
		ShowSize(id);
		Refresh();
	}

	private void OnMove(object sender, MouseEventArgs e)
	{
		HudElement hudElement = Find(_dragId);
		if (hudElement != null && _boxes.TryGetValue(hudElement.Id, out Border value))
		{
			Point position = e.GetPosition(_canvas);
			if (_moved || !(Math.Abs(position.X - _dragMouse.X) < 3.0) || !(Math.Abs(position.Y - _dragMouse.Y) < 3.0))
			{
				_moved = true;
				Size size = SizeOf(hudElement);
				double width = size.Width;
				double height = size.Height;
				double at = Math.Clamp((_dragBox.X + position.X - _dragMouse.X) / _k, 0.0, Math.Max(0.0, _w - width));
				double at2 = Math.Clamp((_dragBox.Y + position.Y - _dragMouse.Y) / _k, 0.0, Math.Max(0.0, _h - height));
				double margin = 8.0 * HudLayout.ResScale(_h);
				double? guide = null;
				double? guide2 = null;
				at = Snap(at, width, _w, margin, ref guide);
				at2 = Snap(at2, height, _h, margin, ref guide2);
				ShowGuide(_guideV, guide, vertical: true);
				ShowGuide(_guideH, guide2, vertical: false);
				SetBox(value, at, at2, size);
				HudLayout.Preview(hudElement.Id, HudLayout.FromTopLeft(at, at2, size, _w, _h, hudElement.Id));
			}
		}
	}

	private double Snap(double at, double length, double full, double margin, ref double? guide)
	{
		double num = 6.0 / _k;
		if (Math.Abs(at - margin) <= num)
		{
			guide = margin;
			return margin;
		}
		double num2 = full - length - margin;
		double num3 = (full - length) / 2.0;
		if (Math.Abs(at - num2) <= num)
		{
			guide = full - margin;
			return num2;
		}
		if (Math.Abs(at - num3) <= num)
		{
			guide = full / 2.0;
			return num3;
		}
		return at;
	}

	private void ShowGuide(Line line, double? at, bool vertical)
	{
		line.Visibility = ((!at.HasValue) ? Visibility.Collapsed : Visibility.Visible);
		if (at.HasValue)
		{
			if (vertical)
			{
				double x = (line.X2 = at.Value * _k);
				line.X1 = x;
				line.Y1 = 0.0;
				line.Y2 = _h * _k;
			}
			else
			{
				double x = (line.Y2 = at.Value * _k);
				line.Y1 = x;
				line.X1 = 0.0;
				line.X2 = _w * _k;
			}
		}
	}

	private void EndDrag()
	{
		string dragId = _dragId;
		if (dragId != null)
		{
			_dragId = null;
			if (_boxes.TryGetValue(dragId, out Border value))
			{
				value.ReleaseMouseCapture();
			}
			if (_moved)
			{
				HudLayout.Commit(dragId);
			}
			_moved = false;
			Line guideV = _guideV;
			Visibility visibility = (_guideH.Visibility = Visibility.Collapsed);
			guideV.Visibility = visibility;
		}
	}

	private void UpdateItems()
	{
		HudElement element = Find(_selected);
		IReadOnlyList<(string, bool)> readOnlyList = element?.GetItems?.Invoke();
		string text = ((readOnlyList == null) ? StringDecryptor.Decode_0() : (element.Id + StringDecryptor.Decode_2561() + string.Join(StringDecryptor.Decode_2561(), readOnlyList.Select<(string, bool), string>(((string Name, bool Shown) i) => (i.Shown ? StringDecryptor.Decode_2699() : StringDecryptor.Decode_449()) + i.Name))));
		if (text == _itemsKey)
		{
			return;
		}
		_itemsKey = text;
		_items.Children.Clear();
		_itemsScroll.Visibility = ((readOnlyList == null || readOnlyList.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		if (readOnlyList == null)
		{
			return;
		}
		foreach (var item in readOnlyList)
		{
			string name = item.Item1;
			bool shown = item.Item2;
			Button button = PlayerUi.SmallButton(name, Brushes.White);
			button.Margin = new Thickness(0.0, 0.0, 5.0, 5.0);
			button.Opacity = (shown ? 1.0 : 0.45);
			if (shown)
			{
				button.SetResourceReference(Control.BorderBrushProperty, StringDecryptor.Decode_856());
			}
			button.SetResourceReference(Control.ForegroundProperty, StringDecryptor.Decode_859());
			button.Click += delegate
			{
				element.SetItemShown?.Invoke(name, !shown);
				UpdateItems();
			};
			_items.Children.Add(button);
		}
	}
}
