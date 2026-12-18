using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Players;
using ns3;
using ns4;

namespace TorioClient.GUI;

internal static class ServerProfilesPanel
{
	internal static string? _open;

	internal static string _typed = StringDecryptor.Decode_0();

	public static bool IsOpen(string profile)
	{
		return string.Equals(_open, profile, StringComparison.OrdinalIgnoreCase);
	}

	public static void Toggle(string profile)
	{
		_open = (IsOpen(profile) ? null : profile);
		_typed = StringDecryptor.Decode_0();
	}

	public static TextBlock? Label(string profile)
	{
		IReadOnlyList<string> readOnlyList = Class1008.smethod_4681(profile);
		if (readOnlyList.Count == 0)
		{
			return null;
		}
		TextBlock textBlock = new TextBlock();
		textBlock.Text = string.Join(StringDecryptor.Decode_248(), readOnlyList.Select(Class1008.smethod_4679));
		textBlock.FontSize = 11.0;
		textBlock.Margin = new Thickness(10.0, 1.0, 8.0, 0.0);
		textBlock.Opacity = 0.9;
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		return textBlock;
	}

	public static FrameworkElement Chips(string profile)
	{
		HashSet<string> hashSet = Class1008.smethod_4681(profile).ToHashSet();
		WrapPanel wrapPanel = new WrapPanel();
		foreach (string item in Class1008.smethod_4682())
		{
			string server = item;
			bool on = hashSet.Contains(item);
			Button button = PlayerUi.SmallButton(Class1008.smethod_4679(item), Brushes.White, hover: false);
			button.Margin = new Thickness(0.0, 0.0, 6.0, 6.0);
			button.Padding = new Thickness(10.0, 3.0, 10.0, 3.0);
			if (on)
			{
				button.SetResourceReference(Control.BackgroundProperty, StringDecryptor.Decode_856());
				button.BorderThickness = new Thickness(0.0);
				button.Padding = new Thickness(11.0, 4.0, 11.0, 4.0);
			}
			else
			{
				button.SetResourceReference(Control.ForegroundProperty, StringDecryptor.Decode_384());
			}
			button.Click += delegate(object _, RoutedEventArgs e)
			{
				e.Handled = true;
				Class1008.smethod_4684(server, profile, !on);
			};
			wrapPanel.Children.Add(button);
		}
		TextBlock textBlock = new TextBlock
		{
			Text = StringDecryptor.Decode_2469(),
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		StackPanel stackPanel = new StackPanel();
		stackPanel.Background = Brushes.Transparent;
		stackPanel.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		stackPanel.Cursor = Cursors.Arrow;
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(wrapPanel);
		stackPanel.Children.Add(AddRow(profile));
		stackPanel.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
		};
		stackPanel.MouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
		};
		return stackPanel;
	}

	internal static FrameworkElement AddRow(string profile)
	{
		var (host, box) = PlayerUi.Input(VectorHelper.smethod_4148(StringDecryptor.Decode_2470()));
		box.MaxLength = 253;
		box.Text = _typed;
		box.TextChanged += delegate
		{
			_typed = box.Text;
		};
		host.Width = 200.0;
		host.Margin = new Thickness(0.0, 0.0, 6.0, 6.0);
		OverlayTextBoxHelper.Attach(box, delegate
		{
			box.Dispatcher.BeginInvoke(new Action(AddTyped));
		}, delegate
		{
			box.Text = StringDecryptor.Decode_0();
		});
		Button button = AddButton(VectorHelper.smethod_4148(StringDecryptor.Decode_2471()));
		button.Click += delegate(object _, RoutedEventArgs e)
		{
			e.Handled = true;
			AddTyped();
		};
		Button current = AddButton(StringDecryptor.Decode_0());
		ShowCurrent();
		current.Click += delegate(object _, RoutedEventArgs e)
		{
			e.Handled = true;
			string sproperty_ = Class1008.sproperty_19;
			if (sproperty_ != null)
			{
				Class1008.smethod_4684(sproperty_, profile, true);
			}
		};
		Action changed = delegate
		{
			current.Dispatcher.BeginInvoke(new Action(ShowCurrent));
		};
		current.Loaded += delegate
		{
			Class1008.smethod_4691(changed);
			Class1008.smethod_4690(changed);
			ShowCurrent();
		};
		current.Unloaded += delegate
		{
			Class1008.smethod_4691(changed);
		};
		return new WrapPanel
		{
			Children = 
			{
				(UIElement)host,
				(UIElement)button,
				(UIElement)current
			}
		};
		static Button AddButton(string text)
		{
			Button button2 = PlayerUi.SmallButton(text, Brushes.White, hover: false);
			button2.Height = 26.0;
			button2.Margin = new Thickness(0.0, 0.0, 6.0, 6.0);
			button2.Padding = new Thickness(10.0, 3.0, 10.0, 3.0);
			return button2;
		}
		void AddTyped()
		{
			if (box.Text.Trim().Length != 0)
			{
				string text = Class1008.smethod_4676(box.Text);
				if (text == null)
				{
					host.BorderBrush = Brushes.Red;
				}
				else
				{
					box.Text = StringDecryptor.Decode_0();
					Class1008.smethod_4684(text, profile, true);
				}
			}
		}
		void ShowCurrent()
		{
			string sproperty_ = Class1008.sproperty_19;
			string text = VectorHelper.smethod_4148(StringDecryptor.Decode_3777());
			current.Content = ((sproperty_ == null) ? text : (text + StringDecryptor.Decode_16() + Class1008.smethod_4679(sproperty_) + StringDecryptor.Decode_49()));
			current.IsEnabled = sproperty_ != null && !Class1008.smethod_4678(profile, sproperty_);
			current.Opacity = (current.IsEnabled ? 1.0 : 0.45);
		}
	}
}
