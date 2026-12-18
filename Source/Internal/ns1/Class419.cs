using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns2;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class419
{
	internal sealed class Class420
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class Class421
		{
			public static readonly Class421 class421 = new Class421();

			public static Func<bool> func_1;

			public static Func<bool> func_1_0;

			public static Func<bool> func_1_1;

			public static Func<bool> func_1_2;

			public static Func<bool> func_1_3;

			public static Func<bool[]> func_1_4;

			public static Func<bool> func_1_5;

			public static Func<string[]> func_1_6;

			public static Func<bool> func_1_7;

			public static Func<bool> func_1_8;

			public static Func<bool> func_1_9;

			internal bool method_1248()
			{
				return true;
			}

			internal bool method_1249()
			{
				return false;
			}

			internal bool method_1250()
			{
				return true;
			}

			internal bool method_1251()
			{
				return false;
			}

			internal bool method_1252()
			{
				return false;
			}

			internal bool[] method_1253()
			{
				return new bool[9];
			}

			internal bool method_1254()
			{
				return false;
			}

			internal string[] method_1255()
			{
				return Array.Empty<string>();
			}

			internal bool method_1256()
			{
				return false;
			}

			internal bool method_1257()
			{
				return false;
			}

			internal bool method_1258()
			{
				return false;
			}
		}

		internal bool @bool;

		internal ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim(initialState: false);

		internal CancellationTokenSource? cancellationTokenSource;

		internal Task? task;

		internal Task? task_0;

		internal object @object = new object();

		internal string @string = StringDecryptor.Decode_3613();

		[CompilerGenerated]
		internal double @double = 10.0;

		[CompilerGenerated]
		internal string CardId;

		[CompilerGenerated]
		internal bool bool_0 = true;

		[CompilerGenerated]
		internal bool bool_1;

		[CompilerGenerated]
		internal double double_0 = 2.0;

		[CompilerGenerated]
		internal Func<bool> func_1 = () => true;

		[CompilerGenerated]
		internal Func<bool> func_1_0 = () => false;

		[CompilerGenerated]
		internal Func<bool> func_1_1 = () => true;

		[CompilerGenerated]
		internal Func<bool> func_1_2 = () => false;

		[CompilerGenerated]
		internal Func<bool> func_1_3 = () => false;

		[CompilerGenerated]
		internal Func<bool[]> func_1_4 = () => new bool[9];

		[CompilerGenerated]
		internal Func<bool> func_1_5 = () => false;

		[CompilerGenerated]
		internal Func<string[]> func_1_6 = () => Array.Empty<string>();

		[CompilerGenerated]
		internal Func<bool> func_1_7 = () => false;

		[CompilerGenerated]
		internal Func<bool> func_1_8 = () => false;

		[CompilerGenerated]
		internal Func<bool> func_1_9 = () => false;

		internal bool bool_2;

		internal volatile bool bool_3;

		[SpecialName]
		[CompilerGenerated]
		public double method_1204()
		{
			return @double;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1205(double P_0)
		{
			@double = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1206()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1207(string P_0)
		{
			CardId = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1208()
		{
			return bool_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1209(bool P_0)
		{
			bool_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1210()
		{
			return bool_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1211(bool P_0)
		{
			bool_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1212()
		{
			return double_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1213(double P_0)
		{
			double_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1214()
		{
			return func_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1215(Func<bool> P_0)
		{
			func_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1216()
		{
			return func_1_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1217(Func<bool> P_0)
		{
			func_1_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1218()
		{
			return func_1_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1219(Func<bool> P_0)
		{
			func_1_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1220()
		{
			return func_1_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1221(Func<bool> P_0)
		{
			func_1_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1222()
		{
			return func_1_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1223(Func<bool> P_0)
		{
			func_1_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool[]> method_1224()
		{
			return func_1_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1225(Func<bool[]> P_0)
		{
			func_1_4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1226()
		{
			return func_1_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1227(Func<bool> P_0)
		{
			func_1_5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<string[]> method_1228()
		{
			return func_1_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1229(Func<string[]> P_0)
		{
			func_1_6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1230()
		{
			return func_1_7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1231(Func<bool> P_0)
		{
			func_1_7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1232()
		{
			return func_1_8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1233(Func<bool> P_0)
		{
			func_1_8 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<bool> method_1234()
		{
			return func_1_9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1235(Func<bool> P_0)
		{
			func_1_9 = P_0;
		}

		[SpecialName]
		public bool method_1236()
		{
			if (!@bool)
			{
				return false;
			}
			lock (@object)
			{
				string text = @string;
				if (text == StringDecryptor.Decode_3611() || text == StringDecryptor.Decode_3612())
				{
					return true;
				}
				return false;
			}
		}

		public Class420(bool P_0)
		{
			@bool = P_0;
			method_1207(P_0 ? StringDecryptor.Decode_2881() : StringDecryptor.Decode_503());
		}

		public void method_1237()
		{
			method_1238();
			cancellationTokenSource = new CancellationTokenSource();
			manualResetEventSlim.Reset();
			method_1245();
			task = Task.Run(() => method_1241(cancellationTokenSource.Token));
			task_0 = Task.Run(() => method_1244(cancellationTokenSource.Token));
		}

		public void method_1238()
		{
			cancellationTokenSource?.Cancel();
			manualResetEventSlim.Set();
			task = null;
			task_0 = null;
			cancellationTokenSource = null;
			manualResetEventSlim.Reset();
			method_1245();
			bool_3 = false;
			if (bool_2)
			{
				bool_2 = false;
				MemoryPool.smethod_4015(4);
			}
			Class843.smethod_3933(false);
			Class843.smethod_3940(@bool, false);
			Class843.smethod_3941(@bool, false);
		}

		public void method_1239()
		{
			if (!@bool)
			{
				return;
			}
			lock (@object)
			{
				string text = @string;
				if ((text == StringDecryptor.Decode_3611() || text == StringDecryptor.Decode_3613()) ? true : false)
				{
					@string = StringDecryptor.Decode_3612();
				}
			}
		}

		public void method_1240()
		{
			if (!@bool)
			{
				return;
			}
			lock (@object)
			{
				if (@string == StringDecryptor.Decode_3612())
				{
					@string = StringDecryptor.Decode_3614();
				}
			}
		}

		internal async Task method_1241(CancellationToken P_0)
		{
			while (!P_0.IsCancellationRequested)
			{
				try
				{
					if (!@bool)
					{
						method_1242();
					}
					else
					{
						method_1243();
					}
					await Task.Delay(1, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch
				{
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}

		internal void method_1242()
		{
			bool flag = method_1208() && method_1214()() && !method_1216()() && smethod_2024(method_1206());
			if (flag)
			{
				string text = ClientCore.smethod_656() ?? StringDecryptor.Decode_839();
				if (Class884.smethod_4138(text))
				{
					flag = false;
				}
				bool flag2 = Class874.smethod_4077() || smethod_2024(Class419.@string);
				if (method_1232()() && flag2 && Class884.smethod_4137(text))
				{
					flag = false;
				}
			}
			if (flag && method_1222()())
			{
				int num = ClientCore.smethod_969();
				bool[] array = method_1224()();
				if (num >= 0 && num < array.Length && !array[num])
				{
					flag = false;
				}
			}
			if (flag && !Class884.smethod_4135(method_1226()(), method_1228()()))
			{
				flag = false;
			}
			if (flag)
			{
				if (!manualResetEventSlim.IsSet && !Class843.smethod_3935() && Class843.smethod_3932())
				{
					manualResetEventSlim.Set();
					Class843.smethod_3940(@bool, true);
				}
			}
			else
			{
				manualResetEventSlim.Reset();
				Class843.smethod_3940(@bool, false);
				Class843.smethod_3933(false);
			}
		}

		internal void method_1243()
		{
			bool flag = method_1208() && method_1214()() && !method_1216()() && smethod_2024(method_1206());
			if (flag && method_1222()())
			{
				int num = ClientCore.smethod_969();
				bool[] array = method_1224()();
				if (num >= 0 && num < array.Length && !array[num])
				{
					flag = false;
				}
			}
			if (flag && !Class884.smethod_4135(method_1226()(), method_1228()()))
			{
				flag = false;
			}
			if (flag)
			{
				if (@bool && method_1232()() && (Class874.smethod_4079() || smethod_2024(Class419.CardId)))
				{
					manualResetEventSlim.Reset();
					Class843.smethod_3940(@bool, false);
					Class843.smethod_3933(false);
					return;
				}
				if (method_1218()() && method_1220()())
				{
					manualResetEventSlim.Reset();
					Class843.smethod_3940(@bool, false);
					Class843.smethod_3933(false);
					if (!bool_2 && !bool_3)
					{
						bool_2 = true;
						MemoryPool.smethod_4015(2);
					}
					return;
				}
				if (bool_2)
				{
					bool_2 = false;
					MemoryPool.smethod_4015(4);
				}
				method_1245();
				if (!manualResetEventSlim.IsSet && !Class843.smethod_3935() && Class843.smethod_3932())
				{
					manualResetEventSlim.Set();
					Class843.smethod_3940(@bool, true);
				}
			}
			else
			{
				if (bool_2)
				{
					bool_2 = false;
					MemoryPool.smethod_4015(4);
				}
				string text;
				lock (@object)
				{
					text = @string;
				}
				if ((text == StringDecryptor.Decode_3611() || text == StringDecryptor.Decode_3612()) ? true : false)
				{
					MemoryPool.smethod_4015(4);
				}
				method_1245();
				manualResetEventSlim.Reset();
				Class843.smethod_3940(@bool, false);
				Class843.smethod_3933(false);
			}
		}

		internal async Task method_1244(CancellationToken P_0)
		{
			int num = (@bool ? 2 : 8);
			int num2 = (@bool ? 4 : 16);
			double num3 = smethod_2027();
			while (!P_0.IsCancellationRequested)
			{
				try
				{
					if (!manualResetEventSlim.IsSet)
					{
						Class843.smethod_3941(@bool, false);
						manualResetEventSlim.Wait(10, P_0);
						num3 = smethod_2027();
						continue;
					}
					bool flag = @bool && method_1232()() && (Class874.smethod_4079() || smethod_2024(Class419.CardId));
					bool flag2 = Class874.smethod_4077() || smethod_2024(Class419.@string);
					bool flag3 = !@bool && method_1232()() && flag2 && Class884.smethod_4137(ClientCore.smethod_656());
					if (Class843.smethod_3935() || method_1216()() || !method_1214()() || (@bool && method_1220()()) || flag || flag3 || (@bool && method_1234()()))
					{
						if (@bool && method_1220()() && !bool_2 && !bool_3)
						{
							bool_2 = true;
							MemoryPool.smethod_4015(2);
						}
						manualResetEventSlim.Reset();
						Class843.smethod_3940(@bool, false);
						Class843.smethod_3933(false);
						num3 = smethod_2027();
						await Task.Delay(2, P_0).ConfigureAwait(continueOnCapturedContext: false);
						continue;
					}
					double num4 = Class844.smethod_3957(method_1204());
					double num5 = smethod_2027();
					if (num5 - num3 > num4 * 2.0)
					{
						num3 = num5;
					}
					if (!(num5 >= num3))
					{
						goto IL_0458;
					}
					num3 = Math.Max(num3 + num4, num5 + num4 * 0.8);
					double num6 = Class844.smethod_3958(num4);
					bool_3 = true;
					Class843.smethod_3941(@bool, true);
					Class843.smethod_3950(@bool);
					MemoryPool.smethod_4015(num);
					if (method_1210() && (!@bool || (!method_1220()() && !method_1236())))
					{
						Class876.smethod_4090(@bool, method_1212(), num6);
					}
					else
					{
						smethod_2029(num6);
					}
					if (@bool && method_1220()())
					{
						bool_3 = false;
						bool_2 = true;
						Class843.smethod_3941(@bool, false);
						manualResetEventSlim.Reset();
						Class843.smethod_3940(@bool, false);
						Class843.smethod_3933(false);
						continue;
					}
					if (@bool && method_1232()() && (Class874.smethod_4079() || smethod_2024(Class419.CardId)))
					{
						MemoryPool.smethod_4015(num2);
						Class843.smethod_3941(@bool, false);
						bool_3 = false;
						manualResetEventSlim.Reset();
						Class843.smethod_3940(@bool, false);
						Class843.smethod_3933(false);
						continue;
					}
					if (!@bool && method_1232()() && (Class874.smethod_4077() || smethod_2024(Class419.@string)) && Class884.smethod_4137(ClientCore.smethod_656()))
					{
						Class843.smethod_3941(@bool, false);
						bool_3 = false;
						manualResetEventSlim.Reset();
						Class843.smethod_3940(@bool, false);
						Class843.smethod_3933(false);
						continue;
					}
					MemoryPool.smethod_4015(num2);
					Class843.smethod_3941(@bool, false);
					bool_3 = false;
					goto IL_0458;
					IL_0458:
					Class941.smethod_4505(num3, P_0);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch
				{
					Class843.smethod_3941(@bool, false);
					await Task.Delay(10, P_0).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			Class843.smethod_3940(@bool, false);
			Class843.smethod_3941(@bool, false);
		}

		internal void method_1245()
		{
			lock (@object)
			{
				@string = StringDecryptor.Decode_3613();
			}
		}

		internal static void smethod_2029(double P_0)
		{
			Class844.smethod_3959(P_0);
		}

		[CompilerGenerated]
		internal Task? method_1246()
		{
			return method_1241(cancellationTokenSource.Token);
		}

		[CompilerGenerated]
		internal Task? method_1247()
		{
			return method_1244(cancellationTokenSource.Token);
		}
	}

	[CompilerGenerated]
	internal static class Class422
	{
		public static Action<bool> action_1;

		public static Func<bool> func_1;

		public static Func<bool> func_1_0;

		public static Func<bool> func_1_1;

		public static Func<bool> func_1_2;

		public static Action<bool> action_1_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class423
	{
		public static readonly Class423 class423 = new Class423();

		public static Func<Task?> func_1;

		public static Func<bool> func_1_0;

		public static Func<bool> func_1_1;

		public static Func<bool> func_1_2;

		public static Func<bool[]> func_1_3;

		public static Func<bool> func_1_4;

		public static Func<bool[]> func_1_5;

		public static Func<bool> func_1_6;

		public static Func<string[]> func_1_7;

		public static Func<bool> func_1_8;

		public static Func<string[]> func_1_9;

		public static Func<bool> func_1_10;

		public static Func<bool> func_1_11;

		public static Func<bool> func_1_12;

		public static Action<double> action_1;

		public static Action<double> action_1_0;

		internal Task? method_1259()
		{
			return smethod_2023(cancellationTokenSource.Token);
		}

		internal bool method_1260()
		{
			return bool_0;
		}

		internal bool method_1261()
		{
			return bool_0;
		}

		internal bool method_1262()
		{
			return bool_7;
		}

		internal bool[] method_1263()
		{
			return array;
		}

		internal bool method_1264()
		{
			return bool_8;
		}

		internal bool[] method_1265()
		{
			return array_0;
		}

		internal bool method_1266()
		{
			return bool_9;
		}

		internal string[] method_1267()
		{
			return array_1;
		}

		internal bool method_1268()
		{
			return bool_10;
		}

		internal string[] method_1269()
		{
			return array_2;
		}

		internal bool method_1270()
		{
			return bool_12;
		}

		internal bool method_1271()
		{
			return bool_11;
		}

		internal bool method_1272()
		{
			return bool_12;
		}

		internal void method_1273(double P_0)
		{
			lock (@object)
			{
				double_1 = Math.Clamp(P_0, 1.0, 50.0);
				class420.method_1205(double_1);
			}
		}

		internal void method_1274(double P_0)
		{
			lock (@object)
			{
				double_2 = Math.Clamp(P_0, 1.0, 50.0);
				class420_0.method_1205(double_2);
			}
		}
	}

	internal static readonly object @object = new object();

	internal static readonly Class420 class420 = new Class420(true);

	internal static readonly Class420 class420_0 = new Class420(false);

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static Task? task;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1;

	internal static double @double;

	internal const double double_0 = 50.0;

	internal static double double_1 = 10.0;

	internal static double double_2 = 10.0;

	internal static string @string = StringDecryptor.Decode_965();

	internal static string CardId = StringDecryptor.Decode_503();

	internal static bool bool_2 = true;

	internal static bool bool_3 = true;

	internal static bool bool_4 = true;

	internal static bool bool_5 = true;

	internal static bool bool_6 = false;

	internal static bool bool_7 = false;

	internal static readonly bool[] array = new bool[9];

	internal static bool bool_8 = false;

	internal static readonly bool[] array_0 = new bool[9];

	internal static bool bool_9 = false;

	internal static string[] array_1 = Array.Empty<string>();

	internal static bool bool_10 = false;

	internal static string[] array_2 = Array.Empty<string>();

	internal static bool bool_11 = true;

	internal static bool bool_12 = false;

	internal static volatile bool bool_13;

	internal static bool bool_14;

	internal static bool bool_15;

	internal static long @long;

	internal static readonly object object_0 = new object();

	internal const double double_3 = 0.7;

	internal static bool bool_16;

	internal static bool bool_17;

	internal static double double_4 = 2.0;

	internal static readonly Class943 class943 = new Class943();

	internal static double double_5 = 10.0;

	internal static double double_6 = 10.0;

	internal static double double_7 = 10.0;

	internal static double double_8 = 10.0;

	internal static int @int = 500;

	[SpecialName]
	public static bool smethod_2004()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	public static bool smethod_2005(bool P_0)
	{
		Class424 @class = Class424.smethod_2030();
		lock (@object)
		{
			double_1 = @class.property_150.method_2637();
			double_2 = @class.property_151.method_2637();
			@string = smethod_2025(Struct359.smethod_3927(StringDecryptor.Decode_1186()));
			CardId = smethod_2025(Struct359.smethod_3927(StringDecryptor.Decode_1187()));
			bool_2 = @class.property_148;
			bool_3 = @class.property_149;
			bool_4 = @class.property_153;
			bool_5 = @class.property_154 != StringDecryptor.Decode_275();
			bool_6 = @class.property_154 == StringDecryptor.Decode_281();
			bool_17 = @class.method_1275();
			double_4 = @class.property_152;
			double num = @class.property_150.method_2637();
			double num2 = @class.property_150.method_2639();
			double_5 = default!;
			double_6 = num2;
			num = @class.property_151.method_2637();
			double num3 = @class.property_151.method_2639();
			double_7 = default!;
			double_8 = num3;
			@int = 500;
			bool_7 = @class.property_157.method_2643();
			Array.Copy(@class.property_157.method_2645(), array, 9);
			bool_8 = @class.property_158.method_2643();
			Array.Copy(@class.property_158.method_2645(), array_0, 9);
			bool_9 = @class.property_159.method_2651();
			array_1 = @class.property_159.method_2655();
			bool_10 = @class.property_160.method_2651();
			array_2 = @class.property_160.method_2655();
			bool_11 = true;
			bool_12 = @class.property_155;
			bool_13 = @class.property_156;
			smethod_2009();
		}
		smethod_2014();
		smethod_2011();
		if (P_0)
		{
			if (smethod_2004())
			{
				smethod_2022();
				smethod_2021();
			}
			return smethod_2006();
		}
		smethod_2007();
		return true;
	}

	public static bool smethod_2006()
	{
		lock (@object)
		{
			if (@bool)
			{
				return true;
			}
			@bool = true;
			bool_1 = false;
			@double = 0.0;
			bool_0 = WindowManager.sproperty_12.method_2244();
		}
		try
		{
			Class874.smethod_4086();
			ThreadWorker.sproperty_11.method_2219();
			WindowManager.sproperty_12.method_2240(smethod_2015);
			smethod_2014();
			smethod_2011();
			Class843.smethod_3933(false);
			Class843.smethod_3939(false);
			Class843.smethod_3952(false);
			smethod_2009();
			smethod_2010();
			smethod_2021();
			class420.method_1237();
			class420_0.method_1237();
			cancellationTokenSource = new CancellationTokenSource();
			task = Task.Run(() => smethod_2023(cancellationTokenSource.Token));
			return true;
		}
		catch (Exception)
		{
			smethod_2007();
			return false;
		}
	}

	public static void smethod_2007()
	{
		bool flag;
		lock (@object)
		{
			flag = @bool;
			@bool = false;
		}
		if (flag)
		{
			cancellationTokenSource?.Cancel();
			task = null;
			cancellationTokenSource = null;
			bool num = smethod_2018();
			smethod_2014();
			smethod_2011();
			if (num)
			{
				MemoryPool.smethod_4015(4);
			}
			class420.method_1238();
			class420_0.method_1238();
			WindowManager.sproperty_12.method_2241(smethod_2015);
			lock (@object)
			{
				bool_1 = false;
				bool_0 = false;
				@double = 0.0;
			}
			smethod_2022();
			Class843.smethod_3933(false);
			Class843.smethod_3939(false);
			Class843.smethod_3952(false);
		}
	}

	public static void smethod_2008()
	{
		smethod_2007();
		Class874.smethod_4087();
		class943.Dispose();
	}

	internal static void smethod_2009()
	{
		if (double_5 < double_6 || double_7 < double_8)
		{
			double_1 = Math.Clamp(Class944.smethod_4509(double_5, double_6), 1.0, 50.0);
			double_2 = Math.Clamp(Class944.smethod_4509(double_7, double_8), 1.0, 50.0);
		}
		class420.method_1205(double_1);
		class420_0.method_1205(double_2);
		object obj;
		if (!(double_5 >= double_6))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(double_5, 1));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1188());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(double_6, 1));
			obj = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			obj = $"{Math.Round(double_1, 1)}";
		}
		string text = (string)obj;
		object obj2;
		if (!(double_7 >= double_8))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(double_7, 1));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1188());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(double_8, 1));
			obj2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			obj2 = $"{Math.Round(double_2, 1)}";
		}
		string text2 = (string)obj2;
		string text3 = StringDecryptor.Decode_0();
		if (bool_2 && bool_3)
		{
			text3 = ((!(text == text2)) ? (text + StringDecryptor.Decode_73() + text2) : text);
		}
		else if (bool_2)
		{
			text3 = text ?? StringDecryptor.Decode_0();
		}
		else if (bool_3)
		{
			text3 = text2 ?? StringDecryptor.Decode_0();
		}
		ConcurrentQueue.smethod_4625().method_2473(StringDecryptor.Decode_1189(), text3);
		class420.method_1207(@string);
		class420_0.method_1207(CardId);
		class420.method_1209(bool_2);
		class420_0.method_1209(bool_3);
		class420.method_1211(bool_17);
		class420_0.method_1211(bool_17);
		class420.method_1213(double_4);
		class420_0.method_1213(double_4);
	}

	internal static void smethod_2010()
	{
		class420.method_1215(() => bool_0);
		class420_0.method_1215(() => bool_0);
		class420.method_1217(smethod_2020);
		class420_0.method_1217(smethod_2020);
		class420.method_1219(smethod_2019);
		class420_0.method_1219(smethod_2019);
		class420.method_1221(smethod_2018);
		class420_0.method_1221(smethod_2018);
		class420.method_1223(() => bool_7);
		class420.method_1225(() => array);
		class420_0.method_1223(() => bool_8);
		class420_0.method_1225(() => array_0);
		class420.method_1227(() => bool_9);
		class420.method_1229(() => array_1);
		class420_0.method_1227(() => bool_10);
		class420_0.method_1229(() => array_2);
		class420.method_1233(() => bool_12);
		class420.method_1235(smethod_2013);
		class420_0.method_1231(() => bool_11);
		class420_0.method_1233(() => bool_12);
	}

	internal static void smethod_2011()
	{
		bool flag;
		lock (@object)
		{
			flag = @bool && bool_13;
		}
		lock (object_0)
		{
			if (flag)
			{
				if (!bool_14)
				{
					Class891.smethod_4185().method_2189();
					bool_14 = true;
				}
				@long = 0L;
				smethod_2012();
				return;
			}
			if (bool_14)
			{
				Class891.smethod_4185().method_2190();
				bool_14 = false;
			}
			if (bool_15)
			{
				Class902.sproperty_13.method_2267();
				bool_15 = false;
			}
		}
	}

	internal static void smethod_2012()
	{
		lock (object_0)
		{
			if (!bool_15 && bool_14)
			{
				long tickCount = Environment.TickCount64;
				if (tickCount >= @long)
				{
					@long = tickCount + 2000;
					bool_15 = Class902.sproperty_13.method_2266(NotificationState.smethod_4605());
				}
			}
		}
	}

	internal static bool smethod_2013()
	{
		if (!bool_13 || !bool_14)
		{
			return false;
		}
		smethod_2012();
		if (!bool_15)
		{
			return false;
		}
		if (!Class891.smethod_4185().method_2185())
		{
			return false;
		}
		return !Class902.sproperty_13.method_2269(0.7);
	}

	internal static void smethod_2014()
	{
		bool flag;
		lock (@object)
		{
			flag = @bool && bool_5;
		}
		if (flag)
		{
			bool flag2 = false;
			lock (@object)
			{
				if (!bool_16)
				{
					bool_16 = true;
					flag2 = true;
				}
			}
			if (!flag2)
			{
				return;
			}
			Class894.smethod_4187().method_2199(smethod_2016);
			Class891.smethod_4185().method_2189();
			if (Class894.smethod_4187().method_2201())
			{
				return;
			}
			Class894.smethod_4187().method_2200(smethod_2016);
			Class891.smethod_4185().method_2190();
			lock (@object)
			{
				bool_16 = false;
				return;
			}
		}
		bool flag3 = false;
		bool flag4 = false;
		lock (@object)
		{
			if (bool_16)
			{
				bool_16 = false;
				flag3 = true;
				flag4 = bool_1;
			}
			bool_1 = false;
			@double = 0.0;
		}
		if (flag3)
		{
			Class894.smethod_4187().method_2200(smethod_2016);
			Class894.smethod_4187().method_2202();
			Class891.smethod_4185().method_2190();
		}
		if (flag4)
		{
			MemoryPool.smethod_4015(4);
		}
	}

	internal static void smethod_2015(bool P_0)
	{
		lock (@object)
		{
			bool_0 = P_0;
		}
	}

	internal static void smethod_2016(bool P_0)
	{
		if (!smethod_2019())
		{
			return;
		}
		if (smethod_2017(ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_0()))
		{
			P_0 = false;
		}
		else if (P_0 && Class891.smethod_4185().method_2185())
		{
			P_0 = false;
		}
		lock (@object)
		{
			bool_1 = P_0;
			if (!P_0)
			{
				@double = smethod_2027();
			}
		}
		if (P_0)
		{
			class420.method_1239();
			MemoryPool.smethod_4015(2);
		}
		if (!P_0 && (!ClientCore.smethod_573() || !ClientCore.smethod_586() || !Class884.smethod_4139(ClientCore.smethod_656())))
		{
			class420.method_1240();
			MemoryPool.smethod_4015(4);
		}
	}

	internal static bool smethod_2017(string P_0)
	{
		if (P_0.Contains(StringDecryptor.Decode_578()))
		{
			return !bool_6;
		}
		return false;
	}

	internal static bool smethod_2018()
	{
		if (Class891.smethod_4185().method_2185())
		{
			lock (@object)
			{
				if (bool_1)
				{
					bool_1 = false;
					@double = 0.0;
					class420.method_1240();
				}
			}
			return false;
		}
		lock (@object)
		{
			if (!bool_5)
			{
				return false;
			}
			string text = ClientCore.smethod_656()?.ToLowerInvariant() ?? StringDecryptor.Decode_839();
			if (smethod_2017(text))
			{
				return false;
			}
			Class884.smethod_4139(text);
			if (ClientCore.smethod_573())
			{
				if (ClientCore.smethod_586())
				{
					return true;
				}
				if (ClientCore.smethod_587())
				{
					return false;
				}
			}
			if (bool_1)
			{
				return true;
			}
			if (@double > 0.0 && smethod_2027() - @double < 0.04)
			{
				return true;
			}
		}
		if (Class894.smethod_4187().method_2197())
		{
			return Class894.smethod_4187().method_2198();
		}
		return false;
	}

	internal static bool smethod_2019()
	{
		lock (@object)
		{
			return bool_5;
		}
	}

	internal static bool smethod_2020()
	{
		if (GuiOverlayManager.Instance.OverlayShown)
		{
			return true;
		}
		lock (@object)
		{
			if (!bool_4)
			{
				return false;
			}
		}
		if (!ThreadWorker.sproperty_11.method_2210())
		{
			return Class726.smethod_3517();
		}
		return true;
	}

	internal static void smethod_2021()
	{
		double num;
		double num2;
		double num3;
		double num4;
		int num5;
		lock (@object)
		{
			num = double_5;
			num2 = double_6;
			num3 = double_7;
			num4 = double_8;
			num5 = @int;
		}
		if (num < num2)
		{
			class943.method_2330(StringDecryptor.Decode_1190(), num, num2, num5, delegate(double P_0)
			{
				lock (@object)
				{
					double_1 = Math.Clamp(P_0, 1.0, 50.0);
					class420.method_1205(double_1);
				}
			});
		}
		if (!(num3 < num4))
		{
			return;
		}
		class943.method_2330(StringDecryptor.Decode_1191(), num3, num4, num5, delegate(double P_0)
		{
			lock (@object)
			{
				double_2 = Math.Clamp(P_0, 1.0, 50.0);
				class420_0.method_1205(double_2);
			}
		});
	}

	internal static void smethod_2022()
	{
		class943.method_2333();
	}

	internal static async Task smethod_2023(CancellationToken P_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		Random random = new Random(Environment.TickCount * 17 + Environment.CurrentManagedThreadId);
		double num5 = smethod_2027();
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				bool[] array = new bool[9];
				bool[] array2 = new bool[9];
				bool flag;
				double num6;
				bool flag2;
				string text;
				string text2;
				bool flag3;
				bool flag4;
				bool flag5;
				bool flag6;
				bool flag7;
				string[] allowedItems;
				bool flag8;
				string[] allowedItems2;
				lock (@object)
				{
					flag = bool_17;
					num6 = double_4;
					flag2 = bool_0;
					text = @string;
					text2 = CardId;
					flag3 = bool_2;
					flag4 = bool_3;
					flag5 = bool_7;
					flag6 = bool_8;
					Array.Copy(Class419.array, array, 9);
					Array.Copy(array_0, array2, 9);
					flag7 = bool_9;
					allowedItems = array_1;
					flag8 = bool_10;
					allowedItems2 = array_2;
				}
				bool flag9 = smethod_2020();
				bool flag10 = smethod_2018();
				bool flag11 = class420.method_1236();
				if (!flag || !flag2 || flag9 || flag10 || flag11)
				{
					Class843.smethod_3952(false);
					double num7;
					num4 = (num7 = 0.0);
					num3 = (num7 = num7);
					num2 = (num7 = num7);
					num = num7;
					num5 = smethod_2027();
					await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				bool flag12 = flag3 && smethod_2024(text);
				if (flag12 && flag5)
				{
					int num8 = ClientCore.smethod_969();
					if (num8 >= 0 && num8 < array.Length && !array[num8])
					{
						flag12 = false;
					}
				}
				if (flag12 && !Class884.smethod_4135(flag7, allowedItems))
				{
					flag12 = false;
				}
				bool flag13 = flag4 && smethod_2024(text2);
				if (flag13 && Class884.smethod_4138(ClientCore.smethod_656() ?? StringDecryptor.Decode_839()))
				{
					flag13 = false;
				}
				if (flag13 && flag6)
				{
					int num9 = ClientCore.smethod_969();
					if (num9 >= 0 && num9 < array2.Length && !array2[num9])
					{
						flag13 = false;
					}
				}
				if (flag13 && !Class884.smethod_4135(flag8, allowedItems2))
				{
					flag13 = false;
				}
				if ((!flag12 && !flag13) || Class843.smethod_3955())
				{
					Class843.smethod_3952(false);
					double num7;
					num4 = (num7 = 0.0);
					num3 = (num7 = num7);
					num2 = (num7 = num7);
					num = num7;
					num5 = smethod_2027();
					await Task.Delay(8, P_0).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				double num10 = Math.Max(0.001, 0.007 - (num6 - 1.0) * 0.00065);
				double num11 = smethod_2027();
				if (num11 - num5 >= num10)
				{
					num5 = num11;
					Class843.smethod_3952(true);
					double num12 = 1.0;
					(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
					if (tuple.HasValue && tuple.Value.Item3 > 0)
					{
						num12 = Math.Clamp((double)tuple.Value.Item3 / 1920.0, 0.25, 2.0);
					}
					double num13 = (1.5 + num6 * 1.05) * num12;
					double num14 = (0.0 - num) / Math.Max(1.0, num13) * 1.5;
					double value = smethod_2026(random, num14, num6 * 0.55 * num12);
					value = Math.Clamp(value, 0.0 - num13, num13);
					double num15 = (0.0 - num2) / Math.Max(1.0, num13) * 1.5;
					double value2 = smethod_2026(random, num15, num6 * 0.4 * num12);
					value2 = Math.Clamp(value2, (0.0 - num13) * 0.7, num13 * 0.7);
					num3 += value;
					num4 += value2;
					int num16 = (int)Math.Round(num3);
					int num17 = (int)Math.Round(num4);
					num3 -= (double)num16;
					num4 -= (double)num17;
					if (num16 != 0 || num17 != 0)
					{
						MemoryPool.smethod_4015(1, num16, num17);
						num += (double)num16;
						num2 += (double)num17;
					}
				}
				else
				{
					double num18 = num5 + num10 - num11;
					if (num18 > 0.002)
					{
						await Task.Delay(TimeSpan.FromSeconds(num18 - 0.002), P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
					while (smethod_2027() < num5 + num10 && !P_0.IsCancellationRequested)
					{
					}
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch
			{
				Class843.smethod_3952(false);
				double num7;
				num4 = (num7 = 0.0);
				num3 = (num7 = num7);
				num2 = (num7 = num7);
				num = num7;
				num5 = smethod_2027();
				try
				{
					await Task.Delay(40, P_0).ConfigureAwait(continueOnCapturedContext: false);
					goto end_IL_0692;
				}
				catch
				{
				}
				break;
				end_IL_0692:;
			}
		}
		Class843.smethod_3952(false);
	}

	internal static bool smethod_2024(string P_0)
	{
		if (P_0.Contains('|'))
		{
			foreach (string item in Class864.smethod_4055(P_0))
			{
				if (smethod_2024(item))
				{
					return true;
				}
			}
			return false;
		}
		if (!(P_0 == StringDecryptor.Decode_965()))
		{
			if (P_0 == StringDecryptor.Decode_966())
			{
				return Class874.smethod_4079();
			}
			return UtilityHelper.smethod_4000(P_0);
		}
		return Class874.smethod_4077();
	}

	internal static string smethod_2025(string P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			return P_0.Trim().ToLowerInvariant().Replace(' ', '_');
		}
		return string.Empty;
	}

	internal static double smethod_2026(Random P_0, double P_1, double P_2)
	{
		double d = 1.0 - P_0.NextDouble();
		double num = 1.0 - P_0.NextDouble();
		return P_1 + P_2 * Math.Sqrt(-2.0 * Math.Log(d)) * Math.Sin(Math.PI * 2.0 * num);
	}

	internal static double smethod_2027()
	{
		return (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
	}

	internal static void smethod_2028()
	{
		smethod_2005(NotificationState.smethod_4609(StringDecryptor.Decode_94()));
	}
}
