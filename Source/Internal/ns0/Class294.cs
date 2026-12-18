using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay;
using TorioClient.Modules.Visual;
using ns3;
using ns4;
using ns7;

namespace ns0;

internal static class Class294
{
	[CompilerGenerated]
	internal static class Class295
	{
		public static Action action;

		public static Action action_0;

		public static Action<Class981> action_1;

		public static Action<Class981> action_1_0;

		public static Action<Class981> action_1_1;

		public static Action action_2;

		public static Action<bool> action_1_2;

		public static Action<bool> action_1_3;

		public static Action<bool> action_1_4;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class296
	{
		public static readonly Class296 class296 = new Class296();

		public static Func<bool> func_1;

		public static Func<Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static Action<string> action_1;

		public static Action action;

		public static Func<Task> func_1_2;

		public static EventHandler eventHandler;

		public static EventHandler eventHandler_0;

		public static EventHandler eventHandler_1;

		public static Action action_0;

		public static Action action_2;

		public static Action action_3;

		internal bool method_1060()
		{
			return @bool;
		}

		internal Size method_1061()
		{
			return HudLayout.Rescaled(StringDecryptor.Decode_324(), size, double_0);
		}

		internal (HudAnchor Anchor, double X, double Y) method_1062()
		{
			return (Anchor: HudAnchor.Top, X: 0.0, Y: 6.0);
		}

		internal void method_1063(string P_0)
		{
			if (P_0 == StringDecryptor.Decode_324())
			{
				Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_1576));
			}
		}

		internal void method_1064()
		{
			smethod_1560();
			smethod_1576();
		}

		internal async Task method_1065()
		{
			smethod_1560();
			smethod_1565();
			smethod_1561();
			await Class982.smethod_4622().method_2430();
			smethod_1574();
		}

		internal void method_1066(object? s, EventArgs P_1)
		{
			OverlayZOrder.Register((Window)s);
		}

		internal void method_1067(object? s, EventArgs P_1)
		{
			smethod_1575(false);
		}

		internal void method_1068(object? s, EventArgs P_1)
		{
			if (@bool && window != null && !bool_2)
			{
				smethod_1574();
			}
		}

		internal void method_1069()
		{
			if (!@bool || window == null || mediaIslandView == null)
			{
				window?.Hide();
				return;
			}
			bool flag = WindowManager.sproperty_12.method_2244();
			bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
			int num;
			if (!overlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown)
			{
				if (!overlayModeEnabled && GuiOverlayManager.Instance.IsMainScreenActive)
				{
					Application current = Application.Current;
					num = ((current != null && current.MainWindow?.IsActive == true) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				num = 1;
			}
			bool flag2 = (byte)num != 0;
			bool flag3 = DisposableResource.sproperty_14.method_2281() == 1;
			ThreadWorker.Enum46 @enum = ThreadWorker.sproperty_11.method_2209();
			bool flag4 = ((@enum == ThreadWorker.Enum46.enum46 || @enum == ThreadWorker.Enum46.enum46_3) ? true : false);
			bool flag5 = !flag4;
			if (!flag || HudEditor.IsOpen)
			{
				if (window.IsVisible)
				{
					window.Hide();
				}
				return;
			}
			smethod_1575(!flag3 || flag2 || flag5);
			smethod_1576();
			if (!window.IsVisible)
			{
				window.Show();
			}
			smethod_1578();
		}

		internal void method_1070()
		{
			if (window != null && window.IsVisible)
			{
				window.Topmost = false;
				window.Topmost = true;
				nint handle = new WindowInteropHelper(window).Handle;
				if (handle != IntPtr.Zero)
				{
					ProcessManager.smethod_4289(handle, ProcessManager.nint, 0, 0, 0, 0, 19u);
				}
			}
		}

		internal void method_1071()
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class297
	{
		public bool @bool;

		internal void method_1072()
		{
			mediaIslandView?.SetRotateBackground(@bool);
		}
	}

	[CompilerGenerated]
	internal sealed class Class298
	{
		public Class981 class981;

		internal void method_1073()
		{
			mediaIslandView?.UpdateTrackInfo(class981);
		}
	}

	[CompilerGenerated]
	internal sealed class Class299
	{
		public Class981 class981;

		internal void method_1074()
		{
			mediaIslandView?.UpdateTrackInfo(class981);
		}
	}

	[CompilerGenerated]
	internal sealed class Class300
	{
		public Class981 class981;

		internal void method_1075()
		{
			mediaIslandView?.UpdateTimeline(class981);
		}
	}

	[CompilerGenerated]
	internal sealed class Class301
	{
		public double @double;

		internal void method_1076()
		{
			mediaIslandView?.SetCornerRadius(@double);
		}
	}

	internal static Window? window;

	internal static MediaIslandView? mediaIslandView;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static readonly object @object = new object();

	internal static volatile bool bool_2 = false;

	internal static bool bool_3 = false;

	internal static double @double = 24.0;

	internal static DispatcherTimer? dispatcherTimer;

	public const string @string = "media";

	internal static Size size = new Size(380.0, 140.0);

	internal static double double_0 = 1.0;

	internal static bool bool_4;

	public static void smethod_1554(double P_0)
	{
		@double = P_0;
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || mediaIslandView == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			mediaIslandView.SetCornerRadius(P_0);
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			mediaIslandView?.SetCornerRadius(P_0);
		});
	}

	public static void smethod_1555(bool P_0)
	{
		bool_3 = P_0;
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || mediaIslandView == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			mediaIslandView.SetRotateBackground(P_0);
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			mediaIslandView?.SetRotateBackground(P_0);
		});
	}

	public static void smethod_1556()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_324(),
			Name = StringDecryptor.Decode_1002(),
			IsEnabled = () => @bool,
			GetSize = () => HudLayout.Rescaled(StringDecryptor.Decode_324(), size, double_0),
			GetDefault = () => (Anchor: HudAnchor.Top, X: 0.0, Y: 6.0)
		});
		if (bool_4)
		{
			return;
		}
		bool_4 = true;
		HudLayout.Changed += delegate(string P_0)
		{
			if (P_0 == StringDecryptor.Decode_324())
			{
				Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_1576));
			}
		};
	}

	public static void smethod_1557()
	{
		smethod_1556();
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_1560();
			smethod_1576();
		}, DispatcherPriority.ApplicationIdle);
	}

	public static void smethod_1558()
	{
		smethod_1556();
		@bool = true;
		(Application.Current?.Dispatcher)?.BeginInvoke((Func<Task>)async delegate
		{
			smethod_1560();
			smethod_1565();
			smethod_1561();
			await Class982.smethod_4622().method_2430();
			smethod_1574();
		}, DispatcherPriority.Send);
	}

	public static void smethod_1559()
	{
		@bool = false;
		smethod_1562();
		smethod_1566();
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			smethod_1580();
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			try
			{
				window?.Hide();
				window?.Close();
				window = null;
				mediaIslandView = null;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1003(), 138, StringDecryptor.Decode_569());
			}
		}, DispatcherPriority.Send);
	}

	internal static void smethod_1560()
	{
		if (window != null)
		{
			return;
		}
		mediaIslandView = new MediaIslandView();
		mediaIslandView.RequestDragMove += smethod_1563;
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
		double num = (double)tuple2.DpiX / 96.0;
		double num2 = (double)tuple2.DpiY / 96.0;
		double left = 0.0;
		double top = 0.0;
		if (tuple.HasValue && tuple.Value.Item3 >= 200 && tuple.Value.Item4 >= 200)
		{
			left = (double)tuple.Value.Item1 / num;
			top = (double)tuple.Value.Item2 / num2;
		}
		window = new Window
		{
			WindowStyle = WindowStyle.None,
			AllowsTransparency = true,
			WindowStartupLocation = WindowStartupLocation.Manual,
			Left = left,
			Top = top,
			Background = Brushes.Transparent,
			Topmost = true,
			ShowInTaskbar = false,
			ShowActivated = false,
			ResizeMode = ResizeMode.NoResize,
			SizeToContent = SizeToContent.WidthAndHeight,
			Content = mediaIslandView,
			Focusable = false,
			Opacity = 1.0,
			UseLayoutRounding = true
		};
		if (Application.Current?.MainWindow != null)
		{
			foreach (DictionaryEntry resource in Application.Current.MainWindow.Resources)
			{
				window.Resources[resource.Key] = resource.Value;
			}
		}
		window.SourceInitialized += delegate(object? s, EventArgs P_1)
		{
			OverlayZOrder.Register((Window)s);
		};
		window.SourceInitialized += delegate
		{
			smethod_1575(false);
		};
		mediaIslandView.SetRotateBackground(bool_3);
		mediaIslandView.SetCornerRadius(@double);
		smethod_1576();
		mediaIslandView.UpdateTrackInfo(Class982.smethod_4622().method_2422());
	}

	internal static void smethod_1561()
	{
		if (dispatcherTimer != null)
		{
			return;
		}
		dispatcherTimer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromMilliseconds(100L, 0L)
		};
		dispatcherTimer.Tick += delegate
		{
			if (@bool && window != null && !bool_2)
			{
				smethod_1574();
			}
		};
		dispatcherTimer.Start();
	}

	internal static void smethod_1562()
	{
		dispatcherTimer?.Stop();
		dispatcherTimer = null;
	}

	internal static void smethod_1563()
	{
		if (window == null || !bool_1)
		{
			return;
		}
		try
		{
			bool_2 = true;
			window.DragMove();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1003(), 235, StringDecryptor.Decode_1004());
		}
		finally
		{
			bool_2 = false;
			smethod_1564();
			smethod_1576();
		}
	}

	internal static void smethod_1564()
	{
		if (window != null)
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue)
			{
				(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = (double)tuple2.DpiX / 96.0;
				double num2 = (double)tuple2.DpiY / 96.0;
				double screenW = (double)tuple.Value.Item3 / num;
				double screenH = (double)tuple.Value.Item4 / num2;
				(HudAnchor, double, double) place = HudLayout.FromTopLeft(window.Left - (double)tuple.Value.Item1 / num, window.Top - (double)tuple.Value.Item2 / num2, size, screenW, screenH);
				HudLayout.Preview(StringDecryptor.Decode_324(), place);
				HudLayout.Commit(StringDecryptor.Decode_324());
			}
		}
	}

	internal static void smethod_1565()
	{
		lock (@object)
		{
			if (!bool_0)
			{
				Class982.smethod_4622().method_2424(smethod_1567);
				Class982.smethod_4622().method_2426(smethod_1568);
				Class982.smethod_4622().method_2428(smethod_1569);
				DisposableResource.sproperty_14.method_2283(smethod_1570);
				DisposableResource.sproperty_14.method_2285(smethod_1570);
				ThreadWorker.sproperty_11.method_2214(smethod_1571);
				WindowManager.sproperty_12.method_2240(smethod_1572);
				GuiOverlayManager.Instance.MainScreenStateChanged += smethod_1573;
				HudEditor.OpenChanged += smethod_1573;
				bool_0 = true;
			}
		}
	}

	internal static void smethod_1566()
	{
		lock (@object)
		{
			if (bool_0)
			{
				Class982.smethod_4622().method_2425(smethod_1567);
				Class982.smethod_4622().method_2427(smethod_1568);
				Class982.smethod_4622().method_2429(smethod_1569);
				DisposableResource.sproperty_14.method_2284(smethod_1570);
				DisposableResource.sproperty_14.method_2286(smethod_1570);
				ThreadWorker.sproperty_11.method_2215(smethod_1571);
				WindowManager.sproperty_12.method_2241(smethod_1572);
				GuiOverlayManager.Instance.MainScreenStateChanged -= smethod_1573;
				HudEditor.OpenChanged -= smethod_1573;
				bool_0 = false;
			}
		}
	}

	internal static void smethod_1567(Class981 P_0)
	{
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			mediaIslandView?.UpdateTrackInfo(P_0);
		});
	}

	internal static void smethod_1568(Class981 P_0)
	{
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			mediaIslandView?.UpdateTrackInfo(P_0);
		});
	}

	internal static void smethod_1569(Class981 P_0)
	{
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			mediaIslandView?.UpdateTimeline(P_0);
		});
	}

	internal static void smethod_1570()
	{
		smethod_1574();
	}

	internal static void smethod_1571(bool P_0)
	{
		smethod_1574();
	}

	internal static void smethod_1572(bool P_0)
	{
		smethod_1574();
	}

	internal static void smethod_1573(bool P_0)
	{
		smethod_1574();
	}

	public static void smethod_1574()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || window == null)
		{
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			if (!@bool || window == null || mediaIslandView == null)
			{
				window?.Hide();
			}
			else
			{
				bool flag = WindowManager.sproperty_12.method_2244();
				bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
				int num;
				if (!overlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown)
				{
					if (!overlayModeEnabled && GuiOverlayManager.Instance.IsMainScreenActive)
					{
						Application current = Application.Current;
						num = ((current != null && current.MainWindow?.IsActive == true) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
				}
				else
				{
					num = 1;
				}
				bool flag2 = (byte)num != 0;
				bool flag3 = DisposableResource.sproperty_14.method_2281() == 1;
				ThreadWorker.Enum46 @enum = ThreadWorker.sproperty_11.method_2209();
				bool flag4 = ((@enum == ThreadWorker.Enum46.enum46 || @enum == ThreadWorker.Enum46.enum46_3) ? true : false);
				bool flag5 = !flag4;
				if (!flag || HudEditor.IsOpen)
				{
					if (window.IsVisible)
					{
						window.Hide();
					}
				}
				else
				{
					smethod_1575(!flag3 || flag2 || flag5);
					smethod_1576();
					if (!window.IsVisible)
					{
						window.Show();
					}
					smethod_1578();
				}
			}
		}, DispatcherPriority.Normal);
	}

	internal static void smethod_1575(bool P_0)
	{
		if (window == null)
		{
			return;
		}
		nint handle = new WindowInteropHelper(window).Handle;
		if (handle != IntPtr.Zero)
		{
			bool_1 = P_0;
			uint num = (uint)((IntPtr)ProcessManager.smethod_4286(handle, -20)).ToInt64();
			if (P_0)
			{
				num &= 0xFFFFFFDFu;
				num |= 0x8080080;
			}
			else
			{
				num |= 0x80800A0;
			}
			ProcessManager.smethod_4287(handle, -20, new IntPtr(num));
			ProcessManager.smethod_4289(handle, IntPtr.Zero, 0, 0, 0, 0, 55u);
		}
	}

	internal static void smethod_1576()
	{
		if (window == null || mediaIslandView == null || bool_2)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		bool flag = WindowManager.sproperty_12.method_2244();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200 || !flag)
		{
			if (window.IsVisible)
			{
				window.Hide();
			}
			return;
		}
		(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
		double num = (double)tuple2.DpiX / 96.0;
		double num2 = (double)tuple2.DpiY / 96.0;
		double num3 = (double)tuple.Value.Item1 / num;
		double num4 = (double)tuple.Value.Item2 / num2;
		double screenW = (double)tuple.Value.Item3 / num;
		double screenH = (double)tuple.Value.Item4 / num2;
		double num5 = HudLayout.ResScale(screenH) * HudLayout.GetScale(StringDecryptor.Decode_324());
		mediaIslandView.SetScale(num5);
		mediaIslandView.UpdateLayout();
		double width = ((mediaIslandView.ActualWidth > 0.0) ? mediaIslandView.ActualWidth : (380.0 * num5));
		double height = ((mediaIslandView.ActualHeight > 0.0) ? mediaIslandView.ActualHeight : (140.0 * num5));
		size = new Size(width, height);
		double_0 = HudLayout.GetScale(StringDecryptor.Decode_324());
		Point point = HudLayout.TopLeft(StringDecryptor.Decode_324(), screenW, screenH, size);
		double num6 = num3 + point.X;
		double num7 = num4 + point.Y;
		if (Math.Abs(window.Left - num6) > 0.5 || Math.Abs(window.Top - num7) > 0.5)
		{
			window.Left = num6;
			window.Top = num7;
		}
	}

	public static void smethod_1577()
	{
		if (window == null || !window.IsVisible)
		{
			return;
		}
		window.Dispatcher.BeginInvoke((Action)delegate
		{
			if (window != null && window.IsVisible)
			{
				window.Topmost = false;
				window.Topmost = true;
				nint handle = new WindowInteropHelper(window).Handle;
				if (handle != IntPtr.Zero)
				{
					ProcessManager.smethod_4289(handle, ProcessManager.nint, 0, 0, 0, 0, 19u);
				}
			}
		});
	}

	public static void smethod_1578()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || window == null)
		{
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		});
	}

	internal static void smethod_1579()
	{
		smethod_1555(Class302.smethod_1581().property_82);
		smethod_1554(Class302.smethod_1581().property_83);
		if (NotificationState.smethod_4609(StringDecryptor.Decode_195()))
		{
			smethod_1558();
		}
		else
		{
			smethod_1559();
		}
	}

	[CompilerGenerated]
	internal static void smethod_1580()
	{
		try
		{
			window?.Hide();
			window?.Close();
			window = null;
			mediaIslandView = null;
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1003(), 138, StringDecryptor.Decode_569());
		}
	}
}
