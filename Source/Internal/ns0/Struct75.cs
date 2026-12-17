using System.Runtime.CompilerServices;
using ns5;

namespace ns0;

public struct Struct75
{
	public int @int;

	public int int_0;

	public int int_1;

	public int int_2;

	public byte @byte;

	[SpecialName]
	public bool method_792()
	{
		return @int == 0;
	}

	[SpecialName]
	public bool method_793()
	{
		return @byte == 1;
	}

	[SpecialName]
	public bool method_794()
	{
		Class1086.smethod_4852(1834847960L);
		if (method_792())
		{
			if (int_0 == 0 && int_1 == 0)
			{
				return int_2 != 0;
			}
			return true;
		}
		return false;
	}
}
