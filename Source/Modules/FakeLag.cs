using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns17;
using ns2;
using ns3;
using ns4;

namespace ns19;

internal sealed class FakeLag : BaseModule
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class250
	{
		public static readonly Class250 class250 = new Class250();

		public static Action<Task> action_1;

		internal void method_993(Task P_0)
		{
			Class89.smethod_107().method_286(false);
		}
	}

	[CompilerGenerated]
	internal static readonly FakeLag class249 = new FakeLag();

	internal bool @bool;

	internal bool bool_0;

	[SpecialName]
	[CompilerGenerated]
	public static FakeLag smethod_1382()
	{
		return class249;
	}

	public FakeLag()
		: base(StringDecryptor.Decode_2342())
	{
	}

	protected override void method_939()
	{
		Class251.smethod_1386(true);
	}

	protected override void method_940()
	{
		Class251.smethod_1386(false);
	}

	public void method_989(bool P_0)
	{
		Class723.smethod_3508(P_0);
	}

	public void method_990(bool P_0)
	{
		Class88 @class = Class89.smethod_107().method_276();
		if (P_0)
		{
			@bool = @class.method_251();
			Class89.smethod_107().method_278();
			if (!bool_0)
			{
				Class902.sproperty_13.method_2260(method_992);
				bool_0 = true;
			}
			@class.method_238(true);
			Class89.smethod_107().method_281(@class);
			ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_2342(), true);
			Class723.smethod_3510();
		}
		else
		{
			method_991();
		}
	}

	public void method_991()
	{
		@bool = false;
		Class723.smethod_3511();
		if (bool_0)
		{
			Class902.sproperty_13.method_2261(method_992);
			bool_0 = false;
		}
		Class89.smethod_107().method_286(false);
		Class89.smethod_107().method_283(false, false);
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_2342(), false);
	}

	internal void method_992(Struct389 P_0)
	{
		if (method_2364() && @bool)
		{
			Class89.smethod_107().method_286(true);
			Task.Delay(500).ContinueWith(delegate
			{
				Class89.smethod_107().method_286(false);
			});
		}
	}
}
