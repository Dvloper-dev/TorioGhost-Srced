using System.Runtime.InteropServices;

namespace ns3;

public sealed class Class855
{
	internal const int @int = -1;

	internal object @object = new object();

	internal double? nullable_1;

	internal double? nullable_1_0;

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
				ProcessManager.Struct400 @struct = new ProcessManager.Struct400
				{
					@string = string.Empty,
					CardId = string.Empty,
					short_1 = (short)Marshal.SizeOf<ProcessManager.Struct400>()
				};
				if (ProcessManager.smethod_4342(null, -1, ref @struct) && @struct.uint_6 != 0 && @struct.uint_6 <= 240)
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
