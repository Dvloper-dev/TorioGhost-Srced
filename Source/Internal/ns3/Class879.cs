using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns3;

internal static class Class879
{
	internal enum Enum43 : byte
	{
		enum43,
		enum43_0,
		enum43_1
	}

	internal enum Enum44
	{
		enum44,
		enum44_0,
		enum44_1,
		enum44_2
	}

	internal struct Struct379 : IEquatable<Struct379>
	{
		[CompilerGenerated]
		internal uint @uint;

		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal int int_0;

		[CompilerGenerated]
		internal string @string;

		public Struct379(uint P_0, int P_1, int P_2, string P_3)
		{
			@uint = P_0;
			@int = P_1;
			int_0 = P_2;
			@string = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint method_2146()
		{
			return @uint;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2147(uint P_0)
		{
			@uint = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_2148()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2149(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_2150()
		{
			return int_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2151(int P_0)
		{
			int_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2152()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2153(string P_0)
		{
			@string = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3827());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2154(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_2154(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3828());
			P_0.Append(method_2146().ToString());
			P_0.Append(StringDecryptor.Decode_3829());
			P_0.Append(method_2148().ToString());
			P_0.Append(StringDecryptor.Decode_3678());
			P_0.Append(method_2150().ToString());
			P_0.Append(StringDecryptor.Decode_3830());
			P_0.Append((object?)method_2152());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct379 P_0, Struct379 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct379 P_0, Struct379 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<uint>.Default.GetHashCode(@uint) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct379)
			{
				return Equals((Struct379)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct379 P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(@uint, P_0.@uint) && EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0))
			{
				return EqualityComparer<string>.Default.Equals(@string, P_0.@string);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_2155(out uint P_0, out int P_1, out int P_2, out string P_3)
		{
			P_0 = method_2146();
			P_1 = method_2148();
			P_2 = method_2150();
			P_3 = method_2152();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class880
	{
		public static readonly Class880 class880 = new Class880();

		public static ThreadStart threadStart;

		internal void method_2156()
		{
			while (true)
			{
				Thread.Sleep(5);
				try
				{
					lock (@object)
					{
						bool flag = false;
						foreach (uint item in new List<uint>(dictionary_2.Keys))
						{
							if (dictionary_2[item] == Enum43.enum43_1 && !smethod_4114(new Struct379(item, -1, -1, smethod_4115(item))))
							{
								dictionary_2[item] = Enum43.enum43;
								flag = true;
							}
						}
						for (int i = 0; i < array_1.Length; i++)
						{
							if (array_1[i] == Enum43.enum43_1 && !smethod_4114(new Struct379(0u, (i != 0) ? 1 : 0, -1, (i == 0) ? StringDecryptor.Decode_2049() : StringDecryptor.Decode_2824())))
							{
								array_1[i] = Enum43.enum43;
								flag = true;
							}
						}
						for (int j = 0; j < array_2.Length; j++)
						{
							if (array_2[j] == Enum43.enum43_1 && !smethod_4114(new Struct379(0u, -1, j, StringDecryptor.Decode_0())))
							{
								array_2[j] = Enum43.enum43;
								flag = true;
							}
						}
						if (flag)
						{
							smethod_4111();
						}
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3831(), 234, StringDecryptor.Decode_3832());
				}
			}
		}
	}

	internal static readonly (string Name, short Key, int Pad)[] array = new(string, short, int)[8]
	{
		(StringDecryptor.Decode_77(), 32, 1),
		(StringDecryptor.Decode_1142(), 16, 2),
		(StringDecryptor.Decode_1055(), 17, 9),
		(StringDecryptor.Decode_2962(), 81, 6),
		(StringDecryptor.Decode_2946(), 69, 4),
		(StringDecryptor.Decode_2963(), 116, 5),
		(StringDecryptor.Decode_2964(), 0, 11),
		(StringDecryptor.Decode_2965(), 0, 12)
	};

	public const string @string = "attack";

	public const string CardId = "use";

	internal const int @int = -99;

	internal const int int_0 = -100;

	internal const short @short = 1;

	internal const short short_0 = 2;

	internal static readonly (string Name, short Key)[] array_0 = new(string, short)[4]
	{
		(StringDecryptor.Decode_1107(), 87),
		(StringDecryptor.Decode_1108(), 83),
		(StringDecryptor.Decode_259(), 65),
		(StringDecryptor.Decode_260(), 68)
	};

	internal const float @float = 0.3f;

	internal const int int_1 = 0;

	internal const int int_2 = 1;

	internal const int int_3 = 2;

	internal const int int_4 = 3;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<uint, Enum43> dictionary_2 = new Dictionary<uint, Enum43>();

	internal static readonly Enum43[] array_1 = new Enum43[2];

	internal static readonly Enum43[] array_2 = new Enum43[4];

	internal static (float X, float Y)? nullable_1;

	internal static int int_5;

	internal static readonly HashSet<short> hashSet_1 = new HashSet<short>();

	internal static readonly HashSet<short> hashSet_1_0 = new HashSet<short>();

	internal static Thread? thread;

	internal static readonly HashSet<short> hashSet_1_1 = new HashSet<short>();

	[SpecialName]
	public static bool smethod_4101()
	{
		if (Class866.smethod_4061() && !Class846.bool_0 && WindowManager.sproperty_12.method_2244() && !ThreadWorker.sproperty_11.method_2210())
		{
			return ClientCore.smethod_535();
		}
		return false;
	}

	public static bool smethod_4102(short P_0, bool P_1)
	{
		short num = smethod_4104(P_0);
		if (!P_1)
		{
			lock (@object)
			{
				if (hashSet_1.Remove(num))
				{
					smethod_4107(num, false);
					return true;
				}
				if (hashSet_1_0.Remove(num))
				{
					return false;
				}
			}
			if (smethod_4101() && smethod_4105(num).HasValue)
			{
				lock (@object)
				{
					smethod_4107(num, false);
				}
				return true;
			}
			return Class866.smethod_4061();
		}
		if (smethod_4101() && smethod_4105(num).HasValue)
		{
			lock (@object)
			{
				hashSet_1.Add(num);
				smethod_4107(num, true);
			}
			return true;
		}
		lock (@object)
		{
			hashSet_1_0.Add(num);
		}
		return false;
	}

	public static bool smethod_4103(bool P_0, bool P_1)
	{
		return smethod_4102((short)(P_0 ? 1 : 2), P_1);
	}

	internal static short smethod_4104(short P_0)
	{
		switch (P_0)
		{
		case 160:
		case 161:
			return 16;
		case 162:
		case 163:
			return 17;
		default:
			return P_0;
		}
	}

	internal static Struct379? smethod_4105(short P_0)
	{
		switch (P_0)
		{
		case 1:
			return smethod_4106(StringDecryptor.Decode_82(), -99);
		case 2:
			return smethod_4106(StringDecryptor.Decode_85(), -100);
		default:
		{
			for (int i = 0; i < array_0.Length; i++)
			{
				if (smethod_4104(Class845.smethod_3960(array_0[i].Name, array_0[i].Key)) == P_0)
				{
					return new Struct379(0u, -1, i, StringDecryptor.Decode_0());
				}
			}
			(string, short, int)[] array = Class879.array;
			for (int j = 0; j < array.Length; j++)
			{
				var (text, num, num2) = array[j];
				if ((num != 0 || Class845.smethod_3961(text)) && smethod_4104(Class845.smethod_3960(text, num)) == P_0)
				{
					return smethod_4106(text, num2);
				}
			}
			return null;
		}
		}
	}

	internal static Struct379? smethod_4106(string P_0, int P_1)
	{
		(string, uint)? tuple = Class845.smethod_3963(P_0, P_1);
		if (tuple.HasValue)
		{
			(string, uint) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == StringDecryptor.Decode_2049())
			{
				return new Struct379(0u, 0, -1, valueOrDefault.Item1);
			}
			if (valueOrDefault.Item1 == StringDecryptor.Decode_2824())
			{
				return new Struct379(0u, 1, -1, valueOrDefault.Item1);
			}
			if (valueOrDefault.Item2 == 0)
			{
				return null;
			}
			return new Struct379(valueOrDefault.Item2, -1, -1, valueOrDefault.Item1);
		}
		return null;
	}

	internal static void smethod_4107(short P_0, bool P_1)
	{
		Struct379? @struct = smethod_4105(P_0);
		if (@struct.HasValue)
		{
			Struct379 valueOrDefault = @struct.GetValueOrDefault();
			hashSet_1_1.Add(P_0);
			bool flag = smethod_4114(valueOrDefault);
			Enum43 @enum = ((!P_1) ? (flag ? Enum43.enum43_1 : Enum43.enum43) : ((!flag) ? Enum43.enum43_0 : Enum43.enum43));
			if (valueOrDefault.method_2150() >= 0)
			{
				array_2[valueOrDefault.method_2150()] = @enum;
			}
			else if (valueOrDefault.method_2148() >= 0)
			{
				array_1[valueOrDefault.method_2148()] = @enum;
			}
			else
			{
				dictionary_2[valueOrDefault.method_2146()] = @enum;
			}
			smethod_4111();
		}
	}

	public static void smethod_4108((float X, float Y)? stick)
	{
		lock (@object)
		{
			(float, float)? tuple = nullable_1;
			(float, float)? tuple2 = stick;
			bool hasValue = tuple.HasValue;
			if (hasValue == tuple2.HasValue)
			{
				if (!hasValue)
				{
					return;
				}
				(float, float) valueOrDefault = tuple.GetValueOrDefault();
				(float, float) valueOrDefault2 = tuple2.GetValueOrDefault();
				if (valueOrDefault.Item1 == valueOrDefault2.Item1 && valueOrDefault.Item2 == valueOrDefault2.Item2)
				{
					return;
				}
			}
			nullable_1 = stick;
			smethod_4111();
		}
	}

	public static void smethod_4109()
	{
		lock (@object)
		{
			int_5++;
			smethod_4111();
		}
	}

	public static void smethod_4110()
	{
		lock (@object)
		{
			int_5 = Math.Max(0, int_5 - 1);
			smethod_4111();
		}
	}

	internal static void smethod_4111()
	{
		uint num = 0u;
		uint num2 = 0u;
		float[] array = new float[6];
		float[] array2 = new float[6];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -2f;
			array2[i] = 2f;
		}
		bool flag = false;
		foreach (var (num4, enum2) in dictionary_2)
		{
			switch (enum2)
			{
			case Enum43.enum43_0:
				num |= num4;
				break;
			case Enum43.enum43_1:
				num2 |= num4;
				flag = true;
				break;
			}
		}
		for (int j = 0; j < array_1.Length; j++)
		{
			int num5 = ((j != 0) ? 1 : 0);
			if (array_1[j] == Enum43.enum43_0)
			{
				array[num5] = 1f;
			}
			else if (array_1[j] == Enum43.enum43_1)
			{
				array2[num5] = 0f;
				flag = true;
			}
		}
		if (int_5 > 0)
		{
			Struct379? @struct = smethod_4106(StringDecryptor.Decode_85(), -100);
			if (@struct.HasValue)
			{
				Struct379 valueOrDefault = @struct.GetValueOrDefault();
				Enum43 value;
				if (valueOrDefault.method_2148() >= 0 && array_1[valueOrDefault.method_2148()] != Enum43.enum43_0)
				{
					array2[valueOrDefault.method_2148()] = 0f;
				}
				else if (valueOrDefault.method_2146() != 0 && (!dictionary_2.TryGetValue(valueOrDefault.method_2146(), out value) || value != Enum43.enum43_0))
				{
					num2 |= valueOrDefault.method_2146();
				}
			}
		}
		(float, float)? tuple = nullable_1;
		if (tuple.HasValue)
		{
			(float, float) valueOrDefault2 = tuple.GetValueOrDefault();
			array[2] = (array2[2] = Math.Clamp(valueOrDefault2.Item1, -1f, 1f));
			array[3] = (array2[3] = Math.Clamp(valueOrDefault2.Item2, -1f, 1f));
		}
		else
		{
			smethod_4112(array_2[0], 3, 1, array, array2, ref flag);
			smethod_4112(array_2[1], 3, -1, array, array2, ref flag);
			smethod_4112(array_2[3], 2, 1, array, array2, ref flag);
			smethod_4112(array_2[2], 2, -1, array, array2, ref flag);
		}
		ClientCore.smethod_532(num, num2, array, array2);
		if (flag)
		{
			smethod_4113();
		}
	}

	internal static void smethod_4112(Enum43 P_0, int P_1, int P_2, float[] P_3, float[] P_4, ref bool P_5)
	{
		switch (P_0)
		{
		case Enum43.enum43_0:
			if (P_2 > 0)
			{
				P_3[P_1] = 1f;
			}
			else
			{
				P_4[P_1] = -1f;
			}
			break;
		case Enum43.enum43_1:
			if (P_2 > 0)
			{
				P_4[P_1] = Math.Min(P_4[P_1], 0f);
			}
			else
			{
				P_3[P_1] = Math.Max(P_3[P_1], 0f);
			}
			P_5 = true;
			break;
		}
	}

	internal static void smethod_4113()
	{
		if (thread != null)
		{
			return;
		}
		thread = new Thread((ThreadStart)delegate
		{
			while (true)
			{
				Thread.Sleep(5);
				try
				{
					lock (@object)
					{
						bool flag = false;
						foreach (uint item in new List<uint>(dictionary_2.Keys))
						{
							if (dictionary_2[item] == Enum43.enum43_1 && !smethod_4114(new Struct379(item, -1, -1, smethod_4115(item))))
							{
								dictionary_2[item] = Enum43.enum43;
								flag = true;
							}
						}
						for (int i = 0; i < array_1.Length; i++)
						{
							if (array_1[i] == Enum43.enum43_1 && !smethod_4114(new Struct379(0u, (i != 0) ? 1 : 0, -1, (i == 0) ? StringDecryptor.Decode_2049() : StringDecryptor.Decode_2824())))
							{
								array_1[i] = Enum43.enum43;
								flag = true;
							}
						}
						for (int j = 0; j < array_2.Length; j++)
						{
							if (array_2[j] == Enum43.enum43_1 && !smethod_4114(new Struct379(0u, -1, j, StringDecryptor.Decode_0())))
							{
								array_2[j] = Enum43.enum43;
								flag = true;
							}
						}
						if (flag)
						{
							smethod_4111();
						}
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3831(), 234, StringDecryptor.Decode_3832());
				}
			}
		})
		{
			IsBackground = true,
			Name = StringDecryptor.Decode_2961()
		};
		thread.Start();
	}

	internal static bool smethod_4114(Struct379 P_0)
	{
		if (P_0.method_2150() >= 0)
		{
			var (num, num2, _, _) = Class846.smethod_3970();
			return P_0.method_2150() switch
			{
				0 => num2 > 0.3f, 
				1 => num2 < -0.3f, 
				3 => num > 0.3f, 
				_ => num < -0.3f, 
			};
		}
		if (P_0.method_2152().Length > 0)
		{
			return Class846.smethod_3974(P_0.method_2152());
		}
		return false;
	}

	internal static string smethod_4115(uint P_0)
	{
		return Class845.smethod_3962(P_0) ?? StringDecryptor.Decode_0();
	}

	public static bool smethod_4116(short P_0)
	{
		if ((ProcessManager.smethod_4325(P_0) & 0x8000) != 0)
		{
			return true;
		}
		Struct379? @struct = smethod_4105(smethod_4104(P_0));
		if (@struct.HasValue)
		{
			Struct379 valueOrDefault = @struct.GetValueOrDefault();
			return smethod_4114(valueOrDefault);
		}
		return false;
	}

	public static bool smethod_4117(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		if (UtilityHelper.smethod_4000(P_0))
		{
			return true;
		}
		short num = UtilityHelper.smethod_4012(P_0);
		if (num != 0)
		{
			Struct379? @struct = smethod_4105(smethod_4104(num));
			if (@struct.HasValue)
			{
				Struct379 valueOrDefault = @struct.GetValueOrDefault();
				return smethod_4114(valueOrDefault);
			}
		}
		return false;
	}

	[SpecialName]
	public static bool smethod_4118()
	{
		Struct379? @struct = smethod_4106(StringDecryptor.Decode_82(), -99);
		if (@struct.HasValue)
		{
			Struct379 valueOrDefault = @struct.GetValueOrDefault();
			return smethod_4114(valueOrDefault);
		}
		return false;
	}

	[SpecialName]
	public static bool smethod_4119()
	{
		Struct379? @struct = smethod_4106(StringDecryptor.Decode_85(), -100);
		if (@struct.HasValue)
		{
			Struct379 valueOrDefault = @struct.GetValueOrDefault();
			return smethod_4114(valueOrDefault);
		}
		return false;
	}

	[SpecialName]
	public static bool smethod_4120()
	{
		var (x, x2, _, _) = Class846.smethod_3970();
		return MathF.Max(MathF.Abs(x), MathF.Abs(x2)) > 0.3f;
	}
}
