using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI.Players;

internal static class McText
{
	internal static readonly Dictionary<char, Color> Colors = new Dictionary<char, Color>
	{
		['0'] = C(0),
		['1'] = C(170),
		['2'] = C(43520),
		['3'] = C(43690),
		['4'] = C(11141120),
		['5'] = C(11141290),
		['6'] = C(16755200),
		['7'] = C(11184810),
		['8'] = C(5592405),
		['9'] = C(5592575),
		['a'] = C(5635925),
		['b'] = C(5636095),
		['c'] = C(16733525),
		['d'] = C(16733695),
		['e'] = C(16777045),
		['f'] = C(16777215),
		['g'] = C(14538245),
		['h'] = C(14931153),
		['i'] = C(13552330),
		['j'] = C(4471355),
		['m'] = C(9901575),
		['n'] = C(11823181),
		['p'] = C(14594349),
		['q'] = C(4694070),
		['s'] = C(2931368),
		['t'] = C(2181499),
		['u'] = C(10116294),
		['v'] = C(15429908)
	};

	internal static readonly Dictionary<Color, SolidColorBrush> _brushes = new Dictionary<Color, SolidColorBrush>();

	internal static Color C(int rgb)
	{
		return Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
	}

	internal static Color Readable(Color c)
	{
		double num = (0.2126 * (double)(int)c.R + 0.7152 * (double)(int)c.G + 0.0722 * (double)(int)c.B) / 255.0;
		if (num >= 0.35)
		{
			return c;
		}
		double num2 = Math.Min(1.0, (0.35 - num) / 0.35) * 0.6;
		return Color.FromRgb((byte)((double)(int)c.R + (double)(255 - c.R) * num2), (byte)((double)(int)c.G + (double)(255 - c.G) * num2), (byte)((double)(int)c.B + (double)(255 - c.B) * num2));
	}

	internal static Brush BrushFor(Color c)
	{
		lock (_brushes)
		{
			if (!_brushes.TryGetValue(c, out SolidColorBrush value))
			{
				value = new SolidColorBrush(Readable(c));
				value.Freeze();
				_brushes[c] = value;
			}
			return value;
		}
	}

	public static bool HasCodes(string? s)
	{
		if (s != null)
		{
			if (!s.Contains('§'))
			{
				return s.Contains('§');
			}
			return true;
		}
		return false;
	}

	public static string Strip(string? s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return StringDecryptor.Decode_0();
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '§' && i + 1 < s.Length)
			{
				i++;
			}
			else
			{
				stringBuilder.Append(s[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public static void Fill(TextBlock tb, string? raw)
	{
		tb.Inlines.Clear();
		if (raw == null)
		{
			raw = StringDecryptor.Decode_0();
		}
		if (!HasCodes(raw))
		{
			tb.Text = raw;
			return;
		}
		Brush color = null;
		bool bold = false;
		bool italic = false;
		StringBuilder run = new StringBuilder();
		for (int i = 0; i < raw.Length; i++)
		{
			char c = raw[i];
			if (c == '§' && i + 1 < raw.Length)
			{
				char c2 = char.ToLowerInvariant(raw[++i]);
				Flush();
				if (Colors.TryGetValue(c2, out var value))
				{
					color = BrushFor(value);
					bold = (italic = false);
					continue;
				}
				switch (c2)
				{
				case 'l':
					bold = true;
					break;
				case 'o':
					italic = true;
					break;
				case 'r':
					color = null;
					bold = (italic = false);
					break;
				}
			}
			else
			{
				run.Append(c);
			}
		}
		Flush();
		void Flush()
		{
			if (run.Length != 0)
			{
				Run run2 = new Run(run.ToString());
				if (color != null)
				{
					run2.Foreground = color;
				}
				if (bold)
				{
					run2.FontWeight = FontWeights.Bold;
				}
				if (italic)
				{
					run2.FontStyle = FontStyles.Italic;
				}
				tb.Inlines.Add(run2);
				run.Clear();
			}
		}
	}

	public static TextBlock Create(string? raw, double fontSize, Brush fallback, FontWeight weight)
	{
		TextBlock obj = new TextBlock
		{
			Foreground = fallback,
			FontSize = fontSize,
			FontWeight = weight,
			TextTrimming = TextTrimming.CharacterEllipsis,
			VerticalAlignment = VerticalAlignment.Center
		};
		Fill(obj, raw);
		return obj;
	}
}
