using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;
using ns7;

namespace ns0;

internal static class Class263
{
	internal struct Struct100 : IEquatable<Struct100>
	{
		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal double @double;

		public Struct100(string P_0, int P_1, double P_2)
		{
			@string = P_0;
			@int = P_1;
			@double = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1024()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1025(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1026()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1027(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1028()
		{
			return @double;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1029(double P_0)
		{
			@double = P_0;
		}

		[SpecialName]
		public bool method_1030()
		{
			return method_1024().Length == 0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3460());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1031(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1031(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_2141());
			P_0.Append((object?)method_1024());
			P_0.Append(StringDecryptor.Decode_3419());
			P_0.Append(method_1026().ToString());
			P_0.Append(StringDecryptor.Decode_3461());
			P_0.Append(method_1028().ToString());
			P_0.Append(StringDecryptor.Decode_3462());
			P_0.Append(method_1030().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct100 P_0, Struct100 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct100 P_0, Struct100 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(@double);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct100)
			{
				return Equals((Struct100)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct100 P_0)
		{
			if (EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<int>.Default.Equals(@int, P_0.@int))
			{
				return EqualityComparer<double>.Default.Equals(@double, P_0.@double);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1032(out string P_0, out int P_1, out double P_2)
		{
			P_0 = method_1024();
			P_1 = method_1026();
			P_2 = method_1028();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class264
	{
		public static readonly Class264 class264 = new Class264();

		public static Comparison<Struct100> comparison_1;

		internal int method_1033(Struct100 P_0, Struct100 P_1)
		{
			int num = smethod_1441(P_0.method_1024());
			int num2 = smethod_1441(P_1.method_1024());
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			int num3 = string.CompareOrdinal(P_0.method_1024(), P_1.method_1024());
			if (num3 == 0)
			{
				return P_1.method_1026().CompareTo(P_0.method_1026());
			}
			return num3;
		}
	}

	[CompilerGenerated]
	internal sealed class Class265
	{
		public CancellationToken cancellationToken;

		internal Task? method_1034()
		{
			return smethod_1434(cancellationToken);
		}
	}

	[CompilerGenerated]
	internal sealed class Class266
	{
		public int @int;

		internal bool method_1035()
		{
			Struct77[] array = ClientCore.smethod_602();
			if (array != null && @int < array.Length)
			{
				return array[@int].method_817();
			}
			return false;
		}
	}

	public static readonly string[] array = new string[25]
	{
		StringDecryptor.Decode_928(),
		StringDecryptor.Decode_901(),
		StringDecryptor.Decode_903(),
		StringDecryptor.Decode_905(),
		StringDecryptor.Decode_906(),
		StringDecryptor.Decode_910(),
		StringDecryptor.Decode_904(),
		StringDecryptor.Decode_911(),
		StringDecryptor.Decode_907(),
		StringDecryptor.Decode_745(),
		StringDecryptor.Decode_912(),
		StringDecryptor.Decode_917(),
		StringDecryptor.Decode_746(),
		StringDecryptor.Decode_919(),
		StringDecryptor.Decode_918(),
		StringDecryptor.Decode_913(),
		StringDecryptor.Decode_902(),
		StringDecryptor.Decode_914(),
		StringDecryptor.Decode_915(),
		StringDecryptor.Decode_920(),
		StringDecryptor.Decode_916(),
		StringDecryptor.Decode_921(),
		StringDecryptor.Decode_400(),
		StringDecryptor.Decode_908(),
		StringDecryptor.Decode_909()
	};

	internal static readonly string[] array_0 = new string[9]
	{
		StringDecryptor.Decode_725(),
		StringDecryptor.Decode_720(),
		StringDecryptor.Decode_727(),
		StringDecryptor.Decode_241(),
		StringDecryptor.Decode_728(),
		StringDecryptor.Decode_738(),
		StringDecryptor.Decode_739(),
		StringDecryptor.Decode_202(),
		StringDecryptor.Decode_740()
	};

	internal const int @int = 48;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static CancellationTokenSource? cancellationTokenSource;

	public static readonly (string Name, string Keyword, bool On)[] array_1 = new(string, string, bool)[4]
	{
		(StringDecryptor.Decode_929(), StringDecryptor.Decode_894(), true),
		(StringDecryptor.Decode_930(), StringDecryptor.Decode_895(), true),
		(StringDecryptor.Decode_931(), StringDecryptor.Decode_898(), true),
		(StringDecryptor.Decode_932(), StringDecryptor.Decode_893(), true)
	};

	internal static readonly string[] array_2 = new string[6]
	{
		StringDecryptor.Decode_543(),
		StringDecryptor.Decode_544(),
		StringDecryptor.Decode_933(),
		StringDecryptor.Decode_934(),
		StringDecryptor.Decode_935(),
		StringDecryptor.Decode_936()
	};

	internal static readonly string[] array_3 = new string[24]
	{
		StringDecryptor.Decode_937(),
		StringDecryptor.Decode_938(),
		StringDecryptor.Decode_939(),
		StringDecryptor.Decode_940(),
		StringDecryptor.Decode_941(),
		StringDecryptor.Decode_942(),
		StringDecryptor.Decode_943(),
		StringDecryptor.Decode_944(),
		StringDecryptor.Decode_945(),
		StringDecryptor.Decode_946(),
		StringDecryptor.Decode_947(),
		StringDecryptor.Decode_948(),
		StringDecryptor.Decode_949(),
		StringDecryptor.Decode_950(),
		StringDecryptor.Decode_951(),
		StringDecryptor.Decode_952(),
		StringDecryptor.Decode_953(),
		StringDecryptor.Decode_954(),
		StringDecryptor.Decode_645(),
		StringDecryptor.Decode_955(),
		StringDecryptor.Decode_956(),
		StringDecryptor.Decode_957(),
		StringDecryptor.Decode_958(),
		StringDecryptor.Decode_959()
	};

	internal static readonly string[] array_4 = new string[5]
	{
		StringDecryptor.Decode_584(),
		StringDecryptor.Decode_581(),
		StringDecryptor.Decode_580(),
		StringDecryptor.Decode_582(),
		StringDecryptor.Decode_583()
	};

	internal static string[] array_5 = new string[9];

	internal static bool bool_0 = true;

	internal static bool bool_1;

	internal static HashSet<string> hashSet_1 = new HashSet<string>();

	internal static (int Min, int Max) valueTuple_2 = (Min: 40, Max: 80);

	internal static int int_0 = 150;

	internal static readonly Random random = new Random();

	internal static bool bool_2;

	internal const short @short = 160;

	internal const int int_1 = 40;

	internal const int int_2 = 30;

	internal const int int_3 = 300;

	[SpecialName]
	public static bool smethod_1428()
	{
		return @bool;
	}

	public static bool smethod_1429(bool P_0)
	{
		Class267 @class = Class267.smethod_1446();
		lock (@object)
		{
			array_5 = new string[9] { @class.property_59, @class.property_60, @class.property_61, @class.property_62, @class.property_63, @class.property_64, @class.property_65, @class.property_66, @class.property_67 };
			bool_0 = @class.property_70;
			bool_1 = @class.property_68;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string[] array = (@class.property_69 ?? StringDecryptor.Decode_0()).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			foreach (string item in array)
			{
				hashSet.Add(item);
			}
			hashSet_1 = hashSet;
			valueTuple_2 = (Min: (int)Math.Min(@class.property_71.method_2637(), @class.property_71.method_2639()), Max: (int)Math.Max(@class.property_71.method_2637(), @class.property_71.method_2639()));
			int_0 = Math.Max(0, @class.property_72);
		}
		if (P_0)
		{
			smethod_1430();
		}
		else
		{
			smethod_1431();
		}
		return true;
	}

	public static void smethod_1430()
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
		Task.Run(() => smethod_1434(cancellationToken), cancellationToken);
	}

	public static void smethod_1431()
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
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_892(), 110, StringDecryptor.Decode_569());
				}
				cancellationTokenSource = null;
			}
		}
	}

	public static void smethod_1432()
	{
		smethod_1431();
	}

	internal static int smethod_1433()
	{
		lock (@object)
		{
			return random.Next(valueTuple_2.Min, valueTuple_2.Max + 1);
		}
	}

	internal static async Task smethod_1434(CancellationToken P_0)
	{
		bool flag = false;
		bool flag2 = false;
		long num = 0L;
		while (!P_0.IsCancellationRequested && @bool)
		{
			try
			{
				await Task.Delay(30, P_0).ConfigureAwait(continueOnCapturedContext: false);
				long tickCount = Environment.TickCount64;
				bool flag3 = ThreadWorker.sproperty_11.method_2210();
				MathUtility.smethod_4026(flag3);
				if (MathUtility.smethod_4024())
				{
					continue;
				}
				if (flag3 && !flag)
				{
					num = tickCount;
					flag2 = false;
				}
				flag = flag3;
				if (!flag3 || flag2 || !MathUtility.smethod_4023() || !MathUtility.smethod_4022() || MathUtility.smethod_4027())
				{
					continue;
				}
				int num2;
				lock (@object)
				{
					num2 = int_0;
				}
				if (tickCount - num < num2)
				{
					continue;
				}
				if (!MathUtility.smethod_4050())
				{
					if (!bool_2)
					{
						NotificationManager.ShowNotification(StringDecryptor.Decode_3463(), 2.0);
					}
					bool_2 = true;
					flag2 = true;
					continue;
				}
				bool_2 = false;
				if (await MathUtility.semaphoreSlim.WaitAsync(0, P_0).ConfigureAwait(continueOnCapturedContext: false))
				{
					try
					{
						await smethod_1435(P_0).ConfigureAwait(continueOnCapturedContext: false);
						_ = 0;
					}
					finally
					{
						MathUtility.semaphoreSlim.Release();
					}
					flag2 = true;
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

	internal static async Task<int> smethod_1435(CancellationToken P_0)
	{
		Struct77[] array = ClientCore.smethod_602();
		if (array == null || array.Length < 36)
		{
			return 0;
		}
		string[] array2;
		bool flag;
		bool flag2;
		HashSet<string> hashSet;
		lock (@object)
		{
			array2 = (string[])array_5.Clone();
			flag = bool_0;
			flag2 = bool_1;
			hashSet = hashSet_1;
		}
		List<int> list = ((flag2 && hashSet.Count > 0) ? smethod_1439(array, hashSet) : new List<int>());
		Struct100[] array3 = new Struct100[36];
		for (int i = 0; i < 36; i++)
		{
			Struct77 @struct = array[i];
			string text = (@struct.method_817() ? StringDecryptor.Decode_0() : Class1001.smethod_4654((@struct.method_811().Length > 0) ? @struct.method_811() : @struct.method_805()));
			array3[i] = new Struct100(text, (!@struct.method_817()) ? @struct.method_803() : 0, @struct.method_817() ? 0.0 : smethod_1444(text, @struct));
		}
		ProcessManager.smethod_4326(out var struct2);
		int num = 0;
		int result;
		try
		{
			foreach (int item in list)
			{
				if (num < 48)
				{
					if (!(await smethod_1437(item, P_0).ConfigureAwait(continueOnCapturedContext: false)))
					{
						result = default!;
						goto IL_07d3;
					}
					array3[item] = new Struct100(StringDecryptor.Decode_0(), 0, 0.0);
					num++;
					continue;
				}
				break;
			}
			int current = 0;
			while (true)
			{
				if (current < 9 && num < 48)
				{
					string text2 = array2[current];
					if (!string.IsNullOrEmpty(text2) && !(text2 == StringDecryptor.Decode_928()))
					{
						double num2 = (smethod_1442(text2, array3[current].method_1024()) ? array3[current].method_1028() : double.NegativeInfinity);
						int num3 = -1;
						double num4 = num2;
						for (int j = 0; j < 36; j++)
						{
							if (j != current && !array3[j].method_1030() && smethod_1442(text2, array3[j].method_1024()) && (j >= 9 || j >= current || !smethod_1442(array2[j], array3[j].method_1024())) && (j >= 9 || j <= current || !smethod_1442(array2[j], array3[j].method_1024()) || !(array2[j] != text2)) && array3[j].method_1028() > num4)
							{
								num4 = array3[j].method_1028();
								num3 = j;
							}
						}
						if (num3 >= 0 && !(array3[num3].method_1024() == array3[current].method_1024()))
						{
							if (!(await smethod_1436(num3, current, array3, P_0).ConfigureAwait(continueOnCapturedContext: false)))
							{
								result = default!;
								break;
							}
							num++;
						}
					}
					current++;
					continue;
				}
				if (flag)
				{
					List<Struct100> list2 = new List<Struct100>();
					for (int k = 9; k < 36; k++)
					{
						if (!array3[k].method_1030())
						{
							list2.Add(array3[k]);
						}
					}
					list2.Sort(delegate(Struct100 struct3, Struct100 struct4)
					{
						int num8 = smethod_1441(struct3.method_1024());
						int num9 = smethod_1441(struct4.method_1024());
						if (num8 != num9)
						{
							return num8.CompareTo(num9);
						}
						int num10 = string.CompareOrdinal(struct3.method_1024(), struct4.method_1024());
						return (num10 == 0) ? struct4.method_1026().CompareTo(struct3.method_1026()) : num10;
					});
					for (current = 0; current < list2.Count; current++)
					{
						if (num >= 48)
						{
							break;
						}
						int num5 = 9 + current;
						string text3 = list2[current].method_1024();
						if (array3[num5].method_1024() == text3)
						{
							continue;
						}
						int num6 = -1;
						for (int num7 = num5 + 1; num7 < 36; num7++)
						{
							if (array3[num7].method_1024() == text3)
							{
								num6 = num7;
								break;
							}
						}
						if (num6 >= 0)
						{
							if (!(await smethod_1436(num6, num5, array3, P_0).ConfigureAwait(continueOnCapturedContext: false)))
							{
								result = default!;
								goto end_IL_0503;
							}
							num++;
						}
					}
				}
				goto end_IL_0178;
				continue;
				end_IL_0503:
				break;
			}
			goto IL_07d3;
			end_IL_0178:;
		}
		finally
		{
			if (ThreadWorker.sproperty_11.method_2210())
			{
				await MathUtility.smethod_4043(struct2.@int, struct2.int_0, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return num;
		IL_07d3:
		return result;
	}

	internal static async Task<bool> smethod_1436(int P_0, int P_1, Struct100[] P_2, CancellationToken P_3)
	{
		if (!ThreadWorker.sproperty_11.method_2210() || MathUtility.smethod_4027())
		{
			return false;
		}
		if (!MathUtility.smethod_4046(P_0, out var num, out var num2) || !MathUtility.smethod_4046(P_1, out var num3, out var num4))
		{
			return false;
		}
		if (!(await MathUtility.smethod_4039(num, num2, MathUtility.Enum42.enum42, smethod_1433(), P_3).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		bool flag = await MathUtility.smethod_4039(num3, num4, MathUtility.Enum42.enum42, smethod_1433(), P_3).ConfigureAwait(continueOnCapturedContext: false);
		if (!flag || !P_2[P_1].method_1030())
		{
			await MathUtility.smethod_4039(num, num2, MathUtility.Enum42.enum42, smethod_1433(), CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!flag)
		{
			return false;
		}
		ref Struct100 reference = ref P_2[P_0];
		ref Struct100 reference2 = ref P_2[P_1];
		Struct100 @struct = P_2[P_1];
		Struct100 struct2 = P_2[P_0];
		reference = default!;
		reference2 = struct2;
		return true;
	}

	internal static async Task<bool> smethod_1437(int P_0, CancellationToken P_1)
	{
		if (!ThreadWorker.sproperty_11.method_2210() || MathUtility.smethod_4027())
		{
			return false;
		}
		if (!MathUtility.smethod_4046(P_0, out var num, out var num2))
		{
			return false;
		}
		if (await smethod_1438(P_0, num, num2, P_1).ConfigureAwait(continueOnCapturedContext: false))
		{
			return true;
		}
		if (!ThreadWorker.sproperty_11.method_2210() || !MathUtility.smethod_4048(out var num3, out var num4))
		{
			return false;
		}
		if (!(await MathUtility.smethod_4039(num, num2, MathUtility.Enum42.enum42, smethod_1433(), P_1).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		if (await MathUtility.smethod_4039(num3, num4, MathUtility.Enum42.enum42, smethod_1433(), P_1).ConfigureAwait(continueOnCapturedContext: false))
		{
			return true;
		}
		await MathUtility.smethod_4039(num, num2, MathUtility.Enum42.enum42, smethod_1433(), CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		return false;
	}

	internal static async Task<bool> smethod_1438(int P_0, int P_1, int P_2, CancellationToken P_3)
	{
		if (!(await MathUtility.smethod_4037(P_1, P_2, P_3).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return false;
		}
		short num = Class845.smethod_3960(StringDecryptor.Decode_2962(), 81);
		await Task.Delay(Math.Max(40, smethod_1433()), P_3).ConfigureAwait(continueOnCapturedContext: false);
		MemoryPool.smethod_4017(160, true);
		try
		{
			await Task.Delay(15, P_3).ConfigureAwait(continueOnCapturedContext: false);
			MemoryPool.smethod_4017(num, true);
			try
			{
				await Task.Delay(30, P_3).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				MemoryPool.smethod_4017(num, false);
			}
		}
		finally
		{
			MemoryPool.smethod_4017(160, false);
		}
		return await MathUtility.smethod_4053(delegate
		{
			Struct77[] array = ClientCore.smethod_602();
			return array != null && P_0 < array.Length && array[P_0].method_817();
		}, 300, P_3).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static List<int> smethod_1439(Struct77[] P_0, HashSet<string> P_1)
	{
		List<int> list = new List<int>();
		string[] array = new string[36];
		for (int i = 0; i < 36; i++)
		{
			array[i] = (P_0[i].method_817() ? StringDecryptor.Decode_0() : Class1001.smethod_4654((P_0[i].method_811().Length > 0) ? P_0[i].method_811() : P_0[i].method_805()));
		}
		bool flag = P_1.Contains(StringDecryptor.Decode_893());
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		double[] array2 = new double[4];
		Array.Fill(array2, double.NegativeInfinity);
		if (flag)
		{
			for (int j = 0; j < 36; j++)
			{
				string text = smethod_1440(array[j]);
				if (text != null)
				{
					dictionary[text] = Math.Max(dictionary.GetValueOrDefault(text, double.NegativeInfinity), smethod_1444(array[j], P_0[j]));
				}
				int num = Class211.smethod_1278(array[j]);
				if (num >= 0)
				{
					array2[num] = Math.Max(array2[num], Class211.smethod_1279(P_0[j], array[j]));
				}
			}
			ClientCore.Struct29[] array3 = ClientCore.smethod_236();
			if (array3 != null && array3.Length >= 4)
			{
				for (int k = 0; k < 4; k++)
				{
					if (!array3[k].method_362().method_817())
					{
						string text2 = Class1001.smethod_4654((array3[k].method_362().method_811().Length > 0) ? array3[k].method_362().method_811() : array3[k].method_362().method_805());
						array2[k] = Math.Max(array2[k], Class211.smethod_1279(array3[k].method_362(), text2));
					}
				}
			}
		}
		for (int l = 0; l < 36; l++)
		{
			string text3 = array[l];
			if (text3.Length == 0)
			{
				continue;
			}
			bool flag2 = (P_1.Contains(StringDecryptor.Decode_894()) && Array.IndexOf(array_2, text3) >= 0) || (P_1.Contains(StringDecryptor.Decode_895()) && (text3.EndsWith(StringDecryptor.Decode_896()) || text3.EndsWith(StringDecryptor.Decode_897()) || Array.IndexOf(array_3, text3) >= 0));
			if (!flag2)
			{
				bool flag3 = P_1.Contains(StringDecryptor.Decode_898());
				if (flag3)
				{
					bool flag4 = ((text3 == StringDecryptor.Decode_899() || text3 == StringDecryptor.Decode_900()) ? true : false);
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			bool flag5 = flag2;
			if (!flag5 && flag)
			{
				string text4 = smethod_1440(text3);
				if (text4 != null && smethod_1444(text3, P_0[l]) < dictionary[text4])
				{
					flag5 = true;
				}
				int num2 = Class211.smethod_1278(text3);
				if (num2 >= 0 && !P_0[l].method_819(27) && Class211.smethod_1279(P_0[l], text3) < array2[num2])
				{
					flag5 = true;
				}
			}
			if (flag5)
			{
				list.Add(l);
			}
		}
		return list;
	}

	internal static string? smethod_1440(string P_0)
	{
		string[] array = array_4;
		foreach (string text in array)
		{
			if (P_0.EndsWith(text))
			{
				return text;
			}
		}
		return null;
	}

	internal static int smethod_1441(string P_0)
	{
		int num = Array.IndexOf(array_0, Class233.smethod_1338(P_0));
		if (num >= 0)
		{
			return num;
		}
		return array_0.Length;
	}

	internal static bool smethod_1442(string P_0, string P_1)
	{
		if (P_1.Length == 0)
		{
			return false;
		}
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 5:
				switch (P_0[0])
				{
				case 'S':
					if (!(P_0 == StringDecryptor.Decode_901()))
					{
						break;
					}
					return P_1.EndsWith(StringDecryptor.Decode_584());
				case 'T':
					if (!(P_0 == StringDecryptor.Decode_902()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_762();
				}
				break;
			case 3:
				switch (P_0[0])
				{
				case 'A':
					if (!(P_0 == StringDecryptor.Decode_903()))
					{
						break;
					}
					return P_1.EndsWith(StringDecryptor.Decode_581());
				case 'B':
					if (!(P_0 == StringDecryptor.Decode_904()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_723();
				case 'T':
					if (!(P_0 == StringDecryptor.Decode_400()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_245();
				}
				break;
			case 6:
				switch (P_0[3])
				{
				case 'v':
					if (!(P_0 == StringDecryptor.Decode_906()))
					{
						break;
					}
					return P_1.EndsWith(StringDecryptor.Decode_582());
				case 'o':
					if (!(P_0 == StringDecryptor.Decode_907()))
					{
						break;
					}
					return P_1.Contains(StringDecryptor.Decode_729());
				case 'c':
					if (!(P_0 == StringDecryptor.Decode_745()))
					{
						break;
					}
					return smethod_1443(P_1);
				case 'w':
					if (!(P_0 == StringDecryptor.Decode_908()))
					{
						break;
					}
					return (P_1 == StringDecryptor.Decode_591() || P_1 == StringDecryptor.Decode_592()) ? true : false;
				case 'a':
					if (!(P_0 == StringDecryptor.Decode_909()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_577();
				}
				break;
			case 4:
				switch (P_0[0])
				{
				case 'M':
					if (!(P_0 == StringDecryptor.Decode_910()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_721();
				case 'F':
				{
					if (!(P_0 == StringDecryptor.Decode_746()))
					{
						break;
					}
					bool flag = Class233.smethod_1338(P_1) == StringDecryptor.Decode_738();
					if (flag)
					{
						bool flag2 = ((P_1 == StringDecryptor.Decode_750() || P_1 == StringDecryptor.Decode_751()) ? true : false);
						flag = !flag2;
					}
					return flag;
				}
				}
				break;
			case 11:
				switch (P_0[2])
				{
				case 'd':
					if (!(P_0 == StringDecryptor.Decode_912()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_730();
				case 'v':
					if (!(P_0 == StringDecryptor.Decode_913()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_924();
				case 'n':
					if (!(P_0 == StringDecryptor.Decode_914()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_733();
				case 's':
					if (!(P_0 == StringDecryptor.Decode_915()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_570();
				case 'r':
					if (!(P_0 == StringDecryptor.Decode_916()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_734();
				}
				break;
			case 12:
				switch (P_0[0])
				{
				case 'G':
					if (!(P_0 == StringDecryptor.Decode_917()))
					{
						break;
					}
					return (P_1 == StringDecryptor.Decode_750() || P_1 == StringDecryptor.Decode_751()) ? true : false;
				case 'W':
					if (!(P_0 == StringDecryptor.Decode_918()))
					{
						break;
					}
					return P_1 == StringDecryptor.Decode_923();
				}
				break;
			case 7:
				if (!(P_0 == StringDecryptor.Decode_905()))
				{
					break;
				}
				return P_1.EndsWith(StringDecryptor.Decode_580());
			case 8:
				if (!(P_0 == StringDecryptor.Decode_911()))
				{
					break;
				}
				return P_1 == StringDecryptor.Decode_724();
			case 13:
				if (!(P_0 == StringDecryptor.Decode_919()))
				{
					break;
				}
				return P_1.Contains(StringDecryptor.Decode_922());
			case 14:
				if (!(P_0 == StringDecryptor.Decode_920()))
				{
					break;
				}
				return (P_1 == StringDecryptor.Decode_731() || P_1 == StringDecryptor.Decode_732()) ? true : false;
			case 15:
				if (!(P_0 == StringDecryptor.Decode_921()))
				{
					break;
				}
				return P_1 == StringDecryptor.Decode_726();
			}
		}
		return false;
	}

	internal static bool smethod_1443(string P_0)
	{
		if ((!(P_0 == StringDecryptor.Decode_245()) && !(P_0 == StringDecryptor.Decode_591()) && !(P_0 == StringDecryptor.Decode_592())) || 1 == 0)
		{
			return ClientCore.smethod_342(P_0);
		}
		return false;
	}

	internal static double smethod_1444(string P_0, Struct77 P_1)
	{
		double num = (P_0.StartsWith(StringDecryptor.Decode_560()) ? 6.0 : (P_0.StartsWith(StringDecryptor.Decode_561()) ? 5.0 : (P_0.StartsWith(StringDecryptor.Decode_562()) ? 4.0 : (P_0.StartsWith(StringDecryptor.Decode_565()) ? 3.5 : ((double)(P_0.StartsWith(StringDecryptor.Decode_925()) ? 3 : (P_0.StartsWith(StringDecryptor.Decode_566()) ? 2 : (P_0.StartsWith(StringDecryptor.Decode_926()) ? 1 : 0))))))));
		int num2 = 0;
		if (P_1.method_807() != null)
		{
			Struct76[] array = P_1.method_807();
			foreach (Struct76 @struct in array)
			{
				num2 += @struct.method_797();
			}
		}
		if (num > 0.0 && (P_0.EndsWith(StringDecryptor.Decode_584()) || P_0.EndsWith(StringDecryptor.Decode_581()) || P_0.EndsWith(StringDecryptor.Decode_580()) || P_0.EndsWith(StringDecryptor.Decode_582())))
		{
			return num * 100.0 + (double)num2;
		}
		if (P_0 == StringDecryptor.Decode_751())
		{
			return 1000 + P_1.method_803();
		}
		return P_1.method_803() + num2;
	}

	internal static void smethod_1445()
	{
		smethod_1429(NotificationState.smethod_4609(StringDecryptor.Decode_927()));
	}
}
