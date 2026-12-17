using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Vortice.Mathematics;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class513
{
	private sealed class Class514(HashSet<nint>, Dictionary<nint, Color4>) : IEquatable<Class514>
	{
		[CompilerGenerated]
		private readonly HashSet<nint> hashSet_1;

		[CompilerGenerated]
		private readonly Dictionary<nint, Color4> dictionary_2;

		[CompilerGenerated]
		private Type property_249
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class514);
			}
		}

		public Class514(HashSet<nint> P_0, Dictionary<nint, Color4> P_1)
		{
			hashSet_1 = P_0;
			dictionary_2 = P_1;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public HashSet<nint> method_1367()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1368(HashSet<nint> P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<nint, Color4> method_1369()
		{
			return dictionary_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1370(Dictionary<nint, Color4> P_0)
		{
			dictionary_2 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3648());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1371(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_1371(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_3649());
			P_0.Append(method_1367());
			P_0.Append(StringDecryptor.Decode_3650());
			P_0.Append(method_1369());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class514? P_0, Class514? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class514? P_0, Class514? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(property_249) * -1521134295 + EqualityComparer<HashSet<nint>>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<Dictionary<nint, Color4>>.Default.GetHashCode(dictionary_2);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class514);
		}

		[CompilerGenerated]
		public bool Equals(Class514? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_249 == P_0.property_249 && EqualityComparer<HashSet<nint>>.Default.Equals(P_0, P_0.P_0))
				{
					return EqualityComparer<Dictionary<nint, Color4>>.Default.Equals(dictionary_2, P_0.dictionary_2);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class514 method_1372()
		{
			return new Class514(this);
		}

		[CompilerGenerated]
		private Class514(Class514 P_0)
		{
			hashSet_1 = P_0.hashSet_1;
			dictionary_2 = P_0.dictionary_2;
		}

		[CompilerGenerated]
		public void method_1373(out HashSet<nint> P_0, out Dictionary<nint, Color4> P_1)
		{
			P_0 = method_1367();
			P_1 = method_1369();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class515
	{
		public static readonly Class515 class515 = new Class515();

		public static Converter<(string Material, string Pattern), string> converter_2;

		internal string method_1374((string Material, string Pattern) t)
		{
			return t.Material;
		}
	}

	[CompilerGenerated]
	private sealed class Class516
	{
		public int @int;

		internal void method_1375()
		{
			Interlocked.Increment(ref @int);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Struct210
	{
		public Vector3? nullable_1;
	}

	[CompilerGenerated]
	private sealed class Class517
	{
		public CancellationTokenSource cancellationTokenSource;

		internal void method_1376()
		{
			smethod_2326(cancellationTokenSource.Token);
		}
	}

	private const int @int = 250;

	private static readonly object @object = new object();

	private static CancellationTokenSource? cancellationTokenSource;

	private static volatile bool @bool;

	private static volatile bool bool_0 = true;

	private static volatile bool bool_1 = true;

	private static readonly Class514 class514 = new Class514(new HashSet<nint>(), new Dictionary<nint, Color4>());

	private static volatile Class514 class514_0 = class514;

	private const double @double = 8.0;

	public static bool smethod_2321(bool P_0)
	{
		Class518 @class = Class518.smethod_2332();
		bool_0 = @class.property_250;
		bool_1 = @class.property_251;
		lock (@object)
		{
			if (P_0 == @bool)
			{
				return true;
			}
			@bool = P_0;
			Class513.cancellationTokenSource?.Cancel();
			Class513.cancellationTokenSource = null;
			class514_0 = class514;
			if (P_0)
			{
				CancellationTokenSource cancellationTokenSource = (Class513.cancellationTokenSource = new CancellationTokenSource());
				Thread thread = new Thread((ThreadStart)delegate
				{
					smethod_2326(cancellationTokenSource.Token);
				});
				thread.IsBackground = true;
				thread.Name = StringDecryptor.Decode_1273();
				thread.Priority = ThreadPriority.BelowNormal;
				thread.Start();
			}
		}
		Class988.smethod_4625().method_2471(StringDecryptor.Decode_1274(), P_0);
		if (!P_0)
		{
			Class988.smethod_4625().method_2473(StringDecryptor.Decode_1274(), StringDecryptor.Decode_0());
		}
		return true;
	}

	internal static void smethod_2322()
	{
		smethod_2321(Class975.smethod_4609(StringDecryptor.Decode_1275()));
	}

	public static bool smethod_2323(nint P_0)
	{
		if (@bool && bool_0)
		{
			return class514_0.method_1367().Contains(P_0);
		}
		return false;
	}

	public static bool smethod_2324()
	{
		if (!@bool || !bool_0)
		{
			return false;
		}
		HashSet<nint> hashSet = class514_0.method_1367();
		if (hashSet.Count == 0)
		{
			return false;
		}
		nint num = Class103.smethod_202();
		if (num != IntPtr.Zero)
		{
			return hashSet.Contains(num);
		}
		(float, float, float, nint)? tuple = Class103.smethod_690();
		if (tuple.HasValue)
		{
			(float, float, float, nint) valueOrDefault = tuple.GetValueOrDefault();
			(float, float)? tuple2 = Class103.smethod_691();
			if (tuple2.HasValue)
			{
				(float, float) valueOrDefault2 = tuple2.GetValueOrDefault();
				double num2 = 1.62;
				double num3 = valueOrDefault.Item1;
				double num4 = (double)valueOrDefault.Item2 - num2 + 1.62;
				double num5 = valueOrDefault.Item3;
				double num6 = (double)valueOrDefault2.Item1 * (Math.PI / 180.0);
				double num7 = (double)valueOrDefault2.Item2 * (Math.PI / 180.0);
				double num8 = (0.0 - Math.Sin(num6)) * Math.Cos(num7);
				double num9 = 0.0 - Math.Sin(num7);
				double num10 = Math.Cos(num6) * Math.Cos(num7);
				double num11 = double.MaxValue;
				bool result = false;
				{
					foreach (var item in Class103.smethod_838(valueOrDefault.Item4).Entities)
					{
						double num12 = (double)item.X - num3;
						double num13 = (double)item.Z - num5;
						double num14 = (double)item.Y - num2;
						double num15 = num12 * num12 + num13 * num13;
						if (!(num15 >= num11) && !(num15 > 64.0) && Class440.smethod_2109(num3, num4, num5, num8, num9, num10, (double)item.X - 0.4, num14 - 0.1, (double)item.Z - 0.4, (double)item.X + 0.4, num14 + 1.8 + 0.1, (double)item.Z + 0.4, 8.0))
						{
							num11 = num15;
							result = hashSet.Contains(item.Ptr);
						}
					}
					return result;
				}
			}
		}
		return false;
	}

	public static Color4? smethod_2325(nint P_0)
	{
		if (!@bool || !bool_1 || !class514_0.method_1369().TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	private static void smethod_2326(CancellationToken P_0)
	{
		Class510 @class = new Class510();
		int num = -1;
		Enum17 @enum = Enum17.enum17;
		int @int = 0;
		Action action = delegate
		{
			Interlocked.Increment(ref @int);
		};
		Class905.sproperty_14.method_2283(action);
		Class905.sproperty_14.method_2285(action);
		try
		{
			while (!P_0.IsCancellationRequested)
			{
				try
				{
					int num2 = Volatile.Read(in @int);
					if (num2 != num)
					{
						num = num2;
						@class.method_1359();
						smethod_2328(class514, P_0);
					}
					if (Class905.sproperty_14.method_2281() == 1)
					{
						smethod_2327(@class, P_0);
					}
					Enum17 enum2 = (@class.method_1358() ? @class.method_1357() : Enum17.enum17);
					if (enum2 != @enum && !P_0.IsCancellationRequested)
					{
						@enum = enum2;
						Class988.smethod_4625().method_2473(StringDecryptor.Decode_1274(), (enum2 == Enum17.enum17) ? StringDecryptor.Decode_0() : enum2.ToString());
					}
				}
				catch (Exception ex)
				{
					Class918.smethod_4230(ex, StringDecryptor.Decode_1276(), 129, StringDecryptor.Decode_1277());
				}
				P_0.WaitHandle.WaitOne(250);
			}
		}
		finally
		{
			Class905.sproperty_14.method_2284(action);
			Class905.sproperty_14.method_2286(action);
		}
	}

	private static void smethod_2327(Class510 P_0, CancellationToken P_1)
	{
		nint num = Class953.sproperty_16.method_2350();
		if ((long)num < 65536L)
		{
			return;
		}
		Struct210 @struct = default(Struct210);
		@struct.nullable_1 = Class103.smethod_193(num)?.method_316();
		Dictionary<nint, Struct209> dictionary = new Dictionary<nint, Struct209>();
		foreach (Class103.Struct28 item in Class103.smethod_196())
		{
			if (item.method_340() == StringDecryptor.Decode_237() && item.method_338() != num)
			{
				dictionary[item.method_338()] = smethod_2329(item.method_338(), smethod_2331(item.method_342(), item.method_344(), item.method_346(), ref @struct));
			}
		}
		foreach (var item2 in Class103.smethod_197())
		{
			if (item2.Ptr != num && !dictionary.ContainsKey(item2.Ptr))
			{
				dictionary[item2.Ptr] = smethod_2329(item2.Ptr, smethod_2331(item2.X, item2.Y, item2.Z, ref @struct));
			}
		}
		if (!Class103.smethod_1010(num).HasValue)
		{
			return;
		}
		P_0.method_1361(smethod_2329(num, 0f), dictionary, Environment.TickCount64);
		HashSet<nint> hashSet = new HashSet<nint>();
		Dictionary<nint, Color4> dictionary2 = new Dictionary<nint, Color4>();
		foreach (nint key in dictionary.Keys)
		{
			if (P_0.method_1363(key))
			{
				hashSet.Add(key);
			}
			Color4? color = smethod_2330(P_0.method_1364(key));
			if (color.HasValue)
			{
				Color4 valueOrDefault = color.GetValueOrDefault();
				dictionary2[key] = valueOrDefault;
			}
		}
		smethod_2328(new Class514(hashSet, dictionary2), P_1);
	}

	private static void smethod_2328(Class514 P_0, CancellationToken P_1)
	{
		lock (@object)
		{
			if (!P_1.IsCancellationRequested)
			{
				class514_0 = P_0;
			}
		}
	}

	private static Struct209 smethod_2329(nint P_0, float P_1)
	{
		Class518 @class = Class518.smethod_2332();
		Struct208? @struct = null;
		Struct208? struct2 = null;
		Struct208? struct3 = null;
		string text = StringDecryptor.Decode_0();
		bool flag = false;
		bool flag2 = false;
		(List<int>, List<(string, string)>, int)? tuple = Class103.smethod_1010(P_0);
		if (tuple.HasValue)
		{
			(List<int>, List<(string, string)>, int) valueOrDefault = tuple.GetValueOrDefault();
			flag = valueOrDefault.Item3 > 0;
			if (@class.property_252)
			{
				@struct = Class510.smethod_2313(valueOrDefault.Item1);
			}
			if (@class.property_253)
			{
				struct2 = Class510.smethod_2314(valueOrDefault.Item2.ConvertAll(((string Material, string Pattern) t) => t.Material));
				foreach (var item4 in valueOrDefault.Item2)
				{
					text = ((text.Length == 0 || text == item4.Item2) ? item4.Item2 : StringDecryptor.Decode_1278());
				}
			}
		}
		if (@class.property_254)
		{
			(string Synced, string Copy, string Plain) tuple2 = Class103.smethod_1008(P_0);
			string item = tuple2.Synced;
			string item2 = tuple2.Copy;
			string item3 = tuple2.Plain;
			string obj = ((item.Length > 0) ? item : item2);
			struct3 = Class510.smethod_2315(obj, item3);
			flag2 = Class510.smethod_2316(obj, item3);
		}
		return new Struct209(@struct, struct2, struct3, text, P_1, flag, flag2);
	}

	private static Color4? smethod_2330(Enum17 P_0)
	{
		return P_0 switch
		{
			Enum17.enum17_0 => new Color4(1f, 0.27f, 0.27f), 
			Enum17.enum17_1 => new Color4(1f, 0.6f, 0.15f), 
			Enum17.enum17_2 => new Color4(1f, 0.9f, 0.25f), 
			Enum17.enum17_3 => new Color4(0.35f, 0.9f, 0.35f), 
			Enum17.enum17_4 => new Color4(0.3f, 0.9f, 0.95f), 
			Enum17.enum17_5 => new Color4(0.35f, 0.5f, 1f), 
			Enum17.enum17_6 => new Color4(0.7f, 0.35f, 1f), 
			Enum17.enum17_7 => new Color4(1f, 0.5f, 0.8f), 
			Enum17.enum17_8 => new Color4(1f, 1f, 1f), 
			Enum17.enum17_9 => new Color4(0.65f, 0.65f, 0.68f), 
			Enum17.enum17_10 => new Color4(0.25f, 0.25f, 0.28f), 
			_ => null, 
		};
	}

	[CompilerGenerated]
	internal static float smethod_2331(float P_0, float P_1, float P_2, ref Struct210 P_3)
	{
		if (P_3.nullable_1.HasValue)
		{
			Vector3 valueOrDefault = P_3.nullable_1.GetValueOrDefault();
			return Vector3.Distance(valueOrDefault, new Vector3(P_0, P_1, P_2));
		}
		return float.NaN;
	}
}
