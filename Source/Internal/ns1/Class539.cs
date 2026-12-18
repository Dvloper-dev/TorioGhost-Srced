using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns3;

namespace ns1;

internal static class Class539
{
	internal struct Struct216
	{
		public double @double;

		public double double_0;

		public double double_1;
	}

	internal static readonly LinkedList<Struct216> linkedList_1 = new LinkedList<Struct216>();

	internal static bool @bool = true;

	internal static bool bool_0;

	internal static double @double;

	internal static double double_0;

	internal static double double_1;

	internal static bool bool_1;

	internal static double double_2 = 2.0;

	[SpecialName]
	public static nint smethod_2409()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	public static bool smethod_2410()
	{
		if (@bool)
		{
			return bool_0;
		}
		return false;
	}

	[SpecialName]
	public static void smethod_2411(bool P_0)
	{
		@bool = P_0;
	}

	public static void smethod_2412(bool P_0)
	{
		@bool = P_0;
		if (!@bool)
		{
			smethod_2415();
		}
	}

	public static void smethod_2413()
	{
	}

	public static void smethod_2414()
	{
		if (@bool)
		{
			bool_0 = true;
			lock (linkedList_1)
			{
				linkedList_1.Clear();
			}
			(float, float, float, nint)? tuple = ClientCore.smethod_690();
			if (tuple.HasValue)
			{
				double num = 1.62;
				@double = tuple.Value.Item1;
				double_0 = (double)tuple.Value.Item2 - num + 0.05;
				double_1 = tuple.Value.Item3;
				bool_1 = true;
			}
			else
			{
				bool_1 = false;
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1302(), true);
		}
	}

	public static void smethod_2415()
	{
		bool_0 = false;
		bool_1 = false;
		lock (linkedList_1)
		{
			linkedList_1.Clear();
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1302(), false);
	}

	public static void smethod_2416()
	{
		HashHelper.smethod_2391();
	}

	internal static void smethod_2417()
	{
		if (!@bool || !bool_0)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		double num = 1.62;
		double num2 = tuple.Value.Item1;
		double num3 = (double)tuple.Value.Item2 - num + 0.1;
		double num4 = tuple.Value.Item3;
		lock (linkedList_1)
		{
			if (linkedList_1.Count == 0 || Math.Abs(linkedList_1.First.Value.@double - num2) > 0.03 || Math.Abs(linkedList_1.First.Value.double_0 - num3) > 0.03 || Math.Abs(linkedList_1.First.Value.double_1 - num4) > 0.03)
			{
				linkedList_1.AddFirst(new Struct216
				{
					@double = num2,
					double_0 = num3,
					double_1 = num4
				});
			}
		}
	}

	public static void smethod_2418(DirectRenderContext P_0)
	{
		if (!@bool || !bool_0 || !WindowManager.sproperty_12.method_2244() || GuiOverlayManager.Instance.OverlayShown)
		{
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (!@struct.HasValue)
		{
			return;
		}
		Struct214 proj = @struct.GetValueOrDefault();
		if (bool_1)
		{
			Class528.smethod_2371(P_0, in proj, @double, double_0, double_1);
		}
		Struct216[] array;
		lock (linkedList_1)
		{
			array = linkedList_1.ToArray();
		}
		if (array.Length < 2)
		{
			return;
		}
		Color4 color = new Color4(1f, 1f, 1f, 0.35f);
		Color4 color2 = new Color4(1f, 1f, 1f, 0.95f);
		float num = (float)double_2;
		Vector2? vector = null;
		for (int i = 0; i < array.Length; i++)
		{
			Struct216 struct2 = array[i];
			if (proj.method_1384(struct2.@double, struct2.double_0, struct2.double_1, out var x, out var y))
			{
				Vector2 vector2 = new Vector2(x, y);
				if (vector.HasValue)
				{
					P_0.DrawLine(vector.Value, vector2, color, num + 2.5f);
					P_0.DrawLine(vector.Value, vector2, color2, num);
				}
				vector = vector2;
			}
			else
			{
				vector = null;
			}
		}
	}
}
