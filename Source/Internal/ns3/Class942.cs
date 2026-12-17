using System;
using System.Threading.Tasks;

namespace ns3;

public class Class942 : IDisposable
{
	private readonly object @object = new object();

	private Task? task;

	private bool @bool;

	private volatile bool bool_0;

	private double @double;

	private double double_0 = 1.0;

	private int @int = 500;

	private Action<double>? action_1;

	public void method_2325(double P_0, double P_1, int P_2, Action<double> P_3)
	{
		lock (@object)
		{
			method_2327();
			@double = Math.Min(P_0, P_1);
			double_0 = Math.Max(P_0, P_1);
			@int = Math.Max(100, P_2);
			action_1 = P_3;
			bool_0 = true;
			task = Task.Run((Func<Task?>)method_2329);
		}
	}

	public void method_2326()
	{
		lock (@object)
		{
			method_2327();
		}
	}

	private void method_2327()
	{
		bool_0 = false;
		action_1 = null;
	}

	public void method_2328(double P_0, double P_1, int P_2)
	{
		lock (@object)
		{
			@double = Math.Min(P_0, P_1);
			double_0 = Math.Max(P_0, P_1);
			@int = Math.Max(100, P_2);
		}
	}

	private async Task method_2329()
	{
		try
		{
			while (bool_0)
			{
				int millisecondsDelay;
				lock (@object)
				{
					millisecondsDelay = @int;
				}
				await Task.Delay(millisecondsDelay).ConfigureAwait(continueOnCapturedContext: false);
				if (!bool_0)
				{
					break;
				}
				lock (@object)
				{
					if (action_1 == null || !bool_0)
					{
						break;
					}
					double obj = Random.Shared.NextDouble() * (double_0 - @double) + @double;
					action_1(obj);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		if (!@bool)
		{
			@bool = true;
			method_2326();
		}
	}
}
