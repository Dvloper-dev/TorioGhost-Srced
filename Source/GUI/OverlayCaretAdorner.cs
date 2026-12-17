using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI;

internal sealed class OverlayCaretAdorner : Adorner
{
	private readonly TextBox _textBox;

	private bool _caretVisible = true;

	private bool _stopped;

	private DispatcherTimer? _blinkTimer;

	public OverlayCaretAdorner(TextBox textBox)
		: base(textBox)
	{
		_textBox = textBox;
		base.IsHitTestVisible = false;
		_blinkTimer = new DispatcherTimer(DispatcherPriority.Render)
		{
			Interval = TimeSpan.FromMilliseconds(500L, 0L)
		};
		_blinkTimer.Tick += delegate
		{
			_caretVisible = !_caretVisible;
			InvalidateVisual();
		};
		_blinkTimer.Start();
		_textBox.IsVisibleChanged += TextBox_IsVisibleChanged;
		_textBox.Unloaded += TextBox_Unloaded;
		_textBox.SizeChanged += TextBox_SizeChanged;
		_textBox.TextChanged += TextBox_TextChanged;
	}

	private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		InvalidateVisual();
	}

	private void TextBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!_textBox.IsVisible)
		{
			InvalidateVisual();
		}
	}

	private void TextBox_Unloaded(object sender, RoutedEventArgs e)
	{
		Stop();
	}

	private void TextBox_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		InvalidateVisual();
	}

	public void ResetBlink()
	{
		_caretVisible = true;
		if (_blinkTimer != null)
		{
			_blinkTimer.Stop();
			_blinkTimer.Start();
		}
		InvalidateVisual();
	}

	public void Stop()
	{
		_stopped = true;
		InvalidateVisual();
		if (_blinkTimer != null)
		{
			_blinkTimer.Stop();
			_blinkTimer = null;
		}
		_textBox.IsVisibleChanged -= TextBox_IsVisibleChanged;
		_textBox.Unloaded -= TextBox_Unloaded;
		_textBox.SizeChanged -= TextBox_SizeChanged;
		_textBox.TextChanged -= TextBox_TextChanged;
	}

	protected override void OnRender(DrawingContext dc)
	{
		base.OnRender(dc);
		if (_stopped || !_caretVisible || !_textBox.IsVisible || !_textBox.IsLoaded || _textBox.ActualHeight < 6.0 || _textBox.ActualWidth < 6.0)
		{
			return;
		}
		int length = _textBox.Text.Length;
		int num = Math.Clamp(_textBox.CaretIndex, 0, length);
		double num2 = 15.0;
		double y = Math.Max(2.0, (_textBox.ActualHeight - num2) / 2.0);
		double num3 = _textBox.Padding.Left + 2.0;
		Rect rectFromCharacterIndex = _textBox.GetRectFromCharacterIndex(0);
		if (!rectFromCharacterIndex.IsEmpty && rectFromCharacterIndex.Left >= 0.0 && rectFromCharacterIndex.Width >= 0.0)
		{
			num3 = rectFromCharacterIndex.Left;
			if (rectFromCharacterIndex.Height > 0.0 && rectFromCharacterIndex.Height <= _textBox.ActualHeight)
			{
				num2 = rectFromCharacterIndex.Height;
				y = rectFromCharacterIndex.Top;
			}
		}
		double num4 = num3;
		if (num == 0)
		{
			num4 = num3;
		}
		else
		{
			Rect rectFromCharacterIndex2 = _textBox.GetRectFromCharacterIndex(num);
			if (!rectFromCharacterIndex2.IsEmpty && rectFromCharacterIndex2.Width >= 0.0 && rectFromCharacterIndex2.Left >= num3)
			{
				num4 = rectFromCharacterIndex2.Left;
				if (rectFromCharacterIndex2.Height > 0.0 && rectFromCharacterIndex2.Height <= _textBox.ActualHeight)
				{
					num2 = rectFromCharacterIndex2.Height;
					y = rectFromCharacterIndex2.Top;
				}
			}
			else
			{
				try
				{
					FormattedText formattedText = new FormattedText(_textBox.Text.Substring(0, num), typeface: new Typeface(_textBox.FontFamily, _textBox.FontStyle, _textBox.FontWeight, _textBox.FontStretch), culture: CultureInfo.CurrentCulture, flowDirection: FlowDirection.LeftToRight, emSize: _textBox.FontSize, foreground: Brushes.Black, pixelsPerDip: VisualTreeHelper.GetDpi(_textBox).PixelsPerDip);
					num4 = num3 + formattedText.WidthIncludingTrailingWhitespace;
					if (formattedText.Height > 0.0 && formattedText.Height <= _textBox.ActualHeight)
					{
						num2 = formattedText.Height;
						y = Math.Max(2.0, (_textBox.ActualHeight - num2) / 2.0);
					}
				}
				catch
				{
					num4 = num3;
				}
			}
		}
		dc.PushClip(new RectangleGeometry(new Rect(0.0, 0.0, _textBox.ActualWidth, _textBox.ActualHeight)));
		Brush brush = ((Brush)_textBox.FindResource(StringDecryptor.Decode_856())) ?? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 64, 129));
		num4 += OverlayTextBoxHelper.GetCaretOffsetX(_textBox);
		dc.DrawRectangle(brush, null, new Rect(num4, y, 1.8, num2));
		dc.Pop();
	}
}
