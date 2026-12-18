using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;
using ns5;

namespace ns0;

public class Class177 : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class178
	{
		public static readonly Class178 class178 = new Class178();

		public static Func<Class194, (Class194 Sig, byte?[] Parsed)> func_2;

		public static Func<(nint Address, float Value), long> func_2_0;

		public static Func<byte?, byte> func_2_1;

		public static Func<string, bool> func_2_2;

		internal (Class194 Sig, byte?[] Parsed) method_892(Class194 P_0)
		{
			Class1068.smethod_4811(1220651678L);
			return (Sig: P_0, Parsed: smethod_1212(P_0.method_930()));
		}

		internal long method_893((nint Address, float Value) x)
		{
			return ((IntPtr)x.Address).ToInt64();
		}

		internal byte method_894(byte? P_0)
		{
			return P_0.Value;
		}

		internal bool method_895(string P_0)
		{
			return P_0 != StringDecryptor.Decode_488();
		}
	}

	[CompilerGenerated]
	internal sealed class Class179
	{
		public Class177 class177;

		public List<Class194> list_1;

		public CancellationToken cancellationToken;

		public int @int;

		public int int_0;

		public ResourceRegistry class175;

		public Action<string> action_1;

		internal Task<(ResourceRegistry fullMemResults, List<nint> fbAddresses, List<byte> fbOriginals)>? method_896()
		{
			Class1058.smethod_4786(2025459189L);
			return class177.method_873(list_1, cancellationToken, delegate(string P_0)
			{
				Class1071.smethod_4817(1354047383L);
				int num = Interlocked.Increment(ref @int);
				class177.eventHandler_1?.Invoke(class177, new Class176(P_0, num, int_0));
			});
		}

		internal void method_897(string P_0)
		{
			Class1071.smethod_4817(1354047383L);
			int num = Interlocked.Increment(ref @int);
			class177.eventHandler_1?.Invoke(class177, new Class176(P_0, num, int_0));
		}

		internal void method_898()
		{
			Class1059.smethod_4790(1920249555L);
			Class910.smethod_4216(class177.method_882);
		}

		internal async Task method_899((string, Func<(string, nint[])>) P_0)
		{
			Class180 @class = new Class180();
			string text;
			(text, @class.func_1) = P_0;
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				var (text2, array) = await Task.Run((Func<(string, nint[])>)@class.method_900, cancellationToken);
				if (array == null || array.Length == 0)
				{
					return;
				}
				lock (class175)
				{
					class175.method_859(text2, array[0]);
					if (array.Length > 1)
					{
						for (int i = 0; i < array.Length; i++)
						{
							ResourceRegistry obj = class175;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler.AppendFormatted(text2);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_74());
							defaultInterpolatedStringHandler.AppendFormatted(i);
							obj.method_859(defaultInterpolatedStringHandler.ToStringAndClear(), array[i]);
						}
					}
				}
				smethod_1213(text2, array[0]);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
			}
			finally
			{
				int num = Interlocked.Increment(ref @int);
				class177.eventHandler_1?.Invoke(class177, new Class176(text, num, int_0));
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class180
	{
		public Func<(string, nint[])> func_1;

		internal (string, nint[]) method_900()
		{
			return Class910.smethod_4215(func_1);
		}
	}

	[CompilerGenerated]
	internal sealed class Class181
	{
		public Class177 class177;

		public ArrayPool<byte> arrayPool_1;

		public Channel<(long RegBase, byte[] Data, int Length)> channel_1;

		public CancellationToken cancellationToken;

		public byte?[] array;

		public int @int;

		public ConcurrentBag<(nint Address, float Value)> concurrentBag_1;

		public Action<string> action_1;

		public int int_0;

		public IReadOnlyList<Class194> iReadOnlyList_1;

		public CancellationTokenSource cancellationTokenSource;

		public (Class194 Sig, byte?[] Parsed)[] array_0;

		public ConcurrentDictionary<string, nint> concurrentDictionary_2;

		public Action action;

		internal void method_901()
		{
			if (false)
			{
				_ = 317724132;
			}
			try
			{
				nuint num = (nuint)Marshal.SizeOf<ProcessManager.Struct406>();
				nint num2 = IntPtr.Zero;
				ProcessManager.Struct406 @struct;
				while (!cancellationToken.IsCancellationRequested && ProcessManager.smethod_4374(class177.nint, num2, out @struct, num) != 0)
				{
					long num3 = ((IntPtr)@struct.nint).ToInt64();
					long num4 = (long)@struct.nuint;
					bool flag = @struct.uint_0 == 4096 && (@struct.uint_1 == 4 || @struct.uint_1 == 64) && (@struct.uint_1 & 0x100) == 0;
					bool flag2 = false;
					long num5 = 0L;
					while (flag && num5 < num4 && !flag2)
					{
						long num6 = Math.Min(4194304L, num4 - num5);
						byte[] array = arrayPool_1.Rent((int)num6);
						if (ProcessManager.smethod_4366(class177.nint, (nint)(num3 + num5), array, (nuint)num6, out var num7) && num7 != 0)
						{
							int item = (int)num7;
							try
							{
								channel_1.Writer.WriteAsync((num3 + num5, array, item), cancellationToken).AsTask().GetAwaiter()
									.GetResult();
							}
							catch (OperationCanceledException)
							{
								arrayPool_1.Return(array);
								flag2 = true;
							}
						}
						else
						{
							arrayPool_1.Return(array);
						}
						num5 += 4190208;
					}
					if (!flag2)
					{
						long num8 = num3 + num4;
						if (num8 > 0 && num8 < long.MaxValue)
						{
							num2 = (nint)num8;
							if ((ulong)(nuint)num2 >= 140737488289792uL)
							{
								break;
							}
							continue;
						}
						break;
					}
					break;
				}
			}
			catch (OperationCanceledException)
			{
			}
			finally
			{
				channel_1.Writer.TryComplete();
			}
		}

		internal Task method_902(int P_0)
		{
			Action obj = delegate
			{
				if (false)
				{
					_ = 44735514;
				}
				try
				{
					foreach (var (num, array, num2) in smethod_1205(channel_1.Reader, cancellationToken))
					{
						try
						{
							if (cancellationToken.IsCancellationRequested)
							{
								break;
							}
							if (this.array.Length != 0 && Interlocked.CompareExchange(ref @int, 0, 0) == 0)
							{
								int num3 = 0;
								int num4 = 0;
								while ((num4 = smethod_1207(array, num2, this.array, num4)) >= 0)
								{
									nint num5 = (nint)(num + num4);
									if (class177.method_874(num5, out var num6) && num6 >= 0f && num6 <= 10f)
									{
										concurrentBag_1.Add((num5, num6));
										num3++;
									}
									num4 += 4;
								}
								if (num3 >= 5 && Interlocked.Exchange(ref @int, 1) == 0)
								{
									action_1?.Invoke(smethod_1220(new byte[10] { 76, 126, 96, 97, 76, 125, 121, 118, 122, 103 }, 10));
									smethod_1206(ref @int, ref int_0, iReadOnlyList_1.Count, cancellationTokenSource);
								}
							}
							(Class194, byte?[])[] array2 = array_0;
							for (int i = 0; i < array2.Length; i++)
							{
								(Class194, byte?[]) tuple2 = array2[i];
								if (!concurrentDictionary_2.ContainsKey(tuple2.Item1.method_927()))
								{
									int num7 = smethod_1207(array, num2, tuple2.Item2);
									if (num7 >= 0)
									{
										nint value = (nint)(num + num7 + tuple2.Item1.method_929());
										if (concurrentDictionary_2.TryAdd(tuple2.Item1.method_927(), value))
										{
											action_1?.Invoke(tuple2.Item1.method_927());
											if (concurrentDictionary_2.Count >= iReadOnlyList_1.Count && Interlocked.Exchange(ref int_0, 1) == 0)
											{
												smethod_1206(ref @int, ref int_0, iReadOnlyList_1.Count, cancellationTokenSource);
											}
										}
									}
								}
							}
						}
						finally
						{
							arrayPool_1.Return(array);
						}
					}
				}
				catch (OperationCanceledException)
				{
				}
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_1220(new byte[10] { 54, 12, 22, 12, 9, 56, 59, 10, 11, 5 }, 98));
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			return Class910.smethod_4217(obj, defaultInterpolatedStringHandler.ToStringAndClear());
		}

		internal void method_903()
		{
			if (false)
			{
				_ = 44735514;
			}
			try
			{
				foreach (var (num, array, num2) in smethod_1205(channel_1.Reader, cancellationToken))
				{
					try
					{
						if (cancellationToken.IsCancellationRequested)
						{
							break;
						}
						if (this.array.Length != 0 && Interlocked.CompareExchange(ref @int, 0, 0) == 0)
						{
							int num3 = 0;
							int num4 = 0;
							while ((num4 = smethod_1207(array, num2, this.array, num4)) >= 0)
							{
								nint num5 = (nint)(num + num4);
								if (class177.method_874(num5, out var num6) && num6 >= 0f && num6 <= 10f)
								{
									concurrentBag_1.Add((num5, num6));
									num3++;
								}
								num4 += 4;
							}
							if (num3 >= 5 && Interlocked.Exchange(ref @int, 1) == 0)
							{
								action_1?.Invoke(smethod_1220(new byte[10] { 76, 126, 96, 97, 76, 125, 121, 118, 122, 103 }, 10));
								smethod_1206(ref @int, ref int_0, iReadOnlyList_1.Count, cancellationTokenSource);
							}
						}
						(Class194, byte?[])[] array2 = array_0;
						for (int i = 0; i < array2.Length; i++)
						{
							(Class194, byte?[]) tuple2 = array2[i];
							if (concurrentDictionary_2.ContainsKey(tuple2.Item1.method_927()))
							{
								continue;
							}
							int num7 = smethod_1207(array, num2, tuple2.Item2);
							if (num7 < 0)
							{
								continue;
							}
							nint value = (nint)(num + num7 + tuple2.Item1.method_929());
							if (concurrentDictionary_2.TryAdd(tuple2.Item1.method_927(), value))
							{
								action_1?.Invoke(tuple2.Item1.method_927());
								if (concurrentDictionary_2.Count >= iReadOnlyList_1.Count && Interlocked.Exchange(ref int_0, 1) == 0)
								{
									smethod_1206(ref @int, ref int_0, iReadOnlyList_1.Count, cancellationTokenSource);
								}
							}
						}
					}
					finally
					{
						arrayPool_1.Return(array);
					}
				}
			}
			catch (OperationCanceledException)
			{
			}
		}

		internal static string smethod_1220(byte[] P_0, byte P_1)
		{
			for (int i = 0; i < P_0.Length; i++)
			{
				P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
			}
			return Encoding.UTF8.GetString(P_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class182
	{
		public Class194 class194;

		public Class177 class177;

		internal int method_904(byte[] P_0, int P_1)
		{
			int num;
			return Class201.smethod_1240(class194.method_927(), class177.@string, P_0, P_1, 0, out num);
		}
	}

	[CompilerGenerated]
	internal sealed class Class183
	{
		public SettingValue class195;

		public Class177 class177;

		internal nint method_905()
		{
			if (!class195.method_934(class177.@string, out string text))
			{
				return IntPtr.Zero;
			}
			return class177.method_876(new Class194(class195.method_931(), text, class195.method_932()));
		}
	}

	[CompilerGenerated]
	internal sealed class Class184
	{
		public byte?[] array;

		internal int method_906(byte[] P_0, int P_1)
		{
			return smethod_1207(P_0, P_1, array);
		}
	}

	[CompilerGenerated]
	internal sealed class Class185
	{
		public List<(string, Func<(string, nint[])>, Enum7)> list_1;

		public Class177 class177;

		public Lazy<nint> lazy_1;

		public Lazy<nint> lazy_1_0;

		public Lazy<nint> lazy_1_1;

		internal void method_907(SettingValue P_0, string? display = null, bool P_2 = false)
		{
			Class1055.smethod_4778(898177039L);
			Class186 @class = new Class186
			{
				class185 = this,
				class195 = P_0,
				@bool = P_2
			};
			list_1.Add((display ?? @class.class195.method_931(), @class.method_916, Enum7.enum7));
		}

		internal (string, nint[]) method_908()
		{
			Class1071.smethod_4817(1502437282L);
			return (ClassRegistry.class195_28.method_931(), new nint[1] { class177.method_880(ClassRegistry.class195_28, lazy_1, ClassRegistry.class195_54.method_931(), 128, 148) });
		}

		internal (string, nint[]) method_909()
		{
			return (ClassRegistry.class194.method_927(), new nint[1] { class177.method_876(ClassRegistry.class194) });
		}

		internal (string, nint[]) method_910()
		{
			Class1066.smethod_4805(2040895726L);
			if (!ClassRegistry.class196.method_938(class177.@string, out string[] array))
			{
				return (ClassRegistry.class196.method_935(), new nint[1] { IntPtr.Zero });
			}
			List<nint> list = new List<nint>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				list.Add(class177.method_876(new Class194(ClassRegistry.class196.method_935(), text, ClassRegistry.class196.method_936())));
			}
			return (ClassRegistry.class196.method_935(), list.ToArray());
		}

		internal (string, nint[]) method_911()
		{
			if (false)
			{
				_ = 1078046101;
			}
			Class1082.smethod_4842(1061327800L);
			return (ClassRegistry.class195_44.method_931(), new nint[1] { class177.method_880(ClassRegistry.class195_44, lazy_1_0, ClassRegistry.class195_51.method_931(), 14) });
		}

		internal (string, nint[]) method_912()
		{
			return (ClassRegistry.class195_51.method_931(), new nint[1] { lazy_1_0.Value });
		}

		internal (string, nint[]) method_913()
		{
			Class1062.smethod_4795(1605690620L);
			return (ClassRegistry.class195_54.method_931(), new nint[1] { lazy_1.Value });
		}

		internal (string, nint[]) method_914()
		{
			if (false)
			{
				_ = 429150218;
			}
			return (ClassRegistry.class195_56.method_931(), new nint[1] { lazy_1_1.Value });
		}

		internal (string, nint[]) method_915()
		{
			Class1088.smethod_4855(729392910L);
			return (ClassRegistry.class195_57.method_931(), new nint[1] { class177.method_880(ClassRegistry.class195_57, lazy_1_1, ClassRegistry.class195_56.method_931(), 75) });
		}
	}

	[CompilerGenerated]
	internal sealed class Class186
	{
		public SettingValue class195;

		public bool @bool;

		public Class185 class185;

		internal (string, nint[]) method_916()
		{
			return class185.class177.method_878(class195, @bool);
		}
	}

	[CompilerGenerated]
	internal sealed class Class187
	{
		public SettingValue class195;

		public Class185 class185;

		internal (string, nint[]) method_917()
		{
			if (false)
			{
				_ = 1255653794;
			}
			if (!class195.method_934(class185.class177.@string, out string text))
			{
				return (class195.method_931(), new nint[1] { IntPtr.Zero });
			}
			List<nint> list = class185.class177.method_884(smethod_1212(text), 8, class195.method_931());
			nint num = ((list.Count == 1) ? list[0] : IntPtr.Zero);
			class185.class177.method_877(class195.method_931(), num, smethod_1212(text).Length);
			return (class195.method_931(), new nint[1] { num });
		}
	}

	[CompilerGenerated]
	internal sealed class Class188
	{
		public byte?[] array;

		public nint nint;

		internal bool method_918(byte[] P_0, int P_1, nint P_2)
		{
			if (false)
			{
				_ = 890314502;
			}
			int num = smethod_1207(P_0, P_1, array);
			if (num < 0)
			{
				return false;
			}
			nint = P_2 + num;
			return true;
		}
	}

	[CompilerGenerated]
	internal sealed class Class189
	{
		public string @string;

		public nint nint;

		internal bool method_919(byte[] P_0, int P_1, nint P_2)
		{
			Class1074.smethod_4823(2129830952L);
			int num2;
			int num = Class201.smethod_1240(@string, StringDecryptor.Decode_503(), P_0, P_1, 0, out num2);
			if (num < 0)
			{
				return false;
			}
			nint = P_2 + num + num2;
			return true;
		}
	}

	[CompilerGenerated]
	internal sealed class Class190
	{
		public nint[] array;

		public byte?[][] array_0;

		public int @int;

		internal bool method_920(byte[] P_0, int P_1, nint P_2)
		{
			Class1063.smethod_4798(1904797676L);
			for (int i = 0; i < array_0.Length; i++)
			{
				if (array[i] == IntPtr.Zero)
				{
					int num = smethod_1207(P_0, P_1, array_0[i]);
					if (num >= 0)
					{
						array[i] = P_2 + num;
						@int--;
					}
				}
			}
			return @int == 0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class191
	{
		public Class177 class177;

		public Class194 class194;

		public CancellationToken cancellationToken;

		internal nint method_921()
		{
			if (false)
			{
				_ = 973687796;
			}
			Class1089.smethod_4858(217620630L);
			return class177.method_890(class194, cancellationToken);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct79 : IAsyncStateMachine
	{
		public int @int;

		public AsyncTaskMethodBuilder<ResourceRegistry> asyncTaskMethodBuilder_1;

		public Class177 class177;

		public CancellationToken cancellationToken;

		internal Class179 class179;

		internal List<(string, Func<(string, nint[])>)> list_1;

		internal bool @bool;

		internal Task<(ResourceRegistry fullMemResults, List<nint> fbAddresses, List<byte> fbOriginals)> task_1;

		internal TaskAwaiter taskAwaiter;

		internal TaskAwaiter<(ResourceRegistry fullMemResults, List<nint> fbAddresses, List<byte> fbOriginals)> taskAwaiter_1;

		internal void MoveNext()
		{
			int num = @int;
			Class177 @class = class177;
			ResourceRegistry result;
			try
			{
				TaskAwaiter awaiter;
				List<Task> tasks = default(List<Task>);
				switch (num)
				{
				default:
					class179 = new Class179();
					class179.class177 = class177;
					class179.cancellationToken = cancellationToken;
					class179.class175 = new ResourceRegistry();
					if (@class.method_886())
					{
						list_1 = smethod_1208(@class.method_888()).moduleOnly;
						@bool = Class14.smethod_54(@class.@string) >= Enum0.enum0_2;
						class179.list_1 = ((@class.@string == null) ? new List<Class194>() : @class.method_875(@class.@string));
						class179.int_0 = list_1.Count + class179.list_1.Count + 1;
						class179.@int = 0;
						@class.eventHandler_1?.Invoke(@class, new Class176(smethod_1221(new byte[8] { 74, 110, 122, 110, 105, 119, 113, 71 }, 25), 0, class179.int_0));
						awaiter = Task.Delay(150, class179.cancellationToken).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (@int = 0);
							taskAwaiter = awaiter;
							asyncTaskMethodBuilder_1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01c4;
					}
					result = class179.class175;
					goto end_IL_000e;
				case 0:
					awaiter = taskAwaiter;
					taskAwaiter = default(TaskAwaiter);
					num = (@int = -1);
					goto IL_01c4;
				case 1:
					awaiter = taskAwaiter;
					taskAwaiter = default(TaskAwaiter);
					num = (@int = -1);
					goto IL_0264;
				case 2:
					try
					{
						if (num != 2)
						{
							awaiter = Task.WhenAll(tasks).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (@int = 2);
								taskAwaiter = awaiter;
								asyncTaskMethodBuilder_1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = taskAwaiter;
							taskAwaiter = default(TaskAwaiter);
							num = (@int = -1);
						}
						awaiter.GetResult();
					}
					finally
					{
						if (num < 0)
						{
							@class.method_883();
							Class955.smethod_4554(smethod_1221(new byte[23]
							{
								56, 57, 51, 45, 53, 63, 123, 47, 51, 63,
								47, 19, 9, 13, 23, 68, 1, 20, 8, 24,
								25, 15, 15
							}, 85));
						}
					}
					break;
				case 3:
					break;
					IL_0264:
					awaiter.GetResult();
					tasks = list_1.Select(class179.method_899).ToList();
					goto case 2;
					IL_01c4:
					awaiter.GetResult();
					task_1 = Task.Run((Func<Task<(ResourceRegistry, List<nint>, List<byte>)>?>)class179.method_896, class179.cancellationToken);
					awaiter = Task.Run((Action)class179.method_898, class179.cancellationToken).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (@int = 1);
						taskAwaiter = awaiter;
						asyncTaskMethodBuilder_1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0264;
				}
				try
				{
					TaskAwaiter<(ResourceRegistry, List<nint>, List<byte>)> awaiter2;
					if (num != 3)
					{
						awaiter2 = task_1.GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (@int = 3);
							taskAwaiter_1 = awaiter2;
							asyncTaskMethodBuilder_1.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = taskAwaiter_1;
						taskAwaiter_1 = default(TaskAwaiter<(ResourceRegistry, List<nint>, List<byte>)>);
						num = (@int = -1);
					}
					(ResourceRegistry, List<nint>, List<byte>) result2 = awaiter2.GetResult();
					ResourceRegistry item = result2.Item1;
					List<nint> item2 = result2.Item2;
					List<byte> item3 = result2.Item3;
					IEnumerator<KeyValuePair<string, nint>> enumerator = item.method_865().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							var (text2, num3) = enumerator.Current;
							class179.class175.method_859(text2, num3);
							smethod_1213(text2, num3);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (!@bool && !ClassRegistry.smethod_1224(@class.@string) && item2.Count > 0)
					{
						class179.class175.method_860(smethod_1221(new byte[10] { 247, 199, 223, 216, 247, 196, 222, 223, 209, 206 }, 177), item2, item3);
					}
					if (ClassRegistry.class195_20.method_934(@class.@string, out string text3))
					{
						@class.method_877(ClassRegistry.class195_20.method_931(), class179.class175.method_861(ClassRegistry.class195_20.method_931()), smethod_1212(text3).Length);
					}
					if (item2.Count > 0)
					{
						int num4 = smethod_1212(ClassRegistry.sproperty_6).Length;
						List<nint>.Enumerator enumerator2 = item2.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								nint current = enumerator2.Current;
								@class.method_877(smethod_1221(new byte[10] { 34, 16, 10, 11, 42, 27, 3, 12, 4, 25 }, 100), current, num4);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
						}
					}
				}
				catch (Exception)
				{
				}
				if (class179.class175.method_862(ClassRegistry.class195_20.method_931()) | @bool)
				{
					try
					{
						@class.property_12?.Invoke();
					}
					catch (Exception ex2)
					{
						MemoryManager.smethod_4230(ex2, smethod_1221(new byte[19]
						{
							24, 20, 4, 47, 38, 35, 63, 55, 19, 3,
							50, 51, 61, 58, 48, 36, 121, 59, 42
						}, 71), 240, smethod_1221(new byte[16]
						{
							53, 29, 7, 43, 7, 0, 62, 13, 14, 30,
							2, 51, 0, 13, 27, 21
						}, 103));
					}
				}
				@class.eventHandler_1?.Invoke(@class, new Class176(smethod_1221(new byte[8] { 91, 118, 119, 107, 112, 120, 106, 122 }, 24), class179.int_0, class179.int_0));
				try
				{
					GC.Collect(2, GCCollectionMode.Forced, blocking: false, compacting: false);
				}
				catch (Exception ex3)
				{
					MemoryManager.smethod_4230(ex3, smethod_1221(new byte[19]
					{
						34, 34, 50, 229, 236, 237, 241, 253, 217, 213,
						228, 233, 231, 228, 238, 254, 163, 237, 252
					}, 125), 268, smethod_1221(new byte[16]
					{
						61, 5, 31, 51, 31, 24, 38, 21, 22, 22,
						10, 59, 8, 5, 19, 29
					}, 111));
				}
				result = class179.class175;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				@int = -2;
				class179 = null;
				list_1 = null;
				task_1 = null;
				asyncTaskMethodBuilder_1.SetException(exception);
				return;
			}
			@int = -2;
			class179 = null;
			list_1 = null;
			task_1 = null;
			asyncTaskMethodBuilder_1.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		internal void SetStateMachine(IAsyncStateMachine P_0)
		{
			asyncTaskMethodBuilder_1.SetStateMachine(P_0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(P_0);
		}

		internal static string smethod_1221(byte[] P_0, byte P_1)
		{
			for (int i = 0; i < P_0.Length; i++)
			{
				P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
			}
			return Encoding.UTF8.GetString(P_0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct80 : IAsyncStateMachine
	{
		public int @int;

		public AsyncTaskMethodBuilder<(ResourceRegistry fullMemResults, List<nint> fbAddresses, List<byte> fbOriginals)> asyncTaskMethodBuilder_1;

		public Class177 class177;

		public Action<string> action_1;

		public IReadOnlyList<Class194> iReadOnlyList_1;

		public CancellationToken cancellationToken;

		internal Class181 class181;

		internal ConfiguredTaskAwaitable.ConfiguredTaskAwaiter configuredTaskAwaiter;

		internal void MoveNext()
		{
			int num = @int;
			Class177 @class = class177;
			(ResourceRegistry, List<nint>, List<byte>) result;
			try
			{
				if (num != 0)
				{
					class181 = new Class181();
					class181.class177 = class177;
					class181.action_1 = action_1;
					class181.iReadOnlyList_1 = iReadOnlyList_1;
					string text2;
					string text = ((!ClassRegistry.smethod_1224(@class.@string) && Class14.smethod_54(@class.@string) < Enum0.enum0_2 && ClassRegistry.class195.method_934(@class.@string, out text2)) ? text2 : StringDecryptor.Decode_0());
					class181.array = smethod_1212(text);
					class181.array_0 = class181.iReadOnlyList_1.Select(Class178.class178.method_892).ToArray();
					class181.concurrentDictionary_2 = new ConcurrentDictionary<string, nint>(StringComparer.Ordinal);
					class181.concurrentBag_1 = new ConcurrentBag<(nint, float)>();
					class181.cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
				}
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						class181.cancellationToken = class181.cancellationTokenSource.Token;
						class181.arrayPool_1 = ArrayPool<byte>.Create(4194304, 16);
						class181.@int = 0;
						class181.int_0 = 0;
						int num2 = Math.Max(2, Environment.ProcessorCount - 2);
						class181.channel_1 = Channel.CreateBounded<(long, byte[], int)>(new BoundedChannelOptions(Math.Min(4, Math.Max(2, num2 / 2)))
						{
							FullMode = BoundedChannelFullMode.Wait,
							SingleWriter = true,
							SingleReader = false
						});
						Task task = Class910.smethod_4217(class181.method_901, smethod_1222(new byte[14]
						{
							223, 227, 255, 231, 224, 207, 194, 241, 242, 250,
							199, 243, 246, 252
						}, 139));
						Task[] tasks = Enumerable.Range(0, num2).Select(class181.method_902).ToArray();
						Struct465<Task> buffer = default(Struct465<Task>);
						Class1054.smethod_4777<Struct465<Task>, Task>(ref buffer, 0) = task;
						Class1054.smethod_4777<Struct465<Task>, Task>(ref buffer, 1) = Task.WhenAll(tasks);
						awaiter = Task.WhenAll(Class1054.smethod_4776<Struct465<Task>, Task>(in buffer, 2)).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (@int = 0);
							configuredTaskAwaiter = awaiter;
							asyncTaskMethodBuilder_1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = configuredTaskAwaiter;
						configuredTaskAwaiter = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						num = (@int = -1);
					}
					awaiter.GetResult();
					(long, byte[], int) item;
					while (class181.channel_1.Reader.TryRead(out item))
					{
						class181.arrayPool_1.Return(item.Item2);
					}
					cancellationToken.ThrowIfCancellationRequested();
					ResourceRegistry class2 = new ResourceRegistry();
					IEnumerator<Class194> enumerator = class181.iReadOnlyList_1.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Class194 current = enumerator.Current;
							nint value;
							nint num3 = (class181.concurrentDictionary_2.TryGetValue(current.method_927(), out value) ? value : IntPtr.Zero);
							class2.method_859(current.method_927(), num3);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					List<nint> list = new List<nint>();
					List<byte> list2 = new List<byte>();
					IEnumerator<(nint, float)> enumerator2 = class181.concurrentBag_1.OrderBy(Class178.class178.method_893).GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							var (item2, value2) = enumerator2.Current;
							list.Add(item2);
							list2.AddRange(BitConverter.GetBytes(value2));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator2?.Dispose();
						}
					}
					result = (class2, list, list2);
				}
				finally
				{
					if (num < 0 && class181.cancellationTokenSource != null)
					{
						((IDisposable)class181.cancellationTokenSource).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				@int = -2;
				class181 = null;
				asyncTaskMethodBuilder_1.SetException(exception);
				return;
			}
			@int = -2;
			class181 = null;
			asyncTaskMethodBuilder_1.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		internal void SetStateMachine(IAsyncStateMachine P_0)
		{
			asyncTaskMethodBuilder_1.SetStateMachine(P_0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(P_0);
		}

		internal static string smethod_1222(byte[] P_0, byte P_1)
		{
			for (int i = 0; i < P_0.Length; i++)
			{
				P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
			}
			return Encoding.UTF8.GetString(P_0);
		}
	}

	internal const uint @uint = 2035711u;

	internal const uint uint_0 = 4096u;

	internal const uint uint_1 = 4u;

	internal const uint uint_2 = 64u;

	internal const uint uint_3 = 256u;

	internal const uint uint_4 = 3u;

	internal const long @long = 4190208L;

	internal const int @int = 4096;

	internal const int int_0 = 4194304;

	internal const int int_1 = 5;

	internal nint nint;

	internal nint nint_0;

	internal uint uint_5;

	internal List<(long Base, long End)> list_1;

	internal string @string;

	internal bool @bool;

	[CompilerGenerated]
	internal Action? action;

	[CompilerGenerated]
	internal EventHandler<Class176>? eventHandler_1;

	internal const bool bool_0 = false;

	internal const bool bool_1 = true;

	internal int int_2;

	internal int int_3;

	internal int int_4;

	internal ConcurrentBag<string> concurrentBag_1;

	internal byte[]? array;

	internal int int_5;

	internal const int int_6 = 512;

	internal static readonly object @object = new object();

	internal static byte[]? array_0;

	public Action? property_12
	{
		[CompilerGenerated]
		get
		{
			return action;
		}
		[CompilerGenerated]
		set
		{
			this.action = action;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_870(EventHandler<Class176>? value)
	{
		EventHandler<Class176> eventHandler = eventHandler_1;
		EventHandler<Class176> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<Class176> value2 = (EventHandler<Class176>)Delegate.Combine(eventHandler2, value);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_871(EventHandler<Class176>? value)
	{
		EventHandler<Class176> eventHandler = eventHandler_1;
		EventHandler<Class176> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<Class176> value2 = (EventHandler<Class176>)Delegate.Remove(eventHandler2, value);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public Class177(string P_0)
	{
		if (false)
		{
			_ = 1974639559;
		}
		Class1059.smethod_4790(2023908177L);
		nint = IntPtr.Zero;
		nint_0 = IntPtr.Zero;
		list_1 = new List<(long, long)>();
		concurrentBag_1 = new ConcurrentBag<string>();
		@string = P_0;
	}

	public void Dispose()
	{
		if (false)
		{
			_ = 1532409911;
		}
		Class1074.smethod_4823(153724938L);
		if (!@bool)
		{
			if (nint != IntPtr.Zero)
			{
				ProcessManager.smethod_4365(nint);
				nint = IntPtr.Zero;
			}
			@bool = true;
			GC.SuppressFinalize(this);
		}
	}

	public async Task<ResourceRegistry> method_872(CancellationToken P_0 = default(CancellationToken))
	{
		ResourceRegistry class175 = new ResourceRegistry();
		if (!method_886())
		{
			return class175;
		}
		List<(string, Func<(string, nint[])>)> item = smethod_1208(method_888()).moduleOnly;
		bool flag = Class14.smethod_54(@string) >= Enum0.enum0_2;
		List<Class194> list_1 = ((@string == null) ? new List<Class194>() : method_875(@string));
		int int_0 = item.Count + list_1.Count + 1;
		int @int = 0;
		eventHandler_1?.Invoke(this, new Class176(Struct79.smethod_1221(new byte[8] { 74, 110, 122, 110, 105, 119, 113, 71 }, (byte)25), 0, int_0));
		await Task.Delay(150, P_0);
		Task<(ResourceRegistry fullMemResults, List<nint> fbAddresses, List<byte> fbOriginals)> task = Task.Run(delegate
		{
			Class1058.smethod_4786(2025459189L);
			return method_873(list_1, P_0, delegate(string text4)
			{
				Class1071.smethod_4817(1354047383L);
				int num4 = Interlocked.Increment(ref @int);
				eventHandler_1?.Invoke(this, new Class176(text4, num4, int_0));
			});
		}, P_0);
		await Task.Run(delegate
		{
			Class1059.smethod_4790(1920249555L);
			Class910.smethod_4216(method_882);
		}, P_0);
		List<Task> tasks = item.Select<(string, Func<(string, nint[])>), Task>(async delegate((string, Func<(string, nint[])>) tuple3)
		{
			Class180 class177 = new Class180();
			string text4;
			(text4, class177.func_1) = tuple3;
			P_0.ThrowIfCancellationRequested();
			try
			{
				var (text5, array) = await Task.Run((Func<(string, nint[])>)class177.method_900, P_0);
				if (array != null && array.Length != 0)
				{
					lock (class175)
					{
						class175.method_859(text5, array[0]);
						if (array.Length > 1)
						{
							for (int i = 0; i < array.Length; i++)
							{
								ResourceRegistry class178 = class175;
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
								defaultInterpolatedStringHandler.AppendFormatted(text5);
								defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_74());
								defaultInterpolatedStringHandler.AppendFormatted(i);
								class178.method_859(defaultInterpolatedStringHandler.ToStringAndClear(), array[i]);
							}
						}
					}
					smethod_1213(text5, array[0]);
				}
			}
			catch (Exception ex4) when (!(ex4 is OperationCanceledException))
			{
			}
			finally
			{
				int num4 = Interlocked.Increment(ref @int);
				eventHandler_1?.Invoke(this, new Class176(text4, num4, int_0));
			}
		}).ToList();
		try
		{
			await Task.WhenAll(tasks);
		}
		finally
		{
			method_883();
			Class955.smethod_4554(Struct79.smethod_1221(new byte[23]
			{
				56, 57, 51, 45, 53, 63, 123, 47, 51, 63,
				47, 19, 9, 13, 23, 68, 1, 20, 8, 24,
				25, 15, 15
			}, (byte)85));
		}
		try
		{
			var (class176, list, list2) = await task;
			foreach (var (text2, num2) in class176.method_865())
			{
				class175.method_859(text2, num2);
				smethod_1213(text2, num2);
			}
			if (!flag && !ClassRegistry.smethod_1224(@string) && list.Count > 0)
			{
				class175.method_860(Struct79.smethod_1221(new byte[10] { 247, 199, 223, 216, 247, 196, 222, 223, 209, 206 }, (byte)177), list, list2);
			}
			if (ClassRegistry.class195_20.method_934(@string, out string text3))
			{
				method_877(ClassRegistry.class195_20.method_931(), class175.method_861(ClassRegistry.class195_20.method_931()), smethod_1212(text3).Length);
			}
			if (list.Count > 0)
			{
				int num3 = smethod_1212(ClassRegistry.sproperty_6).Length;
				foreach (nint item2 in list)
				{
					method_877(Struct79.smethod_1221(new byte[10] { 34, 16, 10, 11, 42, 27, 3, 12, 4, 25 }, (byte)100), item2, num3);
				}
			}
		}
		catch (Exception)
		{
		}
		if (class175.method_862(ClassRegistry.class195_20.method_931()) || flag)
		{
			try
			{
				property_12?.Invoke();
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, Struct79.smethod_1221(new byte[19]
				{
					24, 20, 4, 47, 38, 35, 63, 55, 19, 3,
					50, 51, 61, 58, 48, 36, 121, 59, 42
				}, (byte)71), 240, Struct79.smethod_1221(new byte[16]
				{
					53, 29, 7, 43, 7, 0, 62, 13, 14, 30,
					2, 51, 0, 13, 27, 21
				}, (byte)103));
			}
		}
		eventHandler_1?.Invoke(this, new Class176(Struct79.smethod_1221(new byte[8] { 91, 118, 119, 107, 112, 120, 106, 122 }, (byte)24), int_0, int_0));
		try
		{
			GC.Collect(2, GCCollectionMode.Forced, blocking: false, compacting: false);
		}
		catch (Exception ex3)
		{
			MemoryManager.smethod_4230(ex3, Struct79.smethod_1221(new byte[19]
			{
				34, 34, 50, 229, 236, 237, 241, 253, 217, 213,
				228, 233, 231, 228, 238, 254, 163, 237, 252
			}, (byte)125), 268, Struct79.smethod_1221(new byte[16]
			{
				61, 5, 31, 51, 31, 24, 38, 21, 22, 22,
				10, 59, 8, 5, 19, 29
			}, (byte)111));
		}
		return class175;
	}

	internal async Task<(ResourceRegistry fullMemResults, List<nint> fbAddresses, List<byte> fbOriginals)> method_873(IReadOnlyList<Class194> P_0, CancellationToken P_1, Action<string>? onProgress = null)
	{
		string text2;
		string text = ((!ClassRegistry.smethod_1224(@string) && Class14.smethod_54(@string) < Enum0.enum0_2 && ClassRegistry.class195.method_934(@string, out text2)) ? text2 : StringDecryptor.Decode_0());
		byte?[] array = smethod_1212(text);
		(Class194 Sig, byte?[] Parsed)[] array_0 = P_0.Select(delegate(Class194 class2)
		{
			Class1068.smethod_4811(1220651678L);
			return (Sig: class2, Parsed: smethod_1212(class2.method_930()));
		}).ToArray();
		ConcurrentDictionary<string, nint> concurrentDictionary_2 = new ConcurrentDictionary<string, nint>(StringComparer.Ordinal);
		ConcurrentBag<(nint Address, float Value)> concurrentBag_1 = new ConcurrentBag<(nint, float)>();
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
		try
		{
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			ArrayPool<byte> arrayPool_1 = ArrayPool<byte>.Create(4194304, 16);
			int @int = 0;
			int int_0 = 0;
			int num = Math.Max(2, Environment.ProcessorCount - 2);
			Channel<(long RegBase, byte[] Data, int Length)> channel_1 = Channel.CreateBounded<(long, byte[], int)>(new BoundedChannelOptions(Math.Min(4, Math.Max(2, num / 2)))
			{
				FullMode = BoundedChannelFullMode.Wait,
				SingleWriter = true,
				SingleReader = false
			});
			Task task = Class910.smethod_4217(delegate
			{
				if (false)
				{
					_ = 317724132;
				}
				try
				{
					nuint num3 = (nuint)Marshal.SizeOf<ProcessManager.Struct406>();
					nint num4 = IntPtr.Zero;
					ProcessManager.Struct406 @struct;
					while (!cancellationToken.IsCancellationRequested && ProcessManager.smethod_4374(nint, num4, out @struct, num3) != 0)
					{
						long num5 = ((IntPtr)@struct.nint).ToInt64();
						long num6 = (long)@struct.nuint;
						bool flag = @struct.uint_0 == 4096 && (@struct.uint_1 == 4 || @struct.uint_1 == 64) && (@struct.uint_1 & 0x100) == 0;
						bool flag2 = false;
						long num7 = 0L;
						while (flag && num7 < num6 && !flag2)
						{
							long num8 = Math.Min(4194304L, num6 - num7);
							byte[] array2 = arrayPool_1.Rent((int)num8);
							if (ProcessManager.smethod_4366(nint, (nint)(num5 + num7), array2, (nuint)num8, out var num9) && num9 != 0)
							{
								int item3 = (int)num9;
								try
								{
									channel_1.Writer.WriteAsync((num5 + num7, array2, item3), cancellationToken).AsTask().GetAwaiter()
										.GetResult();
								}
								catch (OperationCanceledException)
								{
									arrayPool_1.Return(array2);
									flag2 = true;
								}
							}
							else
							{
								arrayPool_1.Return(array2);
							}
							num7 += 4190208;
						}
						if (flag2)
						{
							break;
						}
						long num10 = num5 + num6;
						if (num10 <= 0 || num10 >= long.MaxValue)
						{
							break;
						}
						num4 = (nint)num10;
						if ((ulong)(nuint)num4 >= 140737488289792uL)
						{
							break;
						}
					}
				}
				catch (OperationCanceledException)
				{
				}
				finally
				{
					channel_1.Writer.TryComplete();
				}
			}, Struct80.smethod_1222(new byte[14]
			{
				223, 227, 255, 231, 224, 207, 194, 241, 242, 250,
				199, 243, 246, 252
			}, (byte)139));
			Task[] tasks = Enumerable.Range(0, num).Select(delegate(int value3)
			{
				Action obj = delegate
				{
					if (false)
					{
						_ = 44735514;
					}
					try
					{
						foreach (var (num3, array2, num4) in smethod_1205(channel_1.Reader, cancellationToken))
						{
							try
							{
								if (cancellationToken.IsCancellationRequested)
								{
									break;
								}
								if (array.Length != 0 && Interlocked.CompareExchange(ref @int, 0, 0) == 0)
								{
									int num5 = 0;
									int num6 = 0;
									while ((num6 = smethod_1207(array2, num4, array, num6)) >= 0)
									{
										nint num7 = (nint)(num3 + num6);
										if (method_874(num7, out var num8) && num8 >= 0f && num8 <= 10f)
										{
											concurrentBag_1.Add((num7, num8));
											num5++;
										}
										num6 += 4;
									}
									if (num5 >= 5 && Interlocked.Exchange(ref @int, 1) == 0)
									{
										onProgress?.Invoke(Class181.smethod_1220(new byte[10] { 76, 126, 96, 97, 76, 125, 121, 118, 122, 103 }, (byte)10));
										smethod_1206(ref @int, ref int_0, P_0.Count, cancellationTokenSource);
									}
								}
								(Class194, byte?[])[] array3 = array_0;
								for (int i = 0; i < array3.Length; i++)
								{
									(Class194, byte?[]) tuple3 = array3[i];
									if (!concurrentDictionary_2.ContainsKey(tuple3.Item1.method_927()))
									{
										int num9 = smethod_1207(array2, num4, tuple3.Item2);
										if (num9 >= 0)
										{
											nint value4 = (nint)(num3 + num9 + tuple3.Item1.method_929());
											if (concurrentDictionary_2.TryAdd(tuple3.Item1.method_927(), value4))
											{
												onProgress?.Invoke(tuple3.Item1.method_927());
												if (concurrentDictionary_2.Count >= P_0.Count && Interlocked.Exchange(ref int_0, 1) == 0)
												{
													smethod_1206(ref @int, ref int_0, P_0.Count, cancellationTokenSource);
												}
											}
										}
									}
								}
							}
							finally
							{
								arrayPool_1.Return(array2);
							}
						}
					}
					catch (OperationCanceledException)
					{
					}
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
				defaultInterpolatedStringHandler.AppendLiteral(Class181.smethod_1220(new byte[10] { 54, 12, 22, 12, 9, 56, 59, 10, 11, 5 }, (byte)98));
				defaultInterpolatedStringHandler.AppendFormatted(value3);
				return Class910.smethod_4217(obj, defaultInterpolatedStringHandler.ToStringAndClear());
			}).ToArray();
			Struct465<Task> buffer = default(Struct465<Task>);
			Class1054.smethod_4777<Struct465<Task>, Task>(ref buffer, 0) = task;
			Class1054.smethod_4777<Struct465<Task>, Task>(ref buffer, 1) = Task.WhenAll(tasks);
			await Task.WhenAll(Class1054.smethod_4776<Struct465<Task>, Task>(in buffer, 2)).ConfigureAwait(continueOnCapturedContext: false);
			(long, byte[], int) item;
			while (channel_1.Reader.TryRead(out item))
			{
				arrayPool_1.Return(item.Item2);
			}
			P_1.ThrowIfCancellationRequested();
			ResourceRegistry @class = new ResourceRegistry();
			foreach (Class194 item4 in P_0)
			{
				nint value;
				nint num2 = (concurrentDictionary_2.TryGetValue(item4.method_927(), out value) ? value : IntPtr.Zero);
				@class.method_859(item4.method_927(), num2);
			}
			List<nint> list = new List<nint>();
			List<byte> list2 = new List<byte>();
			foreach (var (item2, value2) in concurrentBag_1.OrderBy(((nint Address, float Value) x) => ((IntPtr)x.Address).ToInt64()))
			{
				list.Add(item2);
				list2.AddRange(BitConverter.GetBytes(value2));
			}
			return (fullMemResults: @class, fbAddresses: list, fbOriginals: list2);
		}
		finally
		{
			if (cancellationTokenSource != null)
			{
				((IDisposable)cancellationTokenSource).Dispose();
			}
		}
	}

	internal static IEnumerable<T> smethod_1205<T>(ChannelReader<T> P_0, CancellationToken P_1)
	{
		int num2 = default(int);
		while (true)
		{
			Class1073.smethod_4821(96362802L);
			int num = num2;
			if (num != 0)
			{
				if (num != 1)
				{
					break;
				}
				goto IL_0025;
			}
			goto IL_004d;
			IL_0025:
			if (P_0.TryRead(out T item))
			{
				yield return item;
				continue;
			}
			goto IL_004d;
			IL_004d:
			if (!P_0.WaitToReadAsync(P_1).AsTask().GetAwaiter()
				.GetResult())
			{
				break;
			}
			goto IL_0025;
		}
	}

	internal static void smethod_1206(ref int P_0, ref int P_1, int P_2, CancellationTokenSource P_3)
	{
		if (false)
		{
			_ = 82410844;
		}
		bool num = Interlocked.CompareExchange(ref P_0, 0, 0) == 1;
		bool flag = P_2 == 0 || Interlocked.CompareExchange(ref P_1, 0, 0) == 1;
		if (num && flag)
		{
			P_3.Cancel();
		}
	}

	internal bool method_874(nint P_0, out float P_1)
	{
		if (false)
		{
			_ = 1943355211;
		}
		Class1064.smethod_4799(55542099L);
		P_1 = 0f;
		byte[] array = new byte[4];
		if (ProcessManager.smethod_4366(nint, P_0, array, 4u, out var num) && num == 4)
		{
			P_1 = BitConverter.ToSingle(array, 0);
			return true;
		}
		return false;
	}

	internal static int smethod_1207(byte[] P_0, int P_1, byte?[] P_2, int P_3 = 0)
	{
		Class1067.smethod_4806(1989078693L);
		if (P_2.Length == 0 || P_3 > P_1 - P_2.Length)
		{
			return -1;
		}
		if (Avx2.IsSupported && P_2.Length >= 16 && P_3 == 0)
		{
			int num = smethod_1209(P_0, P_1, P_2);
			if (num >= 0)
			{
				return num;
			}
			return -1;
		}
		for (int i = P_3; i <= P_1 - P_2.Length; i++)
		{
			if (smethod_1211(P_0, i, P_2))
			{
				return i;
			}
		}
		return -1;
	}

	internal List<Class194> method_875(string P_0)
	{
		if (false)
		{
			_ = 312207595;
		}
		List<Class194> list = new List<Class194>();
		if (ClassRegistry.class195_20.method_934(P_0, out string text))
		{
			list.Add(new Class194(ClassRegistry.class195_20.method_931(), text, Enum7.enum7_0));
		}
		return list;
	}

	internal static (List<(string, Func<(string, nint[])>)> moduleOnly, List<(string, Func<(string, nint[])>)> fullMemory) smethod_1208(List<(string DisplayName, Func<(string, nint[])> ScanFunc, Enum7 Method)> src)
	{
		Class1081.smethod_4841(1899854507L);
		List<(string, Func<(string, nint[])>)> list = new List<(string, Func<(string, nint[])>)>();
		List<(string, Func<(string, nint[])>)> list2 = new List<(string, Func<(string, nint[])>)>();
		foreach (var item3 in src)
		{
			var (item, item2, _) = item3;
			if (item3.Method == Enum7.enum7_0)
			{
				list2.Add((item, item2));
			}
			else
			{
				list.Add((item, item2));
			}
		}
		return (moduleOnly: list, fullMemory: list2);
	}

	public nint method_876(Class194 P_0)
	{
		byte?[] array = smethod_1212(P_0.method_930());
		if (P_0.method_928() != Enum7.enum7)
		{
			return IntPtr.Zero;
		}
		int num = P_0.method_929() + Class193.smethod_1223(P_0.method_930());
		nint num2 = method_881(array, num);
		nint num3 = num2;
		if (num3 == IntPtr.Zero)
		{
			byte?[] array2 = Class102.smethod_150(array);
			if (array2 != null)
			{
				num3 = method_881(array2, num);
				if (num3 != IntPtr.Zero)
				{
					method_877(P_0.method_927(), num3 - num, array.Length);
				}
			}
		}
		if (num3 == IntPtr.Zero)
		{
			byte?[] array3 = Class102.smethod_151(array);
			if (array3 != null)
			{
				nint num4 = method_881(array3, 0);
				byte[] array4 = (from b in array.Take(7)
					select b.Value).ToArray();
				if (num4 != IntPtr.Zero && ClientCore.smethod_189(num4, array4))
				{
					num3 = num4 + num;
				}
			}
		}
		return num3;
	}

	internal void method_877(string P_0, nint P_1, int P_2)
	{
	}

	internal (string, nint[]) method_878(SettingValue P_0, bool P_1)
	{
		if (false)
		{
			_ = 717632567;
		}
		Class1081.smethod_4841(1225284009L);
		if (P_0.method_934(@string, out string text))
		{
			return (P_0.method_931(), new nint[1] { method_876(new Class194(P_0.method_931(), text, P_0.method_932())) });
		}
		if (P_1)
		{
			return (P_0.method_931(), Array.Empty<nint>());
		}
		return (P_0.method_931(), new nint[1] { IntPtr.Zero });
	}

	internal Lazy<nint> method_879(SettingValue P_0)
	{
		if (false)
		{
			_ = 1600145100;
		}
		string text;
		return new Lazy<nint>(() => (!P_0.method_934(@string, out text)) ? IntPtr.Zero : method_876(new Class194(P_0.method_931(), text, P_0.method_932())), LazyThreadSafetyMode.ExecutionAndPublication);
	}

	internal nint method_880(SettingValue P_0, Lazy<nint> P_1, string P_2, params int[] offsets)
	{
		if (false)
		{
			_ = 234867121;
		}
		if (!P_0.method_934(@string, out string text))
		{
			return IntPtr.Zero;
		}
		nint value = P_1.Value;
		if (value != IntPtr.Zero)
		{
			byte?[] array = smethod_1212(text);
			byte[] array2 = new byte[array.Length];
			foreach (int num in offsets)
			{
				nint num2 = value + num;
				if (ProcessManager.smethod_4366(nint, num2, array2, (nuint)array2.Length, out var num3) && (int)num3 == array2.Length && smethod_1211(array2, 0, array))
				{
					return num2;
				}
			}
		}
		return method_876(new Class194(P_0.method_931(), text, P_0.method_932()));
	}

	internal nint method_881(byte?[] P_0, int P_1, Func<byte[], int, int>? matcher = null)
	{
		if (nint_0 == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		if (matcher == null)
		{
			matcher = (byte[] array4, int num11) => smethod_1207(array4, num11, P_0);
		}
		byte[] array = Volatile.Read(in this.array);
		if (array != null)
		{
			int num = matcher(array, int_5);
			if (num < 0)
			{
				return IntPtr.Zero;
			}
			return (nint)(((IntPtr)nint_0).ToInt64() + num + P_1);
		}
		int num2 = Math.Max(0, P_0.Length - 1);
		byte[] array2 = new byte[4194304 + num2];
		byte[] array3 = new byte[4194304];
		long num3 = ((IntPtr)nint_0).ToInt64() + uint_5;
		long num4 = ((IntPtr)nint_0).ToInt64();
		int num5 = 0;
		int num8;
		for (; num4 < num3; num4 += num8)
		{
			long val = num3 - num4;
			int num6 = (int)Math.Min(4194304L, val);
			if (!ProcessManager.smethod_4366(nint, (nint)num4, array3, (nuint)num6, out var num7) || num7 == 0)
			{
				break;
			}
			num8 = (int)num7;
			Array.Copy(array3, 0, array2, num5, num8);
			int num9 = num5 + num8;
			int num10 = matcher(array2, num9);
			if (num10 >= 0)
			{
				return (nint)(num4 - num5 + num10 + P_1);
			}
			if (num9 > num2)
			{
				Array.Copy(array2, num9 - num2, array2, 0, num2);
				num5 = num2;
			}
			else
			{
				Array.Copy(array2, 0, array2, 0, num9);
				num5 = num9;
			}
		}
		return IntPtr.Zero;
	}

	internal void method_882()
	{
		if (false)
		{
			_ = 1703218256;
		}
		if (nint_0 == IntPtr.Zero || uint_5 == 0)
		{
			return;
		}
		byte[] array = new byte[uint_5];
		byte[] array2 = new byte[4194304];
		long num;
		nuint num3;
		for (num = 0L; num < uint_5; num += (long)num3)
		{
			int num2 = (int)Math.Min(4194304L, uint_5 - num);
			if (!ProcessManager.smethod_4366(nint, (nint)(((IntPtr)nint_0).ToInt64() + num), array2, (nuint)num2, out num3) || num3 == 0)
			{
				break;
			}
			Buffer.BlockCopy(array2, 0, array, (int)num, (int)num3);
		}
		int_5 = (int)num;
		Volatile.Write(ref this.array, array);
	}

	internal void method_883()
	{
		Volatile.Write(ref array, null);
	}

	internal List<nint> method_884(byte?[] P_0, int P_1, string P_2)
	{
		if (false)
		{
			_ = 1434312603;
		}
		Class1085.smethod_4850(1387447633L);
		List<nint> list = method_885(P_0, P_1);
		if (list.Count == 0)
		{
			byte?[] array = Class102.smethod_150(P_0);
			if (array != null)
			{
				list = method_885(array, P_1);
				_ = list.Count;
				_ = 0;
			}
		}
		return list;
	}

	internal List<nint> method_885(byte?[] P_0, int P_1)
	{
		List<nint> list = new List<nint>();
		if (nint_0 == IntPtr.Zero || P_0.Length == 0)
		{
			return list;
		}
		byte[] array = Volatile.Read(in this.array);
		if (array != null && int_5 == uint_5)
		{
			for (int i = 0; i <= array.Length - P_0.Length; i++)
			{
				if (list.Count >= P_1)
				{
					break;
				}
				int j;
				for (j = 0; j < P_0.Length && (!P_0[j].HasValue || array[i + j] == P_0[j]); j++)
				{
				}
				if (j == P_0.Length)
				{
					list.Add((nint)(((IntPtr)nint_0).ToInt64() + i));
				}
			}
			return list;
		}
		int num = P_0.Length - 1;
		byte[] array2 = new byte[4194304 + num];
		long num2 = ((IntPtr)nint_0).ToInt64() + uint_5;
		for (long num3 = ((IntPtr)nint_0).ToInt64(); num3 < num2; num3 += 4194304)
		{
			if (list.Count >= P_1)
			{
				break;
			}
			int num4 = (int)Math.Min(4194304 + num, num2 - num3);
			if (!ProcessManager.smethod_4366(nint, (nint)num3, array2, (nuint)num4, out var num5) || num5 == 0)
			{
				continue;
			}
			int num6 = Math.Min((int)num5 - P_0.Length, 4194303);
			for (int k = 0; k <= num6; k++)
			{
				if (list.Count >= P_1)
				{
					break;
				}
				int l;
				for (l = 0; l < P_0.Length && (!P_0[l].HasValue || array2[k + l] == P_0[l]); l++)
				{
				}
				if (l == P_0.Length)
				{
					list.Add((nint)(num3 + k));
				}
			}
		}
		return list;
	}

	internal bool method_886()
	{
		if (false)
		{
			_ = 1014278532;
		}
		Class1062.smethod_4796(193190031L);
		Process process = ProcessManager.smethod_4407();
		if (process == null)
		{
			return false;
		}
		nint = ProcessManager.smethod_4364(2035711u, false, process.Id);
		if (nint == IntPtr.Zero)
		{
			return false;
		}
		return method_887();
	}

	internal bool method_887()
	{
		if (!ProcessManager.smethod_4376(nint, Array.Empty<nint>(), 0u, out var num, 3u))
		{
			num = 8192u;
		}
		nint[] array = new nint[num / (uint)IntPtr.Size + 64];
		if (!ProcessManager.smethod_4376(nint, array, num, out num, 3u))
		{
			return false;
		}
		int num2 = (int)(num / IntPtr.Size);
		list_1.Clear();
		char[] array2 = new char[260];
		for (int i = 0; i < num2; i++)
		{
			if (array[i] != IntPtr.Zero && ProcessManager.smethod_4379(nint, array[i], out var @struct, (uint)Marshal.SizeOf<ProcessManager.Struct407>()))
			{
				long num3 = ((IntPtr)@struct.nint).ToInt64();
				list_1.Add((num3, num3 + @struct.@uint));
				uint num4 = ProcessManager.smethod_4377(nint, array[i], array2, 260u);
				if (num4 != 0 && Path.GetFileName(new string(array2, 0, (int)num4)).ToLowerInvariant() == smethod_1219(new byte[21]
				{
					152, 159, 153, 157, 154, 136, 154, 154, 137, 208,
					136, 105, 111, 102, 108, 115, 118, 40, 98, 112,
					108
				}, 245))
				{
					nint_0 = @struct.nint;
					uint_5 = @struct.@uint;
				}
			}
		}
		return nint_0 != IntPtr.Zero;
	}

	internal static int smethod_1209(byte[] P_0, int P_1, byte?[] P_2)
	{
		if (false)
		{
			_ = 531338412;
		}
		Class1088.smethod_4856(382234967L);
		int num = P_2.Length;
		int num2 = P_1 - num;
		if (num2 < 0)
		{
			return -1;
		}
		int num3 = smethod_1210(P_2);
		if (num3 < 0)
		{
			return 0;
		}
		Vector256<byte> right = Vector256.Create(P_2[num3].Value);
		ref byte reference = ref MemoryMarshal.GetReference(P_0.AsSpan());
		int count = Vector256<byte>.Count;
		int num4 = P_1 - num3 - count;
		int i;
		for (i = 0; i <= num4; i += count)
		{
			for (uint num5 = (uint)Avx2.MoveMask(Avx2.CompareEqual(Unsafe.ReadUnaligned<Vector256<byte>>(in Unsafe.Add(ref reference, i + num3)), right).AsByte()); num5 != 0; num5 &= num5 - 1)
			{
				int num6 = BitOperations.TrailingZeroCount(num5);
				int num7 = i + num6;
				if (num7 > num2)
				{
					break;
				}
				if (smethod_1211(P_0, num7, P_2))
				{
					return num7;
				}
			}
		}
		for (; i <= num2; i++)
		{
			if (smethod_1211(P_0, i, P_2))
			{
				return i;
			}
		}
		return -1;
	}

	internal static int smethod_1210(byte?[] P_0)
	{
		if (false)
		{
			_ = 574147429;
		}
		Class1083.smethod_4845(1343431268L);
		for (int num = P_0.Length - 1; num >= 0; num--)
		{
			if (P_0[num].HasValue)
			{
				return num;
			}
		}
		return -1;
	}

	internal static bool smethod_1211(byte[] P_0, int P_1, byte?[] P_2)
	{
		Class1055.smethod_4779(1615655395L);
		for (int i = 0; i < P_2.Length; i++)
		{
			byte? b = P_2[i];
			if (b.HasValue && P_0[P_1 + i] != b.Value)
			{
				return false;
			}
		}
		return true;
	}

	internal static byte?[] smethod_1212(string P_0)
	{
		if (false)
		{
			_ = 642785990;
		}
		Class1077.smethod_4831(137700503L);
		string[] array = (from text2 in P_0.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
			where text2 != StringDecryptor.Decode_488()
			select text2).ToArray();
		byte?[] array2 = new byte?[array.Length];
		for (int num = 0; num < array.Length; num++)
		{
			string text = array[num].Trim();
			array2[num] = ((text == smethod_1219(new byte[2] { 171, 170 }, 148) || text == StringDecryptor.Decode_490() || text == StringDecryptor.Decode_514() || text == smethod_1219(new byte[2] { 236, 237 }, 198)) ? ((byte?)null) : new byte?(Convert.ToByte(text, 16)));
		}
		return array2;
	}

	internal static void smethod_1213(string P_0, nint P_1)
	{
		if (P_1 == IntPtr.Zero)
		{
			_ = P_0 == ClassRegistry.class195_20.method_931();
		}
	}

	internal List<(string DisplayName, Func<(string, nint[])> ScanFunc, Enum7 Method)> method_888()
	{
		Class185 CS_0024_003C_003E8__locals77 = new Class185();
		CS_0024_003C_003E8__locals77.class177 = this;
		CS_0024_003C_003E8__locals77.list_1 = new List<(string, Func<(string, nint[])>, Enum7)>();
		CS_0024_003C_003E8__locals77.lazy_1_0 = method_879(ClassRegistry.class195_51);
		CS_0024_003C_003E8__locals77.lazy_1_1 = method_879(ClassRegistry.class195_56);
		CS_0024_003C_003E8__locals77.lazy_1 = method_879(ClassRegistry.class195_54);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_0, smethod_1219(new byte[13]
		{
			234, 222, 221, 222, 148, 157, 254, 216, 204, 219,
			219, 201, 149
		}, 176));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_1);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_2);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_4);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_5);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_36);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_38);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_37);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_39);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_7);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_6);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_3);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_8);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_9);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_13);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_24);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_25);
		SettingValue[] array = new SettingValue[2]
		{
			ClassRegistry.class195_26,
			ClassRegistry.class195_27
		};
		for (int i = 0; i < array.Length; i++)
		{
			Class185 class185 = CS_0024_003C_003E8__locals77;
			SettingValue class195 = array[i];
			class185.list_1.Add((class195.method_931(), delegate
			{
				if (false)
				{
					_ = 1255653794;
				}
				if (!class195.method_934(class185.class177.@string, out string text))
				{
					return (class195.method_931(), new nint[1] { IntPtr.Zero });
				}
				List<nint> list = class185.class177.method_884(smethod_1212(text), 8, class195.method_931());
				nint num = ((list.Count == 1) ? list[0] : IntPtr.Zero);
				class185.class177.method_877(class195.method_931(), num, smethod_1212(text).Length);
				return (class195.method_931(), new nint[1] { num });
			}, Enum7.enum7));
		}
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[9] { 218, 246, 240, 211, 213, 234, 194, 202, 193 }, 157), delegate
		{
			Class1071.smethod_4817(1502437282L);
			return (ClassRegistry.class195_28.method_931(), new nint[1] { CS_0024_003C_003E8__locals77.class177.method_880(ClassRegistry.class195_28, CS_0024_003C_003E8__locals77.lazy_1, ClassRegistry.class195_54.method_931(), 128, 148) });
		}, Enum7.enum7));
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[9] { 60, 26, 15, 9, 94, 54, 244, 228, 239 }, 122), () => (ClassRegistry.class194.method_927(), new nint[1] { CS_0024_003C_003E8__locals77.class177.method_876(ClassRegistry.class194) }), Enum7.enum7));
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[6] { 22, 54, 20, 3, 13, 27 }, 94), delegate
		{
			Class1066.smethod_4805(2040895726L);
			if (!ClassRegistry.class196.method_938(CS_0024_003C_003E8__locals77.class177.@string, out string[] array2))
			{
				return (ClassRegistry.class196.method_935(), new nint[1] { IntPtr.Zero });
			}
			List<nint> list = new List<nint>();
			string[] array3 = array2;
			foreach (string text in array3)
			{
				list.Add(CS_0024_003C_003E8__locals77.class177.method_876(new Class194(ClassRegistry.class196.method_935(), text, ClassRegistry.class196.method_936())));
			}
			return (ClassRegistry.class196.method_935(), list.ToArray());
		}, Enum7.enum7));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_14, smethod_1219(new byte[21]
		{
			50, 22, 10, 7, 14, 31, 38, 1, 4, 74,
			56, 9, 3, 29, 6, 4, 24, 4, 26, 0,
			12
		}, 97));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_23);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_10);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_11);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_12);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_21, smethod_1219(new byte[17]
		{
			8, 15, 19, 14, 7, 55, 17, 7, 19, 29,
			26, 53, 46, 2, 25, 11, 29
		}, 95));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_22, smethod_1219(new byte[16]
		{
			96, 87, 75, 86, 95, 111, 73, 95, 75, 53,
			50, 29, 6, 60, 44, 50
		}, 55));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_16, smethod_1219(new byte[16]
		{
			173, 156, 158, 145, 152, 182, 135, 147, 150, 147,
			217, 169, 143, 157, 143, 138
		}, 239));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_17, smethod_1219(new byte[14]
		{
			225, 200, 202, 197, 204, 234, 219, 207, 202, 199,
			141, 235, 193, 212
		}, 163));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_18, smethod_1219(new byte[9] { 207, 230, 234, 240, 166, 200, 248, 236, 228 }, 130));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_19, smethod_1219(new byte[10] { 239, 198, 202, 208, 134, 228, 196, 198, 217, 206 }, 162));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_15);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_29, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_30);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_35, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_31);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_32);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_34, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_33, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_43, smethod_1219(new byte[12]
		{
			89, 106, 113, 101, 122, 118, 102, 53, 68, 118,
			113, 119
		}, 14));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_48);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_49, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_50, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_46);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_47);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_45);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_58, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_60, null, true);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_59, null, true);
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[11]
		{
			112, 80, 10, 52, 47, 51, 0, 32, 42, 38,
			49
		}, 62), delegate
		{
			if (false)
			{
				_ = 1078046101;
			}
			Class1082.smethod_4842(1061327800L);
			return (ClassRegistry.class195_44.method_931(), new nint[1] { CS_0024_003C_003E8__locals77.class177.method_880(ClassRegistry.class195_44, CS_0024_003C_003E8__locals77.lazy_1_0, ClassRegistry.class195_51.method_931(), 14) });
		}, Enum7.enum7));
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[7] { 91, 114, 110, 87, 107, 114, 80 }, 26), () => (ClassRegistry.class195_51.method_931(), new nint[1] { CS_0024_003C_003E8__locals77.lazy_1_0.Value }), Enum7.enum7));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_52);
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_53);
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[13]
		{
			156, 190, 189, 184, 189, 187, 177, 149, 180, 182,
			185, 176, 175
		}, 208), delegate
		{
			Class1062.smethod_4795(1605690620L);
			return (ClassRegistry.class195_54.method_931(), new nint[1] { CS_0024_003C_003E8__locals77.lazy_1.Value });
		}, Enum7.enum7));
		CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195_55);
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[4] { 125, 83, 75, 102 }, 59), delegate
		{
			if (false)
			{
				_ = 429150218;
			}
			return (ClassRegistry.class195_56.method_931(), new nint[1] { CS_0024_003C_003E8__locals77.lazy_1_1.Value });
		}, Enum7.enum7));
		CS_0024_003C_003E8__locals77.list_1.Add((smethod_1219(new byte[4] { 239, 197, 221, 245 }, 169), delegate
		{
			Class1088.smethod_4855(729392910L);
			return (ClassRegistry.class195_57.method_931(), new nint[1] { CS_0024_003C_003E8__locals77.class177.method_880(ClassRegistry.class195_57, CS_0024_003C_003E8__locals77.lazy_1_1, ClassRegistry.class195_56.method_931(), 75) });
		}, Enum7.enum7));
		if (Class14.smethod_54(@string) >= Enum0.enum0_2 || ClassRegistry.smethod_1224(@string))
		{
			CS_0024_003C_003E8__locals77.method_907(ClassRegistry.class195);
		}
		return CS_0024_003C_003E8__locals77.list_1;
	}

	public static bool smethod_1214(nint P_0, Predicate<string> P_1, out nint P_2, out uint P_3)
	{
		P_2 = IntPtr.Zero;
		P_3 = 0u;
		if (P_0 == IntPtr.Zero)
		{
			return false;
		}
		if (!ProcessManager.smethod_4376(P_0, Array.Empty<nint>(), 0u, out var num, 3u))
		{
			num = 8192u;
		}
		nint[] array = new nint[num / (uint)IntPtr.Size + 64];
		if (!ProcessManager.smethod_4376(P_0, array, num, out num, 3u))
		{
			return false;
		}
		int num2 = (int)(num / IntPtr.Size);
		char[] array2 = new char[260];
		for (int i = 0; i < num2; i++)
		{
			if (array[i] == IntPtr.Zero)
			{
				continue;
			}
			uint num3 = ProcessManager.smethod_4377(P_0, array[i], array2, 260u);
			if (num3 != 0)
			{
				string fileName = Path.GetFileName(new string(array2, 0, (int)num3));
				if (P_1(fileName) && ProcessManager.smethod_4379(P_0, array[i], out var @struct, (uint)Marshal.SizeOf<ProcessManager.Struct407>()))
				{
					P_2 = @struct.nint;
					P_3 = @struct.@uint;
					return true;
				}
			}
		}
		return false;
	}

	internal static void smethod_1215(nint P_0, nint P_1, uint P_2, int P_3, Func<byte[], int, nint, bool> P_4)
	{
		Class1075.smethod_4825(1827392327L);
		byte[] array = new byte[4194304 + P_3];
		long num = ((IntPtr)P_1).ToInt64() + P_2;
		for (long num2 = ((IntPtr)P_1).ToInt64(); num2 < num; num2 += 4194304)
		{
			int num3 = (int)Math.Min(4194304 + P_3, num - num2);
			if (ProcessManager.smethod_4366(P_0, (nint)num2, array, (nuint)num3, out var num4) && num4 != 0 && P_4(array, (int)num4, (nint)num2))
			{
				break;
			}
		}
	}

	public static nint smethod_1216(nint P_0, nint P_1, uint P_2, string P_3)
	{
		if (P_0 == IntPtr.Zero || P_1 == IntPtr.Zero || P_2 == 0)
		{
			return IntPtr.Zero;
		}
		byte?[] array = smethod_1212(P_3);
		nint nint = IntPtr.Zero;
		smethod_1215(P_0, P_1, P_2, Math.Max(0, array.Length - 1), delegate(byte[] array2, int num2, nint num3)
		{
			if (false)
			{
				_ = 890314502;
			}
			int num = smethod_1207(array2, num2, array);
			if (num < 0)
			{
				return false;
			}
			nint = num3 + num;
			return true;
		});
		return nint;
	}

	public static nint smethod_1217(nint P_0, nint P_1, uint P_2, string P_3)
	{
		Class1057.smethod_4785(175110650L);
		if (P_0 == IntPtr.Zero || P_1 == IntPtr.Zero || P_2 == 0)
		{
			return IntPtr.Zero;
		}
		nint nint = IntPtr.Zero;
		smethod_1215(P_0, P_1, P_2, 512, delegate(byte[] array, int num2, nint num4)
		{
			Class1074.smethod_4823(2129830952L);
			int num3;
			int num = Class201.smethod_1240(P_3, StringDecryptor.Decode_503(), array, num2, 0, out num3);
			if (num < 0)
			{
				return false;
			}
			nint = num4 + num + num3;
			return true;
		});
		return nint;
	}

	public static nint[] smethod_1218(nint P_0, nint P_1, uint P_2, IReadOnlyList<string> P_3)
	{
		nint[] array = new nint[P_3.Count];
		if (P_0 == IntPtr.Zero || P_1 == IntPtr.Zero || P_2 == 0)
		{
			return array;
		}
		byte?[][] array_0 = new byte?[P_3.Count][];
		int num = 0;
		for (int i = 0; i < array_0.Length; i++)
		{
			array_0[i] = smethod_1212(P_3[i]);
			num = Math.Max(num, array_0[i].Length - 1);
		}
		int @int = array_0.Length;
		smethod_1215(P_0, P_1, P_2, num, delegate(byte[] array2, int num3, nint num4)
		{
			Class1063.smethod_4798(1904797676L);
			for (int j = 0; j < array_0.Length; j++)
			{
				if (array[j] == IntPtr.Zero)
				{
					int num2 = smethod_1207(array2, num3, array_0[j]);
					if (num2 >= 0)
					{
						array[j] = num4 + num2;
						@int--;
					}
				}
			}
			return @int == 0;
		});
		return array;
	}

	public Task<nint> method_889(string P_0, CancellationToken P_1 = default(CancellationToken))
	{
		if (nint == IntPtr.Zero)
		{
			return Task.FromResult(IntPtr.Zero);
		}
		if (!ClassRegistry.class195_20.method_934(P_0, out string text))
		{
			return Task.FromResult(IntPtr.Zero);
		}
		Class194 class194 = new Class194(ClassRegistry.class195_20.method_931(), text, Enum7.enum7_0);
		return Task.Run(delegate
		{
			if (false)
			{
				_ = 973687796;
			}
			Class1089.smethod_4858(217620630L);
			return method_890(class194, P_1);
		}, P_1);
	}

	internal nint method_890(Class194 P_0, CancellationToken P_1)
	{
		lock (@object)
		{
			return method_891(P_0, P_1);
		}
	}

	internal nint method_891(Class194 P_0, CancellationToken P_1)
	{
		Class1057.smethod_4784(725752651L);
		byte?[] array = smethod_1212(P_0.method_930());
		byte[] array2 = array_0 ?? (array_0 = new byte[4194304]);
		nuint num = (nuint)Marshal.SizeOf<ProcessManager.Struct406>();
		nint num2 = IntPtr.Zero;
		Stopwatch stopwatch = Stopwatch.StartNew();
		ProcessManager.Struct406 @struct;
		while (!P_1.IsCancellationRequested && ProcessManager.smethod_4374(nint, num2, out @struct, num) != 0)
		{
			long num3 = ((IntPtr)@struct.nint).ToInt64();
			long num4 = (long)@struct.nuint;
			bool flag = @struct.uint_0 == 4096 && (@struct.uint_1 == 4 || @struct.uint_1 == 64) && (@struct.uint_1 & 0x100) == 0;
			long num5 = 0L;
			while (flag && num5 < num4)
			{
				long num6 = Math.Min(4194304L, num4 - num5);
				if (ProcessManager.smethod_4366(nint, (nint)(num3 + num5), array2, (nuint)num6, out var num7) && num7 != 0)
				{
					int num8 = (int)Math.Min((long)num7, num6);
					int num9 = smethod_1207(array2, num8, array);
					if (num9 >= 0)
					{
						nint num10 = (nint)(num3 + num5 + num9 + P_0.method_929());
						stopwatch.Stop();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
						defaultInterpolatedStringHandler.AppendLiteral(smethod_1219(new byte[45]
						{
							214, 221, 236, 241, 255, 252, 246, 230, 187, 196,
							242, 235, 250, 251, 245, 193, 189, 206, 243, 193,
							216, 199, 209, 233, 192, 203, 200, 218, 208, 235,
							207, 200, 223, 203, 220, 195, 145, 244, 220, 193,
							219, 210, 151, 136, 193
						}, 141));
						defaultInterpolatedStringHandler.AppendFormatted(num10, StringDecryptor.Decode_447());
						defaultInterpolatedStringHandler.AppendLiteral(smethod_1219(new byte[4] { 91, 21, 19, 94 }, 123));
						defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
						defaultInterpolatedStringHandler.AppendLiteral(smethod_1219(new byte[3] { 24, 5, 89 }, 117));
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						return num10;
					}
				}
				num5 += 4190208;
			}
			long num11 = num3 + num4;
			if (num11 <= 0 || num11 >= long.MaxValue)
			{
				break;
			}
			num2 = (nint)num11;
			if ((ulong)(nuint)num2 >= 140737488289792uL)
			{
				break;
			}
		}
		stopwatch.Stop();
		return IntPtr.Zero;
	}

	internal static string smethod_1219(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
