using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;

namespace ns3;

public sealed class Class841
{
	public enum Enum40
	{
		enum40,
		enum40_0,
		enum40_1,
		enum40_2
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class842
	{
		public static readonly Class842 class842 = new Class842();

		public static Func<string, string> func_2;

		public static Func<string, string> func_2_0;

		internal string method_2083(string P_0)
		{
			return P_0;
		}

		internal string method_2084(string P_0)
		{
			return P_0;
		}

		internal Class841 method_2085()
		{
			return new Class841();
		}
	}

	internal static readonly Lazy<Class841> lazy_1 = new Lazy<Class841>(() => new Class841());

	internal HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	internal HashSet<string> hashSet_1_0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	internal object @object = new object();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	internal string @string = StringDecryptor.Decode_967();

	[CompilerGenerated]
	internal Action? action;

	[SpecialName]
	public static Class841 smethod_3928()
	{
		return lazy_1.Value;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2059()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2060(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2061()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2062(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	public string method_2063()
	{
		return @string;
	}

	[SpecialName]
	public void method_2064(string P_0)
	{
		@string = P_0;
		method_2068();
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2065(Action? P_0)
	{
		Action action = this.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref this.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2066(Action? P_0)
	{
		Action action = this.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref this.action, value, action2);
		}
		while ((object)action != action2);
	}

	internal Class841()
	{
	}

	public void method_2067(bool P_0, string P_1, IEnumerable<string>? initialFriends = null, bool P_3 = true, IEnumerable<string>? capeFriends = null)
	{
		method_2060(P_0);
		method_2062(P_3);
		@string = (string.IsNullOrWhiteSpace(P_1) ? StringDecryptor.Decode_967() : P_1);
		lock (@object)
		{
			hashSet_1.Clear();
			if (initialFriends != null)
			{
				foreach (string initialFriend in initialFriends)
				{
					string text = smethod_3929(initialFriend);
					if (!string.IsNullOrWhiteSpace(text))
					{
						hashSet_1.Add(text);
					}
				}
			}
			hashSet_1_0.Clear();
			if (capeFriends != null)
			{
				foreach (string capeFriend in capeFriends)
				{
					string item = smethod_3929(capeFriend);
					if (hashSet_1.Contains(item))
					{
						hashSet_1_0.Add(item);
					}
				}
			}
		}
		method_2068();
	}

	public void method_2068()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_2811());
		if (string.IsNullOrWhiteSpace(@string) || @string.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_2811(), @string, delegate
		{
			if (method_2059() && WindowManager.sproperty_12 != null && WindowManager.sproperty_12.method_2244() && (ThreadWorker.sproperty_11 == null || !ThreadWorker.sproperty_11.method_2210()) && !GuiOverlayManager.Instance.OverlayShown)
			{
				method_2080();
			}
		}));
	}

	public bool method_2069(string? P_0)
	{
		if (!method_2059() || string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = smethod_3929(P_0);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		lock (@object)
		{
			return hashSet_1.Contains(text);
		}
	}

	public bool method_2070(string P_0)
	{
		string text = smethod_3929(P_0);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		bool flag;
		lock (@object)
		{
			flag = hashSet_1.Add(text);
		}
		if (flag)
		{
			action?.Invoke();
		}
		return flag;
	}

	public bool method_2071(string P_0)
	{
		string text = smethod_3929(P_0);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		bool flag;
		lock (@object)
		{
			flag = hashSet_1.Remove(text);
			hashSet_1_0.Remove(text);
		}
		if (flag)
		{
			action?.Invoke();
		}
		return flag;
	}

	public bool method_2072(string P_0)
	{
		string text = smethod_3929(P_0);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		bool result;
		lock (@object)
		{
			if (hashSet_1.Contains(text))
			{
				hashSet_1.Remove(text);
				hashSet_1_0.Remove(text);
				result = false;
			}
			else
			{
				hashSet_1.Add(text);
				result = true;
			}
		}
		action?.Invoke();
		return result;
	}

	public void method_2073()
	{
		lock (@object)
		{
			hashSet_1.Clear();
			hashSet_1_0.Clear();
		}
		action?.Invoke();
	}

	public bool method_2074(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string item = smethod_3929(P_0);
		lock (@object)
		{
			return hashSet_1_0.Contains(item);
		}
	}

	[SpecialName]
	public bool method_2075()
	{
		lock (@object)
		{
			return hashSet_1_0.Count > 0;
		}
	}

	public void method_2076(string P_0, bool P_1)
	{
		string item = smethod_3929(P_0);
		bool flag;
		lock (@object)
		{
			if (!hashSet_1.Contains(item))
			{
				return;
			}
			flag = (P_1 ? hashSet_1_0.Add(item) : hashSet_1_0.Remove(item));
		}
		if (flag)
		{
			action?.Invoke();
		}
	}

	public List<string> method_2077()
	{
		lock (@object)
		{
			return hashSet_1_0.OrderBy((string P_0) => P_0).ToList();
		}
	}

	public List<string> method_2078()
	{
		lock (@object)
		{
			return hashSet_1.OrderBy((string P_0) => P_0).ToList();
		}
	}

	public void method_2079(IEnumerable<string> P_0)
	{
		lock (@object)
		{
			hashSet_1.Clear();
			if (P_0 != null)
			{
				foreach (string item in P_0)
				{
					string text = smethod_3929(item);
					if (!string.IsNullOrWhiteSpace(text))
					{
						hashSet_1.Add(text);
					}
				}
			}
			hashSet_1_0.IntersectWith(hashSet_1);
		}
		action?.Invoke();
	}

	public static string smethod_3929(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return StringDecryptor.Decode_0();
		}
		string text2 = text.Trim();
		int num = text2.IndexOfAny(new char[2] { '\r', '\n' });
		if (num >= 0)
		{
			text2 = text2.Substring(0, num).Trim();
		}
		text2 = Regex.Replace(text2, StringDecryptor.Decode_2812(), StringDecryptor.Decode_0());
		text2 = Regex.Replace(text2, StringDecryptor.Decode_2005(), StringDecryptor.Decode_0()).Trim();
		return text2.Trim();
	}

	public static Enum40 smethod_3930(out string? P_0, float P_1 = 16f)
	{
		P_0 = null;
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return Enum40.enum40_0;
		}
		(float, float, float)? tuple2 = ClientCore.smethod_696();
		if (!tuple2.HasValue)
		{
			return Enum40.enum40_1;
		}
		float item = tuple.Value.Item1;
		float num = tuple.Value.Item2 + 1.62f;
		float item2 = tuple.Value.Item3;
		float num2 = tuple2.Value.Item1;
		float num3 = tuple2.Value.Item2;
		float num4 = tuple2.Value.Item3;
		float num5 = (float)Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4);
		if (num5 > 0.0001f)
		{
			num2 /= num5;
			num3 /= num5;
			num4 /= num5;
		}
		List<(float, float, float, nint, string)> item3 = ClientCore.smethod_836(tuple.Value.Item4).Entities;
		if (item3 == null || item3.Count == 0)
		{
			return Enum40.enum40_2;
		}
		float num6 = float.MaxValue;
		foreach (var item4 in item3)
		{
			string text = smethod_3929(item4.Item5);
			if (string.IsNullOrWhiteSpace(text) || text.Equals(StringDecryptor.Decode_2813(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			float num7 = item4.Item1 - item;
			float num8 = item4.Item2 + 0.9f - num;
			float num9 = item4.Item3 - item2;
			float num10 = num7 * num2 + num8 * num3 + num9 * num4;
			if (num10 <= 0.5f || num10 > P_1)
			{
				continue;
			}
			float num11 = item + num10 * num2;
			float num12 = num + num10 * num3;
			float num13 = item2 + num10 * num4;
			float num14 = (item4.Item1 - num11) * (item4.Item1 - num11) + (item4.Item2 + 0.9f - num12) * (item4.Item2 + 0.9f - num12) + (item4.Item3 - num13) * (item4.Item3 - num13);
			float num15 = 0.95f + num10 * 0.05f;
			if (!(num14 > num15 * num15))
			{
				float num16 = num14 + num10 * 0.1f;
				if (num16 < num6)
				{
					num6 = num16;
					P_0 = default!;
				}
			}
		}
		if (P_0 == null)
		{
			return Enum40.enum40_2;
		}
		return Enum40.enum40;
	}

	internal void method_2080()
	{
		try
		{
			(float, float, float, nint)? tuple = ClientCore.smethod_690();
			if (!tuple.HasValue)
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_2814(), 2.0);
				return;
			}
			(float, float, float)? tuple2 = ClientCore.smethod_696();
			if (!tuple2.HasValue)
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_2815(), 2.0);
				return;
			}
			float item = tuple.Value.Item1;
			float num = tuple.Value.Item2 + 1.62f;
			float item2 = tuple.Value.Item3;
			float num2 = tuple2.Value.Item1;
			float num3 = tuple2.Value.Item2;
			float num4 = tuple2.Value.Item3;
			float num5 = (float)Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4);
			if (num5 > 0.0001f)
			{
				num2 /= num5;
				num3 /= num5;
				num4 /= num5;
			}
			List<(float, float, float, nint, string)> item3 = ClientCore.smethod_836(tuple.Value.Item4).Entities;
			if (item3 == null || item3.Count == 0)
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_2816(), 2.0);
				return;
			}
			string text = null;
			float num6 = float.MaxValue;
			foreach (var item6 in item3)
			{
				string text2 = smethod_3929(item6.Item5);
				if (string.IsNullOrWhiteSpace(text2) || text2.Equals(StringDecryptor.Decode_2813(), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				float item4 = item6.Item1;
				float num7 = item6.Item2 + 0.9f;
				float item5 = item6.Item3;
				float num8 = item4 - item;
				float num9 = num7 - num;
				float num10 = item5 - item2;
				float num11 = num8 * num2 + num9 * num3 + num10 * num4;
				if (num11 <= 0.5f || num11 > 16f)
				{
					continue;
				}
				float num12 = item + num11 * num2;
				float num13 = num + num11 * num3;
				float num14 = item2 + num11 * num4;
				float num15 = (item4 - num12) * (item4 - num12) + (num7 - num13) * (num7 - num13) + (item5 - num14) * (item5 - num14);
				float num16 = 0.95f + num11 * 0.05f;
				if (num15 <= num16 * num16)
				{
					float num17 = num15 + num11 * 0.1f;
					if (num17 < num6)
					{
						num6 = num17;
						text = text2;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (method_2072(text))
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_2817() + text + StringDecryptor.Decode_2818(), 2.5);
				}
				else
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_2819() + text + StringDecryptor.Decode_2820(), 2.5);
				}
			}
			else
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_2816(), 2.0);
			}
		}
		catch (Exception)
		{
		}
	}

	public bool method_2081(float P_0 = 6f)
	{
		if (!method_2059())
		{
			return false;
		}
		lock (@object)
		{
			if (hashSet_1.Count == 0)
			{
				return false;
			}
		}
		try
		{
			(float, float, float, nint)? tuple = ClientCore.smethod_690();
			if (!tuple.HasValue)
			{
				return false;
			}
			(float, float, float)? tuple2 = ClientCore.smethod_696();
			if (!tuple2.HasValue)
			{
				return false;
			}
			float item = tuple.Value.Item1;
			float num = tuple.Value.Item2 + 1.62f;
			float item2 = tuple.Value.Item3;
			float num2 = tuple2.Value.Item1;
			float num3 = tuple2.Value.Item2;
			float num4 = tuple2.Value.Item3;
			float num5 = (float)Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4);
			if (num5 > 0.0001f)
			{
				num2 /= num5;
				num3 /= num5;
				num4 /= num5;
			}
			List<(float, float, float, nint, string)> item3 = ClientCore.smethod_836(tuple.Value.Item4).Entities;
			if (item3 == null || item3.Count == 0)
			{
				return false;
			}
			foreach (var item6 in item3)
			{
				string text = smethod_3929(item6.Item5);
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				bool flag;
				lock (@object)
				{
					flag = hashSet_1.Contains(text);
				}
				if (!flag)
				{
					continue;
				}
				float item4 = item6.Item1;
				float num6 = item6.Item2 + 0.9f;
				float item5 = item6.Item3;
				float num7 = item4 - item;
				float num8 = num6 - num;
				float num9 = item5 - item2;
				float num10 = num7 * num2 + num8 * num3 + num9 * num4;
				if (!(num10 <= 0.3f) && !(num10 > P_0))
				{
					float num11 = item + num10 * num2;
					float num12 = num + num10 * num3;
					float num13 = item2 + num10 * num4;
					float num14 = (item4 - num11) * (item4 - num11) + (num6 - num12) * (num6 - num12) + (item5 - num13) * (item5 - num13);
					float num15 = 0.95f + num10 * 0.05f;
					if (num14 <= num15 * num15)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	[CompilerGenerated]
	internal void method_2082()
	{
		if (method_2059() && WindowManager.sproperty_12 != null && WindowManager.sproperty_12.method_2244() && (ThreadWorker.sproperty_11 == null || !ThreadWorker.sproperty_11.method_2210()) && !GuiOverlayManager.Instance.OverlayShown)
		{
			method_2080();
		}
	}
}
