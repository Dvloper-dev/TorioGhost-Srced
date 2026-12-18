using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns3;
using ns4;

namespace ns0;

internal static class Class238
{
	internal class Class239
	{
		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal int int_0;

		[CompilerGenerated]
		internal byte[] array = Array.Empty<byte>();

		[SpecialName]
		[CompilerGenerated]
		public int method_962()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_963(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_964()
		{
			return int_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_965(int P_0)
		{
			int_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[] method_966()
		{
			return array;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_967(byte[] P_0)
		{
			array = P_0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class240
	{
		public static readonly Class240 class240 = new Class240();

		public static Func<string, bool> func_2;

		public static Action action;

		public static Func<int, List<Class239>> func_2_0;

		public static Func<Class239, int> func_2_1;

		public static Func<Class239, IEnumerable<byte>> func_2_2;

		public static Action action_0;

		internal void method_968()
		{
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
				for (int i = 0; i < 3; i++)
				{
					Thread.Sleep(1500);
					if (DisposableResource.sproperty_14.method_2281() != 1 || !string.IsNullOrEmpty(Class1007.smethod_4672()))
					{
						break;
					}
					List<string> list = smethod_1361();
					if (list.Count != 0)
					{
						string text = (string_2 = list.FirstOrDefault((string P_0) => P_0 != string_2) ?? list[0]);
						Class1007.smethod_4674(text);
						NotificationManager.ShowNotification(StringDecryptor.Decode_790() + text, 3.0, bypassChecks: true);
						break;
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				array = null;
				Thread.CurrentThread.Priority = ThreadPriority.Normal;
				Interlocked.Exchange(ref int_1, 0);
			}
		}

		internal bool method_969(string P_0)
		{
			return P_0 != string_2;
		}

		internal List<Class239> method_970(int P_0)
		{
			return new List<Class239>();
		}

		internal int method_971(Class239 P_0)
		{
			return P_0.method_962();
		}

		internal IEnumerable<byte> method_972(Class239 P_0)
		{
			return P_0.method_966();
		}

		internal void method_973()
		{
			try
			{
				List<string> list = new List<string> { @string };
				if (!string.IsNullOrEmpty(CardId))
				{
					list.Add(CardId);
				}
				smethod_1359(list, CardId);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_791(), 881, StringDecryptor.Decode_792());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class241
	{
		public string @string;

		public string CardId;

		internal void method_974()
		{
			try
			{
				smethod_1359(new List<string> { @string }, CardId);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_791(), 137, StringDecryptor.Decode_3441());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class242
	{
		public string @string;

		public string CardId;

		public string string_1;

		public string string_2;

		internal void method_975()
		{
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
				if (string.IsNullOrEmpty(@string))
				{
					@string = smethod_1354();
				}
				List<string> list = new List<string>();
				if (!string.IsNullOrEmpty(@string))
				{
					list.Add(@string);
				}
				if (!string.IsNullOrEmpty(CardId) && !list.Contains(CardId))
				{
					list.Add(CardId);
				}
				if (!string.IsNullOrEmpty(string_1) && !list.Contains(string_1))
				{
					list.Add(string_1);
				}
				if (list.Count == 0)
				{
					string text = smethod_1354();
					if (!string.IsNullOrEmpty(text) && !list.Contains(text))
					{
						list.Add(text);
					}
				}
				if (list.Count == 0)
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_3442(), 3.0, bypassChecks: true);
					return;
				}
				int num = smethod_1359(list, string_2);
				array = null;
				Thread.CurrentThread.Priority = ThreadPriority.Normal;
				if (num > 0)
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_3443(), 3.0, bypassChecks: true);
				}
				else
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_3444(), 3.0, bypassChecks: true);
				}
			}
			catch (Exception)
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_3444(), 3.0, bypassChecks: true);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class243
	{
		public byte[] array;

		internal bool method_976(byte[] P_0)
		{
			if (P_0.Length == array.Length)
			{
				return P_0.AsSpan().SequenceEqual(array);
			}
			return true;
		}
	}

	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static string @string = string.Empty;

	internal static bool bool_0 = true;

	internal static bool bool_1;

	internal static string? CardId;

	internal static string? string_1;

	internal static DateTime dateTime = DateTime.MinValue;

	internal static bool bool_2;

	internal const uint @uint = 4096u;

	internal const uint uint_0 = 4u;

	internal const uint uint_1 = 64u;

	internal static readonly ConcurrentDictionary<int, List<Class239>> concurrentDictionary_2 = new ConcurrentDictionary<int, List<Class239>>();

	[CompilerGenerated]
	internal static Action<string>? action_1;

	[ThreadStatic]
	internal static byte[]? array;

	[ThreadStatic]
	internal static long @long;

	internal const long long_0 = 8388608L;

	internal const int @int = 4194304;

	internal const int int_0 = 524288;

	internal static readonly byte[][] array_0 = new byte[3][]
	{
		Encoding.ASCII.GetBytes(StringDecryptor.Decode_793()),
		Encoding.ASCII.GetBytes(StringDecryptor.Decode_794()),
		Encoding.ASCII.GetBytes(StringDecryptor.Decode_795())
	};

	internal static string string_2 = string.Empty;

	internal static int int_1;

	internal const byte @byte = 21;

	internal const byte byte_0 = 0;

	internal const byte byte_1 = byte.MaxValue;

	[SpecialName]
	public static bool smethod_1342()
	{
		return @bool;
	}

	[SpecialName]
	public static string smethod_1343()
	{
		return @string;
	}

	[SpecialName]
	public static bool smethod_1344()
	{
		return bool_0;
	}

	[SpecialName]
	public static bool smethod_1345()
	{
		return bool_1;
	}

	public static void smethod_1346(bool P_0, string P_1, bool P_2, bool P_3)
	{
		bool flag;
		string text;
		lock (@object)
		{
			flag = @bool;
			text = @string;
			@bool = P_0;
			string text2 = (P_1 ?? StringDecryptor.Decode_0()).Trim().ToLower();
			@string = (smethod_1351(text2) ? text2 : string.Empty);
			bool_0 = P_2;
			bool_1 = P_3;
		}
		if (P_0)
		{
			smethod_1347();
			if (!flag || text != @string)
			{
				lock (@object)
				{
					dateTime = DateTime.MinValue;
				}
				smethod_1355(StringDecryptor.Decode_768());
			}
			else if (bool_1 && !bool_2)
			{
				bool_2 = true;
				smethod_1355(StringDecryptor.Decode_769());
			}
		}
		else
		{
			smethod_1348();
		}
	}

	public static void smethod_1347()
	{
		lock (@object)
		{
			bool_2 = false;
		}
	}

	public static void smethod_1348()
	{
		string @string;
		string CardId;
		lock (@object)
		{
			@string = Class238.CardId;
			CardId = Class238.@string;
			Class238.CardId = null;
			string_1 = null;
			bool_2 = false;
			concurrentDictionary_2.Clear();
		}
		if (string.IsNullOrEmpty(@string) || string.IsNullOrEmpty(CardId))
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				smethod_1359(new List<string> { @string }, CardId);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_791(), 137, StringDecryptor.Decode_3441());
			}
		});
	}

	public static void smethod_1349()
	{
		lock (@object)
		{
			bool_2 = false;
		}
	}

	public static string smethod_1350(string? input)
	{
		if (string.IsNullOrWhiteSpace(input))
		{
			return string.Empty;
		}
		string input2 = input.Trim();
		Match match = Regex.Match(input2, StringDecryptor.Decode_770(), RegexOptions.IgnoreCase);
		if (match.Success)
		{
			return match.Groups[1].Value.Replace(StringDecryptor.Decode_449(), StringDecryptor.Decode_0()).ToLowerInvariant();
		}
		Match match2 = Regex.Match(input2, StringDecryptor.Decode_771(), RegexOptions.IgnoreCase);
		if (match2.Success)
		{
			return match2.Groups[1].Value.ToLowerInvariant();
		}
		Match match3 = Regex.Match(input2, StringDecryptor.Decode_772(), RegexOptions.IgnoreCase);
		if (match3.Success)
		{
			return match3.Groups[1].Value.Replace(StringDecryptor.Decode_449(), StringDecryptor.Decode_0()).ToLowerInvariant();
		}
		Match match4 = Regex.Match(input2, StringDecryptor.Decode_773(), RegexOptions.IgnoreCase);
		if (match4.Success)
		{
			return match4.Value.ToLowerInvariant();
		}
		return string.Empty;
	}

	public static bool smethod_1351(string? P_0)
	{
		if (P_0 != null && P_0.Length == 32)
		{
			return Regex.IsMatch(P_0, StringDecryptor.Decode_774());
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1352(Action<string>? value)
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
	public static void smethod_1353(Action<string>? value)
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

	public static string smethod_1354()
	{
		nint num = ClientCore.smethod_180();
		if (num == IntPtr.Zero)
		{
			return string.Empty;
		}
		nuint num2 = (nuint)Marshal.SizeOf<ProcessManager.Struct406>();
		nint num3 = IntPtr.Zero;
		byte[] bytes = Encoding.UTF8.GetBytes(StringDecryptor.Decode_775());
		byte[] bytes2 = Encoding.UTF8.GetBytes(StringDecryptor.Decode_776());
		byte[] bytes3 = Encoding.UTF8.GetBytes(StringDecryptor.Decode_777());
		byte[] bytes4 = Encoding.Unicode.GetBytes(StringDecryptor.Decode_775());
		Encoding.Unicode.GetBytes(StringDecryptor.Decode_777());
		ProcessManager.Struct406 @struct;
		while (ProcessManager.smethod_4374(num, num3, out @struct, num2) != 0)
		{
			long num4 = ((IntPtr)@struct.nint).ToInt64();
			long num5 = (long)@struct.nuint;
			if (@struct.uint_0 == 4096 && (@struct.uint_1 == 4 || @struct.uint_1 == 64 || @struct.uint_1 == 2) && num5 <= 134217728)
			{
				foreach (var item3 in smethod_1358(num, @struct.nint, num5))
				{
					byte[] item = item3.Buffer;
					int item2 = item3.Length;
					Span<byte> span = item.AsSpan(0, item2);
					int num6 = span.IndexOf(bytes);
					int num7 = span.IndexOf(bytes2);
					if (num6 != -1 || num7 != -1)
					{
						int num8 = ((num6 != -1) ? num6 : num7);
						int num9 = num6;
						while (num9 != -1)
						{
							int num10 = num9 + bytes.Length;
							int num11 = span.Slice(num10).IndexOf<byte>(34);
							if (num11 != -1 && num11 <= 64)
							{
								string text = smethod_1350(Encoding.UTF8.GetString(span.Slice(num10, num11)));
								if (smethod_1351(text))
								{
									lock (@object)
									{
										@string = default!;
									}
									action_1?.Invoke(text);
									return text;
								}
							}
							int num12 = span.Slice(num10).IndexOf(bytes);
							num9 = ((num12 == -1) ? (-1) : (num10 + num12));
						}
						int num13 = Math.Max(0, num8 - 512);
						int length = Math.Min(item2 - num13, 4096);
						string input = Encoding.UTF8.GetString(span.Slice(num13, length));
						Match match = Regex.Match(input, StringDecryptor.Decode_778(), RegexOptions.IgnoreCase);
						if (match.Success)
						{
							string text2 = smethod_1350(match.Groups[1].Value);
							if (smethod_1351(text2))
							{
								lock (@object)
								{
									@string = text2;
								}
								action_1?.Invoke(text2);
								return text2;
							}
						}
						Match match2 = Regex.Match(input, StringDecryptor.Decode_779(), RegexOptions.IgnoreCase);
						if (match2.Success)
						{
							string text3 = smethod_1350(match2.Groups[1].Value);
							if (smethod_1351(text3))
							{
								lock (@object)
								{
									@string = text3;
								}
								action_1?.Invoke(text3);
								return text3;
							}
						}
						Span<byte> span2 = span.Slice(num13, length);
						int num14 = span2.IndexOf(bytes3);
						if (num14 != -1)
						{
							int start = num14 + bytes3.Length;
							int num15 = span2.Slice(start).IndexOf<byte>(34);
							if (num15 != -1)
							{
								string text4 = smethod_1350(Encoding.UTF8.GetString(span2.Slice(start, num15)));
								if (smethod_1351(text4))
								{
									lock (@object)
									{
										@string = text4;
									}
									action_1?.Invoke(text4);
									return text4;
								}
							}
						}
					}
					int num16 = span.IndexOf(bytes4);
					if (num16 == -1)
					{
						continue;
					}
					int num17 = num16 + bytes4.Length;
					int length2 = Math.Min(item2 - num17, 2048);
					string text5 = Encoding.Unicode.GetString(span.Slice(num17, length2));
					int num18 = text5.IndexOf('"');
					if (num18 == -1)
					{
						continue;
					}
					string text6 = smethod_1350(text5.Substring(0, num18));
					if (smethod_1351(text6))
					{
						lock (@object)
						{
							@string = text6;
						}
						action_1?.Invoke(text6);
						return text6;
					}
				}
			}
			long num19 = num4 + num5;
			if (num19 <= 0 || num19 >= long.MaxValue)
			{
				break;
			}
			num3 = (nint)num19;
			if ((ulong)(nuint)num3 >= 140737488289792uL)
			{
				break;
			}
		}
		return string.Empty;
	}

	public static void smethod_1355(string P_0)
	{
		string @string;
		string CardId;
		string string_1;
		lock (@object)
		{
			@string = Class238.@string;
			CardId = Class238.CardId;
			string_1 = Class238.string_1;
			if (DateTime.UtcNow - dateTime < TimeSpan.FromSeconds(3L))
			{
				return;
			}
			dateTime = DateTime.UtcNow;
			Class238.CardId = smethod_1356();
		}
		string string_2 = Class238.CardId;
		Task.Run(delegate
		{
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
				if (string.IsNullOrEmpty(@string))
				{
					@string = smethod_1354();
				}
				List<string> list = new List<string>();
				if (!string.IsNullOrEmpty(@string))
				{
					list.Add(@string);
				}
				if (!string.IsNullOrEmpty(CardId) && !list.Contains(CardId))
				{
					list.Add(CardId);
				}
				if (!string.IsNullOrEmpty(string_1) && !list.Contains(string_1))
				{
					list.Add(string_1);
				}
				if (list.Count == 0)
				{
					string text = smethod_1354();
					if (!string.IsNullOrEmpty(text) && !list.Contains(text))
					{
						list.Add(text);
					}
				}
				if (list.Count == 0)
				{
					NotificationManager.ShowNotification(StringDecryptor.Decode_3442(), 3.0, bypassChecks: true);
				}
				else
				{
					int num = smethod_1359(list, string_2);
					array = null;
					Thread.CurrentThread.Priority = ThreadPriority.Normal;
					if (num > 0)
					{
						NotificationManager.ShowNotification(StringDecryptor.Decode_3443(), 3.0, bypassChecks: true);
					}
					else
					{
						NotificationManager.ShowNotification(StringDecryptor.Decode_3444(), 3.0, bypassChecks: true);
					}
				}
			}
			catch (Exception)
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_3444(), 3.0, bypassChecks: true);
			}
		});
	}

	internal static string smethod_1356()
	{
		byte[] array = new byte[16];
		Random.Shared.NextBytes(array);
		return Convert.ToHexString(array).ToLower();
	}

	internal static byte[] smethod_1357(long P_0)
	{
		@long += P_0;
		if (@long >= 8388608)
		{
			@long = 0L;
			Thread.Sleep(1);
		}
		return array ?? (array = new byte[4718592]);
	}

	internal static IEnumerable<(nint Base, byte[] Buffer, int Length)> smethod_1358(nint P_0, nint P_1, long P_2)
	{
		for (long num = 0L; num < P_2; num += 4194304)
		{
			long num2 = Math.Min(4718592L, P_2 - num);
			byte[] array = smethod_1357(num2);
			nint num3 = P_1 + (nint)num;
			if (ProcessManager.smethod_4366(P_0, num3, array, (nuint)num2, out var num4) && num4 != 0)
			{
				yield return (Base: num3, Buffer: array, Length: (int)num4);
			}
		}
	}

	public static int smethod_1359(List<string> P_0, string P_1)
	{
		nint num = ClientCore.smethod_180();
		if (num == IntPtr.Zero)
		{
			return 0;
		}
		List<byte[]> list = new List<byte[]>();
		foreach (string item4 in P_0)
		{
			if (!string.IsNullOrEmpty(item4))
			{
				list.Add(Encoding.ASCII.GetBytes(item4));
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		byte[] array = Encoding.ASCII.GetBytes(P_1);
		list.RemoveAll((byte[] array4) => array4.Length != array.Length || array4.AsSpan().SequenceEqual(array));
		if (list.Count == 0)
		{
			return 0;
		}
		byte[] array2 = new byte[array.Length];
		int num2 = 0;
		nint num3 = IntPtr.Zero;
		nuint num4 = (nuint)Marshal.SizeOf<ProcessManager.Struct406>();
		ProcessManager.Struct406 @struct;
		while (ProcessManager.smethod_4374(num, num3, out @struct, num4) != 0)
		{
			long num5 = ((IntPtr)@struct.nint).ToInt64();
			long num6 = (long)@struct.nuint;
			if (@struct.uint_0 == 4096 && (@struct.uint_1 == 4 || @struct.uint_1 == 64) && num6 <= 268435456)
			{
				foreach (var item5 in smethod_1358(num, @struct.nint, num6))
				{
					nint item = item5.Base;
					byte[] item2 = item5.Buffer;
					int item3 = item5.Length;
					Span<byte> span = item2.AsSpan(0, item3);
					for (int num7 = 0; num7 < list.Count; num7++)
					{
						byte[] array3 = list[num7];
						int num8 = array3.Length;
						int num9 = 0;
						while (num9 <= item3 - num8)
						{
							int num10 = span.Slice(num9).IndexOf(array3);
							if (num10 == -1)
							{
								break;
							}
							int num11 = num9 + num10;
							nint num12 = item + num11;
							if (ProcessManager.smethod_4366(num, num12, array2, (nuint)num8, out var num13) && num13 == (nuint)num8 && array2.AsSpan(0, num8).SequenceEqual(array3) && ProcessManager.smethod_4367(num, num12, array, (nuint)array.Length, out var _))
							{
								num2++;
							}
							num9 = num11 + num8;
						}
					}
				}
			}
			long num15 = num5 + num6;
			if (num15 <= 0 || num15 >= long.MaxValue)
			{
				break;
			}
			num3 = (nint)num15;
			if ((ulong)(nuint)num3 >= 140737488289792uL)
			{
				break;
			}
		}
		return num2;
	}

	public static void smethod_1360()
	{
		if (Interlocked.Exchange(ref int_1, 1) == 1)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
				for (int i = 0; i < 3; i++)
				{
					Thread.Sleep(1500);
					if (DisposableResource.sproperty_14.method_2281() != 1 || !string.IsNullOrEmpty(Class1007.smethod_4672()))
					{
						break;
					}
					List<string> list = smethod_1361();
					if (list.Count != 0)
					{
						string text = (string_2 = list.FirstOrDefault((string P_0) => P_0 != string_2) ?? list[0]);
						Class1007.smethod_4674(text);
						NotificationManager.ShowNotification(StringDecryptor.Decode_790() + text, 3.0, bypassChecks: true);
						break;
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				array = null;
				Thread.CurrentThread.Priority = ThreadPriority.Normal;
				Interlocked.Exchange(ref int_1, 0);
			}
		});
	}

	internal static List<string> smethod_1361()
	{
		List<string> list = new List<string>();
		nint num = ClientCore.smethod_180();
		if (num == IntPtr.Zero)
		{
			return list;
		}
		nint num2 = IntPtr.Zero;
		nuint num3 = (nuint)Marshal.SizeOf<ProcessManager.Struct406>();
		ProcessManager.Struct406 @struct;
		while (ProcessManager.smethod_4374(num, num2, out @struct, num3) != 0)
		{
			long num4 = ((IntPtr)@struct.nint).ToInt64();
			long num5 = (long)@struct.nuint;
			if (@struct.uint_0 == 4096 && (@struct.uint_1 == 4 || @struct.uint_1 == 64) && num5 <= 268435456)
			{
				foreach (var item3 in smethod_1358(num, @struct.nint, num5))
				{
					byte[] item = item3.Buffer;
					int item2 = item3.Length;
					byte[][] array = array_0;
					foreach (byte[] array2 in array)
					{
						int num6 = 0;
						while (num6 <= item2 - array2.Length)
						{
							int num7 = item.AsSpan(num6, item2 - num6).IndexOf(array2);
							if (num7 == -1)
							{
								break;
							}
							int num8 = num6 + num7;
							string text = smethod_1363(item, item2, num8);
							if (text != null && !list.Contains(text))
							{
								list.Add(text);
							}
							num6 = num8 + array2.Length;
						}
					}
				}
			}
			long num9 = num4 + num5;
			if (num9 <= 0 || (ulong)num9 >= 140737488289792uL)
			{
				break;
			}
			num2 = (nint)num9;
		}
		return list;
	}

	internal static bool smethod_1362(byte P_0)
	{
		if ((P_0 < 65 || P_0 > 90) && (P_0 < 97 || P_0 > 122) && (P_0 < 48 || P_0 > 57) && P_0 != 45)
		{
			return P_0 == 95;
		}
		return true;
	}

	internal static string? smethod_1363(byte[] P_0, int P_1, int P_2)
	{
		int num = P_2;
		int i = P_2;
		while (num > 0 && smethod_1362(P_0[num - 1]))
		{
			num--;
		}
		for (; i < P_1 && smethod_1362(P_0[i]); i++)
		{
		}
		try
		{
			string text = Encoding.ASCII.GetString(P_0, num, i - num).Replace('-', '+').Replace('_', '/');
			text = text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
			using JsonDocument jsonDocument = JsonDocument.Parse(Convert.FromBase64String(text));
			if (!jsonDocument.RootElement.TryGetProperty(StringDecryptor.Decode_780(), out var value))
			{
				return null;
			}
			string text2 = smethod_1364(value.GetString());
			return (text2.Length > 0) ? text2 : null;
		}
		catch (FormatException)
		{
			return null;
		}
		catch (JsonException)
		{
			return null;
		}
		catch (InvalidOperationException)
		{
			return null;
		}
	}

	internal static string smethod_1364(string? address)
	{
		string text = (address ?? StringDecryptor.Decode_0()).Trim().Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_781(), StringDecryptor.Decode_0());
		int num = text.IndexOf(StringDecryptor.Decode_782(), StringComparison.Ordinal);
		if (num >= 0)
		{
			text = text.Substring(num + 3);
		}
		int num2 = text.IndexOf(':');
		if (num2 < 0)
		{
			return text;
		}
		return text.Substring(0, num2).Trim();
	}

	public static void smethod_1365(string P_0, byte[] P_1)
	{
		if (P_1.Length == 0)
		{
			return;
		}
		if (@bool && bool_1 && !bool_2)
		{
			lock (@object)
			{
				bool_2 = true;
			}
			smethod_1355(StringDecryptor.Decode_769());
		}
		byte b = P_1[0];
		if (b == 22 && P_0 == StringDecryptor.Decode_783() && @bool && bool_0 && DisposableResource.sproperty_14.method_2281() != 1)
		{
			smethod_1355(StringDecryptor.Decode_784());
		}
		switch (b)
		{
		case 5:
			concurrentDictionary_2.Clear();
			Class1007.smethod_4674(string.Empty);
			if (@bool && bool_0)
			{
				smethod_1355(StringDecryptor.Decode_785());
			}
			return;
		case 21:
			if (P_0 == StringDecryptor.Decode_783())
			{
				concurrentDictionary_2.Clear();
				Class1007.smethod_4674(string.Empty);
				DisposableResource.sproperty_14.method_2287(0);
				return;
			}
			break;
		}
		if (b >= 128 && b <= 143)
		{
			smethod_1366(P_0, P_1);
		}
	}

	internal static void smethod_1366(string P_0, byte[] P_1)
	{
		if (P_1.Length < 5)
		{
			return;
		}
		int num = 4;
		while (num < P_1.Length && num + 3 <= P_1.Length)
		{
			byte num2 = P_1[num];
			int num3 = num2 >> 5;
			bool num4 = (num2 & 0x10) != 0;
			int num5 = (((P_1[num + 1] << 8) | P_1[num + 2]) + 7) / 8;
			num += 3;
			if (num3 == 2 || num3 == 3 || num3 == 4 || num3 == 6 || num3 == 7)
			{
				num += 3;
			}
			if (num3 == 1 || num3 == 4)
			{
				num += 3;
			}
			if (num3 == 3 || num3 == 4 || num3 == 7)
			{
				num += 4;
			}
			if (num4)
			{
				if (num + 12 > P_1.Length)
				{
					break;
				}
				int num6 = (P_1[num] << 24) | (P_1[num + 1] << 16) | (P_1[num + 2] << 8) | P_1[num + 3];
				int key = (P_1[num + 4] << 8) | P_1[num + 5];
				int num7 = (P_1[num + 6] << 24) | (P_1[num + 7] << 16) | (P_1[num + 8] << 8) | P_1[num + 9];
				num += 10;
				if (num + num5 > P_1.Length)
				{
					break;
				}
				byte[] array = new byte[num5];
				Array.Copy(P_1, num, array, 0, num5);
				num += num5;
				List<Class239> orAdd = concurrentDictionary_2.GetOrAdd(key, (int num8) => new List<Class239>());
				lock (orAdd)
				{
					Class239 @class = new Class239();
					@class.method_963(num7);
					@class.method_965(num6);
					@class.method_967(array);
					orAdd.Add(@class);
					if (orAdd.Count == num6)
					{
						concurrentDictionary_2.TryRemove(key, out List<Class239> _);
						byte[] array2 = orAdd.OrderBy((Class239 class2) => class2.method_962()).SelectMany((Class239 class2) => class2.method_966()).ToArray();
						smethod_1367(P_0, array2);
					}
				}
				if (concurrentDictionary_2.Count > 128)
				{
					concurrentDictionary_2.Clear();
				}
			}
			else
			{
				if (num + num5 > P_1.Length)
				{
					break;
				}
				byte[] array3 = new byte[num5];
				Array.Copy(P_1, num, array3, 0, num5);
				num += num5;
				if (num5 == 1 && array3[0] == 21)
				{
					concurrentDictionary_2.Clear();
					Class1007.smethod_4674(string.Empty);
				}
				else
				{
					smethod_1367(P_0, array3);
				}
			}
		}
	}

	internal static void smethod_1367(string P_0, byte[] P_1)
	{
		if (P_1.Length < 3)
		{
			return;
		}
		if (P_1[0] == 254)
		{
			byte[] array = smethod_1368(P_1);
			if (P_0 == StringDecryptor.Decode_783())
			{
				_ = P_1.Length;
				_ = 1500;
			}
			if (array != null && array.Length != 0)
			{
				smethod_1371(P_0, array);
			}
		}
		smethod_1371(P_0, P_1);
	}

	internal static byte[]? smethod_1368(byte[] P_0)
	{
		if (P_0.Length <= 2)
		{
			return null;
		}
		switch (P_0[1])
		{
		case byte.MaxValue:
			return P_0[2..];
		case 0:
			try
			{
				using MemoryStream stream = new MemoryStream(P_0, 2, P_0.Length - 2);
				using DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress);
				using MemoryStream memoryStream = new MemoryStream();
				deflateStream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
			catch (InvalidDataException)
			{
				return null;
			}
		default:
			return null;
		}
	}

	internal static IEnumerable<string> smethod_1369(byte[] P_0)
	{
		int num = 0;
		while (num < P_0.Length)
		{
			int num2 = P_0.AsSpan(num).IndexOf("eyJ"u8);
			if (num2 < 0)
			{
				break;
			}
			int num3 = num + num2;
			int i = num3 + 3;
			int num4 = 0;
			for (; i < P_0.Length && smethod_1370(P_0[i]); i++)
			{
				if (P_0[i] == 46)
				{
					num4++;
				}
			}
			if (num4 > 0 && i - num3 > 5)
			{
				yield return Encoding.ASCII.GetString(P_0, num3, i - num3);
			}
			num = i;
		}
	}

	internal static bool smethod_1370(byte P_0)
	{
		switch (P_0)
		{
		case 45:
		case 46:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
		case 61:
		case 65:
		case 66:
		case 67:
		case 68:
		case 69:
		case 70:
		case 71:
		case 72:
		case 73:
		case 74:
		case 75:
		case 76:
		case 77:
		case 78:
		case 79:
		case 80:
		case 81:
		case 82:
		case 83:
		case 84:
		case 85:
		case 86:
		case 87:
		case 88:
		case 89:
		case 90:
		case 95:
		case 97:
		case 98:
		case 99:
		case 100:
		case 101:
		case 102:
		case 103:
		case 104:
		case 105:
		case 106:
		case 107:
		case 108:
		case 109:
		case 110:
		case 111:
		case 112:
		case 113:
		case 114:
		case 115:
		case 116:
		case 117:
		case 118:
		case 119:
		case 120:
		case 121:
		case 122:
			return true;
		default:
			return false;
		}
	}

	internal static void smethod_1371(string P_0, byte[] P_1)
	{
		try
		{
			foreach (string item in smethod_1369(P_1))
			{
				string[] array = item.Split('.');
				if (array.Length < 2)
				{
					continue;
				}
				byte[] bytes;
				try
				{
					string text = array[1];
					text = text.Replace('-', '+').Replace('_', '/');
					switch (text.Length % 4)
					{
					case 2:
						text += StringDecryptor.Decode_786();
						break;
					case 3:
						text += StringDecryptor.Decode_505();
						break;
					}
					bytes = Convert.FromBase64String(text);
				}
				catch
				{
					continue;
				}
				string json = Encoding.UTF8.GetString(bytes);
				JsonDocument jsonDocument;
				try
				{
					jsonDocument = JsonDocument.Parse(json);
				}
				catch (JsonException)
				{
					continue;
				}
				using (jsonDocument)
				{
					JsonElement rootElement = jsonDocument.RootElement;
					string text2 = null;
					string text3 = null;
					if (rootElement.TryGetProperty(StringDecryptor.Decode_787(), out var value))
					{
						text2 = value.GetString();
						if (!string.IsNullOrEmpty(text2))
						{
							JsonElement value3;
							if (rootElement.TryGetProperty(StringDecryptor.Decode_788(), out var value2))
							{
								if (value2.GetString() != null)
								{
								}
							}
							else if (rootElement.TryGetProperty(StringDecryptor.Decode_789(), out value3))
							{
								value3.GetString();
							}
							lock (@object)
							{
								string_1 = text2;
								if (@bool && !string.IsNullOrEmpty(CardId) && text2 != CardId)
								{
									Task.Run(delegate
									{
										try
										{
											List<string> list = new List<string> { @string };
											if (!string.IsNullOrEmpty(CardId))
											{
												list.Add(CardId);
											}
											smethod_1359(list, CardId);
										}
										catch (Exception ex4)
										{
											MemoryManager.smethod_4230(ex4, StringDecryptor.Decode_791(), 881, StringDecryptor.Decode_792());
										}
									});
								}
							}
						}
					}
					if (rootElement.TryGetProperty(StringDecryptor.Decode_780(), out var value4))
					{
						text3 = value4.GetString();
					}
					if (!string.IsNullOrEmpty(text3))
					{
						string text4 = smethod_1364(text3);
						try
						{
							Class1007.smethod_4674(text4);
						}
						catch (Exception)
						{
						}
						NotificationManager.ShowNotification(StringDecryptor.Decode_790() + text4, 3.0, bypassChecks: true);
					}
				}
			}
		}
		catch (Exception ex3)
		{
			MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_791(), 912, StringDecryptor.Decode_792());
		}
	}
}
