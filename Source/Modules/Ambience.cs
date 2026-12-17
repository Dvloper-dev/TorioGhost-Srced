using System;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns10;
using ns17;
using ns3;

namespace ns20;

internal sealed class Ambience : Class959
{
	[CompilerGenerated]
	private static readonly Ambience class540 = new Ambience();

	private int @int = 1000;

	private float @float;

	private Timer? timer;

	private uint? nullable_1;

	private bool? nullable_1_0;

	[SpecialName]
	[CompilerGenerated]
	public static Ambience smethod_2419()
	{
		return class540;
	}

	public Ambience()
		: base(StringDecryptor.Decode_1331())
	{
	}

	[SpecialName]
	public int method_1428()
	{
		return @int;
	}

	[SpecialName]
	public float method_1429()
	{
		return @float;
	}

	protected override void method_939()
	{
		method_1430(true);
	}

	protected override void method_940()
	{
		method_1430(false);
	}

	public bool method_1430(bool P_0)
	{
		Class542 @class = Class542.smethod_2427();
		@int = @class.property_262;
		@float = (float)@class.property_263;
		bool num = Class103.smethod_1018(P_0, @int);
		bool flag = Class103.smethod_878(P_0, @float);
		if (P_0)
		{
		}
		method_1431(P_0 && flag && @float > 0f);
		return num || flag;
	}

	private void method_1431(bool P_0)
	{
		if (P_0 && timer == null)
		{
			nullable_1 = Class103.smethod_879();
			nullable_1_0 = null;
			timer = new Timer(delegate
			{
				method_1432();
			}, null, 5000, 5000);
		}
		else if (!P_0 && timer != null)
		{
			timer.Dispose();
			timer = null;
		}
	}

	private void method_1432()
	{
		try
		{
			if (Class905.sproperty_14.method_2281() != 1)
			{
				nullable_1 = Class103.smethod_879();
				return;
			}
			uint? num = Class103.smethod_879();
			if (!num.HasValue || !nullable_1.HasValue)
			{
				nullable_1 = num;
				return;
			}
			uint num2 = num.Value - nullable_1.Value;
			nullable_1 = num;
			bool flag = num2 != 0;
			if (nullable_1_0 != flag)
			{
				nullable_1_0 = flag;
			}
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_3913(), 82, StringDecryptor.Decode_3914());
		}
	}

	public bool method_1433(float P_0)
	{
		@float = (float)Math.Clamp(Math.Round(P_0, 1), 0.0, 1.0);
		if (method_2364())
		{
			return Class103.smethod_878(true, @float);
		}
		return true;
	}

	public bool method_1434(int P_0)
	{
		@int = P_0;
		if (method_2364())
		{
			return Class103.smethod_1018(true, @int);
		}
		return true;
	}

	[CompilerGenerated]
	private void method_1435(object? P_0)
	{
		method_1432();
	}
}
