using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace TorioClient.GUI.Players;

internal static class PlayerUi
{
	public static readonly Brush Text = Frozen(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static readonly Brush Dim = Frozen(Color.FromRgb(160, 160, 176));

	public static readonly Brush Faint = Frozen(Color.FromRgb(110, 115, 133));

	public static readonly Brush Field = Frozen(Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static readonly Brush FieldBorder = Frozen(Color.FromArgb(64, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static readonly Brush Row = Frozen(Color.FromArgb(34, byte.MaxValue, 64, 129));

	public static readonly Brush RowBorder = Frozen(Color.FromArgb(68, byte.MaxValue, 64, 129));

	public static readonly Brush Card = Frozen(Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static readonly Brush CardBorder = Frozen(Color.FromArgb(34, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static readonly Brush Accent = Frozen(Color.FromRgb(byte.MaxValue, 64, 129));

	public static readonly Brush AccentSoft = Frozen(Color.FromArgb(51, byte.MaxValue, 64, 129));

	public static readonly Brush Online = Frozen(Color.FromRgb(74, 222, 128));

	internal const string Ns = "xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'";

	internal static readonly ControlTemplate? ButtonTemplate = ParseTemplate(StringDecryptor.Decode_2495());

	internal static readonly ControlTemplate? FlatTemplate = ParseTemplate(StringDecryptor.Decode_2496());

	internal static readonly ControlTemplate? ClearTemplate = ParseTemplate(StringDecryptor.Decode_2497());

	public static readonly Style? ThinScroll = ParseStyle(StringDecryptor.Decode_2498());

	internal static Brush Frozen(Color c)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(c);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	internal static Style? ParseStyle(string xaml)
	{
		try
		{
			return (Style)XamlReader.Parse(xaml);
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal static ControlTemplate? ParseTemplate(string xaml)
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

	public static Button SmallButton(string text, Brush fg, bool hover = true)
	{
		Button button = new Button
		{
			FocusVisualStyle = null,
			Content = text,
			Foreground = fg,
			Background = Field,
			BorderBrush = FieldBorder,
			BorderThickness = new Thickness(1.0),
			FontSize = 11.0,
			Padding = new Thickness(8.0, 2.0, 8.0, 2.0),
			Cursor = Cursors.Hand,
			VerticalAlignment = VerticalAlignment.Center
		};
		ControlTemplate controlTemplate = (hover ? ButtonTemplate : FlatTemplate);
		if (controlTemplate != null)
		{
			button.Template = controlTemplate;
		}
		return button;
	}

	public static Button CloseButton(double size = 24.0)
	{
		Button button = SmallButton(StringDecryptor.Decode_0(), Dim);
		button.Width = size;
		button.Height = size;
		button.MinWidth = 0.0;
		button.MinHeight = 0.0;
		button.Padding = new Thickness(0.0);
		button.HorizontalContentAlignment = HorizontalAlignment.Center;
		button.VerticalContentAlignment = VerticalAlignment.Center;
		button.UseLayoutRounding = true;
		button.Content = new Path
		{
			Data = Geometry.Parse(StringDecryptor.Decode_2492()),
			Stroke = Dim,
			StrokeThickness = 1.6,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			Width = 8.0,
			Height = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		return button;
	}

	public static (Border Host, TextBox Box) Input(string hint, double height = 26.0, double fontSize = 11.5, bool searchIcon = false, bool clearButton = false, bool themed = false)
	{
		TextBox box = new TextBox
		{
			FocusVisualStyle = null,
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = Text,
			CaretBrush = Accent,
			FontSize = fontSize,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
			MaxLength = 64,
			VerticalAlignment = VerticalAlignment.Center
		};
		Border frame = new Border
		{
			Background = Field,
			BorderBrush = FieldBorder,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(themed ? 10 : 6),
			Height = height,
			SnapsToDevicePixels = true
		};
		if (themed)
		{
			frame.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_854());
		}
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = (searchIcon ? new GridLength(28.0) : new GridLength(0.0))
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(box, 1);
		if (searchIcon)
		{
			FrameworkElement frameworkElement = Icon(StringDecryptor.Decode_2493(), 15.0, Faint);
			frameworkElement.IsHitTestVisible = false;
			frameworkElement.Margin = new Thickness(4.0, 0.0, 0.0, 0.0);
			grid.Children.Add(frameworkElement);
		}
		if (hint.Length > 0)
		{
			TextBlock hintText = new TextBlock
			{
				Text = hint,
				Foreground = Dim,
				FontSize = fontSize,
				IsHitTestVisible = false,
				Opacity = 0.7,
				Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetColumn(hintText, 1);
			box.TextChanged += delegate
			{
				hintText.Visibility = ((box.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
			};
			grid.Children.Add(hintText);
		}
		grid.Children.Add(box);
		if (clearButton)
		{
			Button clear = new Button
			{
				Width = 20.0,
				Height = 20.0,
				Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
				Cursor = Cursors.Hand,
				FocusVisualStyle = null,
				Focusable = false,
				Visibility = Visibility.Collapsed,
				Template = (ClearTemplate ?? new ControlTemplate(typeof(Button)))
			};
			clear.Click += delegate
			{
				box.Text = StringDecryptor.Decode_0();
				box.Focus();
			};
			box.TextChanged += delegate
			{
				clear.Visibility = ((box.Text.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
			};
			Grid.SetColumn(clear, 2);
			grid.Children.Add(clear);
			frame.Tag = clear;
		}
		frame.Child = grid;
		Paint();
		box.GotKeyboardFocus += delegate
		{
			Paint();
		};
		box.LostKeyboardFocus += delegate
		{
			Paint();
		};
		Action repaint = Paint;
		box.Loaded += delegate
		{
			OverlayTextBoxHelper.ListeningChanged -= repaint;
			OverlayTextBoxHelper.ListeningChanged += repaint;
			Paint();
		};
		box.Unloaded += delegate
		{
			OverlayTextBoxHelper.ListeningChanged -= repaint;
		};
		return (Host: frame, Box: box);
		void Paint()
		{
			if (box.IsKeyboardFocused || OverlayTextBoxHelper.ActiveBox == box)
			{
				frame.BorderBrush = Accent;
			}
			else if (themed)
			{
				frame.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
			}
			else
			{
				frame.BorderBrush = FieldBorder;
			}
		}
	}

	public static Button? ClearButtonOf(Border host)
	{
		return host.Tag as Button;
	}

	public static FrameworkElement Icon(string file, double size, Brush color)
	{
		Rectangle rectangle = new Rectangle
		{
			Width = size,
			Height = size,
			Fill = color,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		try
		{
			ImageBrush imageBrush = new ImageBrush(new BitmapImage(new Uri(StringDecryptor.Decode_2494() + file)))
			{
				Stretch = Stretch.Uniform
			};
			RenderOptions.SetBitmapScalingMode(imageBrush, BitmapScalingMode.HighQuality);
			rectangle.OpacityMask = imageBrush;
		}
		catch (Exception)
		{
		}
		return rectangle;
	}

	public static FrameworkElement Avatar(string name, double size)
	{
		BitmapSource bitmapSource = Class997.smethod_4641(name);
		if (bitmapSource != null)
		{
			Image image = new Image
			{
				Source = bitmapSource,
				Width = size,
				Height = size,
				Stretch = Stretch.Fill,
				SnapsToDevicePixels = true
			};
			RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);
			return new Border
			{
				Width = size,
				Height = size,
				CornerRadius = new CornerRadius(Math.Max(2.0, size / 9.0)),
				ClipToBounds = true,
				Child = image,
				VerticalAlignment = VerticalAlignment.Center,
				Clip = new RectangleGeometry(new Rect(0.0, 0.0, size, size), Math.Max(2.0, size / 9.0), Math.Max(2.0, size / 9.0))
			};
		}
		string text = ((name.Length > 0) ? char.ToUpperInvariant(name[0]).ToString() : StringDecryptor.Decode_490());
		return new Border
		{
			Width = size,
			Height = size,
			CornerRadius = new CornerRadius(Math.Max(2.0, size / 9.0)),
			VerticalAlignment = VerticalAlignment.Center,
			Background = TileBrush(name),
			Child = new TextBlock
			{
				Text = text,
				Foreground = Text,
				FontWeight = FontWeights.Bold,
				FontSize = Math.Max(9.0, size * 0.45),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			}
		};
	}

	internal static Brush TileBrush(string name)
	{
		int num = 0;
		string text = name.ToLowerInvariant();
		foreach (char c in text)
		{
			num = num * 31 + c;
		}
		(byte, byte, byte) tuple = Hsv((num & 0x7FFFFFFF) % 360, 0.45, 0.55);
		byte item = tuple.Item1;
		byte item2 = tuple.Item2;
		byte item3 = tuple.Item3;
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(item, item2, item3));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	internal static (byte, byte, byte) Hsv(double h, double s, double v)
	{
		double num = v * s;
		double num2 = num * (1.0 - Math.Abs(h / 60.0 % 2.0 - 1.0));
		double num3 = v - num;
		double num5;
		double num6;
		double num7;
		if (!(h < 60.0))
		{
			if (!(h < 120.0))
			{
				if (!(h < 180.0))
				{
					if (!(h < 240.0))
					{
						if (!(h < 300.0))
						{
							double num4 = num2;
							num5 = num4;
							num6 = 0.0;
							num7 = default!;
						}
						else
						{
							double num4 = default!;
							num5 = num4;
							num6 = 0.0;
							num7 = num2;
						}
					}
					else
					{
						double num4 = num2;
						double num8 = default!;
						num5 = num8;
						num6 = num4;
						num7 = 0.0;
					}
				}
				else
				{
					double num8 = default!;
					double num4 = num2;
					num5 = num4;
					num6 = num8;
					num7 = 0.0;
				}
			}
			else
			{
				double num4 = default!;
				num5 = 0.0;
				num6 = num4;
				num7 = num2;
			}
		}
		else
		{
			double num4 = num2;
			num5 = 0.0;
			num6 = num4;
			num7 = default!;
		}
		return ((byte)((num7 + num3) * 255.0), (byte)((num6 + num3) * 255.0), (byte)((num5 + num3) * 255.0));
	}

	public static string RawName(string name)
	{
		return Class995.smethod_4632(name)?.method_2485() ?? Class997.smethod_4642(name) ?? name;
	}

	public static Border Badge(string text, Brush fg, Brush bg)
	{
		return new Border
		{
			Background = bg,
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(5.0, 0.0, 5.0, 1.0),
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Child = new TextBlock
			{
				Text = text,
				Foreground = fg,
				FontSize = 9.5,
				FontWeight = FontWeights.SemiBold
			}
		};
	}

	public static void FocusBox(TextBox box, Action onEnter)
	{
		if (GuiOverlayManager.Instance.OverlayModeEnabled)
		{
			box.Dispatcher.BeginInvoke((Action)delegate
			{
				if (box.IsVisible)
				{
					OverlayTextBoxHelper.StartListening(box, onEnter);
				}
			});
		}
		else
		{
			box.Focus();
		}
	}
}
