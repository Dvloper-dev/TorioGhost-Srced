using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI;

internal static class HueSlider
{
	internal static readonly Dictionary<int, ControlTemplate?> BarTemplates = new Dictionary<int, ControlTemplate>();

	internal static ControlTemplate? ParseHueTemplate(int thumb)
	{
		try
		{
			string[] obj = new string[5]
			{
				StringDecryptor.Decode_2064(),
				null,
				null,
				null,
				null
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(101, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2065());
			defaultInterpolatedStringHandler.AppendFormatted(thumb / 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2066());
			obj[1] = defaultInterpolatedStringHandler.ToStringAndClear();
			obj[2] = StringDecryptor.Decode_2067();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2068());
			defaultInterpolatedStringHandler.AppendFormatted(thumb);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2069());
			defaultInterpolatedStringHandler.AppendFormatted(thumb);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2070());
			obj[3] = defaultInterpolatedStringHandler.ToStringAndClear();
			obj[4] = StringDecryptor.Decode_2071();
			return (ControlTemplate)XamlReader.Parse(string.Concat(obj));
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static Slider Create(GradientStopCollection stops, int thumb = 16)
	{
		if (!BarTemplates.TryGetValue(thumb, out ControlTemplate value))
		{
			value = (BarTemplates[thumb] = ParseHueTemplate(thumb));
		}
		Slider slider = new Slider
		{
			Minimum = 0.0,
			Maximum = 360.0,
			Height = 22.0,
			FocusVisualStyle = null,
			Background = new LinearGradientBrush(stops, 0.0),
			BorderBrush = new SolidColorBrush(ColorAt(stops, 0.0))
		};
		if (value != null)
		{
			slider.Template = value;
		}
		else
		{
			slider.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2072());
		}
		slider.PreviewMouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			slider.CaptureMouse();
			SetFrom(e);
			e.Handled = true;
		};
		slider.PreviewMouseMove += delegate(object _, MouseEventArgs e)
		{
			if (slider.IsMouseCaptured)
			{
				SetFrom(e);
			}
		};
		slider.PreviewMouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			if (slider.IsMouseCaptured)
			{
				slider.ReleaseMouseCapture();
				e.Handled = true;
			}
		};
		return slider;
		void SetFrom(MouseEventArgs e)
		{
			double num = slider.ActualWidth - (double)thumb;
			if (!(num <= 0.0))
			{
				double num2 = Math.Clamp((e.GetPosition(slider).X - (double)thumb / 2.0) / num, 0.0, 1.0);
				slider.Value = slider.Minimum + num2 * (slider.Maximum - slider.Minimum);
			}
		}
	}

	public static Color ColorAt(GradientStopCollection stops, double t)
	{
		if (stops.Count == 0)
		{
			return Colors.White;
		}
		t = Math.Clamp(t, 0.0, 1.0);
		for (int i = 1; i < stops.Count; i++)
		{
			double k;
			if (!(t > stops[i].Offset))
			{
				GradientStop gradientStop = stops[i - 1];
				GradientStop gradientStop2 = stops[i];
				double num = gradientStop2.Offset - gradientStop.Offset;
				k = ((num <= 0.0) ? 0.0 : ((t - gradientStop.Offset) / num));
				return Color.FromRgb(Mix(gradientStop.Color.R, gradientStop2.Color.R), Mix(gradientStop.Color.G, gradientStop2.Color.G), Mix(gradientStop.Color.B, gradientStop2.Color.B));
			}
			byte Mix(byte x, byte y)
			{
				return (byte)Math.Round((double)(int)x + (double)(y - x) * k);
			}
		}
		return stops[stops.Count - 1].Color;
	}
}
