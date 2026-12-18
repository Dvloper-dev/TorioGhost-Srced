using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;
using ns4;

namespace ns2;

internal static class Class733
{
	[CompilerGenerated]
	internal static class Class734
	{
		public static Action action;

		public static Action action_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class735
	{
		public static readonly Class735 class735 = new Class735();

		public static Action action;

		internal void method_1921()
		{
			if (GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
			{
				smethod_3544();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class736
	{
		public CancellationToken cancellationToken;

		public nint nint;

		internal Task? method_1922()
		{
			return smethod_3547(cancellationToken);
		}

		internal Task? method_1923()
		{
			return smethod_3546(nint, cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class737
	{
		public (float Yaw, float Pitch)? nullable_1;

		internal Task? method_1924()
		{
			return smethod_3545(nullable_1);
		}
	}

	internal static volatile bool @bool;

	internal static volatile bool bool_0;

	internal static string @string = StringDecryptor.Decode_55();

	internal static readonly object @object = new object();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static (float Yaw, float Pitch)? nullable_1;

	internal static int @int = -1;

	internal const int int_0 = 1000;

	internal const int int_1 = 150;

	internal const int int_2 = 2;

	internal const float @float = 0.0005f;

	internal static readonly (string Type, int Size)[] array = new(string, int)[1] { (StringDecryptor.Decode_1881(), 8) };

	internal const int int_3 = 2;

	internal const float float_0 = 60f;

	public static (float Yaw, float Pitch)? sproperty_10
	{
		get
		{
			(float, float)? tuple = nullable_1;
			if (!bool_0 || !tuple.HasValue)
			{
				return null;
			}
			return (AimCalculator.smethod_4269(180f - tuple.Value.Item1 * (180f / MathF.PI)), Math.Clamp((0f - tuple.Value.Item2) * (180f / MathF.PI), -90f, 90f));
		}
	}

	[SpecialName]
	public static bool smethod_3537()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3538()
	{
		return bool_0;
	}

	public static void smethod_3539(string P_0)
	{
		@string = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_55() : P_0);
		if (@bool)
		{
			smethod_3542();
		}
	}

	public static void smethod_3540()
	{
		if (!@bool)
		{
			@bool = true;
			smethod_3542();
		}
	}

	public static void smethod_3541()
	{
		@bool = false;
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1882());
		smethod_3544();
	}

	internal static void smethod_3542()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_1882());
		if (@string.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_1882(), @string, smethod_3543, delegate
		{
			if (GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
			{
				smethod_3544();
			}
		}, smethod_3544));
	}

	internal static void smethod_3543()
	{
		lock (@object)
		{
			if (!@bool || bool_0 || GuiOverlayManager.Instance.OverlayShown || ThreadWorker.sproperty_11.method_2210())
			{
				return;
			}
			nint nint = Class953.sproperty_16.method_2350();
			if (nint == IntPtr.Zero)
			{
				return;
			}
			(float, float)? tuple = ClientCore.smethod_411();
			if (ClientCore.smethod_919(true, nint))
			{
				bool_0 = true;
				nullable_1 = ((tuple.HasValue && float.IsFinite(tuple.Value.Item1) && float.IsFinite(tuple.Value.Item2)) ? tuple : (((float, float)?)null));
				int num = ClientCore.smethod_823();
				@int = ((num >= 0 && num <= 2) ? num : (-1));
				ClientCore.smethod_826(StringDecryptor.Decode_1883(), 1);
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1882(), true);
				CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
				Task.Run(() => smethod_3547(cancellationToken));
				Task.Run(() => smethod_3546(nint, cancellationToken));
			}
		}
	}

	internal static void smethod_3544()
	{
		lock (@object)
		{
			if (bool_0)
			{
				bool_0 = false;
				cancellationTokenSource?.Cancel();
				ClientCore.smethod_827(StringDecryptor.Decode_1883());
				if (@int >= 0 && !ClientCore.smethod_828())
				{
					ClientCore.smethod_825((byte)@int);
				}
				@int = -1;
				(float Yaw, float Pitch)? nullable_1 = Class733.nullable_1;
				Class733.nullable_1 = null;
				ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1882(), false);
				Task.Run(() => smethod_3545(nullable_1));
			}
		}
	}

	internal static async Task smethod_3545((float Yaw, float Pitch)? saved)
	{
		try
		{
			if (saved.HasValue)
			{
				long num = Environment.TickCount64 + 150;
				int num2 = 0;
				while (Environment.TickCount64 < num && !bool_0 && num2 < 2)
				{
					ClientCore.smethod_412(saved.Value.Yaw, saved.Value.Pitch);
					await Task.Delay(5).ConfigureAwait(continueOnCapturedContext: false);
					(float, float)? tuple = ClientCore.smethod_411();
					num2 = ((tuple.HasValue && Math.Abs(AimCalculator.smethod_4260(tuple.Value.Item1 - saved.Value.Yaw)) < 0.0005f && Math.Abs(tuple.Value.Item2 - saved.Value.Pitch) < 0.0005f) ? (num2 + 1) : 0);
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			lock (@object)
			{
				if (!bool_0 && !TimerHelper.smethod_4209() && !Class726.smethod_3517())
				{
					ClientCore.smethod_919(false);
				}
			}
		}
	}

	internal static async Task smethod_3546(nint P_0, CancellationToken P_1)
	{
		float? num = ClientCore.smethod_692()?.Yaw;
		List<(nint Addr, float Value)> list = new List<(nint, float)>();
		(string, int)[] array = Class733.array;
		for (int i = 0; i < array.Length; i++)
		{
			(string, int) tuple = array[i];
			string item = tuple.Item1;
			int item2 = tuple.Item2;
			nint num2 = Class99.smethod_133(P_0, item, item2, true);
			if (num2 != IntPtr.Zero)
			{
				float? num3 = ClientCore.smethod_161(num2);
				if (num3.HasValue && float.IsFinite(num3.Value) && (!num.HasValue || !(Math.Abs(AimCalculator.smethod_4269(num3.Value - num.Value)) > 60f)))
				{
					list.Add((num2, num3.Value));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		while (!P_1.IsCancellationRequested && bool_0)
		{
			if (!TimerHelper.smethod_4209())
			{
				foreach (var (num4, num5) in list)
				{
					ClientCore.smethod_167(num4, num5);
					ClientCore.smethod_167(num4 + 4, num5);
				}
			}
			try
			{
				await Task.Delay(2, P_1).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	internal static async Task smethod_3547(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested && bool_0)
		{
			try
			{
				await Task.Delay(1000, P_0).ConfigureAwait(continueOnCapturedContext: false);
				(long, nint, nint, nint, nint)? tuple = ClientCore.smethod_920();
				if (tuple.HasValue)
				{
					_ = tuple.Value.Item1;
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
	}

	internal static void smethod_3548()
	{
		smethod_3539(NotificationState.smethod_4610(StringDecryptor.Decode_1883()));
		if (NotificationState.smethod_4609(StringDecryptor.Decode_1883()))
		{
			smethod_3540();
		}
		else
		{
			smethod_3541();
		}
	}
}
