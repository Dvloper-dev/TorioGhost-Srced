using System;
using System.Runtime.CompilerServices;
using ns0;
using ns3;

namespace ns4;

internal static class Class962
{
	[SpecialName]
	public static bool smethod_4573()
	{
		if (ClientCore.smethod_387())
		{
			return ClientCore.smethod_388();
		}
		return false;
	}

	public static (float Yaw, float Pitch)? smethod_4574()
	{
		if (!smethod_4573())
		{
			return null;
		}
		float? num = ClientCore.smethod_403();
		float? num2 = ClientCore.smethod_405();
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			if (num2.HasValue)
			{
				float valueOrDefault2 = num2.GetValueOrDefault();
				if (float.IsFinite(valueOrDefault) && float.IsFinite(valueOrDefault2))
				{
					return (valueOrDefault, valueOrDefault2);
				}
			}
		}
		return null;
	}

	public static void smethod_4575((float Yaw, float Pitch) view)
	{
		if (smethod_4573())
		{
			ClientCore.smethod_407(view.Yaw);
			ClientCore.smethod_409(view.Pitch);
		}
	}

	public static (float Yaw, float Pitch)? smethod_4576(float P_0, float P_1)
	{
		if (!smethod_4573())
		{
			return null;
		}
		double num = (double)P_0 * Math.PI / 180.0;
		double num2 = (double)P_1 * Math.PI / 180.0;
		double num3 = (0.0 - Math.Sin(num2)) * Math.Cos(num);
		double num4 = 0.0 - Math.Sin(num);
		double num5 = Math.Cos(num2) * Math.Cos(num);
		int num6 = ClientCore.smethod_823();
		(float Yaw, float Pitch) tuple = AimCalculator.smethod_4256(0.0, 0.0, 0.0, num3 * 10.0, num4 * 10.0, num5 * 10.0, num6);
		float item = tuple.Yaw;
		float item2 = tuple.Pitch;
		item2 = ((num6 == 1 || num6 == 2) ? Math.Clamp(item2, 0.05f, 3.0915928f) : Math.Clamp(item2, -1.5393804f, 1.5393804f));
		return (item, item2);
	}
}
