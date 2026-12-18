using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;

namespace ns3;

internal static class MathUtility
{
	public sealed class Class858(string P_0, int P_1, Func<bool> P_2, Func<CancellationToken, Task<bool>> P_3) : IEquatable<Class858>
	{
		[CompilerGenerated]
		internal string @string = P_0;

		[CompilerGenerated]
		internal int @int = P_1;

		[CompilerGenerated]
		internal Func<bool> func_1 = P_2;

		[CompilerGenerated]
		internal Func<CancellationToken, Task<bool>> func_2 = P_3;

		[CompilerGenerated]
		internal Type property_436
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class858);
			}
		}


		[SpecialName]
		[CompilerGenerated]
		public string method_2118()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2119(string P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_2120()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2121(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_2122()
		{
			return func_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2123(Func<bool> P_0)
		{
			func_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<CancellationToken, Task<bool>> method_2124()
		{
			return func_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2125(Func<CancellationToken, Task<bool>> P_0)
		{
			func_2 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3823());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2126(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_2126(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_1260());
			P_0.Append((object?)method_2118());
			P_0.Append(StringDecryptor.Decode_3824());
			P_0.Append(method_2120().ToString());
			P_0.Append(StringDecryptor.Decode_3825());
			P_0.Append(method_2122());
			P_0.Append(StringDecryptor.Decode_3693());
			P_0.Append(method_2124());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class858? P_0, Class858? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class858? P_0, Class858? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(property_436) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<Func<bool>>.Default.GetHashCode(func_1)) * -1521134295 + EqualityComparer<Func<CancellationToken, Task<bool>>>.Default.GetHashCode(func_2);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class858);
		}

		[CompilerGenerated]
		public bool Equals(Class858? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_436 == P_0.property_436 && EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<Func<bool>>.Default.Equals(func_1, P_0.func_1))
				{
					return EqualityComparer<Func<CancellationToken, Task<bool>>>.Default.Equals(func_2, P_0.func_2);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class858 method_2127()
		{
			return this;
		}


		[CompilerGenerated]
		public void method_2128(out string P_0, out int P_1, out Func<bool> P_2, out Func<CancellationToken, Task<bool>> P_3)
		{
			P_0 = method_2118();
			P_1 = method_2120();
			P_2 = method_2122();
			P_3 = method_2124();
		}
	}

	public enum Enum42
	{
		enum42,
		enum42_0
	}

	internal sealed class Class859(ProcessManager.Struct393? P_0) : IDisposable
	{
		[CompilerGenerated]
		internal ProcessManager.Struct393? nullable_1 = P_0;

		public void Dispose()
		{
			MathUtility.nullable_1 = null;
			if (!ThreadWorker.sproperty_11.method_2210())
			{
				ProcessManager.Struct393? @struct = P_0;
				if (@struct.HasValue)
				{
					ProcessManager.Struct393 valueOrDefault = @struct.GetValueOrDefault();
					ProcessManager.smethod_4311(ref valueOrDefault);
					return;
				}
			}
			ProcessManager.smethod_4310(IntPtr.Zero);
		}
	}

	internal sealed class Class860(ProcessManager.Struct393? P_0) : IDisposable
	{
		[CompilerGenerated]
		internal ProcessManager.Struct393? nullable_1 = P_0;

		public void Dispose()
		{
			ProcessManager.Struct393? @struct = P_0;
			if (@struct.HasValue)
			{
				ProcessManager.Struct393 valueOrDefault = @struct.GetValueOrDefault();
				ProcessManager.smethod_4311(ref valueOrDefault);
			}
			else
			{
				ProcessManager.smethod_4310(IntPtr.Zero);
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class861
	{
		public static readonly Class861 class861 = new Class861();

		public static Func<bool> func_1 = default!;

		public static Func<bool> func_1_0;

		public static Comparison<Class858> comparison_1;

		public static Func<bool> func_1_1;

		public static Func<bool> func_1_2;

		public static Func<bool> func_1_3;

		internal bool method_2129()
		{
			return ThreadWorker.sproperty_11.method_2210();
		}

		internal bool method_2130()
		{
			if (ThreadWorker.sproperty_11.method_2210() && !smethod_4022())
			{
				return smethod_4020() == 3;
			}
			return true;
		}

		internal int method_2131(Class858 P_0, Class858 P_1)
		{
			return P_0.method_2120().CompareTo(P_1.method_2120());
		}

		internal bool method_2132()
		{
			return ClientCore.smethod_698();
		}

		internal bool method_2133()
		{
			return !ClientCore.smethod_698();
		}

		internal bool method_2134()
		{
			return !ThreadWorker.sproperty_11.method_2210();
		}
	}

	[CompilerGenerated]
	internal sealed class Class862
	{
		public Class858 class858;

		internal bool method_2135(Class858 P_0)
		{
			return P_0.method_2118() == class858.method_2118();
		}
	}

	[CompilerGenerated]
	internal sealed class Class863
	{
		public string @string = default!;

		internal bool method_2136(Class858 P_0)
		{
			return P_0.method_2118() == @string;
		}
	}

	internal const int @int = 176;

	internal const int int_0 = 166;

	internal const int int_1 = 18;

	internal const int int_2 = 84;

	internal const int int_3 = 142;

	internal const int int_4 = 8;

	internal const short @short = 160;

	public const int int_5 = 1;

	public const int int_6 = 2;

	public const int int_7 = 3;

	internal const double @double = 75.0;

	internal const double double_0 = 2.0;

	public static readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1, 1);

	internal const long @long = 400L;

	internal static long long_0 = -4611686018427387904L;

	internal static bool @bool;

	internal static volatile bool bool_0;

	internal static bool bool_1;

	internal static long long_1;

	internal static int int_8 = 1;

	internal static readonly object @object = new object();

	internal const long long_2 = 150L;

	internal const long long_3 = 60L;

	internal const long long_4 = 350L;

	internal const int int_9 = 4;

	internal static bool bool_2;

	internal static long long_5;

	internal static bool bool_3;

	internal static long long_6 = -4611686018427387904L;

	internal static readonly List<Class858> list_1 = new List<Class858>();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static volatile bool bool_4;

	internal const int int_10 = 300;

	internal const int int_11 = 250;

	internal const int int_12 = 20;

	internal const int int_13 = 8;

	internal const int int_14 = 16;

	internal const int int_15 = 16;

	internal static (int X, int Y)? nullable_1;

	internal const int int_16 = 49153;

	internal const int int_17 = 76;

	internal const int int_18 = 77;

	internal const int int_19 = 78;

	internal const int int_20 = 79;

	internal const int int_21 = 8;

	internal const int int_22 = 8;

	internal const int int_23 = 16;

	public static int smethod_4020()
	{
		int num = ClientCore.smethod_639();
		if (num == 0 && ThreadWorker.sproperty_11.method_2210())
		{
			if (!bool_3)
			{
				bool_3 = true;
			}
			return 2;
		}
		if (num != 0)
		{
			bool_3 = false;
		}
		return num;
	}

	public static string smethod_4021()
	{
		long tickCount = Environment.TickCount64;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 7);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2936());
		defaultInterpolatedStringHandler.AppendFormatted(ThreadWorker.sproperty_11.method_2210());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2937());
		defaultInterpolatedStringHandler.AppendFormatted(smethod_4024());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
		defaultInterpolatedStringHandler.AppendFormatted(tickCount - long_1);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2938());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2939());
		string value;
		if (!bool_2)
		{
			value = StringDecryptor.Decode_2429();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(tickCount - long_5);
			defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_2940());
			value = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2941());
		defaultInterpolatedStringHandler.AppendFormatted(smethod_4020());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_16());
		defaultInterpolatedStringHandler.AppendFormatted(ClientCore.smethod_640());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2942());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2943());
		defaultInterpolatedStringHandler.AppendFormatted(bool_1);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[SpecialName]
	public static bool smethod_4022()
	{
		long tickCount = Environment.TickCount64;
		if (!ThreadWorker.sproperty_11.method_2210() || smethod_4024() || tickCount - long_1 < 150)
		{
			return false;
		}
		smethod_4025(tickCount);
		if ((!bool_2 || tickCount - long_5 < 60) && tickCount - long_1 < 350)
		{
			return false;
		}
		int num = smethod_4020();
		if (num != 1 && num != 2)
		{
			return false;
		}
		int_8 = default!;
		return true;
	}

	[SpecialName]
	public static bool smethod_4023()
	{
		if (bool_0)
		{
			return !smethod_4024();
		}
		return false;
	}

	[SpecialName]
	public static bool smethod_4024()
	{
		return GuiOverlayManager.Instance.OverlayShown;
	}

	internal static void smethod_4025(long P_0)
	{
		if (bool_2)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || !ProcessManager.smethod_4326(out var @struct))
		{
			return;
		}
		(int, int)? tuple2 = nullable_1;
		if (tuple2.HasValue)
		{
			(int, int) valueOrDefault = tuple2.GetValueOrDefault();
			if (Math.Abs(@struct.@int - valueOrDefault.Item1) <= 1 && Math.Abs(@struct.int_0 - valueOrDefault.Item2) <= 1)
			{
				bool_2 = true;
				long_5 = P_0;
				return;
			}
		}
		int num = tuple.Value.Item1 + tuple.Value.Item3 / 2;
		int num2 = tuple.Value.Item2 + tuple.Value.Item4 / 2;
		if (Math.Abs(@struct.@int - num) <= 4 && Math.Abs(@struct.int_0 - num2) <= 4)
		{
			bool_2 = true;
			long_5 = P_0;
		}
	}

	public static void smethod_4026(bool P_0)
	{
		lock (@object)
		{
			long tickCount = Environment.TickCount64;
			short num = UtilityHelper.smethod_4012(smethod_4052());
			if (num != 0 && (ProcessManager.smethod_4325(num) & 0x8001) != 0)
			{
				long_0 = tickCount;
			}
			if (P_0 && !@bool)
			{
				bool_1 = tickCount - long_0 <= 400 && tickCount - Interlocked.Read(in long_6) > 1000;
				long_1 = tickCount;
				bool_2 = false;
			}
			if (P_0)
			{
				smethod_4025(tickCount);
			}
			if (!P_0)
			{
				bool_1 = false;
			}
			bool_0 = bool_1 && smethod_4020() != 3;
			@bool = P_0;
		}
	}

	public static bool smethod_4027()
	{
		if ((ProcessManager.smethod_4325(1) & 0x8000) == 0)
		{
			return (ProcessManager.smethod_4325(2) & 0x8000) != 0;
		}
		return true;
	}

	public static async Task<bool> smethod_4028(CancellationToken P_0)
	{
		if (smethod_4024())
		{
			return false;
		}
		string text = smethod_4052();
		for (int i = 0; i < 2; i++)
		{
			if (Class327.smethod_1652())
			{
				bool_4 = true;
				return false;
			}
			Interlocked.Exchange(ref long_6, Environment.TickCount64);
			await MemoryPool.smethod_4018(text, 25, P_0).ConfigureAwait(continueOnCapturedContext: false);
			if (await smethod_4053(() => ThreadWorker.sproperty_11.method_2210(), 500, P_0).ConfigureAwait(continueOnCapturedContext: false))
			{
				lock (@object)
				{
					long_1 = Environment.TickCount64;
					bool_2 = false;
				}
				await smethod_4053(() => !ThreadWorker.sproperty_11.method_2210() || smethod_4022() || smethod_4020() == 3, 800, P_0).ConfigureAwait(continueOnCapturedContext: false);
				if (smethod_4022())
				{
					return true;
				}
				await smethod_4036().ConfigureAwait(continueOnCapturedContext: false);
				return false;
			}
		}
		return false;
	}

	public static void smethod_4029(Class858 P_0)
	{
		lock (list_1)
		{
			list_1.RemoveAll((Class858 @class) => @class.method_2118() == P_0.method_2118());
			list_1.Add(P_0);
			list_1.Sort((Class858 @class, Class858 class2) => @class.method_2120().CompareTo(class2.method_2120()));
		}
	}

	public static void smethod_4030(string P_0)
	{
		lock (list_1)
		{
			list_1.RemoveAll((Class858 @class) => @class.method_2118() == P_0);
		}
	}

	[SpecialName]
	public static bool smethod_4031()
	{
		return Volatile.Read(in cancellationTokenSource) != null;
	}

	[SpecialName]
	public static bool smethod_4032()
	{
		return bool_4;
	}

	public static bool smethod_4033()
	{
		CancellationTokenSource cancellationTokenSource = Volatile.Read(in MathUtility.cancellationTokenSource);
		if (cancellationTokenSource == null || cancellationTokenSource.IsCancellationRequested)
		{
			return false;
		}
		bool_4 = true;
		try
		{
			cancellationTokenSource.Cancel();
		}
		catch (ObjectDisposedException)
		{
			return false;
		}
		return true;
	}

	public static async Task<bool> smethod_4034(string P_0, Func<CancellationToken, Task<bool>> P_1, CancellationToken P_2, IDisposable? preAim = null)
	{
		ProcessManager.smethod_4326(out var @struct);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_2);
		CancellationToken token = cancellationTokenSource.Token;
		bool_4 = false;
		Volatile.Write(ref MathUtility.cancellationTokenSource, cancellationTokenSource);
		bool result;
		try
		{
			_ = 3;
			try
			{
				flag = await smethod_4028(token).ConfigureAwait(continueOnCapturedContext: false);
				preAim?.Dispose();
				preAim = null;
				if (!flag)
				{
					result = false;
				}
				else
				{
					Class858[] array;
					lock (list_1)
					{
						array = list_1.ToArray();
					}
					Class858[] array2 = array;
					foreach (Class858 @class in array2)
					{
						if (!ThreadWorker.sproperty_11.method_2210() || smethod_4024())
						{
							break;
						}
						if (@class.method_2118() == P_0)
						{
							flag2 = await P_1(token).ConfigureAwait(continueOnCapturedContext: false);
							flag3 = true;
							continue;
						}
						bool flag4;
						try
						{
							flag4 = @class.method_2122()();
						}
						catch (Exception ex)
						{
							MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2947(), 232, StringDecryptor.Decode_3826());
							continue;
						}
						if (flag4)
						{
							try
							{
								await @class.method_2124()(token).ConfigureAwait(continueOnCapturedContext: false);
							}
							catch (OperationCanceledException)
							{
								throw;
							}
							catch (Exception)
							{
							}
						}
					}
					if (!flag3 && ThreadWorker.sproperty_11.method_2210())
					{
						flag2 = await P_1(token).ConfigureAwait(continueOnCapturedContext: false);
					}
					result = flag2;
				}
			}
			catch (OperationCanceledException) when (!P_2.IsCancellationRequested)
			{
				result = false;
			}
		}
		finally
		{
			preAim?.Dispose();
			if (token.IsCancellationRequested)
			{
				await smethod_4035(flag).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (flag)
			{
				await smethod_4036().ConfigureAwait(continueOnCapturedContext: false);
			}
			ProcessManager.smethod_4314(@struct.@int, @struct.int_0);
			Volatile.Write(ref MathUtility.cancellationTokenSource, null);
		}
		return result;
	}

	internal static async Task smethod_4035(bool P_0)
	{
		bool flag = !P_0;
		if (flag)
		{
			flag = !(await smethod_4053(() => ClientCore.smethod_698(), 300, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return;
		}
		for (int num = 0; num < 2; num++)
		{
			if (!ClientCore.smethod_698())
			{
				break;
			}
			await MemoryPool.smethod_4018(smethod_4052(), 15, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			await smethod_4053(() => !ClientCore.smethod_698(), 250, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public static async Task smethod_4036()
	{
		if (ThreadWorker.sproperty_11.method_2210())
		{
			await MemoryPool.smethod_4018(smethod_4052(), 25, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			await smethod_4053(() => !ThreadWorker.sproperty_11.method_2210(), 500, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public static async Task<bool> smethod_4037(int P_0, int P_1, CancellationToken P_2)
	{
		int num = 0;
		if (!ProcessManager.smethod_4326(out var @struct) || Math.Abs(@struct.@int - P_0) > 1 || Math.Abs(@struct.int_0 - P_1) > 1)
		{
			await smethod_4043(P_0, P_1, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			smethod_4042(P_0, P_1);
		}
		for (int i = 0; i < 8; i++)
		{
			await Task.Delay(20, P_2).ConfigureAwait(continueOnCapturedContext: false);
			if (ProcessManager.smethod_4326(out var struct2) && Math.Abs(struct2.@int - P_0) <= 1 && Math.Abs(struct2.int_0 - P_1) <= 1)
			{
				int num2 = num + 1;
				num = num2;
				if (num2 >= 2)
				{
					return true;
				}
			}
			else
			{
				num = 0;
				smethod_4042(P_0, P_1);
			}
		}
		return false;
	}

	public static async Task smethod_4038(int P_0, int P_1, Enum42 P_2, int P_3, CancellationToken P_4)
	{
		if (!(await smethod_4037(P_0, P_1, P_4).ConfigureAwait(continueOnCapturedContext: false)))
		{
			ProcessManager.smethod_4326(out var _);
			return;
		}
		try
		{
			using (smethod_4045(P_0, P_1))
			{
				await Task.Delay(Math.Max(30, P_3), P_4).ConfigureAwait(continueOnCapturedContext: false);
				MemoryPool.smethod_4017(160, true);
				await Task.Delay(30, P_4).ConfigureAwait(continueOnCapturedContext: false);
				MemoryPool.smethod_4015((P_2 == Enum42.enum42) ? 2 : 8);
				await Task.Delay(30, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				MemoryPool.smethod_4015((P_2 == Enum42.enum42) ? 4 : 16);
				await Task.Delay(30, P_4).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		finally
		{
			MemoryPool.smethod_4017(160, false);
		}
	}

	public static async Task<bool> smethod_4039(int P_0, int P_1, Enum42 P_2, int P_3, CancellationToken P_4)
	{
		if (!(await smethod_4037(P_0, P_1, P_4).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		using (smethod_4045(P_0, P_1))
		{
			await Task.Delay(Math.Max(15, P_3), P_4).ConfigureAwait(continueOnCapturedContext: false);
			MemoryPool.smethod_4015((P_2 == Enum42.enum42) ? 2 : 8);
			await Task.Delay(30, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			MemoryPool.smethod_4015((P_2 == Enum42.enum42) ? 4 : 16);
			await Task.Delay(20, P_4).ConfigureAwait(continueOnCapturedContext: false);
		}
		return true;
	}

	public static async Task<bool> smethod_4040(int P_0, int P_1, Enum42 P_2, bool P_3, int P_4, bool P_5, CancellationToken P_6)
	{
		if (P_5)
		{
			if (!(await smethod_4037(P_0, P_1, P_6).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return false;
			}
		}
		else
		{
			smethod_4042(P_0, P_1);
		}
		if (P_3)
		{
			MemoryPool.smethod_4017(160, true);
		}
		try
		{
			using (smethod_4045(P_0, P_1))
			{
				if (P_4 > 0 || P_3)
				{
					await Task.Delay(Math.Max(P_3 ? 16 : 0, P_4), P_6).ConfigureAwait(continueOnCapturedContext: false);
				}
				MemoryPool.smethod_4015((P_2 == Enum42.enum42) ? 2 : 8);
				await Task.Delay(16, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				MemoryPool.smethod_4015((P_2 == Enum42.enum42) ? 4 : 16);
			}
		}
		finally
		{
			if (P_3)
			{
				MemoryPool.smethod_4017(160, false);
			}
		}
		return true;
	}

	public static async Task smethod_4041(IReadOnlyList<(int X, int Y)> points, Enum42 P_1, Func<int> P_2, int P_3, CancellationToken P_4)
	{
		if (points.Count == 0)
		{
			return;
		}
		int num = ((P_1 == Enum42.enum42) ? 2 : 8);
		int num2 = ((P_1 == Enum42.enum42) ? 4 : 16);
		if (!(await smethod_4037(points[0].X, points[0].Y, P_4).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return;
		}
		using (smethod_4045(points[0].X, points[0].Y))
		{
			await Task.Delay(Math.Max(0, P_3), P_4).ConfigureAwait(continueOnCapturedContext: false);
		}
		MemoryPool.smethod_4017(160, true);
		try
		{
			await Task.Delay(15, P_4).ConfigureAwait(continueOnCapturedContext: false);
			foreach (var (num3, num4) in points)
			{
				smethod_4042(num3, num4);
				using (smethod_4045(num3, num4))
				{
					await Task.Delay(Math.Max(16, P_2()), P_4).ConfigureAwait(continueOnCapturedContext: false);
					MemoryPool.smethod_4015(num);
					await Task.Delay(16, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					MemoryPool.smethod_4015(num2);
				}
			}
			await Task.Delay(10, P_4).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			MemoryPool.smethod_4017(160, false);
		}
	}

	internal static void smethod_4042(int P_0, int P_1)
	{
		int num = ProcessManager.smethod_4313(76);
		int num2 = ProcessManager.smethod_4313(77);
		int num3 = Math.Max(1, ProcessManager.smethod_4313(78) - 1);
		int num4 = Math.Max(1, ProcessManager.smethod_4313(79) - 1);
		MemoryPool.smethod_4015(49153, (int)Math.Round((double)(P_0 - num) * 65535.0 / (double)num3), (int)Math.Round((double)(P_1 - num2) * 65535.0 / (double)num4));
		MemoryPool.smethod_4015(1, 1);
		MemoryPool.smethod_4015(1, -1);
		ProcessManager.smethod_4314(P_0, P_1);
	}

	public static async Task smethod_4043(int P_0, int P_1, CancellationToken P_2)
	{
		int num = ProcessManager.smethod_4313(76);
		int num2 = ProcessManager.smethod_4313(77);
		int num3 = Math.Max(1, ProcessManager.smethod_4313(78) - 1);
		int num4 = Math.Max(1, ProcessManager.smethod_4313(79) - 1);
		int num5 = (int)Math.Round((double)(P_0 - num) * 65535.0 / (double)num3);
		int num6 = (int)Math.Round((double)(P_1 - num2) * 65535.0 / (double)num4);
		MemoryPool.smethod_4015(49153, num5, num6);
		await Task.Delay(15, P_2).ConfigureAwait(continueOnCapturedContext: false);
		MemoryPool.smethod_4015(1, 1);
		await Task.Delay(10, P_2).ConfigureAwait(continueOnCapturedContext: false);
		MemoryPool.smethod_4015(1, -1);
		ProcessManager.smethod_4314(P_0, P_1);
	}

	public static IDisposable smethod_4044(int P_0, int P_1)
	{
		ProcessManager.Struct393 value;
		bool num = ProcessManager.smethod_4312(out value);
		ProcessManager.smethod_4314(P_0, P_1);
		nullable_1 = (P_0, P_1);
		ProcessManager.Struct393 @struct = new ProcessManager.Struct393
		{
			@int = P_0 - 1,
			int_0 = P_1 - 1,
			int_1 = P_0 + 2,
			int_2 = P_1 + 2
		};
		ProcessManager.smethod_4311(ref @struct);
		return new Class859(num ? new ProcessManager.Struct393?(value) : ((ProcessManager.Struct393?)null));
	}

	internal static IDisposable smethod_4045(int P_0, int P_1)
	{
		ProcessManager.Struct393 value;
		bool num = ProcessManager.smethod_4312(out value);
		ProcessManager.Struct393 @struct = new ProcessManager.Struct393
		{
			@int = P_0 - 1,
			int_0 = P_1 - 1,
			int_1 = P_0 + 2,
			int_2 = P_1 + 2
		};
		ProcessManager.smethod_4311(ref @struct);
		return new Class860(num ? new ProcessManager.Struct393?(value) : ((ProcessManager.Struct393?)null));
	}

	public static bool smethod_4046(int P_0, out int P_1, out int P_2)
	{
		P_1 = (P_2 = 0);
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 100 || tuple.Value.Item4 < 100)
		{
			return false;
		}
		double num = smethod_4049(tuple.Value.Item3, tuple.Value.Item4);
		int num2;
		int num3;
		if (P_0 < 9)
		{
			num2 = P_0;
			num3 = 142;
		}
		else
		{
			num2 = (P_0 - 9) % 9;
			num3 = 84 + (P_0 - 9) / 9 * 18;
		}
		double num4 = (Math.Ceiling((double)tuple.Value.Item3 / num) - 176.0) / 2.0;
		double num5 = (Math.Ceiling((double)tuple.Value.Item4 / num) - 166.0) / 2.0;
		int num6 = (ThreadWorker.sproperty_11.method_2210() ? smethod_4020() : int_8);
		if (num6 != 1 && num6 != 2)
		{
			return false;
		}
		if (num6 == 2)
		{
			num4 += 75.0;
			num5 += 2.0;
		}
		double num7 = num4 + 8.0 + (double)(num2 * 18) + 9.0 - 1.0;
		double num8 = num5 + (double)num3 + 9.0 - 1.0;
		P_1 = tuple.Value.Item1 + (int)Math.Round(num7 * num);
		P_2 = tuple.Value.Item2 + (int)Math.Round(num8 * num);
		return true;
	}

	public static bool smethod_4047(int P_0, out int P_1, out int P_2)
	{
		P_1 = (P_2 = 0);
		if ((P_0 < 0 || P_0 > 3) ? true : false)
		{
			return false;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 100 || tuple.Value.Item4 < 100)
		{
			return false;
		}
		double num = smethod_4049(tuple.Value.Item3, tuple.Value.Item4);
		double num2 = (Math.Ceiling((double)tuple.Value.Item3 / num) - 176.0) / 2.0;
		double num3 = (Math.Ceiling((double)tuple.Value.Item4 / num) - 166.0) / 2.0;
		int num4 = (ThreadWorker.sproperty_11.method_2210() ? smethod_4020() : int_8);
		if (num4 != 1 && num4 != 2)
		{
			return false;
		}
		if (num4 == 2)
		{
			num2 += 75.0;
			num3 += 2.0;
		}
		double num5 = num2 + 8.0 + 9.0 - 1.0;
		double num6 = num3 + 8.0 + (double)(P_0 * 18) + 9.0 - 1.0;
		P_1 = tuple.Value.Item1 + (int)Math.Round(num5 * num);
		P_2 = tuple.Value.Item2 + (int)Math.Round(num6 * num);
		return true;
	}

	public static bool smethod_4048(out int P_0, out int P_1)
	{
		P_0 = (P_1 = 0);
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 100 || tuple.Value.Item4 < 100)
		{
			return false;
		}
		double num = smethod_4049(tuple.Value.Item3, tuple.Value.Item4);
		double num2 = (Math.Ceiling((double)tuple.Value.Item3 / num) - 176.0) / 2.0;
		double num3 = (Math.Ceiling((double)tuple.Value.Item4 / num) - 166.0) / 2.0;
		int num4 = (ThreadWorker.sproperty_11.method_2210() ? smethod_4020() : int_8);
		if (num4 != 1 && num4 != 2)
		{
			return false;
		}
		if (num4 == 2)
		{
			num2 += 75.0;
			num3 += 2.0;
		}
		double num5 = num2 + 176.0 + 16.0;
		double num6 = num3 + 83.0;
		if (num5 * num >= (double)(tuple.Value.Item3 - 2))
		{
			return false;
		}
		P_0 = tuple.Value.Item1 + (int)Math.Round(num5 * num);
		P_1 = tuple.Value.Item2 + (int)Math.Round(num6 * num);
		return true;
	}

	public static double smethod_4049(int P_0, int P_1)
	{
		int num = 0;
		if (int.TryParse(smethod_4051(StringDecryptor.Decode_2944()), out var result))
		{
			num = result;
		}
		int num2 = Math.Max(1, Math.Min(P_0 / 400, P_1 / 250));
		return Math.Max(1, num2 + num);
	}

	public static bool smethod_4050()
	{
		string text = smethod_4051(StringDecryptor.Decode_2945());
		if (text != null)
		{
			return text == StringDecryptor.Decode_4();
		}
		return true;
	}

	internal static string? smethod_4051(string P_0)
	{
		try
		{
			string value;
			return Class887.smethod_4177().TryGetValue(P_0, out value) ? value : null;
		}
		catch
		{
			return null;
		}
	}

	public static string smethod_4052()
	{
		try
		{
			if (Class887.smethod_4178().TryGetValue(StringDecryptor.Decode_2946(), out string value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2947(), 586, StringDecryptor.Decode_2948());
		}
		return StringDecryptor.Decode_2871();
	}

	public static async Task<bool> smethod_4053(Func<bool> P_0, int P_1, CancellationToken P_2)
	{
		long num = Environment.TickCount64 + P_1;
		while (Environment.TickCount64 < num)
		{
			if (P_0())
			{
				return true;
			}
			await Task.Delay(10, P_2).ConfigureAwait(continueOnCapturedContext: false);
		}
		return P_0();
	}
}
