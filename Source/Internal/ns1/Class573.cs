using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns2;

namespace ns1;

internal static class Class573
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class574
	{
		public static readonly Class574 class574 = new Class574();

		public static Comparison<Vector2> comparison_1;

		internal int method_1490(Vector2 P_0, Vector2 P_1)
		{
			if (P_0.X == P_1.X)
			{
				return P_0.Y.CompareTo(P_1.Y);
			}
			return P_0.X.CompareTo(P_1.X);
		}
	}

	[CompilerGenerated]
	internal sealed class Class575
	{
		public HashSet<nint> hashSet_1;

		internal bool method_1491((float X, float Y, float Z, nint Ptr, string Name) e)
		{
			return !hashSet_1.Contains(e.Ptr);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct222
	{
		public Dictionary<string, nint> dictionary_2;

		public RenderHelper.Struct318 struct318;
	}

	[CompilerGenerated]
	internal static bool @bool;

	[CompilerGenerated]
	internal static bool bool_0;

	[CompilerGenerated]
	internal static bool bool_1;

	internal static readonly Class668 class668 = new Class668();

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static readonly List<(Vector2 A, Vector2 B)> list_1 = new List<(Vector2, Vector2)>(256);

	internal static readonly List<Vector2[]> list_1_0 = new List<Vector2[]>(64);

	internal static readonly List<(int Start, int Count)> list_1_1 = new List<(int, int)>(16);

	internal static readonly List<Vector2> list_1_2 = new List<Vector2>(512);

	internal static bool bool_2;

	internal static readonly List<Vector3> list_1_3 = new List<Vector3>(512);

	internal static readonly List<Vector4> list_1_4 = new List<Vector4>(512);

	internal static float @float;

	internal static readonly List<(Vector3 A, Vector3 B)> list_1_5 = new List<(Vector3, Vector3)>(64);

	internal static Vector3 vector3;

	internal static readonly OverlayGpu.Batch batch = new OverlayGpu.Batch();

	internal static readonly List<ID2D1PathGeometry> list_1_6 = new List<ID2D1PathGeometry>(16);

	internal static readonly Class668 class668_0 = new Class668();

	internal static readonly Dictionary<nint, (Vector3 Feet, float Alpha)> dictionary_2 = new Dictionary<nint, (Vector3, float)>();

	internal static readonly Class668 class668_1 = new Class668();

	internal static readonly List<Vector2[]> list_1_7 = new List<Vector2[]>(64);

	internal static readonly Dictionary<nint, (int Start, int Count)> dictionary_2_0 = new Dictionary<nint, (int, int)>();

	internal static long @long;

	[CompilerGenerated]
	internal static bool bool_3 = false;

	internal static long long_0;

	internal static readonly (string Bone, Vector3 Min, Vector3 Max, float Inflate)[] array = new(string, Vector3, Vector3, float)[6]
	{
		(StringDecryptor.Decode_1390(), new Vector3(-4f, -8f, -4f), new Vector3(4f, 0f, 4f), 0.5f),
		(StringDecryptor.Decode_1391(), new Vector3(-4f, 0f, -2f), new Vector3(4f, 12f, 2f), 0.25f),
		(StringDecryptor.Decode_1393(), new Vector3(-1f, -2f, -2f), new Vector3(3f, 10f, 2f), 0.25f),
		(StringDecryptor.Decode_1403(), new Vector3(-1f, -2f, -2f), new Vector3(3f, 10f, 2f), 0.25f),
		(StringDecryptor.Decode_1394(), new Vector3(-2f, 0f, -2f), new Vector3(2f, 12f, 2f), 0.25f),
		(StringDecryptor.Decode_1404(), new Vector3(-2f, 0f, -2f), new Vector3(2f, 12f, 2f), 0.25f)
	};

	internal static readonly Vector2[] array_0 = new Vector2[8];

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2628()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2629(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2630()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2631(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2632()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2633(bool P_0)
	{
		bool_1 = P_0;
	}

	public static void smethod_2634(DirectRenderContext P_0, Color4 P_1, float P_2, float P_3, bool P_4, bool P_5 = false, bool P_6 = false, int P_7 = 0)
	{
		if ((OverlayGpu.Available && smethod_2636(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7)) || !smethod_2639())
		{
			return;
		}
		if (P_5 && smethod_2630())
		{
			smethod_2635(P_0, P_1, P_2, P_3, P_6);
			return;
		}
		if (P_3 > 0f)
		{
			Color4 color = new Color4(P_1.R, P_1.G, P_1.B, P_3);
			foreach (Vector2[] item3 in list_1_0)
			{
				P_0.FillPolygon(item3, color);
			}
		}
		if (!P_4)
		{
			return;
		}
		list_1_2.Clear();
		foreach (var (item, item2) in list_1)
		{
			list_1_2.Add(item);
			list_1_2.Add(item2);
		}
		using ID2D1PathGeometry iD2D1PathGeometry = P_0.CreateSegmentsGeometry(list_1_2);
		if (!(iD2D1PathGeometry == null))
		{
			if (P_6 && P_0.BeginGlow())
			{
				P_0.DrawGeometry(iD2D1PathGeometry, P_1, P_2 + 2f);
				P_0.EndGlowScaled(Class720.smethod_3478());
			}
			else if (!P_6)
			{
				P_0.DrawGeometry(iD2D1PathGeometry, new Color4(0f, 0f, 0f, 0.35f), P_2 + 1.2f);
			}
			P_0.DrawGeometry(iD2D1PathGeometry, P_1, P_2);
		}
	}

	internal static void smethod_2635(DirectRenderContext P_0, Color4 P_1, float P_2, float P_3, bool P_4)
	{
		list_1_6.Clear();
		try
		{
			foreach (var item3 in list_1_1)
			{
				int item = item3.Start;
				int item2 = item3.Count;
				ID2D1PathGeometry iD2D1PathGeometry = P_0.CreateUnionOutline(list_1_0, item, item2);
				if ((object)iD2D1PathGeometry != null)
				{
					list_1_6.Add(iD2D1PathGeometry);
				}
			}
			if (P_4 && list_1_6.Count > 0 && P_0.BeginGlow())
			{
				foreach (ID2D1PathGeometry item4 in list_1_6)
				{
					P_0.DrawGeometry(item4, P_1, P_2 + 2f);
				}
				P_0.EndGlowScaled(Class720.smethod_3478());
			}
			foreach (ID2D1PathGeometry item5 in list_1_6)
			{
				if (P_3 > 0f)
				{
					P_0.FillGeometry(item5, new Color4(P_1.R, P_1.G, P_1.B, P_3));
				}
				if (!P_4)
				{
					P_0.DrawGeometry(item5, new Color4(0f, 0f, 0f, 0.35f), P_2 + 1.2f);
				}
				P_0.DrawGeometry(item5, P_1, P_2);
			}
		}
		finally
		{
			foreach (ID2D1PathGeometry item6 in list_1_6)
			{
				item6.Dispose();
			}
			list_1_6.Clear();
		}
	}

	internal static bool smethod_2636(DirectRenderContext P_0, Color4 P_1, float P_2, float P_3, bool P_4, bool P_5, bool P_6, int P_7)
	{
		if (!RenderHelper.smethod_3269(out var @struct) || !@struct.@bool)
		{
			return false;
		}
		vector3 = @struct.vector3_2;
		list_1_3.Clear();
		list_1_4.Clear();
		list_1_5.Clear();
		bool_2 = true;
		bool flag;
		try
		{
			flag = smethod_2639();
		}
		finally
		{
			bool_2 = false;
		}
		if (!flag)
		{
			return true;
		}
		double num = @struct.double_7 * 0.5 / Math.Tan((double)@struct.float_6 * (Math.PI / 360.0));
		OverlayGpu.Batch batch = Class573.batch;
		batch.Clear();
		batch.Cam = OverlayGpu.Camera.FromBasis(@struct.vector3, @struct.vector3_0, @struct.vector3_1, (float)(@struct.double_6 * 0.5), (float)(@struct.double_7 * 0.5), (float)(num * ClientCore.smethod_492()), (float)num);
		Vector4 vector = new Vector4(P_1.R, P_1.G, P_1.B, 1f);
		float num2 = (P_6 ? Class720.smethod_3480() : 0f);
		batch.GlowGain = Class720.smethod_3478();
		if (smethod_2630())
		{
			Span<bool> facing = stackalloc bool[6];
			Vector3[] array = new Vector3[8];
			Vector4[] array2 = new Vector4[8];
			for (int i = 0; i + 7 < list_1_3.Count; i += 8)
			{
				list_1_3.CopyTo(i, array, 0, 8);
				list_1_4.CopyTo(i, array2, 0, 8);
				OverlayGpu.FacingFaces(array, facing);
				for (int j = 0; j < 6; j++)
				{
					if (facing[j])
					{
						var (num3, num4, num5, num6) = OverlayGpu.BoxFaces[j];
						if (P_5)
						{
							batch.AddSilhouetteQuad(array[num3], array[num4], array[num5], array[num6], array2[num3], array2[num4], array2[num5], array2[num6]);
						}
						else if (P_3 > 0f)
						{
							Vector3 a = array[num3];
							Vector3 b = array[num4];
							Vector3 c = array[num5];
							Vector3 d = array[num6];
							Vector4 color = vector;
							color.W = P_3;
							batch.AddQuad(a, b, c, d, color);
						}
					}
				}
				if (P_5 || !P_4)
				{
					continue;
				}
				(int, int, int, int)[] boxEdges = OverlayGpu.BoxEdges;
				for (int k = 0; k < boxEdges.Length; k++)
				{
					var (num7, num8, index, index2) = boxEdges[k];
					if (facing[index] != facing[index2])
					{
						batch.Lines.Add(new OverlayGpu.Line(array[num7], array[num8], vector, P_2, num2));
					}
				}
			}
			if (P_5)
			{
				batch.SilColor = vector;
				batch.SilFill = P_3;
				batch.SilWidth = P_2;
				batch.SilGlow = num2;
				batch.SilStyle = P_7;
				batch.SilTime = (float)(stopwatch.Elapsed.TotalSeconds % 3600.0);
			}
		}
		else
		{
			foreach (var (a2, b2) in list_1_5)
			{
				batch.Lines.Add(new OverlayGpu.Line(a2, b2, vector, P_2, num2));
			}
		}
		if (!batch.IsEmpty)
		{
			return OverlayGpu.TryDraw(P_0, batch);
		}
		return true;
	}

	public static void smethod_2637(DirectRenderContext P_0, IReadOnlyList<(nint Actor, Vector3 Feet, float Alpha)> ghosts)
	{
		if (ghosts.Count == 0 || !RenderHelper.smethod_3269(out var f) || !ClientCore.smethod_371())
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		dictionary_2.Clear();
		foreach (var ghost in ghosts)
		{
			dictionary_2[ghost.Actor] = (ghost.Feet, ghost.Alpha);
		}
		List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4).Entities;
		foreach (var (key, @class) in class668_0.method_1741(item, stopwatch.Elapsed.TotalSeconds))
		{
			if (!dictionary_2.TryGetValue(key, out (Vector3, float) value) || @class.dictionary_2 == null)
			{
				continue;
			}
			list_1.Clear();
			list_1_0.Clear();
			smethod_2646(@class.dictionary_2, new RenderHelper.Struct318(value.Item1, @class.@float, 1f), in f);
			if (list_1_0.Count == 0)
			{
				continue;
			}
			float num = Math.Clamp(value.Item2, 0f, 1f);
			Color4 color = Class537.smethod_2405(1f, 0.5f, 0.05f, 0.09f * num);
			for (int num2 = 3; num2 >= 1; num2--)
			{
				foreach (var (start, end) in list_1)
				{
					P_0.DrawLine(start, end, color, 2f + (float)num2 * 3f);
				}
			}
			Color4 color2 = Class537.smethod_2405(1f, 0.55f, 0.1f, 0.28f * num);
			foreach (Vector2[] item2 in list_1_0)
			{
				P_0.FillPolygon(item2, color2);
			}
			Color4 color3 = Class537.smethod_2405(1f, 0.55f, 0.1f, 0.9f * num);
			foreach (var (start2, end2) in list_1)
			{
				P_0.DrawLine(start2, end2, color3, 1.6f);
			}
		}
		list_1.Clear();
		list_1_0.Clear();
	}

	public static IReadOnlyDictionary<nint, (int Start, int Count)> smethod_2638(HashSet<nint> P_0)
	{
		list_1_7.Clear();
		dictionary_2_0.Clear();
		if (P_0.Count == 0)
		{
			return dictionary_2_0;
		}
		if (!RenderHelper.smethod_3269(out var f) || !ClientCore.smethod_371())
		{
			return dictionary_2_0;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return dictionary_2_0;
		}
		List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4).Entities;
		item.RemoveAll(((float X, float Y, float Z, nint Ptr, string Name) e) => !P_0.Contains(e.Ptr));
		foreach (var (key, @class) in class668_1.method_1741(item, stopwatch.Elapsed.TotalSeconds))
		{
			if (@class.dictionary_2 != null)
			{
				list_1.Clear();
				list_1_0.Clear();
				smethod_2646(@class.dictionary_2, new RenderHelper.Struct318(@class.vector3_0, @class.@float, 1f), in f);
				if (list_1_0.Count != 0)
				{
					dictionary_2_0[key] = (list_1_7.Count, list_1_0.Count);
					list_1_7.AddRange(list_1_0);
				}
			}
		}
		list_1.Clear();
		list_1_0.Clear();
		return dictionary_2_0;
	}

	internal static bool smethod_2639()
	{
		list_1.Clear();
		list_1_0.Clear();
		list_1_1.Clear();
		if (!smethod_2628())
		{
			return false;
		}
		if (!RenderHelper.smethod_3269(out var f))
		{
			return false;
		}
		if (!ClientCore.smethod_371())
		{
			return false;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		double totalSeconds = stopwatch.Elapsed.TotalSeconds;
		long tickCount = Environment.TickCount64;
		if (smethod_2632() && smethod_2641(in f, out var place) && StringHelper.smethod_3151() != IntPtr.Zero)
		{
			Dictionary<string, nint> dictionary = class668.method_1742(StringHelper.smethod_3151(), tickCount);
			if (dictionary.Count > 0)
			{
				dictionary = new Dictionary<string, nint>(dictionary, StringComparer.OrdinalIgnoreCase);
				if (StringHelper.smethod_3146() != IntPtr.Zero)
				{
					dictionary[StringDecryptor.Decode_1390()] = StringHelper.smethod_3146();
				}
				if (StringHelper.smethod_3147() != IntPtr.Zero)
				{
					dictionary[StringDecryptor.Decode_1391()] = StringHelper.smethod_3147();
				}
				if (StringHelper.smethod_3148() != IntPtr.Zero)
				{
					dictionary[StringDecryptor.Decode_1392()] = StringHelper.smethod_3148();
				}
				if (smethod_2642())
				{
					smethod_2644(dictionary);
				}
				@float = 0f;
				smethod_2640(dictionary, in place, in f);
			}
		}
		List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.Value.Item4).Entities;
		foreach (var item4 in class668.method_1741(item, totalSeconds))
		{
			nint item2 = item4.Actor;
			Class668.Class669 item3 = item4.Track;
			@float = (float)((uint)(item2 * 2654435761u >>> 7) % 61) * 0.131f;
			smethod_2640(item3.dictionary_2, new RenderHelper.Struct318(item3.vector3_0, item3.@float, 1f), in f);
		}
		if (list_1.Count <= 0 && list_1_0.Count <= 0 && list_1_3.Count <= 0)
		{
			return list_1_5.Count > 0;
		}
		return true;
	}

	internal static void smethod_2640(Dictionary<string, nint> P_0, in RenderHelper.Struct318 place, in Struct315 f)
	{
		int count = list_1_0.Count;
		if (smethod_2630())
		{
			smethod_2646(P_0, in place, in f);
		}
		else
		{
			smethod_2648(P_0, place, in f);
		}
		if (list_1_0.Count > count)
		{
			list_1_1.Add((count, list_1_0.Count - count));
		}
	}

	internal static bool smethod_2641(in Struct315 f, out RenderHelper.Struct318 P_1)
	{
		P_1 = default(RenderHelper.Struct318);
		if (f.@int == 0)
		{
			return false;
		}
		bool num = ClientCore.smethod_371();
		float num2 = 0f;
		float num4;
		bool num3 = num && StringHelper.smethod_3175(f.float_0, out num4, out num2);
		if (StringHelper.smethod_3180() && Environment.TickCount64 - @long > 1000)
		{
			@long = Environment.TickCount64;
		}
		if (!num3)
		{
			return false;
		}
		P_1 = new RenderHelper.Struct318(smethod_2645(in f), RenderHelper.smethod_3258(in f, num2), 1f, Vector3.Zero, StringHelper.smethod_3161());
		return true;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2642()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2643(bool P_0)
	{
		bool_3 = P_0;
	}

	internal static void smethod_2644(Dictionary<string, nint> P_0)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_0 < 500)
		{
			return;
		}
		List<string> list = new List<string>();
		bool flag = false;
		string[] array = new string[4]
		{
			StringDecryptor.Decode_1390(),
			StringDecryptor.Decode_1391(),
			StringDecryptor.Decode_1393(),
			StringDecryptor.Decode_1394()
		};
		foreach (string text in array)
		{
			if (!P_0.TryGetValue(text, out var value))
			{
				list.Add(text + StringDecryptor.Decode_1395());
				flag = true;
				continue;
			}
			float[] array2 = Class662.smethod_3144(value);
			bool flag2 = Class668.smethod_3191(value) != null;
			if (!flag2)
			{
				flag = true;
			}
			string text2;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (array2 != null)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 6);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1396());
				defaultInterpolatedStringHandler.AppendFormatted(MathF.Sqrt(array2[0] * array2[0] + array2[1] * array2[1] + array2[2] * array2[2]), StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1397());
				defaultInterpolatedStringHandler.AppendFormatted(MathF.Sqrt(array2[4] * array2[4] + array2[5] * array2[5] + array2[6] * array2[6]), StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1398());
				defaultInterpolatedStringHandler.AppendFormatted(MathF.Sqrt(array2[8] * array2[8] + array2[9] * array2[9] + array2[10] * array2[10]), StringDecryptor.Decode_1013());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1399());
				defaultInterpolatedStringHandler.AppendFormatted(array2[12], StringDecryptor.Decode_1048());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(array2[13], StringDecryptor.Decode_1048());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
				defaultInterpolatedStringHandler.AppendFormatted(array2[14], StringDecryptor.Decode_1048());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = StringDecryptor.Decode_1067();
			}
			string value2 = text2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 4);
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1400());
			defaultInterpolatedStringHandler.AppendFormatted((long)value, StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1401());
			defaultInterpolatedStringHandler.AppendFormatted(flag2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (flag)
		{
			long_0 = tickCount;
		}
	}

	internal static Vector3 smethod_2645(in Struct315 f)
	{
		Vector3 result = new Vector3((float)f.double_3, (float)f.double_4 + StringHelper.smethod_3157(), (float)f.double_5);
		if (!double.IsNaN(f.@double))
		{
			result.Y = (float)f.@double;
		}
		return result;
	}

	internal static void smethod_2646(Dictionary<string, nint> P_0, in RenderHelper.Struct318 place, in Struct315 f)
	{
		float? obj;
		if (!P_0.TryGetValue(StringDecryptor.Decode_1391(), out var value))
		{
			obj = null;
		}
		else
		{
			float[]? obj2 = Class668.smethod_3191(value);
			obj = ((obj2 != null) ? new float?(obj2[12]) : ((float?)null));
		}
		float? num = obj;
		(string, Vector3, Vector3, float)[] array = Class573.array;
		for (int i = 0; i < array.Length; i++)
		{
			var (text, vector, vector2, value2) = array[i];
			if (!P_0.TryGetValue(text, out var value3))
			{
				continue;
			}
			float[] array2 = Class668.smethod_3191(value3);
			if (array2 == null)
			{
				continue;
			}
			Vector3 vector3 = new Vector3(array2[0], array2[1], array2[2]);
			Vector3 vector4 = new Vector3(array2[4], array2[5], array2[6]);
			Vector3 vector5 = new Vector3(array2[8], array2[9], array2[10]);
			Vector3 vector6 = new Vector3(array2[12], array2[13], array2[14]);
			Vector3 vector7 = vector;
			Vector3 vector8 = vector2;
			if (text.EndsWith(StringDecryptor.Decode_1402()) && vector6.X < num.GetValueOrDefault())
			{
				ref float x = ref vector7.X;
				ref float x2 = ref vector8.X;
				float num2 = 0f - vector2.X;
				float num3 = 0f - vector.X;
				x = num2;
				x2 = num3;
			}
			vector7 -= new Vector3(value2);
			vector8 += new Vector3(value2);
			if (bool_2)
			{
				for (int j = 0; j < 8; j++)
				{
					Vector3 vector9 = new Vector3(((j & 1) == 0) ? vector7.X : vector8.X, ((j & 2) == 0) ? vector7.Y : vector8.Y, ((j & 4) == 0) ? vector7.Z : vector8.Z);
					Vector3 vector10 = Class668.smethod_3193(vector6 + vector3 * vector9.X + vector4 * vector9.Y + vector5 * vector9.Z);
					list_1_3.Add(place.method_1787(vector10) - Class573.vector3);
					Vector3 vector11 = vector10 / 16f;
					list_1_4.Add(new Vector4(vector11.X + @float, vector11.Y, vector11.Z + @float * 0.7f, 1f));
				}
				continue;
			}
			bool flag = true;
			for (int k = 0; k < 8 && flag; k++)
			{
				Vector3 vector12 = new Vector3(((k & 1) == 0) ? vector7.X : vector8.X, ((k & 2) == 0) ? vector7.Y : vector8.Y, ((k & 4) == 0) ? vector7.Z : vector8.Z);
				Vector3 vector13 = vector6 + vector3 * vector12.X + vector4 * vector12.Y + vector5 * vector12.Z;
				(double, double)? tuple2 = RenderHelper.smethod_3276(in f, place.method_1787(Class668.smethod_3193(vector13)));
				if (!tuple2.HasValue)
				{
					flag = false;
				}
				else
				{
					array_0[k] = new Vector2((float)tuple2.Value.Item1, (float)tuple2.Value.Item2);
				}
			}
			if (flag)
			{
				Vector2[] array3 = smethod_2647(array_0);
				list_1_0.Add(array3);
				for (int l = 0; l < array3.Length; l++)
				{
					list_1.Add((array3[l], array3[(l + 1) % array3.Length]));
				}
			}
		}
	}

	internal static Vector2[] smethod_2647(Vector2[] P_0)
	{
		Vector2[] array = (Vector2[])P_0.Clone();
		Array.Sort(array, (Vector2 vector, Vector2 vector2) => (vector.X == vector2.X) ? vector.Y.CompareTo(vector2.Y) : vector.X.CompareTo(vector2.X));
		Vector2[] array2 = new Vector2[array.Length * 2];
		int num = 0;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			while (num >= 2 && smethod_2650(array2[num - 2], array2[num - 1], array[num2]) <= 0f)
			{
				num--;
			}
			array2[num++] = array[num2];
		}
		int num3 = array.Length - 2;
		int num4 = num + 1;
		while (num3 >= 0)
		{
			while (num >= num4 && smethod_2650(array2[num - 2], array2[num - 1], array[num3]) <= 0f)
			{
				num--;
			}
			array2[num++] = array[num3];
			num3--;
		}
		Array.Resize(ref array2, Math.Max(1, num - 1));
		return array2;
	}

	internal static void smethod_2648(Dictionary<string, nint> P_0, RenderHelper.Struct318 P_1, in Struct315 f)
	{
		Struct222 @struct = default(Struct222);
		@struct.dictionary_2 = P_0;
		@struct.struct318 = P_1;
		Vector3? vector = smethod_2651(StringDecryptor.Decode_1391(), 0f, ref @struct);
		Vector3? vector2 = smethod_2651(StringDecryptor.Decode_1391(), 12f, ref @struct);
		Vector3? vector3 = smethod_2651(StringDecryptor.Decode_1390(), -8f, ref @struct);
		Vector3? vector4 = smethod_2651(StringDecryptor.Decode_1393(), 0f, ref @struct);
		Vector3? vector5 = smethod_2651(StringDecryptor.Decode_1393(), 10f, ref @struct);
		Vector3? vector6 = smethod_2651(StringDecryptor.Decode_1403(), 0f, ref @struct);
		Vector3? vector7 = smethod_2651(StringDecryptor.Decode_1403(), 10f, ref @struct);
		Vector3? vector8 = smethod_2651(StringDecryptor.Decode_1394(), 0f, ref @struct);
		Vector3? vector9 = smethod_2651(StringDecryptor.Decode_1394(), 12f, ref @struct);
		Vector3? vector10 = smethod_2651(StringDecryptor.Decode_1404(), 0f, ref @struct);
		Vector3? vector11 = smethod_2651(StringDecryptor.Decode_1404(), 12f, ref @struct);
		smethod_2649(in f, vector, vector3);
		smethod_2649(in f, vector, vector2);
		smethod_2649(in f, vector, vector4);
		smethod_2649(in f, vector, vector6);
		smethod_2649(in f, vector4, vector5);
		smethod_2649(in f, vector6, vector7);
		smethod_2649(in f, vector2, vector8);
		smethod_2649(in f, vector2, vector10);
		smethod_2649(in f, vector8, vector9);
		smethod_2649(in f, vector10, vector11);
	}

	internal static void smethod_2649(in Struct315 f, Vector3? P_1, Vector3? P_2)
	{
		if (!P_1.HasValue || !P_2.HasValue)
		{
			return;
		}
		if (bool_2)
		{
			list_1_5.Add((P_1.Value - vector3, P_2.Value - vector3));
			return;
		}
		(double, double)? tuple = RenderHelper.smethod_3276(in f, P_1.Value);
		(double, double)? tuple2 = RenderHelper.smethod_3276(in f, P_2.Value);
		if (tuple.HasValue && tuple2.HasValue)
		{
			list_1.Add((new Vector2((float)tuple.Value.Item1, (float)tuple.Value.Item2), new Vector2((float)tuple2.Value.Item1, (float)tuple2.Value.Item2)));
		}
	}

	[CompilerGenerated]
	internal static float smethod_2650(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		return (P_1.X - P_0.X) * (P_2.Y - P_0.Y) - (P_1.Y - P_0.Y) * (P_2.X - P_0.X);
	}

	[CompilerGenerated]
	internal static Vector3? smethod_2651(string P_0, float P_1, ref Struct222 P_2)
	{
		if (!P_2.dictionary_2.TryGetValue(P_0, out var value))
		{
			return null;
		}
		float[] array = Class668.smethod_3191(value);
		if (array == null)
		{
			return null;
		}
		Vector3 vector = new Vector3(array[4], array[5], array[6]);
		Vector3 vector2 = new Vector3(array[12], array[13], array[14]) + vector * P_1;
		return P_2.struct318.method_1787(Class668.smethod_3193(vector2));
	}
}
