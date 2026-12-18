using System;
using System.Runtime.CompilerServices;

namespace ns4;

public struct Struct443
{
	internal nint nint;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SpecialName]
	public nint method_2540()
	{
		return Class1020.smethod_4726(nint);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SpecialName]
	public void method_2541(nint P_0)
	{
		nint = Class1020.smethod_4725(P_0);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SpecialName]
	public bool method_2542()
	{
		return method_2540() == IntPtr.Zero;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator nint(Struct443 P_0)
	{
		return P_0.method_2540();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Struct443(nint P_0)
	{
		Struct443 result = default(Struct443);
		result.method_2541(P_0);
		return result;
	}
}
