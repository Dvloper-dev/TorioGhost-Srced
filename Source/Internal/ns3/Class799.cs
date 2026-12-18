using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns2;
using ns20;
using ns4;

namespace ns3;

internal static class Class799
{
	internal struct Struct346
	{
		public Matrix3x2 matrix3x2;

		public string @string;

		public bool @bool;

		public Color4? nullable_1;

		public Color4? nullable_1_0;

		public double @double;

		public Int32Rect?[]? array;

		public bool[]? array_0;

		public ClientCore.Class107?[]? array_1;
	}

	internal static bool @bool;

	internal static bool bool_0 = true;

	internal static bool bool_1 = true;

	internal static double @double = 12.0;

	internal static double double_0 = 100.0;

	internal static bool bool_2 = true;

	internal static bool bool_3;

	internal static bool bool_4 = true;

	internal static bool bool_5 = true;

	internal static bool[] array = new bool[Enum.GetValues<Class718.Enum33>().Length];

	internal static bool bool_6;

	internal static readonly List<(float X, float Y, string Name, double Dist)> list_1 = new List<(float, float, string, double)>();

	internal static readonly Color4 color4 = new Color4(0f, 0f, 0f, 0.85f);

	internal static readonly SolidColorBrush solidColorBrush = (SolidColorBrush)new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 20, 20, 25)).GetAsFrozen();

	internal static readonly SolidColorBrush solidColorBrush_0 = (SolidColorBrush)new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 16, 28, 18)).GetAsFrozen();

	internal static readonly SolidColorBrush solidColorBrush_1 = (SolidColorBrush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(85, byte.MaxValue, 85)).GetAsFrozen();

	internal static Typeface typeface = new Typeface(new System.Windows.Media.FontFamily(StringDecryptor.Decode_1369()), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

	internal static string @string = StringDecryptor.Decode_1369();

	internal const int @int = 5;

	internal const int int_0 = 4;

	internal const double double_1 = 0.35;

	internal const double double_2 = 0.45;

	internal const double double_3 = 1.8;

	internal const double double_4 = 2.0;

	internal const double double_5 = 8.0;

	internal const double double_6 = 2.0;

	internal const double double_7 = 0.4;

	internal const double double_8 = 8.0;

	internal const double double_9 = 0.5;

	internal static readonly Dictionary<Int32Rect, ImageSource> dictionary_2 = new Dictionary<Int32Rect, ImageSource>();

	internal static readonly List<Struct346> list_1_0 = new List<Struct346>();

	internal const long @long = 500L;

	internal static readonly Dictionary<nint, long> dictionary_2_0 = new Dictionary<nint, long>();

	internal static readonly HashSet<nint> hashSet_1 = new HashSet<nint>();

	internal static readonly HashSet<nint> hashSet_1_0 = new HashSet<nint>();

	internal static readonly HashSet<string> hashSet_1_1 = new HashSet<string>();

	internal static (double X, double Y, double Z)? nullable_1;

	internal const double double_10 = 6.0;

	internal static readonly HashSet<string> hashSet_1_2 = new HashSet<string>();

	internal static readonly Regex regex = new Regex(StringDecryptor.Decode_2005(), RegexOptions.Compiled);

	internal static readonly Dictionary<string, string> dictionary_2_1 = new Dictionary<string, string>();

	[SpecialName]
	public static nint smethod_3769()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	public static bool smethod_3770()
	{
		return @bool;
	}

	[SpecialName]
	internal static bool smethod_3771()
	{
		if (@bool && bool_5)
		{
			if (!bool_0 && !bool_1)
			{
				return bool_3;
			}
			return true;
		}
		return false;
	}

	internal static void smethod_3772(List<(float X, float Y, float Z, nint Ptr, string Name)>? players, double P_1, double P_2, double P_3)
	{
		lock (dictionary_2_0)
		{
			long tickCount = Environment.TickCount64;
			if (!@bool || !bool_5 || !bool_0)
			{
				dictionary_2_0.Clear();
			}
			else if (players != null)
			{
				foreach (var player in players)
				{
					double num = (double)player.X - P_1;
					double num2 = (double)player.Y - P_2;
					double num3 = (double)player.Z - P_3;
					if (num * num + num2 * num2 + num3 * num3 <= double_0 * double_0)
					{
						dictionary_2_0[player.Ptr] = tickCount;
					}
				}
			}
			hashSet_1.Clear();
			foreach (var (num6, num7) in dictionary_2_0)
			{
				if (tickCount - num7 < 500)
				{
					hashSet_1.Add(num6);
				}
				else
				{
					dictionary_2_0.Remove(num6);
				}
			}
			ClientCore.smethod_781(hashSet_1);
		}
	}

	public static bool smethod_3773(bool P_0)
	{
		if (P_0)
		{
			if (!@bool)
			{
				smethod_3775();
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1290(), true);
		}
		else
		{
			if (@bool)
			{
				smethod_3776();
			}
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1290(), false);
		}
		return true;
	}

	public static bool smethod_3774(bool P_0, bool P_1, bool P_2, double P_3, double P_4, bool P_5, bool P_6 = false, string? P_7 = null, bool P_8 = true, string? P_9 = null)
	{
		bool_4 = P_8;
		HashSet<string> hashSet = Class79.smethod_64(P_9 ?? StringDecryptor.Decode_237());
		bool_5 = hashSet.Contains(StringDecryptor.Decode_237());
		array = Class718.smethod_3458(hashSet);
		bool_6 = Array.IndexOf(array, value: true) >= 0;
		bool_0 = P_1;
		bool_1 = P_2;
		@double = Math.Clamp(P_3, 8.0, 36.0);
		double_0 = P_4;
		bool_2 = P_5;
		bool_3 = P_6;
		if (P_7 != null && P_7 != @string)
		{
			@string = P_7;
			typeface = new Typeface(BundledFonts.Wpf(P_7), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
		}
		return smethod_3773(P_0);
	}

	internal static void smethod_3775()
	{
		@bool = true;
		HashHelper.smethod_2389(StringDecryptor.Decode_1290(), true);
		HashHelper.smethod_2391();
	}

	internal static void smethod_3776()
	{
		@bool = false;
		smethod_3772(null, 0.0, 0.0, 0.0);
		lock (list_1_0)
		{
			list_1_0.Clear();
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1290(), false);
		HashHelper.smethod_2391();
	}

	internal static void smethod_3777()
	{
		if (!@bool)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			smethod_3772(null, 0.0, 0.0, 0.0);
			smethod_3785();
			return;
		}
		(int, List<(float, float, float, nint, string)>) tuple2 = ClientCore.smethod_838(tuple.Value.Item4);
		List<(float, float, float, nint, string)> list = (bool_5 ? (tuple2.Item2 ?? new List<(float, float, float, nint, string)>()) : new List<(float, float, float, nint, string)>());
		List<(float, float, float, nint, string)> list2 = list;
		if (bool_5 && !Class966.smethod_4593())
		{
			hashSet_1_0.Clear();
			hashSet_1_1.Clear();
			foreach (var item5 in list)
			{
				hashSet_1_0.Add(item5.Item4);
				hashSet_1_1.Add(item5.Item5);
			}
			list2 = new List<(float, float, float, nint, string)>(list);
			foreach (var item6 in ClientCore.smethod_197())
			{
				if (hashSet_1_0.Add(item6.Ptr))
				{
					list2.Add(item6);
					if (hashSet_1_1.Add(item6.Name))
					{
						list.Add(item6);
					}
				}
			}
		}
		smethod_3772(list2, tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3);
		if (list.Count == 0 && !bool_6)
		{
			smethod_3785();
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (@struct.HasValue)
		{
			Struct214 proj = @struct.GetValueOrDefault();
			double num = tuple.Value.Item1;
			double num2 = tuple.Value.Item2;
			double num3 = tuple.Value.Item3;
			(double, double, double)? tuple3 = nullable_1;
			if (tuple3.HasValue)
			{
				(double, double, double) valueOrDefault = tuple3.GetValueOrDefault();
				double num4 = num - valueOrDefault.Item1;
				double num5 = num2 - valueOrDefault.Item2;
				double num6 = num3 - valueOrDefault.Item3;
				if (num4 * num4 + num5 * num5 + num6 * num6 > 10000.0)
				{
					ClientCore.smethod_835();
				}
			}
			nullable_1 = (num, num2, num3);
			double num7 = 1.62;
			double num8 = proj.@double;
			double num9 = proj.double_0;
			double num10 = proj.double_1;
			float num11 = proj.@float;
			float float_ = proj.float_0;
			double num12 = proj.double_4;
			double num13 = proj.double_5;
			double num14 = proj.double_6;
			double num15 = proj.double_7;
			Vector3 vector = Class801.smethod_3788(in proj);
			lock (list_1_0)
			{
				list_1_0.Clear();
				if (!bool_0 && !bool_1 && !bool_3)
				{
					return;
				}
				bool flag = !bool_0 && ThirdPersonNametag.smethod_3867();
				foreach (var item7 in list)
				{
					Vector3 vector2 = ClientCore.smethod_208(item7.Item4, item7.Item1, item7.Item2, item7.Item3);
					double num16 = item7.Item1 + vector2.X;
					double num17 = item7.Item2 + vector2.Y;
					double num18 = item7.Item3 + vector2.Z;
					double num19 = num17 - num7;
					double num20 = num19 + 0.9;
					double num21 = num16 - num8;
					double num22 = num20 - num9;
					double num23 = num18 - num10;
					double num24 = Math.Sqrt(num21 * num21 + num22 * num22 + num23 * num23);
					if (num24 > double_0)
					{
						continue;
					}
					double num25 = num19 + 1.8;
					double num26 = num16 - num8;
					double num27 = num25 + 0.35 - num9;
					double num28 = num18 - num10;
					var (num29, num30, num31) = Class940.smethod_4492(num26, num27, num28, num11, float_);
					if (!(num31 >= 0.05))
					{
						continue;
					}
					double num32 = 1.0 / num31;
					double num33 = num14 - num29 * num32 * num13;
					double num34 = num15 - num30 * num32 * num12;
					double num35 = ((!flag) ? 0.0 : Math.Max(0.45 * num12 / Math.Sqrt(num29 * num29 + num30 * num30 + num31 * num31), 1.8 * @double * Math.Max(1.0, smethod_3778(num24))));
					if (!double.IsFinite(num33) || !double.IsFinite(num34))
					{
						continue;
					}
					bool flag2 = Class841.smethod_3928().method_2069(item7.Item5);
					string text = StringDecryptor.Decode_0();
					if (bool_0 && !string.IsNullOrWhiteSpace(item7.Item5))
					{
						text = Class793.smethod_3748(smethod_3784(item7.Item5));
					}
					if (bool_1)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_363());
						defaultInterpolatedStringHandler.AppendFormatted(num24, StringDecryptor.Decode_1048());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1389());
						string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
						text = (string.IsNullOrEmpty(text) ? text2 : (text + StringDecryptor.Decode_73() + text2));
					}
					Class786.Enum37 @enum = Class786.smethod_3729(item7.Item4);
					if (@enum != Class786.Enum37.enum37)
					{
						text = (string.IsNullOrEmpty(text) ? Class786.smethod_3731(@enum) : (Class786.smethod_3731(@enum) + StringDecryptor.Decode_73() + text));
					}
					else if (Class742.smethod_3565(item7.Item4, item7.Item5))
					{
						text = (string.IsNullOrEmpty(text) ? StringDecryptor.Decode_2003() : (StringDecryptor.Decode_2002() + text));
					}
					Int32Rect?[] array = null;
					bool[] array2 = null;
					ClientCore.Class107[] array3 = null;
					if (bool_3 && ClientCore.smethod_248())
					{
						Class83.Class84 @class = Class83.smethod_78(item7.Item4, new Vector3(item7.Item1, item7.Item2, item7.Item3));
						if (@class != null)
						{
							array = new Int32Rect?[5];
							array2 = new bool[5];
							array3 = new ClientCore.Class107[5];
							Class83.Struct24? struct2;
							for (int i = 0; i < 4; i++)
							{
								struct2 = @class.array[i];
								if (struct2.HasValue)
								{
									Class83.Struct24 valueOrDefault2 = struct2.GetValueOrDefault();
									smethod_3779(i, valueOrDefault2, array, array2, array3);
								}
							}
							struct2 = @class.nullable_1;
							if (struct2.HasValue)
							{
								Class83.Struct24 valueOrDefault3 = struct2.GetValueOrDefault();
								if (!smethod_3779(4, valueOrDefault3, array, array2, array3))
								{
									text = (string.IsNullOrEmpty(text) ? valueOrDefault3.method_212() : (text + StringDecryptor.Decode_16() + valueOrDefault3.method_212() + StringDecryptor.Decode_49()));
								}
							}
						}
					}
					if (!string.IsNullOrEmpty(text) || array != null)
					{
						list_1_0.Add(new Struct346
						{
							matrix3x2 = Class801.smethod_3789(in proj, num33, num34, vector, num35),
							@string = text,
							@bool = flag2,
							nullable_1 = (Class786.smethod_3730(item7.Item4) ?? Class742.smethod_3566(item7.Item4, item7.Item5)),
							nullable_1_0 = Class513.smethod_2325(item7.Item4),
							@double = Math.Round(smethod_3778(num24) * 20.0) / 20.0,
							array = array,
							array_0 = array2,
							array_1 = array3
						});
					}
				}
				if (!bool_6 || (!bool_0 && !bool_1))
				{
					return;
				}
				list_1.Clear();
				Class718.smethod_3459(in proj, double_0, 0.35, Class799.array, list_1);
				foreach (var item8 in list_1)
				{
					float item = item8.X;
					float item2 = item8.Y;
					string item3 = item8.Name;
					double item4 = item8.Dist;
					string text3 = (bool_0 ? item3 : StringDecryptor.Decode_0());
					if (bool_1)
					{
						string text4;
						if (text3.Length != 0)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
							defaultInterpolatedStringHandler.AppendFormatted(text3);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_368());
							defaultInterpolatedStringHandler.AppendFormatted(item4, StringDecryptor.Decode_1048());
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1389());
							text4 = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_363());
							defaultInterpolatedStringHandler.AppendFormatted(item4, StringDecryptor.Decode_1048());
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1389());
							text4 = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						text3 = text4;
					}
					list_1_0.Add(new Struct346
					{
						matrix3x2 = Class801.smethod_3789(in proj, item, item2, vector, 0.0),
						@string = text3,
						@double = Math.Round(smethod_3778(item4) * 20.0) / 20.0
					});
				}
				return;
			}
		}
		smethod_3785();
	}

	internal static double smethod_3778(double P_0)
	{
		double num = 8.0 / Math.Max(P_0, 0.1);
		double num2 = ((num >= 1.0) ? Math.Min(num, 2.0) : Math.Max(Math.Pow(num, 0.4), Math.Clamp(8.0 / @double, 0.5, 1.0)));
		double num3 = Class835.smethod_3906();
		if (!double.IsFinite(num3) || num3 < 1.0)
		{
			num3 = 1.0;
		}
		return Math.Min(num2 * num3, 6.0);
	}

	internal static bool smethod_3779(int P_0, Class83.Struct24 P_1, Int32Rect?[] P_2, bool[] P_3, ClientCore.Class107?[] blocks)
	{
		if (ClientCore.smethod_665(P_1.method_210(), P_1.method_212(), P_1.method_218(), out var value))
		{
			P_2[P_0] = value;
			P_3[P_0] = P_1.method_214();
			return true;
		}
		string text = ((P_1.method_210().Length > 0) ? P_1.method_210() : P_1.method_212());
		ClientCore.Class107 @class = ClientCore.smethod_325(P_1.method_216()) ?? ClientCore.smethod_341(text);
		if ((object)@class != null)
		{
			blocks[P_0] = default!;
			if (hashSet_1_2.Count < 128)
			{
				hashSet_1_2.Add(text + StringDecryptor.Decode_2004());
			}
			return true;
		}
		return false;
	}

	internal static (double Size, double Pad, double[] Xs, double Y) smethod_3780(double P_0, double P_1, double P_2, double P_3)
	{
		double num = Math.Round(P_2 + 2.0 * P_3);
		double item = Math.Max(1.0, Math.Round(1.5 * P_3));
		double num2 = Math.Round(1.0 * P_3);
		double num3 = Math.Round(5.0 * P_3);
		double num4 = 5.0 * num + 3.0 * num2 + num3;
		double num5 = Math.Floor(P_0 - num4 * 0.5);
		double[] array = new double[5];
		for (int i = 0; i < 5; i++)
		{
			array[i] = num5;
			num5 += num + ((i == 3) ? num3 : num2);
		}
		return (Size: num, Pad: item, Xs: array, Y: Math.Floor(P_1 - 2.0 * P_3 - num));
	}

	internal static ID2D1Bitmap? smethod_3781(ID2D1DeviceContext P_0)
	{
		return Class529.smethod_2372(P_0);
	}

	public static void smethod_3782(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Color4 color = new Color4(1f, 1f, 1f);
		Color4 color2 = new Color4(0.2f, 0.95f, 0.35f);
		Color4 color3 = new Color4(0f, 0f, 0f, 0.65f);
		Color4 color4 = new Color4(0.04f, 0.25f, 0.1f, 0.65f);
		Color4 color5 = new Color4(0f, 0f, 0f, 0.55f);
		string fontFamily = P_0.FontFamily;
		P_0.SetFont(BundledFonts.FamilyOf(@string), (float)@double);
		try
		{
			smethod_3783(P_0, color, color2, color3, color4, color5);
		}
		finally
		{
			P_0.SetFont(fontFamily, (float)@double);
		}
	}

	internal static void smethod_3783(DirectRenderContext P_0, Color4 P_1, Color4 P_2, Color4 P_3, Color4 P_4, Color4 P_5)
	{
		ID2D1DeviceContext deviceContext = P_0.DeviceContext;
		Matrix3x2 transform = deviceContext.Transform;
		try
		{
			lock (list_1_0)
			{
				foreach (Struct346 item5 in list_1_0)
				{
					bool flag = item5.@bool && (bool_2 || Class841.smethod_3928().method_2061());
					Color4 color = item5.nullable_1 ?? (flag ? P_2 : (item5.nullable_1_0 ?? P_1));
					Color4 color2 = (flag ? P_4 : P_3);
					float fontSize = (float)(@double * item5.@double);
					var (num, num2) = P_0.MeasureText(string.IsNullOrEmpty(item5.@string) ? StringDecryptor.Decode_73() : item5.@string, fontSize);
					if (string.IsNullOrEmpty(item5.@string))
					{
						num = 0f;
					}
					float num3 = num + 8f;
					float num4 = num2 + 4f;
					float num5 = (0f - num3) * 0.5f;
					float num6 = 0f - num4;
					deviceContext.Transform = item5.matrix3x2 * transform;
					if (num > 0f)
					{
						if (bool_4)
						{
							P_0.FillRoundedRectangle(num5, num6, num3, num4, 3f, 3f, color2);
						}
						else
						{
							P_0.DrawText(item5.@string, num5 + 5f, num6 + 3f, color4, fontSize);
						}
						P_0.DrawText(item5.@string, num5 + 4f, num6 + 2f, color, fontSize);
					}
					if (item5.array == null)
					{
						continue;
					}
					ID2D1Bitmap iD2D1Bitmap = smethod_3781(P_0.DeviceContext);
					(double Size, double Pad, double[] Xs, double Y) tuple2 = smethod_3780(0.0, (num > 0f) ? ((double)num6) : 0.0, num2, item5.@double);
					double item = tuple2.Size;
					double item2 = tuple2.Pad;
					double[] item3 = tuple2.Xs;
					double item4 = tuple2.Y;
					for (int i = 0; i < 5; i++)
					{
						float num7 = (float)item3[i];
						float num8 = (float)item4;
						float num9 = (float)item;
						float num10 = (float)item2;
						if (bool_4)
						{
							P_0.FillRoundedRectangle(num7, num8, num9, num9, 2f, 2f, P_5);
						}
						if (iD2D1Bitmap != null)
						{
							Int32Rect? int32Rect = item5.array[i];
							if (int32Rect.HasValue)
							{
								Int32Rect valueOrDefault = int32Rect.GetValueOrDefault();
								RectangleF rectangleF = new RectangleF(num7 + num10, num8 + num10, num9 - num10 * 2f, num9 - num10 * 2f);
								RectangleF rectangleF2 = new RectangleF(valueOrDefault.X, valueOrDefault.Y, valueOrDefault.Width, valueOrDefault.Height);
								P_0.DrawBitmap(iD2D1Bitmap, rectangleF, rectangleF2);
								if (item5.array_0 != null && item5.array_0[i])
								{
									P_0.DrawEnchantGlint(iD2D1Bitmap, rectangleF, rectangleF2);
								}
								continue;
							}
						}
						ClientCore.Class107?[]? array_ = item5.array_1;
						ClientCore.Class107 @class = ((array_ != null) ? array_[i] : null);
						if ((object)@class != null)
						{
							float num11 = num9 - num10 * 2f;
							float num12 = num11 * 0.08f;
							Class526.smethod_2363(P_0, @class, num7 + num10 + num12, num8 + num10 + num12, num11 - 2f * num12);
						}
					}
				}
			}
		}
		finally
		{
			deviceContext.Transform = transform;
		}
	}

	internal static string smethod_3784(string P_0)
	{
		if (dictionary_2_1.TryGetValue(P_0, out string value))
		{
			return value;
		}
		if (dictionary_2_1.Count > 512)
		{
			dictionary_2_1.Clear();
		}
		string text = regex.Replace(P_0, StringDecryptor.Decode_0()).Trim();
		return dictionary_2_1[P_0] = (string.IsNullOrEmpty(text) ? P_0 : text);
	}

	internal static void smethod_3785()
	{
		lock (list_1_0)
		{
			list_1_0.Clear();
		}
	}

	internal static void smethod_3786()
	{
		Class800 @class = Class800.smethod_3787();
		smethod_3774(NotificationState.smethod_4609(StringDecryptor.Decode_314()), @class.property_385, @class.property_386, @class.property_392, @class.property_393, @class.property_389, @class.property_387, @class.property_391, @class.property_390, @class.property_388);
	}
}
