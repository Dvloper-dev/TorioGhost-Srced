using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class692
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct322
	{
		public float @float;

		public Func<Vector3, float> func_2;

		public List<(Vector3 P, Vector3 N, float Shade, Vector4 Color)> list_1;

		public List<Struct316> list_1_0;

		public float float_0;
	}

	public static float smethod_3309(Vector3 P_0, Vector3 P_1, Vector3 P_2)
	{
		P_0 -= P_1;
		float num = (P_0 / P_2).Length();
		float num2 = (P_0 / (P_2 * P_2)).Length();
		if (!(num2 < 1E-09f))
		{
			return num * (num - 1f) / num2;
		}
		return 0f - MathF.Min(P_2.X, MathF.Min(P_2.Y, P_2.Z));
	}

	public static float smethod_3310(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3, float P_4)
	{
		Vector3 vector = P_2 - P_1;
		float num = Math.Clamp(Vector3.Dot(P_0 - P_1, vector) / vector.LengthSquared(), 0f, 1f);
		return Vector3.Distance(P_0, P_1 + vector * num) - (P_3 + (P_4 - P_3) * num);
	}

	public static float smethod_3311(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3)
	{
		Vector3 value = Vector3.Abs(P_0 - P_1) - P_2 + new Vector3(P_3);
		return Vector3.Max(value, Vector3.Zero).Length() + MathF.Min(0f, MathF.Max(value.X, MathF.Max(value.Y, value.Z))) - P_3;
	}

	public static float smethod_3312(float P_0, float P_1, float P_2)
	{
		float num = MathF.Max(P_2 - MathF.Abs(P_0 - P_1), 0f) / P_2;
		return MathF.Min(P_0, P_1) - num * num * P_2 * 0.25f;
	}

	public static float smethod_3313(float P_0, float P_1, float P_2)
	{
		return 0f - smethod_3312(0f - P_0, P_1, P_2);
	}

	public static List<Struct316> smethod_3314(Func<Vector3, float> P_0, Vector3 P_1, Vector3 P_2, float P_3, Func<Vector3, Vector3, Vector4> P_4, float P_5 = 0.5f)
	{
		Struct322 @struct = default(Struct322);
		@struct.@float = P_3;
		@struct.func_2 = P_0;
		@struct.float_0 = P_5;
		int num = (int)MathF.Ceiling((P_2.X - P_1.X) / @struct.@float) + 1;
		int num2 = (int)MathF.Ceiling((P_2.Y - P_1.Y) / @struct.@float) + 1;
		int num3 = (int)MathF.Ceiling((P_2.Z - P_1.Z) / @struct.@float) + 1;
		float[,,] array = new float[num, num2, num3];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				for (int k = 0; k < num3; k++)
				{
					array[i, j, k] = @struct.func_2(P_1 + new Vector3(i, j, k) * @struct.@float);
				}
			}
		}
		int[,,] array2 = new int[num, num2, num3];
		@struct.list_1 = new List<(Vector3, Vector3, float, Vector4)>();
		for (int l = 0; l + 1 < num; l++)
		{
			for (int m = 0; m + 1 < num2; m++)
			{
				for (int n = 0; n + 1 < num3; n++)
				{
					Vector3 zero = Vector3.Zero;
					int num4 = 0;
					for (int num5 = 0; num5 < 3; num5++)
					{
						for (int num6 = 0; num6 < 4; num6++)
						{
							int num7 = num6 & 1;
							int num8 = num6 >> 1;
							int num9;
							int num10;
							int num11;
							if (num5 != 0)
							{
								(num9, num10, num11) = ((num5 == 1) ? (num7, 0, num8) : (num7, num8, 0));
							}
							else
							{
								int num12 = num7;
								int num13 = num8;
								num11 = num13;
								num10 = num12;
								num9 = 0;
							}
							float num14 = array[l + num9, m + num10, n + num11];
							float num15 = array[l + num9 + ((num5 == 0) ? 1 : 0), m + num10 + ((num5 == 1) ? 1 : 0), n + num11 + ((num5 == 2) ? 1 : 0)];
							if (num14 < 0f != num15 < 0f)
							{
								Vector3 vector = new Vector3(num9, num10, num11);
								float num16 = num14 / (num14 - num15);
								switch (num5)
								{
								case 0:
									vector.X = num16;
									break;
								case 1:
									vector.Y = num16;
									break;
								default:
									vector.Z = num16;
									break;
								}
								zero += vector;
								num4++;
							}
						}
					}
					if (num4 != 0)
					{
						Vector3 vector2 = P_1 + (new Vector3(l, m, n) + zero / num4) * @struct.@float;
						Vector3 vector3 = smethod_3315(vector2, ref @struct);
						vector2 -= vector3 * Math.Clamp(@struct.func_2(vector2), (0f - @struct.@float) * 0.5f, @struct.@float * 0.5f);
						vector3 = smethod_3315(vector2, ref @struct);
						float num17 = Math.Clamp(@struct.func_2(vector2 + vector3 * 0.007f) / 0.007f, 0f, 1f) * 0.5f + Math.Clamp(@struct.func_2(vector2 + vector3 * 0.022f) / 0.022f, 0f, 1f) * 0.5f;
						@struct.list_1.Add((vector2, vector3, 0.52f + 0.48f * num17, P_4(vector2, vector3)));
						array2[l, m, n] = @struct.list_1.Count;
					}
				}
			}
		}
		@struct.list_1_0 = new List<Struct316>(@struct.list_1.Count * 2);
		for (int num18 = 1; num18 + 1 < num; num18++)
		{
			for (int num19 = 1; num19 + 1 < num2; num19++)
			{
				for (int num20 = 1; num20 + 1 < num3; num20++)
				{
					bool num21 = array[num18, num19, num20] < 0f;
					if (num21 != array[num18 + 1, num19, num20] < 0f)
					{
						smethod_3316(array2[num18, num19 - 1, num20 - 1], array2[num18, num19, num20 - 1], array2[num18, num19, num20], array2[num18, num19 - 1, num20], ref @struct);
					}
					if (num21 != array[num18, num19 + 1, num20] < 0f)
					{
						smethod_3316(array2[num18 - 1, num19, num20 - 1], array2[num18, num19, num20 - 1], array2[num18, num19, num20], array2[num18 - 1, num19, num20], ref @struct);
					}
					if (num21 != array[num18, num19, num20 + 1] < 0f)
					{
						smethod_3316(array2[num18 - 1, num19 - 1, num20], array2[num18, num19 - 1, num20], array2[num18, num19, num20], array2[num18 - 1, num19, num20], ref @struct);
					}
				}
			}
		}
		return @struct.list_1_0;
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3315(Vector3 P_0, ref Struct322 P_1)
	{
		float num = P_1.@float * 0.4f;
		Vector3 value = new Vector3(P_1.func_2(P_0 + Vector3.UnitX * num) - P_1.func_2(P_0 - Vector3.UnitX * num), P_1.func_2(P_0 + Vector3.UnitY * num) - P_1.func_2(P_0 - Vector3.UnitY * num), P_1.func_2(P_0 + Vector3.UnitZ * num) - P_1.func_2(P_0 - Vector3.UnitZ * num));
		if (!(value.LengthSquared() < 1E-14f))
		{
			return Vector3.Normalize(value);
		}
		return Vector3.UnitY;
	}

	[CompilerGenerated]
	internal static void smethod_3316(int P_0, int P_1, int P_2, int P_3, ref Struct322 P_4)
	{
		if (P_0 != 0 && P_1 != 0 && P_2 != 0 && P_3 != 0)
		{
			if (Vector3.DistanceSquared(P_4.list_1[P_0 - 1].P, P_4.list_1[P_2 - 1].P) <= Vector3.DistanceSquared(P_4.list_1[P_1 - 1].P, P_4.list_1[P_3 - 1].P))
			{
				smethod_3317(P_0, P_1, P_2, ref P_4);
				smethod_3317(P_0, P_2, P_3, ref P_4);
			}
			else
			{
				smethod_3317(P_0, P_1, P_3, ref P_4);
				smethod_3317(P_1, P_2, P_3, ref P_4);
			}
		}
	}

	[CompilerGenerated]
	internal static void smethod_3317(int P_0, int P_1, int P_2, ref Struct322 P_3)
	{
		(Vector3 P, Vector3 N, float Shade, Vector4 Color) tuple = P_3.list_1[P_0 - 1];
		(Vector3 P, Vector3 N, float Shade, Vector4 Color) tuple2 = P_3.list_1[P_1 - 1];
		(Vector3, Vector3, float, Vector4) tuple3 = P_3.list_1[P_2 - 1];
		(Vector3, Vector3, float, Vector4) tuple4 = tuple2;
		(Vector3, Vector3, float, Vector4) tuple5 = tuple;
		if (!(Vector3.Cross(tuple4.Item1 - tuple5.Item1, tuple3.Item1 - tuple5.Item1).LengthSquared() < 1E-16f))
		{
			Vector3 vector = Vector3.Normalize(tuple5.Item2 + tuple4.Item2 + tuple3.Item2);
			Vector4 vector2 = (tuple5.Item4 + tuple4.Item4 + tuple3.Item4) / 3f;
			float num = MathF.Max(0.01f, smethod_3318(vector2));
			P_3.list_1_0.Add(new Struct316
			{
				vector3 = tuple5.Item1,
				vector3_0 = tuple4.Item1,
				vector3_1 = tuple3.Item1,
				vector3_2 = (tuple5.Item1 + tuple4.Item1 + tuple3.Item1) / 3f - vector * 0.02f,
				vector3_3 = vector,
				vector3_4 = tuple5.Item2,
				vector3_5 = tuple4.Item2,
				vector3_6 = tuple3.Item2,
				vector4 = vector2,
				bool_1 = true,
				@float = P_3.float_0,
				vector3_7 = new Vector3(tuple5.Item3 * smethod_3318(tuple5.Item4), tuple4.Item3 * smethod_3318(tuple4.Item4), tuple3.Item3 * smethod_3318(tuple3.Item4)) / num
			});
		}
	}

	[CompilerGenerated]
	internal static float smethod_3318(Vector4 P_0)
	{
		return P_0.X * 0.4f + P_0.Y * 0.45f + P_0.Z * 0.15f;
	}
}
