using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ns0;
using ns3;
using ns5;

namespace ns4;

public class Class973 : IDisposable
{
	[CompilerGenerated]
	internal sealed class Class974
	{
		public Class973 class973;

		public CancellationToken cancellationToken;

		[AsyncStateMachine(typeof(Struct422))]
		internal Task? method_2396()
		{
			if (false)
			{
				_ = 785076409;
			}
			Class1079.smethod_4835(2013304589L);
			Struct422 stateMachine = default(Struct422);
			stateMachine.asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
			stateMachine.class974 = this;
			stateMachine.@int = -1;
			stateMachine.asyncTaskMethodBuilder.Start(ref stateMachine);
			return stateMachine.asyncTaskMethodBuilder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct423 : IAsyncStateMachine
	{
		public int @int;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder;

		public Class973 class973;

		public string @string;

		public CancellationToken cancellationToken;

		internal ConfiguredTaskAwaitable<ResourceRegistry>.ConfiguredTaskAwaiter configuredTaskAwaiter;

		internal void MoveNext()
		{
			int num = @int;
			Class973 CS_0024_003C_003E8__locals11 = class973;
			try
			{
				ResourceRegistry @class;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals11.class177?.Dispose();
					ClientCore.smethod_184();
					CS_0024_003C_003E8__locals11.class177 = new Class177(@string);
					CS_0024_003C_003E8__locals11.class177.method_870(delegate(object? s, Class176 P_1)
					{
						CS_0024_003C_003E8__locals11.eventHandler_1_0?.Invoke(CS_0024_003C_003E8__locals11, new Class972(P_1.method_869(), P_1.method_866(), P_1.method_867(), P_1.method_868()));
					});
					@class = null;
				}
				try
				{
					ConfiguredTaskAwaitable<ResourceRegistry>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = CS_0024_003C_003E8__locals11.class177.method_872(cancellationToken).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (@int = 0);
							configuredTaskAwaiter = awaiter;
							asyncTaskMethodBuilder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = configuredTaskAwaiter;
						configuredTaskAwaiter = default(ConfiguredTaskAwaitable<ResourceRegistry>.ConfiguredTaskAwaiter);
						num = (@int = -1);
					}
					@class = awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					goto end_IL_000e;
				}
				catch (Exception ex2)
				{
					if (!cancellationToken.IsCancellationRequested)
					{
						CS_0024_003C_003E8__locals11.eventHandler_1?.Invoke(CS_0024_003C_003E8__locals11, new Class971(Enum49.enum49_6, smethod_4604(new byte[20]
						{
							73, 96, 107, 104, 122, 112, 42, 120, 111, 108,
							96, 47, 118, 112, 123, 127, 113, 113, 44, 55
						}, 4) + ex2.Message));
					}
					goto end_IL_000e;
				}
				if (!cancellationToken.IsCancellationRequested && !CS_0024_003C_003E8__locals11.@bool && @class != null)
				{
					CS_0024_003C_003E8__locals11.eventHandler_1?.Invoke(CS_0024_003C_003E8__locals11, new Class971(Enum49.enum49_5, null, @string, @class));
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				@int = -2;
				asyncTaskMethodBuilder.SetException(exception);
				return;
			}
			@int = -2;
			asyncTaskMethodBuilder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		internal void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static string? smethod_4604(byte[]? P_0, byte P_1)
		{
			for (int i = 0; i < P_0.Length; i++)
			{
				P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
			}
			return Encoding.UTF8.GetString(P_0);
		}
	}

	[CompilerGenerated]
	internal static readonly Class973 class973 = new Class973();

	[CompilerGenerated]
	internal EventHandler<Class971>? eventHandler_1;

	[CompilerGenerated]
	internal EventHandler<Class972>? eventHandler_1_0;

	internal Class897? class897;

	internal Class177? class177;

	internal CancellationTokenSource? cancellationTokenSource;

	internal bool @bool;

	internal object @object;

	public static Class973 sproperty_17
	{
		[CompilerGenerated]
		get
		{
			return class973;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2384(EventHandler<Class971>? value)
	{
		EventHandler<Class971> eventHandler = eventHandler_1;
		EventHandler<Class971> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<Class971> value2 = (EventHandler<Class971>)Delegate.Combine(eventHandler2, value);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2385(EventHandler<Class971>? value)
	{
		Class1084.smethod_4846(1540989067L);
		EventHandler<Class971> eventHandler = eventHandler_1;
		EventHandler<Class971> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<Class971> value2 = (EventHandler<Class971>)Delegate.Remove(eventHandler2, value);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2386(EventHandler<Class972>? value)
	{
		Class1061.smethod_4793(1731839101L);
		EventHandler<Class972> eventHandler = eventHandler_1_0;
		EventHandler<Class972> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<Class972> value2 = (EventHandler<Class972>)Delegate.Combine(eventHandler2, value);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1_0, value2, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2387(EventHandler<Class972>? value)
	{
		EventHandler<Class972> eventHandler = eventHandler_1_0;
		EventHandler<Class972> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<Class972> value2 = (EventHandler<Class972>)Delegate.Remove(eventHandler2, value);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_1_0, value2, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	public bool method_2388()
	{
		return class897?.method_2232() ?? false;
	}

	[SpecialName]
	public Process? method_2389()
	{
		return class897?.method_2229();
	}

	[SpecialName]
	public Class177? method_2390()
	{
		return class177;
	}

	internal Class973()
	{
		if (false)
		{
			_ = 180827594;
		}
		@object = new object();
		class897 = new Class897();
		class897.method_2225(method_2391);
	}

	internal void method_2391(object? sender, EventArgs P_1)
	{
		Class1076.smethod_4830(448623973L);
		cancellationTokenSource?.Cancel();
		class177?.Dispose();
		class177 = null;
		class897?.method_2231();
		eventHandler_1?.Invoke(this, new Class971(Enum49.enum49_7, smethod_4602(new byte[21]
		{
			50, 233, 239, 231, 224, 246, 228, 224, 243, 168,
			225, 235, 248, 172, 232, 246, 230, 228, 244, 246,
			189
		}, 127)));
	}

	public void method_2392()
	{
		Class974 CS_0024_003C_003E8__locals4 = new Class974();
		CS_0024_003C_003E8__locals4.class973 = this;
		lock (@object)
		{
			try
			{
				cancellationTokenSource?.Cancel();
				cancellationTokenSource?.Dispose();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, smethod_4602(new byte[34]
				{
					3, 1, 29, 48, 18, 4, 62, 48, 1, 23,
					16, 14, 11, 12, 25, 55, 43, 12, 3, 10,
					56, 30, 29, 24, 39, 16, 4, 1, 17, 26,
					31, 85, 31, 14
				}, 92), 96, smethod_4602(new byte[14]
				{
					186, 158, 138, 158, 153, 170, 138, 132, 148, 145,
					135, 157, 154, 152
				}, 233));
			}
			class177?.Dispose();
			class177 = null;
			cancellationTokenSource = new CancellationTokenSource();
			CS_0024_003C_003E8__locals4.cancellationToken = cancellationTokenSource.Token;
			Task.Run([AsyncStateMachine(typeof(Struct422))] () =>
			{
				if (false)
				{
					_ = 785076409;
				}
				Class1079.smethod_4835(2013304589L);
				Struct422 stateMachine = default(Struct422);
				stateMachine.asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
				stateMachine.class974 = CS_0024_003C_003E8__locals4;
				stateMachine.@int = -1;
				stateMachine.asyncTaskMethodBuilder.Start(ref stateMachine);
				return stateMachine.asyncTaskMethodBuilder.Task;
			}, CS_0024_003C_003E8__locals4.cancellationToken);
		}
	}

	internal async Task method_2393(string P_0, CancellationToken P_1)
	{
		class177?.Dispose();
		ClientCore.smethod_184();
		class177 = new Class177(P_0);
		class177.method_870(delegate(object? s, Class176 class2)
		{
			eventHandler_1_0?.Invoke(this, new Class972(class2.method_869(), class2.method_866(), class2.method_867(), class2.method_868()));
		});
		ResourceRegistry @class;
		try
		{
			@class = await class177.method_872(P_1).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception ex2)
		{
			if (!P_1.IsCancellationRequested)
			{
				eventHandler_1?.Invoke(this, new Class971(Enum49.enum49_6, Struct423.smethod_4604(new byte[20]
				{
					73, 96, 107, 104, 122, 112, 42, 120, 111, 108,
					96, 47, 118, 112, 123, 127, 113, 113, 44, 55
				}, (byte)4) + ex2.Message));
			}
			return;
		}
		if (!P_1.IsCancellationRequested && !@bool && @class != null)
		{
			eventHandler_1?.Invoke(this, new Class971(Enum49.enum49_5, null, P_0, @class));
		}
	}

	public void method_2394()
	{
		Class1065.smethod_4802(100796082L);
		cancellationTokenSource?.Cancel();
	}

	public void Dispose()
	{
		Class1077.smethod_4831(1607952085L);
		if (!@bool)
		{
			@bool = true;
			cancellationTokenSource?.Cancel();
			cancellationTokenSource?.Dispose();
			if (class897 != null)
			{
				class897.method_2226(method_2391);
				class897.Dispose();
			}
			class177?.Dispose();
		}
	}

	[CompilerGenerated]
	internal void method_2395(object? s, Class176 P_1)
	{
		eventHandler_1_0?.Invoke(this, new Class972(P_1.method_869(), P_1.method_866(), P_1.method_867(), P_1.method_868()));
	}

	internal static string? smethod_4602(byte[]? P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}

	internal struct Struct422 : System.Runtime.CompilerServices.IAsyncStateMachine
	{
		public int @int;
		public AsyncTaskMethodBuilder asyncTaskMethodBuilder;
		public object class974;
		public void MoveNext() { }
		public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine) { }
	}
}
