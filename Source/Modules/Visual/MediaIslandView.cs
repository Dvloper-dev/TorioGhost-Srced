using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;

namespace TorioClient.Modules.Visual;

public class MediaIslandView : UserControl, IComponentConnector
{
	internal static readonly BitmapImage bitmapImage = new BitmapImage(new Uri(StringDecryptor.Decode_1933(), UriKind.Absolute));

	internal static readonly BitmapImage bitmapImage_0 = new BitmapImage(new Uri(StringDecryptor.Decode_1934(), UriKind.Absolute));

	public static readonly DependencyProperty dependencyProperty = DependencyProperty.Register(StringDecryptor.Decode_1935(), typeof(Brush), typeof(MediaIslandView));

	internal SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 95, 162));

	internal BitmapSource? bitmapSource;

	internal bool @bool;

	internal ScaleTransform[] array = new ScaleTransform[3];

	internal static readonly SolidColorBrush solidColorBrush_0 = Freeze(new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)));

	internal bool bool_0;

	internal bool bool_1;

	internal bool bool_2;

	[CompilerGenerated]
	internal Action? action;

	internal static readonly double[] array_0 = new double[3] { 0.52, 0.38, 0.61 };

	internal Grid grid;

	internal Border border;

	internal Border border_0;

	internal RectangleGeometry rectangleGeometry;

	internal Grid grid_0;

	internal RotateTransform rotateTransform;

	internal ImageBrush imageBrush;

	internal ImageBrush imageBrush_0;

	internal TextBlock textBlock;

	internal TextBlock textBlock_0;

	internal StackPanel stackPanel;

	internal TextBlock textBlock_1;

	internal Slider slider;

	internal TextBlock textBlock_2;

	internal Button button;

	internal Button button_0;

	internal Image image;

	internal Button button_1;

	internal bool bool_3;

	public Brush Accent
	{
		get
		{
			return (Brush)GetValue(dependencyProperty);
		}
		set
		{
			SetValue(dependencyProperty, value);
		}
	}

	public event Action? RequestDragMove
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.action, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.action, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal static SolidColorBrush Freeze(SolidColorBrush b)
	{
		b.Freeze();
		return b;
	}

	public MediaIslandView()
	{
		InitializeComponent();
		Accent = solidColorBrush;
		BuildBars();
		SetBarsRunning(run: false);
	}

	public void SetScale(double scale)
	{
		if (grid.LayoutTransform is ScaleTransform scaleTransform)
		{
			if (Math.Abs(scaleTransform.ScaleX - scale) > 0.01)
			{
				scaleTransform.ScaleX = scale;
				scaleTransform.ScaleY = scale;
			}
		}
		else
		{
			grid.LayoutTransform = new ScaleTransform(scale, scale);
		}
	}

	public void SetCornerRadius(double radius)
	{
		double num = Math.Clamp(radius, 0.0, 68.0);
		border_0.CornerRadius = new CornerRadius(num);
		border.CornerRadius = new CornerRadius(Math.Max(0.0, num - 2.0));
		RectangleGeometry obj = rectangleGeometry;
		double radiusX = (rectangleGeometry.RadiusY = num);
		obj.RadiusX = radiusX;
	}

	public void SetRotateBackground(bool rotate)
	{
		bool_1 = rotate;
		grid_0.Visibility = ((!rotate) ? Visibility.Collapsed : Visibility.Visible);
		UpdateSpin();
	}

	public void UpdateTrackInfo(Class981 track)
	{
		ImageSource imageSource;
		if (track == null || !track.method_2420())
		{
			VectorHelper.smethod_4162(textBlock, StringDecryptor.Decode_1927());
			VectorHelper.smethod_4162(textBlock_0, StringDecryptor.Decode_1928());
			ImageBrush obj = imageBrush_0;
			imageSource = (imageBrush.ImageSource = null);
			obj.ImageSource = imageSource;
			image.Source = bitmapImage;
			TextBlock obj2 = textBlock_1;
			string text = (textBlock_2.Text = StringDecryptor.Decode_1929());
			obj2.Text = default!;
			slider.Value = 0.0;
			SetControlsEnabled(on: false);
			SetBarsRunning(run: false);
			UpdateSpin();
			return;
		}
		SetControlsEnabled(on: true);
		textBlock.Text = track.method_2404();
		textBlock_0.Text = (string.IsNullOrWhiteSpace(track.method_2406()) ? track.method_2410() : track.method_2406());
		ImageBrush obj3 = imageBrush_0;
		imageSource = (imageBrush.ImageSource = track.property_444);
		obj3.ImageSource = imageSource;
		image.Source = (track.method_2414() ? bitmapImage_0 : bitmapImage);
		SetBarsRunning(track.method_2414());
		if (track.property_444 != bitmapSource)
		{
			bitmapSource = track.property_444;
			if (track.property_444 != null)
			{
				Color? color = CoverAccent(track.property_444);
				if (color.HasValue)
				{
					Color valueOrDefault = color.GetValueOrDefault();
					solidColorBrush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(valueOrDefault, TimeSpan.FromMilliseconds(500L, 0L)));
				}
			}
		}
		UpdateTimeline(track);
		UpdateSpin();
	}

	public void UpdateTimeline(Class981 track)
	{
		if (track != null && !@bool)
		{
			slider.Value = track.method_2421() * 100.0;
			textBlock_1.Text = FormatTime(track.method_2416());
			textBlock_2.Text = FormatTime(track.method_2418());
		}
	}

	internal void UpdateSpin()
	{
		Class981 @class = Class982.smethod_4622().method_2422();
		bool flag = bool_1 && @class != null && @class.method_2420() && @class.method_2414();
		if (flag != bool_2)
		{
			bool_2 = default!;
			if (flag)
			{
				double num = rotateTransform.Angle % 360.0;
				rotateTransform.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(num, num + 360.0, TimeSpan.FromSeconds(25L))
				{
					RepeatBehavior = RepeatBehavior.Forever
				});
			}
			else
			{
				double angle = rotateTransform.Angle;
				rotateTransform.BeginAnimation(RotateTransform.AngleProperty, null);
				rotateTransform.Angle = angle;
			}
		}
	}

	internal void BuildBars()
	{
		for (int i = 0; i < array.Length; i++)
		{
			ScaleTransform scaleTransform = new ScaleTransform(1.0, 0.3);
			array[i] = scaleTransform;
			stackPanel.Children.Add(new Rectangle
			{
				Width = 2.0,
				Height = 14.0,
				RadiusX = 1.0,
				RadiusY = 1.0,
				Margin = new Thickness((i != 0) ? 2 : 0, 0.0, 0.0, 0.0),
				Fill = solidColorBrush_0,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = scaleTransform
			});
		}
	}

	internal void SetBarsRunning(bool run)
	{
		if (run == bool_0)
		{
			return;
		}
		bool_0 = run;
		for (int i = 0; i < array.Length; i++)
		{
			if (run)
			{
				array[i].BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.25, 1.0, TimeSpan.FromSeconds(array_0[i]))
				{
					AutoReverse = true,
					RepeatBehavior = RepeatBehavior.Forever,
					BeginTime = TimeSpan.FromMilliseconds(i * 110, 0L),
					EasingFunction = new SineEase
					{
						EasingMode = EasingMode.EaseInOut
					}
				});
			}
			else
			{
				array[i].BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.3, TimeSpan.FromMilliseconds(200L, 0L)));
			}
		}
	}

	internal static Color? CoverAccent(BitmapSource src)
	{
		try
		{
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(new TransformedBitmap(src, new ScaleTransform(16.0 / (double)src.PixelWidth, 16.0 / (double)src.PixelHeight)), PixelFormats.Bgra32, null, 0.0);
			int pixelWidth = formatConvertedBitmap.PixelWidth;
			int pixelHeight = formatConvertedBitmap.PixelHeight;
			byte[] array = new byte[pixelWidth * pixelHeight * 4];
			formatConvertedBitmap.CopyPixels(array, pixelWidth * 4, 0);
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			for (int i = 0; i < array.Length; i += 4)
			{
				double num5 = (double)(int)array[i] / 255.0;
				double num6 = (double)(int)array[i + 1] / 255.0;
				double num7 = (double)(int)array[i + 2] / 255.0;
				double num8 = Math.Max(num7, Math.Max(num6, num5));
				double num9 = Math.Min(num7, Math.Min(num6, num5));
				double num10 = ((num8 <= 0.0) ? 0.0 : ((num8 - num9) / num8));
				double num11 = num10 * num10 * num8 + 0.002;
				num += num7 * num11;
				num2 += num6 * num11;
				num3 += num5 * num11;
				num4 += num11;
			}
			if (num4 <= 0.0)
			{
				return null;
			}
			double num12 = num / num4;
			double num13 = num2 / num4;
			double num14 = num3 / num4;
			double num15 = Math.Max(num12, Math.Max(num13, num14));
			double num16 = Math.Min(num12, Math.Min(num13, num14));
			if (num15 <= 0.05 || (num15 - num16) / num15 < 0.15)
			{
				return null;
			}
			double num17 = 0.92 / num15;
			return Color.FromRgb((byte)Math.Clamp(num12 * num17 * 255.0, 0.0, 255.0), (byte)Math.Clamp(num13 * num17 * 255.0, 0.0, 255.0), (byte)Math.Clamp(num14 * num17 * 255.0, 0.0, 255.0));
		}
		catch
		{
			return null;
		}
	}

	internal void SetControlsEnabled(bool on)
	{
		Control[] array = new Control[4] { button, button_0, button_1, slider };
		foreach (Control obj in array)
		{
			obj.IsEnabled = on;
			obj.Opacity = (on ? 1.0 : 0.35);
		}
	}

	internal static string FormatTime(TimeSpan t)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!(t.TotalHours >= 1.0))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted((int)t.TotalMinutes);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
			defaultInterpolatedStringHandler.AppendFormatted(t.Seconds, StringDecryptor.Decode_1931());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted((int)t.TotalHours);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
		defaultInterpolatedStringHandler.AppendFormatted(t.Minutes, StringDecryptor.Decode_1931());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
		defaultInterpolatedStringHandler.AppendFormatted(t.Seconds, StringDecryptor.Decode_1931());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal async void PlayPauseButton_Click(object sender, RoutedEventArgs e)
	{
		await Class982.smethod_4622().method_2445();
	}

	internal async void PrevButton_Click(object sender, RoutedEventArgs e)
	{
		await Class982.smethod_4622().method_2447();
	}

	internal async void NextButton_Click(object sender, RoutedEventArgs e)
	{
		await Class982.smethod_4622().method_2446();
	}

	internal void TrackSeekSlider_DragStarted(object sender, DragStartedEventArgs e)
	{
		@bool = true;
	}

	internal async void TrackSeekSlider_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		@bool = false;
		Class981 @class = Class982.smethod_4622().method_2422();
		if (@class.method_2418().TotalSeconds > 0.0)
		{
			await Class982.smethod_4622().method_2448(TimeSpan.FromSeconds(slider.Value / 100.0 * @class.method_2418().TotalSeconds));
		}
	}

	internal void TrackSeekSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (@bool)
		{
			Class981 @class = Class982.smethod_4622().method_2422();
			if (@class.method_2418().TotalSeconds > 0.0)
			{
				textBlock_1.Text = FormatTime(TimeSpan.FromSeconds(slider.Value / 100.0 * @class.method_2418().TotalSeconds));
			}
		}
	}

	internal void Pill_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState != MouseButtonState.Pressed)
		{
			return;
		}
		DependencyObject dependencyObject = e.OriginalSource as DependencyObject;
		while (dependencyObject != null && dependencyObject != border_0)
		{
			if ((dependencyObject is Button || dependencyObject is Slider || dependencyObject is Thumb) ? true : false)
			{
				return;
			}
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		action?.Invoke();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!bool_3)
		{
			bool_3 = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_1932(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			grid = (Grid)target;
			break;
		case 2:
			border = (Border)target;
			break;
		case 3:
			border_0 = (Border)target;
			border_0.MouseLeftButtonDown += Pill_MouseLeftButtonDown;
			break;
		case 4:
			rectangleGeometry = (RectangleGeometry)target;
			break;
		case 5:
			grid_0 = (Grid)target;
			break;
		case 6:
			rotateTransform = (RotateTransform)target;
			break;
		case 7:
			imageBrush = (ImageBrush)target;
			break;
		case 8:
			imageBrush_0 = (ImageBrush)target;
			break;
		case 9:
			textBlock = (TextBlock)target;
			break;
		case 10:
			textBlock_0 = (TextBlock)target;
			break;
		case 11:
			stackPanel = (StackPanel)target;
			break;
		case 12:
			textBlock_1 = (TextBlock)target;
			break;
		case 13:
			slider = (Slider)target;
			slider.AddHandler(Thumb.DragStartedEvent, new DragStartedEventHandler(TrackSeekSlider_DragStarted));
			slider.AddHandler(Thumb.DragCompletedEvent, new DragCompletedEventHandler(TrackSeekSlider_DragCompleted));
			slider.ValueChanged += TrackSeekSlider_ValueChanged;
			break;
		case 14:
			textBlock_2 = (TextBlock)target;
			break;
		case 15:
			button = (Button)target;
			button.Click += PrevButton_Click;
			break;
		case 16:
			button_0 = (Button)target;
			button_0.Click += PlayPauseButton_Click;
			break;
		case 17:
			image = (Image)target;
			break;
		case 18:
			button_1 = (Button)target;
			button_1.Click += NextButton_Click;
			break;
		default:
			bool_3 = true;
			break;
		}
	}
}
