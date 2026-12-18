using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI;

internal static class GlassIcon
{
	internal const string IconUri = "pack://application:,,,/TorioClient;component/Resources/Images/icon.png";

	internal static BitmapSource? _original;

	internal static BitmapSource? _solid;

	internal static Color _solidAccent;

	public static BitmapSource Original => _original ?? (_original = Load());

	public static BitmapSource Solid(Color accent)
	{
		if (_solid == null || _solidAccent != accent)
		{
			_solid = MakeIcon(Original, accent, 1.0, 1.0);
			_solidAccent = accent;
		}
		return _solid;
	}

	internal static BitmapSource Load()
	{
		BitmapImage bitmapImage = new BitmapImage(new Uri(StringDecryptor.Decode_2054(), UriKind.Absolute));
		bitmapImage.Freeze();
		return bitmapImage;
	}

	internal static BitmapSource MakeIcon(BitmapSource src, Color accent, double tileOpacity, double rimOpacity)
	{
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(src, PixelFormats.Bgra32, null, 0.0);
		int pixelWidth = formatConvertedBitmap.PixelWidth;
		int pixelHeight = formatConvertedBitmap.PixelHeight;
		int num = pixelWidth * 4;
		byte[] array = new byte[num * pixelHeight];
		formatConvertedBitmap.CopyPixels(array, num, 0);
		for (int i = 0; i < array.Length; i += 4)
		{
			byte b = array[i];
			byte b2 = array[i + 1];
			byte b3 = array[i + 2];
			byte b4 = array[i + 3];
			double num2 = (double)Math.Clamp((b3 - Math.Max(b2, b)) * 4, 0, 255) / 255.0;
			double num3 = ((Math.Max(b3, Math.Max(b2, b)) < 128) ? tileOpacity : rimOpacity);
			array[i + 3] = (byte)Math.Round((double)(int)b4 * (num2 + (1.0 - num2) * num3));
			array[i] = (byte)Math.Round((double)(int)b + (double)(accent.B - b) * num2);
			array[i + 1] = (byte)Math.Round((double)(int)b2 + (double)(accent.G - b2) * num2);
			array[i + 2] = (byte)Math.Round((double)(int)b3 + (double)(accent.R - b3) * num2);
		}
		BitmapSource bitmapSource = BitmapSource.Create(pixelWidth, pixelHeight, formatConvertedBitmap.DpiX, formatConvertedBitmap.DpiY, PixelFormats.Bgra32, null, array, num);
		bitmapSource.Freeze();
		return bitmapSource;
	}

	public static void Apply(Image? image, bool glass, Color accent)
	{
		if (image != null)
		{
			image.Source = Solid(accent);
		}
	}

	public static Color AccentOf(FrameworkElement element)
	{
		if (!(element.TryFindResource(StringDecryptor.Decode_856()) is SolidColorBrush { Color: var color } solidColorBrush))
		{
			return Color.FromRgb(byte.MaxValue, 64, 129);
		}
		return Color.FromRgb(color.R, solidColorBrush.Color.G, solidColorBrush.Color.B);
	}
}
