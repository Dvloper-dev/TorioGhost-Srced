using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace ns3;

internal static class Class913
{
	public static CancellationToken smethod_4218([NotNull] ref CancellationTokenSource? cts)
	{
		cts?.Cancel();
		cts?.Dispose();
		cts = new CancellationTokenSource();
		return cts.Token;
	}

	public static CancellationToken smethod_4219([NotNull] ref CancellationTokenSource? cts)
	{
		cts?.Dispose();
		cts = new CancellationTokenSource();
		return cts.Token;
	}
}
