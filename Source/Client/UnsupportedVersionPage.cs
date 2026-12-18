using System;
using System.CodeDom.Compiler;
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

public class UnsupportedVersionPage : UserControl, IComponentConnector
{
	[CompilerGenerated]
	internal Action? action;

	[CompilerGenerated]
	internal Action? action_0;

	internal Border border;

	internal TextBlock textBlock;

	internal TextBlock textBlock_0;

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

	public UnsupportedVersionPage()
	{
		InitializeComponent();
		textBlock_0.Text = string.Join(StringDecryptor.Decode_248(), Class16.array_4);
	}

	internal void RootBorder_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			border.Clip = new RectangleGeometry(new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height), 3.0, 3.0);
		}
	}

	public void SetVersionInfo(string installedVersion)
	{
		if (!string.IsNullOrEmpty(installedVersion))
		{
			textBlock.Text = string.Format(VectorHelper.smethod_4148(StringDecryptor.Decode_375()), installedVersion);
		}
		else
		{
			textBlock.Text = VectorHelper.smethod_4148(StringDecryptor.Decode_376());
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!@bool)
		{
			@bool = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_377(), UriKind.Relative);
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
			((Button)target).Click += CloseButton_Click;
			break;
		case 3:
			textBlock = (TextBlock)target;
			break;
		case 4:
			textBlock_0 = (TextBlock)target;
			break;
		case 5:
			button = (Button)target;
			button.Click += RetryButton_Click;
			break;
		case 6:
			button_0 = (Button)target;
			button_0.Click += SwitchVersionButton_Click;
			break;
		default:
			@bool = true;
			break;
		}
	}
}
