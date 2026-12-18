using System.Numerics;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;

namespace ns1;

internal static class Class528
{
	internal const double @double = 0.35;

	internal const double double_0 = 1.85;

	internal static readonly (int A, int B)[] array = new(int, int)[12]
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

	internal static readonly int[][] array_0 = new int[6][]
	{
		new int[4] { 0, 1, 2, 3 },
		new int[4] { 4, 5, 6, 7 },
		new int[4] { 0, 1, 5, 4 },
		new int[4] { 1, 2, 6, 5 },
		new int[4] { 2, 3, 7, 6 },
		new int[4] { 3, 0, 4, 7 }
	};

	internal static readonly Color4 color4 = new Color4(1f, 1f, 1f, 0.12f);

	internal static readonly Color4 color4_0 = new Color4(1f, 1f, 1f, 0.85f);

	public static void smethod_2371(DirectRenderContext P_0, in Struct214 proj, double P_2, double P_3, double P_4)
	{
		Vector2?[] array = new Vector2?[8];
		int num = 0;
		for (int i = 0; i < 8; i++)
		{
			double num2 = P_2;
			bool flag = (((uint)(i - 1) <= 1u || (uint)(i - 5) <= 1u) ? true : false);
			double num3 = num2 + (flag ? 0.35 : (-0.35));
			double num4 = P_3 + ((i >= 4) ? 1.85 : 0.0);
			num2 = P_4;
			flag = (((uint)(i - 2) <= 1u || (uint)(i - 6) <= 1u) ? true : false);
			double num5 = num2 + (flag ? 0.35 : (-0.35));
			if (proj.method_1384(num3, num4, num5, out var x, out var y))
			{
				array[i] = new Vector2(x, y);
				num++;
			}
		}
		if (num < 4)
		{
			return;
		}
		int[][] array2 = array_0;
		foreach (int[] array3 in array2)
		{
			Vector2? vector = array[array3[0]];
			if (!vector.HasValue)
			{
				continue;
			}
			Vector2 valueOrDefault = vector.GetValueOrDefault();
			vector = array[array3[1]];
			if (!vector.HasValue)
			{
				continue;
			}
			Vector2 valueOrDefault2 = vector.GetValueOrDefault();
			vector = array[array3[2]];
			if (vector.HasValue)
			{
				Vector2 valueOrDefault3 = vector.GetValueOrDefault();
				vector = array[array3[3]];
				if (vector.HasValue)
				{
					Vector2 valueOrDefault4 = vector.GetValueOrDefault();
					P_0.FillPolygon(new Vector2[4] { valueOrDefault, valueOrDefault2, valueOrDefault3, valueOrDefault4 }, color4);
				}
			}
		}
		(int, int)[] array4 = Class528.array;
		for (int j = 0; j < array4.Length; j++)
		{
			(int, int) tuple = array4[j];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			Vector2? vector = array[item];
			if (vector.HasValue)
			{
				Vector2 valueOrDefault5 = vector.GetValueOrDefault();
				vector = array[item2];
				if (vector.HasValue)
				{
					Vector2 valueOrDefault6 = vector.GetValueOrDefault();
					P_0.DrawLine(valueOrDefault5, valueOrDefault6, color4_0, 1.8f);
				}
			}
		}
	}
}
