using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ns3;

public static class ConversionHelper
{
	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static bool bool_4;

	internal static bool bool_5;

	internal static bool bool_6;

	internal static bool bool_7;

	internal static bool bool_8;

	internal static double @double;

	internal static double double_0;

	internal static double double_1;

	public static void smethod_3931()
	{
		lock (@object)
		{
			@bool = false;
			bool_0 = false;
			bool_1 = false;
			bool_2 = false;
			bool_3 = false;
			bool_4 = false;
			bool_5 = false;
			bool_6 = false;
			bool_7 = false;
			bool_8 = false;
			@double = 0.0;
			double_0 = 0.0;
			double_1 = 0.0;
		}
	}

	public static bool smethod_3932()
	{
		lock (@object)
		{
			if (bool_0)
			{
				return false;
			}
			@bool = true;
			return true;
		}
	}

	public static void smethod_3933(bool P_0)
	{
		lock (@object)
		{
			@bool = P_0;
		}
	}

	[SpecialName]
	internal static bool smethod_3934()
	{
		if (!@bool && !bool_4)
		{
			return bool_5;
		}
		return true;
	}

	public static bool smethod_3935()
	{
		lock (@object)
		{
			return bool_0;
		}
	}

	public static bool smethod_3936()
	{
		lock (@object)
		{
			if (smethod_3934())
			{
				return false;
			}
			bool_0 = true;
			return true;
		}
	}

	public static void smethod_3937(bool P_0)
	{
		lock (@object)
		{
			bool_0 = P_0;
		}
	}

	public static bool smethod_3938()
	{
		lock (@object)
		{
			return smethod_3934();
		}
	}

	public static void smethod_3939(bool P_0)
	{
		lock (@object)
		{
			bool_1 = P_0;
			if (!P_0)
			{
				bool_2 = false;
				bool_3 = false;
			}
		}
	}

	public static void smethod_3940(bool P_0, bool P_1)
	{
		lock (@object)
		{
			if (P_0)
			{
				bool_4 = P_1;
			}
			else
			{
				bool_5 = P_1;
			}
		}
	}

	public static void smethod_3941(bool P_0, bool P_1)
	{
		lock (@object)
		{
			if (P_0)
			{
				bool_2 = P_1;
			}
			else
			{
				bool_3 = P_1;
			}
			bool_1 = bool_2 || bool_3;
		}
	}

	public static void smethod_3942(bool P_0)
	{
		lock (@object)
		{
			bool_6 = P_0;
		}
	}

	public static bool smethod_3943()
	{
		lock (@object)
		{
			return bool_1 || bool_2 || bool_3 || bool_6;
		}
	}

	public static bool smethod_3944()
	{
		lock (@object)
		{
			return bool_1 || bool_2 || bool_3;
		}
	}

	public static bool smethod_3945()
	{
		lock (@object)
		{
			return bool_2;
		}
	}

	public static bool smethod_3946()
	{
		lock (@object)
		{
			return bool_4;
		}
	}

	public static bool smethod_3947()
	{
		lock (@object)
		{
			return bool_6;
		}
	}

	public static bool smethod_3948(double P_0 = 20.0)
	{
		lock (@object)
		{
			return (smethod_3956() - @double) * 1000.0 < P_0;
		}
	}

	public static void smethod_3949()
	{
		lock (@object)
		{
			@double = smethod_3956();
		}
	}

	public static void smethod_3950(bool P_0)
	{
		lock (@object)
		{
			double num = (@double = smethod_3956());
			if (P_0)
			{
				double_0 = default!;
			}
			else
			{
				double_1 = default!;
			}
		}
	}

	public static bool smethod_3951(double P_0 = 20.0)
	{
		lock (@object)
		{
			return (smethod_3956() - double_0) * 1000.0 < P_0;
		}
	}

	public static void smethod_3952(bool P_0)
	{
		lock (@object)
		{
			bool_7 = P_0;
		}
	}

	public static bool smethod_3953()
	{
		lock (@object)
		{
			return bool_7;
		}
	}

	public static void smethod_3954(bool P_0)
	{
		lock (@object)
		{
			bool_8 = P_0;
		}
	}

	public static bool smethod_3955()
	{
		lock (@object)
		{
			return bool_8;
		}
	}

	internal static double smethod_3956()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}
}
