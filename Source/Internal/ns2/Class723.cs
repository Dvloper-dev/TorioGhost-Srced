using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns1;
using ns3;

namespace ns2;

internal static class Class723
{
	[CompilerGenerated]
	internal static class Class724
	{
		public static Action<bool> action_1;
	}

	internal static bool @bool = true;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static double @double;

	internal static double double_0;

	internal static double double_1;

	internal static double double_2;

	internal static double double_3;

	internal static double double_4;

	internal static bool bool_2;

	[SpecialName]
	public static nint smethod_3505()
	{
		return HashHelper.smethod_2377();
	}

	[SpecialName]
	public static bool smethod_3506()
	{
		return @bool;
	}

	[SpecialName]
	public static void smethod_3507(bool P_0)
	{
		@bool = P_0;
	}

	public static void smethod_3508(bool P_0)
	{
		@bool = P_0;
		if (!@bool)
		{
			smethod_3511();
		}
	}

	public static void smethod_3509()
	{
	}

	public static void smethod_3510()
	{
		if (@bool)
		{
			bool_0 = true;
			if (!bool_1)
			{
				Class89.smethod_107().method_274(smethod_3513);
				bool_1 = true;
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1301(), true);
		}
	}

	public static void smethod_3511()
	{
		bool_0 = false;
		bool_2 = false;
		if (bool_1)
		{
			Class89.smethod_107().method_275(smethod_3513);
			bool_1 = false;
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_1301(), false);
	}

	public static void smethod_3512()
	{
		HashHelper.smethod_2391();
	}

	internal static void smethod_3513(bool P_0)
	{
		if (!bool_0 || !@bool || !P_0)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (tuple.HasValue)
		{
			double num = 1.62;
			double num2 = tuple.Value.Item1;
			double num3 = (double)tuple.Value.Item2 - num + 0.05;
			double num4 = tuple.Value.Item3;
			if (!bool_2)
			{
				@double = num2;
				double_0 = num3;
				double_1 = num4;
				bool_2 = true;
			}
			double_2 = num2;
			double_3 = num3;
			double_4 = num4;
		}
	}

	internal static void smethod_3514()
	{
		if (@bool && bool_0 && bool_2)
		{
			@double += (double_2 - @double) * 0.5;
			double_0 += (double_3 - double_0) * 0.5;
			double_1 += (double_4 - double_1) * 0.5;
		}
	}

	public static void smethod_3515(DirectRenderContext P_0)
	{
		if (@bool && bool_0 && bool_2 && WindowManager.sproperty_12.method_2244() && !GuiOverlayManager.Instance.OverlayShown)
		{
			Struct214? @struct = Struct214.smethod_2375();
			if (@struct.HasValue)
			{
				Class528.smethod_2371(P_0, @struct.GetValueOrDefault(), @double, double_0, double_1);
			}
		}
	}
}
