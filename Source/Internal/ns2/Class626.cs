using System;
using System.Collections.Generic;
using System.Numerics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class626
{
	internal const int @int = 512;

	internal const int int_0 = 144;

	internal static readonly Class691?[] array = new Class691[2];

	internal static readonly bool[] array_0 = new bool[2];

	internal static readonly object @object = new object();

	internal static readonly Vector4 vector4 = new Vector4(0.06f, 0.06f, 0.07f, 1f);

	internal static readonly Vector4 vector4_0 = new Vector4(0.92f, 0.45f, 0.65f, 1f);

	internal const float @float = 0.05859375f;

	internal const float float_0 = 15f / 64f;

	internal const float float_1 = 0.246375f;

	internal const float float_2 = 0.36914062f;

	internal const float float_3 = 0.06929297f;

	internal const float float_4 = 1.7751406f;

	internal const float float_5 = 0.006f;

	public static Enum24 smethod_2912(Enum27 P_0)
	{
		if (P_0 == Enum27.enum27_5)
		{
			return Enum24.enum24_0;
		}
		return Enum24.enum24;
	}

	public static void smethod_2913(List<Struct316> P_0, double P_1, Enum24 P_2, float P_3, float P_4)
	{
		if (P_2 == Enum24.enum24)
		{
			return;
		}
		int count = P_0.Count;
		Vector4 vector = Class626.vector4;
		Vector4 vector2 = vector4_0;
		float num = 1.7751406f - P_3;
		Class691 @class = smethod_2914(P_2);
		float z = 0.252375f;
		Vector3 vector3 = new Vector3(-0.246375f, num + 0.06929297f, z);
		Vector3 vector3_ = new Vector3(0.246375f, num + 0.06929297f, z);
		Vector3 vector4 = new Vector3(0.246375f, num - 0.06929297f, z);
		Vector3 vector3_2 = new Vector3(-0.246375f, num - 0.06929297f, z);
		Vector3 vector3_3 = new Vector3(0f, num, 0f);
		if (@class != null)
		{
			P_0.Add(new Struct316
			{
				vector3 = vector3,
				vector3_0 = vector3_,
				vector3_1 = vector4,
				vector3_2 = vector3_3,
				bool_1 = true,
				class691 = @class,
				vector2 = new Vector2(512f, 0f),
				vector2_0 = new Vector2(0f, 0f),
				vector2_1 = new Vector2(0f, 144f)
			});
			P_0.Add(new Struct316
			{
				vector3 = vector3,
				vector3_0 = vector4,
				vector3_1 = vector3_2,
				vector3_2 = vector3_3,
				bool_1 = true,
				class691 = @class,
				vector2 = new Vector2(512f, 0f),
				vector2_0 = new Vector2(0f, 144f),
				vector2_1 = new Vector2(512f, 144f)
			});
		}
		Class591.smethod_2706(P_0, new Vector3(0f, num, 0.246375f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.246375f, 0.06929297f, 0.0053999997f, vector);
		Class591.smethod_2706(P_0, new Vector3(0f, num, -0.246375f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.246375f, 0.06929297f, 0.006f, vector);
		Class591.smethod_2706(P_0, new Vector3(0.246375f, num, 0f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.006f, 0.06929297f, 0.246375f, vector);
		Class591.smethod_2706(P_0, new Vector3(-0.246375f, num, 0f), Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, 0.006f, 0.06929297f, 0.246375f, vector);
		Vector3 vector5 = new Vector3(0.02f, num, -0.266375f);
		MathHelper.smethod_2951(P_0, vector5, new Vector3(0.032f, 0.028f, 0.022f), vector, 8, 12);
		for (int i = -1; i <= 1; i += 2)
		{
			Vector3 vector6 = vector5 + new Vector3((float)i * 0.012f, -0.008f, -0.006f);
			for (int j = 1; j <= 5; j++)
			{
				float num2 = (float)j / 5f;
				float num3 = (float)Math.Sin(P_1 * 6.0 - (double)j * 0.8 + (double)i) * 0.02f * num2;
				Vector3 vector7 = vector5 + new Vector3((float)i * (0.012f + 0.05f * num2) + num3 * 0.4f, -0.008f - 0.12f * num2, -0.012f - 0.06f * num2 + num3);
				float num4 = 0.02f * (1f - 0.3f * num2);
				Vector3 vector8 = vector7 - vector6;
				Vector3 vector9 = Vector3.Normalize(new Vector3(0f - vector8.Y, vector8.X, 0f)) * num4;
				Vector3 vector10 = Vector3.Normalize(Vector3.Cross(vector8, vector9));
				Vector4 vector11 = ((j == 5) ? vector2 : vector);
				Class591.smethod_2704(P_0, vector6 - vector9, vector6 + vector9, vector7 + vector9, vector10, vector11, true);
				Class591.smethod_2704(P_0, vector6 - vector9, vector7 + vector9, vector7 - vector9, vector10, vector11, true);
				vector6 = vector7;
			}
		}
		if (P_4 > 0.0001f && Math.Abs(P_4 - 1f) > 0.0001f)
		{
			MathHelper.smethod_2941(P_0, count, P_0.Count, Matrix4x4.CreateScale(1f / P_4));
		}
	}

	internal static Class691? smethod_2914(Enum24 P_0)
	{
		if (P_0 <= Enum24.enum24 || (int)P_0 >= array.Length)
		{
			return null;
		}
		lock (@object)
		{
			if (array_0[(int)P_0])
			{
				return array[(int)P_0];
			}
			try
			{
				array[(int)P_0] = smethod_2915();
			}
			catch (Exception)
			{
			}
			array_0[(int)P_0] = true;
			return array[(int)P_0];
		}
	}

	internal static Class691 smethod_2915()
	{
		byte[] array = new byte[294912];
		for (int i = 0; i < 144; i++)
		{
			for (int j = 0; j < 512; j++)
			{
				bool flag = i < 7 || i >= 137 || (i >= 12 && i < 15) || (i >= 129 && i < 132);
				smethod_2916(array, j, i, flag ? vector4_0 : vector4);
			}
		}
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(StringDecryptor.Decode_1001(), UriKind.Absolute);
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(bitmapImage, PixelFormats.Bgra32, null, 0.0);
		int pixelWidth = formatConvertedBitmap.PixelWidth;
		int pixelHeight = formatConvertedBitmap.PixelHeight;
		byte[] array2 = new byte[pixelWidth * pixelHeight * 4];
		formatConvertedBitmap.CopyPixels(array2, pixelWidth * 4, 0);
		for (int k = 0; k < 99; k++)
		{
			for (int l = 0; l < 99; l++)
			{
				double num = (double)pixelWidth * 0.06 + ((double)l + 0.5) / 99.0 * (double)pixelWidth * 0.88;
				double num2 = (double)pixelHeight * 0.06 + ((double)k + 0.5) / 99.0 * (double)pixelHeight * 0.88;
				int num3 = Math.Clamp((int)num, 0, pixelWidth - 1);
				int num4 = (Math.Clamp((int)num2, 0, pixelHeight - 1) * pixelWidth + num3) * 4;
				float num5 = (float)(int)array2[num4] / 255f;
				float num6 = (float)(int)array2[num4 + 1] / 255f;
				float num7 = (float)(int)array2[num4 + 2] / 255f;
				float num8 = (float)(int)array2[num4 + 3] / 255f;
				float num9 = MathF.Max(num7, MathF.Max(num6, num5));
				float num10 = MathF.Min(num7, MathF.Min(num6, num5));
				if (!(((num9 > 0.0001f) ? ((num9 - num10) / num9) : 0f) < 0.1f) || !(num9 > 0.45f))
				{
					smethod_2916(array, 206 + l, 22 + k, new Vector4(vector4.X + num7 * num8, vector4.Y + num6 * num8, vector4.Z + num5 * num8, 1f));
				}
			}
		}
		return new Class691(512, 144, array);
	}

	internal static void smethod_2916(byte[] P_0, int P_1, int P_2, Vector4 P_3)
	{
		int num = (P_2 * 512 + P_1) * 4;
		P_0[num] = (byte)(Math.Clamp(P_3.Z, 0f, 1f) * 255f);
		P_0[num + 1] = (byte)(Math.Clamp(P_3.Y, 0f, 1f) * 255f);
		P_0[num + 2] = (byte)(Math.Clamp(P_3.X, 0f, 1f) * 255f);
		P_0[num + 3] = byte.MaxValue;
	}
}
