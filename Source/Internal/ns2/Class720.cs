using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns13;
using ns3;
using ns4;

namespace ns2;

internal static class Class720
{
	internal struct Struct328 : IEquatable<Struct328>
	{
		[CompilerGenerated]
		internal float @float;

		[CompilerGenerated]
		internal bool @bool;

		[CompilerGenerated]
		internal bool bool_0;

		[CompilerGenerated]
		internal float float_0;

		[CompilerGenerated]
		internal bool bool_1;

		[CompilerGenerated]
		internal float float_1;

		[CompilerGenerated]
		internal float float_2;

		public Struct328(float P_0, bool P_1, bool P_2, float P_3, bool P_4, float P_5, float P_6)
		{
			@float = P_0;
			@bool = P_1;
			bool_0 = P_2;
			float_0 = P_3;
			bool_1 = P_4;
			float_1 = P_5;
			float_2 = P_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1881()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1882(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1883()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1884(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1885()
		{
			return bool_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1886(bool P_0)
		{
			bool_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1887()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1888(float P_0)
		{
			float_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1889()
		{
			return bool_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1890(bool P_0)
		{
			bool_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1891()
		{
			return float_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1892(float P_0)
		{
			float_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1893()
		{
			return float_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1894(float P_0)
		{
			float_2 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3718());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1895(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1895(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3719());
			P_0.Append(method_1881().ToString());
			P_0.Append(StringDecryptor.Decode_3720());
			P_0.Append(method_1883().ToString());
			P_0.Append(StringDecryptor.Decode_3721());
			P_0.Append(method_1885().ToString());
			P_0.Append(StringDecryptor.Decode_3722());
			P_0.Append(method_1887().ToString());
			P_0.Append(StringDecryptor.Decode_3723());
			P_0.Append(method_1889().ToString());
			P_0.Append(StringDecryptor.Decode_3724());
			P_0.Append(method_1891().ToString());
			P_0.Append(StringDecryptor.Decode_3725());
			P_0.Append(method_1893().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct328 P_0, Struct328 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct328 P_0, Struct328 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<float>.Default.GetHashCode(@float) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_0)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_1)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_1)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_2);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct328)
			{
				return Equals((Struct328)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct328 P_0)
		{
			if (EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool) && EqualityComparer<bool>.Default.Equals(bool_0, P_0.bool_0) && EqualityComparer<float>.Default.Equals(float_0, P_0.float_0) && EqualityComparer<bool>.Default.Equals(bool_1, P_0.bool_1) && EqualityComparer<float>.Default.Equals(float_1, P_0.float_1))
			{
				return EqualityComparer<float>.Default.Equals(float_2, P_0.float_2);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1896(out float P_0, out bool P_1, out bool P_2, out float P_3, out bool P_4, out float P_5, out float P_6)
		{
			P_0 = method_1881();
			P_1 = method_1883();
			P_2 = method_1885();
			P_3 = method_1887();
			P_4 = method_1889();
			P_5 = method_1891();
			P_6 = method_1893();
		}
	}

	internal struct Struct329
	{
		public System.Windows.Rect rect;

		public bool @bool;

		public (System.Windows.Point Start, System.Windows.Point End)[]? array;

		public System.Windows.Point[][]? array_0;

		public bool bool_0;

		public bool bool_1;

		public Color4? nullable_1;

		public Vector3[]? array_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class721
	{
		public static readonly Class721 class721 = new Class721();

		public static ThreadStart threadStart;

		internal void method_1897()
		{
			try
			{
				smethod_3495();
				if (!bool_6)
				{
					bool_7 = true;
				}
			}
			finally
			{
				Volatile.Write(ref int_10, 0);
			}
		}
	}

	public const int @int = 0;

	public const int int_0 = 1;

	public const int int_1 = 2;

	public const int int_2 = 3;

	public const int int_3 = 4;

	public const int int_4 = 5;

	public const int int_5 = 0;

	public const int int_6 = 1;

	public const int int_7 = 2;

	public const int int_8 = 3;

	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static int int_9 = 0;

	internal static bool bool_0;

	internal static bool bool_1 = true;

	internal static double @double = 0.35;

	internal static bool bool_2;

	internal static readonly List<Vector2> list_1 = new List<Vector2>(24);

	internal static double double_0 = 1.5;

	internal static bool bool_3;

	internal static bool bool_4;

	internal static bool bool_5 = true;

	internal static readonly (double X, double Y, double Z)[] array = new(double, double, double)[8];

	internal static readonly (double Vx, double Vy, double Vz)[] array_0 = new(double, double, double)[8];

	internal static readonly System.Windows.Point[] array_1 = new System.Windows.Point[8];

	internal static readonly bool[] array_2 = new bool[8];

	internal static readonly List<(System.Windows.Point Start, System.Windows.Point End)> list_1_0 = new List<(System.Windows.Point, System.Windows.Point)>(12);

	internal static volatile List<(int W, int H, byte[] Px)>? list_1_1;

	internal static volatile bool bool_6;

	internal static int int_10;

	internal static bool bool_7;

	internal static readonly List<ID2D1Bitmap> list_1_2 = new List<ID2D1Bitmap>();

	internal static ID2D1DeviceContext? iD2D1DeviceContext = null;

	internal static int int_11 = 0;

	internal static (double X, double Y, double Z)? nullable_1;

	internal static readonly (int A, int B)[] array_3 = new(int, int)[12]
	{
		(0, 1),
		(1, 2),
		(2, 3),
		(3, 0),
		(4, 5),
		(5, 6),
		(6, 7),
		(7, 4),
		(0, 4),
		(1, 5),
		(2, 6),
		(3, 7)
	};

	internal static OverlayGpu.Camera camera;

	internal static readonly OverlayGpu.Batch batch = new OverlayGpu.Batch();

	internal const float @float = 7f;

	[CompilerGenerated]
	internal static float float_0 = 1f;

	internal static readonly List<Struct329> list_1_3 = new List<Struct329>();

	internal static readonly List<Vector2[]> list_1_4 = new List<Vector2[]>(6);

	internal static SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 75, 130));

	internal static System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(byte.MaxValue, 75, 130);

	[SpecialName]
	internal static bool smethod_3464()
	{
		int num = int_9;
		if (num >= 3)
		{
			return num <= 5;
		}
		return false;
	}

	[SpecialName]
	internal static bool smethod_3465()
	{
		if (@bool && bool_5)
		{
			return !smethod_3464();
		}
		return false;
	}

	[SpecialName]
	public static nint smethod_3466()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	public static bool smethod_3467()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3468()
	{
		return bool_1;
	}

	[SpecialName]
	public static void smethod_3469(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	public static bool smethod_3470()
	{
		return bool_5;
	}

	[SpecialName]
	public static void smethod_3471(bool P_0)
	{
		bool_5 = P_0;
	}

	[SpecialName]
	internal static Struct328 smethod_3472()
	{
		return new Struct328((float)Math.Max(1.0, double_0), bool_1, bool_0, (float)Math.Clamp(@double, 0.0, 1.0), bool_2, smethod_3480(), smethod_3478());
	}

	[SpecialName]
	internal static bool smethod_3473()
	{
		if (bool_3)
		{
			return bool_6;
		}
		return false;
	}

	internal static ID2D1Bitmap? smethod_3474(DirectRenderContext P_0)
	{
		if (!smethod_3473())
		{
			return null;
		}
		smethod_3502(P_0.DeviceContext);
		if (list_1_2.Count <= 0)
		{
			return null;
		}
		return list_1_2[int_11 / 5 % list_1_2.Count];
	}

	[SpecialName]
	public static bool smethod_3475()
	{
		return bool_4;
	}

	[SpecialName]
	public static void smethod_3476(bool P_0)
	{
		bool_4 = P_0;
	}

	internal static void smethod_3477()
	{
		if (bool_6 || bool_7 || Interlocked.Exchange(ref int_10, 1) == 1)
		{
			return;
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				smethod_3495();
				if (!bool_6)
				{
					bool_7 = true;
				}
			}
			finally
			{
				Volatile.Write(ref int_10, 0);
			}
		});
		thread.IsBackground = true;
		thread.Name = StringDecryptor.Decode_1875();
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
	}

	[SpecialName]
	[CompilerGenerated]
	internal static float smethod_3478()
	{
		return float_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3479(float P_0)
	{
		float_0 = P_0;
	}

	[SpecialName]
	internal static float smethod_3480()
	{
		return 7f * smethod_3478();
	}

	public static bool smethod_3481(bool P_0)
	{
		if (P_0)
		{
			if (!@bool)
			{
				smethod_3484();
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1289(), true);
		}
		else
		{
			if (@bool)
			{
				smethod_3485();
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1289(), false);
		}
		Class572.smethod_2626(P_0 && smethod_3464() && bool_5);
		return true;
	}

	public static bool smethod_3482(bool P_0, int P_1, bool P_2, bool P_3, double P_4, double P_5, bool P_6 = true, bool P_7 = false)
	{
		int_9 = ((P_1 >= 0 && P_1 <= 5) ? P_1 : 0);
		bool_2 = P_2;
		bool_0 = P_3;
		@double = P_4;
		double_0 = P_5;
		bool_3 = int_9 == 2;
		bool_1 = P_6;
		bool_4 = P_7;
		return smethod_3481(P_0);
	}

	public static void smethod_3483()
	{
	}

	public static void smethod_3484()
	{
		if (!@bool)
		{
			@bool = true;
			ThreadWorker.sproperty_11.method_2219();
			HashHelper.smethod_2389(StringDecryptor.Decode_1289(), true);
		}
	}

	public static void smethod_3485()
	{
		@bool = false;
		nullable_1 = null;
		smethod_3494();
		HashHelper.smethod_2389(StringDecryptor.Decode_1289(), false);
	}

	public static void smethod_3486()
	{
		HashHelper.smethod_2391();
	}

	public static void smethod_3487()
	{
	}

	public static System.Windows.Media.Color smethod_3488()
	{
		return Class259.smethod_1407(Class722.smethod_3504().property_321);
	}

	internal static SolidColorBrush smethod_3489()
	{
		System.Windows.Media.Color color = smethod_3488();
		if (Class720.solidColorBrush.Color == color)
		{
			return Class720.solidColorBrush;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		if (solidColorBrush.CanFreeze)
		{
			solidColorBrush.Freeze();
		}
		Class720.solidColorBrush = solidColorBrush;
		Class720.color = color;
		return Class720.solidColorBrush;
	}

	internal static void smethod_3490()
	{
		if (!@bool)
		{
			return;
		}
		if (bool_3)
		{
			smethod_3477();
			int_11++;
		}
		if (ThreadWorker.sproperty_11.method_2210() || !bool_5 || smethod_3464())
		{
			smethod_3494();
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			smethod_3494();
			return;
		}
		List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4).Entities;
		if (item == null || item.Count == 0)
		{
			smethod_3494();
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (@struct.HasValue)
		{
			Struct214 valueOrDefault = @struct.GetValueOrDefault();
			double num = tuple.Value.Item1;
			double num2 = tuple.Value.Item2;
			double num3 = tuple.Value.Item3;
			(double, double, double)? tuple2 = nullable_1;
			if (tuple2.HasValue)
			{
				(double, double, double) valueOrDefault2 = tuple2.GetValueOrDefault();
				double num4 = num - valueOrDefault2.Item1;
				double num5 = num2 - valueOrDefault2.Item2;
				double num6 = num3 - valueOrDefault2.Item3;
				if (num4 * num4 + num5 * num5 + num6 * num6 > 10000.0)
				{
					ClientCore.smethod_835();
				}
			}
			nullable_1 = (num, num2, num3);
			double num7 = 1.62;
			double num8 = valueOrDefault.@double;
			double num9 = valueOrDefault.double_0;
			double double_ = valueOrDefault.double_1;
			float num10 = valueOrDefault.@float;
			float num11 = valueOrDefault.float_0;
			double double_2 = valueOrDefault.double_2;
			double double_3 = valueOrDefault.double_3;
			double double_4 = valueOrDefault.double_4;
			double double_5 = valueOrDefault.double_5;
			double double_6 = valueOrDefault.double_6;
			double double_7 = valueOrDefault.double_7;
			bool flag = int_9 == 1 && (!bool_3 || !bool_6) && OverlayGpu.Available;
			lock (list_1_3)
			{
				list_1_3.Clear();
				if (flag)
				{
					camera = valueOrDefault.method_1382();
				}
				foreach (var item5 in item)
				{
					Vector3 vector = ClientCore.smethod_208(item5.Item4, item5.Item1, item5.Item2, item5.Item3);
					double num12 = item5.Item1 + vector.X;
					double num13 = item5.Item2 + vector.Y;
					double num14 = item5.Item3 + vector.Z;
					double num15 = num13 - num7;
					Struct329 item2 = new Struct329
					{
						nullable_1 = (Class786.smethod_3730(item5.Item4) ?? Class742.smethod_3566(item5.Item4, item5.Item5) ?? Class513.smethod_2325(item5.Item4))
					};
					double num16 = num12 - 0.35;
					double num17 = num12 + 0.35;
					double num18 = num15;
					double num19 = num15 + 1.8;
					double num20 = num14 - 0.35;
					double num21 = num14 + 0.35;
					Class720.array[0] = (X: num16, Y: num18, Z: num20);
					Class720.array[1] = (X: num17, Y: num18, Z: num20);
					Class720.array[2] = (X: num17, Y: num18, Z: num21);
					Class720.array[3] = (X: num16, Y: num18, Z: num21);
					Class720.array[4] = (X: num16, Y: num19, Z: num20);
					Class720.array[5] = (X: num17, Y: num19, Z: num20);
					Class720.array[6] = (X: num17, Y: num19, Z: num21);
					Class720.array[7] = (X: num16, Y: num19, Z: num21);
					int num22 = 0;
					for (int i = 0; i < 8; i++)
					{
						(double X, double Y, double Z) tuple3 = Class720.array[i];
						double num23 = tuple3.X - num8;
						double num24 = tuple3.Y - num9;
						double num25 = tuple3.Z - double_;
						var (num26, num27, num28) = Class940.smethod_4492(num23, num24, num25, num10, num11);
						array_0[i] = (Vx: num26, Vy: num27, Vz: num28);
						if (num28 >= 0.05)
						{
							double num29 = 1.0 / num28;
							double x = double_6 - num26 * num29 * double_5;
							double y = double_7 - num27 * num29 * double_4;
							array_1[i] = new System.Windows.Point(x, y);
							num22++;
						}
					}
					if (flag)
					{
						if (num22 != 0)
						{
							Vector3[] array = new Vector3[8];
							for (int j = 0; j < 8; j++)
							{
								array[j] = new Vector3((float)((((j & 1) != 0) ? num17 : num16) - num8), (float)((((j & 2) != 0) ? num19 : num18) - num9), (float)((((j & 4) != 0) ? num21 : num20) - double_));
							}
							list_1_3.Add(new Struct329
							{
								bool_1 = true,
								@bool = true,
								array_1 = array,
								nullable_1 = item2.nullable_1
							});
						}
						continue;
					}
					list_1_0.Clear();
					double num30 = 1000000000.0;
					double num31 = 1000000000.0;
					double num32 = -1000000000.0;
					double num33 = -1000000000.0;
					(int, int)[] array2 = array_3;
					for (int k = 0; k < array2.Length; k++)
					{
						(int, int) tuple5 = array2[k];
						if (Class530.smethod_2374(array_0[tuple5.Item1], array_0[tuple5.Item2], double_6, double_7, double_5, double_4, double_2, double_3, out var item3, out var item4))
						{
							list_1_0.Add((item3, item4));
							num30 = Math.Min(num30, Math.Min(item3.X, item4.X));
							num32 = Math.Max(num32, Math.Max(item3.X, item4.X));
							num31 = Math.Min(num31, Math.Min(item3.Y, item4.Y));
							num33 = Math.Max(num33, Math.Max(item3.Y, item4.Y));
						}
					}
					if (list_1_0.Count > 0)
					{
						item2.bool_1 = true;
						if (bool_3 && bool_6)
						{
							double val = num32 - num30;
							double val2 = num33 - num31;
							item2.rect = new System.Windows.Rect(num30, num31, Math.Max(10.0, val), Math.Max(10.0, val2));
							item2.bool_0 = true;
						}
						else if (int_9 == 1)
						{
							item2.@bool = true;
							item2.array = list_1_0.ToArray();
							if (num22 == 8 && bool_0)
							{
								item2.array_0 = new System.Windows.Point[6][]
								{
									new System.Windows.Point[4]
									{
										array_1[0],
										array_1[1],
										array_1[2],
										array_1[3]
									},
									new System.Windows.Point[4]
									{
										array_1[4],
										array_1[5],
										array_1[6],
										array_1[7]
									},
									new System.Windows.Point[4]
									{
										array_1[0],
										array_1[1],
										array_1[5],
										array_1[4]
									},
									new System.Windows.Point[4]
									{
										array_1[1],
										array_1[2],
										array_1[6],
										array_1[5]
									},
									new System.Windows.Point[4]
									{
										array_1[2],
										array_1[3],
										array_1[7],
										array_1[6]
									},
									new System.Windows.Point[4]
									{
										array_1[3],
										array_1[0],
										array_1[4],
										array_1[7]
									}
								};
							}
						}
						else
						{
							double val3 = num32 - num30;
							double val4 = num33 - num31;
							item2.rect = new System.Windows.Rect(num30, num31, Math.Max(4.0, val3), Math.Max(4.0, val4));
						}
					}
					if (item2.bool_1)
					{
						list_1_3.Add(item2);
					}
				}
				return;
			}
		}
		smethod_3494();
	}

	public static void smethod_3491(DirectRenderContext P_0)
	{
		if (!@bool || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		System.Windows.Media.Color color = smethod_3488();
		if (bool_4)
		{
			color = Class914.smethod_4221(0.0, 0.6);
		}
		Color4 color2 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f);
		float num = (float)Math.Max(1.0, double_0);
		Color4? color3 = null;
		if (bool_0)
		{
			float alpha = (float)Math.Clamp(@double, 0.0, 1.0);
			color3 = new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, alpha);
		}
		lock (list_1_3)
		{
			ID2D1Bitmap iD2D1Bitmap = null;
			if (bool_3 && bool_6)
			{
				smethod_3502(P_0.DeviceContext);
				if (list_1_2.Count > 0)
				{
					int index = int_11 / 5 % list_1_2.Count;
					iD2D1Bitmap = list_1_2[index];
				}
			}
			smethod_3492(P_0, color2, color3, num);
			if (bool_2 && bool_1 && P_0.BeginGlow())
			{
				foreach (Struct329 item2 in list_1_3)
				{
					if (!item2.bool_1 || (item2.bool_0 && iD2D1Bitmap != null))
					{
						continue;
					}
					if (item2.@bool && item2.array != null)
					{
						list_1.Clear();
						(System.Windows.Point, System.Windows.Point)[] array = item2.array;
						for (int i = 0; i < array.Length; i++)
						{
							(System.Windows.Point, System.Windows.Point) tuple = array[i];
							List<Vector2> list = list_1;
							System.Windows.Point item = tuple.Item1;
							float x = (float)item.X;
							(item, _) = tuple;
							list.Add(new Vector2(x, (float)item.Y));
							List<Vector2> list2 = list_1;
							item = tuple.Item2;
							float x2 = (float)item.X;
							item = tuple.Item2;
							list2.Add(new Vector2(x2, (float)item.Y));
						}
						P_0.DrawSegments(list_1, item2.nullable_1 ?? color2, num + 2f);
					}
					else if (!item2.@bool)
					{
						System.Windows.Rect rect = item2.rect;
						float x3 = (float)rect.X;
						rect = item2.rect;
						float y = (float)rect.Y;
						rect = item2.rect;
						float width = (float)rect.Width;
						rect = item2.rect;
						P_0.DrawRectangle(new RectangleF(x3, y, width, (float)rect.Height), item2.nullable_1 ?? color2, num + 2f);
					}
				}
				P_0.EndGlowScaled(smethod_3478());
			}
			foreach (Struct329 item3 in list_1_3)
			{
				if (!item3.bool_1 || item3.array_1 != null)
				{
					continue;
				}
				if (item3.bool_0 && iD2D1Bitmap != null)
				{
					System.Windows.Rect rect = item3.rect;
					float x4 = (float)rect.X;
					rect = item3.rect;
					float y2 = (float)rect.Y;
					rect = item3.rect;
					float width2 = (float)rect.Width;
					rect = item3.rect;
					RectangleF destinationRectangle = new RectangleF(x4, y2, width2, (float)rect.Height);
					P_0.DrawBitmap(iD2D1Bitmap, destinationRectangle);
				}
				else if (item3.@bool && item3.array != null)
				{
					if (color3.HasValue && item3.array_0 != null)
					{
						list_1_4.Clear();
						System.Windows.Point[][] array2 = item3.array_0;
						foreach (System.Windows.Point[] array3 in array2)
						{
							if (array3.Length >= 3)
							{
								Vector2[] array4 = new Vector2[array3.Length];
								for (int j = 0; j < array3.Length; j++)
								{
									array4[j] = new Vector2((float)array3[j].X, (float)array3[j].Y);
								}
								list_1_4.Add(array4);
							}
						}
						P_0.FillPolygons(list_1_4, smethod_3493(color3.Value, item3.nullable_1));
					}
					if (bool_1)
					{
						(System.Windows.Point, System.Windows.Point)[] array = item3.array;
						for (int i = 0; i < array.Length; i++)
						{
							(System.Windows.Point, System.Windows.Point) tuple3 = array[i];
							System.Windows.Point item = tuple3.Item1;
							float x5 = (float)item.X;
							item = tuple3.Item1;
							float y3 = (float)item.Y;
							item = tuple3.Item2;
							float x6 = (float)item.X;
							item = tuple3.Item2;
							P_0.DrawLine(x5, y3, x6, (float)item.Y, item3.nullable_1 ?? color2, num);
						}
					}
				}
				else
				{
					System.Windows.Rect rect = item3.rect;
					float x7 = (float)rect.X;
					rect = item3.rect;
					float y4 = (float)rect.Y;
					rect = item3.rect;
					float width3 = (float)rect.Width;
					rect = item3.rect;
					RectangleF rect2 = new RectangleF(x7, y4, width3, (float)rect.Height);
					if (color3.HasValue)
					{
						P_0.FillRectangle(rect2, smethod_3493(color3.Value, item3.nullable_1));
					}
					if (bool_1)
					{
						P_0.DrawRectangle(rect2, item3.nullable_1 ?? color2, num);
					}
				}
			}
		}
	}

	internal static void smethod_3492(DirectRenderContext P_0, Color4 P_1, Color4? P_2, float P_3)
	{
		batch.Clear();
		batch.Cam = camera;
		batch.GlowGain = smethod_3478();
		foreach (Struct329 item in list_1_3)
		{
			Vector3[] array = item.array_1;
			if (array == null)
			{
				continue;
			}
			Color4 color = item.nullable_1 ?? P_1;
			Vector4 vector = new Vector4(color.R, color.G, color.B, 1f);
			if (P_2.HasValue)
			{
				Color4 valueOrDefault = P_2.GetValueOrDefault();
				Color4 color2 = smethod_3493(valueOrDefault, item.nullable_1);
				Vector4 vector2 = new Vector4(color2.R, color2.G, color2.B, color2.A);
				(int, int, int, int)[] boxFaces = OverlayGpu.BoxFaces;
				for (int i = 0; i < boxFaces.Length; i++)
				{
					var (num, num2, num3, num4) = boxFaces[i];
					batch.AddQuad(array[num], array[num2], array[num3], array[num4], vector2);
				}
			}
			if (bool_1)
			{
				(int, int, int, int)[] boxEdges = OverlayGpu.BoxEdges;
				for (int i = 0; i < boxEdges.Length; i++)
				{
					var (num5, num6, _, _) = boxEdges[i];
					batch.Lines.Add(new OverlayGpu.Line(array[num5], array[num6], vector, P_3, bool_2 ? smethod_3480() : 0f));
				}
			}
		}
		if (!batch.IsEmpty)
		{
			OverlayGpu.TryDraw(P_0, batch);
		}
	}

	internal static Color4 smethod_3493(Color4 P_0, Color4? P_1)
	{
		if (P_1.HasValue)
		{
			Color4 valueOrDefault = P_1.GetValueOrDefault();
			return new Color4(valueOrDefault.R, valueOrDefault.G, valueOrDefault.B, P_0.A);
		}
		return P_0;
	}

	internal static void smethod_3494()
	{
		lock (list_1_3)
		{
			list_1_3.Clear();
		}
	}

	internal static void smethod_3495()
	{
		if (bool_6)
		{
			return;
		}
		List<(int, int, byte[])> list = new List<(int, int, byte[])>();
		try
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(StringDecryptor.Decode_1705(), UriKind.Absolute));
			if (resourceStream?.Stream == null)
			{
				return;
			}
			using Stream bitmapStream = resourceStream.Stream;
			GifBitmapDecoder gifBitmapDecoder = new GifBitmapDecoder(bitmapStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
			if (gifBitmapDecoder.Frames.Count == 0)
			{
				return;
			}
			int num = Math.Max(1, smethod_3496(gifBitmapDecoder.Frames[0], StringDecryptor.Decode_1477(), gifBitmapDecoder.Frames[0].PixelWidth));
			int num2 = Math.Max(1, smethod_3496(gifBitmapDecoder.Frames[0], StringDecryptor.Decode_1478(), gifBitmapDecoder.Frames[0].PixelHeight));
			BitmapSource bitmapSource = smethod_3497(num, num2);
			foreach (BitmapFrame frame in gifBitmapDecoder.Frames)
			{
				int num3 = smethod_3496(frame, StringDecryptor.Decode_1481(), 0);
				int num4 = smethod_3496(frame, StringDecryptor.Decode_1482(), 0);
				int num5 = smethod_3496(frame, StringDecryptor.Decode_1483(), 0);
				BitmapSource bitmapSource2 = bitmapSource;
				BitmapSource bitmapSource3 = smethod_3498(bitmapSource2, frame, num3, num4, num, num2);
				BitmapSource bitmapSource4 = smethod_3501(bitmapSource3);
				byte[] array = new byte[bitmapSource4.PixelWidth * 4 * bitmapSource4.PixelHeight];
				bitmapSource4.CopyPixels(array, bitmapSource4.PixelWidth * 4, 0);
				list.Add((bitmapSource4.PixelWidth, bitmapSource4.PixelHeight, array));
				bitmapSource = num5 switch
				{
					2 => smethod_3499(bitmapSource3, smethod_3500(frame, num3, num4, num, num2)), 
					3 => bitmapSource2, 
					_ => bitmapSource3, 
				};
			}
			if (list.Count > 0)
			{
				list_1_1 = list;
				bool_6 = true;
				Class955.smethod_4555();
			}
		}
		catch (Exception)
		{
		}
	}

	internal static int smethod_3496(BitmapFrame P_0, string P_1, int P_2)
	{
		try
		{
			if (!(P_0.Metadata is BitmapMetadata bitmapMetadata))
			{
				return P_2;
			}
			object query = bitmapMetadata.GetQuery(P_1);
			return (query == null) ? P_2 : Convert.ToInt32(query);
		}
		catch
		{
			return P_2;
		}
	}

	internal static BitmapSource smethod_3497(int P_0, int P_1)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (drawingVisual.RenderOpen())
		{
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_0, P_1, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	internal static BitmapSource smethod_3498(BitmapSource P_0, BitmapSource P_1, int P_2, int P_3, int P_4, int P_5)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawImage(P_0, new System.Windows.Rect(0.0, 0.0, P_4, P_5));
			drawingContext.DrawImage(smethod_3501(P_1), new System.Windows.Rect(P_2, P_3, P_1.PixelWidth, P_1.PixelHeight));
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_4, P_5, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	internal static BitmapSource smethod_3499(BitmapSource P_0, Int32Rect P_1)
	{
		if (P_1.Width <= 0 || P_1.Height <= 0)
		{
			return P_0;
		}
		System.Windows.Rect rect = new System.Windows.Rect(0.0, 0.0, P_0.PixelWidth, P_0.PixelHeight);
		System.Windows.Rect rect2 = new System.Windows.Rect(P_1.X, P_1.Y, P_1.Width, P_1.Height);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			CombinedGeometry clipGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(rect), new RectangleGeometry(rect2));
			drawingContext.PushClip(clipGeometry);
			drawingContext.DrawImage(P_0, rect);
			drawingContext.Pop();
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(P_0.PixelWidth, P_0.PixelHeight, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Freeze();
		return renderTargetBitmap;
	}

	internal static Int32Rect smethod_3500(BitmapFrame P_0, int P_1, int P_2, int P_3, int P_4)
	{
		int num = Math.Max(0, Math.Min(P_3, P_1));
		int num2 = Math.Max(0, Math.Min(P_4, P_2));
		int num3 = Math.Max(num, Math.Min(P_3, P_1 + P_0.PixelWidth));
		int num4 = Math.Max(num2, Math.Min(P_4, P_2 + P_0.PixelHeight));
		return new Int32Rect(num, num2, num3 - num, num4 - num2);
	}

	internal static BitmapSource smethod_3501(BitmapSource P_0)
	{
		if (P_0.Format == PixelFormats.Pbgra32)
		{
			return P_0;
		}
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap();
		formatConvertedBitmap.BeginInit();
		formatConvertedBitmap.Source = P_0;
		formatConvertedBitmap.DestinationFormat = PixelFormats.Pbgra32;
		formatConvertedBitmap.EndInit();
		formatConvertedBitmap.Freeze();
		return formatConvertedBitmap;
	}

	internal unsafe static void smethod_3502(ID2D1DeviceContext P_0)
	{
		if (iD2D1DeviceContext != P_0)
		{
			foreach (ID2D1Bitmap item5 in list_1_2)
			{
				item5.Dispose();
			}
			list_1_2.Clear();
			iD2D1DeviceContext = P_0;
		}
		if (list_1_2.Count > 0)
		{
			return;
		}
		List<(int, int, byte[])> list = list_1_1;
		if (list == null)
		{
			bool_6 = false;
			return;
		}
		try
		{
			BitmapProperties bitmapProperties = new BitmapProperties(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f);
			foreach (var item6 in list)
			{
				int item = item6.Item1;
				int item2 = item6.Item2;
				byte[] item3 = item6.Item3;
				int pitch = item * 4;
				fixed (byte* srcData = item3)
				{
					ID2D1Bitmap item4 = P_0.CreateBitmap(new SizeI(item, item2), (nint)srcData, (uint)pitch, bitmapProperties);
					list_1_2.Add(item4);
				}
			}
			list_1_1 = null;
		}
		catch (Exception)
		{
		}
	}

	internal static void smethod_3503()
	{
		Class722 @class = Class722.smethod_3504();
		bool flag = NotificationState.smethod_4609(StringDecryptor.Decode_145());
		smethod_3476(@class.property_320);
		smethod_3479((float)@class.property_322);
		HashSet<string> hashSet = Class79.smethod_64(@class.property_327);
		smethod_3471(hashSet.Contains(StringDecryptor.Decode_237()));
		Class572.smethod_2625(@class.property_318 switch
		{
			4 => 1, 
			5 => @class.property_323 switch
			{
				1 => 3, 
				2 => 4, 
				3 => 5, 
				_ => 2, 
			}, 
			_ => 0, 
		}, @class.property_324, @class.property_319, @class.property_325, @class.property_320, @class.property_326, @class.method_1898());
		smethod_3482(flag, @class.property_318, @class.method_1898(), @class.method_1899(), @class.property_324, @class.property_325, @class.property_319, @class.property_320);
		bool[] array = Class718.smethod_3458(hashSet);
		Class718.smethod_3453(flag && Array.IndexOf(array, value: true) >= 0, array, (@class.property_318 != 0) ? 1 : 0);
	}
}
