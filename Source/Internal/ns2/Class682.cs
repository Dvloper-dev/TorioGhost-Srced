using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns3;

namespace ns2;

internal static class Class682
{
	private sealed class Class683
	{
		public WriteableBitmap? writeableBitmap;

		public ID2D1DeviceContext? iD2D1DeviceContext;

		public ID2D1Bitmap1? iD2D1Bitmap1;

		public int @int;

		public int int_0;
	}

	private readonly struct Struct314
	{
		public readonly int @int;

		public readonly int int_0;

		public readonly System.Windows.Rect rect;

		public Struct314(int P_0, int P_1, System.Windows.Rect P_2)
		{
			@int = P_0;
			int_0 = P_1;
			rect = P_2;
		}
	}

	[CompilerGenerated]
	private sealed class Class684
	{
		public int @int;

		public int int_0;

		public int int_1;

		public int int_2;

		public List<Struct294> list_1;

		public float @float;

		public float float_0;

		public float float_1;

		public int int_3;

		internal void method_1781(int P_0)
		{
			int num = P_0 * @int;
			int num2 = Math.Min(int_0, num + @int);
			if (num >= num2)
			{
				return;
			}
			int num3 = num * int_1;
			int num4 = num2 * int_1 - 1;
			Array.Clear(array, num3 * int_2, (num4 - num3 + 1) * int_2);
			Array.Clear(array_0, num3 * int_2, (num4 - num3 + 1) * int_2);
			foreach (int item in list_1_0)
			{
				smethod_3246(list_1[item], @float, float_0, float_1, int_2, num3, num4, true);
			}
			foreach (int item2 in Class682.list_1)
			{
				smethod_3246(list_1[item2], @float, float_0, float_1, int_2, num3, num4, false);
			}
			if (int_1 == 1)
			{
				smethod_3244(int_3, num, num2);
			}
			else
			{
				smethod_3243(int_2, int_3, num, num2);
			}
		}
	}

	private const int @int = 2;

	private const int int_0 = 160000;

	private const int int_1 = 4096;

	private static uint[] array = Array.Empty<uint>();

	private static float[] array_0 = Array.Empty<float>();

	private static byte[] array_1 = Array.Empty<byte>();

	private static readonly List<int> list_1 = new List<int>(1024);

	private static readonly object @object = new object();

	private static readonly Dictionary<List<Struct294>, Class683> dictionary_2 = new Dictionary<List<Struct294>, Class683>();

	private const int int_2 = 8;

	private static readonly List<int> list_1_0 = new List<int>(2048);

	private static Class683 smethod_3237(List<Struct294> P_0)
	{
		if (!dictionary_2.TryGetValue(P_0, out Class683 value))
		{
			value = (dictionary_2[P_0] = new Class683());
		}
		return value;
	}

	public static bool smethod_3238(List<Struct294> P_0)
	{
		foreach (Struct294 item in P_0)
		{
			if (item.method_1671().X > 0f)
			{
				return true;
			}
		}
		return false;
	}

	public static void smethod_3239(DrawingContext P_0, List<Struct294> P_1, double P_2)
	{
		lock (@object)
		{
			if (smethod_3242(P_1, P_2, out var @struct))
			{
				Class683 @class = smethod_3237(P_1);
				if (@class.writeableBitmap == null || @class.writeableBitmap.PixelWidth != @struct.@int || @class.writeableBitmap.PixelHeight != @struct.int_0)
				{
					@class.writeableBitmap = new WriteableBitmap(@struct.@int, @struct.int_0, 96.0 * P_2, 96.0 * P_2, PixelFormats.Pbgra32, null);
				}
				@class.writeableBitmap.WritePixels(new Int32Rect(0, 0, @struct.@int, @struct.int_0), array_1, @struct.@int * 4, 0);
				P_0.DrawImage(@class.writeableBitmap, @struct.rect);
			}
		}
	}

	public static void smethod_3240(List<Struct294> P_0, WriteableBitmap P_1)
	{
		lock (@object)
		{
			int pixelWidth = P_1.PixelWidth;
			int pixelHeight = P_1.PixelHeight;
			if (smethod_3242(P_0, 1.0, out var _, pixelWidth, pixelHeight))
			{
				P_1.WritePixels(new Int32Rect(0, 0, pixelWidth, pixelHeight), array_1, pixelWidth * 4, 0);
			}
		}
	}

	public static void smethod_3241(DirectRenderContext P_0, List<Struct294> P_1, double P_2)
	{
		if (Class676.smethod_3226(P_0, P_1, P_2))
		{
			return;
		}
		lock (@object)
		{
			if (!smethod_3242(P_1, P_2, out var @struct))
			{
				return;
			}
			ID2D1DeviceContext deviceContext = P_0.DeviceContext;
			Class683 @class = smethod_3237(P_1);
			if ((object)deviceContext != @class.iD2D1DeviceContext || @class.iD2D1Bitmap1 == null || @class.@int != @struct.@int || @class.int_0 != @struct.int_0)
			{
				@class.iD2D1Bitmap1?.Dispose();
				@class.iD2D1Bitmap1 = null;
				@class.iD2D1DeviceContext = deviceContext;
				try
				{
					@class.iD2D1Bitmap1 = deviceContext.CreateBitmap(bitmapProperties: new BitmapProperties1(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(@struct.@int, @struct.int_0), sourceData: IntPtr.Zero, pitch: 0u);
					@class.@int = @struct.@int;
					@class.int_0 = @struct.int_0;
				}
				catch (Exception)
				{
					return;
				}
			}
			GCHandle gCHandle = GCHandle.Alloc(array_1, GCHandleType.Pinned);
			try
			{
				@class.iD2D1Bitmap1.CopyFromMemory(gCHandle.AddrOfPinnedObject(), (uint)(@struct.@int * 4));
			}
			finally
			{
				gCHandle.Free();
			}
			System.Windows.Rect rect = @struct.rect;
			P_0.DrawBitmap(@class.iD2D1Bitmap1, new RectangleF((float)rect.X, (float)rect.Y, (float)rect.Width, (float)rect.Height));
		}
	}

	private static bool smethod_3242(List<Struct294> P_0, double P_1, out Struct314 P_2, int P_3 = 0, int P_4 = 0)
	{
		P_2 = default(Struct314);
		bool flag = P_3 > 0 && P_4 > 0;
		float x = float.MaxValue;
		float x2 = float.MaxValue;
		float x3 = float.MinValue;
		float x4 = float.MinValue;
		int num = 0;
		foreach (Struct294 item in P_0)
		{
			if (!(item.method_1671().X <= 0f) && !item.method_1675())
			{
				num++;
				x = MathF.Min(x, MathF.Min(item.vector2.X, MathF.Min(item.vector2_0.X, item.vector2_1.X)));
				x3 = MathF.Max(x3, MathF.Max(item.vector2.X, MathF.Max(item.vector2_0.X, item.vector2_1.X)));
				x2 = MathF.Min(x2, MathF.Min(item.vector2.Y, MathF.Min(item.vector2_0.Y, item.vector2_1.Y)));
				x4 = MathF.Max(x4, MathF.Max(item.vector2.Y, MathF.Max(item.vector2_0.Y, item.vector2_1.Y)));
			}
		}
		if (num == 0 && !flag)
		{
			return false;
		}
		float num2 = (float)P_1;
		int int_3;
		int int_4;
		if (flag)
		{
			x = (x2 = 0f);
			int_3 = P_3;
			int_4 = P_4;
		}
		else
		{
			(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
			float y = (float)(tuple?.Item3 ?? 3840) / num2;
			float y2 = (float)(tuple?.Item4 ?? 2160) / num2;
			x = MathF.Floor(MathF.Max(x, -64f)) - 1f;
			x2 = MathF.Floor(MathF.Max(x2, -64f)) - 1f;
			x3 = MathF.Ceiling(MathF.Min(x3, y)) + 1f;
			x4 = MathF.Ceiling(MathF.Min(x4, y2)) + 1f;
			if (x3 <= x || x4 <= x2)
			{
				return false;
			}
			int_3 = smethod_3245((int)MathF.Ceiling((x3 - x) * (float)P_1), 32);
			int_4 = smethod_3245((int)MathF.Ceiling((x4 - x2) * (float)P_1), 32);
		}
		int int_5 = ((!flag && int_3 * int_4 > 160000) ? 1 : 2);
		float float_1 = num2 * (float)int_5;
		int int_6 = int_3 * int_5;
		int num3 = int_4 * int_5;
		if (int_6 > 4096 || num3 > 4096)
		{
			return false;
		}
		int num4 = int_6 * num3;
		if (array.Length < num4)
		{
			array = new uint[num4];
			array_0 = new float[num4];
		}
		int num5 = int_3 * int_4 * 4;
		if (array_1.Length < num5)
		{
			array_1 = new byte[num5];
		}
		list_1_0.Clear();
		list_1.Clear();
		for (int i = 0; i < P_0.Count; i++)
		{
			Struct294 @struct = P_0[i];
			if (!(@struct.method_1671().X <= 0f))
			{
				if (@struct.method_1675())
				{
					list_1_0.Add(i);
				}
				else if (@struct.method_1677() || (@struct.class691 == null && @struct.vector4.W < 0.995f))
				{
					list_1.Add(i);
				}
				else
				{
					list_1_0.Add(i);
				}
			}
		}
		int num6 = ((int_4 < 256) ? 1 : Math.Clamp(int_4 / 48, 1, 8));
		int @int = (int_4 + num6 - 1) / num6;
		float @float = x;
		float float_2 = x2;
		Parallel.For(0, num6, delegate(int num8)
		{
			int num7 = num8 * @int;
			int num9 = Math.Min(int_4, num7 + @int);
			if (num7 < num9)
			{
				int num10 = num7 * int_5;
				int num11 = num9 * int_5 - 1;
				Array.Clear(array, num10 * int_6, (num11 - num10 + 1) * int_6);
				Array.Clear(array_0, num10 * int_6, (num11 - num10 + 1) * int_6);
				foreach (int item2 in list_1_0)
				{
					smethod_3246(P_0[item2], @float, float_2, float_1, int_6, num10, num11, true);
				}
				foreach (int item3 in list_1)
				{
					smethod_3246(P_0[item3], @float, float_2, float_1, int_6, num10, num11, false);
				}
				if (int_5 == 1)
				{
					smethod_3244(int_3, num7, num9);
				}
				else
				{
					smethod_3243(int_6, int_3, num7, num9);
				}
			}
		});
		P_2 = new Struct314(int_3, int_4, new System.Windows.Rect(x, x2, (double)int_3 / P_1, (double)int_4 / P_1));
		return true;
	}

	private static void smethod_3243(int P_0, int P_1, int P_2, int P_3)
	{
		for (int i = P_2; i < P_3; i++)
		{
			int num = i * 2 * P_0;
			int num2 = num + P_0;
			int num3 = i * P_1 * 4;
			int num4 = 0;
			while (num4 < P_1)
			{
				int num5 = num4 * 2;
				uint num6 = array[num + num5];
				uint num7 = array[num + num5 + 1];
				uint num8 = array[num2 + num5];
				uint num9 = array[num2 + num5 + 1];
				if ((num6 | num7 | num8 | num9) == 0)
				{
					array_1[num3] = (array_1[num3 + 1] = (array_1[num3 + 2] = (array_1[num3 + 3] = 0)));
				}
				else
				{
					array_1[num3] = (byte)((num6 & 0xFF) + (num7 & 0xFF) + (num8 & 0xFF) + (num9 & 0xFF) + 2 >> 2);
					array_1[num3 + 1] = (byte)(((num6 >> 8) & 0xFF) + ((num7 >> 8) & 0xFF) + ((num8 >> 8) & 0xFF) + ((num9 >> 8) & 0xFF) + 2 >> 2);
					array_1[num3 + 2] = (byte)(((num6 >> 16) & 0xFF) + ((num7 >> 16) & 0xFF) + ((num8 >> 16) & 0xFF) + ((num9 >> 16) & 0xFF) + 2 >> 2);
					array_1[num3 + 3] = (byte)((num6 >> 24) + (num7 >> 24) + (num8 >> 24) + (num9 >> 24) + 2 >> 2);
				}
				num4++;
				num3 += 4;
			}
		}
	}

	private static void smethod_3244(int P_0, int P_1, int P_2)
	{
		int num = (P_2 - P_1) * P_0;
		Buffer.BlockCopy(array, P_1 * P_0 * 4, array_1, P_1 * P_0 * 4, num * 4);
	}

	private static int smethod_3245(int P_0, int P_1)
	{
		return Math.Max(P_1, (P_0 + P_1 - 1) / P_1 * P_1);
	}

	private static void smethod_3246(in Struct294 p, float P_1, float P_2, float P_3, int P_4, int P_5, int P_6, bool P_7)
	{
		float num = (p.vector2.X - P_1) * P_3;
		float num2 = (p.vector2.Y - P_2) * P_3;
		float num3 = (p.vector2_0.X - P_1) * P_3;
		float num4 = (p.vector2_0.Y - P_2) * P_3;
		float num5 = (p.vector2_1.X - P_1) * P_3;
		float num6 = (p.vector2_1.Y - P_2) * P_3;
		int num7 = Math.Max(P_5, (int)MathF.Floor(MathF.Min(num2, MathF.Min(num4, num6))));
		int num8 = Math.Min(P_6, (int)MathF.Ceiling(MathF.Max(num2, MathF.Max(num4, num6))));
		if (num7 > num8)
		{
			return;
		}
		int num9 = Math.Max(0, (int)MathF.Floor(MathF.Min(num, MathF.Min(num3, num5))));
		int num10 = Math.Min(P_4 - 1, (int)MathF.Ceiling(MathF.Max(num, MathF.Max(num3, num5))));
		if (num9 > num10)
		{
			return;
		}
		float num11 = (num3 - num) * (num6 - num2) - (num4 - num2) * (num5 - num);
		if (MathF.Abs(num11) < 1E-06f)
		{
			return;
		}
		float num12 = 1f / num11;
		float num13 = (num4 - num6) * num12;
		float num14 = (num6 - num2) * num12;
		float num15 = 0f - (num13 + num14);
		float num16 = 1f / p.method_1671().X;
		float num17 = 1f / p.method_1671().Y;
		float num18 = 1f / p.method_1671().Z;
		Class691 @class = p.class691;
		byte[] array = @class?.method_1798();
		int num19 = @class?.method_1796() ?? 0;
		int num20 = @class?.method_1797() ?? 0;
		float num21 = 1f - p.vector4.W;
		uint num22 = 0u;
		float num23 = 1f;
		if (@class == null)
		{
			num23 = Math.Clamp(p.vector4.W, 0f, 1f);
			num22 = smethod_3248(p.vector4.X * num23, p.vector4.Y * num23, p.vector4.Z * num23, num23);
		}
		uint num24 = (uint)((1f - num23) * 256f);
		bool flag = p.method_1675();
		bool flag2 = p.method_1673().X > 0f;
		float x = p.method_1673().X;
		float y = p.method_1673().Y;
		float z = p.method_1673().Z;
		float num25 = Math.Clamp(p.vector4.X, 0f, 1f) * num23 * 255f;
		float num26 = Math.Clamp(p.vector4.Y, 0f, 1f) * num23 * 255f;
		float num27 = Math.Clamp(p.vector4.Z, 0f, 1f) * num23 * 255f;
		uint num28 = num22 & 0xFF000000u;
		bool flag3 = p.method_1677() && @class == null;
		float x2 = p.method_1679().X;
		float y2 = p.method_1679().Y;
		float z2 = p.method_1679().Z;
		float num29 = p.vector2_2.X * num16;
		float num30 = p.vector2_2.Y * num16;
		float num31 = p.vector2_3.X * num17;
		float num32 = p.vector2_3.Y * num17;
		float num33 = p.vector2_4.X * num18;
		float num34 = p.vector2_4.Y * num18;
		uint[] array2 = Class682.array;
		float[] array3 = array_0;
		for (int i = num7; i <= num8; i++)
		{
			float num35 = (float)i + 0.5f;
			float num36 = (num3 * (num6 - num35) - num5 * (num4 - num35)) * num12;
			float num37 = (num5 * (num2 - num35) - num * (num6 - num35)) * num12;
			float num38 = 1f - num36 - num37;
			float num39 = (float)num9 + 0.5f;
			float num40 = (float)num10 + 0.5f;
			if (!smethod_3247(num13, num36, -1E-05f, ref num39, ref num40) || !smethod_3247(num14, num37, -1E-05f, ref num39, ref num40) || !smethod_3247(num15, num38, -1E-05f, ref num39, ref num40))
			{
				continue;
			}
			int num41 = Math.Max(num9, (int)MathF.Ceiling(num39 - 0.5f));
			int num42 = Math.Min(num10, (int)MathF.Floor(num40 - 0.5f));
			if (num41 > num42)
			{
				continue;
			}
			float num43 = (float)num41 + 0.5f;
			float num44 = num13 * num43 + num36;
			float num45 = num14 * num43 + num37;
			int num46 = i * P_4;
			int num47 = num41;
			while (num47 <= num42)
			{
				float num48 = 1f - num44 - num45;
				float num49 = num44 * num16 + num45 * num17 + num48 * num18;
				int num50 = num46 + num47;
				if (!(num49 <= array3[num50]))
				{
					if (flag3)
					{
						float num51 = Math.Clamp(num44 * x2 + num45 * y2 + num48 * z2, 0f, 1f);
						num51 = num51 * num51 * (3f - 2f * num51);
						if (!(num51 < 0.004f))
						{
							uint num52 = (uint)(num51 * 256f);
							uint num53 = ((num22 & 0xFF) * num52 >> 8) | (((num22 >> 8) & 0xFF) * num52 >> 8 << 8) | (((num22 >> 16) & 0xFF) * num52 >> 8 << 16) | ((num22 >> 24) * num52 >> 8 << 24);
							array2[num50] = smethod_3249(num53, 256 - (num53 >> 24), array2[num50]);
						}
					}
					else
					{
						uint num58;
						if (array != null)
						{
							float num54 = 1f / num49;
							int num55 = Math.Clamp((int)((num44 * num29 + num45 * num31 + num48 * num33) * num54), 0, num19 - 1);
							int num56 = (Math.Clamp((int)((num44 * num30 + num45 * num32 + num48 * num34) * num54), 0, num20 - 1) * num19 + num55) * 4;
							float num57 = (flag2 ? MathF.Min(1f, num21 * (num44 * x + num45 * y + num48 * z)) : num21);
							num58 = 0xFF000000u | (uint)((float)(int)array[num56] * num57) | ((uint)((float)(int)array[num56 + 1] * num57) << 8) | ((uint)((float)(int)array[num56 + 2] * num57) << 16);
						}
						else if (flag2)
						{
							float num59 = num44 * x + num45 * y + num48 * z;
							num58 = num28 | (uint)MathF.Min(255f, num27 * num59) | ((uint)MathF.Min(255f, num26 * num59) << 8) | ((uint)MathF.Min(255f, num25 * num59) << 16);
						}
						else
						{
							num58 = num22;
						}
						if (P_7)
						{
							array2[num50] = ((!flag) ? num58 : 0u);
							array3[num50] = num49;
						}
						else
						{
							array2[num50] = smethod_3249(num58, num24, array2[num50]);
						}
					}
				}
				num47++;
				num44 += num13;
				num45 += num14;
			}
		}
	}

	private static bool smethod_3247(float P_0, float P_1, float P_2, ref float P_3, ref float P_4)
	{
		if (P_0 > 1E-12f)
		{
			P_3 = MathF.Max(P_3, (P_2 - P_1) / P_0);
		}
		else if (P_0 < -1E-12f)
		{
			P_4 = MathF.Min(P_4, (P_2 - P_1) / P_0);
		}
		else if (P_1 < P_2)
		{
			return false;
		}
		return P_3 <= P_4;
	}

	private static uint smethod_3248(float P_0, float P_1, float P_2, float P_3)
	{
		return (uint)(Math.Clamp(P_2, 0f, 1f) * 255f + 0.5f) | ((uint)(Math.Clamp(P_1, 0f, 1f) * 255f + 0.5f) << 8) | ((uint)(Math.Clamp(P_0, 0f, 1f) * 255f + 0.5f) << 16) | ((uint)(Math.Clamp(P_3, 0f, 1f) * 255f + 0.5f) << 24);
	}

	private static uint smethod_3249(uint P_0, uint P_1, uint P_2)
	{
		uint val = (P_0 & 0xFF) + ((P_2 & 0xFF) * P_1 >> 8);
		uint val2 = ((P_0 >> 8) & 0xFF) + (((P_2 >> 8) & 0xFF) * P_1 >> 8);
		uint val3 = ((P_0 >> 16) & 0xFF) + (((P_2 >> 16) & 0xFF) * P_1 >> 8);
		uint val4 = (P_0 >> 24) + ((P_2 >> 24) * P_1 >> 8);
		return Math.Min(val, 255u) | (Math.Min(val2, 255u) << 8) | (Math.Min(val3, 255u) << 16) | (Math.Min(val4, 255u) << 24);
	}
}
