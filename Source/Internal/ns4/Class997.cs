using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns4;

internal static class Class997
{
	internal sealed class Class998
	{
		public string @string = StringDecryptor.Decode_0();

		public long @long;

		public BitmapSource? bitmapSource;

		public int @int;

		public byte[]? array;

		public int int_0;
	}

	[CompilerGenerated]
	internal static class Class999
	{
		public static Action action;

		public static Action action_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class1000
	{
		public static readonly Class1000 class1000 = new Class1000();

		public static Func<KeyValuePair<string, Class998>, bool> func_2;

		public static Func<KeyValuePair<string, Class998>, long> func_2_0;

		public static Func<KeyValuePair<string, Class998>, (string Key, string Raw, DateTimeOffset)> func_2_1;

		public static Func<Task?> func_1;

		internal bool method_2497(KeyValuePair<string, Class998> P_0)
		{
			if (P_0.Value.@long > 0)
			{
				return !ClientCore.smethod_837(P_0.Key);
			}
			return false;
		}

		internal long method_2498(KeyValuePair<string, Class998> P_0)
		{
			return P_0.Value.@long;
		}

		internal (string Key, string Raw, DateTimeOffset) method_2499(KeyValuePair<string, Class998> P_0)
		{
			return (Key: P_0.Key, Raw: P_0.Value.@string, DateTimeOffset.FromUnixTimeMilliseconds(P_0.Value.@long));
		}

		internal async Task? method_2500()
		{
			await Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
			Interlocked.Exchange(ref @int, 0);
			Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_4648));
		}
	}

	internal static readonly object @object = new object();

	internal static readonly Dictionary<string, Class998> dictionary_2 = new Dictionary<string, Class998>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	internal static Action<string>? action_1;

	internal static bool @bool;

	internal static int @int;

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4638(Action<string>? value)
	{
		Action<string> action = action_1;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4639(Action<string>? value)
	{
		Action<string> action = action_1;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	public static bool smethod_4640(string P_0)
	{
		return smethod_4641(P_0) != null;
	}

	public static BitmapSource? smethod_4641(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		lock (@object)
		{
			Class998 value;
			return dictionary_2.TryGetValue(P_0, out value) ? value.bitmapSource : null;
		}
	}

	public static string? smethod_4642(string P_0)
	{
		lock (@object)
		{
			Class998 value;
			return (dictionary_2.TryGetValue(P_0, out value) && value.@string.Length > 0) ? value.@string : null;
		}
	}

	public static DateTimeOffset? smethod_4643(string P_0)
	{
		lock (@object)
		{
			Class998 value;
			return (dictionary_2.TryGetValue(P_0, out value) && value.@long > 0) ? new DateTimeOffset?(DateTimeOffset.FromUnixTimeMilliseconds(value.@long)) : ((DateTimeOffset?)null);
		}
	}

	public static List<(string Name, string Raw, DateTimeOffset Seen)> smethod_4644(int P_0)
	{
		lock (@object)
		{
			return (from keyValuePair in (from keyValuePair in dictionary_2
					where keyValuePair.Value.@long > 0 && !ClientCore.smethod_837(keyValuePair.Key)
					orderby keyValuePair.Value.@long descending
					select keyValuePair).Take(P_0)
				select (Key: keyValuePair.Key, Raw: keyValuePair.Value.@string, DateTimeOffset.FromUnixTimeMilliseconds(keyValuePair.Value.@long))).ToList();
		}
	}

	internal static void smethod_4645(string P_0, string P_1, ClientCore.Struct43? P_2)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		Class998 value;
		bool flag;
		lock (@object)
		{
			if (!dictionary_2.TryGetValue(P_0, out value))
			{
				value = (dictionary_2[P_0] = new Class998());
			}
			flag = value.@string != P_1;
			value.@string = P_1;
			value.@long = default!;
		}
		if (flag && Class841.smethod_3928().method_2069(P_0))
		{
			smethod_4647();
		}
		if (!P_2.HasValue)
		{
			return;
		}
		ClientCore.Struct43 valueOrDefault = P_2.GetValueOrDefault();
		if (valueOrDefault.method_639() <= 0 || valueOrDefault.method_641().Length < valueOrDefault.method_639() * valueOrDefault.method_639() * 4)
		{
			return;
		}
		int num2 = smethod_4653(valueOrDefault.method_641());
		lock (@object)
		{
			if (value.@int == num2)
			{
				return;
			}
		}
		BitmapSource bitmapSource = BitmapSource.Create(valueOrDefault.method_639(), valueOrDefault.method_639(), 96.0, 96.0, PixelFormats.Pbgra32, null, valueOrDefault.method_641(), valueOrDefault.method_639() * 4);
		bitmapSource.Freeze();
		lock (@object)
		{
			value.bitmapSource = bitmapSource;
			value.@int = num2;
			value.array = (byte[])valueOrDefault.method_641().Clone();
			value.int_0 = valueOrDefault.method_639();
		}
		action_1?.Invoke(P_0);
		if (Class841.smethod_3928().method_2069(P_0))
		{
			smethod_4647();
		}
	}

	internal static void smethod_4646()
	{
		@bool = true;
		List<string> list = new List<string>();
		try
		{
			foreach (var (text2, jsonNode2) in Class7.smethod_1().method_19(StringDecryptor.Decode_222(), StringDecryptor.Decode_225(), new JsonObject()) ?? new JsonObject())
			{
				if (!(jsonNode2 is JsonObject jsonObject))
				{
					continue;
				}
				string text3 = smethod_4652(jsonObject[StringDecryptor.Decode_3267()]);
				string text4 = smethod_4652(jsonObject[StringDecryptor.Decode_2637()]);
				string s = smethod_4652(jsonObject[StringDecryptor.Decode_3268()]);
				int value;
				int num = ((jsonObject[StringDecryptor.Decode_322()] is JsonValue jsonValue && jsonValue.TryGetValue<int>(out value)) ? value : 0);
				BitmapSource bitmapSource = null;
				byte[] array = null;
				try
				{
					array = ((text4.Length > 0) ? smethod_4650(text4, num) : Convert.FromBase64String(s));
					if (array != null && num > 0 && array.Length >= num * num * 4)
					{
						bitmapSource = BitmapSource.Create(num, num, 96.0, 96.0, PixelFormats.Pbgra32, null, array, num * 4);
						bitmapSource.Freeze();
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3269(), 127, StringDecryptor.Decode_3270());
				}
				lock (@object)
				{
					if (dictionary_2.ContainsKey(text2))
					{
						continue;
					}
					dictionary_2[text2] = new Class998
					{
						@string = text3,
						bitmapSource = bitmapSource,
						@int = ((bitmapSource != null) ? smethod_4653(array) : 0),
						array = ((bitmapSource != null) ? array : null),
						int_0 = ((bitmapSource != null) ? num : 0)
					};
					goto IL_01d4;
				}
				IL_01d4:
				list.Add(text2);
			}
		}
		catch (Exception)
		{
		}
		foreach (string item in list)
		{
			action_1?.Invoke(item);
		}
		Class841.smethod_3928().method_2066(smethod_4647);
		Class841.smethod_3928().method_2065(smethod_4647);
	}

	internal static void smethod_4647()
	{
		if (@bool && Interlocked.Exchange(ref @int, 1) != 1)
		{
			Task.Run(async delegate
			{
				await Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
				Interlocked.Exchange(ref @int, 0);
				Application.Current?.Dispatcher.BeginInvoke(new Action(smethod_4648));
			});
		}
	}

	internal static void smethod_4648()
	{
		JsonObject jsonObject = new JsonObject();
		foreach (string item in Class841.smethod_3928().method_2078())
		{
			lock (@object)
			{
				if (!dictionary_2.TryGetValue(item, out Class998 value) || (value.array == null && value.@string.Length == 0))
				{
					continue;
				}
				JsonObject jsonObject2 = new JsonObject
				{
					[StringDecryptor.Decode_3267()] = value.@string,
					[StringDecryptor.Decode_322()] = ((value.array != null) ? value.int_0 : 0)
				};
				if (value.array != null)
				{
					string text = smethod_4649(value.array, value.int_0);
					if (text != null)
					{
						jsonObject2[StringDecryptor.Decode_2637()] = default!;
					}
					else
					{
						jsonObject2[StringDecryptor.Decode_3268()] = Convert.ToBase64String(value.array);
					}
				}
				jsonObject[item] = jsonObject2;
			}
		}
		try
		{
			Class7.smethod_1().method_20(StringDecryptor.Decode_222(), StringDecryptor.Decode_225(), jsonObject);
		}
		catch (Exception)
		{
		}
	}

	internal static string? smethod_4649(byte[] P_0, int P_1)
	{
		int num = P_1 * P_1;
		if (P_1 <= 0 || P_0.Length < num * 4)
		{
			return null;
		}
		List<uint> list = new List<uint>();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			uint num2 = BitConverter.ToUInt32(P_0, i * 4);
			if (!dictionary.TryGetValue(num2, out var value))
			{
				if (list.Count == 256)
				{
					return null;
				}
				value = (dictionary[num2] = list.Count);
				list.Add(num2);
			}
			array[i] = value;
		}
		int num3 = smethod_4651(list.Count);
		byte[] array2 = new byte[1 + list.Count * 4 + (num * num3 + 7) / 8];
		array2[0] = (byte)(list.Count - 1);
		for (int j = 0; j < list.Count; j++)
		{
			BitConverter.TryWriteBytes(array2.AsSpan(1 + j * 4, 4), list[j]);
		}
		int num4 = 1 + list.Count * 4;
		for (int k = 0; k < num; k++)
		{
			int num5 = k * num3;
			array2[num4 + num5 / 8] |= (byte)(array[k] << 8 - num3 - num5 % 8);
		}
		return Convert.ToBase64String(array2);
	}

	internal static byte[]? smethod_4650(string P_0, int P_1)
	{
		if (P_1 <= 0)
		{
			return null;
		}
		byte[] array = Convert.FromBase64String(P_0);
		if (array.Length < 1)
		{
			return null;
		}
		int num = array[0] + 1;
		int num2 = P_1 * P_1;
		int num3 = smethod_4651(num);
		int num4 = 1 + num * 4;
		if (array.Length < num4 + (num2 * num3 + 7) / 8)
		{
			return null;
		}
		byte[] array2 = new byte[num2 * 4];
		int num5 = (1 << num3) - 1;
		for (int i = 0; i < num2; i++)
		{
			int num6 = i * num3;
			int num7 = (array[num4 + num6 / 8] >> 8 - num3 - num6 % 8) & num5;
			if (num7 >= num)
			{
				return null;
			}
			Buffer.BlockCopy(array, 1 + num7 * 4, array2, i * 4, 4);
		}
		return array2;
	}

	internal static int smethod_4651(int P_0)
	{
		if (P_0 > 2)
		{
			if (P_0 > 4)
			{
				if (P_0 > 16)
				{
					return 8;
				}
				return 4;
			}
			return 2;
		}
		return 1;
	}

	internal static string smethod_4652(JsonNode? n)
	{
		if (!(n is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return StringDecryptor.Decode_0();
		}
		return value;
	}

	internal static int smethod_4653(byte[] P_0)
	{
		HashCode hashCode = default(HashCode);
		hashCode.AddBytes(P_0);
		return hashCode.ToHashCode() | 1;
	}
}
