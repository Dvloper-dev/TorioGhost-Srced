using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace TorioClient;

public class LoadingPage : UserControl, IComponentConnector
{
	[CompilerGenerated]
	internal sealed class Class18
	{
		public LoadingPage loadingPage;

		public string @string;

		public bool @bool;

		internal void method_62()
		{
			loadingPage.textBlock.Text = @string;
			loadingPage.textBlock.Foreground = (@bool ? Brushes.Tomato : ((Brush)loadingPage.FindResource(StringDecryptor.Decode_859())));
			loadingPage.textBlock.Visibility = (string.IsNullOrEmpty(@string) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	[CompilerGenerated]
	internal sealed class Class19
	{
		public LoadingPage loadingPage;

		public string @string;

		internal void method_63()
		{
			loadingPage.textBlock_0.Text = @string;
			loadingPage.textBlock_0.Visibility = (string.IsNullOrEmpty(@string) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	[CompilerGenerated]
	internal sealed class Class20
	{
		public LoadingPage loadingPage;

		public double @double;

		internal void method_64()
		{
			Interlocked.Exchange(ref loadingPage.int_0, 0);
			@double = Volatile.Read(in loadingPage.@double);
			int num = (int)Math.Round(@double * 16.0);
			int num2 = (int)(@double * 100.0);
			if (num == loadingPage.int_1 && num2 == loadingPage.int_2)
			{
				return;
			}
			loadingPage.int_2 = num2;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (num == loadingPage.int_1)
			{
				TextBlock textBlock_ = loadingPage.textBlock_1;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
				textBlock_.Text = defaultInterpolatedStringHandler.ToStringAndClear();
				return;
			}
			loadingPage.int_1 = default!;
			if (loadingPage.brush_0 == null)
			{
				loadingPage.brush_0 = (SolidColorBrush)loadingPage.FindResource(StringDecryptor.Decode_372());
			}
			if (loadingPage.brush == null)
			{
				loadingPage.brush = new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 64, 129), Color.FromRgb(byte.MaxValue, 121, 176), new Point(0.0, 0.0), new Point(1.0, 0.0));
			}
			List<Brush> list = new List<Brush>();
			for (int i = 0; i < 16; i++)
			{
				list.Add((i < num) ? loadingPage.brush : loadingPage.brush_0);
			}
			loadingPage.itemsControl.ItemsSource = list;
			TextBlock textBlock_2 = loadingPage.textBlock_1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
			textBlock_2.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	[CompilerGenerated]
	internal sealed class Class21
	{
		public LoadingPage loadingPage;

		public string @string;

		public double @double;

		internal void method_65()
		{
			loadingPage.textBlock.Text = @string;
			loadingPage.textBlock.Foreground = (Brush)loadingPage.FindResource(StringDecryptor.Decode_859());
			loadingPage.stackPanel.Visibility = Visibility.Visible;
			loadingPage.button.Visibility = Visibility.Collapsed;
			loadingPage.button_0.Visibility = Visibility.Collapsed;
			loadingPage.SetProgress(@double);
		}
	}

	[CompilerGenerated]
	internal sealed class Class22
	{
		public LoadingPage loadingPage;

		public bool @bool;

		internal void method_66()
		{
			loadingPage.button.Visibility = ((!@bool) ? Visibility.Collapsed : Visibility.Visible);
			loadingPage.button_0.Visibility = ((!@bool) ? Visibility.Collapsed : Visibility.Visible);
			loadingPage.button.IsEnabled = @bool;
			loadingPage.button_0.IsEnabled = @bool;
			if (@bool)
			{
				loadingPage.stackPanel.Visibility = Visibility.Collapsed;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class23
	{
		public LoadingPage loadingPage;

		public bool @bool;

		internal void method_67()
		{
			loadingPage.button.IsEnabled = @bool;
			loadingPage.button_0.IsEnabled = @bool;
		}
	}

	[CompilerGenerated]
	internal Action? action;

	[CompilerGenerated]
	internal Action? action_0;

	internal const int @int = 16;

	internal Brush? brush;

	internal Brush? brush_0;

	internal double @double;

	internal int int_0;

	internal int int_1 = -1;

	internal int int_2 = -1;

	internal Border border;

	internal TextBlock textBlock;

	internal TextBlock textBlock_0;

	internal StackPanel stackPanel;

	internal ItemsControl itemsControl;

	internal TextBlock textBlock_1;

	internal Button button;

	internal Button button_0;

	internal bool @bool;

	public event Action? OnRetryRequested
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

	public event Action? OnSwitchVersionRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref action_0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref action_0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public LoadingPage()
	{
		InitializeComponent();
		VectorHelper.smethod_4160(this, StringDecryptor.Decode_371());
		base.Loaded += delegate
		{
			InitSegments();
		};
	}

	internal void RootBorder_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			border.Clip = new RectangleGeometry(new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height), 3.0, 3.0);
		}
	}

	internal void InitSegments()
	{
		if (brush_0 == null)
		{
			brush_0 = (SolidColorBrush)FindResource(StringDecryptor.Decode_372());
		}
		if (brush == null)
		{
			brush = new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 64, 129), Color.FromRgb(byte.MaxValue, 121, 176), new Point(0.0, 0.0), new Point(1.0, 0.0));
		}
		List<Brush> list = new List<Brush>();
		for (int i = 0; i < 16; i++)
		{
			list.Add(brush_0);
		}
		itemsControl.ItemsSource = list;
		textBlock_1.Text = StringDecryptor.Decode_373();
		int_1 = 0;
		int_2 = 0;
	}

	public void SetStatus(string message, bool isError = false)
	{
		base.Dispatcher.Invoke(delegate
		{
			textBlock.Text = message;
			textBlock.Foreground = (isError ? Brushes.Tomato : ((Brush)FindResource(StringDecryptor.Decode_859())));
			textBlock.Visibility = (string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible);
		});
	}

	public void SetSubStatus(string message)
	{
		base.Dispatcher.Invoke(delegate
		{
			textBlock_0.Text = message;
			textBlock_0.Visibility = (string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible);
		});
	}

	public void ShowProgress()
	{
		base.Dispatcher.Invoke(delegate
		{
			textBlock.Visibility = Visibility.Collapsed;
			textBlock_0.Visibility = Visibility.Collapsed;
			stackPanel.Visibility = Visibility.Visible;
			button.Visibility = Visibility.Collapsed;
			button_0.Visibility = Visibility.Collapsed;
			InitSegments();
		});
	}

	public void SetProgress(double ratio)
	{
		Volatile.Write(ref @double, Math.Max(0.0, Math.Min(1.0, ratio)));
		if (Interlocked.Exchange(ref int_0, 1) == 1)
		{
			return;
		}
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			Interlocked.Exchange(ref int_0, 0);
			ratio = Volatile.Read(in @double);
			int num = (int)Math.Round(ratio * 16.0);
			int num2 = (int)(ratio * 100.0);
			if (num != int_1 || num2 != int_2)
			{
				int_2 = num2;
				if (num == int_1)
				{
					TextBlock obj = textBlock_1;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
					obj.Text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					int_1 = default!;
					if (brush_0 == null)
					{
						brush_0 = (SolidColorBrush)FindResource(StringDecryptor.Decode_372());
					}
					if (brush == null)
					{
						brush = new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 64, 129), Color.FromRgb(byte.MaxValue, 121, 176), new Point(0.0, 0.0), new Point(1.0, 0.0));
					}
					List<Brush> list = new List<Brush>();
					for (int i = 0; i < 16; i++)
					{
						list.Add((i < num) ? brush : brush_0);
					}
					itemsControl.ItemsSource = list;
					TextBlock obj2 = textBlock_1;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
					obj2.Text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
		});
	}

	public void UpdateProgress(double progress, string moduleName, int current, int total)
	{
		SetProgress(progress);
	}

	public void SetDownloadProgress(string status, double progress, string? subText = null)
	{
		base.Dispatcher.Invoke(delegate
		{
			textBlock.Text = status;
			textBlock.Foreground = (Brush)FindResource(StringDecryptor.Decode_859());
			stackPanel.Visibility = Visibility.Visible;
			button.Visibility = Visibility.Collapsed;
			button_0.Visibility = Visibility.Collapsed;
			SetProgress(progress);
		});
	}

	public void ShowRetryButton(bool show)
	{
		base.Dispatcher.Invoke(delegate
		{
			button.Visibility = ((!show) ? Visibility.Collapsed : Visibility.Visible);
			button_0.Visibility = ((!show) ? Visibility.Collapsed : Visibility.Visible);
			button.IsEnabled = show;
			button_0.IsEnabled = show;
			if (show)
			{
				stackPanel.Visibility = Visibility.Collapsed;
			}
		});
	}

	public void SetRetryButtonEnabled(bool enabled)
	{
		base.Dispatcher.Invoke(delegate
		{
			button.IsEnabled = enabled;
			button_0.IsEnabled = enabled;
		});
	}

	internal void RetryButton_Click(object sender, RoutedEventArgs e)
	{
		action?.Invoke();
	}

	internal void SwitchVersionButton_Click(object sender, RoutedEventArgs e)
	{
		action_0?.Invoke();
	}

	internal void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.MainWindow?.Close();
	}

	internal void MinimizeButton_Click(object sender, RoutedEventArgs e)
	{
		if (Class283.smethod_1536() || App.IsDisguised)
		{
			Class283.smethod_1520();
		}
		else if (Application.Current?.MainWindow is MainWindow mainWindow)
		{
			mainWindow.PerformMinimize();
		}
		else if (Application.Current?.MainWindow != null)
		{
			Application.Current.MainWindow.WindowState = WindowState.Minimized;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!@bool)
		{
			@bool = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_374(), UriKind.Relative);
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
			border = (Border)target;
			border.SizeChanged += RootBorder_SizeChanged;
			break;
		case 2:
			((Button)target).Click += MinimizeButton_Click;
			break;
		case 3:
			((Button)target).Click += CloseButton_Click;
			break;
		case 4:
			textBlock = (TextBlock)target;
			break;
		case 5:
			textBlock_0 = (TextBlock)target;
			break;
		case 6:
			stackPanel = (StackPanel)target;
			break;
		case 7:
			itemsControl = (ItemsControl)target;
			break;
		case 8:
			textBlock_1 = (TextBlock)target;
			break;
		case 9:
			button = (Button)target;
			button.Click += RetryButton_Click;
			break;
		case 10:
			button_0 = (Button)target;
			button_0.Click += SwitchVersionButton_Click;
			break;
		default:
			@bool = true;
			break;
		}
	}
}
