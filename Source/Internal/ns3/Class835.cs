using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns15;
using ns4;

namespace ns3;

internal static class Class835
{
	[CompilerGenerated]
	private static class Class836
	{
		public static Action<float> action_1;

		public static Action action;

		public static Action action_0;

		public static Action action_2;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class837
	{
		public static readonly Class837 class837 = new Class837();

		public static Action action;

		internal void method_2051()
		{
			bool_3 = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class838
	{
		public CancellationToken cancellationToken;

		public float @float;

		public Action action;

		public float float_0;

		public float float_1;

		internal async Task? method_2052()
		{
			try
			{
				if (!@bool)
				{
					if (!cancellationToken.IsCancellationRequested)
					{
						smethod_3913(@float);
					}
					action?.Invoke();
					return;
				}
				float num = float_0 * 1000f;
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (true)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						return;
					}
					float num2 = (float)(stopwatch.Elapsed.TotalMilliseconds / (double)num);
					if (num2 >= 1f)
					{
						break;
					}
					smethod_3913(float_1 + (@float - float_1) * smethod_3923(num2));
					await Task.Delay(1, cancellationToken);
				}
				if (!cancellationToken.IsCancellationRequested)
				{
					smethod_3913(@float);
					action?.Invoke();
				}
			}
			finally
			{
				bool_2 = false;
			}
		}
	}

	private const float @float = 0.4f;

	private const float float_0 = 0.5f;

	private static string @string = StringDecryptor.Decode_2030();

	private static bool @bool = true;

	private const float float_1 = 30f;

	private const float float_2 = 5f;

	private static float float_3 = 5f;

	private static float float_4 = 110f;

	private static float float_5 = 30f;

	private static float float_6 = 10f;

	private static float float_7 = 1f;

	private static bool bool_0;

	private static volatile bool bool_1;

	private static volatile bool bool_2;

	private static volatile bool bool_3;

	private static CancellationTokenSource? cancellationTokenSource;

	private static CancellationTokenSource? cancellationTokenSource_0;

	private static float float_8;

	[SpecialName]
	public static bool smethod_3905()
	{
		return bool_1;
	}

	[SpecialName]
	public static float smethod_3906()
	{
		return float_7;
	}

	public static void smethod_3907(string P_0, bool P_1)
	{
		@string = P_0;
		@bool = P_1;
		if (bool_0)
		{
			smethod_3917();
		}
		else
		{
			smethod_3918();
		}
	}

	public static void smethod_3908(string P_0)
	{
		@string = P_0;
		if (bool_0)
		{
			smethod_3917();
		}
		else
		{
			smethod_3918();
		}
	}

	public static void smethod_3909(bool P_0)
	{
		@bool = P_0;
	}

	public static void smethod_3910()
	{
		if (!bool_0)
		{
			bool_0 = true;
			float_5 = 30f;
			cancellationTokenSource = new CancellationTokenSource();
			smethod_3916();
			Class848.smethod_3995(smethod_3915);
		}
	}

	public static void smethod_3911()
	{
		if (bool_0)
		{
			bool_0 = false;
			smethod_3918();
			Class848.smethod_3996();
			cancellationTokenSource_0?.Cancel();
			cancellationTokenSource?.Cancel();
			if (!GuiOverlayManager.Instance.OverlayShown)
			{
				Class103.smethod_637(false);
			}
			smethod_3913(1f);
			smethod_3912();
		}
	}

	private static void smethod_3912()
	{
		bool_1 = false;
		bool_2 = false;
		bool_3 = false;
		float_8 = 0f;
		float_5 = 30f;
	}

	private static void smethod_3913(float P_0)
	{
		float_7 = P_0;
		Class103.smethod_487(P_0);
	}

	private static float smethod_3914(float P_0)
	{
		return Class103.smethod_488(P_0) ?? float_7;
	}

	private static void smethod_3915(float P_0)
	{
		if (bool_1 && bool_3 && !bool_2)
		{
			float num = float_8;
			float value;
			do
			{
				num = float_8;
				value = num + P_0;
			}
			while (Interlocked.CompareExchange(ref float_8, value, num) != num);
		}
	}

	private static void smethod_3916()
	{
		Class848.smethod_3990(new Class847(StringDecryptor.Decode_2025(), @string, smethod_3919, smethod_3920, smethod_3921));
	}

	private static void smethod_3917()
	{
		Class848.smethod_3993(StringDecryptor.Decode_2025());
		smethod_3916();
	}

	private static void smethod_3918()
	{
		Class848.smethod_3993(StringDecryptor.Decode_2025());
	}

	private static void smethod_3919()
	{
		if (!bool_0 || GuiOverlayManager.Instance.OverlayShown || Class896.sproperty_11.method_2210())
		{
			return;
		}
		if (!Class103.smethod_485())
		{
			NotificationManager.ShowNotification(StringDecryptor.Decode_2026(), 2.0);
			return;
		}
		Class946.smethod_4531(true);
		NotificationManager.ShowNotification(StringDecryptor.Decode_2027());
		bool_1 = true;
		Class988.smethod_4625().method_2471(StringDecryptor.Decode_2025(), true);
		bool_3 = false;
		float_8 = 0f;
		Class103.smethod_637(true);
		cancellationTokenSource_0?.Cancel();
		cancellationTokenSource_0 = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource?.Token ?? CancellationToken.None);
		float_5 = 30f;
		smethod_3922(float_7, smethod_3914(float_5), 0.4f, cancellationTokenSource_0.Token, delegate
		{
			bool_3 = true;
		});
	}

	private static void smethod_3920()
	{
		if (!bool_0 || !bool_1)
		{
			return;
		}
		if (GuiOverlayManager.Instance.OverlayShown || Class896.sproperty_11.method_2210())
		{
			smethod_3921();
		}
		else
		{
			if (!bool_3)
			{
				return;
			}
			float num = Interlocked.Exchange(ref float_8, 0f);
			if (!(MathF.Abs(num) < 0.001f))
			{
				float num2 = (((num > 0f) ? (float_5 < 30f) : (float_5 <= 30f)) ? 5f : float_6);
				float num3 = Math.Clamp(float_5 + ((num > 0f) ? num2 : (0f - num2)), float_3, float_4);
				if (num3 != float_5)
				{
					float_5 = num3;
					smethod_3913(smethod_3914(float_5));
				}
			}
		}
	}

	private static void smethod_3921()
	{
		if (bool_0 && bool_1)
		{
			Class946.smethod_4531(false);
			NotificationManager.ShowNotification(StringDecryptor.Decode_2028());
			bool_1 = false;
			Class988.smethod_4625().method_2471(StringDecryptor.Decode_2025(), false);
			bool_3 = false;
			cancellationTokenSource_0?.Cancel();
			cancellationTokenSource_0 = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource?.Token ?? CancellationToken.None);
			if (!GuiOverlayManager.Instance.OverlayShown)
			{
				Class103.smethod_637(false);
			}
			smethod_3922(float_7, 1f, 0.5f, cancellationTokenSource_0.Token);
			float_5 = 30f;
			float_8 = 0f;
		}
	}

	private static Task smethod_3922(float P_0, float P_1, float P_2, CancellationToken P_3, Action? onComplete = null)
	{
		bool_2 = true;
		return Task.Run(async delegate
		{
			try
			{
				if (!@bool)
				{
					if (!P_3.IsCancellationRequested)
					{
						smethod_3913(P_1);
					}
					onComplete?.Invoke();
				}
				else
				{
					float num = P_2 * 1000f;
					Stopwatch stopwatch = Stopwatch.StartNew();
					while (true)
					{
						if (P_3.IsCancellationRequested)
						{
							return;
						}
						float num2 = (float)(stopwatch.Elapsed.TotalMilliseconds / (double)num);
						if (num2 >= 1f)
						{
							break;
						}
						smethod_3913(P_0 + (P_1 - P_0) * smethod_3923(num2));
						await Task.Delay(1, P_3);
					}
					if (!P_3.IsCancellationRequested)
					{
						smethod_3913(P_1);
						onComplete?.Invoke();
					}
				}
			}
			finally
			{
				bool_2 = false;
			}
		}, P_3);
	}

	private static float smethod_3923(float P_0)
	{
		P_0 *= 2f;
		if (P_0 < 1f)
		{
			return 0.5f * P_0 * P_0;
		}
		P_0 -= 1f;
		return -0.5f * (P_0 * (P_0 - 2f) - 1f);
	}

	internal static void smethod_3924()
	{
		smethod_3907(Class975.smethod_4610(StringDecryptor.Decode_2029()), Class839.smethod_3925().property_433);
		if (Class975.smethod_4609(StringDecryptor.Decode_2029()))
		{
			smethod_3910();
		}
		else
		{
			smethod_3911();
		}
	}
}
