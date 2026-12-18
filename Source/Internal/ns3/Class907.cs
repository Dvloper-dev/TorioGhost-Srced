using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns2;
using ns4;

namespace ns3;

internal static class TimerHelper
{
	[CompilerGenerated]
	internal sealed class Class908
	{
		public CancellationToken cancellationToken;

		internal Task? method_2291()
		{
			return smethod_4211(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class909
	{
		public CancellationToken cancellationToken;

		internal Task? method_2292()
		{
			return smethod_4211(cancellationToken);
		}
	}

	internal const int @int = 150;

	internal const int int_0 = 2;

	internal const float @float = 60f;

	internal const int int_1 = 4;

	internal const int int_2 = 150;

	public const float float_0 = 66f;

	internal static readonly object @object = new object();

	internal static float float_1;

	internal static float float_2;

	internal static long @long;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static string @string = StringDecryptor.Decode_0();

	internal const float float_3 = 3f;

	internal static nint nint;

	internal static readonly bool @bool = false;

	internal static bool bool_0;

	internal static bool bool_1;

	internal const float float_4 = 5f;

	internal const int int_3 = 5;

	internal const long long_0 = 500L;

	internal static int int_4;

	internal static long long_1;

	internal static volatile bool bool_2;

	internal static long long_2;

	public static (float Pitch, float Yaw)? sproperty_15
	{
		get
		{
			if (!smethod_4199())
			{
				return null;
			}
			lock (@object)
			{
				return (float_2, float_1);
			}
		}
	}

	[SpecialName]
	public static bool smethod_4199()
	{
		return Environment.TickCount64 < Interlocked.Read(in @long);
	}

	public static float smethod_4200(float P_0, float P_1)
	{
		if (!smethod_4199())
		{
			return float.MaxValue;
		}
		lock (@object)
		{
			return Math.Max(Math.Abs(AimCalculator.smethod_4269(P_1 - float_1)), Math.Abs(P_0 - float_2));
		}
	}

	public static bool smethod_4201()
	{
		return ClientCore.smethod_937();
	}

	[SpecialName]
	public static string smethod_4202()
	{
		return ClientCore.smethod_933();
	}

	public static bool smethod_4203(float P_0, float P_1)
	{
		bool num = ClientCore.smethod_937();
		string text = ClientCore.smethod_933();
		if (text != @string)
		{
			@string = default!;
		}
		if (!num)
		{
			return false;
		}
		if (!ClientCore.smethod_941(P_0, P_1, 4))
		{
			return false;
		}
		lock (@object)
		{
			float_2 = P_0;
			float_1 = AimCalculator.smethod_4269(P_1);
			Interlocked.Exchange(ref @long, Environment.TickCount64 + 150);
			if (cancellationTokenSource == null)
			{
				cancellationTokenSource = new CancellationTokenSource();
				CancellationToken cancellationToken = cancellationTokenSource.Token;
				Task.Run(() => smethod_4211(cancellationToken));
			}
		}
		return true;
	}

	public static (float Pitch, float Yaw) smethod_4204(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5)
	{
		double num = P_3 - P_0;
		double y = P_4 - P_1;
		double num2 = P_5 - P_2;
		return new ValueTuple<float, float>(item2: (float)(Math.Atan2(0.0 - num, num2) * (180.0 / Math.PI)), item1: Math.Clamp((float)((0.0 - Math.Atan2(y, Math.Sqrt(num * num + num2 * num2))) * (180.0 / Math.PI)), -89.9f, 89.9f));
	}

	public static bool smethod_4205(float P_0, float P_1, float P_2, bool P_3 = false)
	{
		(float, float)? tuple = ((Class733.smethod_3538() || Class726.smethod_3517()) ? ClientCore.smethod_692() : ClientCore.smethod_691());
		if (!tuple.HasValue)
		{
			return false;
		}
		float num;
		float num2;
		lock (@object)
		{
			num = (smethod_4199() ? float_2 : tuple.Value.Item2);
			num2 = (smethod_4199() ? float_1 : tuple.Value.Item1);
		}
		P_2 = Math.Clamp(P_2, 0f, 1f);
		float num3 = AimCalculator.smethod_4269(P_1 - num2);
		float num4 = P_0 - num;
		if (Math.Abs(num3) <= 3f && (P_3 || Math.Abs(num4) <= 3f))
		{
			P_2 = 1f;
		}
		float num5 = AimCalculator.smethod_4269(num2 + num3 * P_2);
		return smethod_4203(P_3 ? tuple.Value.Item2 : Math.Clamp(num + num4 * P_2, -89.9f, 89.9f), num5);
	}

	public static bool smethod_4206(nint P_0, double P_1, double P_2, double P_3)
	{
		if (!@bool)
		{
			return false;
		}
		ClientCore.smethod_578();
		nint num = Class953.sproperty_16.method_2350();
		if (!Class99.smethod_136(P_0, num, out var num2))
		{
			_ = nint;
			nint = P_0;
			return false;
		}
		_ = nint;
		nint = P_0;
		return ClientCore.smethod_574(num2, (float)P_1, (float)P_2, (float)P_3);
	}

	public static void smethod_4207()
	{
		ClientCore.smethod_580();
	}

	public static void smethod_4208()
	{
		Interlocked.Exchange(ref @long, 0L);
		ClientCore.smethod_943();
	}

	[SpecialName]
	public static bool smethod_4209()
	{
		return bool_2;
	}

	[SpecialName]
	public static bool smethod_4210()
	{
		return !bool_0;
	}

	internal static async Task smethod_4211(CancellationToken P_0)
	{
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		nint num3 = IntPtr.Zero;
		int num4 = ClientCore.smethod_823();
		(float Yaw, float Pitch)? tuple = null;
		long num5 = 0L;
		try
		{
			while (!P_0.IsCancellationRequested && smethod_4199())
			{
				if (bool_2)
				{
					int num6 = ClientCore.smethod_823();
					long tickCount = Environment.TickCount64;
					if (num6 != num4)
					{
						num4 = num6;
						if (tuple.HasValue)
						{
							num5 = tickCount + 150;
						}
					}
					if (tickCount < num5 && tuple.HasValue)
					{
						ClientCore.smethod_412(tuple.Value.Yaw, tuple.Value.Pitch);
					}
					else
					{
						(float, float)? tuple2 = ClientCore.smethod_411();
						if (tuple2.HasValue)
						{
							(float, float) valueOrDefault = tuple2.GetValueOrDefault();
							if (float.IsFinite(valueOrDefault.Item1) && float.IsFinite(valueOrDefault.Item2))
							{
								tuple = valueOrDefault;
							}
						}
					}
				}
				nint num7 = Class953.sproperty_16.method_2350();
				if (num == IntPtr.Zero && num7 != IntPtr.Zero && smethod_4214())
				{
					nint num8 = ClientCore.smethod_163(num7);
					nint num9 = ClientCore.smethod_384();
					if (num8 == IntPtr.Zero || (num9 != IntPtr.Zero && num8 != num9))
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 2);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3835());
						defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num7).ToInt64(), StringDecryptor.Decode_447());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3836());
						defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num8).ToInt64(), StringDecryptor.Decode_447());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
						smethod_4213(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					else if (ClientCore.smethod_919(true, num7))
					{
						num = num7;
						num2 = num8;
						ClientCore.bool_47 = true;
						bool_2 = true;
						num3 = smethod_4212(num7);
					}
				}
				if (num != IntPtr.Zero)
				{
					if (Class953.sproperty_16.method_2350() != num || ClientCore.smethod_163(num) != num2)
					{
						smethod_4213(StringDecryptor.Decode_3837());
						break;
					}
					float num10;
					float num11;
					lock (@object)
					{
						num10 = float_2;
						num11 = float_1;
					}
					ClientCore.smethod_846(num, num10, num11);
					if (num3 != IntPtr.Zero)
					{
						float? num12 = ClientCore.smethod_161(num3);
						if (num12.HasValue)
						{
							float valueOrDefault2 = num12.GetValueOrDefault();
							if (float.IsFinite(valueOrDefault2))
							{
								float num13 = valueOrDefault2 + AimCalculator.smethod_4269(num11 - valueOrDefault2);
								ClientCore.smethod_167(num3, num13);
								ClientCore.smethod_167(num3 + 4, num13);
							}
						}
					}
				}
				await Task.Delay(2, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			bool_2 = false;
			if (num != IntPtr.Zero)
			{
				ClientCore.bool_47 = false;
				if (!Class733.smethod_3538())
				{
					ClientCore.smethod_919(false);
				}
			}
			bool flag;
			lock (@object)
			{
				cancellationTokenSource?.Dispose();
				cancellationTokenSource = null;
				flag = smethod_4199() && !P_0.IsCancellationRequested;
				if (flag)
				{
					cancellationTokenSource = new CancellationTokenSource();
					CancellationToken cancellationToken = cancellationTokenSource.Token;
					Task.Run(() => smethod_4211(cancellationToken));
				}
			}
			if (!flag)
			{
				ClientCore.smethod_943();
			}
		}
	}

	internal static nint smethod_4212(nint P_0)
	{
		nint num = Class99.smethod_133(P_0, StringDecryptor.Decode_1881(), 8, false);
		if (num == IntPtr.Zero)
		{
			smethod_4213(StringDecryptor.Decode_3057());
			return IntPtr.Zero;
		}
		float? num2 = ClientCore.smethod_161(num);
		float? num3 = ClientCore.smethod_845(P_0)?.Yaw;
		if (!num2.HasValue || !float.IsFinite(num2.Value) || (num3.HasValue && Math.Abs(AimCalculator.smethod_4269(num2.Value - num3.Value)) > 60f))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3058());
			defaultInterpolatedStringHandler.AppendFormatted(((IntPtr)num).ToInt64(), StringDecryptor.Decode_447());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3059());
			defaultInterpolatedStringHandler.AppendFormatted(num2?.ToString(StringDecryptor.Decode_1048()) ?? StringDecryptor.Decode_490());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3060());
			defaultInterpolatedStringHandler.AppendFormatted(num3?.ToString(StringDecryptor.Decode_1048()) ?? StringDecryptor.Decode_490());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3061());
			smethod_4213(defaultInterpolatedStringHandler.ToStringAndClear());
			return IntPtr.Zero;
		}
		return num;
	}

	internal static void smethod_4213(string P_0)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_2 >= 2000)
		{
			long_2 = tickCount;
		}
	}

	internal static bool smethod_4214()
	{
		if (bool_0)
		{
			return false;
		}
		if (bool_1)
		{
			return true;
		}
		if (Environment.TickCount64 < long_1)
		{
			return false;
		}
		if (!ClientCore.smethod_916() && !ClientCore.smethod_917())
		{
			return false;
		}
		(float, float)? tuple = ClientCore.smethod_691();
		(float, float)? tuple2 = ClientCore.smethod_693();
		if (!tuple.HasValue || !tuple2.HasValue)
		{
			return false;
		}
		float num = Math.Abs(AimCalculator.smethod_4269(tuple2.Value.Item1 - tuple.Value.Item1));
		float num2 = Math.Abs(tuple2.Value.Item2 - tuple.Value.Item2);
		if (num > 5f || num2 > 5f)
		{
			long_1 = Environment.TickCount64 + 500;
			if (++int_4 >= 5)
			{
				bool_0 = true;
			}
			return false;
		}
		bool_1 = true;
		int_4 = 0;
		return true;
	}
}
