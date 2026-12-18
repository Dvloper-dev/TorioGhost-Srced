using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns1;
using ns3;
using ns4;
using ns5;

namespace ns0;

public class Class89
{
	internal sealed class Class90
	{
		public byte[] array = Array.Empty<byte>();

		public byte[] array_0 = Array.Empty<byte>();

		public long @long;

		public int @int;

		public long long_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class91
	{
		public static readonly Class91 class91 = new Class91();

		public static Action action;

		public static Action action_0;

		internal void method_310()
		{
			Class461.smethod_2178();
		}

		internal void method_311()
		{
			Class228.smethod_1324();
		}
	}

	[CompilerGenerated]
	internal sealed class Class92
	{
		public string @string;

		public byte[] array;

		internal void method_312()
		{
			if (false)
			{
				_ = 613502448;
			}
			try
			{
				Class238.smethod_1365(@string, array);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, smethod_115(new byte[31]
				{
					201, 203, 214, 252, 238, 236, 243, 239, 245, 195,
					238, 196, 214, 212, 203, 215, 205, 239, 199, 198,
					193, 230, 205, 195, 207, 200, 213, 195, 156, 208,
					199
				}, 150), 665, smethod_115(new byte[9] { 75, 98, 112, 123, 125, 80, 96, 123, 103 }, 15));
			}
		}

		internal static string smethod_115(byte[] P_0, byte P_1)
		{
			for (int i = 0; i < P_0.Length; i++)
			{
				P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
			}
			return Encoding.UTF8.GetString(P_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class93
	{
		public Class89 class89;

		public bool @bool;

		internal void method_313()
		{
			class89.action_1?.Invoke(@bool);
		}
	}

	internal static Class89? class89;

	internal object @object;

	internal Class88 class88;

	internal bool @bool;

	internal Thread? thread;

	internal volatile bool bool_0;

	internal volatile bool bool_1;

	[CompilerGenerated]
	internal Action<bool>? action_1;

	internal int @int;

	internal int int_0;

	internal int int_1;

	internal int int_2;

	internal int int_3;

	internal int int_4;

	internal long @long;

	internal long long_0;

	internal long long_1;

	internal long long_2;

	internal long long_3;

	internal bool bool_2;

	internal bool bool_3;

	internal bool bool_4;

	internal int int_5;

	internal long long_4;

	internal Queue<Class90> queue_1;

	internal Queue<Class90> queue_1_0;

	internal Queue<Class90> queue_1_1;

	internal Queue<Class90> queue_1_2;

	internal nint nint;

	internal int int_6;

	internal List<Action> list_1;

	internal long long_5;

	internal long long_6;

	internal long long_7;

	internal long long_8;

	internal long long_9;

	internal long long_10;

	internal long long_11;

	internal long long_12;

	internal string? @string;

	internal string? CardId;

	internal int int_7;

	internal volatile bool bool_5;

	internal Queue<(int Index, long Time, bool Held)> queue_1_3;

	internal int int_8;

	internal int int_9;

	internal nint nint_0;

	internal bool bool_6;

	internal int int_10;

	internal long long_13;

	internal long long_14;

	internal int? nullable_1;

	internal const long long_15 = 50L;

	internal long long_16;

	internal bool bool_7;

	internal bool bool_8;

	internal const long long_17 = 100L;

	internal long long_18;

	internal bool bool_9;

	public const int int_11 = 50;

	public const int int_12 = 5000;

	internal Random random;

	[SpecialName]
	public static Class89 smethod_107()
	{
		return class89 ?? (class89 = new Class89());
	}

	[SpecialName]
	public bool method_273()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_274(Action<bool>? P_0)
	{
		if (false)
		{
			_ = 1264002529;
		}
		Action<bool> action = action_1;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_275(Action<bool>? P_0)
	{
		if (false)
		{
			_ = 474015354;
		}
		Class1074.smethod_4823(310861769L);
		Action<bool> action = action_1;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	public Class88 method_276()
	{
		return class88;
	}

	public void method_277()
	{
		Class1070.smethod_4814(1952809180L);
		lock (@object)
		{
			if (!ClientCore.smethod_971())
			{
				if (!ClientCore.smethod_975())
				{
					return;
				}
				@int = (int_0 = (int_1 = (int_2 = (int_3 = 0))));
				int_4 = -1;
				int_6 = 0;
			}
			if (thread == null)
			{
				bool_0 = false;
				thread = new Thread(method_291)
				{
					IsBackground = true,
					Name = smethod_114(new byte[7] { 134, 172, 190, 131, 163, 162, 165 }, 200),
					Priority = ThreadPriority.AboveNormal
				};
				thread.Start();
			}
			bool_1 = true;
		}
	}

	public void method_278()
	{
		Class1072.smethod_4819(1300458917L);
		if (method_273() || Interlocked.Exchange(ref int_7, 1) == 1)
		{
			return;
		}
		Task.Run(delegate
		{
			if (false)
			{
				_ = 523929242;
			}
			Class1069.smethod_4812(521617472L);
			try
			{
				method_277();
			}
			catch (Exception)
			{
			}
			finally
			{
				Interlocked.Exchange(ref int_7, 0);
			}
		});
	}

	public void method_279()
	{
		if (false)
		{
			_ = 1818203600;
		}
		bool_0 = true;
		try
		{
			thread?.Join(500);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, smethod_114(new byte[31]
			{
				45, 47, 58, 16, 2, 0, 23, 11, 17, 39,
				50, 24, 10, 8, 239, 243, 233, 203, 235, 234,
				237, 202, 233, 231, 235, 236, 233, 255, 160, 236,
				227
			}, 114), 126, smethod_114(new byte[7] { 15, 37, 62, 62, 32, 35, 52 }, 75));
		}
		thread = null;
		lock (@object)
		{
			if (ClientCore.smethod_971())
			{
				ClientCore.smethod_983(0);
				ClientCore.smethod_910(false);
				ClientCore.smethod_737(2, false);
				ClientCore.smethod_737(4, false);
				ClientCore.smethod_737(8, false);
				ClientCore.smethod_737(32, false);
				ClientCore.smethod_737(64, false);
				ClientCore.smethod_738(false);
				(int, int)? tuple = ClientCore.smethod_729();
				if (tuple.HasValue)
				{
					int item = tuple.GetValueOrDefault().Item1;
					ClientCore.smethod_730(item);
				}
				while (queue_1.Count > 0 && method_303(queue_1.Peek()))
				{
					queue_1.Dequeue();
				}
				method_304(queue_1_0);
				method_304(queue_1_1);
				method_305();
				ClientCore.smethod_981();
			}
			bool_1 = false;
		}
	}

	public void method_280(bool P_0)
	{
		Class1064.smethod_4800(2042770560L);
		lock (@object)
		{
			@bool = P_0;
		}
	}

	public void method_281(Class88 P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		lock (@object)
		{
			P_0.method_262(class88.method_261());
			P_0.method_264(class88.method_263());
			P_0.method_266(class88.method_265());
			P_0.method_268(class88.method_267());
			P_0.method_270(class88.method_269());
			P_0.method_272(class88.method_271());
			class88 = P_0;
		}
	}

	public void method_282(bool P_0)
	{
		Class1074.smethod_4823(2124154624L);
		lock (@object)
		{
			class88.method_224(P_0);
		}
	}

	public void method_283(bool P_0, bool P_1)
	{
		if (false)
		{
			_ = 780755555;
		}
		lock (@object)
		{
			class88.method_238(P_0);
			class88.method_252(P_1);
		}
	}

	public void method_284(bool P_0)
	{
		Class1083.smethod_4844(132420793L);
		lock (@object)
		{
			class88.method_256(P_0);
		}
	}

	public void method_285(bool P_0, int P_1, bool P_2, int P_3, int P_4, int P_5)
	{
		Class1062.smethod_4796(1640871857L);
		lock (@object)
		{
			class88.method_262(P_0);
			class88.method_264(Math.Clamp(P_1, 50, 5000));
			class88.method_266(Math.Clamp(P_3, 50, 5000));
			class88.method_268(Math.Clamp(P_4, 50, 5000));
			class88.method_270(P_2);
			class88.method_272(Math.Clamp(P_5, 0, 100));
		}
	}

	public void method_286(bool P_0)
	{
		if (false)
		{
			_ = 443918361;
		}
		Class1059.smethod_4790(32753123L);
		lock (@object)
		{
			class88.method_254(P_0);
		}
	}

	public void method_287(bool P_0)
	{
		if (false)
		{
			_ = 171521492;
		}
		lock (@object)
		{
			if (P_0 && !class88.method_257())
			{
				@long = 0L;
			}
			class88.method_258(P_0);
		}
	}

	public void method_288(bool P_0)
	{
		bool_5 = P_0;
	}

	[SpecialName]
	public bool method_289()
	{
		return bool_5;
	}

	public void method_290(bool P_0)
	{
		Class1089.smethod_4857(2130801413L);
		lock (@object)
		{
			class88.method_242(P_0);
		}
	}

	internal void method_291()
	{
		Class1068.smethod_4809(1575172391L);
		try
		{
			ProcessManager.smethod_4392(1u);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, smethod_114(new byte[31]
			{
				254, 254, 237, 193, 209, 209, 200, 218, 194, 246,
				229, 201, 217, 217, 192, 194, 218, 250, 220, 219,
				222, 251, 214, 214, 216, 221, 222, 206, 147, 221,
				204
			}, 161), 231, smethod_114(new byte[3] { 188, 154, 158 }, 238));
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (!bool_0)
		{
			try
			{
				lock (@object)
				{
					method_292(stopwatch.ElapsedMilliseconds);
				}
				method_308();
			}
			catch (Exception ex2)
			{
				string text = ex2.ToString();
				if (text != CardId)
				{
					CardId = default!;
				}
			}
			Thread.Sleep(1);
		}
	}

	internal void method_292(long P_0)
	{
		if (!ClientCore.smethod_971())
		{
			bool_1 = false;
			return;
		}
		nint num = ClientCore.smethod_972();
		Class88 @class = class88;
		if (ClientCore.smethod_160(num + 4096, 4) == null)
		{
			if (++int_6 > 500)
			{
				ClientCore.smethod_981();
				bool_1 = false;
				queue_1.Clear();
				queue_1_0.Clear();
				queue_1_1.Clear();
				queue_1_2.Clear();
			}
			return;
		}
		int_6 = 0;
		method_302(num);
		method_300(num, P_0);
		bool flag = @class.method_225() == 1 && @class.method_255() && @class.method_257();
		if (flag)
		{
			if (@long == 0L)
			{
				@long = P_0;
			}
			if (P_0 - @long > smethod_108(@class))
			{
				@class.method_258(false);
				@long = 0L;
				flag = false;
				method_307(delegate
				{
					Class461.smethod_2178();
				});
			}
		}
		else
		{
			@long = 0L;
		}
		if (@class.method_223() != bool_2)
		{
			long_0 = (long_1 = 0L);
			long_2 = (@class.method_223() ? P_0 : 0);
			bool_2 = @class.method_223();
		}
		bool flag2 = false;
		if (@class.method_225() == 2 && @class.method_223())
		{
			if (long_0 == 0L)
			{
				long_0 = (long_1 = P_0);
			}
			int num2 = ((@class.method_233() > 0) ? @class.method_233() : 80);
			int num3 = ((@class.method_231() > 0) ? @class.method_231() : 120);
			flag2 = (P_0 - long_1) % (num2 + num3) >= num3;
		}
		bool flag3 = @class.method_223() && @class.method_225() == 0 && @class.method_229() > 0;
		if (flag3 && long_2 == 0L)
		{
			long_2 = P_0;
		}
		bool flag4 = @class.method_227() == 1 && ClientCore.smethod_717();
		bool flag5 = ClientCore.smethod_717();
		bool flag6 = flag4 && flag3;
		bool flag7 = flag || (@class.method_223() && (@class.method_225() == 0 || @class.method_225() == 2));
		bool flag8 = @class.method_261() && !flag7;
		if (flag7 != bool_6)
		{
			bool_6 = flag7;
			@class.method_261();
		}
		if (flag8)
		{
			ClientCore.smethod_735();
		}
		int? num4 = ClientCore.smethod_733();
		int num6;
		if (num4.HasValue)
		{
			int valueOrDefault = num4.GetValueOrDefault();
			int? num5 = nullable_1;
			if (num5.HasValue)
			{
				int valueOrDefault2 = num5.GetValueOrDefault();
				num6 = ((valueOrDefault > valueOrDefault2) ? 1 : 0);
				goto IL_02b0;
			}
		}
		num6 = 0;
		goto IL_02b0;
		IL_02b0:
		bool flag9 = (byte)num6 != 0;
		nullable_1 = num4;
		ClientCore.smethod_737(16, flag6);
		ClientCore.smethod_737(4, flag3 && flag5 && !flag4);
		ClientCore.smethod_737(8, flag8 && ClientCore.smethod_717());
		if (ClientCore.smethod_717())
		{
			method_293(P_0, (flag3 && flag5) || flag6, @class, flag8, flag6);
		}
		flag3 = flag3 && !flag5;
		while (queue_1.Count > 30)
		{
			queue_1.Dequeue();
		}
		if (flag3)
		{
			int num7 = @class.method_229();
			long num8 = Math.Max(num7, 150);
			long num9 = P_0 - long_2;
			long num10 = ((num9 < num8) ? (num9 * num7 / num8) : num7);
			while (queue_1.Count > 0 && (P_0 - queue_1.Peek().long_0 >= num10 || queue_1.Count > 20) && method_303(queue_1.Peek()))
			{
				queue_1.Dequeue();
			}
		}
		else
		{
			while (queue_1.Count > 0 && method_303(queue_1.Peek()))
			{
				queue_1.Dequeue();
			}
		}
		bool flag10 = @class.method_239() && @class.method_241();
		if (flag10)
		{
			if (long_3 == 0L)
			{
				long_3 = P_0;
			}
			int num11 = ((@class.method_243() > 0) ? @class.method_243() : 5000);
			if (P_0 - long_3 > num11)
			{
				@class.method_242(false);
				flag10 = false;
				method_307(delegate
				{
					Class228.smethod_1324();
				});
			}
		}
		if (!flag10)
		{
			long_3 = 0L;
		}
		if (@class.method_237() && @class.method_245() > 0)
		{
			if (!bool_3 || int_5 != @class.method_245())
			{
				bool_3 = true;
				int_5 = @class.method_245();
				long_4 = P_0 + int_5;
				method_299(true);
			}
			else if (P_0 >= long_4)
			{
				long_4 = P_0 + int_5;
				method_299(!bool_4);
				if (!bool_4)
				{
					method_304(queue_1_0);
				}
			}
		}
		else if (bool_3)
		{
			bool_3 = false;
			if (bool_4)
			{
				method_299(false);
			}
			method_304(queue_1_0);
		}
		bool flag11 = method_294(P_0, @class, flag8, flag9);
		bool flag12 = flag11 && method_295(P_0);
		ClientCore.smethod_910((flag10 || bool_5) && ClientCore.smethod_906());
		bool flag13 = (@class.method_237() && bool_4) || flag11;
		int num12 = 0;
		if (flag4 && @class.method_223() && @class.method_225() == 0 && @class.method_229() > 0)
		{
			long num13 = Math.Max(@class.method_229(), 150);
			long num14 = P_0 - long_2;
			num12 = (int)((num14 < num13) ? (num14 * @class.method_229() / num13) : @class.method_229());
		}
		method_301(num, flag13, num12, P_0);
		method_306(P_0);
		if (!bool_3 && (!flag11 || flag12) && queue_1_0.Count > 0)
		{
			method_304(queue_1_0);
		}
		while (queue_1_1.Count > 0 && (num12 <= 0 || P_0 - queue_1_1.Peek().long_0 >= num12 || queue_1_1.Count > 3000))
		{
			queue_1_2.Enqueue(queue_1_1.Dequeue());
		}
		method_305();
		bool flag14 = flag || flag2;
		ClientCore.smethod_737(2, flag14 && flag5);
		int num15 = (int)(0x10u | (flag3 ? 1u : 0u) | (uint)((flag14 && !flag5) ? 2 : 0) | (uint)((flag13 || num12 > 0) ? 4 : 0)) | (@bool ? 8 : 0);
		if (num15 != int_4)
		{
			ClientCore.smethod_983(num15);
			int_4 = num15;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 9);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_114(new byte[3] { 112, 103, 52 }, 18));
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_223());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_225());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_229());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
			defaultInterpolatedStringHandler.AppendFormatted(flag4 ? smethod_114(new byte[3] { 165, 169, 170 }, 196) : smethod_114(new byte[4] { 62, 59, 35, 51 }, 83));
			defaultInterpolatedStringHandler.AppendLiteral(smethod_114(new byte[6] { 171, 228, 226, 226, 235, 176 }, 139));
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_114(new byte[7] { 69, 4, 11, 1, 7, 1, 75 }, 101));
			defaultInterpolatedStringHandler.AppendFormatted(flag10);
			defaultInterpolatedStringHandler.AppendLiteral(smethod_114(new byte[9] { 197, 128, 134, 131, 140, 134, 138, 139, 205 }, 229));
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_237());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_487());
			defaultInterpolatedStringHandler.AppendFormatted(@class.method_245());
			defaultInterpolatedStringHandler.AppendLiteral(smethod_114(new byte[7] { 50, 113, 120, 122, 117, 124, 56 }, 18));
			defaultInterpolatedStringHandler.AppendFormatted(@bool);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (text == @string)
			{
				long_11++;
			}
			else
			{
				@string = default!;
			}
		}
	}

	internal static int smethod_108(Class88 P_0)
	{
		Class1068.smethod_4811(475507718L);
		if (P_0.method_259() <= 0)
		{
			return 5000;
		}
		return P_0.method_259();
	}

	internal void method_293(long P_0, bool P_1, Class88 P_2, bool P_3, bool P_4)
	{
		Class1085.smethod_4848(461275381L);
		(int, int)? tuple = ClientCore.smethod_729();
		if (!tuple.HasValue)
		{
			return;
		}
		(int, int) valueOrDefault = tuple.GetValueOrDefault();
		int item = valueOrDefault.Item1;
		int item2 = valueOrDefault.Item2;
		nint num = ClientCore.smethod_718();
		if (num != nint_0)
		{
			nint_0 = default!;
			queue_1_3.Clear();
			int_8 = (int_9 = item2);
			int_10 = -1;
		}
		while (int_8 < item)
		{
			int num2 = int_8++;
			int num3 = ClientCore.smethod_731(num2);
			bool flag = num3 == 18 || num3 == 111;
			queue_1_3.Enqueue((num2, P_0, !flag));
			if (P_3 && int_10 < 0 && ClientCore.smethod_732(num2))
			{
				if (method_296(P_0, P_2))
				{
					int_10 = num2;
					long num4 = ((P_0 < long_14) ? (long_14 - P_0) : method_298(P_2));
					long_13 = P_0 + num4;
					long_14 = long_13;
				}
				else
				{
					ClientCore.smethod_738(false);
				}
			}
		}
		int num5 = int_9;
		if (!P_1)
		{
			num5 = item;
			queue_1_3.Clear();
		}
		else
		{
			long num6 = 0L;
			if (P_1)
			{
				int num7 = P_2.method_229();
				long num8 = Math.Max(num7, 150);
				long num9 = P_0 - long_2;
				num6 = ((num9 < num8) ? (num9 * num7 / num8) : num7);
			}
			int num10 = (P_4 ? 240 : 20);
			while (queue_1_3.Count > 0)
			{
				(int, long, bool) tuple2 = queue_1_3.Peek();
				if ((P_4 || !tuple2.Item3) && P_0 - tuple2.Item2 < num6 && item - tuple2.Item1 <= num10)
				{
					break;
				}
				num5 = queue_1_3.Dequeue().Index + 1;
			}
		}
		if (int_10 >= 0)
		{
			if (P_3 && P_0 < long_13)
			{
				num5 = Math.Min(num5, int_10);
			}
			else
			{
				int_10 = -1;
				ClientCore.smethod_738(false);
			}
		}
		if (num5 != int_9)
		{
			int_9 = num5;
			ClientCore.smethod_730(num5);
		}
	}

	internal bool method_294(long P_0, Class88 P_1, bool P_2, bool P_3)
	{
		Class1080.smethod_4839(1783276273L);
		if (!P_2)
		{
			long_14 = 0L;
			return false;
		}
		if (P_3 && P_0 >= long_14 && method_296(P_0, P_1))
		{
			long_14 = P_0 + method_298(P_1);
		}
		return P_0 < long_14;
	}

	internal bool method_295(long P_0)
	{
		Class1076.smethod_4828(984767810L);
		bool flag = (ProcessManager.smethod_4325(1) & 0x8000) != 0;
		bool flag2 = ClientCore.smethod_1002();
		if ((flag && !bool_7) || (flag2 && !bool_8))
		{
			if (P_0 >= long_16)
			{
				_ = long_14;
			}
			long_16 = P_0 + 50;
		}
		bool_7 = default!;
		bool_8 = flag2;
		return P_0 < long_16;
	}

	internal bool method_296(long P_0, Class88 P_1)
	{
		if (P_0 < long_18)
		{
			return bool_9;
		}
		bool_9 = method_297(P_1);
		long_18 = P_0 + 100;
		return bool_9;
	}

	internal bool method_297(Class88 P_0)
	{
		Class1067.smethod_4808(950449911L);
		if (P_0.method_271() < 100)
		{
			return random.Next(100) < P_0.method_271();
		}
		return true;
	}

	internal int method_298(Class88 P_0)
	{
		if (false)
		{
			_ = 1133744234;
		}
		Class1087.smethod_4853(1048840133L);
		return Math.Clamp((P_0.method_269() && P_0.method_267() > P_0.method_265()) ? random.Next(P_0.method_265(), P_0.method_267() + 1) : P_0.method_263(), 50, 5000);
	}

	internal void method_299(bool P_0)
	{
		Class1063.smethod_4797(1491619570L);
		bool_4 = P_0;
		method_307(delegate
		{
			action_1?.Invoke(P_0);
		});
	}

	internal static nint smethod_109(nint P_0, int P_1, int P_2, int P_3)
	{
		Class1077.smethod_4832(1438765525L);
		return P_0 + P_1 + (P_3 & (P_2 - 1)) * 2048;
	}

	internal static byte[]? smethod_110(nint P_0)
	{
		byte[] array = ClientCore.smethod_160(P_0, 96);
		if (array == null || BitConverter.ToInt32(array, 0) != 1)
		{
			return null;
		}
		int num = BitConverter.ToInt32(array, 4);
		if (num < 0 || num > 1952)
		{
			num = 0;
		}
		byte[] array2 = ((num > 0) ? ClientCore.smethod_160(P_0 + 96, num) : Array.Empty<byte>());
		if (array2 == null)
		{
			return null;
		}
		byte[] array3 = new byte[96 + num];
		array.CopyTo(array3, 0);
		array2.CopyTo(array3, 96);
		return array3;
	}

	internal static Class90 smethod_111(byte[] P_0, long P_1)
	{
		int length = BitConverter.ToInt32(P_0, 4);
		int length2 = Math.Clamp(BitConverter.ToInt32(P_0, 20), 0, 64);
		return new Class90
		{
			array = P_0.AsSpan(96, length).ToArray(),
			array_0 = P_0.AsSpan(24, length2).ToArray(),
			@long = BitConverter.ToInt64(P_0, 8),
			@int = BitConverter.ToInt32(P_0, 16),
			long_0 = P_1
		};
	}

	internal void method_300(nint P_0, long P_1)
	{
		if (false)
		{
			_ = 1043076253;
		}
		for (int i = 0; i < 256; i++)
		{
			nint num = smethod_109(P_0, 8192, 256, @int);
			byte[] array = smethod_110(num);
			if (array != null)
			{
				queue_1.Enqueue(smethod_111(array, P_1));
				ClientCore.smethod_164(num, new byte[4]);
				@int++;
				long_5++;
				continue;
			}
			break;
		}
	}

	internal void method_301(nint P_0, bool P_1, int P_2, long P_3)
	{
		for (int i = 0; i < 256; i++)
		{
			nint num = smethod_109(P_0, 663552, 256, int_1);
			byte[] array = smethod_110(num);
			if (array != null)
			{
				if (P_1)
				{
					queue_1_0.Enqueue(smethod_111(array, 0L));
				}
				else if (P_2 > 0)
				{
					queue_1_1.Enqueue(smethod_111(array, P_3));
				}
				else
				{
					queue_1_2.Enqueue(smethod_111(array, 0L));
				}
				ClientCore.smethod_164(num, new byte[4]);
				int_1++;
				long_7++;
				continue;
			}
			break;
		}
	}

	internal void method_302(nint P_0)
	{
		Class1084.smethod_4847(359339629L);
		for (int i = 0; i < 64; i++)
		{
			nint num = smethod_109(P_0, 1712128, 64, int_3);
			byte[] array = smethod_110(num);
			if (array == null)
			{
				break;
			}
			string @string = ((BitConverter.ToInt32(array, 8) == 1) ? smethod_114(new byte[4] { 229, 242, 246, 253 }, 182) : smethod_114(new byte[4] { 77, 101, 98, 116 }, 31));
			byte[] array2 = array.AsSpan(96, BitConverter.ToInt32(array, 4)).ToArray();
			ClientCore.smethod_164(num, new byte[4]);
			int_3++;
			long_9++;
			Task.Run(delegate
			{
				if (false)
				{
					_ = 613502448;
				}
				try
				{
					Class238.smethod_1365(@string, array2);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, Class92.smethod_115(new byte[31]
					{
						201, 203, 214, 252, 238, 236, 243, 239, 245, 195,
						238, 196, 214, 212, 203, 215, 205, 239, 199, 198,
						193, 230, 205, 195, 207, 200, 213, 195, 156, 208,
						199
					}, (byte)150), 665, Class92.smethod_115(new byte[9] { 75, 98, 112, 123, 125, 80, 96, 123, 103 }, (byte)15));
				}
			});
		}
	}

	internal bool method_303(Class90 P_0)
	{
		if (false)
		{
			_ = 2115319007;
		}
		Class1083.smethod_4845(1790604101L);
		nint num = ClientCore.smethod_972();
		if (num == IntPtr.Zero)
		{
			return false;
		}
		nint num2 = smethod_109(num, 532480, 64, int_0);
		byte[] array = ClientCore.smethod_160(num2, 4);
		if (array == null || BitConverter.ToInt32(array, 0) != 0)
		{
			return false;
		}
		smethod_112(num2, P_0);
		ClientCore.smethod_164(num2, BitConverter.GetBytes(1));
		int_0++;
		long_6++;
		return true;
	}

	internal static void smethod_112(nint P_0, Class90 P_1)
	{
		if (false)
		{
			_ = 765928779;
		}
		byte[] array = new byte[92 + P_1.array.Length];
		BitConverter.GetBytes(P_1.array.Length).CopyTo(array, 0);
		BitConverter.GetBytes(P_1.@long).CopyTo(array, 4);
		BitConverter.GetBytes(P_1.@int).CopyTo(array, 12);
		BitConverter.GetBytes(P_1.array_0.Length).CopyTo(array, 16);
		P_1.array_0.CopyTo(array, 20);
		P_1.array.CopyTo(array, 92);
		ClientCore.smethod_164(P_0 + 4, array);
	}

	internal void method_304(Queue<Class90> P_0)
	{
		Class1055.smethod_4779(2102547077L);
		while (P_0.Count > 0)
		{
			queue_1_2.Enqueue(P_0.Dequeue());
		}
	}

	internal void method_305()
	{
		Class1075.smethod_4827(1973234123L);
		if (nint != IntPtr.Zero && ProcessManager.smethod_4370(nint, 0u) == 0)
		{
			ProcessManager.smethod_4365(nint);
			nint = IntPtr.Zero;
		}
		nint num = ClientCore.smethod_972();
		if (num == IntPtr.Zero)
		{
			return;
		}
		bool flag = false;
		while (queue_1_2.Count > 0)
		{
			nint num2 = smethod_109(num, 1187840, 256, int_2);
			byte[] array = ClientCore.smethod_160(num2, 4);
			if (array == null || BitConverter.ToInt32(array, 0) != 0)
			{
				break;
			}
			smethod_112(num2, queue_1_2.Dequeue());
			ClientCore.smethod_164(num2, BitConverter.GetBytes(1));
			int_2++;
			long_8++;
			flag = true;
		}
		if (!flag && nint == IntPtr.Zero)
		{
			int? num3 = ClientCore.smethod_982();
			if (num3.HasValue)
			{
				int valueOrDefault = num3.GetValueOrDefault();
				if (valueOrDefault != int_2)
				{
					flag = true;
				}
			}
		}
		if (flag && nint == IntPtr.Zero && ClientCore.smethod_973() != IntPtr.Zero)
		{
			nint = ProcessManager.smethod_4369(ClientCore.smethod_180(), IntPtr.Zero, 0u, ClientCore.smethod_973(), IntPtr.Zero, 0u, out var _);
			if (nint != IntPtr.Zero)
			{
				long_10++;
			}
		}
	}

	internal static string smethod_113(int P_0)
	{
		List<string> list = new List<string>();
		if ((P_0 & 1) != 0)
		{
			list.Add(smethod_114(new byte[11]
			{
				81, 97, 102, 112, 68, 105, 121, 126, 126, 126,
				104
			}, 3));
		}
		if ((P_0 & 2) != 0)
		{
			list.Add(smethod_114(new byte[8] { 76, 122, 67, 87, 102, 81, 75, 85 }, 30));
		}
		if ((P_0 & 4) != 0)
		{
			list.Add(smethod_114(new byte[11]
			{
				254, 203, 193, 212, 242, 211, 195, 192, 192, 196,
				210
			}, 173));
		}
		if ((P_0 & 8) != 0)
		{
			list.Add(smethod_114(new byte[9] { 107, 92, 84, 95, 126, 81, 81, 92, 43 }, 56));
		}
		if ((P_0 & 0x10) != 0)
		{
			list.Add(smethod_114(new byte[4] { 204, 252, 231, 251 }, 136));
		}
		if (list.Count != 0)
		{
			return string.Join(StringDecryptor.Decode_488(), list);
		}
		return smethod_114(new byte[4] { 180, 180, 178, 184 }, 218);
	}

	internal void method_306(long P_0)
	{
		Class1063.smethod_4798(1513100698L);
		if (P_0 - long_12 < 5000)
		{
			return;
		}
		long_12 = P_0;
		if (class88.method_227() == 1 && class88.method_223())
		{
			(int, int)? tuple = ClientCore.smethod_729();
			if (tuple.HasValue)
			{
				tuple.GetValueOrDefault();
			}
		}
		if (long_5 + long_6 + long_7 + long_8 + long_11 != 0L || queue_1.Count + queue_1_0.Count != 0)
		{
			long_5 = (long_6 = (long_7 = (long_8 = (long_9 = (long_10 = (long_11 = 0L))))));
		}
	}

	internal void method_307(Action P_0)
	{
		list_1.Add(P_0);
	}

	internal void method_308()
	{
		if (false)
		{
			_ = 1661714381;
		}
		Action[] array;
		lock (@object)
		{
			if (list_1.Count == 0)
			{
				return;
			}
			array = list_1.ToArray();
			list_1.Clear();
		}
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		Action[] array2 = array;
		foreach (Action action in array2)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke(action);
				continue;
			}
			try
			{
				action();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, smethod_114(new byte[31]
				{
					66, 66, 81, 69, 85, 85, 76, 86, 78, 122,
					105, 77, 93, 93, 68, 94, 70, 102, 64, 95,
					90, 127, 82, 90, 84, 81, 82, 74, 23, 89,
					72
				}, 29), 770, smethod_114(new byte[10] { 92, 114, 110, 120, 91, 105, 69, 79, 86, 80 }, 26));
			}
		}
	}

	public Class89()
	{
		Class1056.smethod_4781(720187162L);
		@object = new object();
		class88 = new Class88();
		int_4 = -1;
		queue_1 = new Queue<Class90>();
		queue_1_0 = new Queue<Class90>();
		queue_1_1 = new Queue<Class90>();
		queue_1_2 = new Queue<Class90>();
		list_1 = new List<Action>();
		queue_1_3 = new Queue<(int, long, bool)>();
		int_10 = -1;
		random = new Random();
	}

	[CompilerGenerated]
	internal void method_309()
	{
		if (false)
		{
			_ = 523929242;
		}
		Class1069.smethod_4812(521617472L);
		try
		{
			method_277();
		}
		catch (Exception)
		{
		}
		finally
		{
			Interlocked.Exchange(ref int_7, 0);
		}
	}

	internal static string smethod_114(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
