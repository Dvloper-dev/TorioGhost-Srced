using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;

namespace ns1;

internal static class Class526
{
	internal sealed class Class527
	{
		public ID2D1Bitmap[] array;

		public byte[] array_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct213
	{
		public float @float;

		public float float_0;

		public float float_1;

		public float float_2;

		public float float_3;
	}

	internal static readonly float[] array = new float[3] { 1f, 0.8f, 0.62f };

	internal static readonly Dictionary<(int W, int H), Class527?> dictionary_2 = new Dictionary<(int, int), Class527>();

	internal static readonly HashSet<(int W, int H)> hashSet_1 = new HashSet<(int, int)>();

	internal static ID2D1DeviceContext? iD2D1DeviceContext;

	internal static int @int = -1;

	internal static int int_0 = -1;

	internal static readonly object @object = new object();

	internal const long @long = 2000L;

	internal static long long_0;

	internal static readonly HashSet<(int, int, int, int)> hashSet_1_0 = new HashSet<(int, int, int, int)>();

	internal const float @float = 0.02f;

	public static bool smethod_2363(DirectRenderContext P_0, ClientCore.Class107 P_1, float P_2, float P_3, float P_4)
	{
		ID2D1DeviceContext deviceContext = P_0.DeviceContext;
		Class527 @class = smethod_2367(deviceContext, P_1);
		if (@class == null)
		{
			return false;
		}
		Matrix3x2 transform = deviceContext.Transform;
		AntialiasMode antialiasMode = deviceContext.AntialiasMode;
		deviceContext.AntialiasMode = AntialiasMode.Aliased;
		try
		{
			if (!P_1.method_379())
			{
				smethod_2366(deviceContext, transform, @class.array[0], P_1.method_381(), new Vector2(P_2, P_3), new Vector2(P_4, 0f), new Vector2(0f, P_4));
				return true;
			}
			ClientCore.Struct31[] array = P_1.method_389();
			if (array != null && array.Length > 0)
			{
				smethod_2364(deviceContext, transform, @class, array, P_2, P_3, P_4);
				return true;
			}
			float num = 1f - 2f * P_1.method_387();
			float num2 = P_4 / 2f;
			float num3 = P_4 * 0.866f * num;
			float num4 = P_4 / 4f * num;
			float num5 = P_2 + (P_4 - num3) / 2f;
			float x = num5 + num3 / 2f;
			float num6 = P_3 + (P_4 - (2f * num4 + num2)) / 2f;
			Vector2 vector = new Vector2(x, num6);
			Vector2 vector2 = new Vector2(num5, num6 + num4);
			Vector2 vector3 = new Vector2(x, num6 + 2f * num4);
			Vector2 vector4 = new Vector2(num5 + num3, num6 + num4);
			smethod_2366(deviceContext, transform, @class.array[0], P_1.method_381(), vector2, vector - vector2, vector3 - vector2);
			smethod_2366(deviceContext, transform, @class.array[1], P_1.method_383(), vector2, vector3 - vector2, new Vector2(0f, num2));
			smethod_2366(deviceContext, transform, @class.array[2], P_1.method_385(), vector3, vector4 - vector3, new Vector2(0f, num2));
			return true;
		}
		finally
		{
			deviceContext.Transform = transform;
			deviceContext.AntialiasMode = antialiasMode;
		}
	}

	internal static void smethod_2364(ID2D1DeviceContext P_0, Matrix3x2 P_1, Class527 P_2, ClientCore.Struct31[] P_3, float P_4, float P_5, float P_6)
	{
		Struct213 @struct = default(Struct213);
		@struct.float_1 = P_5;
		@struct.float_0 = P_6 * 0.866f;
		@struct.float_2 = P_6 / 4f;
		@struct.float_3 = P_6 / 2f;
		@struct.@float = P_4 + P_6 / 2f;
		ClientCore.Struct31[] array = (ClientCore.Struct31[])P_3.Clone();
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j + 1 < array.Length; j++)
			{
				if (smethod_2365(array[j + 1], array[j]) && !smethod_2365(array[j], array[j + 1]))
				{
					ref ClientCore.Struct31 reference = ref array[j];
					ref ClientCore.Struct31 reference2 = ref array[j + 1];
					ClientCore.Struct31 struct2 = array[j + 1];
					ClientCore.Struct31 struct3 = array[j];
					reference = struct2;
					reference2 = struct3;
				}
			}
		}
		ClientCore.Struct31[] array2 = array;
		for (int k = 0; k < array2.Length; k++)
		{
			ClientCore.Struct31 struct4 = array2[k];
			Vector3 vector = struct4.method_394();
			Vector3 vector2 = struct4.method_396();
			Vector3 vector3 = vector;
			Vector2 vector4 = smethod_2370(vector3.X, vector2.Y, vector3.Z, ref @struct);
			smethod_2366(P_0, P_1, P_2.array[0], struct4.method_398(), vector4, smethod_2370(vector2.X, vector2.Y, vector3.Z, ref @struct) - vector4, smethod_2370(vector3.X, vector2.Y, vector2.Z, ref @struct) - vector4);
			Vector2 vector5 = smethod_2370(vector3.X, vector2.Y, vector3.Z, ref @struct);
			smethod_2366(P_0, P_1, P_2.array[1], struct4.method_400(), vector5, smethod_2370(vector3.X, vector2.Y, vector2.Z, ref @struct) - vector5, smethod_2370(vector3.X, vector3.Y, vector3.Z, ref @struct) - vector5);
			Vector2 vector6 = smethod_2370(vector3.X, vector2.Y, vector2.Z, ref @struct);
			smethod_2366(P_0, P_1, P_2.array[2], struct4.method_402(), vector6, smethod_2370(vector2.X, vector2.Y, vector2.Z, ref @struct) - vector6, smethod_2370(vector3.X, vector3.Y, vector2.Z, ref @struct) - vector6);
		}
	}

	internal static bool smethod_2365(ClientCore.Struct31 P_0, ClientCore.Struct31 P_1)
	{
		if (!(P_0.method_394().X >= P_1.method_396().X - 0.0001f) && !(P_0.method_396().Z <= P_1.method_394().Z + 0.0001f))
		{
			return P_0.method_396().Y <= P_1.method_394().Y + 0.0001f;
		}
		return true;
	}

	internal static void smethod_2366(ID2D1DeviceContext P_0, Matrix3x2 P_1, ID2D1Bitmap P_2, ClientCore.Struct30 P_3, Vector2 P_4, Vector2 P_5, Vector2 P_6)
	{
		P_0.Transform = new Matrix3x2(P_5.X, P_5.Y, P_6.X, P_6.Y, P_4.X, P_4.Y) * P_1;
		Int32Rect int32Rect = P_3.method_371();
		P_0.DrawBitmap(sourceRectangle: new RawRectF(int32Rect.X, int32Rect.Y, int32Rect.X + int32Rect.Width, int32Rect.Y + int32Rect.Height), bitmap: P_2, destinationRectangle: new RawRectF(-0.02f, -0.02f, 1.02f, 1.02f), opacity: 1f, interpolationMode: BitmapInterpolationMode.NearestNeighbor);
	}

	internal static Class527? smethod_2367(ID2D1DeviceContext P_0, ClientCore.Class107 P_1)
	{
		int num = P_1.method_381().method_373();
		int num2 = P_1.method_381().method_375();
		lock (@object)
		{
			if ((object)P_0 != iD2D1DeviceContext)
			{
				foreach (Class527 value2 in dictionary_2.Values)
				{
					if (value2 != null)
					{
						ID2D1Bitmap[] array = value2.array;
						for (int i = 0; i < array.Length; i++)
						{
							array[i].Dispose();
						}
					}
				}
				dictionary_2.Clear();
				hashSet_1.Clear();
				iD2D1DeviceContext = P_0;
			}
			int num3 = ClientCore.smethod_249();
			int num4 = ClientCore.smethod_339();
			if (@int != num3 || int_0 != num4)
			{
				hashSet_1.Clear();
				@int = num3;
				int_0 = num4;
			}
			dictionary_2.TryGetValue((num, num2), out Class527 value);
			if (hashSet_1.Contains((num, num2)))
			{
				return value;
			}
			long tickCount = Environment.TickCount64;
			if (value == null && tickCount - long_0 < 2000)
			{
				return null;
			}
			byte[] array2 = ClientCore.smethod_330(num, num2, value == null);
			if (array2 == null && value == null)
			{
				long_0 = tickCount;
				if (!hashSet_1_0.Add((num, num2, ClientCore.smethod_249(), ClientCore.smethod_339())))
				{
				}
			}
			else
			{
				hashSet_1.Add((num, num2));
			}
			if (value != null && value.array_0 == array2)
			{
				return value;
			}
			if (value != null)
			{
				ID2D1Bitmap[] array = value.array;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
			}
			Class527 @class = null;
			if (array2 != null)
			{
				try
				{
					ID2D1Bitmap[] array3 = new ID2D1Bitmap[Class526.array.Length];
					for (int j = 0; j < Class526.array.Length; j++)
					{
						array3[j] = smethod_2369(P_0, smethod_2368(array2, Class526.array[j]), num, num2);
					}
					@class = new Class527
					{
						array = array3,
						array_0 = array2
					};
				}
				catch (Exception)
				{
				}
			}
			dictionary_2[(num, num2)] = value;
			return @class;
		}
	}

	internal static byte[] smethod_2368(byte[] P_0, float P_1)
	{
		if (P_1 >= 0.999f)
		{
			return P_0;
		}
		byte[] array = new byte[P_0.Length];
		for (int i = 0; i < P_0.Length; i += 4)
		{
			array[i] = (byte)((float)(int)P_0[i] * P_1);
			array[i + 1] = (byte)((float)(int)P_0[i + 1] * P_1);
			array[i + 2] = (byte)((float)(int)P_0[i + 2] * P_1);
			array[i + 3] = P_0[i + 3];
		}
		return array;
	}

	internal static ID2D1Bitmap smethod_2369(ID2D1DeviceContext P_0, byte[] P_1, int P_2, int P_3)
	{
		GCHandle gCHandle = GCHandle.Alloc(P_1, GCHandleType.Pinned);
		try
		{
			return P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(P_2, P_3), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(P_2 * 4));
		}
		finally
		{
			gCHandle.Free();
		}
	}

	[CompilerGenerated]
	internal static Vector2 smethod_2370(float P_0, float P_1, float P_2, ref Struct213 P_3)
	{
		return new Vector2(P_3.@float + (P_0 + P_2 - 1f) * P_3.float_0 / 2f, P_3.float_1 + (P_2 - P_0 + 1f) * P_3.float_2 + (1f - P_1) * P_3.float_3);
	}
}
