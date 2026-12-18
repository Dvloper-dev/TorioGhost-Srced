using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Players;
using ns3;
using ns4;

namespace TorioClient.GUI;

internal sealed class NameSpoofListPanel : StackPanel
{
	internal StackPanel _rows = new StackPanel();

	internal Dictionary<TextBox, Action> _onLeave = new Dictionary<TextBox, Action>();

	internal Window? _window;

	internal bool _subscribed;

	internal bool _live;

	internal bool _refreshPending;

	internal static readonly string[] Starts = new string[16]
	{
		StringDecryptor.Decode_2408(),
		StringDecryptor.Decode_2409(),
		StringDecryptor.Decode_2410(),
		StringDecryptor.Decode_2411(),
		StringDecryptor.Decode_2412(),
		StringDecryptor.Decode_2413(),
		StringDecryptor.Decode_2414(),
		StringDecryptor.Decode_2415(),
		StringDecryptor.Decode_2416(),
		StringDecryptor.Decode_2417(),
		StringDecryptor.Decode_2418(),
		StringDecryptor.Decode_2419(),
		StringDecryptor.Decode_2420(),
		StringDecryptor.Decode_2421(),
		StringDecryptor.Decode_2422(),
		StringDecryptor.Decode_2423()
	};

	internal static readonly string[] Ends = new string[14]
	{
		StringDecryptor.Decode_2424(),
		StringDecryptor.Decode_2425(),
		StringDecryptor.Decode_2426(),
		StringDecryptor.Decode_2427(),
		StringDecryptor.Decode_2428(),
		StringDecryptor.Decode_2429(),
		StringDecryptor.Decode_2430(),
		StringDecryptor.Decode_2431(),
		StringDecryptor.Decode_2432(),
		StringDecryptor.Decode_2433(),
		StringDecryptor.Decode_2434(),
		StringDecryptor.Decode_2435(),
		StringDecryptor.Decode_2436(),
		StringDecryptor.Decode_2437()
	};

	internal static readonly Random Rng = new Random();

	public static UIElement CreateSafe()
	{
		try
		{
			return new NameSpoofListPanel();
		}
		catch (Exception)
		{
			return new TextBlock
			{
				Text = StringDecryptor.Decode_2403(),
				Foreground = PlayerUi.Dim,
				FontSize = 11.0
			};
		}
	}

	public NameSpoofListPanel()
	{
		base.Margin = new Thickness(0.0, 4.0, 0.0, 2.0);
		base.Children.Add(_rows);
		base.Loaded += delegate
		{
			if (!_subscribed)
			{
				Class793.smethod_3746(OnChanged);
				_subscribed = true;
			}
			HookWindowClicks(on: true);
			Live(base.IsVisible);
			Refresh();
		};
		base.IsVisibleChanged += delegate
		{
			if (!base.IsVisible)
			{
				LeaveTyping();
			}
			Live(base.IsVisible && base.IsLoaded);
		};
		base.Unloaded += delegate
		{
			Class793.smethod_3747(OnChanged);
			_subscribed = false;
			HookWindowClicks(on: false);
			Live(on: false);
		};
		Refresh();
	}

	internal void Live(bool on)
	{
		if (on != _live)
		{
			_live = on;
			if (on)
			{
				Class995.smethod_4633();
				Class997.smethod_4638(OnFaceChanged);
			}
			else
			{
				Class995.smethod_4634();
				Class997.smethod_4639(OnFaceChanged);
			}
		}
	}

	internal void OnFaceChanged(string name)
	{
		if (Class793.smethod_3755(name) != null)
		{
			Ui(Refresh);
		}
	}

	internal void OnChanged()
	{
		Ui(Refresh);
	}

	internal void Ui(Action a)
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

	internal static string RandomAlias(string real)
	{
		int num = ((real.Length >= 3) ? Math.Min(real.Length, 16) : 16);
		for (int i = 0; i < 20; i++)
		{
			string text = Starts[Rng.Next(Starts.Length)] + Ends[Rng.Next(Ends.Length)];
			if (Rng.Next(3) > 0)
			{
				text += Rng.Next(10, 1000);
			}
			if (text.Length > num)
			{
				text = text.Substring(0, num);
			}
			if (text.Length >= Math.Min(3, num) && !string.Equals(text, real, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		return StringDecryptor.Decode_2404() + Rng.Next(10, 99);
	}

	internal void HookWindowClicks(bool on)
	{
		if (on)
		{
			if (_window == null)
			{
				_window = Window.GetWindow(this);
				_window?.AddHandler(UIElement.PreviewMouseDownEvent, new MouseButtonEventHandler(OnWindowMouseDown), handledEventsToo: true);
			}
		}
		else if (_window != null)
		{
			_window.RemoveHandler(UIElement.PreviewMouseDownEvent, new MouseButtonEventHandler(OnWindowMouseDown));
			_window = null;
		}
	}

	internal void OnWindowMouseDown(object sender, MouseButtonEventArgs e)
	{
		TextBox textBox = TypingBox();
		if (textBox != null && e.OriginalSource is DependencyObject src && !IsWithin(src, textBox))
		{
			LeaveTyping();
		}
	}

	internal static bool IsWithin(DependencyObject src, DependencyObject scope)
	{
		for (DependencyObject dependencyObject = src; dependencyObject != null; dependencyObject = ((dependencyObject is Visual || dependencyObject is Visual3D) ? VisualTreeHelper.GetParent(dependencyObject) : LogicalTreeHelper.GetParent(dependencyObject)))
		{
			if (dependencyObject == scope)
			{
				return true;
			}
		}
		return false;
	}

	internal TextBox? TypingBox()
	{
		TextBox activeBox = OverlayTextBoxHelper.ActiveBox;
		if (activeBox != null && _onLeave.ContainsKey(activeBox))
		{
			return activeBox;
		}
		if (!(Keyboard.FocusedElement is TextBox textBox) || !_onLeave.ContainsKey(textBox))
		{
			return null;
		}
		return textBox;
	}

	internal void LeaveTyping()
	{
		TextBox textBox = TypingBox();
		if (textBox != null && _onLeave.TryGetValue(textBox, out Action value))
		{
			value();
		}
		ReleaseFocus();
		if (_refreshPending)
		{
			base.Dispatcher.BeginInvoke(new Action(Refresh));
		}
	}

	internal void ReleaseFocus()
	{
		TextBox activeBox = OverlayTextBoxHelper.ActiveBox;
		if (activeBox != null && IsAncestorOf(activeBox))
		{
			OverlayTextBoxHelper.StopListening();
		}
		if (Keyboard.FocusedElement is Visual descendant && IsAncestorOf(descendant))
		{
			Keyboard.ClearFocus();
		}
	}

	internal static Button RandomButton()
	{
		Button button = PlayerUi.SmallButton(StringDecryptor.Decode_0(), PlayerUi.Text);
		button.Content = MaterialIcons.Icon(StringDecryptor.Decode_2405(), 16.0, PlayerUi.Text);
		button.Width = 24.0;
		button.Height = 24.0;
		button.Padding = new Thickness(0.0);
		return button;
	}

	internal void Refresh()
	{
		if (TypingBox() != null)
		{
			_refreshPending = true;
			return;
		}
		_refreshPending = false;
		_onLeave.Clear();
		_rows.Children.Clear();
		List<Class793.Class794> list = Class793.smethod_3749();
		if (list.Count == 0)
		{
			return;
		}
		foreach (Class793.Class794 item in list)
		{
			Class793.Class794 e = item;
			string real = e.method_2023();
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
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			FrameworkElement frameworkElement = PlayerUi.Avatar(real, 28.0);
			frameworkElement.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
			StackPanel stackPanel = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			TextBlock element = McText.Create(PlayerUi.RawName(real), 11.5, PlayerUi.Text, FontWeights.SemiBold);
			stackPanel.Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = StringDecryptor.Decode_1918(),
				Foreground = PlayerUi.Dim,
				Margin = new Thickness(6.0, 0.0, 6.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			var (element3, aliasBox) = PlayerUi.Input(StringDecryptor.Decode_2406());
			aliasBox.Text = e.method_2025();
			aliasBox.Foreground = PlayerUi.Accent;
			aliasBox.FontWeight = FontWeights.SemiBold;
			aliasBox.MaxLength = 32;
			_onLeave[aliasBox] = Commit;
			aliasBox.LostKeyboardFocus += delegate
			{
				if (_onLeave.ContainsKey(aliasBox))
				{
					Commit();
				}
			};
			OverlayTextBoxHelper.Attach(aliasBox, delegate
			{
				Commit();
				ReleaseFocus();
				Refresh();
			}, delegate
			{
				aliasBox.Text = e.method_2025();
			});
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			Button button = RandomButton();
			button.Click += delegate
			{
				string text = RandomAlias(real);
				if (Class793.smethod_3750(real, text))
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_1989() + real + StringDecryptor.Decode_1991() + text, 2.0);
				}
			};
			Button button2 = PlayerUi.CloseButton();
			button2.Margin = new Thickness(4.0, 0.0, 0.0, 0.0);
			button2.Click += delegate
			{
				Class793.smethod_3751(real);
			};
			stackPanel2.Children.Add(button);
			stackPanel2.Children.Add(button2);
			Grid.SetColumn(frameworkElement, 0);
			Grid.SetColumn(stackPanel, 1);
			Grid.SetColumn(element2, 2);
			Grid.SetColumn(element3, 3);
			Grid.SetColumn(stackPanel2, 4);
			grid.Children.Add(frameworkElement);
			grid.Children.Add(stackPanel);
			grid.Children.Add(element2);
			grid.Children.Add(element3);
			grid.Children.Add(stackPanel2);
			_rows.Children.Add(new Border
			{
				Background = PlayerUi.Row,
				BorderBrush = PlayerUi.RowBorder,
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(7.0),
				Padding = new Thickness(6.0, 5.0, 5.0, 5.0),
				Margin = new Thickness(0.0, 2.0, 0.0, 2.0),
				Child = grid
			});
			void Commit()
			{
				string text = aliasBox.Text.Trim();
				if (text.Length == 0)
				{
					aliasBox.Text = e.method_2025();
				}
				else if (!(text == e.method_2025()))
				{
					_onLeave.Remove(aliasBox);
					if (Class793.smethod_3750(real, text))
					{
						NotificationManager.ShowNotification(StringDecryptor.Decode_1989() + real + StringDecryptor.Decode_1991() + text, 2.0);
					}
				}
			}
		}
		Button button3 = PlayerUi.SmallButton(StringDecryptor.Decode_2407(), PlayerUi.Dim);
		button3.HorizontalAlignment = HorizontalAlignment.Right;
		button3.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		button3.Click += delegate
		{
			Class793.smethod_3752();
		};
		_rows.Children.Add(button3);
	}
}
