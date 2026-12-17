using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace ns4;

internal static class Class992
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Class993
	{
		public static readonly Class993 class993 = new Class993();

		public static Comparison<long> comparison_1;

		internal int method_2482(long P_0, long P_1)
		{
			return P_1.CompareTo(P_0);
		}
	}

	private const uint @uint = 4096u;

	private const uint uint_0 = 131072u;

	private const long @long = 4194304L;

	[LibraryImport("kernel32.dll")]
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "9.0.12.36511")]
	[SkipLocalsInit]
	private unsafe static uint smethod_4626(uint P_0, [Out] nint[] P_1)
	{
		uint result;
		fixed (nint* ptr = &ArrayMarshaller<nint, nint>.ManagedToUnmanagedIn.GetPinnableReference(P_1))
		{
			void* ptr2 = ptr;
			result = smethod_4628(P_0, (nint*)ptr2);
		}
		return result;
	}

	public static (long Heaps, long BigBlocks, int BigCount, long Small, string BigSizes) smethod_4627()
	{
		nint[] array = new nint[256];
		uint val = smethod_4626((uint)array.Length, array);
		HashSet<nint> hashSet = new HashSet<nint>();
		for (int i = 0; i < Math.Min(val, (uint)array.Length); i++)
		{
			hashSet.Add(array[i]);
		}
		Dictionary<nint, long> dictionary = new Dictionary<nint, long>();
		nint num = -1;
		nint num2 = 0;
		nuint num3 = (nuint)Marshal.SizeOf<Class937.Struct406>();
		Class937.Struct406 @struct;
		while (Class937.smethod_4374(num, num2, out @struct, num3) != 0)
		{
			if (@struct.uint_0 == 4096 && @struct.uint_2 == 131072)
			{
				dictionary[@struct.nint_0] = (dictionary.TryGetValue(@struct.nint_0, out var value) ? value : 0) + (long)@struct.nuint;
			}
			long num4 = (long)@struct.nint + (long)@struct.nuint;
			if (num4 <= num2)
			{
				break;
			}
			num2 = (nint)num4;
		}
		long num5 = 0L;
		long num6 = 0L;
		long num7 = 0L;
		int num8 = 0;
		List<long> list = new List<long>();
		foreach (var (item, num11) in dictionary)
		{
			if (hashSet.Contains(item))
			{
				num5 += num11;
			}
			else if (num11 >= 4194304)
			{
				num6 += num11;
				num8++;
				list.Add(num11);
			}
			else
			{
				num7 += num11;
			}
		}
		list.Sort((long P_0, long P_1) => P_1.CompareTo(P_0));
		List<string> list2 = new List<string>();
		int num12 = 0;
		while (num12 < list.Count)
		{
			long num13 = list[num12] / 1048576;
			int num14;
			for (num14 = num12; num14 < list.Count && list[num14] / 1048576 == num13; num14++)
			{
			}
			object item2;
			if (num14 - num12 <= 1)
			{
				item2 = $"{num13}";
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(num13);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
				defaultInterpolatedStringHandler.AppendFormatted(num14 - num12);
				item2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			list2.Add((string)item2);
			num12 = num14;
		}
		return (Heaps: num5, BigBlocks: num6, BigCount: num8, Small: num7, BigSizes: string.Join(StringDecryptor.Decode_73(), list2));
	}

	[DllImport("kernel32.dll", EntryPoint = "GetProcessHeaps", ExactSpelling = true)]
	[CompilerGenerated]
	internal unsafe static extern uint smethod_4628(uint P_0, nint* P_1);
}
