using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Vortice;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Direct3D11;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal sealed class DirectRenderContext : IDisposable
{
	private sealed class LayoutEntry
	{
		public required IDWriteTextLayout Layout;

		public float Width;

		public float Height;

		public int LastFrame;
	}

	private readonly ID2D1DeviceContext _context;

	private readonly IDWriteFactory _dwriteFactory;

	private readonly ID2D1SolidColorBrush _solidBrush;

	private readonly ID2D1StrokeStyle _defaultStrokeStyle;

	private readonly ID2D1StrokeStyle _roundStrokeStyle;

	private IDWriteTextFormat? _defaultTextFormat;

	private float _currentFontSize = 13f;

	private string _fontFamily = StringDecryptor.Decode_1369();

	private FontWeight _fontWeight = FontWeight.Normal;

	private readonly Dictionary<(string Family, int SizeQ, FontWeight Weight), IDWriteTextFormat> _formats = new Dictionary<(string, int, FontWeight), IDWriteTextFormat>();

	private readonly Dictionary<(string Text, IDWriteTextFormat Format), LayoutEntry> _layouts = new Dictionary<(string, IDWriteTextFormat), LayoutEntry>();

	private const int LayoutTtlFrames = 90;

	private const int MaxLayouts = 4096;

	private const int MaxFormats = 128;

	private int _frame;

	private ID2D1GradientStopCollection? _glintStops;

	private ID2D1LinearGradientBrush? _glintBrush;

	private const float GlintPeriodMs = 2600f;

	private ID2D1Bitmap1? _glowTarget;

	private SizeI _glowSize;

	private ID2D1Effect? _glowBlur;

	private ID2D1Image? _glowPrevTarget;

	private float _glowBlurSet = -1f;

	private long _glowFrame;

	private const int GlowIdleFrames = 1440;

	public ID2D1DeviceContext DeviceContext => _context;

	public ID3D11Device? D3DDevice { get; set; }

	public IDWriteFactory DWriteFactory => _dwriteFactory;

	public string FontFamily => _fontFamily;

	public FontWeight FontWeight => _fontWeight;

	public DirectRenderContext(ID2D1DeviceContext context, IDWriteFactory dwriteFactory, ID2D1Factory1 d2dFactory)
	{
		_context = context;
		_dwriteFactory = dwriteFactory;
		_solidBrush = _context.CreateSolidColorBrush(new Color4(1f, 1f, 1f));
		_defaultStrokeStyle = d2dFactory.CreateStrokeStyle(default(StrokeStyleProperties));
		_roundStrokeStyle = d2dFactory.CreateStrokeStyle(new StrokeStyleProperties
		{
			StartCap = CapStyle.Round,
			EndCap = CapStyle.Round,
			LineJoin = LineJoin.Round
		});
		UpdateTextFormat();
	}

	public void BeginFrame()
	{
		_frame++;
		if (_glowTarget != null && _glowPrevTarget == null && _frame - _glowFrame > 1440)
		{
			_glowBlur?.Dispose();
			_glowBlur = null;
			_glowBlurSet = -1f;
			_glowTarget.Dispose();
			_glowTarget = null;
			GpuTrimmer.Released();
		}
		if ((_frame & 0x1F) != 0 && _layouts.Count < 4096)
		{
			return;
		}
		bool flag = _layouts.Count >= 4096;
		List<(string, IDWriteTextFormat)> list = null;
		foreach (KeyValuePair<(string, IDWriteTextFormat), LayoutEntry> layout in _layouts)
		{
			if (flag || _frame - layout.Value.LastFrame > 90)
			{
				(list ?? (list = new List<(string, IDWriteTextFormat)>())).Add(layout.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (var item in list)
		{
			_layouts[item].Layout.Dispose();
			_layouts.Remove(item);
		}
	}

	private static int QuantizeSize(float size)
	{
		return (int)MathF.Round(size * 10f);
	}

	private void UpdateTextFormat()
	{
		(string, int, FontWeight) key = (_fontFamily, QuantizeSize(_currentFontSize), _fontWeight);
		if (!_formats.TryGetValue(key, out IDWriteTextFormat value))
		{
			if (_formats.Count >= 128)
			{
				ClearTextCaches();
			}
			value = _dwriteFactory.CreateTextFormat(_fontFamily, BundledFonts.CollectionFor(_dwriteFactory, _fontFamily), _fontWeight, Vortice.DirectWrite.FontStyle.Normal, FontStretch.Normal, (float)key.Item2 / 10f, StringDecryptor.Decode_0());
			_formats[key] = value;
		}
		_defaultTextFormat = value;
	}

	private void ClearTextCaches()
	{
		foreach (LayoutEntry value in _layouts.Values)
		{
			value.Layout.Dispose();
		}
		_layouts.Clear();
		foreach (IDWriteTextFormat value2 in _formats.Values)
		{
			value2.Dispose();
		}
		_formats.Clear();
		_defaultTextFormat = null;
	}

	private LayoutEntry GetLayout(string text)
	{
		(string, IDWriteTextFormat) key = (text, _defaultTextFormat);
		if (!_layouts.TryGetValue(key, out LayoutEntry value))
		{
			IDWriteTextLayout iDWriteTextLayout = _dwriteFactory.CreateTextLayout(text, _defaultTextFormat, 2000f, 1000f);
			TextMetrics metrics = iDWriteTextLayout.Metrics;
			value = new LayoutEntry
			{
				Layout = iDWriteTextLayout,
				Width = metrics.WidthIncludingTrailingWhitespace,
				Height = metrics.Height
			};
			_layouts[key] = value;
		}
		value.LastFrame = _frame;
		return value;
	}

	public void SetFont(string fontFamily, float fontSize)
	{
		SetFont(fontFamily, fontSize, _fontWeight);
	}

	public void SetFont(string fontFamily, float fontSize, FontWeight weight)
	{
		if (_defaultTextFormat == null || _fontFamily != fontFamily || QuantizeSize(_currentFontSize) != QuantizeSize(fontSize) || _fontWeight != weight)
		{
			_fontFamily = fontFamily;
			_currentFontSize = fontSize;
			_fontWeight = weight;
			UpdateTextFormat();
		}
	}

	public void SetColor(Color4 color)
	{
		_solidBrush.Color = color;
	}

	public void DrawLine(Vector2 start, Vector2 end, Color4 color, float strokeWidth = 1f)
	{
		_solidBrush.Color = color;
		_context.DrawLine(start, end, _solidBrush, strokeWidth, _defaultStrokeStyle);
	}

	public void DrawLine(float x1, float y1, float x2, float y2, Color4 color, float strokeWidth = 1f)
	{
		DrawLine(new Vector2(x1, y1), new Vector2(x2, y2), color, strokeWidth);
	}

	public void DrawRectangle(RectangleF rect, Color4 color, float strokeWidth = 1f)
	{
		_solidBrush.Color = color;
		_context.DrawRectangle(rect, _solidBrush, strokeWidth, _defaultStrokeStyle);
	}

	public void DrawRectangle(float x, float y, float w, float h, Color4 color, float strokeWidth = 1f)
	{
		DrawRectangle(new RectangleF(x, y, w, h), color, strokeWidth);
	}

	public void DrawBitmap(ID2D1Bitmap bitmap, RectangleF destinationRectangle, float opacity = 1f)
	{
		if (!(bitmap == null))
		{
			RawRectF value = new RawRectF(destinationRectangle.Left, destinationRectangle.Top, destinationRectangle.Right, destinationRectangle.Bottom);
			_context.DrawBitmap(bitmap, value, opacity, BitmapInterpolationMode.Linear, null);
		}
	}

	public void DrawBitmap(ID2D1Bitmap bitmap, RectangleF destinationRectangle, RectangleF sourceRectangle, float opacity = 1f)
	{
		if (!(bitmap == null))
		{
			RawRectF rawRectF = new RawRectF(destinationRectangle.Left, destinationRectangle.Top, destinationRectangle.Right, destinationRectangle.Bottom);
			RawRectF rawRectF2 = new RawRectF(sourceRectangle.Left, sourceRectangle.Top, sourceRectangle.Right, sourceRectangle.Bottom);
			_context.DrawBitmap(bitmap, rawRectF, opacity, BitmapInterpolationMode.NearestNeighbor, rawRectF2);
		}
	}

	public void DrawEnchantGlint(ID2D1Bitmap atlas, RectangleF dest, RectangleF src)
	{
		if (atlas == null || dest.Width <= 0f)
		{
			return;
		}
		if (_glintBrush == null)
		{
			_glintStops = _context.CreateGradientStopCollection(new GradientStop[3]
			{
				new GradientStop
				{
					Position = 0f,
					Color = new Color4(0.62f, 0.32f, 1f, 0f)
				},
				new GradientStop
				{
					Position = 0.5f,
					Color = new Color4(0.8f, 0.55f, 1f, 0.75f)
				},
				new GradientStop
				{
					Position = 1f,
					Color = new Color4(0.62f, 0.32f, 1f, 0f)
				}
			});
			_glintBrush = _context.CreateLinearGradientBrush(new LinearGradientBrushProperties
			{
				StartPoint = Vector2.Zero,
				EndPoint = Vector2.One
			}, _glintStops);
		}
		float width = dest.Width;
		float num = width * 0.45f;
		float num2 = (float)(Environment.TickCount64 % 2600) / 2600f;
		float num3 = dest.Left + 2f * num - num2 * (2f * width + 2f * num);
		_glintBrush.StartPoint = new Vector2(num3, dest.Top);
		_glintBrush.EndPoint = new Vector2(num3 + num, dest.Top + num);
		RawRectF value = new RawRectF(dest.Left, dest.Top, dest.Right, dest.Bottom);
		RawRectF value2 = new RawRectF(src.Left, src.Top, src.Right, src.Bottom);
		AntialiasMode antialiasMode = _context.AntialiasMode;
		_context.AntialiasMode = AntialiasMode.Aliased;
		try
		{
			_solidBrush.Color = new Color4(0.55f, 0.25f, 1f, 0.22f);
			_context.FillOpacityMask(atlas, _solidBrush, value, value2);
			_context.FillOpacityMask(atlas, _glintBrush, value, value2);
		}
		finally
		{
			_context.AntialiasMode = antialiasMode;
		}
	}

	public void FillRectangle(RectangleF rect, Color4 color)
	{
		_solidBrush.Color = color;
		_context.FillRectangle(rect, _solidBrush);
	}

	public void FillRectangle(float x, float y, float w, float h, Color4 color)
	{
		FillRectangle(new RectangleF(x, y, w, h), color);
	}

	public void DrawRoundedRectangle(RoundedRectangle roundedRect, Color4 color, float strokeWidth = 1f)
	{
		_solidBrush.Color = color;
		_context.DrawRoundedRectangle(roundedRect, _solidBrush, strokeWidth, _defaultStrokeStyle);
	}

	public void DrawRoundedRectangle(float x, float y, float w, float h, float rx, float ry, Color4 color, float strokeWidth = 1f)
	{
		RoundedRectangle roundedRect = new RoundedRectangle(new RectangleF(x, y, w, h), rx, ry);
		DrawRoundedRectangle(roundedRect, color, strokeWidth);
	}

	public void FillRoundedRectangle(RoundedRectangle roundedRect, Color4 color)
	{
		_solidBrush.Color = color;
		_context.FillRoundedRectangle(roundedRect, _solidBrush);
	}

	public void FillRoundedRectangle(float x, float y, float w, float h, float rx, float ry, Color4 color)
	{
		RoundedRectangle roundedRect = new RoundedRectangle(new RectangleF(x, y, w, h), rx, ry);
		FillRoundedRectangle(roundedRect, color);
	}

	public void DrawText(string text, float x, float y, Color4 color, float fontSize = 13f, bool centered = false)
	{
		if (!string.IsNullOrEmpty(text))
		{
			SetFont(_fontFamily, fontSize);
			_solidBrush.Color = color;
			LayoutEntry layout = GetLayout(text);
			float x2 = (centered ? (x - layout.Width * 0.5f) : x);
			_context.DrawTextLayout(new Vector2(x2, y), layout.Layout, _solidBrush);
		}
	}

	public void DrawTextWithOutline(string text, float x, float y, Color4 color, float fontSize)
	{
		float num = Math.Max(1f, fontSize / 26f);
		Color4 color2 = new Color4(0f, 0f, 0f, 0.55f);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					DrawText(text, x + (float)i * num, y + (float)j * num, color2, fontSize);
				}
			}
		}
		DrawText(text, x, y, color, fontSize);
	}

	public (float Width, float Height) MeasureText(string text, float fontSize = 13f)
	{
		if (string.IsNullOrEmpty(text))
		{
			return (Width: 0f, Height: 0f);
		}
		SetFont(_fontFamily, fontSize);
		LayoutEntry layout = GetLayout(text);
		return (Width: layout.Width, Height: layout.Height);
	}

	public void DrawEllipse(Vector2 center, float radiusX, float radiusY, Color4 color, float strokeWidth = 1f)
	{
		_solidBrush.Color = color;
		Ellipse ellipse = new Ellipse(in center, radiusX, radiusY);
		_context.DrawEllipse(ellipse, _solidBrush, strokeWidth, _defaultStrokeStyle);
	}

	public void FillEllipse(Vector2 center, float radiusX, float radiusY, Color4 color)
	{
		_solidBrush.Color = color;
		Ellipse ellipse = new Ellipse(in center, radiusX, radiusY);
		_context.FillEllipse(ellipse, _solidBrush);
	}

	public void FillGlow(Vector2 center, float radius, Color4 color)
	{
		if (radius <= 0f || color.A <= 0f)
		{
			return;
		}
		using (ID2D1GradientStopCollection gradientStopCollection = _context.CreateGradientStopCollection(new GradientStop[4]
		{
			new GradientStop
			{
				Position = 0f,
				Color = At(1f)
			},
			new GradientStop
			{
				Position = 0.25f,
				Color = At(0.55f)
			},
			new GradientStop
			{
				Position = 0.6f,
				Color = At(0.15f)
			},
			new GradientStop
			{
				Position = 1f,
				Color = At(0f)
			}
		}))
		{
			using ID2D1RadialGradientBrush brush = _context.CreateRadialGradientBrush(new RadialGradientBrushProperties
			{
				Center = center,
				RadiusX = radius,
				RadiusY = radius
			}, gradientStopCollection);
			_context.FillEllipse(new Ellipse(in center, radius, radius), brush);
		}
		Color4 At(float k)
		{
			return new Color4(color.R, color.G, color.B, color.A * k);
		}
	}

	public void FillPolygon(Vector2[] points, Color4 color)
	{
		if (points == null || points.Length < 3)
		{
			return;
		}
		using ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.BeginFigure(points[0], FigureBegin.Filled);
			for (int i = 1; i < points.Length; i++)
			{
				iD2D1GeometrySink.AddLine(points[i]);
			}
			iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
			iD2D1GeometrySink.Close();
		}
		_solidBrush.Color = color;
		_context.FillGeometry(iD2D1PathGeometry, _solidBrush);
	}

	public void DrawSegments(IReadOnlyList<Vector2> pts, Color4 color, float strokeWidth = 1f)
	{
		using ID2D1PathGeometry iD2D1PathGeometry = CreateSegmentsGeometry(pts);
		if (!(iD2D1PathGeometry == null))
		{
			_solidBrush.Color = color;
			_context.DrawGeometry(iD2D1PathGeometry, _solidBrush, strokeWidth, _defaultStrokeStyle);
		}
	}

	public ID2D1PathGeometry? CreateSegmentsGeometry(IReadOnlyList<Vector2> pts)
	{
		if (pts == null || pts.Count < 2)
		{
			return null;
		}
		ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		using ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open();
		for (int i = 0; i + 1 < pts.Count; i += 2)
		{
			iD2D1GeometrySink.BeginFigure(pts[i], FigureBegin.Hollow);
			iD2D1GeometrySink.AddLine(pts[i + 1]);
			iD2D1GeometrySink.EndFigure(FigureEnd.Open);
		}
		iD2D1GeometrySink.Close();
		return iD2D1PathGeometry;
	}

	public bool BeginGlow()
	{
		if (_glowPrevTarget != null)
		{
			return false;
		}
		try
		{
			SizeI pixelSize = _context.PixelSize;
			if (pixelSize.Width <= 0 || pixelSize.Height <= 0)
			{
				return false;
			}
			if (_glowTarget == null || _glowSize.Width != pixelSize.Width || _glowSize.Height != pixelSize.Height)
			{
				_glowTarget?.Dispose();
				_glowTarget = _context.CreateBitmap(pixelSize, IntPtr.Zero, 0u, new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f, BitmapOptions.Target));
				_glowSize = pixelSize;
			}
			_glowFrame = _frame;
			_glowPrevTarget = _context.Target;
			_context.Target = _glowTarget;
			_context.Clear(new Color4(0f, 0f, 0f, 0f));
			return true;
		}
		catch
		{
			RestoreGlowTarget();
			return false;
		}
	}

	public unsafe void EndGlow(float blur = 5f, int strength = 2)
	{
		if (_glowPrevTarget == null)
		{
			return;
		}
		RestoreGlowTarget();
		try
		{
			if (_glowBlur == null)
			{
				_glowBlur = new ID2D1Effect(_context.CreateEffect(EffectGuids.GaussianBlur));
				uint num = 0u;
				_glowBlur.SetValue(1u, PropertyType.Enum, &num, 4u);
			}
			if (blur != _glowBlurSet)
			{
				float num2 = blur;
				_glowBlur.SetValue(0u, PropertyType.Float, &num2, 4u);
				_glowBlurSet = blur;
			}
			_glowBlur.SetInput(0u, _glowTarget, true);
			using ID2D1Image image = _glowBlur.Output;
			Matrix3x2 transform = _context.Transform;
			_context.Transform = Matrix3x2.Identity;
			for (int i = 0; i < strength; i++)
			{
				_context.DrawImage(image, null, null, InterpolationMode.Linear, CompositeMode.SourceOver);
			}
			_context.Transform = transform;
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_2521(), 446, StringDecryptor.Decode_2522());
		}
	}

	public void EndGlowScaled(float glowStrength)
	{
		float num = Math.Clamp(glowStrength, 0.1f, 4f);
		EndGlow(5f * num, Math.Clamp((int)MathF.Round(2f * num), 1, 4));
	}

	private void RestoreGlowTarget()
	{
		if (!(_glowPrevTarget == null))
		{
			_context.Target = _glowPrevTarget;
			_glowPrevTarget.Dispose();
			_glowPrevTarget = null;
		}
	}

	public ID2D1PathGeometry? CreateUnionOutline(IReadOnlyList<Vector2[]> polys, int start, int count)
	{
		if (polys == null || count <= 0)
		{
			return null;
		}
		using ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		bool flag = false;
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.SetFillMode(Vortice.Direct2D1.FillMode.Winding);
			for (int i = start; i < start + count && i < polys.Count; i++)
			{
				Vector2[] array = polys[i];
				if (array != null && array.Length >= 3)
				{
					iD2D1GeometrySink.BeginFigure(array[0], FigureBegin.Filled);
					for (int j = 1; j < array.Length; j++)
					{
						iD2D1GeometrySink.AddLine(array[j]);
					}
					iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
					flag = true;
				}
			}
			iD2D1GeometrySink.Close();
		}
		if (!flag)
		{
			return null;
		}
		ID2D1PathGeometry iD2D1PathGeometry2 = _context.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink2 = iD2D1PathGeometry2.Open())
		{
			iD2D1PathGeometry.Outline(iD2D1GeometrySink2);
			iD2D1GeometrySink2.Close();
		}
		return iD2D1PathGeometry2;
	}

	public ID2D1PathGeometry? CreatePolygonMinus(Vector2[] poly, ID2D1Geometry? cut)
	{
		if (poly == null || poly.Length < 3)
		{
			return null;
		}
		ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.BeginFigure(poly[0], FigureBegin.Filled);
			for (int i = 1; i < poly.Length; i++)
			{
				iD2D1GeometrySink.AddLine(poly[i]);
			}
			iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
			iD2D1GeometrySink.Close();
		}
		if (cut == null)
		{
			return iD2D1PathGeometry;
		}
		using (iD2D1PathGeometry)
		{
			ID2D1PathGeometry iD2D1PathGeometry2 = _context.Factory.CreatePathGeometry();
			using (ID2D1GeometrySink iD2D1GeometrySink2 = iD2D1PathGeometry2.Open())
			{
				iD2D1PathGeometry.CombineWithGeometry(cut, CombineMode.Exclude, iD2D1GeometrySink2);
				iD2D1GeometrySink2.Close();
			}
			return iD2D1PathGeometry2;
		}
	}

	public void FillGeometry(ID2D1Geometry geometry, Color4 color)
	{
		if (!(geometry == null))
		{
			_solidBrush.Color = color;
			_context.FillGeometry(geometry, _solidBrush);
		}
	}

	public void DrawGeometry(ID2D1Geometry geometry, Color4 color, float strokeWidth = 1f)
	{
		if (!(geometry == null))
		{
			_solidBrush.Color = color;
			_context.DrawGeometry(geometry, _solidBrush, strokeWidth, _defaultStrokeStyle);
		}
	}

	public void FillQuads(IReadOnlyList<Vector2> pts, Color4 color)
	{
		if (pts == null || pts.Count < 4)
		{
			return;
		}
		using ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.SetFillMode(Vortice.Direct2D1.FillMode.Winding);
			for (int i = 0; i + 3 < pts.Count; i += 4)
			{
				iD2D1GeometrySink.BeginFigure(pts[i], FigureBegin.Filled);
				iD2D1GeometrySink.AddLine(pts[i + 1]);
				iD2D1GeometrySink.AddLine(pts[i + 2]);
				iD2D1GeometrySink.AddLine(pts[i + 3]);
				iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
			}
			iD2D1GeometrySink.Close();
		}
		_solidBrush.Color = color;
		_context.FillGeometry(iD2D1PathGeometry, _solidBrush);
	}

	public void FillPolygons(IReadOnlyList<Vector2[]> polygons, Color4 color)
	{
		if (polygons == null || polygons.Count == 0)
		{
			return;
		}
		using ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		bool flag = false;
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.SetFillMode(Vortice.Direct2D1.FillMode.Winding);
			foreach (Vector2[] polygon in polygons)
			{
				if (polygon != null && polygon.Length >= 3)
				{
					iD2D1GeometrySink.BeginFigure(polygon[0], FigureBegin.Filled);
					for (int i = 1; i < polygon.Length; i++)
					{
						iD2D1GeometrySink.AddLine(polygon[i]);
					}
					iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
					flag = true;
				}
			}
			iD2D1GeometrySink.Close();
		}
		if (flag)
		{
			_solidBrush.Color = color;
			_context.FillGeometry(iD2D1PathGeometry, _solidBrush);
		}
	}

	public void DrawPolyline(IReadOnlyList<Vector2> points, bool closed, Color4 color, float strokeWidth = 1f)
	{
		if (points == null || points.Count < 2)
		{
			return;
		}
		using ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.BeginFigure(points[0], FigureBegin.Hollow);
			for (int i = 1; i < points.Count; i++)
			{
				iD2D1GeometrySink.AddLine(points[i]);
			}
			iD2D1GeometrySink.EndFigure(closed ? FigureEnd.Closed : FigureEnd.Open);
			iD2D1GeometrySink.Close();
		}
		_solidBrush.Color = color;
		_context.DrawGeometry(iD2D1PathGeometry, _solidBrush, strokeWidth, _roundStrokeStyle);
	}

	public void DrawPolygon(Vector2[] points, Color4 color, float strokeWidth = 1f)
	{
		if (points == null || points.Length < 2)
		{
			return;
		}
		using ID2D1PathGeometry iD2D1PathGeometry = _context.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.BeginFigure(points[0], FigureBegin.Hollow);
			for (int i = 1; i < points.Length; i++)
			{
				iD2D1GeometrySink.AddLine(points[i]);
			}
			iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
			iD2D1GeometrySink.Close();
		}
		_solidBrush.Color = color;
		_context.DrawGeometry(iD2D1PathGeometry, _solidBrush, strokeWidth, _defaultStrokeStyle);
	}

	public void Dispose()
	{
		ClearTextCaches();
		_glowBlur?.Dispose();
		_glowTarget?.Dispose();
		_glintBrush?.Dispose();
		_glintStops?.Dispose();
		_defaultStrokeStyle.Dispose();
		_roundStrokeStyle.Dispose();
		_solidBrush.Dispose();
	}
}
