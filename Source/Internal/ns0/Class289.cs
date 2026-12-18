using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient;
using ns3;

namespace ns0;

internal static class Class289
{
	[CompilerGenerated]
	internal static class Class290
	{
		public static HwndSourceHook hwndSourceHook;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class291
	{
		public static readonly Class291 class291 = new Class291();

		public static Action action;

		public static Action action_0;

		internal void method_1057()
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			smethod_1542();
			smethod_1547();
			@bool = true;
		}

		internal void method_1058()
		{
			smethod_1548();
			if (hwndSource != null)
			{
				hwndSource.RemoveHook(smethod_1543);
				hwndSource.Dispose();
				hwndSource = null;
			}
			@bool = false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class292
	{
		public Application application;

		internal void method_1059()
		{
			if (window == null)
			{
				window = application.MainWindow;
			}
			if (window != null)
			{
				window.Close();
			}
			else
			{
				application.Shutdown();
			}
		}
	}

	internal const int @int = 0;

	internal const int int_0 = 1;

	internal const int int_1 = 2;

	internal const int int_2 = 1;

	internal const int int_3 = 2;

	internal const int int_4 = 4;

	internal const int int_5 = 1024;

	internal const int int_6 = 1101;

	internal const int int_7 = 514;

	internal const int int_8 = 515;

	internal const int int_9 = 517;

	internal const uint @uint = 0u;

	internal const uint uint_0 = 2048u;

	internal const uint uint_1 = 2u;

	internal const uint uint_2 = 256u;

	internal const uint uint_3 = 0u;

	internal const int int_10 = 1001;

	internal const int int_11 = 1002;

	internal static Window? window;

	internal static HwndSource? hwndSource;

	internal static nint nint;

	internal static bool @bool;

	public static void smethod_1538(Window P_0)
	{
		window = P_0;
	}

	public static bool smethod_1539(bool P_0)
	{
		if (P_0)
		{
			return smethod_1540();
		}
		smethod_1541();
		return true;
	}

	public static bool smethod_1540()
	{
		if (@bool)
		{
			return true;
		}
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return false;
		}
		dispatcher.Invoke(delegate
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			smethod_1542();
			smethod_1547();
			@bool = true;
		});
		return @bool;
	}

	public static void smethod_1541()
	{
		(Application.Current?.Dispatcher)?.Invoke(delegate
		{
			smethod_1548();
			if (hwndSource != null)
			{
				hwndSource.RemoveHook(smethod_1543);
				hwndSource.Dispose();
				hwndSource = null;
			}
			@bool = false;
		});
	}

	internal static void smethod_1542()
	{
		if (hwndSource == null)
		{
			HwndSourceParameters parameters = new HwndSourceParameters(string.Empty);
			parameters.ParentWindow = new IntPtr(-3);
			parameters.Width = 0;
			parameters.Height = 0;
			parameters.PositionX = -32000;
			parameters.PositionY = -32000;
			parameters.WindowStyle = int.MinValue;
			hwndSource = new HwndSource(parameters);
			hwndSource.AddHook(smethod_1543);
		}
	}

	internal static nint smethod_1543(nint P_0, int P_1, nint P_2, nint P_3, ref bool P_4)
	{
		if (P_1 == 1101)
		{
			int num = ((IntPtr)P_3).ToInt32();
			if ((uint)(num - 514) <= 1u)
			{
				smethod_1544();
				P_4 = true;
			}
			else if (num == 517)
			{
				smethod_1545();
				P_4 = true;
			}
		}
		return IntPtr.Zero;
	}

	internal static void smethod_1544()
	{
		if (window == null)
		{
			window = Application.Current?.MainWindow;
		}
		if (window == null)
		{
			return;
		}
		if (Class283.smethod_1536())
		{
			Class283.smethod_1519();
			return;
		}
		if (!window.IsVisible)
		{
			window.Visibility = Visibility.Visible;
		}
		if (window.WindowState == WindowState.Minimized)
		{
			window.WindowState = WindowState.Normal;
		}
		window.UpdateLayout();
		if (window is MainWindow mainWindow)
		{
			mainWindow.ResetMainClientAreaAnimation();
			mainWindow.UpdateWindowRegion();
		}
		window.Activate();
		window.Topmost = true;
		window.Topmost = false;
	}

	internal static void smethod_1545()
	{
		if (hwndSource == null)
		{
			return;
		}
		nint num = ProcessManager.smethod_4345();
		if (num == IntPtr.Zero)
		{
			return;
		}
		try
		{
			ProcessManager.smethod_4346(num, 0u, new IntPtr(1001), StringDecryptor.Decode_999());
			ProcessManager.smethod_4346(num, 2048u, IntPtr.Zero, null);
			ProcessManager.smethod_4346(num, 0u, new IntPtr(1002), StringDecryptor.Decode_1000());
			if (ProcessManager.smethod_4326(out var @struct))
			{
				ProcessManager.smethod_4295(hwndSource.Handle);
				switch (ProcessManager.smethod_4348(num, 258u, @struct.@int, @struct.int_0, 0, hwndSource.Handle, IntPtr.Zero))
				{
				case 1001:
					smethod_1544();
					break;
				case 1002:
					smethod_1546();
					break;
				}
			}
		}
		finally
		{
			ProcessManager.smethod_4347(num);
		}
	}

	internal static void smethod_1546()
	{
		Application application = Application.Current;
		if (application == null)
		{
			return;
		}
		application.Dispatcher.BeginInvoke((Action)delegate
		{
			if (window == null)
			{
				window = application.MainWindow;
			}
			if (window != null)
			{
				window.Close();
			}
			else
			{
				application.Shutdown();
			}
		});
	}

	internal static void smethod_1547()
	{
		if (hwndSource != null)
		{
			if (nint != IntPtr.Zero)
			{
				ProcessManager.smethod_4344(nint);
			}
			nint = smethod_1550();
			if (nint == IntPtr.Zero)
			{
				nint = ProcessManager.smethod_4343(IntPtr.Zero, new IntPtr(32512));
			}
			ProcessManager.Struct401 @struct = smethod_1549();
			ProcessManager.smethod_4380(0, ref @struct);
			ProcessManager.smethod_4380(1, ref @struct);
		}
	}

	internal static void smethod_1548()
	{
		if (hwndSource != null)
		{
			ProcessManager.Struct401 @struct = smethod_1549();
			ProcessManager.smethod_4380(2, ref @struct);
			if (nint != IntPtr.Zero)
			{
				ProcessManager.smethod_4344(nint);
				nint = IntPtr.Zero;
			}
		}
	}

	internal static ProcessManager.Struct401 smethod_1549()
	{
		return new ProcessManager.Struct401
		{
			@int = Marshal.SizeOf<ProcessManager.Struct401>(),
			nint = (hwndSource?.Handle ?? IntPtr.Zero),
			int_0 = 1,
			int_1 = 7,
			int_2 = 1101,
			nint_0 = nint,
			@string = StringDecryptor.Decode_371()
		};
	}

	internal static nint smethod_1550()
	{
		try
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(StringDecryptor.Decode_1001(), UriKind.Absolute));
			if (resourceStream?.Stream == null)
			{
				return IntPtr.Zero;
			}
			using Stream bitmapStream = resourceStream.Stream;
			BitmapDecoder bitmapDecoder = BitmapDecoder.Create(bitmapStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
			if (bitmapDecoder.Frames.Count == 0)
			{
				return IntPtr.Zero;
			}
			BitmapSource bitmapSource = smethod_1551(bitmapDecoder.Frames[0]);
			int num = bitmapSource.PixelWidth * 4;
			byte[] array = new byte[num * bitmapSource.PixelHeight];
			bitmapSource.CopyPixels(array, num, 0);
			return smethod_1552(bitmapSource.PixelWidth, bitmapSource.PixelHeight, array);
		}
		catch (Exception)
		{
			return IntPtr.Zero;
		}
	}

	internal static BitmapSource smethod_1551(BitmapSource P_0)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawImage(P_0, new Rect(0.0, 0.0, 32.0, 32.0));
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(32, 32, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap();
		formatConvertedBitmap.BeginInit();
		formatConvertedBitmap.Source = renderTargetBitmap;
		formatConvertedBitmap.DestinationFormat = PixelFormats.Bgra32;
		formatConvertedBitmap.EndInit();
		formatConvertedBitmap.Freeze();
		return formatConvertedBitmap;
	}

	internal static nint smethod_1552(int P_0, int P_1, byte[] P_2)
	{
		ProcessManager.Struct405 @struct = new ProcessManager.Struct405
		{
			struct403 = new ProcessManager.Struct403
			{
				@uint = (uint)Marshal.SizeOf<ProcessManager.Struct403>(),
				@int = P_0,
				int_0 = -P_1,
				@ushort = 1,
				ushort_0 = 32,
				uint_0 = 0u,
				uint_1 = (uint)P_2.Length
			}
		};
		nint num2;
		nint num = ProcessManager.smethod_4381(IntPtr.Zero, ref @struct, 0u, out num2, IntPtr.Zero, 0u);
		if (num == IntPtr.Zero || num2 == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		nint num3 = IntPtr.Zero;
		try
		{
			Marshal.Copy(P_2, 0, num2, P_2.Length);
			num3 = ProcessManager.smethod_4382(P_0, P_1, 1u, 1u, IntPtr.Zero);
			if (num3 == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			ProcessManager.Struct402 struct2 = new ProcessManager.Struct402
			{
				@bool = true,
				@int = 0,
				int_0 = 0,
				nint = num3,
				nint_0 = num
			};
			return ProcessManager.smethod_4349(ref struct2);
		}
		finally
		{
			if (num != IntPtr.Zero)
			{
				ProcessManager.smethod_4383(num);
			}
			if (num3 != IntPtr.Zero)
			{
				ProcessManager.smethod_4383(num3);
			}
		}
	}
}
