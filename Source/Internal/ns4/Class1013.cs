using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;

namespace ns4;

internal static class Class1013
{
	internal sealed class Class1014(string P_0, string P_1, float P_2) : IEquatable<Class1014>
	{
		[CompilerGenerated]
		internal string @string = P_0;

		[CompilerGenerated]
		internal string CardId = P_1;

		[CompilerGenerated]
		internal float @float = P_2;

		[CompilerGenerated]
		internal Type property_446
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class1014);
			}
		}


		[SpecialName]
		[CompilerGenerated]
		public string method_2527()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2528(string P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2529()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2530(string P_0)
		{
			CardId = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2531()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2532(float P_0)
		{
			@float = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3855());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2533(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_2533(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_1721());
			P_0.Append((object?)method_2527());
			P_0.Append(StringDecryptor.Decode_3856());
			P_0.Append((object?)method_2529());
			P_0.Append(StringDecryptor.Decode_1267());
			P_0.Append(method_2531().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class1014? P_0, Class1014? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class1014? P_0, Class1014? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(property_446) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CardId)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class1014);
		}

		[CompilerGenerated]
		public bool Equals(Class1014? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_446 == P_0.property_446 && EqualityComparer<string>.Default.Equals(CardId, P_0.CardId))
				{
					return EqualityComparer<float>.Default.Equals(@float, P_0.@float);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class1014 method_2534()
		{
			return this;
		}


		[CompilerGenerated]
		public void method_2535(out string P_0, out string P_1, out float P_2)
		{
			P_0 = method_2527();
			P_1 = method_2529();
			P_2 = method_2531();
		}
	}

	[CompilerGenerated]
	internal static class Class1015
	{
		public static ThreadStart threadStart;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class1016
	{
		public static readonly Class1016 class1016 = new Class1016();

		public static Action action;

		public static Action action_0;

		public static Func<Class1014, float> func_2;

		public static Func<ClientCore.Struct44, string> func_2_0;

		internal void method_2536()
		{
			smethod_4703(StringDecryptor.Decode_3857());
		}

		internal void method_2537()
		{
			smethod_4703(StringDecryptor.Decode_3858());
		}

		internal float method_2538(Class1014 P_0)
		{
			return P_0.method_2531();
		}

		internal string method_2539(ClientCore.Struct44 P_0)
		{
			if (P_0.method_647().Length != 0)
			{
				return P_0.method_647() + smethod_4702(regex.Replace(P_0.method_649(), StringDecryptor.Decode_0()));
			}
			return StringDecryptor.Decode_449();
		}
	}

	internal const string @string = "teams_debug.txt";

	internal const string CardId = "teams_log.txt";

	internal const int @int = 121;

	internal const int int_0 = 1000;

	internal const int int_1 = 30;

	internal const long @long = 20971520L;

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static readonly object @object = new object();

	internal static int int_2;

	internal static bool @bool;

	internal static long long_0;

	internal static StreamWriter? streamWriter;

	internal static readonly Regex regex = new Regex(StringDecryptor.Decode_3312());

	public static void smethod_4696()
	{
		if (Interlocked.Exchange(ref int_2, 1) == 0 && File.Exists(Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_3291())))
		{
			try
			{
				streamWriter = new StreamWriter(Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_3292()), append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
				{
					AutoFlush = true
				};
			}
			catch (Exception)
			{
				return;
			}
			@bool = true;
			DisposableResource.sproperty_14.method_2283(delegate
			{
				smethod_4703(StringDecryptor.Decode_3857());
			});
			DisposableResource.sproperty_14.method_2285(delegate
			{
				smethod_4703(StringDecryptor.Decode_3858());
			});
			Thread thread = new Thread(smethod_4698);
			thread.IsBackground = true;
			thread.Name = StringDecryptor.Decode_3293();
			thread.Priority = ThreadPriority.BelowNormal;
			thread.Start();
		}
	}

	public static void smethod_4697(string P_0)
	{
		if (@bool)
		{
			smethod_4703(StringDecryptor.Decode_3294() + P_0);
		}
	}

	internal static void smethod_4698()
	{
		Dictionary<nint, string> dictionary = new Dictionary<nint, string>();
		bool flag = false;
		int num = 0;
		long num2 = 0L;
		while (true)
		{
			Thread.Sleep(30);
			try
			{
				bool num3 = (ProcessManager.smethod_4325(121) & 0x8000) != 0;
				bool flag2 = num3 && !flag;
				flag = num3;
				if (DisposableResource.sproperty_14.method_2281() != 1)
				{
					dictionary.Clear();
					continue;
				}
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				if (!flag2 && elapsedMilliseconds < num2)
				{
					continue;
				}
				num2 = elapsedMilliseconds + 1000;
				Class95.smethod_123();
				Dictionary<nint, Class1014> dictionary2 = smethod_4699();
				nint key;
				Class1014 value;
				if (flag2)
				{
					num++;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 4);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3295());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1054());
					defaultInterpolatedStringHandler.AppendFormatted(dictionary2.Count);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3296());
					defaultInterpolatedStringHandler.AppendFormatted(Class85.smethod_90());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3297());
					defaultInterpolatedStringHandler.AppendFormatted(Class85.smethod_91());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
					smethod_4703(defaultInterpolatedStringHandler.ToStringAndClear());
					foreach (Class1014 item in dictionary2.Values.OrderBy((Class1014 P_0) => P_0.method_2531()))
					{
						smethod_4703(smethod_4701(StringDecryptor.Decode_3298(), item));
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3299());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_16());
					defaultInterpolatedStringHandler.AppendFormatted(dictionary2.Count);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3300());
					NotificationManager.ShowNotification(defaultInterpolatedStringHandler.ToStringAndClear(), 2.5);
				}
				else
				{
					foreach (KeyValuePair<nint, Class1014> item2 in dictionary2)
					{
						item2.Deconstruct(out key, out value);
						nint key2 = key;
						Class1014 @class = value;
						string value2;
						bool flag3 = dictionary.TryGetValue(key2, out value2);
						if (!flag3 || value2 != @class.method_2529())
						{
							smethod_4703(smethod_4701(flag3 ? StringDecryptor.Decode_3302() : StringDecryptor.Decode_3301(), @class));
						}
					}
				}
				dictionary.Clear();
				foreach (KeyValuePair<nint, Class1014> item3 in dictionary2)
				{
					item3.Deconstruct(out key, out value);
					nint key3 = key;
					Class1014 class2 = value;
					dictionary[key3] = class2.method_2529();
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3303(), 100, StringDecryptor.Decode_1277());
			}
		}
	}

	internal static Dictionary<nint, Class1014> smethod_4699()
	{
		Dictionary<nint, Class1014> dictionary = new Dictionary<nint, Class1014>();
		nint num = Class953.sproperty_16.method_2350();
		if ((long)num < 65536L)
		{
			return dictionary;
		}
		dictionary[num] = smethod_4700(num, StringDecryptor.Decode_3304(), 0f);
		Vector3? vector = ClientCore.smethod_193(num)?.method_316();
		foreach (ClientCore.Struct28 item in ClientCore.smethod_196())
		{
			if (!(item.method_340() != StringDecryptor.Decode_237()) && item.method_338() != num)
			{
				nint key = item.method_338();
				nint num2 = item.method_338();
				string text = StringDecryptor.Decode_237();
				float num3;
				if (vector.HasValue)
				{
					Vector3 valueOrDefault = vector.GetValueOrDefault();
					num3 = Vector3.Distance(valueOrDefault, new Vector3(item.method_342(), item.method_344(), item.method_346()));
				}
				else
				{
					num3 = -1f;
				}
				dictionary[key] = smethod_4700(num2, text, num3);
			}
		}
		return dictionary;
	}

	internal static Class1014 smethod_4700(nint P_0, string P_1, float P_2)
	{
		(string Synced, string Copy, string Plain) tuple = ClientCore.smethod_1008(P_0);
		string item = tuple.Synced;
		string item2 = tuple.Copy;
		string item3 = tuple.Plain;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_3305()).Append(smethod_4702(item)).Append('"');
		if (item2 != item)
		{
			stringBuilder.Append(StringDecryptor.Decode_3306()).Append(smethod_4702(item2)).Append('"');
		}
		stringBuilder.Append(StringDecryptor.Decode_3307()).Append(smethod_4702(item3)).Append('"');
		foreach (var (value, text) in ClientCore.smethod_1009(P_0))
		{
			if (text.Length <= 200)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 2, stringBuilder2);
				handler.AppendLiteral(StringDecryptor.Decode_3308());
				handler.AppendFormatted(value);
				handler.AppendLiteral(StringDecryptor.Decode_3309());
				handler.AppendFormatted(smethod_4702(text));
				handler.AppendLiteral(StringDecryptor.Decode_339());
				stringBuilder2.Append(ref handler);
			}
		}
		ClientCore.Struct44[] array = ClientCore.smethod_1013(P_0);
		stringBuilder.Append(StringDecryptor.Decode_3310());
		if (array == null)
		{
			stringBuilder.Append(StringDecryptor.Decode_1067());
		}
		else
		{
			stringBuilder.Append('[').Append(string.Join(StringDecryptor.Decode_1050(), array.Select((ClientCore.Struct44 @struct) => (@struct.method_647().Length != 0) ? (@struct.method_647() + smethod_4702(regex.Replace(@struct.method_649(), StringDecryptor.Decode_0()))) : StringDecryptor.Decode_449()))).Append(']');
		}
		return new Class1014(P_1, stringBuilder.ToString(), P_2);
	}

	internal static string smethod_4701(string P_0, Class1014 P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 4);
		defaultInterpolatedStringHandler.AppendFormatted<string>(P_0, -6);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendFormatted<string>(P_1.method_2527(), -6);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.method_2531(), 5, StringDecryptor.Decode_1093());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2020());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.method_2529());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static string smethod_4702(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c in P_0)
		{
			if (c < ' ' || (c >= '\ue000' && c <= '\uf8ff'))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
				handler.AppendLiteral(StringDecryptor.Decode_495());
				handler.AppendFormatted((int)c, StringDecryptor.Decode_496());
				stringBuilder2.Append(ref handler);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	internal static void smethod_4703(string P_0)
	{
		lock (@object)
		{
			if (streamWriter == null || long_0 > 20971520)
			{
				return;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, 8, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			long_0 += text.Length;
			try
			{
				streamWriter.WriteLine(text);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3303(), 157, StringDecryptor.Decode_3311());
			}
		}
	}
}
