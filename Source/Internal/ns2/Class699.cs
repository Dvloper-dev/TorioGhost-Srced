using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay;
using ns0;
using ns3;
using ns4;

namespace ns2;

internal static class Class699
{
	[CompilerGenerated]
	internal static class Class700
	{
		public static EventHandler eventHandler;

		public static Action action;

		public static Action action_0;

		public static Action<bool> action_1;

		public static Action<bool> action_1_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class701
	{
		public static readonly Class701 class701 = new Class701();

		public static Action action;

		public static Action action_0;

		public static EventHandler eventHandler;

		public static EventHandler eventHandler_0;

		public static Action action_1;

		internal void method_1813()
		{
			smethod_3362();
			smethod_3365();
		}

		internal void method_1814()
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		}

		internal void method_1815(object? s, EventArgs P_1)
		{
			OverlayZOrder.Register((Window)s);
		}

		internal void method_1816(object? _, EventArgs P_1)
		{
			smethod_3373();
		}

		internal void method_1817()
		{
			if (window != null && window.IsVisible)
			{
				window.Topmost = false;
				window.Topmost = true;
				smethod_3378();
			}
		}
	}

	internal static Window? window;

	internal static Image? image;

	internal static readonly List<BitmapSource> list_1 = new List<BitmapSource>();

	internal static readonly List<double> list_1_0 = new List<double>();

	internal static readonly object @object = new object();

	internal static int @int;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static double @double;

	internal static double double_0;

	internal static double double_1 = 100.0;

	internal static double double_2 = 62.5;

	internal static bool bool_4;

	internal static long @long;

	internal static double double_3;

	internal static readonly TranslateTransform translateTransform = new TranslateTransform();

	[SpecialName]
	public static nint smethod_3352()
	{
		if (window == null)
		{
			return IntPtr.Zero;
		}
		return new WindowInteropHelper(window).Handle;
	}

	[SpecialName]
	public static bool smethod_3353()
	{
		return @bool;
	}

	public static bool smethod_3354(bool P_0)
	{
		if (P_0)
		{
			smethod_3356();
		}
		else
		{
			smethod_3357();
		}
		return true;
	}

	public static void smethod_3355()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			smethod_3362();
			smethod_3365();
		}, DispatcherPriority.ApplicationIdle);
	}

	public static void smethod_3356()
	{
		@bool = true;
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			smethod_3385();
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			smethod_3362();
			smethod_3366();
			if (image != null && image.Source == null && list_1.Count > 0)
			{
				image.Source = list_1[0];
			}
			smethod_3363();
			ThreadWorker.sproperty_11.method_2219();
			smethod_3365();
			smethod_3376();
		}, DispatcherPriority.Send);
	}

	public static void smethod_3357()
	{
		@bool = false;
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		if (dispatcher.CheckAccess())
		{
			smethod_3386();
			return;
		}
		dispatcher.BeginInvoke((Action)delegate
		{
			smethod_3360();
			smethod_3364();
			window?.Hide();
			if (image != null)
			{
				image.Source = null;
			}
			list_1.Clear();
			list_1_0.Clear();
			@int = 0;
			Class955.smethod_4555();
		}, DispatcherPriority.Send);
	}

	public static void smethod_3358()
	{
		(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
		{
			if (window != null)
			{
				OverlayHelper.ApplyStreamProtection(new WindowInteropHelper(window).Handle, Class283.smethod_1536());
			}
		});
	}

	internal static void smethod_3359()
	{
		if (!bool_4)
		{
			bool_4 = true;
			@long = Stopwatch.GetTimestamp();
			CompositionTarget.Rendering += smethod_3361;
		}
	}

	internal static void smethod_3360()
	{
		if (bool_4)
		{
			bool_4 = false;
			CompositionTarget.Rendering -= smethod_3361;
			@long = 0L;
		}
	}

	internal static void smethod_3361(object? sender, EventArgs P_1)
	{
		if (!bool_4 || !@bool || window == null || image == null || !window.IsVisible)
		{
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (@long == 0L)
		{
			@long = timestamp;
			return;
		}
		double num = (double)(timestamp - @long) / (double)Stopwatch.Frequency;
		@long = timestamp;
		if (num <= 0.0 || num > 0.1)
		{
			num = 1.0 / 60.0;
		}
		smethod_3374(num);
	}

	internal static void smethod_3362()
	{
		if (window == null)
		{
			image = new Image
			{
				Width = 120.0,
				Height = 210.0,
				Stretch = Stretch.Uniform,
				Opacity = 1.0,
				SnapsToDevicePixels = false,
				UseLayoutRounding = false,
				IsHitTestVisible = false,
				Source = ((list_1.Count > 0) ? list_1[0] : null),
				RenderTransform = translateTransform
			};
			RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
			Canvas canvas = new Canvas
			{
				Background = Brushes.Transparent,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(image, 0.0);
			Canvas.SetTop(image, 0.0);
			canvas.Children.Add(image);
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
			double num = (double)tuple2.DpiX / 96.0;
			double num2 = (double)tuple2.DpiY / 96.0;
			double left = 0.0;
			double top = 0.0;
			double width = 800.0;
			double height = 600.0;
			if (tuple.HasValue && tuple.Value.Item3 >= 200 && tuple.Value.Item4 >= 200)
			{
				left = (double)tuple.Value.Item1 / num;
				top = (double)tuple.Value.Item2 / num2;
				width = (double)tuple.Value.Item3 / num;
				height = (double)tuple.Value.Item4 / num2;
			}
			window = new Window
			{
				WindowStyle = WindowStyle.None,
				AllowsTransparency = true,
				WindowStartupLocation = WindowStartupLocation.Manual,
				Left = left,
				Top = top,
				Width = width,
				Height = height,
				Background = Brushes.Transparent,
				Topmost = true,
				ShowInTaskbar = false,
				ShowActivated = false,
				ResizeMode = ResizeMode.NoResize,
				Content = canvas,
				Focusable = false,
				Opacity = 1.0,
				UseLayoutRounding = true,
				IsHitTestVisible = false
			};
			window.SourceInitialized += delegate(object? s, EventArgs P_1)
			{
				OverlayZOrder.Register((Window)s);
			};
			window.SourceInitialized += delegate
			{
				smethod_3373();
			};
		}
	}

	internal static void smethod_3363()
	{
		lock (@object)
		{
			if (!bool_0)
			{
				DisposableResource.sproperty_14.method_2283(smethod_3380);
				DisposableResource.sproperty_14.method_2285(smethod_3381);
				ThreadWorker.sproperty_11.method_2214(smethod_3382);
				WindowManager.sproperty_12.method_2240(smethod_3383);
				bool_0 = true;
			}
		}
	}

	internal static void smethod_3364()
	{
		lock (@object)
		{
			if (bool_0)
			{
				DisposableResource.sproperty_14.method_2284(smethod_3380);
				DisposableResource.sproperty_14.method_2286(smethod_3381);
				ThreadWorker.sproperty_11.method_2215(smethod_3382);
				WindowManager.sproperty_12.method_2241(smethod_3383);
				bool_0 = false;
			}
		}
	}

	internal static void smethod_3365()
	{
		bool_1 = DisposableResource.sproperty_14.method_2281() == 1;
		bool_2 = ThreadWorker.sproperty_11.method_2212();
		bool_3 = WindowManager.sproperty_12.method_2244();
	}

	internal static void smethod_3366()
	{
		if (list_1.Count > 0)
		{
			return;
		}
		try
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(StringDecryptor.Decode_1705(), UriKind.Absolute));
			if (resourceStream?.Stream == null)
			{
				return;
			}
			using Stream bitmapStream = resourceStream.Stream;
			GifBitmapDecoder gifBitmapDecoder = new GifBitmapDecoder(bitmapStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
			if (gifBitmapDecoder.Frames.Count == 0)
			{
				return;
			}
			int num = Math.Max(1, smethod_3367(gifBitmapDecoder.Frames[0], StringDecryptor.Decode_1477(), gifBitmapDecoder.Frames[0].PixelWidth));
			int num2 = Math.Max(1, smethod_3367(gifBitmapDecoder.Frames[0], StringDecryptor.Decode_1478(), gifBitmapDecoder.Frames[0].PixelHeight));
			BitmapSource bitmapSource = smethod_3368(num, num2);
			list_1.Clear();
			list_1_0.Clear();
			foreach (BitmapFrame frame in gifBitmapDecoder.Frames)
			{
				int num3 = smethod_3367(frame, StringDecryptor.Decode_1481(), 0);
				int num4 = smethod_3367(frame, StringDecryptor.Decode_1482(), 0);
				int num5 = smethod_3367(frame, StringDecryptor.Decode_1483(), 0);
				int num6 = smethod_3367(frame, StringDecryptor.Decode_1484(), 8);
				double item = ((num6 >= 2) ? ((double)num6 * 0.01) : 0.08);
				BitmapSource bitmapSource2 = bitmapSource;
				BitmapSource bitmapSource3 = smethod_3369(bitmapSource2, frame, num3, num4, num, num2);
				list_1.Add(bitmapSource3);
				list_1_0.Add(item);
				bitmapSource = num5 switch
				{
					2 => smethod_3370(bitmapSource3, smethod_3371(frame, num3, num4, num, num2)), 
					3 => bitmapSource2, 
					_ => bitmapSource3, 
				};
			}
		}
		catch (Exception)
		{
		}
	}

	internal static int smethod_3367(BitmapFrame P_0, string P_1, int P_2)
	{
		try
		{
			if (!(P_0.Metadata is BitmapMetadata bitmapMetadata))
			{
				return P_2;
			}
			object query = bitmapMetadata.GetQuery(P_1);
			return (query == null) ? P_2 : Convert.ToInt32(query);
		}
		catch
		{
			return P_2;
		}
	}

	internal static BitmapSource smethod_3368(int P_0, int P_1)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (drawingVisual.RenderOpen())
		{
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_0, P_1, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	internal static BitmapSource smethod_3369(BitmapSource P_0, BitmapSource P_1, int P_2, int P_3, int P_4, int P_5)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawImage(P_0, new Rect(0.0, 0.0, P_4, P_5));
			drawingContext.DrawImage(smethod_3372(P_1), new Rect(P_2, P_3, P_1.PixelWidth, P_1.PixelHeight));
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_4, P_5, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	internal static BitmapSource smethod_3370(BitmapSource P_0, Int32Rect P_1)
	{
		if (P_1.Width <= 0 || P_1.Height <= 0)
		{
			return P_0;
		}
		Rect rect = new Rect(0.0, 0.0, P_0.PixelWidth, P_0.PixelHeight);
		Rect rect2 = new Rect(P_1.X, P_1.Y, P_1.Width, P_1.Height);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			CombinedGeometry clipGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(rect), new RectangleGeometry(rect2));
			drawingContext.PushClip(clipGeometry);
			drawingContext.DrawImage(P_0, rect);
			drawingContext.Pop();
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_0.PixelWidth, P_0.PixelHeight, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	internal static Int32Rect smethod_3371(BitmapFrame P_0, int P_1, int P_2, int P_3, int P_4)
	{
		int num = Math.Max(0, Math.Min(P_3, P_1));
		int num2 = Math.Max(0, Math.Min(P_4, P_2));
		int num3 = Math.Max(num, Math.Min(P_3, P_1 + P_0.PixelWidth));
		int num4 = Math.Max(num2, Math.Min(P_4, P_2 + P_0.PixelHeight));
		return new Int32Rect(num, num2, num3 - num, num4 - num2);
	}

	internal static BitmapSource smethod_3372(BitmapSource P_0)
	{
		if (P_0.Format == PixelFormats.Pbgra32)
		{
			return P_0;
		}
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap();
		formatConvertedBitmap.BeginInit();
		formatConvertedBitmap.Source = P_0;
		formatConvertedBitmap.DestinationFormat = PixelFormats.Pbgra32;
		formatConvertedBitmap.EndInit();
		formatConvertedBitmap.Freeze();
		return formatConvertedBitmap;
	}

	internal static void smethod_3373()
	{
		if (window != null)
		{
			OverlayHelper.ConfigureClickThroughOverlay(window);
		}
	}

	internal static void smethod_3374(double P_0)
	{
		if (!@bool || window == null || image == null || !window.IsVisible)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return;
		}
		(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
		double num = (double)tuple2.DpiX / 96.0;
		double num2 = (double)tuple2.DpiY / 96.0;
		double num3 = (double)tuple.Value.Item3 / num;
		double num4 = (double)tuple.Value.Item4 / num2;
		double num5 = (double)tuple.Value.Item1 / num;
		double num6 = (double)tuple.Value.Item2 / num2;
		if (Math.Abs(window.Left - num5) > 1.0 || Math.Abs(window.Top - num6) > 1.0 || Math.Abs(window.Width - num3) > 1.0 || Math.Abs(window.Height - num4) > 1.0)
		{
			window.Left = num5;
			window.Top = num6;
			window.Width = num3;
			window.Height = num4;
		}
		double num7 = Math.Max(60.0, num3 * 0.07);
		double num8 = Math.Max(100.0, num7 * smethod_3375());
		if (Math.Abs(image.Width - num7) > 2.0)
		{
			image.Width = num7;
			image.Height = num8;
		}
		if (list_1.Count > 0)
		{
			double_3 += P_0;
			double num9 = ((@int < list_1_0.Count) ? list_1_0[@int] : 0.08);
			if (double_3 >= num9)
			{
				double_3 = 0.0;
				@int = (@int + 1) % list_1.Count;
				image.Source = list_1[@int];
			}
		}
		@double += double_1 * P_0;
		double_0 += double_2 * P_0;
		double num10 = Math.Max(0.0, num3 - num7);
		double num11 = Math.Max(0.0, num4 - num8);
		if (@double <= 0.0)
		{
			@double = 0.0;
			if (double_1 < 0.0)
			{
				double_1 = 0.0 - double_1;
			}
		}
		else if (@double >= num10)
		{
			@double = num10;
			if (double_1 > 0.0)
			{
				double_1 = 0.0 - double_1;
			}
		}
		if (double_0 <= 0.0)
		{
			double_0 = 0.0;
			if (double_2 < 0.0)
			{
				double_2 = 0.0 - double_2;
			}
		}
		else if (double_0 >= num11)
		{
			double_0 = num11;
			if (double_2 > 0.0)
			{
				double_2 = 0.0 - double_2;
			}
		}
		translateTransform.X = @double;
		translateTransform.Y = double_0;
	}

	internal static double smethod_3375()
	{
		if (list_1.Count > 0 && list_1[0].PixelWidth > 0)
		{
			return (double)list_1[0].PixelHeight / (double)list_1[0].PixelWidth;
		}
		return 1.7722419928825623;
	}

	internal static void smethod_3376()
	{
		if (window == null)
		{
			return;
		}
		smethod_3365();
		if (@bool && bool_1 && !bool_2 && bool_3)
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue)
			{
				(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = (double)tuple2.DpiX / 96.0;
				double num2 = (double)tuple2.DpiY / 96.0;
				window.Left = (double)tuple.Value.Item1 / num;
				window.Top = (double)tuple.Value.Item2 / num2;
				window.Width = (double)tuple.Value.Item3 / num;
				window.Height = (double)tuple.Value.Item4 / num2;
			}
			window.Opacity = 1.0;
			if (image != null)
			{
				image.Opacity = 1.0;
			}
			window.Show();
			smethod_3373();
			smethod_3378();
			smethod_3359();
			if (GuiOverlayManager.Instance.OverlayShown)
			{
				GuiOverlayManager.Instance.RefreshZOrder();
			}
		}
		else
		{
			smethod_3360();
			window.Hide();
		}
	}

	public static void smethod_3377()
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
				smethod_3378();
			}
		});
	}

	internal static void smethod_3378()
	{
		if (window == null || !window.IsVisible)
		{
			return;
		}
		nint handle = new WindowInteropHelper(window).Handle;
		if (handle != IntPtr.Zero)
		{
			nint num = OverlayZOrder.FindLowestVisibleHud(handle);
			if (num != IntPtr.Zero)
			{
				ProcessManager.smethod_4289(handle, num, 0, 0, 0, 0, 19u);
			}
		}
	}

	public static void smethod_3379()
	{
		if (@bool)
		{
			Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3376), DispatcherPriority.Normal);
		}
	}

	internal static void smethod_3380()
	{
		bool_1 = true;
		Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3376));
	}

	internal static void smethod_3381()
	{
		bool_1 = false;
		Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3376));
	}

	internal static void smethod_3382(bool P_0)
	{
		bool_2 = P_0;
		Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3376));
	}

	internal static void smethod_3383(bool P_0)
	{
		bool_3 = P_0;
		Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_3376));
	}

	internal static void smethod_3384()
	{
		smethod_3354(NotificationState.smethod_4609(StringDecryptor.Decode_111()));
	}

	[CompilerGenerated]
	internal static void smethod_3385()
	{
		smethod_3362();
		smethod_3366();
		if (image != null && image.Source == null && list_1.Count > 0)
		{
			image.Source = list_1[0];
		}
		smethod_3363();
		ThreadWorker.sproperty_11.method_2219();
		smethod_3365();
		smethod_3376();
	}

	[CompilerGenerated]
	internal static void smethod_3386()
	{
		smethod_3360();
		smethod_3364();
		window?.Hide();
		if (image != null)
		{
			image.Source = null;
		}
		list_1.Clear();
		list_1_0.Clear();
		@int = 0;
		Class955.smethod_4555();
	}
}
