using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns2;
using ns4;

namespace ns3;

internal static class Class817
{
	internal enum Enum38
	{
		enum38,
		enum38_0
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct350
	{
		public Struct214 struct214;

		public DirectRenderContext directRenderContext;

		public double @double;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct351
	{
		public double @double;
	}

	internal static bool @bool;

	internal static Enum38 enum38 = Enum38.enum38;

	internal static Class259.Enum11 enum11;

	internal static float @float = 1f;

	internal static bool bool_0 = true;

	internal const int @int = 40;

	internal const float float_0 = 6f;

	internal const double @double = 0.6;

	internal const double double_0 = 1.8;

	internal static nint nint;

	internal static double double_1;

	internal static double double_2;

	internal static double double_3;

	internal static double double_4 = 0.6;

	internal static double double_5 = 1.8;

	internal static bool bool_1;

	internal static float float_1;

	internal static long @long;

	internal static readonly List<List<Vector2>> list_1 = new List<List<Vector2>>();

	internal static int int_0;

	internal static bool bool_2;

	internal static bool bool_3;

	[SpecialName]
	public static bool smethod_3836()
	{
		return @bool;
	}

	public static bool smethod_3837(bool P_0, Class818 P_1)
	{
		enum38 = ((P_1.property_404 == StringDecryptor.Decode_2014()) ? Enum38.enum38_0 : Enum38.enum38);
		enum11 = Class259.smethod_1405(P_1.property_405);
		@float = (float)Math.Clamp(P_1.property_407, 0.25, 3.0);
		bool_0 = P_1.property_408;
		return smethod_3838(P_0);
	}

	public static bool smethod_3838(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1298(), true);
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			nint = IntPtr.Zero;
			float_1 = 0f;
			HashHelper.smethod_2389(StringDecryptor.Decode_1298(), false);
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1298(), P_0);
		return true;
	}

	internal static void smethod_3839()
	{
		if (!@bool)
		{
			return;
		}
		Class963.smethod_4578(ref bool_1);
		bool_3 = false;
		nint num = Class963.smethod_4581();
		if (num == IntPtr.Zero)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		bool flag = false;
		foreach (var item3 in ClientCore.smethod_838(tuple.Value.Item4).Entities)
		{
			if (item3.Ptr == num)
			{
				Vector3 vector = ClientCore.smethod_208(item3.Ptr, item3.X, item3.Y, item3.Z);
				double_1 = item3.X + vector.X;
				double_2 = (double)(item3.Y + vector.Y) - 1.62;
				double_3 = item3.Z + vector.Z;
				double_4 = 0.6;
				double_5 = 1.8;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			foreach (ClientCore.Struct28 item4 in ClientCore.smethod_196())
			{
				ClientCore.Struct28 a = item4;
				if (a.method_338() == num)
				{
					Class718.Enum33 @enum = Class718.smethod_3451(a.method_340());
					(double W, double H) tuple2 = Class718.smethod_3456(in a, @enum);
					double item = tuple2.W;
					double item2 = tuple2.H;
					double_1 = a.method_342();
					double_2 = a.method_344();
					double_3 = a.method_346();
					double_4 = Math.Clamp(item, 0.3, 3.0);
					double_5 = Math.Clamp(item2, 0.3, 4.0);
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			nint = default!;
			bool_3 = true;
		}
	}

	internal static Color4 smethod_3840(float P_0, float P_1 = 0f)
	{
		System.Windows.Media.Color color = Class259.smethod_1406(enum11, P_1, P_1, Class818.smethod_3849().property_406);
		return new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_0);
	}

	public static void smethod_3841(DirectRenderContext P_0)
	{
		Struct350 @struct = default(Struct350);
		@struct.directRenderContext = P_0;
		if (!@bool)
		{
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		float num = ((@long == 0L) ? 0f : ((float)Math.Min(0.1, (double)(timestamp - @long) / (double)Stopwatch.Frequency)));
		@long = timestamp;
		float_1 = Math.Clamp(float_1 + (float)(bool_3 ? 1 : (-1)) * 6f * num, 0f, 1f);
		if (float_1 <= 0.01f || nint == IntPtr.Zero)
		{
			return;
		}
		float num2 = float_1 * float_1 * (3f - 2f * float_1);
		if (!WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
		{
			return;
		}
		Struct214? struct2 = Struct214.smethod_2375();
		if (!struct2.HasValue)
		{
			return;
		}
		@struct.struct214 = struct2.GetValueOrDefault();
		double num3 = double_1 - @struct.struct214.@double;
		double num4 = double_3 - @struct.struct214.double_1;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		double num6 = ((num5 > 0.001) ? ((0.0 - num4) / num5 * 0.5) : 0.5);
		double num7 = ((num5 > 0.001) ? (num3 / num5 * 0.5) : 0.0);
		double num8 = double_2 + double_5 * 0.5;
		Vector2? vector = smethod_3843(double_1 - num6, num8, double_3 - num7, ref @struct);
		float num9;
		if (vector.HasValue)
		{
			Vector2 valueOrDefault = vector.GetValueOrDefault();
			vector = smethod_3843(double_1 + num6, num8, double_3 + num7, ref @struct);
			if (vector.HasValue)
			{
				Vector2 valueOrDefault2 = vector.GetValueOrDefault();
				num9 = Vector2.Distance(valueOrDefault, valueOrDefault2);
				goto IL_0203;
			}
		}
		num9 = 20f;
		goto IL_0203;
		IL_0203:
		float num10 = num9;
		float num11 = Math.Clamp(num10 * 0.018f, 1f, 12f);
		double num12 = (double)Environment.TickCount64 / 1000.0 * (double)@float;
		@struct.@double = double_4 * 0.5 + 0.2;
		switch (enum38)
		{
		case Enum38.enum38:
		{
			for (int num15 = 3; num15 >= 1; num15--)
			{
				smethod_3844(double_2 + 0.05 + smethod_3847(num12 - (double)num15 * 0.06) * (double_5 - 0.1), @struct.@double, ref @struct);
				smethod_3845(smethod_3840(0.3f / (float)(num15 + 1) * num2), num11 * 0.8f, ref @struct);
			}
			smethod_3844(double_2 + 0.05 + smethod_3847(num12) * (double_5 - 0.1), @struct.@double, ref @struct);
			smethod_3846(smethod_3840(num2), num11, ref @struct);
			break;
		}
		case Enum38.enum38_0:
		{
			float num13 = Math.Clamp(num10 * 0.04f, 1.5f, 40f);
			Struct351 struct3 = default(Struct351);
			for (int i = 0; i < 3; i++)
			{
				struct3.@double = (double)i * Math.PI * 2.0 / 3.0;
				Color4 color = smethod_3840(num2, (float)i / 3f);
				Vector2? vector2 = smethod_3848(num12, ref @struct, ref struct3);
				for (int j = 1; j <= 8; j++)
				{
					Vector2? vector3 = smethod_3848(num12 - (double)j * 0.025, ref @struct, ref struct3);
					if (vector3.HasValue && vector2.HasValue)
					{
						float num14 = 1f - (float)j / 9f;
						@struct.directRenderContext.DrawLine(vector2.Value, vector3.Value, new Color4(color.R, color.G, color.B, 0.4f * num14 * num2), num13 * num14);
					}
					vector2 = vector3;
				}
				vector = smethod_3848(num12, ref @struct, ref struct3);
				if (vector.HasValue)
				{
					Vector2 valueOrDefault3 = vector.GetValueOrDefault();
					if (bool_0)
					{
						@struct.directRenderContext.FillGlow(valueOrDefault3, num13 * 3.5f, new Color4(color.R, color.G, color.B, 0.45f * num2));
					}
					@struct.directRenderContext.FillEllipse(valueOrDefault3, num13, num13, color);
				}
			}
			break;
		}
		}
	}

	internal static void smethod_3842()
	{
		smethod_3837(NotificationState.smethod_4609(StringDecryptor.Decode_2015()), Class818.smethod_3849());
	}

	[CompilerGenerated]
	internal static Vector2? smethod_3843(double P_0, double P_1, double P_2, ref Struct350 P_3)
	{
		if (!P_3.struct214.method_1384(P_0, P_1, P_2, out var x, out var y))
		{
			return null;
		}
		return new Vector2(x, y);
	}

	[CompilerGenerated]
	internal static void smethod_3844(double P_0, double P_1, ref Struct350 P_2)
	{
		int_0 = 0;
		bool_2 = true;
		List<Vector2> list = null;
		for (int i = 0; i < 40; i++)
		{
			double num = (double)i * (Math.PI / 20.0);
			Vector2? vector = smethod_3843(double_1 + Math.Cos(num) * P_1, P_0, double_3 + Math.Sin(num) * P_1, ref P_2);
			if (!vector.HasValue)
			{
				bool_2 = false;
				list = null;
				continue;
			}
			if (list == null)
			{
				if (list_1.Count <= int_0)
				{
					list_1.Add(new List<Vector2>(40));
				}
				list = list_1[int_0++];
				list.Clear();
			}
			list.Add(vector.Value);
		}
	}

	[CompilerGenerated]
	internal static void smethod_3845(Color4 P_0, float P_1, ref Struct350 P_2)
	{
		for (int i = 0; i < int_0; i++)
		{
			P_2.directRenderContext.DrawPolyline(list_1[i], bool_2, P_0, P_1);
		}
	}

	[CompilerGenerated]
	internal static void smethod_3846(Color4 P_0, float P_1, ref Struct350 P_2)
	{
		if (bool_0)
		{
			smethod_3845(new Color4(P_0.R, P_0.G, P_0.B, P_0.A * 0.05f), P_1 * 5f, ref P_2);
			smethod_3845(new Color4(P_0.R, P_0.G, P_0.B, P_0.A * 0.1f), P_1 * 2.5f, ref P_2);
		}
		smethod_3845(P_0, P_1, ref P_2);
	}

	[CompilerGenerated]
	internal static double smethod_3847(double P_0)
	{
		return 0.5 - 0.5 * Math.Cos(P_0 * 2.0);
	}

	[CompilerGenerated]
	internal static Vector2? smethod_3848(double P_0, ref Struct350 P_1, ref Struct351 P_2)
	{
		double num = P_0 * 2.6 + P_2.@double;
		double num2 = double_2 + double_5 * (0.5 + 0.38 * Math.Sin(P_0 * 1.4 + P_2.@double * 1.7));
		return smethod_3843(double_1 + Math.Cos(num) * P_1.@double, num2, double_3 + Math.Sin(num) * P_1.@double, ref P_1);
	}
}
