using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns17;
using ns3;

namespace ns4;

internal static class Class985
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class986
	{
		public static readonly Class986 class986 = new Class986();

		public static Action action;

		internal void method_2454()
		{
			ClientCore.smethod_283();
		}
	}

	[CompilerGenerated]
	internal sealed class Class987
	{
		public Type type;

		internal bool method_2455(PropertyInfo P_0)
		{
			return P_0.PropertyType == type;
		}
	}

	internal static bool @bool;

	public static void smethod_4624()
	{
		if (@bool)
		{
			return;
		}
		@bool = true;
		ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
		Type[] types = typeof(BaseModule).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (!type.IsAbstract && typeof(BaseModule).IsAssignableFrom(type) && type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((PropertyInfo P_0) => P_0.PropertyType == type)?.GetValue(null) is Interface16 @interface)
			{
				@class.method_2464(@interface);
			}
		}
		HashHelper.smethod_2389(StringDecryptor.Decode_3261(), true);
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_3262(), StringDecryptor.Decode_2858(), delegate
		{
			ClientCore.smethod_283();
		}));
	}
}
