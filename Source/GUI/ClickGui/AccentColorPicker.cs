using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI.ClickGui;

public sealed class AccentColorPicker : Border
{
	private const double SquareW = 220.0;

	private const double SquareH = 150.0;

	private const double BarW = 16.0;

	private readonly Border _hueFill;

	private readonly Ellipse _svThumb;

	private readonly Border _hueThumb;

	private readonly Border _preview;

	private readonly TextBlock _hexText;

	private double _h;

	private double _s = 1.0;

	private double _v = 1.0;

	public Color Current => Hsv(_h, _s, _v);

	public event Action<Color>? ColorChanging;

	public event Action<Color>? ColorCommitted;

	public AccentColorPicker(Color initial)
	{
		base.Background = new SolidColorBrush(Color.FromRgb(22, 24, 34));
		base.BorderBrush = new SolidColorBrush(Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		base.BorderThickness = new Thickness(1.0);
		base.CornerRadius = new CornerRadius(12.0);
		base.Padding = new Thickness(12.0);
		base.Effect = new DropShadowEffect
		{
			BlurRadius = 22.0,
			ShadowDepth = 6.0,
			Direction = 270.0,
			Opacity = 0.55,
			Color = Colors.Black
		};
		_hueFill = new Border
		{
			CornerRadius = new CornerRadius(8.0)
		};
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Colors.White, Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue), new Point(0.0, 0.0), new Point(1.0, 0.0));
		LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(Color.FromArgb(0, 0, 0, 0), Colors.Black, new Point(0.0, 0.0), new Point(0.0, 1.0));
		linearGradientBrush.Freeze();
		linearGradientBrush2.Freeze();
		_svThumb = new Ellipse
		{
			Width = 14.0,
			Height = 14.0,
			Stroke = Brushes.White,
			StrokeThickness = 2.0,
			IsHitTestVisible = false,
			Effect = new DropShadowEffect
			{
				BlurRadius = 4.0,
				ShadowDepth = 1.0,
				Opacity = 0.5,
				Color = Colors.Black
			}
		};
		Canvas canvas = new Canvas
		{
			Width = 220.0,
			Height = 150.0,
			ClipToBounds = false
		};
		canvas.Children.Add(_svThumb);
		Grid grid = new Grid
		{
			Width = 220.0,
			Height = 150.0,
			Background = Brushes.Transparent,
			Cursor = Cursors.Cross
		};
		grid.Children.Add(_hueFill);
		grid.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Background = linearGradientBrush,
			IsHitTestVisible = false
		});
		grid.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Background = linearGradientBrush2,
			IsHitTestVisible = false
		});
		grid.Children.Add(canvas);
		HookDrag(grid, delegate(Point p)
		{
			_s = Math.Clamp(p.X / 220.0, 0.0, 1.0);
			_v = 1.0 - Math.Clamp(p.Y / 150.0, 0.0, 1.0);
		});
		GamepadFocus.Adjustable(grid, delegate(double dx, double dy)
		{
			Nudge(delegate
			{
				_s = Math.Clamp(_s + dx, 0.0, 1.0);
				_v = Math.Clamp(_v + dy, 0.0, 1.0);
			});
		}, Commit);
		LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush
		{
			StartPoint = new Point(0.0, 0.0),
			EndPoint = new Point(0.0, 1.0)
		};
		for (int num = 0; num <= 360; num += 60)
		{
			linearGradientBrush3.GradientStops.Add(new GradientStop(Hsv(num, 1.0, 1.0), (double)num / 360.0));
		}
		linearGradientBrush3.Freeze();
		_hueThumb = new Border
		{
			Width = 20.0,
			Height = 6.0,
			CornerRadius = new CornerRadius(3.0),
			BorderBrush = Brushes.White,
			BorderThickness = new Thickness(2.0),
			IsHitTestVisible = false,
			Effect = new DropShadowEffect
			{
				BlurRadius = 3.0,
				ShadowDepth = 1.0,
				Opacity = 0.5,
				Color = Colors.Black
			}
		};
		Canvas canvas2 = new Canvas
		{
			Width = 16.0,
			Height = 150.0
		};
		canvas2.Children.Add(_hueThumb);
		Grid grid2 = new Grid
		{
			Width = 16.0,
			Height = 150.0,
			Background = Brushes.Transparent,
			Cursor = Cursors.Hand,
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0)
		};
		grid2.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Background = linearGradientBrush3,
			IsHitTestVisible = false
		});
		grid2.Children.Add(canvas2);
		HookDrag(grid2, delegate(Point p)
		{
			_h = Math.Clamp(p.Y / 150.0, 0.0, 1.0) * 359.999;
		});
		GamepadFocus.Adjustable(grid2, delegate(double _, double dy)
		{
			Nudge(delegate
			{
				_h = Math.Clamp(_h - dy * 360.0, 0.0, 359.999);
			});
		}, Commit);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel.Children.Add(grid);
		stackPanel.Children.Add(grid2);
		_preview = new Border
		{
			Width = 22.0,
			Height = 22.0,
			CornerRadius = new CornerRadius(6.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(64, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0)
		};
		_hexText = new TextBlock
		{
			Foreground = Brushes.White,
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0)
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		stackPanel2.Children.Add(_preview);
		stackPanel2.Children.Add(_hexText);
		Child = new StackPanel
		{
			Children = 
			{
				(UIElement)stackPanel,
				(UIElement)stackPanel2
			}
		};
		SetColor(initial);
	}

	public void SetColor(Color c)
	{
		(_h, _s, _v) = ToHsv(c);
		Refresh();
	}

	private void Refresh()
	{
		_hueFill.Background = new SolidColorBrush(Hsv(_h, 1.0, 1.0));
		Canvas.SetLeft(_svThumb, _s * 220.0 - _svThumb.Width / 2.0);
		Canvas.SetTop(_svThumb, (1.0 - _v) * 150.0 - _svThumb.Height / 2.0);
		Canvas.SetLeft(_hueThumb, -2.0);
		Canvas.SetTop(_hueThumb, _h / 360.0 * 150.0 - _hueThumb.Height / 2.0);
		Color current = Current;
		_preview.Background = new SolidColorBrush(current);
		TextBlock hexText = _hexText;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_484());
		defaultInterpolatedStringHandler.AppendFormatted(current.R, StringDecryptor.Decode_2661());
		defaultInterpolatedStringHandler.AppendFormatted(current.G, StringDecryptor.Decode_2661());
		defaultInterpolatedStringHandler.AppendFormatted(current.B, StringDecryptor.Decode_2661());
		hexText.Text = defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void Nudge(Action apply)
	{
		apply();
		Refresh();
		this.ColorChanging?.Invoke(Current);
	}

	private void Commit()
	{
		this.ColorCommitted?.Invoke(Current);
	}

	private void HookDrag(FrameworkElement area, Action<Point> apply)
	{
		bool dragging = false;
		area.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
			dragging = area.CaptureMouse();
			Update(e);
		};
		area.MouseMove += delegate(object _, MouseEventArgs e)
		{
			if (dragging)
			{
				Update(e);
			}
		};
		area.MouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			if (dragging)
			{
				e.Handled = true;
				area.ReleaseMouseCapture();
			}
		};
		area.LostMouseCapture += delegate
		{
			if (dragging)
			{
				dragging = false;
				this.ColorCommitted?.Invoke(Current);
			}
		};
		void Update(MouseEventArgs e)
		{
			apply(e.GetPosition(area));
			Refresh();
			this.ColorChanging?.Invoke(Current);
		}
	}

	public static Color Hsv(double h, double s, double v)
	{
		h = (h % 360.0 + 360.0) % 360.0;
		double num = v * s;
		double num2 = num * (1.0 - Math.Abs(h / 60.0 % 2.0 - 1.0));
		double num3 = v - num;
		var (num4, num5, num6) = ((h < 60.0) ? (num, num2, 0.0) : ((h < 120.0) ? (num2, num, 0.0) : ((h < 180.0) ? (0.0, num, num2) : ((h < 240.0) ? (0.0, num2, num) : ((!(h < 300.0)) ? (num, 0.0, num2) : (num2, 0.0, num))))));
		return Color.FromRgb((byte)Math.Round((num4 + num3) * 255.0), (byte)Math.Round((num5 + num3) * 255.0), (byte)Math.Round((num6 + num3) * 255.0));
	}

	internal static (double h, double s, double v) ToHsv(Color c)
	{
		double num = (double)(int)c.R / 255.0;
		double num2 = (double)(int)c.G / 255.0;
		double num3 = (double)(int)c.B / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = num4 - num5;
		return (h: (((num6 == 0.0) ? 0.0 : ((num4 == num) ? ((num2 - num3) / num6 % 6.0) : ((num4 == num2) ? ((num3 - num) / num6 + 2.0) : ((num - num2) / num6 + 4.0)))) * 60.0 + 360.0) % 360.0, s: (num4 == 0.0) ? 0.0 : (num6 / num4), v: num4);
	}
}
