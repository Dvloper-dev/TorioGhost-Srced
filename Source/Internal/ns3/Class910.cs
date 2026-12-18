using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class910
{
	[CompilerGenerated]
	internal sealed class Class911
	{
		public Action action;

		internal int method_2293()
		{
			action();
			return 0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class912
	{
		public Action action;

		public TaskCompletionSource taskCompletionSource;

		internal void method_2294()
		{
			try
			{
				action();
				taskCompletionSource.TrySetResult();
			}
			catch (OperationCanceledException)
			{
				taskCompletionSource.TrySetResult();
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
		}
	}

	public static T smethod_4215<T>(Func<T> P_0)
	{
		Thread currentThread = Thread.CurrentThread;
		ThreadPriority priority = currentThread.Priority;
		try
		{
			currentThread.Priority = ThreadPriority.BelowNormal;
			return P_0();
		}
		finally
		{
			try
			{
				currentThread.Priority = priority;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3062(), 25, StringDecryptor.Decode_2504());
			}
		}
	}

	public static void smethod_4216(Action P_0)
	{
		smethod_4215(delegate
		{
			P_0();
			return 0;
		});
	}

	public static Task smethod_4217(Action P_0, string P_1)
	{
		TaskCompletionSource taskCompletionSource = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				P_0();
				taskCompletionSource.TrySetResult();
			}
			catch (OperationCanceledException)
			{
				taskCompletionSource.TrySetResult();
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
		});
		thread.IsBackground = true;
		thread.Name = P_1;
		thread.Priority = ThreadPriority.BelowNormal;
		thread.Start();
		return taskCompletionSource.Task;
	}
}
