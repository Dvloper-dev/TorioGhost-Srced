using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class469
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class470
	{
		public static readonly Class470 class470 = new Class470();

		public static Func<Task?> func_1;

		internal Task? method_1313()
		{
			return smethod_2203(cancellationTokenSource.Token);
		}
	}

	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static bool bool_3;

	internal static bool bool_4;

	internal static bool bool_5;

	internal static readonly bool[] array = new bool[9];

	internal static bool bool_6;

	internal static readonly bool[] array_0 = new bool[9];

	internal static bool bool_7;

	internal static string[] array_1 = Array.Empty<string>();

	internal static bool bool_8;

	internal static string[] array_2 = Array.Empty<string>();

	internal static bool bool_9 = true;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	[SpecialName]
	public static bool smethod_2198()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	public static bool smethod_2199(bool P_0)
	{
		Class471 @class = Class471.smethod_2205();
		lock (@object)
		{
			bool_0 = @class.property_217;
			bool_1 = @class.property_218;
			bool_2 = @class.property_220;
			bool_3 = @class.property_221 != StringDecryptor.Decode_275();
			bool_4 = @class.property_221 == StringDecryptor.Decode_281();
			bool_5 = @class.property_222.method_2643();
			Array.Copy(@class.property_222.method_2645(), array, 9);
			bool_6 = @class.property_223.method_2643();
			Array.Copy(@class.property_223.method_2645(), array_0, 9);
			bool_7 = @class.property_224.method_2651();
			array_1 = @class.property_224.method_2655();
			bool_8 = @class.property_225.method_2651();
			array_2 = @class.property_225.method_2655();
			bool_9 = @class.property_219;
		}
		if (P_0)
		{
			return smethod_2200();
		}
		smethod_2201();
		return true;
	}

	public static bool smethod_2200()
	{
		lock (@object)
		{
			if (@bool)
			{
				return true;
			}
			@bool = true;
		}
		try
		{
			Class874.smethod_4086();
			lock (@object)
			{
				if (bool_3)
				{
					Class894.smethod_4187().method_2201();
					Class891.smethod_4185().method_2189();
				}
			}
			cancellationTokenSource = new CancellationTokenSource();
			task = Task.Run(() => smethod_2203(cancellationTokenSource.Token));
			return true;
		}
		catch (Exception)
		{
			smethod_2201();
			return false;
		}
	}

	public static void smethod_2201()
	{
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			@bool = false;
		}
		cancellationTokenSource?.Cancel();
		task = null;
		cancellationTokenSource = null;
		Class894.smethod_4187().method_2202();
		Class891.smethod_4185().method_2190();
	}

	public static void smethod_2202()
	{
		smethod_2201();
	}

	internal static async Task smethod_2203(CancellationToken P_0)
	{
		bool flag = false;
		bool flag2 = false;
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				bool[] array = new bool[9];
				bool[] array2 = new bool[9];
				bool flag3;
				bool flag4;
				bool flag5;
				bool flag6;
				bool flag7;
				bool flag8;
				bool flag9;
				bool flag10;
				string[] allowedItems;
				bool flag11;
				string[] allowedItems2;
				bool flag12;
				lock (@object)
				{
					flag3 = bool_0;
					flag4 = bool_1;
					flag5 = bool_2;
					flag6 = bool_3;
					flag7 = bool_4;
					flag8 = bool_5;
					flag9 = bool_6;
					flag10 = bool_7;
					allowedItems = array_1;
					flag11 = bool_8;
					allowedItems2 = array_2;
					flag12 = bool_9;
					Array.Copy(Class469.array, array, 9);
					Array.Copy(array_0, array2, 9);
				}
				bool flag13 = Class874.smethod_4077();
				bool flag14 = Class874.smethod_4079();
				bool flag15 = GuiOverlayManager.Instance.OverlayShown || (flag5 && ThreadWorker.sproperty_11.method_2210());
				bool flag16 = Class891.smethod_4185().method_2185();
				string text = ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_839();
				bool flag17 = Class884.smethod_4139(text);
				bool flag18 = ClientCore.smethod_573() && ClientCore.smethod_586() && flag17;
				bool flag19 = flag6 && !flag16 && (flag7 || !text.Contains(StringDecryptor.Decode_578())) && (flag18 || (Class894.smethod_4187().method_2197() && Class894.smethod_4187().method_2198()));
				bool flag20 = WindowManager.sproperty_12.method_2244();
				bool num = Class884.smethod_4138(text);
				bool flag21 = Class884.smethod_4135(flag10, allowedItems);
				bool flag22 = !num && Class884.smethod_4135(flag11, allowedItems2);
				bool flag23 = flag3 && flag20 && !flag15 && !flag19 && flag21;
				if (flag23 && flag8)
				{
					int num2 = ClientCore.smethod_969();
					if (num2 >= 0 && num2 < array.Length && !array[num2])
					{
						flag23 = false;
					}
				}
				bool flag24 = flag4 && flag20 && !flag15 && !flag19 && flag22;
				if (flag24 && flag9)
				{
					int num3 = ClientCore.smethod_969();
					if (num3 >= 0 && num3 < array2.Length && !array2[num3])
					{
						flag24 = false;
					}
				}
				if (flag23 && flag13 && !flag)
				{
					await Task.Delay(25, P_0);
					MemoryPool.smethod_4015(4);
					await Task.Delay(20, P_0);
					MemoryPool.smethod_4015(2);
					await Task.Delay(20, P_0);
					if (!Class874.smethod_4077())
					{
						MemoryPool.smethod_4015(4);
					}
				}
				if (!(flag24 && flag14) || flag2)
				{
					goto IL_06e5;
				}
				bool flag25 = Class884.smethod_4137(text);
				if (!(flag12 && flag25))
				{
					await Task.Delay(25, P_0);
					MemoryPool.smethod_4015(16);
					await Task.Delay(20, P_0);
					MemoryPool.smethod_4015(8);
					await Task.Delay(20, P_0);
					if (!Class874.smethod_4079())
					{
						MemoryPool.smethod_4015(16);
					}
					goto IL_06e5;
				}
				await Task.Delay(20, P_0);
				MemoryPool.smethod_4015(16);
				await Task.Delay(25, P_0);
				MemoryPool.smethod_4015(8);
				while (Class874.smethod_4079() && !P_0.IsCancellationRequested)
				{
					await Task.Delay(10, P_0);
				}
				MemoryPool.smethod_4015(16);
				flag2 = false;
				goto end_IL_005d;
				IL_06e5:
				flag = flag13;
				flag2 = flag14;
				await Task.Delay(5, P_0);
				end_IL_005d:;
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch
			{
				await Task.Delay(10, P_0);
			}
		}
	}

	internal static void smethod_2204()
	{
		smethod_2199(NotificationState.smethod_4609(StringDecryptor.Decode_266()));
	}
}
