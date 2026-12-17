using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Mathematics;

namespace ns2;

internal sealed class Class691
{
	[CompilerGenerated]
	private readonly int @int;

	[CompilerGenerated]
	private readonly int int_0;

	private readonly byte[] array;

	private BitmapSource? bitmapSource;

	private ID2D1DeviceContext? iD2D1DeviceContext;

	private ID2D1Bitmap1? iD2D1Bitmap1;

	private ID2D1BitmapBrush? iD2D1BitmapBrush;

	[SpecialName]
	[CompilerGenerated]
	public int method_1796()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_1797()
	{
		return int_0;
	}

	[SpecialName]
	public byte[] method_1798()
	{
		return array;
	}

	public Class691(int P_0, int P_1, byte[] P_2)
	{
		@int = P_0;
		int_0 = P_1;
		array = P_2;
	}

	[SpecialName]
	public BitmapSource method_1799()
	{
		if (this.bitmapSource == null)
		{
			BitmapSource bitmapSource = BitmapSource.Create(method_1796(), method_1797(), 96.0, 96.0, PixelFormats.Pbgra32, null, array, method_1796() * 4);
			bitmapSource.Freeze();
			this.bitmapSource = bitmapSource;
		}
		return this.bitmapSource;
	}

	public ID2D1BitmapBrush? method_1800(ID2D1DeviceContext P_0)
	{
		if ((object)P_0 != iD2D1DeviceContext)
		{
			iD2D1BitmapBrush?.Dispose();
			iD2D1Bitmap1?.Dispose();
			iD2D1BitmapBrush = null;
			iD2D1Bitmap1 = null;
			iD2D1DeviceContext = P_0;
			GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			try
			{
				iD2D1Bitmap1 = P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(method_1796(), method_1797()), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(method_1796() * 4));
				iD2D1BitmapBrush = P_0.CreateBitmapBrush(iD2D1Bitmap1, new BitmapBrushProperties(ExtendMode.Clamp, ExtendMode.Clamp, BitmapInterpolationMode.Linear));
			}
			catch (Exception)
			{
			}
			finally
			{
				gCHandle.Free();
			}
		}
		return iD2D1BitmapBrush;
	}

	public static bool smethod_3308(Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3, Vector2 P_4, Vector2 P_5, out Matrix3x2 P_6)
	{
		P_6 = default(Matrix3x2);
		float num = P_1.X - P_0.X;
		float num2 = P_1.Y - P_0.Y;
		float num3 = P_2.X - P_0.X;
		float num4 = P_2.Y - P_0.Y;
		float num5 = num * num4 - num3 * num2;
		if (MathF.Abs(num5) < 1E-06f)
		{
			return false;
		}
		Vector2 vector = P_4 - P_3;
		Vector2 vector2 = P_5 - P_3;
		Vector2 vector3 = (num4 * vector - num2 * vector2) / num5;
		Vector2 vector4 = ((0f - num3) * vector + num * vector2) / num5;
		Vector2 vector5 = P_3 - P_0.X * vector3 - P_0.Y * vector4;
		P_6 = new Matrix3x2(vector3.X, vector3.Y, vector4.X, vector4.Y, vector5.X, vector5.Y);
		if (float.IsFinite(P_6.M11) && float.IsFinite(P_6.M22) && float.IsFinite(P_6.M31))
		{
			return float.IsFinite(P_6.M32);
		}
		return false;
	}
}
