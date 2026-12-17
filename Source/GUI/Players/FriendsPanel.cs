using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;
using ns4;

namespace TorioClient.GUI.Players;

internal sealed class FriendsPanel : StackPanel
{
	private readonly WrapPanel _cards = new WrapPanel
	{
		Orientation = Orientation.Horizontal,
		Margin = new Thickness(-3.0, 0.0, -3.0, 0.0)
	};

	private readonly Button _clear;

	private readonly double _cardWidth;

	private readonly Dictionary<string, Action> _nameUpdaters = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);

	private bool _live;

	private static bool _savingOnChange;

	public static UIElement CreateSafe(double cardWidth = 196.0)
	{
		try
		{
			return new FriendsPanel(cardWidth);
		}
		catch (Exception)
		{
			return new TextBlock
			{
				Text = StringDecryptor.Decode_2483(),
				Foreground = PlayerUi.Dim,
				FontSize = 11.0
			};
		}
	}

	public FriendsPanel(double cardWidth)
	{
		_cardWidth = cardWidth;
		base.Children.Add(_cards);
		_clear = PlayerUi.SmallButton(StringDecryptor.Decode_2407(), PlayerUi.Dim);
		_clear.HorizontalAlignment = HorizontalAlignment.Right;
		_clear.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		_clear.Click += delegate
		{
			if (Class841.smethod_3928().method_2078().Count != 0)
			{
				Class841.smethod_3928().method_2073();
				NotificationManager.ShowNotification(StringDecryptor.Decode_3778(), 2.0);
			}
		};
		base.Children.Add(_clear);
		base.Loaded += delegate
		{
			Class841.smethod_3928().method_2066(OnFriendsChanged);
			Class841.smethod_3928().method_2065(OnFriendsChanged);
			Live(base.IsVisible);
			Rebuild();
		};
		base.Unloaded += delegate
		{
			Class841.smethod_3928().method_2066(OnFriendsChanged);
			Live(on: false);
		};
		base.IsVisibleChanged += delegate
		{
			Live(base.IsVisible && base.IsLoaded);
		};
		Rebuild();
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
				Class997.smethod_4638(OnFaceChanged);
			}
			else
			{
				Class995.smethod_4634();
				Class995.smethod_4631(OnNearbyChanged);
				Class997.smethod_4639(OnFaceChanged);
			}
		}
	}

	private void OnFriendsChanged()
	{
		Ui(Rebuild);
	}

	private void OnNearbyChanged()
	{
		Ui(UpdateNames);
	}

	private void OnFaceChanged(string name)
	{
		if (Class841.smethod_3928().method_2069(name))
		{
			Ui(Rebuild);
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

	internal static void SaveOnEveryChange()
	{
		if (_savingOnChange)
		{
			return;
		}
		_savingOnChange = true;
		Class841.smethod_3928().method_2065(delegate
		{
			Dispatcher dispatcher = Application.Current?.Dispatcher;
			if (dispatcher == null || dispatcher.CheckAccess())
			{
				Save();
			}
			else
			{
				dispatcher.BeginInvoke(new Action(Save));
			}
		});
	}

	private static void Save()
	{
		Class7 @class = Class7.smethod_1();
		@class.method_20(StringDecryptor.Decode_222(), StringDecryptor.Decode_223(), Class841.smethod_3928().method_2078());
		@class.method_20(StringDecryptor.Decode_222(), StringDecryptor.Decode_224(), Class841.smethod_3928().method_2077());
	}

	private void Rebuild()
	{
		_cards.Children.Clear();
		_nameUpdaters.Clear();
		List<string> list = Class841.smethod_3928().method_2078();
		_clear.Visibility = ((list.Count == 0) ? Visibility.Collapsed : Visibility.Visible);
		_cards.Visibility = ((list.Count == 0) ? Visibility.Collapsed : Visibility.Visible);
		if (list.Count == 0)
		{
			return;
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		foreach (string item in list)
		{
			_cards.Children.Add(CardFor(item));
		}
	}

	private FrameworkElement CardFor(string name)
	{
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
		FrameworkElement frameworkElement = PlayerUi.Avatar(name, 40.0);
		frameworkElement.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock nameText = McText.Create(PlayerUi.RawName(name), 12.5, PlayerUi.Text, FontWeights.SemiBold);
		stackPanel.Children.Add(nameText);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
		};
		Button button = PlayerUi.CloseButton(20.0);
		button.HorizontalAlignment = HorizontalAlignment.Right;
		button.Click += delegate
		{
			Class841.smethod_3928().method_2071(name);
			NotificationManager.ShowNotification(StringDecryptor.Decode_2819() + name, 2.0);
		};
		CheckBox cape = new CheckBox
		{
			IsChecked = Class841.smethod_3928().method_2074(name),
			VerticalAlignment = VerticalAlignment.Center
		};
		cape.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2118());
		cape.Click += delegate
		{
			Class841.smethod_3928().method_2076(name, cape.IsChecked == true);
		};
		button.Margin = new Thickness(0.0);
		stackPanel2.Children.Add(cape);
		stackPanel2.Children.Add(button);
		Grid.SetColumn(frameworkElement, 0);
		Grid.SetColumn(stackPanel, 1);
		Grid.SetColumn(stackPanel2, 2);
		grid.Children.Add(frameworkElement);
		grid.Children.Add(stackPanel);
		grid.Children.Add(stackPanel2);
		Border result = new Border
		{
			Width = _cardWidth,
			Background = PlayerUi.Card,
			BorderBrush = PlayerUi.CardBorder,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(9.0),
			Padding = new Thickness(8.0, 7.0, 8.0, 7.0),
			Margin = new Thickness(3.0),
			Child = grid
		};
		Update();
		_nameUpdaters[name] = Update;
		return result;
		void Update()
		{
			McText.Fill(nameText, PlayerUi.RawName(name));
		}
	}

	private void UpdateNames()
	{
		foreach (Action value in _nameUpdaters.Values)
		{
			value();
		}
	}
}
