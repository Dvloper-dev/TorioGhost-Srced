using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ns3;

namespace TorioClient.GUI.Hud;

internal static class GamePicture
{
	internal const uint PW_CLIENTONLY = 1u;

	internal const uint PW_RENDERFULLCONTENT = 2u;

	public static BitmapSource? Take(int maxWidth)
	{
		nint num = WindowManager.sproperty_12.method_2250();
		if (num == IntPtr.Zero || ProcessManager.smethod_4291(num) || !ProcessManager.smethod_4306(num, out var @struct))
		{
			return null;
		}
		int num2 = @struct.int_1 - @struct.@int;
		int num3 = @struct.int_2 - @struct.int_0;
		if (num2 < 200 || num3 < 200)
		{
			return null;
		}
		nint num4 = ProcessManager.smethod_4388(IntPtr.Zero);
		nint num5 = IntPtr.Zero;
		nint num6 = IntPtr.Zero;
		nint zero = IntPtr.Zero;
		try
		{
			num5 = ProcessManager.smethod_4384(num4);
			num6 = ProcessManager.smethod_4385(num4, num2, num3);
			if (num5 == IntPtr.Zero || num6 == IntPtr.Zero)
			{
				return null;
			}
			zero = ProcessManager.smethod_4386(num5, num6);
			bool num7 = ProcessManager.smethod_4390(num, num5, 3u);
			ProcessManager.smethod_4386(num5, zero);
			if (!num7)
			{
				return null;
			}
			BitmapSource source = Imaging.CreateBitmapSourceFromHBitmap(num6, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			double num8 = Math.Min(1.0, (double)maxWidth / (double)num2);
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(new TransformedBitmap(source, new ScaleTransform(num8, num8)), PixelFormats.Bgr32, null, 0.0);
			int pixelWidth = formatConvertedBitmap.PixelWidth;
			int pixelHeight = formatConvertedBitmap.PixelHeight;
			int num9 = pixelWidth * 4;
			byte[] array = new byte[num9 * pixelHeight];
			formatConvertedBitmap.CopyPixels(array, num9, 0);
			if (IsOneColour(array))
			{
				return null;
			}
			BitmapSource bitmapSource = BitmapSource.Create(pixelWidth, pixelHeight, 96.0, 96.0, PixelFormats.Bgr32, null, array, num9);
			bitmapSource.Freeze();
			return bitmapSource;
		}
		catch (Exception)
		{
			return null;
		}
		finally
		{
			if (num6 != IntPtr.Zero)
			{
				ProcessManager.smethod_4383(num6);
			}
			if (num5 != IntPtr.Zero)
			{
				ProcessManager.smethod_4387(num5);
			}
			ProcessManager.smethod_4389(IntPtr.Zero, num4);
		}
	}

	internal static bool IsOneColour(byte[] px)
	{
		for (int i = 4; i + 2 < px.Length; i += 148)
		{
			if (Math.Abs(px[i] - px[0]) > 4 || Math.Abs(px[i + 1] - px[1]) > 4 || Math.Abs(px[i + 2] - px[2]) > 4)
			{
				return false;
			}
		}
		return true;
	}
}
