using System;
using System.Runtime.InteropServices;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;

namespace ns1;

internal static class Class529
{
	internal static ID2D1Bitmap? iD2D1Bitmap;

	internal static ID2D1DeviceContext? iD2D1DeviceContext;

	internal static int @int = -1;

	internal static readonly object @object = new object();

	public static ID2D1Bitmap? smethod_2372(ID2D1DeviceContext P_0)
	{
		lock (@object)
		{
			if ((object)P_0 == iD2D1DeviceContext && @int == ClientCore.smethod_246())
			{
				return iD2D1Bitmap;
			}
			iD2D1Bitmap?.Dispose();
			iD2D1Bitmap = null;
			iD2D1DeviceContext = P_0;
			@int = ClientCore.smethod_246();
			byte[] sproperty_ = ClientCore.sproperty_4;
			int num = ClientCore.smethod_242();
			int num2 = ClientCore.smethod_244();
			if (sproperty_ == null || num <= 0 || num2 <= 0)
			{
				return null;
			}
			GCHandle gCHandle = GCHandle.Alloc(sproperty_, GCHandleType.Pinned);
			try
			{
				iD2D1Bitmap = P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(num, num2), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(num * 4));
			}
			catch (Exception)
			{
			}
			finally
			{
				gCHandle.Free();
			}
			return iD2D1Bitmap;
		}
	}
}
