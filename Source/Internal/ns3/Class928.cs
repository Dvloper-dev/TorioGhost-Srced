using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns1;
using ns2;
using ns4;

namespace ns3;

internal static class Class928
{
	[CompilerGenerated]
	private static class Class929
	{
		public static Action action;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class930
	{
		public static readonly Class930 class930 = new Class930();

		public static Action action;

		public static Action action_0;

		internal void method_2306()
		{
			Class910.smethod_4216(delegate
			{
				try
				{
					OverlayGpu.PrecompileShaders();
					Class676.smethod_3227();
				}
				catch (Exception)
				{
				}
			});
		}

		internal void method_2307()
		{
			try
			{
				OverlayGpu.PrecompileShaders();
				Class676.smethod_3227();
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class931
	{
		public ConcurrentDictionary<Type, byte> concurrentDictionary_2;

		public int @int;

		public int int_0;

		internal void method_2308(Type P_0)
		{
			Class910.smethod_4216(new Class932
			{
				class931 = this,
				type = P_0
			}.method_2310);
		}

		internal void method_2309(Type P_0)
		{
			Class910.smethod_4216(new Class933
			{
				class931 = this,
				type = P_0
			}.method_2311);
		}
	}

	[CompilerGenerated]
	private sealed class Class932
	{
		public Type type;

		public Class931 class931;

		internal void method_2310()
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < fields.Length; i++)
			{
				smethod_4250(fields[i].FieldType, class931.concurrentDictionary_2);
			}
			MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo obj in methods)
			{
				if (smethod_4253(obj))
				{
					Interlocked.Increment(ref class931.@int);
				}
				smethod_4249(obj, class931.concurrentDictionary_2);
			}
			ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (ConstructorInfo obj2 in constructors)
			{
				if (smethod_4253(obj2))
				{
					Interlocked.Increment(ref class931.@int);
				}
				smethod_4249(obj2, class931.concurrentDictionary_2);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class933
	{
		public Type type;

		public Class931 class931;

		internal void method_2311()
		{
			MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < methods.Length; i++)
			{
				if (smethod_4253(methods[i]))
				{
					Interlocked.Increment(ref class931.int_0);
				}
			}
			ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < constructors.Length; i++)
			{
				if (smethod_4253(constructors[i]))
				{
					Interlocked.Increment(ref class931.int_0);
				}
			}
		}
	}

	private static readonly Type[] array = new Type[48]
	{
		typeof(Class532),
		typeof(DirectRenderContext),
		typeof(OverlayGpu),
		typeof(Class940),
		typeof(Class936),
		typeof(Class103),
		typeof(Class919),
		typeof(Class718),
		typeof(Class685),
		typeof(Class682),
		typeof(Class670),
		typeof(Class676),
		typeof(Class691),
		typeof(Struct315),
		typeof(Class608),
		typeof(Class616),
		typeof(Class637),
		typeof(Class627),
		typeof(Class665),
		typeof(Class662),
		typeof(Class668),
		typeof(Class661),
		typeof(Class529),
		typeof(Class648),
		typeof(Class573),
		typeof(Struct214),
		typeof(Struct259),
		typeof(Class625),
		typeof(Class595),
		typeof(Struct294),
		typeof(Class658),
		typeof(Class657),
		typeof(Class591),
		typeof(Struct229),
		typeof(Class626),
		typeof(Class578),
		typeof(Class171),
		typeof(Class172),
		typeof(Class841),
		typeof(Class963),
		typeof(Class1002),
		typeof(Class1001),
		typeof(Class99),
		typeof(Class83),
		typeof(Class95),
		typeof(Class953),
		typeof(Class887),
		typeof(Class199)
	};

	private const int @int = 4000;

	private static Task? task;

	private const BindingFlags bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public static Task smethod_4247()
	{
		return Task.WhenAny(task ?? (task = Task.Run((Action)smethod_4248)), Task.Delay(4000));
	}

	private static void smethod_4248()
	{
		Stopwatch.StartNew();
		Task task = Task.Run(delegate
		{
			Class910.smethod_4216(delegate
			{
				try
				{
					OverlayGpu.PrecompileShaders();
					Class676.smethod_3227();
				}
				catch (Exception)
				{
				}
			});
		});
		List<Type> list = new List<Type>();
		HashSet<Type> hashSet = new HashSet<Type>(array);
		foreach (Type item in Class532.smethod_2386())
		{
			hashSet.Add(item);
		}
		foreach (Type item2 in hashSet)
		{
			smethod_4252(item2, list);
		}
		int @int = 0;
		ConcurrentDictionary<Type, byte> concurrentDictionary_2 = new ConcurrentDictionary<Type, byte>();
		ParallelOptions parallelOptions = new ParallelOptions
		{
			MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2)
		};
		Class931 CS_0024_003C_003E8__locals1;
		Parallel.ForEach(list, parallelOptions, delegate(Type P_0)
		{
			Class932 @class = new Class932();
			@class.class931 = CS_0024_003C_003E8__locals1;
			@class.type = P_0;
			Class910.smethod_4216(@class.method_2310);
		});
		int int_0 = 0;
		List<Type> list2 = new List<Type>();
		foreach (Type key in concurrentDictionary_2.Keys)
		{
			smethod_4251(key, list2);
		}
		Parallel.ForEach(list2, parallelOptions, delegate(Type P_0)
		{
			Class933 @class = new Class933();
			@class.class931 = CS_0024_003C_003E8__locals1;
			@class.type = P_0;
			Class910.smethod_4216(@class.method_2311);
		});
		task.Wait();
	}

	private static void smethod_4249(MethodBase P_0, ConcurrentDictionary<Type, byte> P_1)
	{
		try
		{
			if (P_0.ContainsGenericParameters)
			{
				return;
			}
			MethodBody methodBody = P_0.GetMethodBody();
			if (methodBody == null)
			{
				return;
			}
			foreach (LocalVariableInfo localVariable in methodBody.LocalVariables)
			{
				smethod_4250(localVariable.LocalType, P_1);
			}
		}
		catch
		{
		}
	}

	private static void smethod_4250(Type P_0, ConcurrentDictionary<Type, byte> P_1)
	{
		if (P_0.IsByRef || P_0.IsPointer || P_0.IsArray)
		{
			Type elementType = P_0.GetElementType();
			if ((object)elementType != null)
			{
				smethod_4250(elementType, P_1);
			}
			return;
		}
		if (!P_0.IsGenericType)
		{
			string text = P_0.Namespace;
			if (text != null && (text.StartsWith(StringDecryptor.Decode_3105(), StringComparison.Ordinal) || text.StartsWith(StringDecryptor.Decode_3106(), StringComparison.Ordinal)))
			{
				P_1.TryAdd(P_0, 0);
				return;
			}
		}
		if (!P_0.IsConstructedGenericType || P_0.ContainsGenericParameters)
		{
			return;
		}
		Type[] genericArguments = P_0.GetGenericArguments();
		Type[] array = genericArguments;
		for (int i = 0; i < array.Length; i++)
		{
			smethod_4250(array[i], P_1);
		}
		if (P_0.Namespace == null || !P_0.Namespace.StartsWith(StringDecryptor.Decode_3107(), StringComparison.Ordinal))
		{
			return;
		}
		bool flag = false;
		array = genericArguments;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsValueType)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			P_1.TryAdd(P_0, 0);
		}
	}

	private static void smethod_4251(Type P_0, List<Type> P_1)
	{
		P_1.Add(P_0);
		if (!P_0.IsConstructedGenericType)
		{
			return;
		}
		Type[] genericArguments = P_0.GetGenericArguments();
		Type[] nestedTypes = P_0.GetGenericTypeDefinition().GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
		foreach (Type type in nestedTypes)
		{
			if (type.IsGenericTypeDefinition && type.GetGenericArguments().Length == genericArguments.Length)
			{
				try
				{
					P_1.Add(type.MakeGenericType(genericArguments));
				}
				catch
				{
				}
			}
		}
	}

	private static void smethod_4252(Type P_0, List<Type> P_1)
	{
		if (!P_0.ContainsGenericParameters)
		{
			P_1.Add(P_0);
			Type[] nestedTypes = P_0.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < nestedTypes.Length; i++)
			{
				smethod_4252(nestedTypes[i], P_1);
			}
		}
	}

	private static bool smethod_4253(MethodBase P_0)
	{
		if (P_0.IsAbstract || P_0.ContainsGenericParameters || (P_0.Attributes & MethodAttributes.PinvokeImpl) != MethodAttributes.PrivateScope)
		{
			return false;
		}
		try
		{
			if (P_0.GetMethodBody() == null)
			{
				return false;
			}
			Type declaringType = P_0.DeclaringType;
			if ((object)declaringType != null && declaringType.IsConstructedGenericType)
			{
				Type[] genericArguments = declaringType.GetGenericArguments();
				RuntimeTypeHandle[] array = new RuntimeTypeHandle[genericArguments.Length];
				for (int i = 0; i < genericArguments.Length; i++)
				{
					array[i] = genericArguments[i].TypeHandle;
				}
				RuntimeHelpers.PrepareMethod(P_0.MethodHandle, array);
			}
			else
			{
				RuntimeHelpers.PrepareMethod(P_0.MethodHandle);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}
}
