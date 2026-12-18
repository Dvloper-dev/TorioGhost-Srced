using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns14;
using ns4;

namespace ns3;

internal static class Class753
{
	internal sealed class Class754
	{
		public int @int;

		public nint nint;

		public ClientCore.Struct34 struct34;

		public bool @bool;

		public bool bool_0;

		public bool bool_1;

		public bool? nullable_1;

		public float @float;

		public float float_0;

		public float float_1;

		public int int_0;

		public long @long;

		public long long_0;

		public long long_1;

		public long long_2;
	}

	[CompilerGenerated]
	internal sealed class Class755
	{
		public CancellationTokenSource cancellationTokenSource;

		internal void method_1959()
		{
			smethod_3611(cancellationTokenSource.Token);
		}
	}

	internal const int @int = 10;

	internal const int int_0 = 30;

	internal const int int_1 = 500;

	internal const int int_2 = 1000;

	internal const int int_3 = 300;

	internal const int int_4 = 20;

	internal const float @float = 0.0001f;

	internal const float float_0 = 0.02f;

	internal const float float_1 = 0.03f;

	internal const float float_2 = 0.05f;

	internal const float float_3 = -0.105f;

	internal const float float_4 = 0f;

	internal const float float_5 = 100f;

	internal const float float_6 = 0.06f;

	internal const float float_7 = 0.25f;

	internal const float float_8 = 1E+09f;

	internal const float float_9 = 0.5f;

	internal const int int_5 = 150;

	internal const float float_10 = MathF.PI;

	internal const float float_11 = MathF.PI / 2f;

	internal static readonly object @object = new object();

	internal static readonly object object_0 = new object();

	internal static CancellationTokenSource? cancellationTokenSource;

	public static bool smethod_3609(bool P_0)
	{
		lock (@object)
		{
			if (P_0 == (Class753.cancellationTokenSource != null))
			{
				return true;
			}
			Class753.cancellationTokenSource?.Cancel();
			Class753.cancellationTokenSource = null;
			if (P_0)
			{
				CancellationTokenSource cancellationTokenSource = (Class753.cancellationTokenSource = new CancellationTokenSource());
				Thread thread = new Thread((ThreadStart)delegate
				{
					smethod_3611(cancellationTokenSource.Token);
				});
				thread.IsBackground = true;
				thread.Name = StringDecryptor.Decode_1893();
				thread.Priority = ThreadPriority.BelowNormal;
				thread.Start();
			}
			else
			{
				ClientCore.smethod_681(false);
			}
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1894(), P_0);
		return true;
	}

	internal static void smethod_3610()
	{
		smethod_3609(NotificationState.smethod_4609(StringDecryptor.Decode_1895()));
	}

	internal static void smethod_3611(CancellationToken P_0)
	{
		Dictionary<nint, Class754> dictionary = new Dictionary<nint, Class754>();
		SortedSet<int> sortedSet = new SortedSet<int>();
		int num = 0;
		int num2 = -1;
		uint num3 = 0u;
		string text = StringDecryptor.Decode_0();
		while (!P_0.IsCancellationRequested)
		{
			int millisecondsTimeout = 500;
			try
			{
				bool num4 = ClientCore.smethod_679();
				_ = ClientCore.smethod_677() != default!;
				if (num4)
				{
					lock (object_0)
					{
						if (P_0.IsCancellationRequested)
						{
							break;
						}
						if (num2 != ClientCore.smethod_675() || num2 < 0)
						{
							num2 = ClientCore.smethod_675();
							dictionary.Clear();
							sortedSet.Clear();
							num = 0;
							for (int i = 0; i < 256; i++)
							{
								ClientCore.smethod_684(i, IntPtr.Zero, default(ClientCore.Struct34), true);
							}
							lock (@object)
							{
								if (!P_0.IsCancellationRequested)
								{
									ClientCore.smethod_681(true);
								}
							}
						}
						smethod_3612(dictionary, sortedSet, ref num, ref num3);
						millisecondsTimeout = ((dictionary.Count > 0) ? 10 : 30);
					}
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_1896(), 110, StringDecryptor.Decode_1277());
			}
			P_0.WaitHandle.WaitOne(millisecondsTimeout);
		}
	}

	internal static void smethod_3612(Dictionary<nint, Class754> P_0, SortedSet<int> P_1, ref int P_2, ref uint P_3)
	{
		long tickCount = Environment.TickCount64;
		ClientCore.Struct35[] array = ClientCore.smethod_683(P_2);
		if (array == null)
		{
			return;
		}
		float num = (float)(Class756.smethod_3615().property_343 * Math.PI / 180.0);
		foreach (Class754 item in new List<Class754>(P_0.Values))
		{
			ClientCore.Struct35 @struct = array[item.@int];
			if (@struct.method_490() != item.nint || @struct.method_496() == item.int_0)
			{
				if (tickCount - item.@long > 1000)
				{
					ClientCore.smethod_684(item.@int, IntPtr.Zero, default(ClientCore.Struct34), true);
					P_0.Remove(item.nint);
					P_1.Add(item.@int);
				}
				continue;
			}
			if (item.@bool && @struct.method_492() < item.float_1 - 0.5f)
			{
				item.@bool = (item.bool_0 = false);
				item.nullable_1 = null;
				item.long_2 = tickCount;
			}
			item.int_0 = @struct.method_496();
			item.@long = tickCount;
			item.float_1 = @struct.method_492();
			smethod_3614(item, num, tickCount);
		}
		foreach (nint item2 in ClientCore.smethod_682(ref P_3))
		{
			if (P_0.ContainsKey(item2))
			{
				continue;
			}
			int num2;
			if (P_1.Count > 0)
			{
				num2 = P_1.Min;
				P_1.Remove(num2);
			}
			else
			{
				if (P_2 >= 256)
				{
					break;
				}
				num2 = P_2++;
			}
			Class754 @class = new Class754
			{
				@int = num2,
				nint = item2,
				@long = tickCount,
				long_0 = tickCount,
				long_2 = tickCount,
				@float = Random.Shared.NextSingle() * 2f * MathF.PI,
				float_0 = ((Random.Shared.Next(2) == 0) ? 1f : (-1f))
			};
			@class.struct34 = new ClientCore.Struct34(0f, 0f, 0f, 0f, 0.05f, 0f, 0.05f, 0.05f, @class.@float);
			P_0[item2] = default!;
			ClientCore.smethod_684(num2, item2, in @class.struct34, true);
		}
	}

	internal static bool? smethod_3613(nint P_0)
	{
		(string, nint)? tuple = ClientCore.smethod_686(P_0);
		if (tuple.HasValue)
		{
			(string, nint) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item2 == IntPtr.Zero)
			{
				return true;
			}
			ClientCore.Class107 @class = ClientCore.smethod_325(valueOrDefault.Item2) ?? ClientCore.smethod_341(valueOrDefault.Item1);
			if (!(@class == null))
			{
				return !@class.method_379() && @class.method_389() == null;
			}
			return null;
		}
		return null;
	}

	internal static void smethod_3614(Class754 P_0, float P_1, long P_2)
	{
		(float, float, float, float, float, float)? tuple = ClientCore.smethod_685(P_0.nint);
		if (!tuple.HasValue)
		{
			return;
		}
		(float, float, float, float, float, float) valueOrDefault = tuple.GetValueOrDefault();
		float num = Math.Abs(valueOrDefault.Item2 - valueOrDefault.Item5);
		if (!(num < 100f))
		{
			return;
		}
		if (num > 0.02f)
		{
			P_0.long_0 = P_2;
		}
		if (!(num < 0.0001f))
		{
			P_0.long_1 = P_2;
		}
		bool flag = !P_0.@bool;
		bool flag2 = (P_0.bool_0 ? (num < 0.03f) : ((P_2 - P_0.long_1 >= ((!flag) ? 20 : 0) && num < 0.0001f) || P_2 - P_0.long_0 > 300));
		bool? nullable_ = P_0.nullable_1;
		if (!nullable_.HasValue)
		{
			P_0.nullable_1 = smethod_3613(P_0.nint);
		}
		bool valueOrDefault2 = P_0.nullable_1 == true;
		float num2 = (valueOrDefault2 ? (-0.105f) : 0f);
		if ((flag && flag2 && P_0.float_1 < 0.5f && P_2 - P_0.long_2 < 150) || (!flag && flag2 == P_0.bool_0 && (!flag2 || valueOrDefault2 == P_0.bool_1)))
		{
			return;
		}
		P_0.@bool = true;
		P_0.bool_0 = flag2;
		P_0.bool_1 = valueOrDefault2;
		float num3 = P_0.float_1;
		float num4 = P_0.struct34.method_486(num3);
		float num5 = P_0.struct34.method_487(num3);
		if (!flag2)
		{
			float num6 = P_1 * P_0.float_0;
			P_0.struct34 = new ClientCore.Struct34(num4 - num6 * num3, num6, -1E+09f, 1E+09f, 0.05f, 0f, 0.05f, 0.05f, P_0.@float);
		}
		else
		{
			float num7 = (valueOrDefault2 ? MathF.PI : (MathF.PI / 2f));
			float num8 = (valueOrDefault2 ? (MathF.PI / 2f) : 0f);
			float num9 = num8 + num7 * MathF.Round((num4 - num8) / num7);
			if (flag)
			{
				P_0.struct34 = new ClientCore.Struct34(num9, 0f, num9, num9, num2, 0f, num2, num2, P_0.@float);
			}
			else
			{
				float num10 = Math.Clamp(Math.Abs(num9 - num4) / Math.Max(P_1, 6f), 0.06f, 0.25f);
				float num11 = (num9 - num4) / num10;
				float num12 = (num2 - num5) / num10;
				P_0.struct34 = new ClientCore.Struct34(num4 - num11 * num3, num11, Math.Min(num4, num9), Math.Max(num4, num9), num5 - num12 * num3, num12, Math.Min(num5, num2), Math.Max(num5, num2), P_0.@float);
			}
		}
		ClientCore.smethod_684(P_0.@int, P_0.nint, in P_0.struct34);
	}
}
