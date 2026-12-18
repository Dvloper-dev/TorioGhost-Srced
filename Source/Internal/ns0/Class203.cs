using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;
using ns6;

namespace ns0;

internal static class Class203
{
	[CompilerGenerated]
	internal sealed class Class204
	{
		public CancellationTokenSource cancellationTokenSource;

		internal Task? method_941()
		{
			return smethod_1246(cancellationTokenSource.Token);
		}
	}

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static readonly object @object = new object();

	internal const double @double = 0.3;

	internal static readonly string[] array = new string[26]
	{
		StringDecryptor.Decode_519(),
		StringDecryptor.Decode_520(),
		StringDecryptor.Decode_521(),
		StringDecryptor.Decode_522(),
		StringDecryptor.Decode_523(),
		StringDecryptor.Decode_524(),
		StringDecryptor.Decode_525(),
		StringDecryptor.Decode_526(),
		StringDecryptor.Decode_527(),
		StringDecryptor.Decode_528(),
		StringDecryptor.Decode_529(),
		StringDecryptor.Decode_530(),
		StringDecryptor.Decode_531(),
		StringDecryptor.Decode_532(),
		StringDecryptor.Decode_533(),
		StringDecryptor.Decode_534(),
		StringDecryptor.Decode_535(),
		StringDecryptor.Decode_536(),
		StringDecryptor.Decode_537(),
		StringDecryptor.Decode_538(),
		StringDecryptor.Decode_539(),
		StringDecryptor.Decode_540(),
		StringDecryptor.Decode_541(),
		StringDecryptor.Decode_542(),
		StringDecryptor.Decode_543(),
		StringDecryptor.Decode_544()
	};

	public static readonly string[] array_0 = new string[5]
	{
		StringDecryptor.Decode_545(),
		StringDecryptor.Decode_546(),
		StringDecryptor.Decode_547(),
		StringDecryptor.Decode_548(),
		StringDecryptor.Decode_549()
	};

	internal const int @int = 0;

	internal const float @float = 0.7f;

	internal const double double_0 = 0.2;

	internal static readonly Vector3 vector3 = Vector3.Normalize(new Vector3(1f, 1f, 0f));

	public static bool smethod_1245(bool P_0)
	{
		lock (@object)
		{
			Class203.cancellationTokenSource?.Cancel();
			Class203.cancellationTokenSource = null;
			if (!P_0)
			{
				ClientCore.smethod_1066(null);
				ClientCore.smethod_481(false);
				return true;
			}
			ClientCore.smethod_653();
			ClientCore.smethod_1052(Class205.smethod_1253().property_30);
			ClientCore.smethod_1049(Class205.smethod_1253().property_31);
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			Class203.cancellationTokenSource = cancellationTokenSource;
			Task.Run(() => smethod_1246(cancellationTokenSource.Token));
			return true;
		}
	}

	internal static async Task smethod_1246(CancellationToken P_0)
	{
		DateTime dateTime = DateTime.MinValue;
		bool flag = false;
		int num = 0;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		DateTime dateTime2 = DateTime.MinValue;
		string text = StringDecryptor.Decode_0();
		try
		{
			while (!P_0.IsCancellationRequested)
			{
				if (!ClientCore.smethod_1058())
				{
					smethod_1250(ref text, StringDecryptor.Decode_3426() + ClientCore.smethod_1054());
					await Task.Delay(500, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3426());
				defaultInterpolatedStringHandler.AppendFormatted(ClientCore.smethod_1054());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3427());
				defaultInterpolatedStringHandler.AppendFormatted(ClientCore.smethod_1051(), StringDecryptor.Decode_447());
				smethod_1250(ref text, defaultInterpolatedStringHandler.ToStringAndClear());
				bool flag5 = WindowManager.sproperty_12.method_2244();
				bool flag6 = ThreadWorker.sproperty_11.method_2210();
				bool flag7 = Class879.smethod_4117(StringDecryptor.Decode_2902());
				string text2 = ClientCore.smethod_656() ?? StringDecryptor.Decode_3428();
				bool property_ = Class205.smethod_1253().property_32;
				bool flag8 = ClientCore.smethod_823() == 0;
				bool flag9 = property_ || (flag5 && !flag6 && flag7 && text2.Contains(StringDecryptor.Decode_578(), StringComparison.OrdinalIgnoreCase));
				DateTime utcNow = DateTime.UtcNow;
				bool flag10 = !flag9 && flag5 && !flag6 && flag7 && smethod_1247(text2);
				int property_2 = Class205.smethod_1253().property_13;
				bool flag11 = property_2 != 0 && flag8 && !flag10;
				bool flag12 = (flag9 || flag10 || flag11) && ClientCore.smethod_1056();
				if (flag12 != flag2 && ClientCore.smethod_481(flag12))
				{
					flag2 = flag12;
				}
				(int, bool)? tuple = ClientCore.smethod_1007(Class953.sproperty_16.method_2350());
				if (tuple.HasValue)
				{
					var (num2, flag13) = tuple.GetValueOrDefault();
					if (flag13 && (!flag || num2 < num))
					{
						dateTime = utcNow;
					}
					flag = flag13;
					num = num2;
				}
				bool flag14 = Class879.smethod_4117(StringDecryptor.Decode_2901());
				double num3 = (flag10 ? 0.2 : 0.3);
				if (flag10 && flag14 && (!flag3 || (utcNow - dateTime).TotalSeconds >= num3))
				{
					dateTime = utcNow;
				}
				flag3 = flag14;
				double num4 = (utcNow - dateTime).TotalSeconds / num3;
				if (dateTime != dateTime2)
				{
					dateTime2 = dateTime;
					flag4 = ClientCore.smethod_589()?.method_794() ?? false;
				}
				bool flag15 = flag8 && flag4 && num4 < 1.0;
				Matrix4x4? matrix4x = null;
				Matrix4x4? matrix4x2 = null;
				if (flag11)
				{
					if (flag9)
					{
						matrix4x = smethod_1251(1f, false);
					}
					if (num4 < 1.0)
					{
						Matrix4x4 matrix4x3 = smethod_1249(property_2, (float)num4);
						Matrix4x4 value;
						if (matrix4x.HasValue)
						{
							Matrix4x4 valueOrDefault = matrix4x.GetValueOrDefault();
							value = valueOrDefault * matrix4x3;
						}
						else
						{
							value = matrix4x3;
						}
						matrix4x = value;
					}
				}
				else if (flag9)
				{
					matrix4x = smethod_1251(1f, !flag8);
					if (flag15)
					{
						matrix4x = matrix4x.Value * smethod_1248((float)num4);
					}
				}
				else if (flag10 && flag15)
				{
					matrix4x = smethod_1248((float)num4, 0.7f);
				}
				ClientCore.smethod_1066(matrix4x, matrix4x2, !flag8);
				await Task.Delay(8, P_0).ConfigureAwait(continueOnCapturedContext: false);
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
			ClientCore.smethod_1066(null);
			ClientCore.smethod_481(false);
		}
	}

	internal static bool smethod_1247(string P_0)
	{
		string text = P_0.ToLowerInvariant();
		if (text.Contains(StringDecryptor.Decode_515()))
		{
			if (!text.Contains(StringDecryptor.Decode_516()))
			{
				return !text.Contains(StringDecryptor.Decode_517());
			}
			return false;
		}
		string[] array = Class203.array;
		foreach (string value in array)
		{
			if (text.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	internal static Matrix4x4 smethod_1248(float P_0, float P_1 = 1f)
	{
		float num = MathF.PI / 180f * P_1;
		float num2 = MathF.Sin(P_0 * P_0 * MathF.PI);
		float num3 = MathF.Sin(MathF.Sqrt(P_0) * MathF.PI);
		return Matrix4x4.CreateRotationX(-80f * num3 * num) * Matrix4x4.CreateRotationZ(-20f * num3 * num) * Matrix4x4.CreateRotationY(-20f * num2 * num);
	}

	internal static Matrix4x4 smethod_1249(int P_0, float P_1)
	{
		float num = MathF.Sin(P_1 * MathF.PI);
		float num2 = MathF.Sin(MathF.Sqrt(P_1) * MathF.PI);
		switch (P_0)
		{
		case 1:
			return Matrix4x4.CreateRotationX(-35f * num2 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationZ(-10f * num2 * (MathF.PI / 180f)) * Matrix4x4.CreateTranslation(0f, 0.04f * num, -0.08f * num);
		case 2:
			return Matrix4x4.CreateRotationX(-30f * num2 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationY(-60f * num2 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationZ(-40f * num * (MathF.PI / 180f));
		case 3:
			return Matrix4x4.CreateRotationX(-10f * num * (MathF.PI / 180f)) * Matrix4x4.CreateTranslation(0f, 0f, -0.25f * num);
		default:
		{
			float num3 = P_1 * P_1 * (3f - 2f * P_1);
			return Matrix4x4.CreateRotationX(-360f * num3 * (MathF.PI / 180f));
		}
		}
	}

	internal static void smethod_1250(ref string P_0, string P_1)
	{
		if (!(P_1 == P_0))
		{
			P_0 = P_1;
		}
	}

	internal static Matrix4x4 smethod_1251(float P_0, bool P_1)
	{
		Class205 @class = Class205.smethod_1253();
		float num = (P_1 ? @class.property_22 : @class.property_14);
		float num2 = (P_1 ? @class.property_23 : @class.property_15);
		float num3 = (P_1 ? @class.property_24 : @class.property_16);
		float num4 = (P_1 ? @class.property_25 : @class.property_17);
		float num5 = (P_1 ? @class.property_26 : @class.property_18);
		float num6 = (P_1 ? @class.property_27 : @class.property_19);
		float num7 = (P_1 ? @class.property_28 : @class.property_20);
		float num8 = (P_1 ? @class.property_29 : @class.property_21);
		return Matrix4x4.CreateScale(1f + (num8 - 1f) * P_0) * Matrix4x4.CreateFromAxisAngle(vector3, num7 * P_0 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationY(num6 * P_0 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationX(num5 * P_0 * (MathF.PI / 180f)) * Matrix4x4.CreateRotationY(num4 * P_0 * (MathF.PI / 180f)) * Matrix4x4.CreateTranslation(num * P_0, num2 * P_0, num3 * P_0);
	}

	internal static void smethod_1252()
	{
		smethod_1245(NotificationState.smethod_4609(StringDecryptor.Decode_518()));
	}
}
