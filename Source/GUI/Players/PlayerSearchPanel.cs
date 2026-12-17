using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;

namespace TorioClient.GUI.Players;

internal sealed class PlayerSearchPanel : StackPanel
{
	private sealed record Match(string Name, string Raw)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3779());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(StringDecryptor.Decode_1721());
			builder.Append((object?)Name);
			builder.Append(StringDecryptor.Decode_3265());
			builder.Append((object?)Raw);
			return true;
		}
	}

	private const int MaxShown = 12;

	private const int RecentScan = 500;

	private readonly TextBox _box;

	private readonly Border _host;

	private readonly StackPanel _rows = new StackPanel
	{
		Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
	};

	private readonly ScrollViewer _results = new ScrollViewer
	{
		MaxHeight = 300.0,
		VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
		HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
	};

	private readonly Border _dropdown;

	private bool _open = true;

	private Window? _window;

	private readonly Dictionary<string, Action> _updaters = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);

	private string _shownKey = StringDecryptor.Decode_0();

	private bool _live;

	private static readonly Brush DropdownBg = Frozen(Color.FromRgb(22, 22, 30));

	internal void SetClearButtonScale(double s)
	{
		Button button = PlayerUi.ClearButtonOf(_host);
		if (button != null)
		{
			button.LayoutTransform = ((Math.Abs(s - 1.0) < 0.001) ? Transform.Identity : new ScaleTransform(s, s));
		}
	}

	public static UIElement CreateSafe()
	{
		try
		{
			return new PlayerSearchPanel();
		}
		catch (Exception)
		{
			return new TextBlock
			{
				Text = StringDecryptor.Decode_2484(),
				Foreground = PlayerUi.Dim,
				FontSize = 11.0
			};
		}
	}

	public PlayerSearchPanel()
	{
		(Border, TextBox) tuple = PlayerUi.Input(Class885.smethod_4148(StringDecryptor.Decode_2485()), 34.0, 12.0, searchIcon: true, clearButton: true, themed: true);
		Border item = tuple.Item1;
		TextBox box = tuple.Item2;
		_box = box;
		_host = item;
		box.MaxLength = 32;
		box.TextChanged += delegate
		{
			Rebuild(force: true);
			_results.ScrollToTop();
		};
		OverlayTextBoxHelper.Attach(box, null, delegate
		{
			box.Text = StringDecryptor.Decode_0();
		});
		base.Children.Add(item);
		_results.Content = _rows;
		if (PlayerUi.ThinScroll != null)
		{
			_results.Style = PlayerUi.ThinScroll;
		}
		_dropdown = new Border
		{
			Background = DropdownBg,
			BorderBrush = PlayerUi.CardBorder,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(5.0, 0.0, 5.0, 5.0),
			Child = _results,
			Visibility = Visibility.Collapsed,
			Effect = new DropShadowEffect
			{
				BlurRadius = 18.0,
				ShadowDepth = 4.0,
				Opacity = 0.55,
				Color = Colors.Black
			}
		};
		Canvas canvas = new Canvas
		{
			Height = 0.0,
			ClipToBounds = false,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
		canvas.Children.Add(_dropdown);
		base.SizeChanged += delegate
		{
			_dropdown.Width = base.ActualWidth;
		};
		base.Children.Add(canvas);
		item.PreviewMouseDown += delegate
		{
			SetOpen(open: true);
		};
		box.TextChanged += delegate
		{
			SetOpen(open: true);
		};
		base.Loaded += delegate
		{
			_window = Window.GetWindow(this);
			if (_window != null)
			{
				_window.PreviewMouseDown += OnWindowMouseDown;
			}
		};
		base.Unloaded += delegate
		{
			if (_window != null)
			{
				_window.PreviewMouseDown -= OnWindowMouseDown;
			}
			_window = null;
		};
		base.Loaded += delegate
		{
			Live(base.IsVisible);
		};
		base.Unloaded += delegate
		{
			Live(on: false);
		};
		base.IsVisibleChanged += delegate
		{
			Live(base.IsVisible && base.IsLoaded);
		};
		Rebuild(force: true);
	}

	private static Brush Frozen(Color c)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(c);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	private void OnWindowMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (!Inside(e.OriginalSource as DependencyObject))
		{
			SetOpen(open: false);
		}
	}

	private bool Inside(DependencyObject? d)
	{
		while (d != null)
		{
			if (d == this)
			{
				return true;
			}
			d = ((d is Visual) ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d));
		}
		return false;
	}

	private void SetOpen(bool open)
	{
		_open = open;
		UpdateShown();
	}

	private void UpdateShown()
	{
		_dropdown.Visibility = ((!_open || _box.Text.Trim().Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void Live(bool on)
	{
		if (on != _live)
		{
			_live = on;
			if (on)
			{
				Class995.smethod_4633();
				Class995.smethod_4630(OnNearbyChanged);
				Class841.smethod_3928().method_2065(OnListsChanged);
				Class793.smethod_3746(OnListsChanged);
				Class997.smethod_4638(OnFaceChanged);
				Rebuild(force: true);
			}
			else
			{
				Class995.smethod_4634();
				Class995.smethod_4631(OnNearbyChanged);
				Class841.smethod_3928().method_2066(OnListsChanged);
				Class793.smethod_3747(OnListsChanged);
				Class997.smethod_4639(OnFaceChanged);
			}
		}
	}

	private void OnNearbyChanged()
	{
		Ui(delegate
		{
			Rebuild(force: false);
		});
	}

	private void OnListsChanged()
	{
		Ui(delegate
		{
			Rebuild(force: true);
		});
	}

	private void OnFaceChanged(string name)
	{
		if (_updaters.ContainsKey(name))
		{
			Ui(delegate
			{
				Rebuild(force: true);
			});
		}
	}

	private void Ui(Action a)
	{
		if (base.Dispatcher.CheckAccess())
		{
			a();
		}
		else
		{
			base.Dispatcher.BeginInvoke(a);
		}
	}

	private List<Match> Find(string typed)
	{
		List<Match> list = new List<Match>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (Class994 item in Class995.smethod_4629())
		{
			if (hashSet.Add(item.method_2483()))
			{
				list.Add(new Match(item.method_2483(), item.method_2485()));
			}
		}
		foreach (var (text, raw, _) in Class997.smethod_4644(500))
		{
			if (hashSet.Add(text))
			{
				list.Add(new Match(text, raw));
			}
		}
		return (from x in (from m in list
				select (m: m, r: Rank(m)) into x
				where x.r >= 0
				orderby x.r
				select x).ThenBy<(Match, int), string>(((Match m, int r) x) => x.m.Name, StringComparer.OrdinalIgnoreCase).Take(12)
			select x.m).ToList();
		int Rank(Match m)
		{
			if (!m.Name.StartsWith(typed, StringComparison.OrdinalIgnoreCase))
			{
				if (!m.Name.Contains(typed, StringComparison.OrdinalIgnoreCase))
				{
					return -1;
				}
				return 1;
			}
			return 0;
		}
	}

	private void Rebuild(bool force)
	{
		string text = _box.Text.Trim();
		List<Match> list = ((text.Length == 0) ? new List<Match>() : Find(text));
		string text2 = text + StringDecryptor.Decode_488() + string.Join(StringDecryptor.Decode_504(), list.Select((Match m) => m.Name));
		if (!force && text2 == _shownKey)
		{
			foreach (Action value in _updaters.Values)
			{
				value();
			}
			return;
		}
		_shownKey = text2;
		_rows.Children.Clear();
		_updaters.Clear();
		UpdateShown();
		if (text.Length == 0)
		{
			return;
		}
		if (list.Count == 0)
		{
			_rows.Children.Add(new TextBlock
			{
				Text = StringDecryptor.Decode_2486() + text + StringDecryptor.Decode_339(),
				Foreground = PlayerUi.Dim,
				FontSize = 11.5,
				FontStyle = FontStyles.Italic,
				Margin = new Thickness(4.0),
				TextWrapping = TextWrapping.Wrap
			});
			return;
		}
		foreach (Match item in list)
		{
			_rows.Children.Add(RowFor(item));
		}
	}

	private FrameworkElement RowFor(Match m)
	{
		string name = m.Name;
		bool friend = Class841.smethod_3928().method_2069(name);
		string text = Class793.smethod_3755(name);
		bool spoofed = Class793.smethod_3754(name);
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		FrameworkElement frameworkElement = PlayerUi.Avatar(name, 30.0);
		frameworkElement.Margin = new Thickness(0.0, 0.0, 9.0, 0.0);
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		TextBlock nameText = McText.Create(PlayerUi.RawName(name), 12.0, PlayerUi.Text, FontWeights.SemiBold);
		stackPanel2.Children.Add(nameText);
		if (friend)
		{
			stackPanel2.Children.Add(PlayerUi.Badge(StringDecryptor.Decode_2487(), PlayerUi.Online, PlayerUi.Field));
		}
		if (text != null)
		{
			stackPanel2.Children.Add(PlayerUi.Badge(text, PlayerUi.Accent, PlayerUi.AccentSoft));
		}
		stackPanel.Children.Add(stackPanel2);
		Update();
		_updaters[name] = Update;
		StackPanel stackPanel3 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0)
		};
		Button button = PlayerUi.SmallButton(friend ? StringDecryptor.Decode_2489() : StringDecryptor.Decode_2488(), friend ? PlayerUi.Online : PlayerUi.Text);
		button.Click += delegate
		{
			if (friend)
			{
				Class841.smethod_3928().method_2071(name);
			}
			else
			{
				Class841.smethod_3928().method_2070(name);
			}
			NotificationManager.ShowNotification(friend ? (StringDecryptor.Decode_2819() + name) : (StringDecryptor.Decode_2817() + name), 2.0);
		};
		Button button2 = PlayerUi.SmallButton(spoofed ? StringDecryptor.Decode_2491() : StringDecryptor.Decode_2490(), spoofed ? PlayerUi.Accent : PlayerUi.Text);
		button2.Margin = new Thickness(4.0, 0.0, 0.0, 0.0);
		button2.Click += delegate
		{
			if (spoofed)
			{
				Class793.smethod_3751(name);
				NotificationManager.ShowNotification(StringDecryptor.Decode_1989() + name + StringDecryptor.Decode_1990(), 2.0);
			}
			else if (Class793.smethod_3753(name))
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_3780() + name, 2.0);
			}
		};
		stackPanel3.Children.Add(button);
		stackPanel3.Children.Add(button2);
		Grid.SetColumn(frameworkElement, 0);
		Grid.SetColumn(stackPanel, 1);
		Grid.SetColumn(stackPanel3, 2);
		grid.Children.Add(frameworkElement);
		grid.Children.Add(stackPanel);
		grid.Children.Add(stackPanel3);
		return new Border
		{
			Background = PlayerUi.Card,
			BorderBrush = (friend ? PlayerUi.RowBorder : PlayerUi.CardBorder),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(7.0),
			Padding = new Thickness(6.0, 5.0, 6.0, 5.0),
			Margin = new Thickness(0.0, 2.0, 0.0, 2.0),
			Child = grid
		};
		void Update()
		{
			McText.Fill(nameText, PlayerUi.RawName(name));
		}
	}
}
