using System.Runtime.InteropServices;

namespace ns3;

public sealed class Class855
{
	private const int @int = -1;

	private readonly object @object = new object();

	private double? nullable_1;

	private double? nullable_1_0;

	public double method_2110()
	{
		lock (@object)
		{
			if (nullable_1_0.HasValue)
			{
				return nullable_1_0.Value;
			}
			try
			{
				Class937.Struct400 @struct = new Class937.Struct400
				{
					@string = string.Empty,
					string_0 = string.Empty,
					short_1 = (short)Marshal.SizeOf<Class937.Struct400>()
				};
				if (Class937.smethod_4342(null, -1, ref @struct) && @struct.uint_6 != 0 && @struct.uint_6 <= 240)
				{
					nullable_1 = @struct.uint_6;
					nullable_1_0 = 1.0 / nullable_1.Value;
					return nullable_1_0.Value;
				}
			}
			catch
			{
			}
			nullable_1 = 60.0;
			nullable_1_0 = 1.0 / 60.0;
			return nullable_1_0.Value;
		}
	}

	public double method_2111()
	{
		lock (@object)
		{
			if (!nullable_1.HasValue)
			{
				method_2110();
			}
			return nullable_1 ?? 60.0;
		}
	}
}
