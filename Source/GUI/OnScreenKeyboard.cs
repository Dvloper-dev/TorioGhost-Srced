using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI;

internal static class OnScreenKeyboard
{
	internal static Border? _panel;

	internal static TextBox? _target;

	internal static StackPanel? _rows;

	internal static string _original = StringDecryptor.Decode_0();

	internal static int _caret;

	internal static bool _shift;

	internal static bool _symbols;

	public static volatile bool IsOpen;

	internal static Brush BoardBg = Brushes.Black;

	internal static Brush KeyBg = Brushes.Black;

	internal static Brush SpecialBg = Brushes.Black;

	internal static Brush KeyBorder = Brushes.Gray;

	internal static Brush Ink = Brushes.White;

	internal static Brush SubInk = Brushes.Gray;

	internal static Brush BadgeBg = Brushes.HotPink;

	internal static Brush HoverBg = Brushes.Gray;

	internal static Brush PressBg = Brushes.Gray;

	internal static readonly (string Main, string Sub)[][] LetterRows = new(string, string)[3][]
	{
		Pairs(StringDecryptor.Decode_2457(), StringDecryptor.Decode_2458()),
		Pairs(StringDecryptor.Decode_2459(), StringDecryptor.Decode_2460()),
		Pairs(StringDecryptor.Decode_2461(), StringDecryptor.Decode_2462())
	};

	internal static readonly (string Main, string Sub)[][] SymbolRows = new(string, string)[3][]
	{
		Pairs(StringDecryptor.Decode_2458(), StringDecryptor.Decode_2462()),
		Pairs(StringDecryptor.Decode_2463(), StringDecryptor.Decode_2462()),
		Pairs(StringDecryptor.Decode_2464(), StringDecryptor.Decode_2462())
	};

	internal const double U = 62.0;

	internal const double H = 56.0;

	internal static ControlTemplate? _keyTemplate;

	internal const string KeyTemplateXaml = "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'><Border x:Name='bg' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' CornerRadius='5'><ContentPresenter/></Border></ControlTemplate>";

	internal static ControlTemplate? KeyTemplate => _keyTemplate ?? (_keyTemplate = Parse(StringDecryptor.Decode_2456()));

	internal static void ReadTheme(FrameworkElement res)
	{
		Color c = C(StringDecryptor.Decode_854(), Color.FromRgb(18, 18, 26));
		Color c2 = C(StringDecryptor.Decode_855(), Color.FromRgb(26, 26, 36));
		Color c3 = C(StringDecryptor.Decode_859(), Colors.White);
		Color c4 = C(StringDecryptor.Decode_384(), Color.FromRgb(138, 144, 162));
		Color c5 = C(StringDecryptor.Decode_372(), Color.FromRgb(42, 42, 56));
		Color c6 = C(StringDecryptor.Decode_856(), Color.FromRgb(byte.MaxValue, 64, 129));
		BoardBg = Frozen(Opaque(c, 245));
		KeyBg = Frozen(Opaque(Lighten(c2, 0.06), byte.MaxValue));
		SpecialBg = Frozen(Opaque(c2, byte.MaxValue));
		KeyBorder = Frozen(Opaque(c5, byte.MaxValue));
		Ink = Frozen(Opaque(c3, byte.MaxValue));
		SubInk = Frozen(Opaque(c4, byte.MaxValue));
		BadgeBg = Frozen(Opaque(c6, byte.MaxValue));
		HoverBg = Frozen(Opaque(Lighten(c2, 0.12), byte.MaxValue));
		PressBg = Frozen(Color.FromArgb(byte.MaxValue, c6.R, c6.G, c6.B));
		Color C(string key, Color fallback)
		{
			if (!(res.TryFindResource(key) is SolidColorBrush solidColorBrush))
			{
				return fallback;
			}
			return solidColorBrush.Color;
		}
	}

	internal static Color Opaque(Color c, byte minAlpha)
	{
		return Color.FromArgb(Math.Max(c.A, minAlpha), c.R, c.G, c.B);
	}

	internal static Color Lighten(Color c, double t)
	{
		return Color.FromArgb(c.A, (byte)((double)(int)c.R + (double)(255 - c.R) * t), (byte)((double)(int)c.G + (double)(255 - c.G) * t), (byte)((double)(int)c.B + (double)(255 - c.B) * t));
	}

	public static bool Press(DependencyObject d)
	{
		Button key = d as Button;
		if (key == null || !(key.Tag is Action action) || !Owns(key))
		{
			return false;
		}
		Brush idle = key.Background;
		key.Background = PressBg;
		DispatcherTimer t = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(90L, 0L)
		};
		t.Tick += delegate
		{
			t.Stop();
			if (key.Background == PressBg)
			{
				key.Background = idle;
			}
		};
		t.Start();
		action();
		return true;
	}

	public static bool Owns(DependencyObject d)
	{
		if (_panel != null)
		{
			if (d != _panel)
			{
				if (d is Visual visual)
				{
					return visual.IsDescendantOf(_panel);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static void Open(TextBox target)
	{
		if (Application.Current?.MainWindow is MainWindow { grid: { } grid })
		{
			Close(commit: false);
			_target = target;
			_original = target.Text;
			_caret = target.Text.Length;
			_shift = (_symbols = false);
			ReadTheme(grid);
			Border element = new Border
			{
				Width = 60.0,
				Height = 4.0,
				CornerRadius = new CornerRadius(2.0),
				Background = SubInk,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Button button = KeyButton(StringDecryptor.Decode_0(), null, 40.0, 34.0, SpecialBg, delegate
			{
				Close();
			}, flat: true, StringDecryptor.Decode_2440());
			button.HorizontalAlignment = HorizontalAlignment.Right;
			Grid grid2 = new Grid
			{
				Height = 40.0,
				Margin = new Thickness(8.0, 0.0, 4.0, 6.0)
			};
			grid2.Children.Add(element);
			grid2.Children.Add(button);
			_rows = new StackPanel();
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(grid2);
			stackPanel.Children.Add(_rows);
			_panel = new Border
			{
				Background = BoardBg,
				BorderBrush = KeyBorder,
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(8.0),
				Padding = new Thickness(10.0, 6.0, 10.0, 10.0),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Bottom,
				Margin = new Thickness(0.0, 0.0, 0.0, 36.0),
				Child = stackPanel,
				Effect = new DropShadowEffect
				{
					BlurRadius = 24.0,
					ShadowDepth = 4.0,
					Opacity = 0.45,
					Color = Colors.Black
				}
			};
			double num = Math.Clamp(grid.ActualHeight / 1080.0, 1.0, 2.2);
			_panel.LayoutTransform = new ScaleTransform(num, num);
			Panel.SetZIndex(_panel, 10000);
			Grid.SetRowSpan(_panel, Math.Max(1, grid.RowDefinitions.Count));
			Grid.SetColumnSpan(_panel, Math.Max(1, grid.ColumnDefinitions.Count));
			grid.Children.Add(_panel);
			BuildKeys();
			IsOpen = true;
			OverlayTextBoxHelper.StartListening(target, delegate
			{
				Close();
			}, Cancel);
			target.CaretIndex = _caret;
			OverlayTextBoxHelper.CaretMoved();
			GamepadFocus.Modal = _panel;
			_panel.UpdateLayout();
			GamepadFocus.SelectFirstIn(_panel);
		}
	}

	public static void Close(bool commit = true)
	{
		if (_panel == null)
		{
			return;
		}
		TextBox target = _target;
		if (_panel.Parent is Panel panel)
		{
			panel.Children.Remove(_panel);
		}
		_panel = null;
		_rows = null;
		_target = null;
		IsOpen = false;
		GamepadFocus.Modal = null;
		if (target != null)
		{
			if (OverlayTextBoxHelper.ActiveBox == target)
			{
				OverlayTextBoxHelper.StopListening();
			}
			if (commit)
			{
				target.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent, target));
			}
			GamepadFocus.Reselect(target);
		}
	}

	public static void Cancel()
	{
		if (_target != null)
		{
			_target.Text = _original;
		}
		Close(commit: false);
	}

	public static void Enter()
	{
		Close();
	}

	internal static void SyncCaret()
	{
		if (_target != null)
		{
			_caret = Math.Clamp(_target.CaretIndex, 0, _target.Text.Length);
		}
	}

	public static void Backspace()
	{
		SyncCaret();
		TextBox target = _target;
		if (target != null && _caret > 0)
		{
			target.Text = target.Text.Remove(_caret - 1, 1);
			_caret--;
			AfterEdit();
		}
	}

	public static void Space()
	{
		Type(StringDecryptor.Decode_73());
	}

	public static void CaretLeft()
	{
		SyncCaret();
		if (_caret > 0)
		{
			_caret--;
			AfterEdit();
		}
	}

	public static void CaretRight()
	{
		SyncCaret();
		if (_target != null && _caret < _target.Text.Length)
		{
			_caret++;
			AfterEdit();
		}
	}

	public static void ToggleSymbols()
	{
		_symbols = !_symbols;
		_shift = false;
		Rebuild();
	}

	public static void ToggleShift()
	{
		if (!_symbols)
		{
			_shift = !_shift;
			Rebuild();
		}
	}

	internal static void Type(string s)
	{
		SyncCaret();
		TextBox target = _target;
		if (target != null && (target.MaxLength <= 0 || target.Text.Length + s.Length <= target.MaxLength))
		{
			target.Text = target.Text.Insert(Math.Clamp(_caret, 0, target.Text.Length), s);
			_caret += s.Length;
			if (_shift && s.Length == 1 && char.IsLetter(s[0]))
			{
				_shift = false;
				Rebuild();
			}
			AfterEdit();
		}
	}

	internal static void AfterEdit()
	{
		if (_target != null)
		{
			_target.CaretIndex = Math.Clamp(_caret, 0, _target.Text.Length);
		}
		OverlayTextBoxHelper.CaretMoved();
	}

	internal static void BuildKeys()
	{
		if (_rows != null)
		{
			_rows.Children.Clear();
			(string, string)[][] array = (_symbols ? SymbolRows : LetterRows);
			StackPanel stackPanel = Row();
			stackPanel.Children.Add(KeyButton(StringDecryptor.Decode_2441(), null, 105.2, 56.0, SpecialBg, Cancel));
			AddChars(stackPanel, array[0]);
			stackPanel.Children.Add(KeyButton(StringDecryptor.Decode_0(), StringDecryptor.Decode_447(), 105.2, 56.0, SpecialBg, Backspace, flat: false, StringDecryptor.Decode_2442()));
			StackPanel stackPanel2 = Row();
			stackPanel2.Children.Add(KeyButton(_symbols ? StringDecryptor.Decode_2444() : StringDecryptor.Decode_2443(), StringDecryptor.Decode_2445(), 105.2, 56.0, SpecialBg, ToggleSymbols));
			AddChars(stackPanel2, array[1]);
			stackPanel2.Children.Add(KeyButton(StringDecryptor.Decode_0(), StringDecryptor.Decode_2446(), 105.2, 56.0, SpecialBg, Enter, flat: false, StringDecryptor.Decode_2447()));
			StackPanel stackPanel3 = Row();
			string icon = (_symbols ? null : (_shift ? StringDecryptor.Decode_2449() : StringDecryptor.Decode_2448()));
			stackPanel3.Children.Add(KeyButton(StringDecryptor.Decode_0(), _symbols ? null : StringDecryptor.Decode_2450(), 105.2, 56.0, SpecialBg, ToggleShift, flat: false, icon));
			AddChars(stackPanel3, array[2]);
			stackPanel3.Children.Add(KeyButton(StringDecryptor.Decode_0(), _symbols ? null : StringDecryptor.Decode_2450(), 105.2, 56.0, SpecialBg, ToggleShift, flat: false, icon));
			StackPanel stackPanel4 = Row();
			stackPanel4.Children.Add(KeyButton(StringDecryptor.Decode_0(), StringDecryptor.Decode_2451(), 105.2, 56.0, SpecialBg, CaretLeft, flat: false, StringDecryptor.Decode_2452()));
			stackPanel4.Children.Add(KeyButton(StringDecryptor.Decode_0(), StringDecryptor.Decode_2453(), 674.0, 56.0, KeyBg, Space));
			stackPanel4.Children.Add(KeyButton(StringDecryptor.Decode_0(), StringDecryptor.Decode_2454(), 105.2, 56.0, SpecialBg, CaretRight, flat: false, StringDecryptor.Decode_2455()));
			StackPanel[] array2 = new StackPanel[4] { stackPanel, stackPanel2, stackPanel3, stackPanel4 };
			foreach (StackPanel element in array2)
			{
				_rows.Children.Add(element);
			}
		}
	}

	internal static void AddChars(StackPanel row, (string Main, string Sub)[] keys)
	{
		for (int i = 0; i < keys.Length; i++)
		{
			(string Main, string Sub) tuple = keys[i];
			string item = tuple.Main;
			string item2 = tuple.Sub;
			string ch = ((_shift && item.Length == 1 && char.IsLetter(item[0])) ? item.ToUpperInvariant() : item);
			Button button = KeyButton(ch, null, 62.0, 56.0, KeyBg, delegate
			{
				Type(ch);
			});
			if (item2.Trim().Length > 0 && button.Content is Grid grid)
			{
				grid.Children.Add(new TextBlock
				{
					Text = item2,
					FontSize = 13.0,
					Foreground = SubInk,
					Margin = new Thickness(6.0, 3.0, 0.0, 0.0),
					HorizontalAlignment = HorizontalAlignment.Left,
					VerticalAlignment = VerticalAlignment.Top
				});
			}
			row.Children.Add(button);
		}
	}

	internal static void Rebuild()
	{
		Point? at = GamepadFocus.CurrentCenterIn(_panel);
		BuildKeys();
		_panel?.UpdateLayout();
		if (_panel != null)
		{
			GamepadFocus.SelectNearestIn(_panel, at);
		}
	}

	internal static StackPanel Row()
	{
		return new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Center
		};
	}

	internal static Button KeyButton(string label, string? badge, double width, double height, Brush bg, Action press, bool flat = false, string? icon = null)
	{
		Grid grid = new Grid();
		if (icon != null)
		{
			grid.Children.Add(MaterialIcons.Icon(icon, 26.0, Ink));
		}
		else
		{
			grid.Children.Add(new TextBlock
			{
				Text = label,
				FontSize = ((label.Length > 2) ? 17 : 22),
				Foreground = Ink,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		if (badge != null)
		{
			grid.Children.Add(new Border
			{
				Background = BadgeBg,
				CornerRadius = new CornerRadius((badge.Length > 1) ? 4 : 9),
				MinWidth = 18.0,
				Height = 18.0,
				Padding = new Thickness((badge.Length > 1) ? 4 : 0, 0.0, (badge.Length > 1) ? 4 : 0, 0.0),
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Top,
				Margin = new Thickness(0.0, 5.0, 5.0, 0.0),
				Child = new TextBlock
				{
					Text = badge,
					FontSize = 10.5,
					FontWeight = FontWeights.Bold,
					Foreground = Brushes.White,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				}
			});
		}
		Button b = new Button
		{
			Content = grid,
			Width = width,
			Height = height,
			Margin = new Thickness(3.0),
			Focusable = false,
			Background = bg,
			BorderBrush = (flat ? Brushes.Transparent : KeyBorder),
			Cursor = Cursors.Hand,
			Template = KeyTemplate
		};
		b.Tag = press;
		b.Click += delegate
		{
			press();
		};
		b.MouseEnter += delegate
		{
			b.Background = HoverBg;
		};
		b.MouseLeave += delegate
		{
			b.Background = bg;
		};
		b.PreviewMouseLeftButtonDown += delegate
		{
			b.Background = PressBg;
		};
		b.PreviewMouseLeftButtonUp += delegate
		{
			b.Background = (b.IsMouseOver ? HoverBg : bg);
		};
		return b;
	}

	internal static ControlTemplate? Parse(string xaml)
	{
		try
		{
			return (ControlTemplate)XamlReader.Parse(xaml);
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal static (string, string)[] Pairs(string main, string sub)
	{
		(string, string)[] array = new(string, string)[main.Length];
		for (int i = 0; i < main.Length; i++)
		{
			array[i] = (main[i].ToString(), (i < sub.Length) ? sub[i].ToString() : StringDecryptor.Decode_0());
		}
		return array;
	}

	internal static Brush Frozen(Color c)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(c);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}
}
