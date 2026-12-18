using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;
using ns3;
using ns4;

namespace ns19;

internal sealed class AirAccel : BaseModule
{
	[CompilerGenerated]
	internal static readonly AirAccel class303 = new AirAccel();

	internal Class943 class943 = new Class943();

	internal bool @bool;

	internal float @float = 1f;

	internal float float_0 = 1f;

	internal float float_1 = 1f;

	internal int @int = 500;

	[SpecialName]
	[CompilerGenerated]
	public static AirAccel smethod_1582()
	{
		return class303;
	}

	public AirAccel()
		: base(StringDecryptor.Decode_1330(), StringDecryptor.Decode_109())
	{
	}

	protected override void method_939()
	{
		method_1077(true, method_1081(), method_1080());
	}

	protected override void method_940()
	{
		method_1077(false, method_1081());
	}

	public bool method_1077(bool P_0, float P_1, bool P_2 = false, float P_3 = 1f, float P_4 = 1f, int P_5 = 500)
	{
		@float = Math.Clamp(P_1, 1f, 3f);
		@bool = P_2;
		float_0 = Math.Clamp(P_3, 1f, 3f);
		float_1 = Math.Clamp(P_4, 1f, 3f);
		@int = Math.Max(100, P_5);
		if (!P_0)
		{
			method_1079();
			return ClientCore.smethod_222(false, @float);
		}
		if (P_2 && float_0 < float_1)
		{
			ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
			string text = StringDecryptor.Decode_1330();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(float_0, 2));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1188());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(float_1, 2));
			@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
			ClientCore.smethod_222(true, @float);
			method_1079();
			method_1078();
			return true;
		}
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1330(), $"{Math.Round(@float, 2)}");
		method_1079();
		return ClientCore.smethod_222(true, @float);
	}

	internal void method_1078()
	{
		if (@bool && !(float_0 >= float_1))
		{
			class943.method_2330(StringDecryptor.Decode_3904(), float_0, float_1, @int, delegate(double P_0)
			{
				@float = (float)Math.Clamp(P_0, 1.0, 3.0);
				ClientCore.smethod_222(true, @float);
			});
		}
	}

	internal void method_1079()
	{
		class943.method_2333();
	}

	[SpecialName]
	public bool method_1080()
	{
		return @bool;
	}

	public float method_1081()
	{
		return @float;
	}

	[CompilerGenerated]
	internal void method_1082(double P_0)
	{
		@float = (float)Math.Clamp(P_0, 1.0, 3.0);
		ClientCore.smethod_222(true, @float);
	}
}
