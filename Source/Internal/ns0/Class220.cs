using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;
using ns6;

namespace ns0;

internal static class Class220
{
	internal enum Enum9
	{
		enum9,
		enum9_0,
		enum9_1,
		enum9_2
	}

	[CompilerGenerated]
	internal sealed class Class221
	{
		public CancellationToken cancellationToken;

		internal Task? method_958()
		{
			return smethod_1289(cancellationToken);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct90
	{
		public Enum9 enum9;

		public long @long;

		public float @float;

		public float float_0;

		public long long_0;
	}

	internal const long @long = 50L;

	internal const long long_0 = 2000L;

	internal const long long_1 = 800L;

	internal const float @float = 0.03f;

	internal const long long_2 = 1000L;

	internal const int @int = 60;

	internal const int int_0 = 3;

	internal const int int_1 = 150;

	internal const int int_2 = 60;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static bool bool_0;

	internal static bool bool_1 = true;

	internal static double @double = 0.1;

	internal static (double Min, double Max) valueTuple_2 = (Min: 100.0, Max: 300.0);

	internal static (double Min, double Max) valueTuple_2_0 = (Min: 300.0, Max: 800.0);

	[SpecialName]
	public static bool smethod_1283()
	{
		return @bool;
	}

	public static bool smethod_1284(bool P_0)
	{
		Class222 @class = Class222.smethod_1298();
		lock (@object)
		{
			bool_0 = @class.property_40;
			@double = @class.property_41;
			valueTuple_2 = (Min: @class.property_42.method_2637(), Max: @class.property_42.method_2639());
			valueTuple_2_0 = (Min: @class.property_43.method_2637(), Max: @class.property_43.method_2639());
			bool_1 = @class.property_44;
		}
		if (P_0)
		{
			smethod_1285();
		}
		else
		{
			smethod_1286();
		}
		return true;
	}

	public static void smethod_1285()
	{
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
			Class913.smethod_4218(ref cancellationTokenSource);
		}
		ThreadWorker.sproperty_11.method_2219();
		CancellationToken cancellationToken = cancellationTokenSource.Token;
		Task.Run(() => smethod_1289(cancellationToken), cancellationToken);
	}

	public static void smethod_1286()
	{
		lock (@object)
		{
			if (@bool)
			{
				@bool = false;
				try
				{
					cancellationTokenSource?.Cancel();
					cancellationTokenSource?.Dispose();
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_568(), 86, StringDecryptor.Decode_569());
				}
				cancellationTokenSource = null;
			}
		}
	}

	public static void smethod_1287()
	{
		smethod_1286();
	}

	internal static int smethod_1288((double Min, double Max) r)
	{
		return (int)Math.Round(Math.Min(r.Min, r.Max) + Random.Shared.NextDouble() * Math.Abs(r.Max - r.Min));
	}

	internal static async Task smethod_1289(CancellationToken P_0)
	{
		Struct90 @struct = default(Struct90);
		@struct.enum9 = Enum9.enum9;
		@struct.@long = Environment.TickCount64;
		nint num = 0;
		float num2 = 0f;
		@struct.@float = float.NaN;
		@struct.float_0 = float.NaN;
		@struct.long_0 = 0L;
		long num3 = 0L;
		bool flag = false;
		List<ClientCore.Struct28> list = new List<ClientCore.Struct28>();
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
				bool flag3;
				double num4;
				(double, double) r;
				(double, double) r2;
				long tickCount;
				bool flag4;
				if (WindowManager.sproperty_12.method_2244() && !ThreadWorker.sproperty_11.method_2210() && ClientCore.smethod_690().HasValue)
				{
					bool flag2;
					lock (@object)
					{
						flag2 = bool_0;
						flag3 = bool_1;
						num4 = @double;
						r = valueTuple_2;
						r2 = valueTuple_2_0;
					}
					tickCount = Environment.TickCount64;
					Class1002.smethod_4661();
					flag4 = tickCount - num3 >= 50;
					if (flag4)
					{
						num3 = tickCount;
						list = ClientCore.smethod_196();
						Class1002.smethod_4664(list);
					}
					if (smethod_1291())
					{
						goto IL_0290;
					}
					num = 0;
					smethod_1296(Enum9.enum9, ref @struct);
					bool flag5 = !flag2;
					if (!flag5)
					{
						flag5 = !(await smethod_1293(P_0).ConfigureAwait(continueOnCapturedContext: false));
					}
					if (!flag5)
					{
						goto IL_0290;
					}
				}
				goto end_IL_00a9;
				IL_0290:
				switch (@struct.enum9)
				{
				case Enum9.enum9:
				{
					if (flag3)
					{
						int? num5 = smethod_1292();
						if (num5.HasValue)
						{
							int valueOrDefault2 = num5.GetValueOrDefault();
							if (valueOrDefault2 <= 3)
							{
								if (!flag)
								{
									flag = true;
									NotificationManager.ShowNotification(StringDecryptor.Decode_3437());
								}
								break;
							}
						}
					}
					flag = false;
					nint num6 = Class1002.smethod_4669(StringDecryptor.Decode_1815());
					if (num6 != 0)
					{
						num = num6;
						smethod_1297(ref @struct);
						smethod_1296(Enum9.enum9_1, ref @struct);
					}
					else
					{
						await smethod_1294(P_0).ConfigureAwait(continueOnCapturedContext: false);
						smethod_1296(Enum9.enum9_0, ref @struct);
					}
					break;
				}
				case Enum9.enum9_0:
					num = Class1002.smethod_4669(StringDecryptor.Decode_1815());
					if (num != 0)
					{
						smethod_1297(ref @struct);
						smethod_1296(Enum9.enum9_1, ref @struct);
					}
					else if (tickCount - @struct.@long > 2000)
					{
						smethod_1296(Enum9.enum9, ref @struct);
					}
					break;
				case Enum9.enum9_1:
				case Enum9.enum9_2:
				{
					if (!flag4)
					{
						break;
					}
					(float, float, float)? tuple = smethod_1290(list, num);
					if (tuple.HasValue)
					{
						(float, float, float) valueOrDefault = tuple.GetValueOrDefault();
						if (@struct.enum9 == Enum9.enum9_1)
						{
							if (Math.Abs(valueOrDefault.Item2) + Math.Abs(valueOrDefault.Item3) > 0.05f || float.IsNaN(@struct.@float) || Math.Max(@struct.float_0, valueOrDefault.Item1) - Math.Min(@struct.@float, valueOrDefault.Item1) > 0.03f)
							{
								@struct.@float = (@struct.float_0 = valueOrDefault.Item1);
								@struct.long_0 = tickCount;
							}
							else
							{
								@struct.@float = Math.Min(@struct.@float, valueOrDefault.Item1);
								@struct.float_0 = Math.Max(@struct.float_0, valueOrDefault.Item1);
							}
							if (tickCount - @struct.long_0 >= 800)
							{
								num2 = (@struct.@float + @struct.float_0) * 0.5f;
								smethod_1296(Enum9.enum9_2, ref @struct);
							}
						}
						else if (tickCount - @struct.@long < 1000)
						{
							num2 += (valueOrDefault.Item1 - num2) * 0.3f;
						}
						else if ((double)(num2 - valueOrDefault.Item1) >= num4)
						{
							await Task.Delay(smethod_1288(r), P_0).ConfigureAwait(continueOnCapturedContext: false);
							await smethod_1294(P_0).ConfigureAwait(continueOnCapturedContext: false);
							num = 0;
							await Task.Delay(smethod_1288(r2), P_0).ConfigureAwait(continueOnCapturedContext: false);
							smethod_1296(Enum9.enum9, ref @struct);
						}
						else if ((double)valueOrDefault.Item1 > (double)num2 - num4 * 0.5)
						{
							num2 += (valueOrDefault.Item1 - num2) * 0.05f;
						}
					}
					else
					{
						num = 0;
						await Task.Delay(smethod_1288(r2), P_0).ConfigureAwait(continueOnCapturedContext: false);
						smethod_1296(Enum9.enum9, ref @struct);
					}
					break;
				}
				}
				end_IL_00a9:;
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

	internal static (float Y, float Vx, float Vz)? smethod_1290(List<ClientCore.Struct28> actors, nint P_1)
	{
		if (P_1 == 0)
		{
			return null;
		}
		foreach (ClientCore.Struct28 actor in actors)
		{
			if (actor.method_338() == P_1)
			{
				return (actor.method_344(), actor.method_348(), actor.method_352());
			}
		}
		return null;
	}

	internal static bool smethod_1291()
	{
		return Class1001.smethod_4655() == StringDecryptor.Decode_570();
	}

	internal static int? smethod_1292()
	{
		int num = ClientCore.smethod_969();
		if (num >= 0 && num <= 8)
		{
			Struct77[] array = ClientCore.smethod_602();
			if (array != null && num < array.Length)
			{
				int num2 = ClientCore.smethod_239(StringDecryptor.Decode_570());
				if (num2 <= 0)
				{
					return null;
				}
				return num2 - array[num].method_813();
			}
		}
		return null;
	}

	internal static async Task<bool> smethod_1293(CancellationToken P_0)
	{
		int num = Class881.smethod_4125();
		if (num < 0)
		{
			Class881.smethod_4133(StringDecryptor.Decode_2375(), StringDecryptor.Decode_3438());
			return false;
		}
		ClientCore.smethod_630(num);
		try
		{
			await MemoryPool.smethod_4018((num + 1).ToString(), 15, P_0).ConfigureAwait(continueOnCapturedContext: false);
			long num2 = Environment.TickCount64 + 150;
			while (true)
			{
				int num3 = ClientCore.smethod_969();
				if (num3 < 0 || num3 == num || Environment.TickCount64 >= num2)
				{
					break;
				}
				await Task.Delay(5, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			await Task.Delay(60, P_0).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			ClientCore.smethod_630(-1);
		}
		return smethod_1291();
	}

	internal static async Task smethod_1294(CancellationToken P_0)
	{
		string text = Struct359.smethod_3927(StringDecryptor.Decode_85());
		if (string.IsNullOrEmpty(text) || text.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase))
		{
			MemoryPool.smethod_4015(8);
			try
			{
				await Task.Delay(60, P_0).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			finally
			{
				MemoryPool.smethod_4015(16);
			}
		}
		await MemoryPool.smethod_4018(text, 60, P_0).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static void smethod_1295()
	{
		smethod_1284(NotificationState.smethod_4609(StringDecryptor.Decode_571()));
	}

	[CompilerGenerated]
	internal static void smethod_1296(Enum9 P_0, ref Struct90 P_1)
	{
		P_1.enum9 = P_0;
		P_1.@long = Environment.TickCount64;
	}

	[CompilerGenerated]
	internal static void smethod_1297(ref Struct90 P_0)
	{
		P_0.@float = (P_0.float_0 = float.NaN);
		P_0.long_0 = Environment.TickCount64;
	}
}
