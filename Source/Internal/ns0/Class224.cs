using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;
using ns6;

namespace ns0;

internal static class Class224
{
	internal enum Enum10
	{
		enum10,
		enum10_0,
		enum10_1,
		enum10_2,
		enum10_3,
		enum10_4,
		enum10_5
	}

	[CompilerGenerated]
	internal sealed class Class225
	{
		public CancellationToken cancellationToken;

		internal Task? method_959()
		{
			return smethod_1303(cancellationToken);
		}
	}

	internal static volatile bool @bool;

	internal static bool bool_0 = true;

	internal static volatile bool bool_1;

	internal const long @long = 250L;

	internal const int @int = 15;

	internal static CancellationTokenSource? cancellationTokenSource;

	[SpecialName]
	public static bool smethod_1300()
	{
		return @bool;
	}

	public static bool smethod_1301(bool P_0, bool P_1, bool P_2)
	{
		bool_0 = P_1;
		bool_1 = P_2;
		return smethod_1302(P_0);
	}

	public static bool smethod_1302(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			ClientCore.smethod_453();
			CancellationToken cancellationToken = Class913.smethod_4219(ref cancellationTokenSource);
			Task.Run(() => smethod_1303(cancellationToken));
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			cancellationTokenSource?.Cancel();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_572(), P_0);
		return true;
	}

	internal static async Task smethod_1303(CancellationToken P_0)
	{
		int num = -1;
		int num2 = -1;
		long num3 = 0L;
		string text = StringDecryptor.Decode_0();
		try
		{
			while (!P_0.IsCancellationRequested)
			{
				await Task.Delay(20, P_0).ConfigureAwait(continueOnCapturedContext: false);
				long tickCount = Environment.TickCount64;
				string text2 = ((Class879.smethod_4116(1) && WindowManager.sproperty_12.method_2244() && !ClientCore.smethod_698()) ? smethod_1304() : null);
				if (text2 != null)
				{
					num3 = tickCount;
					if (text2 == text && num2 >= 0)
					{
						continue;
					}
					text = text2;
					int num4 = smethod_1305();
					if (bool_1 && smethod_1306(num4))
					{
						num2 = num4;
						continue;
					}
					int num5 = smethod_1308(text2, num4);
					if (num5 >= 0 && num5 != num4)
					{
						if (num < 0)
						{
							num = num4;
						}
						await smethod_1307(num5, P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
					num2 = ((num5 >= 0) ? num5 : num4);
				}
				else if (num2 >= 0 && tickCount - num3 >= 250)
				{
					if (bool_0 && num >= 0 && num <= 8 && num != smethod_1305())
					{
						await smethod_1307(num, P_0).ConfigureAwait(continueOnCapturedContext: false);
					}
					int num6;
					num2 = (num6 = -1);
					num = num6;
					text = StringDecryptor.Decode_0();
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			try
			{
				ClientCore.smethod_630(-1);
			}
			catch
			{
			}
		}
	}

	internal static string? smethod_1304()
	{
		Struct75? @struct = ClientCore.smethod_589();
		if (@struct.HasValue)
		{
			Struct75 valueOrDefault = @struct.GetValueOrDefault();
			if (valueOrDefault.method_792())
			{
				(int, int, int) tuple = (valueOrDefault.int_0, valueOrDefault.int_1, valueOrDefault.int_2);
				if (!ClientCore.smethod_434(new(int, int, int)[1] { tuple }).TryGetValue(tuple, out (string, ulong) value) || value.Item1 == null || ClientCore.smethod_446(value.Item1))
				{
					return null;
				}
				return value.Item1;
			}
		}
		return null;
	}

	internal static int smethod_1305()
	{
		int num = ClientCore.smethod_969();
		if (num < 0 || num > 8)
		{
			return ClientCore.smethod_631();
		}
		return num;
	}

	internal static bool smethod_1306(int P_0)
	{
		if ((P_0 >= 0 && P_0 <= 8) || 1 == 0)
		{
			Struct77[] array = ClientCore.smethod_602();
			if (array != null && P_0 < array.Length && !array[P_0].method_817())
			{
				return smethod_1310(array[P_0], Enum10.enum10_5) > 0.0;
			}
		}
		return false;
	}

	internal static async Task smethod_1307(int P_0, CancellationToken P_1)
	{
		ClientCore.smethod_630(P_0);
		await MemoryPool.smethod_4018((P_0 + 1).ToString(), 15, P_1).ConfigureAwait(continueOnCapturedContext: false);
		await Task.Delay(25, P_1).ConfigureAwait(continueOnCapturedContext: false);
		ClientCore.smethod_630(-1);
	}

	internal static int smethod_1308(string P_0, int P_1)
	{
		Enum10 @enum = smethod_1311(P_0);
		if (@enum == Enum10.enum10)
		{
			return -1;
		}
		Struct77[] array = ClientCore.smethod_602();
		if (array == null)
		{
			return -1;
		}
		int result = -1;
		double num = 0.0;
		for (int i = 0; i < 9 && i < array.Length; i++)
		{
			Struct77 @struct = array[i];
			if (!@struct.method_817())
			{
				double num2 = smethod_1310(@struct, @enum);
				if (num2 > num || (num2 == num && num2 > 0.0 && i == P_1))
				{
					result = i;
					num = num2;
				}
			}
		}
		return result;
	}

	internal static string smethod_1309(Enum10 P_0)
	{
		return P_0 switch
		{
			Enum10.enum10_0 => StringDecryptor.Decode_573(), 
			Enum10.enum10_1 => StringDecryptor.Decode_574(), 
			Enum10.enum10_2 => StringDecryptor.Decode_575(), 
			Enum10.enum10_3 => StringDecryptor.Decode_576(), 
			Enum10.enum10_4 => StringDecryptor.Decode_577(), 
			Enum10.enum10_5 => StringDecryptor.Decode_578(), 
			_ => StringDecryptor.Decode_579(), 
		};
	}

	internal static double smethod_1310(Struct77 P_0, Enum10 P_1)
	{
		string text = ((P_0.method_811().Length > 0) ? P_0.method_811() : P_0.method_805()).ToLowerInvariant();
		int num = text.IndexOf(':');
		if (num >= 0)
		{
			string text2 = default!;
			int num2 = num + 1;
			text = text2.Substring(num2, text2.Length - num2);
		}
		if (P_1 switch
		{
			Enum10.enum10_0 => text.EndsWith(StringDecryptor.Decode_580()) ? 1 : 0, 
			Enum10.enum10_1 => text.EndsWith(StringDecryptor.Decode_581()) ? 1 : 0, 
			Enum10.enum10_2 => text.EndsWith(StringDecryptor.Decode_582()) ? 1 : 0, 
			Enum10.enum10_3 => text.EndsWith(StringDecryptor.Decode_583()) ? 1 : 0, 
			Enum10.enum10_4 => (text == StringDecryptor.Decode_577()) ? 1 : 0, 
			Enum10.enum10_5 => text.EndsWith(StringDecryptor.Decode_584()) ? 1 : 0, 
			_ => 0, 
		} == 0)
		{
			return 0.0;
		}
		double num3 = (text.StartsWith(StringDecryptor.Decode_585()) ? 6 : (text.StartsWith(StringDecryptor.Decode_586()) ? 5 : (text.StartsWith(StringDecryptor.Decode_587()) ? 4 : (text.StartsWith(StringDecryptor.Decode_588()) ? 3 : (text.StartsWith(StringDecryptor.Decode_589()) ? 2 : (text.StartsWith(StringDecryptor.Decode_590()) ? 1 : 1))))));
		int num4 = 0;
		if (P_0.method_807() != null)
		{
			Struct76[] array = P_0.method_807();
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				Struct76 @struct = array[num2];
				if (@struct.method_795() == 15)
				{
					num4 = @struct.method_797();
				}
			}
		}
		return num3 * 10.0 + (double)num4;
	}

	internal static Enum10 smethod_1311(string P_0)
	{
		string text = ClientCore.smethod_449(P_0).ToLowerInvariant();
		if ((text == StringDecryptor.Decode_591() || text == StringDecryptor.Decode_592()) ? true : false)
		{
			return Enum10.enum10_5;
		}
		if (text.Contains(StringDecryptor.Decode_593()) || text.Contains(StringDecryptor.Decode_594()))
		{
			return Enum10.enum10_4;
		}
		if (text.Contains(StringDecryptor.Decode_595()))
		{
			return Enum10.enum10_2;
		}
		if (smethod_1312(text, StringDecryptor.Decode_596(), StringDecryptor.Decode_597(), StringDecryptor.Decode_598(), StringDecryptor.Decode_599(), StringDecryptor.Decode_600(), StringDecryptor.Decode_148(), StringDecryptor.Decode_601(), StringDecryptor.Decode_602(), StringDecryptor.Decode_603(), StringDecryptor.Decode_604(), StringDecryptor.Decode_605(), StringDecryptor.Decode_606(), StringDecryptor.Decode_150(), StringDecryptor.Decode_607(), StringDecryptor.Decode_608(), StringDecryptor.Decode_609(), StringDecryptor.Decode_610(), StringDecryptor.Decode_611(), StringDecryptor.Decode_612(), StringDecryptor.Decode_613(), StringDecryptor.Decode_614(), StringDecryptor.Decode_615(), StringDecryptor.Decode_616(), StringDecryptor.Decode_617(), StringDecryptor.Decode_618(), StringDecryptor.Decode_619(), StringDecryptor.Decode_620(), StringDecryptor.Decode_621(), StringDecryptor.Decode_622(), StringDecryptor.Decode_623()) && !text.Contains(StringDecryptor.Decode_624()) && !text.Contains(StringDecryptor.Decode_149()))
		{
			return Enum10.enum10_1;
		}
		if (text.EndsWith(StringDecryptor.Decode_625()) || text.EndsWith(StringDecryptor.Decode_626()) || text.EndsWith(StringDecryptor.Decode_627()) || text.EndsWith(StringDecryptor.Decode_628()) || text.EndsWith(StringDecryptor.Decode_629()) || text.EndsWith(StringDecryptor.Decode_630()) || text.EndsWith(StringDecryptor.Decode_631()) || text.EndsWith(StringDecryptor.Decode_632()))
		{
			if (smethod_1312(text, StringDecryptor.Decode_633(), StringDecryptor.Decode_634(), StringDecryptor.Decode_635(), StringDecryptor.Decode_636(), StringDecryptor.Decode_637(), StringDecryptor.Decode_638(), StringDecryptor.Decode_639(), StringDecryptor.Decode_640(), StringDecryptor.Decode_608(), StringDecryptor.Decode_641(), StringDecryptor.Decode_642(), StringDecryptor.Decode_643(), StringDecryptor.Decode_590()))
			{
				return Enum10.enum10_1;
			}
			return Enum10.enum10_0;
		}
		if (smethod_1312(text, StringDecryptor.Decode_644(), StringDecryptor.Decode_645(), StringDecryptor.Decode_646(), StringDecryptor.Decode_647(), StringDecryptor.Decode_648(), StringDecryptor.Decode_649(), StringDecryptor.Decode_650(), StringDecryptor.Decode_651(), StringDecryptor.Decode_652(), StringDecryptor.Decode_653(), StringDecryptor.Decode_654(), StringDecryptor.Decode_655()) && !text.Contains(StringDecryptor.Decode_656()) && !text.Contains(StringDecryptor.Decode_657()))
		{
			return Enum10.enum10_2;
		}
		if (smethod_1312(text, StringDecryptor.Decode_658(), StringDecryptor.Decode_659(), StringDecryptor.Decode_660(), StringDecryptor.Decode_661(), StringDecryptor.Decode_662(), StringDecryptor.Decode_663(), StringDecryptor.Decode_539(), StringDecryptor.Decode_664()))
		{
			return Enum10.enum10_3;
		}
		if (smethod_1312(text, StringDecryptor.Decode_588(), StringDecryptor.Decode_665(), StringDecryptor.Decode_666(), StringDecryptor.Decode_667(), StringDecryptor.Decode_668(), StringDecryptor.Decode_669(), StringDecryptor.Decode_670(), StringDecryptor.Decode_671(), StringDecryptor.Decode_672(), StringDecryptor.Decode_673(), StringDecryptor.Decode_674(), StringDecryptor.Decode_675(), StringDecryptor.Decode_676(), StringDecryptor.Decode_677(), StringDecryptor.Decode_678(), StringDecryptor.Decode_679(), StringDecryptor.Decode_680(), StringDecryptor.Decode_681(), StringDecryptor.Decode_682(), StringDecryptor.Decode_683(), StringDecryptor.Decode_684(), StringDecryptor.Decode_685(), StringDecryptor.Decode_686(), StringDecryptor.Decode_687(), StringDecryptor.Decode_688(), StringDecryptor.Decode_689(), StringDecryptor.Decode_690(), StringDecryptor.Decode_691(), StringDecryptor.Decode_692(), StringDecryptor.Decode_693(), StringDecryptor.Decode_694(), StringDecryptor.Decode_695(), StringDecryptor.Decode_696(), StringDecryptor.Decode_697(), StringDecryptor.Decode_698(), StringDecryptor.Decode_699(), StringDecryptor.Decode_149(), StringDecryptor.Decode_700(), StringDecryptor.Decode_701(), StringDecryptor.Decode_702(), StringDecryptor.Decode_703(), StringDecryptor.Decode_704(), StringDecryptor.Decode_705(), StringDecryptor.Decode_706(), StringDecryptor.Decode_707(), StringDecryptor.Decode_708(), StringDecryptor.Decode_709(), StringDecryptor.Decode_710(), StringDecryptor.Decode_711()))
		{
			return Enum10.enum10_0;
		}
		return Enum10.enum10;
	}

	internal static bool smethod_1312(string P_0, params string[] parts)
	{
		foreach (string value in parts)
		{
			if (P_0.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_1313()
	{
		smethod_1301(NotificationState.smethod_4609(StringDecryptor.Decode_712()), Class226.smethod_1314().property_45, Class226.smethod_1314().property_46);
	}
}
