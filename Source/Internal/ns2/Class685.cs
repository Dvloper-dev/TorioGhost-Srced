using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns3;
using ns4;

namespace ns2;

internal static class RenderHelper
{
	internal struct Struct317
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		public Vector3 vector3_2;

		internal float @float;

		internal float float_0;

		internal float float_1;

		internal float float_2;

		internal float float_3;

		public Struct317(in Struct315 f)
		{
			double num = f.double_6;
			double num2 = f.double_7;
			if (f.@bool)
			{
				vector3 = f.vector3_2;
				vector3_0 = f.vector3;
				vector3_1 = f.vector3_0;
				vector3_2 = f.vector3_1;
				float_3 = 0.03f;
			}
			else
			{
				double num3 = (double)f.float_4 * (Math.PI / 180.0);
				double num4 = (double)f.float_5 * (Math.PI / 180.0);
				double num5 = Math.Sin(num3);
				double num6 = Math.Cos(num3);
				double num7 = Math.Sin(num4);
				double num8 = Math.Cos(num4);
				vector3 = new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2);
				vector3_0 = new Vector3((float)num6, 0f, (float)num5);
				vector3_1 = new Vector3((float)((0.0 - num7) * num5), (float)num8, (float)(num7 * num6));
				vector3_2 = new Vector3((float)((0.0 - num5) * num8), (float)(0.0 - num7), (float)(num6 * num8));
				float_3 = 0.1f;
				num = (int)num;
				num2 = (int)num2;
			}
			double num9 = f.double_7 * 0.5 / Math.Tan((double)f.float_6 * (Math.PI / 360.0));
			float_0 = (float)num9;
			@float = (float)(num9 * f.method_1782());
			float_1 = (float)(num * 0.5);
			float_2 = (float)(num2 * 0.5);
		}

		[SpecialName]
		public float method_1783()
		{
			return float_0;
		}

		public Vector3 method_1784(Vector3 P_0)
		{
			Vector3 vector = P_0 - vector3;
			return new Vector3(Vector3.Dot(vector, vector3_0), Vector3.Dot(vector, vector3_1), Vector3.Dot(vector, vector3_2));
		}

		public bool method_1785(Vector3 P_0, out Vector2 P_1)
		{
			float num = 1f / P_0.Z;
			P_1 = new Vector2(float_1 - P_0.X * num * @float, float_2 - P_0.Y * num * float_0);
			if (P_0.Z > float_3 && float.IsFinite(P_1.X))
			{
				return float.IsFinite(P_1.Y);
			}
			return false;
		}
	}

	public struct Struct318
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		public float @float;

		public Vector3 vector3_2;

		public Matrix4x4 matrix4x4;

		internal bool @bool;

		public Struct318(Vector3 P_0, float P_1, float P_2)
			: this(P_0, P_1, P_2, Vector3.Zero, Matrix4x4.Identity)
		{
			@bool = false;
		}

		public Struct318(Vector3 P_0, float P_1, float P_2, Vector3 P_3, Matrix4x4 P_4)
		{
			double num = (double)P_1 * (Math.PI / 180.0);
			vector3 = P_0;
			vector3_1 = new Vector3((float)(0.0 - Math.Sin(num)), 0f, (float)Math.Cos(num));
			vector3_0 = new Vector3((float)(0.0 - Math.Cos(num)), 0f, (float)(0.0 - Math.Sin(num)));
			@float = P_2;
			vector3_2 = P_3;
			matrix4x4 = P_4;
			@bool = true;
		}

		internal Vector3 method_1786(Vector3 P_0)
		{
			return vector3_0 * P_0.X + Vector3.UnitY * P_0.Y + vector3_1 * P_0.Z;
		}

		public Vector3 method_1787(Vector3 P_0)
		{
			Vector3 vector = P_0 * @float;
			if (@bool)
			{
				vector = vector3_2 + Vector3.TransformNormal(vector, matrix4x4);
			}
			return vector3 + method_1786(vector);
		}

		public Vector3 method_1788(Vector3 P_0)
		{
			return method_1786(@bool ? Vector3.TransformNormal(P_0, matrix4x4) : P_0);
		}

		public Vector3 method_1789(Vector3 P_0)
		{
			Vector3 vector = P_0 - vector3;
			Vector3 vector2 = new Vector3(Vector3.Dot(vector, vector3_0), vector.Y, Vector3.Dot(vector, vector3_1));
			if (@bool)
			{
				vector2 = Vector3.TransformNormal(vector2 - vector3_2, Matrix4x4.Transpose(matrix4x4));
			}
			if (@float == 0f)
			{
				return vector2;
			}
			return vector2 / @float;
		}
	}

	internal struct Struct319
	{
		public Struct317 struct317;

		public Struct318 struct318;

		public Matrix4x4 matrix4x4;

		public Vector3 vector3;

		public Vector3 vector3_0;

		public float @float;

		public float float_0;

		public bool @bool;

		public Struct319(in Struct318 place, in Struct317 proj)
		{
			struct318 = place;
			struct317 = proj;
			Vector3 vector = place.method_1788(Vector3.UnitX);
			Vector3 vector2 = place.method_1788(Vector3.UnitY);
			Vector3 vector3 = place.method_1788(Vector3.UnitZ);
			vector3_0 = new Vector3(Vector3.Dot(vector, RenderHelper.vector3), Vector3.Dot(vector2, RenderHelper.vector3), Vector3.Dot(vector3, RenderHelper.vector3));
			Vector3 vector4 = smethod_3304(vector, in proj) * place.@float;
			Vector3 vector5 = smethod_3304(vector2, in proj) * place.@float;
			Vector3 vector6 = smethod_3304(vector3, in proj) * place.@float;
			Vector3 vector7 = proj.method_1784(place.method_1787(Vector3.Zero));
			matrix4x4 = new Matrix4x4(vector4.X, vector4.Y, vector4.Z, 0f, vector5.X, vector5.Y, vector5.Z, 0f, vector6.X, vector6.Y, vector6.Z, 0f, vector7.X, vector7.Y, vector7.Z, 1f);
			@bool = Matrix4x4.Invert(matrix4x4, out var result);
			this.vector3 = result.Translation;
			@float = ((matrix4x4.GetDeterminant() < 0f) ? (-1f) : 1f);
			float num = place.@float * place.@float;
			float_0 = 1E-14f / Math.Max(num * num, 1E-20f);
		}

		[CompilerGenerated]
		internal static Vector3 smethod_3304(Vector3 P_0, in Struct317 p)
		{
			return new Vector3(Vector3.Dot(P_0, p.vector3_0), Vector3.Dot(P_0, p.vector3_1), Vector3.Dot(P_0, p.vector3_2));
		}
	}

	internal sealed class Class686
	{
		public List<Struct294> list_1 = new List<Struct294>(1024);

		public List<float> list_1_0 = new List<float>(1024);

		public void method_1790()
		{
			list_1.Clear();
			list_1_0.Clear();
		}

		public void method_1791(float P_0, in Struct294 poly)
		{
			list_1_0.Add(P_0);
			list_1.Add(poly);
		}

		public void method_1792(Class686 P_0)
		{
			list_1.AddRange(P_0.list_1);
			list_1_0.AddRange(P_0.list_1_0);
		}
	}

	internal static class Class687
	{
		[CompilerGenerated]
		internal sealed class Class688
		{
			public int @int;

			public ManualResetEventSlim manualResetEventSlim;

			internal void method_1793()
			{
				smethod_3307(@int, manualResetEventSlim);
			}
		}

		internal static readonly object @object = new object();

		internal static ManualResetEventSlim[] array = Array.Empty<ManualResetEventSlim>();

		internal static readonly CountdownEvent countdownEvent = new CountdownEvent(0);

		internal static Action<int>? action_1;

		internal static Exception? exception;

		public static void smethod_3305(int P_0, Action<int> P_1)
		{
			if (P_0 <= 1 || !Monitor.TryEnter(@object))
			{
				for (int i = 0; i < P_0; i++)
				{
					P_1(i);
				}
				return;
			}
			try
			{
				smethod_3306(P_0 - 1);
				int num = Math.Min(P_0 - 1, array.Length);
				action_1 = P_1;
				exception = null;
				countdownEvent.Reset(num);
				for (int j = 0; j < num; j++)
				{
					array[j].Set();
				}
				P_1(0);
				for (int k = num + 1; k < P_0; k++)
				{
					P_1(k);
				}
				countdownEvent.Wait();
				action_1 = null;
				Exception ex = exception;
				if (ex != null)
				{
					ExceptionDispatchInfo.Capture(ex).Throw();
				}
			}
			finally
			{
				Monitor.Exit(@object);
			}
		}

		internal static void smethod_3306(int P_0)
		{
			if (Class687.array.Length >= P_0)
			{
				return;
			}
			ManualResetEventSlim[] array = new ManualResetEventSlim[P_0];
			Array.Copy(Class687.array, array, Class687.array.Length);
			for (int i = Class687.array.Length; i < P_0; i++)
			{
				int @int = i;
				ManualResetEventSlim manualResetEventSlim = (array[i] = new ManualResetEventSlim(initialState: false));
				Thread obj = new Thread((ThreadStart)delegate
				{
					smethod_3307(@int, manualResetEventSlim);
				})
				{
					IsBackground = true
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3717());
				defaultInterpolatedStringHandler.AppendFormatted(@int + 1);
				obj.Name = defaultInterpolatedStringHandler.ToStringAndClear();
				obj.Start();
			}
			Class687.array = array;
		}

		internal static void smethod_3307(int P_0, ManualResetEventSlim P_1)
		{
			while (true)
			{
				P_1.Wait();
				P_1.Reset();
				try
				{
					action_1?.Invoke(P_0 + 1);
				}
				catch (Exception ex)
				{
					exception = ex;
				}
				finally
				{
					countdownEvent.Signal();
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class689
	{
		public List<Struct294>[] array;

		public Class686[] array_0;

		public List<Struct316> list_1;

		public int @int;

		public int int_0;

		public Struct319 struct319;

		public Func<Vector3, bool> func_2;

		internal void method_1794(int P_0)
		{
			array[P_0].Clear();
			array_0[P_0].method_1790();
			smethod_3283(list_1, P_0 * @int, Math.Min(int_0, (P_0 + 1) * @int), in struct319, func_2, array[P_0], array_0[P_0]);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct320
	{
		public Vector2 vector2;
	}

	[CompilerGenerated]
	internal sealed class Class690
	{
		public Struct315 struct315;

		internal void method_1795(Class678.Class679 P_0)
		{
			smethod_3296(P_0, in struct315);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct321
	{
		public Vector3 vector3;

		public float @float;
	}

	internal static readonly Vector3 vector3 = Vector3.Normalize(new Vector3(0.35f, 1f, 0.25f));

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static Vector3 vector3_0;

	internal static double @double = -1.0;

	internal static int @int = -1;

	internal const double double_0 = 0.12;

	internal const float @float = 3.5f;

	internal static float float_0 = float.NaN;

	internal static double double_1 = -1.0;

	internal const float float_1 = 0.4f;

	internal static Vector3 vector3_1;

	internal static bool @bool;

	internal static float float_2;

	internal static float float_3;

	internal static double double_2 = -1.0;

	internal static double double_3 = -1.0;

	internal static double double_4 = -1.0;

	internal static double double_5 = -1.0;

	internal static float float_4;

	internal static int int_0;

	internal static double double_6 = -1.0;

	internal static readonly float[] array = new float[3] { 0f, 0.3f, 1.22f };

	internal static nint nint;

	internal static nint nint_0;

	internal static long @long;

	public static volatile float float_5;

	internal const float float_6 = 84f;

	internal static Vector3 vector3_2 = new Vector3(float.NaN);

	internal static Vector3 vector3_3 = new Vector3(float.NaN);

	internal static Vector2 vector2 = new Vector2(float.NaN);

	internal static float float_7;

	internal static bool bool_0;

	internal static int int_1 = -1;

	internal static double double_7;

	internal const double double_8 = 0.02;

	internal const double double_9 = 0.4;

	internal static bool bool_1;

	internal static double double_10 = double.NegativeInfinity;

	internal static bool bool_2;

	internal const float float_8 = 0.08f;

	internal static readonly Stopwatch stopwatch_0 = Stopwatch.StartNew();

	internal static double double_11 = -1.0;

	internal static double double_12;

	internal static double double_13;

	internal static double double_14;

	internal static double double_15;

	internal static double double_16 = -1.0;

	internal static readonly Stopwatch stopwatch_1 = Stopwatch.StartNew();

	internal static float float_9 = float.NaN;

	internal static float float_10 = float.NaN;

	internal const double double_17 = 0.05;

	internal static double double_18 = double.NaN;

	internal static Vector3 vector3_4;

	internal static Vector3 vector3_5;

	internal static double double_19 = double.NaN;

	internal static double double_20 = double.NaN;

	internal static double double_21 = 1.0 / 144.0;

	[ThreadStatic]
	internal static Struct315? nullable_1;

	internal static double double_22 = double.NaN;

	internal static double double_23;

	internal static float float_11 = float.NaN;

	internal static double double_24;

	internal const double double_25 = 0.1;

	[CompilerGenerated]
	internal static bool bool_3 = false;

	internal static long long_0;

	internal const float float_12 = 0.995f;

	internal const float float_13 = 95f;

	[ThreadStatic]
	internal static Class686? class686;

	[ThreadStatic]
	internal static ulong[]? array_0;

	internal const int int_2 = 3000;

	internal static readonly int int_3 = Math.Clamp(Environment.ProcessorCount / 2, 1, 4);

	[ThreadStatic]
	internal static List<Struct294>[]? array_1;

	[ThreadStatic]
	internal static Class686[]? array_2;

	internal const float float_14 = 0.05f;

	internal const float float_15 = 3f;

	internal const float float_16 = 1.6f;

	internal const int int_4 = 10;

	internal static readonly Vector2[] array_3 = smethod_3288(10);

	internal const float float_17 = 0.45f;

	internal const float float_18 = 0.6f;

	internal static readonly List<Struct294> list_1 = new List<Struct294>(2048);

	internal static readonly List<Struct295> list_1_0 = new List<Struct295>(384);

	internal static bool smethod_3250(float P_0, double P_1)
	{
		if (P_0 != float_0)
		{
			float_0 = P_0;
			double_1 = P_1;
		}
		if (!(P_1 - double_1 > 0.15))
		{
			return P_1 < double_5;
		}
		return true;
	}

	internal static void smethod_3251(Vector3 P_0, double P_1)
	{
		if (P_1 - double_2 > 0.3)
		{
			float_2 = StringHelper.smethod_3159();
		}
		double_2 = P_1;
		float num = StringHelper.smethod_3159();
		if (Math.Abs(num - float_4) > 0.001f)
		{
			int_0 = Math.Sign(num - float_4);
			double_6 = P_1 + 0.15;
		}
		float_4 = default!;
		if (@bool && P_0 != vector3_1)
		{
			float num2 = P_0.Y - vector3_1.Y;
			float num3 = Math.Abs(num2);
			float num4 = MathF.Sqrt((P_0.X - vector3_1.X) * (P_0.X - vector3_1.X) + (P_0.Z - vector3_1.Z) * (P_0.Z - vector3_1.Z));
			bool num5 = (P_1 - double_3 > 0.08 || Math.Abs(float_3) < 0.1f) && Class661.smethod_3133();
			float num6 = float_2 - num2;
			if (num5 && num4 < 0.3f && num3 > 0.1f && num3 < 1.4f && num6 > -0.06f && num6 < 1.35f)
			{
				float_2 = Math.Max(0f, num6);
				double_4 = P_1;
				double_5 = P_1 + 0.3;
			}
			else if (Class661.smethod_3133() && P_1 < double_6 && num3 < 1.4f && num4 < 0.3f && num2 > 0f == int_0 < 0)
			{
				float num7 = StringHelper.smethod_3159();
				float val = ((int_0 > 0) ? smethod_3252(num7) : smethod_3253(num7));
				float min = Math.Min(float_2, val);
				float max = Math.Max(float_2, val);
				float_2 = Math.Clamp(num6, min, max);
				double_4 = P_1;
				double_5 = P_1 + 0.3;
			}
			float_3 = num2;
			double_3 = P_1;
		}
		vector3_1 = P_0;
		@bool = true;
		if (P_1 - double_4 > 0.8)
		{
			float num8 = StringHelper.smethod_3159();
			float num9 = smethod_3254(num8);
			if (Math.Abs(num8 - num9) < 0.03f && Math.Abs(num9 - float_2) > 0.1f)
			{
				float_2 = num9;
				double_4 = P_1;
				double_5 = P_1 + 0.3;
			}
		}
		StringHelper.smethod_3158(float_2);
	}

	internal static float smethod_3252(float P_0)
	{
		float[] array = RenderHelper.array;
		foreach (float num in array)
		{
			if (num >= P_0 - 0.005f)
			{
				return num;
			}
		}
		return RenderHelper.array[^1];
	}

	internal static float smethod_3253(float P_0)
	{
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num] <= P_0 + 0.005f)
			{
				return array[num];
			}
		}
		return array[0];
	}

	internal static float smethod_3254(float P_0)
	{
		float num = RenderHelper.array[0];
		float[] array = RenderHelper.array;
		foreach (float num2 in array)
		{
			if (Math.Abs(num2 - P_0) < Math.Abs(num - P_0))
			{
				num = num2;
			}
		}
		return num;
	}

	[SpecialName]
	public static float smethod_3255()
	{
		if (!float.IsFinite(float_10))
		{
			return 0f;
		}
		return float_10;
	}

	internal static float smethod_3256(float P_0, double P_1)
	{
		float num = smethod_3257(P_1);
		if (float.IsFinite(num))
		{
			float_5 = AimCalculator.smethod_4269(P_0 - num);
		}
		return num;
	}

	internal static float smethod_3257(double P_0)
	{
		nint num = Class953.sproperty_16.method_2350();
		if (num == IntPtr.Zero)
		{
			return float.NaN;
		}
		if (num != nint || nint_0 == IntPtr.Zero)
		{
			long tickCount = Environment.TickCount64;
			if (num == nint && tickCount < @long)
			{
				return float.NaN;
			}
			bool flag = nint == IntPtr.Zero;
			nint = default!;
			@long = tickCount + 2000;
			nint_0 = Class99.smethod_133(num, StringDecryptor.Decode_1645(), 8, flag);
			if (!flag)
			{
				_ = nint_0;
				_ = IntPtr.Zero;
			}
			if (nint_0 == IntPtr.Zero)
			{
				return float.NaN;
			}
		}
		byte[] array = ClientCore.smethod_160(nint_0, 8);
		if (array == null)
		{
			return float.NaN;
		}
		float num2 = BitConverter.ToSingle(array, 0);
		float num3 = BitConverter.ToSingle(array, 4);
		if (!float.IsFinite(num2) || !float.IsFinite(num3) || Math.Abs(num2) > 100000f || Math.Abs(num3) > 100000f)
		{
			return float.NaN;
		}
		return AimCalculator.smethod_4269(num3 + AimCalculator.smethod_4269(num2 - num3) * (float)smethod_3266(P_0));
	}

	internal static float smethod_3258(in Struct315 f, float P_1)
	{
		float num = f.@float - P_1;
		if (!float.IsFinite(f.float_2))
		{
			return num;
		}
		if (smethod_3259(P_1))
		{
			return f.float_2;
		}
		if (StringHelper.smethod_3156() < 0.05f && Math.Abs(AimCalculator.smethod_4269(f.float_2 - num)) > 45f)
		{
			return num;
		}
		return f.float_2;
	}

	internal static bool smethod_3259(float P_0)
	{
		if (Math.Abs(P_0) >= 84f && StringHelper.smethod_3156() < 0.05f)
		{
			return StringHelper.smethod_3162() < 0.05f;
		}
		return false;
	}

	internal static bool smethod_3260(int P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector3 P_5, double P_6, out Vector3 P_7)
	{
		bool flag = Class726.smethod_3517();
		if (P_0 == 0 && !flag)
		{
			P_7 = P_1;
			return true;
		}
		double totalSeconds = stopwatch_1.Elapsed.TotalSeconds;
		if (P_5 != vector3_2 || P_4 != vector3_3)
		{
			vector3_2 = P_5;
			vector3_3 = P_4;
			smethod_3264(totalSeconds);
		}
		bool num = (P_4 - P_5).LengthSquared() < 1E-08f;
		bool flag2 = Math.Abs(P_4.Y - P_5.Y) < 0.0001f;
		Vector3 vector = (P_7 = (num ? P_4 : Vector3.Lerp(P_5, P_4, (float)smethod_3266(P_6))));
		if (flag)
		{
			return true;
		}
		Vector2 vector2 = new Vector2(P_2.X, P_2.Z);
		Vector2 vector3 = new Vector2(P_3.X, P_3.Z);
		float num2 = vector2.LengthSquared();
		float num3 = vector3.LengthSquared();
		bool flag3 = num3 < 0.25f;
		ulong? num4 = StringHelper.smethod_3167();
		int num5;
		if (num4.HasValue)
		{
			ulong valueOrDefault = num4.GetValueOrDefault();
			num5 = (((valueOrDefault & 2) != 0) ? 1 : 0);
		}
		else
		{
			num5 = 0;
		}
		bool flag4 = (byte)num5 != 0;
		if (flag4 != bool_1)
		{
			bool_1 = flag4;
			double_10 = totalSeconds;
		}
		bool_2 = false;
		if (!flag4 && totalSeconds - double_10 >= 0.4 && !StringHelper.smethod_3163() && StringHelper.smethod_3156() <= 0.05f && smethod_3261(P_1, P_3, P_4, P_5, vector, P_0, out P_7, out var y))
		{
			bool_2 = true;
			RenderHelper.vector2 = new Vector2(0f, y);
			float_7 = 0f;
			bool_0 = true;
			int_1 = P_0;
			double_7 = totalSeconds;
			return true;
		}
		P_7 = vector;
		if (num2 < 0.5f || (flag3 && (!bool_0 || !float.IsFinite(RenderHelper.vector2.X))) || StringHelper.smethod_3163() || StringHelper.smethod_3156() > 0.05f)
		{
			int_1 = -1;
			if (StringHelper.smethod_3163() || StringHelper.smethod_3156() > 0.05f)
			{
				bool_0 = false;
			}
			return true;
		}
		bool num6 = P_4.X == P_5.X && P_4.Z == P_5.Z;
		Vector2 value = new Vector2(P_1.X - vector.X, P_1.Z - vector.Z);
		float num7 = Vector2.Dot(value, vector2) / num2;
		float y2 = (flag3 ? (Vector3.Dot(P_1 - vector - new Vector3(vector2.X * num7, float_7, vector2.Y * num7), P_3) / Math.Max(0.0001f, P_3.LengthSquared())) : (Vector2.Dot(value, vector3) / num3));
		Vector2 vector4 = new Vector2(num7, y2);
		bool flag5 = num6 || P_0 != int_1 || !float.IsFinite(RenderHelper.vector2.X) || (vector4 - RenderHelper.vector2).Length() > 0.3f;
		double num8 = Math.Max(0.0, totalSeconds - double_7);
		if (flag5)
		{
			RenderHelper.vector2 = vector4;
		}
		int_1 = P_0;
		double_7 = totalSeconds;
		float num9 = P_1.Y - vector.Y - RenderHelper.vector2.Y * P_3.Y;
		bool flag6 = totalSeconds - double_10 < 0.4;
		if (flag2 || flag5 || !bool_0 || !float.IsFinite(float_7) || Math.Abs(num9 - float_7) > 0.6f)
		{
			float_7 = num9;
		}
		else if (flag6)
		{
			float_7 += (num9 - float_7) * (float)(1.0 - Math.Exp((0.0 - num8) / 0.02));
		}
		bool_0 = true;
		Vector2 vector5 = new Vector2(P_1.X, P_1.Z) - vector2 * RenderHelper.vector2.X - vector3 * RenderHelper.vector2.Y;
		P_7.X = vector5.X;
		P_7.Z = vector5.Y;
		P_7.Y = (flag2 ? vector.Y : (P_1.Y - RenderHelper.vector2.Y * P_3.Y - float_7));
		return true;
	}

	internal static bool smethod_3261(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, int P_5, out Vector3 P_6, out float P_7)
	{
		Struct321 @struct = default(Struct321);
		@struct.vector3 = P_1;
		P_6 = P_4;
		P_7 = 0f;
		@struct.@float = @struct.vector3.LengthSquared();
		if (!(@struct.@float > 0.5f))
		{
			return false;
		}
		Vector3 vector = P_2 - P_3;
		Vector3 vector2 = smethod_3300(P_3 - P_0, ref @struct);
		Vector3 vector3 = smethod_3300(vector, ref @struct);
		float num = vector3.LengthSquared();
		float num2 = ((num > 1E-08f) ? Math.Clamp((0f - Vector3.Dot(vector2, vector3)) / num, -1f, 1f) : 1f);
		if (!((vector2 + vector3 * num2).Length() <= 0.08f))
		{
			return false;
		}
		bool flag = vector.LengthSquared() < 1E-08f;
		bool flag2 = flag || num > 0.0025f;
		P_7 = Vector3.Dot(P_0 - ((flag2 && !flag) ? (P_3 + vector * num2) : P_4), @struct.vector3) / @struct.@float;
		if (!flag2 && P_5 == int_1 && Math.Abs(P_7 - RenderHelper.vector2.Y) <= 0.3f)
		{
			P_7 = RenderHelper.vector2.Y;
		}
		P_6 = P_0 - @struct.vector3 * P_7;
		return true;
	}

	internal static void smethod_3262(int P_0, double P_1, double P_2, double P_3, ref double P_4, ref double P_5, ref double P_6, ref double P_7, ref double P_8, ref double P_9)
	{
		double num = P_7;
		double num2 = P_8 + 1.62;
		double num3 = P_9;
		if (!ClientCore.smethod_504(ref P_4, ref P_5, ref P_6))
		{
			return;
		}
		double num4 = P_4;
		double num5 = P_5;
		double num6 = P_6;
		if (P_0 == 1 || P_0 == 2)
		{
			Vector3 vector = Vector3.Normalize(new Vector3((float)P_1, (float)P_2, (float)P_3));
			Vector3 value = Vector3.Cross(vector, Vector3.UnitY);
			value = ((value.LengthSquared() < 1E-06f) ? Vector3.UnitX : Vector3.Normalize(value));
			Vector3 vector2 = Vector3.Cross(value, vector);
			double totalSeconds = stopwatch.Elapsed.TotalSeconds;
			Vector3 vector3 = new Vector3((float)num, (float)num2, (float)num3);
			smethod_3251(vector3, totalSeconds);
			Vector3 vector4 = new Vector3((float)P_4, (float)P_5, (float)P_6) - vector3;
			Vector3 vector5 = new Vector3(Vector3.Dot(vector4, value), Vector3.Dot(vector4, vector2), Vector3.Dot(vector4, vector));
			double num7 = totalSeconds - @double;
			if (@double < 0.0 || P_0 != @int || num7 > 0.5 || totalSeconds < double_5 || Vector3.Distance(vector5, vector3_0) > 0.4f)
			{
				vector3_0 = vector5;
			}
			else if (num7 > 0.0)
			{
				float num8 = (float)(1.0 - Math.Exp((0.0 - num7) / 0.12));
				vector3_0 += (vector5 - vector3_0) * num8;
				if (Math.Abs(vector5.Z) < 3.5f && Math.Abs(float_3) < 0.2f)
				{
					vector3_0.Z = vector5.Z;
				}
			}
			@double = totalSeconds;
			@int = P_0;
			Vector3 vector6 = value * vector3_0.X + vector2 * vector3_0.Y + vector * vector3_0.Z;
			num4 = P_4 - (double)vector6.X;
			num5 = P_5 - (double)vector6.Y;
			num6 = P_6 - (double)vector6.Z;
			if (smethod_3250(vector3.Y, totalSeconds))
			{
				num5 = num2;
			}
		}
		else
		{
			@int = P_0;
			StringHelper.smethod_3158(null);
		}
		P_7 = num4;
		P_8 = num5 - 1.62;
		P_9 = num6;
	}

	internal static void smethod_3263(double P_0, double P_1, float P_2, float P_3)
	{
		double totalSeconds = stopwatch_0.Elapsed.TotalSeconds;
		double num = totalSeconds - double_11;
		if (double_11 < 0.0 || num > 0.5)
		{
			double_11 = totalSeconds;
			double_12 = P_0;
			double_13 = P_1;
			double_14 = (double_15 = 0.0);
		}
		else if (num >= 0.01)
		{
			double num2 = (P_0 - double_12) / num;
			double num3 = (P_1 - double_13) / num;
			double_11 = totalSeconds;
			double_12 = P_0;
			double_13 = P_1;
			if (Math.Abs(num2) > 100.0 || Math.Abs(num3) > 100.0)
			{
				num2 = (num3 = 0.0);
			}
			double num4 = Math.Min(1.0, num * 10.0);
			double_14 += (num2 - double_14) * num4;
			double_15 += (num3 - double_15) * num4;
		}
		bool num5 = StringHelper.smethod_3163();
		if (!num5)
		{
			double_16 = -1.0;
		}
		else if (double_16 < 0.0)
		{
			double_16 = totalSeconds;
		}
		double num6 = (num5 ? ((totalSeconds - double_16) / 0.05 + 1.5) : 0.0);
		float num7 = (float)Math.Min(1.0, num6 * num6 / 100.0);
		float num8 = Math.Clamp(90f + P_3, 0f, 180f) * num7;
		float num9 = 0f;
		float num10 = 0f;
		double num11 = Math.Sqrt(double_14 * double_14 + double_15 * double_15);
		if (num5 && num11 > 6.0)
		{
			float num12 = (float)(Math.Atan2(0.0 - double_14, double_15) * (180.0 / Math.PI));
			num9 = AimCalculator.smethod_4269(P_2 - num12);
			num10 = (float)Math.Min(1.0, (num11 - 6.0) / 6.0);
		}
		StringHelper.smethod_3160(num5 ? 1f : 0f, num8, num9, num10);
	}

	internal static void smethod_3264(double P_0)
	{
		double num = P_0 - double_21 * 0.5;
		if (double.IsNaN(double_18) || num - double_18 > 0.020000000000000004)
		{
			double_18 = default!;
		}
	}

	internal static bool smethod_3265(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, int P_4)
	{
		if (!Class726.smethod_3517())
		{
			ClientCore.Class104.smethod_1158(P_0, P_1, P_2, P_3, P_4 == 0);
		}
		return true;
	}

	internal static double smethod_3266(double P_0)
	{
		if (!ClientCore.Class104.smethod_1153())
		{
			if (!double.IsNaN(double_18))
			{
				return Math.Clamp((P_0 - double_18) / 0.05, 0.0, 1.0);
			}
			return 1.0;
		}
		return ClientCore.Class104.smethod_1159(Math.Clamp(stopwatch_1.Elapsed.TotalSeconds - P_0, 0.0, 0.05));
	}

	internal static double smethod_3267(bool P_0, Vector3 P_1, Vector3 P_2)
	{
		double totalSeconds = stopwatch_1.Elapsed.TotalSeconds;
		double num = totalSeconds - double_20;
		if (double.IsNaN(double_20) || num >= 0.002)
		{
			if (num < 0.05)
			{
				double_21 += (num - double_21) * 0.05;
			}
			double_20 = totalSeconds;
		}
		if (!P_0)
		{
			return totalSeconds;
		}
		if (P_1 != vector3_4 || P_2 != vector3_5)
		{
			vector3_4 = P_1;
			vector3_5 = P_2;
			double_19 = totalSeconds - Math.Min(double_21 * 0.5, 0.008);
		}
		if (!double.IsNaN(double_19) && !(totalSeconds - double_19 > 0.05))
		{
			return double_19;
		}
		return totalSeconds;
	}

	internal static float smethod_3268(float P_0, double P_1)
	{
		nint num = ClientCore.smethod_695();
		byte[] array = ((num == IntPtr.Zero) ? null : ClientCore.smethod_160(num, 16));
		if (array == null)
		{
			return P_0;
		}
		float num2 = BitConverter.ToSingle(array, 4);
		float num3 = BitConverter.ToSingle(array, 12);
		if (!float.IsFinite(num2) || !float.IsFinite(num3))
		{
			return P_0;
		}
		double totalSeconds = stopwatch_1.Elapsed.TotalSeconds;
		if (num3 != float_9)
		{
			float_9 = num3;
			smethod_3264(totalSeconds);
			ClientCore.Class104.smethod_1154(true);
		}
		double num4 = smethod_3266(P_1);
		float num5 = BitConverter.ToSingle(array, 0);
		float num6 = BitConverter.ToSingle(array, 8);
		float_10 = ((float.IsFinite(num5) && float.IsFinite(num6)) ? (num6 + (num5 - num6) * (float)num4) : float.NaN);
		return AimCalculator.smethod_4269(num3 + AimCalculator.smethod_4269(num2 - num3) * (float)num4);
	}

	public static bool smethod_3269(out Struct315 P_0)
	{
		Struct315? @struct = nullable_1;
		if (@struct.HasValue)
		{
			Struct315 valueOrDefault = @struct.GetValueOrDefault();
			P_0 = valueOrDefault;
			return true;
		}
		P_0 = default(Struct315);
		if (!WindowManager.sproperty_12.method_2244())
		{
			return false;
		}
		if (GuiOverlayManager.Instance.OverlayShown)
		{
			return false;
		}
		if (ThreadWorker.sproperty_11.method_2210())
		{
			return false;
		}
		int num = ClientCore.smethod_823();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return false;
		}
		(float, float)? tuple2 = ClientCore.smethod_691();
		if (!tuple2.HasValue)
		{
			return false;
		}
		(float Yaw, float Pitch) tuple3 = Class940.smethod_4495(tuple2.Value.Item1, tuple2.Value.Item2);
		float item = tuple3.Yaw;
		float item2 = tuple3.Pitch;
		(float, float)? tuple4 = ((Class733.smethod_3538() || Class726.smethod_3517() || ClientCore.bool_47) ? ClientCore.smethod_692() : (((float, float)?)null));
		float num2 = tuple4?.Item1 ?? item;
		float num3 = tuple4?.Item2 ?? item2;
		double num4 = 1.62;
		double num5 = tuple.Value.Item1;
		double num6 = (double)tuple.Value.Item2 - num4;
		double num7 = tuple.Value.Item3;
		double num8 = num5;
		double num9 = num6 + 1.62;
		double num10 = num7;
		double num11 = num8;
		double num12 = num9;
		double num13 = num10;
		float num14 = item;
		float num15 = item2;
		double num16 = (double)item * (Math.PI / 180.0);
		double num17 = (double)item2 * (Math.PI / 180.0);
		double num18 = (0.0 - Math.Sin(num16)) * Math.Cos(num17);
		double num19 = 0.0 - Math.Sin(num17);
		double num20 = Math.Cos(num16) * Math.Cos(num17);
		double num21 = 4.0;
		switch (num)
		{
		case 1:
			if (0.0 - num19 < 0.0)
			{
				double val2 = 1.32 / Math.Abs(0.0 - num19);
				num21 = Math.Min(4.0, Math.Max(0.6, val2));
			}
			num11 = num8 - num18 * num21;
			num12 = num9 - num19 * num21;
			num13 = num10 - num20 * num21;
			break;
		case 2:
			if (num19 < 0.0)
			{
				double val = 1.32 / Math.Abs(num19);
				num21 = Math.Min(4.0, Math.Max(0.6, val));
			}
			num11 = num8 + num18 * num21;
			num12 = num9 + num19 * num21;
			num13 = num10 + num20 * num21;
			for (num14 = item + 180f; num14 > 180f; num14 -= 360f)
			{
			}
			for (; num14 < -180f; num14 += 360f)
			{
			}
			num15 = 0f - item2;
			break;
		}
		double num22 = (double)num14 * (Math.PI / 180.0);
		double num23 = (double)num15 * (Math.PI / 180.0);
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		Vector3 vector4;
		bool flag = Class940.smethod_4497(new Vector3((float)((0.0 - Math.Sin(num22)) * Math.Cos(num23)), (float)(0.0 - Math.Sin(num23)), (float)(Math.Cos(num22) * Math.Cos(num23))), out vector, out vector2, out vector3, out vector4);
		if (flag && num != 0)
		{
			Vector3 obj = ((num == 2) ? (-vector3) : vector3);
			num18 = obj.X;
			num19 = obj.Y;
			num20 = obj.Z;
		}
		double num24 = smethod_3267(flag, vector4, vector3);
		double num25 = num6;
		double num26 = double.NaN;
		if (flag && Class661.smethod_3135(out var vector5, out var vector6, out var num27) && smethod_3265(vector4, vector5, vector6, vector3, num) && smethod_3260(num, vector4, vector, vector3, vector5, vector6, num24, out var vector7))
		{
			num11 = vector4.X;
			num12 = vector4.Y;
			num13 = vector4.Z;
			num5 = vector7.X;
			num6 = (double)vector7.Y - 1.62;
			num7 = vector7.Z;
			num26 = vector7.Y - (vector5.Y - num27);
		}
		else if (Class726.smethod_3517())
		{
			ClientCore.smethod_504(ref num11, ref num12, ref num13);
		}
		else
		{
			smethod_3262(num, num18, num19, num20, ref num11, ref num12, ref num13, ref num5, ref num6, ref num7);
		}
		float num28 = smethod_3268(num2, num24);
		StringHelper.smethod_3150(AimCalculator.smethod_4269(num2 - num28));
		smethod_3263(num5, num7, num28, float.IsNaN(float_10) ? num3 : float_10);
		(int, int, int, int)? tuple5 = WindowManager.sproperty_12.method_2245();
		if (!tuple5.HasValue)
		{
			return false;
		}
		(uint DpiX, uint DpiY) tuple6 = WindowManager.sproperty_12.method_2252();
		double num29 = (double)tuple6.DpiX / 96.0;
		double num30 = (double)tuple6.DpiY / 96.0;
		double num31 = (double.IsNaN(num26) ? smethod_3271(tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3, num25, num6) : num26);
		P_0 = new Struct315
		{
			@int = num,
			@bool = flag,
			vector3 = vector,
			vector3_0 = vector2,
			vector3_1 = vector3,
			vector3_2 = vector4,
			@float = num2,
			float_1 = num28,
			float_2 = smethod_3256(num28, num24),
			float_3 = float_10,
			@double = num31,
			float_0 = num3,
			double_0 = num11,
			double_1 = num12,
			double_2 = num13,
			float_4 = num14,
			float_5 = num15,
			double_3 = num5,
			double_4 = num6,
			double_5 = num7,
			float_6 = (ClientCore.smethod_507() ?? 110f),
			double_6 = (double)tuple5.Value.Item3 / num29,
			double_7 = (double)tuple5.Value.Item4 / num30
		};
		return true;
	}

	internal static bool smethod_3270(float P_0)
	{
		return Math.Abs(Math.Abs(P_0 - float_11) - 0.3f) < 0.02f;
	}

	internal static double smethod_3271(float P_0, float P_1, float P_2, double P_3, double P_4)
	{
		float? num = Class661.smethod_3136(P_0, (float)(P_3 + 1.62), P_2);
		double? num2 = Class661.smethod_3131();
		int num3;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			num3 = ((valueOrDefault > 1.5f) ? 1 : 0);
			if (num3 != 0)
			{
				float num4 = StringHelper.smethod_3157();
				if (StringHelper.smethod_3159() > 0.5f)
				{
					num = 1.62f - StringHelper.smethod_3159();
				}
				else if (num4 > 0.2f && num4 < 0.4f)
				{
					num = 1.62f - num4;
				}
			}
		}
		else
		{
			num3 = 0;
		}
		double totalSeconds = stopwatch_1.Elapsed.TotalSeconds;
		if (Math.Abs(P_1 - float_11) > 0.35f || ((double)Math.Abs(P_1 - float_11) > 0.0001 && !smethod_3270(P_1)))
		{
			double_24 = totalSeconds;
		}
		float_11 = P_1;
		double num5 = ((num3 != 0 && totalSeconds - double_24 >= 0.1) ? P_3 : P_4);
		double num6;
		if (num.HasValue)
		{
			float valueOrDefault2 = num.GetValueOrDefault();
			num6 = num5 + 1.62 - (double)valueOrDefault2;
		}
		else if (num2.HasValue)
		{
			double valueOrDefault3 = num2.GetValueOrDefault();
			num6 = valueOrDefault3 + (P_4 - P_3);
		}
		else
		{
			num6 = double.NaN;
		}
		double num7 = num6;
		if (smethod_3272())
		{
			smethod_3274(P_1, P_3, P_4, num2, num, num7);
		}
		if (num2.HasValue)
		{
			double valueOrDefault4 = num2.GetValueOrDefault();
			double totalSeconds2 = stopwatch_1.Elapsed.TotalSeconds;
			if (double.IsNaN(double_22) || Math.Abs(valueOrDefault4 - double_22) > 0.0001)
			{
				double_22 = valueOrDefault4;
				double_23 = totalSeconds2;
			}
			if (!(totalSeconds2 - double_23 >= 0.1) || !Class661.smethod_3133() || (!double.IsNaN(num7) && !(Math.Abs(valueOrDefault4 - num7) < 0.6)))
			{
				return num7;
			}
			return valueOrDefault4;
		}
		return num7;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3272()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3273(bool P_0)
	{
		bool_3 = P_0;
	}

	internal static void smethod_3274(float P_0, double P_1, double P_2, double? P_3, float? P_4, double P_5)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_0 >= 250 && (!(StringHelper.smethod_3156() < 0.05f) || !(StringHelper.smethod_3157() < 0.5f)))
		{
			long_0 = tickCount;
		}
	}

	public static float smethod_3275(in Struct317 proj, Vector3 P_1, float P_2)
	{
		float num = Vector3.Dot(P_1 - proj.vector3, proj.vector3_2);
		if (num <= 0.1f)
		{
			return P_2;
		}
		return Math.Clamp(P_2 * (proj.method_1783() / num) / 95f, 0.3f, 120f);
	}

	public static (double Sx, double Sy)? smethod_3276(in Struct315 f, Vector3 P_1)
	{
		if (!f.@bool)
		{
			return AimCalculator.smethod_4277(P_1.X, P_1.Y, P_1.Z, f.double_0, f.double_1, f.double_2, f.float_4, f.float_5, f.float_6, (int)f.double_6, (int)f.double_7, f.method_1782());
		}
		Vector3 vector = P_1 - f.vector3_2;
		double num = Vector3.Dot(vector, f.vector3);
		double num2 = Vector3.Dot(vector, f.vector3_0);
		double num3 = Vector3.Dot(vector, f.vector3_1);
		if (num3 <= 0.03)
		{
			return null;
		}
		double num4 = f.double_7 * 0.5 / Math.Tan((double)f.float_6 * (Math.PI / 360.0));
		double num5 = f.double_6 * 0.5 - num / num3 * num4 * f.method_1782();
		double num6 = f.double_7 * 0.5 - num2 / num3 * num4;
		if (!double.IsFinite(num5) || !double.IsFinite(num6))
		{
			return null;
		}
		return (num5, num6);
	}

	internal static void smethod_3277(Class686 P_0, List<Struct294> P_1)
	{
		int count = P_0.list_1.Count;
		if (count != 0)
		{
			ulong[] array = array_0;
			if (array == null || array.Length < count)
			{
				array = (array_0 = new ulong[Math.Max(1024, count * 2)]);
			}
			Span<float> span = CollectionsMarshal.AsSpan(P_0.list_1_0);
			for (int i = 0; i < count; i++)
			{
				array[i] = ((ulong)(~BitConverter.SingleToUInt32Bits(span[i])) << 32) | (uint)i;
			}
			Array.Sort(array, 0, count);
			Span<Struct294> span2 = CollectionsMarshal.AsSpan(P_0.list_1);
			int count2 = P_1.Count;
			CollectionsMarshal.SetCount(P_1, count2 + count);
			Span<Struct294> span3 = CollectionsMarshal.AsSpan(P_1);
			int num = count2;
			Span<Struct294> span4 = span3.Slice(num, span3.Length - num);
			for (int j = 0; j < count; j++)
			{
				span4[j] = span2[(int)array[j]];
			}
		}
	}

	public static void smethod_3278(List<Struct316> P_0, in Struct318 place, in Struct315 f, List<Struct294> P_3, Func<Vector3, bool>? occluded = null)
	{
		if (P_0.Count == 0)
		{
			return;
		}
		Struct319 view = new Struct319(in place, new Struct317(in f));
		if (view.@bool)
		{
			Class686 @class = class686 ?? (class686 = new Class686());
			@class.method_1790();
			if (P_0.Count >= 3000 && int_3 > 1)
			{
				smethod_3281(P_0, view, occluded, P_3, @class);
			}
			else
			{
				smethod_3283(P_0, 0, P_0.Count, in view, occluded, P_3, @class);
			}
			smethod_3277(@class, P_3);
		}
	}

	[SpecialName]
	internal static int smethod_3279()
	{
		return int_3;
	}

	internal static void smethod_3280(int P_0, Action<int> P_1)
	{
		Class687.smethod_3305(P_0, P_1);
	}

	internal static void smethod_3281(List<Struct316> P_0, Struct319 P_1, Func<Vector3, bool>? occluded, List<Struct294> P_3, Class686 P_4)
	{
		int num = int_3;
		List<Struct294>[] array = array_1 ?? (array_1 = smethod_3282<Struct294>(num));
		Class686[] array_0 = array_2;
		if (array_0 == null)
		{
			array_0 = new Class686[num];
			for (int i = 0; i < num; i++)
			{
				array_0[i] = new Class686();
			}
			array_2 = array_0;
		}
		int int_0 = P_0.Count;
		int @int = (int_0 + num - 1) / num;
		Class687.smethod_3305(num, delegate(int num3)
		{
			array[num3].Clear();
			array_0[num3].method_1790();
			smethod_3283(P_0, num3 * @int, Math.Min(int_0, (num3 + 1) * @int), in P_1, occluded, array[num3], array_0[num3]);
		});
		for (int num2 = 0; num2 < num; num2++)
		{
			P_3.AddRange(array[num2]);
			P_4.method_1792(array_0[num2]);
		}
	}

	internal static List<T>[] smethod_3282<T>(int P_0)
	{
		List<T>[] array = new List<T>[P_0];
		for (int i = 0; i < P_0; i++)
		{
			array[i] = new List<T>(2048);
		}
		return array;
	}

	internal static void smethod_3283(List<Struct316> P_0, int P_1, int P_2, in Struct319 view, Func<Vector3, bool>? occluded, List<Struct294> P_5, Class686 P_6)
	{
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		for (int i = P_1; i < P_2; i++)
		{
			smethod_3284(in span[i], in view, occluded, P_5, P_6);
		}
	}

	internal static void smethod_3284(in Struct316 tri, in Struct319 view, Func<Vector3, bool>? occluded, List<Struct294> P_3, Class686 P_4)
	{
		Vector3 vector = Vector3.Cross(tri.vector3_0 - tri.vector3, tri.vector3_1 - tri.vector3);
		if (!(vector.LengthSquared() >= view.float_0))
		{
			return;
		}
		Vector3 vector2 = (tri.vector3 + tri.vector3_0 + tri.vector3_1) / 3f;
		float num = view.@float;
		if (Vector3.Dot(vector, vector2 - tri.vector3_2) * num < 0f)
		{
			num = 0f - num;
		}
		if (!(Vector3.Dot(vector, vector2 - view.vector3) * num < 0f) || (occluded != null && !tri.@bool && occluded(view.struct318.method_1787(vector2))))
		{
			return;
		}
		Vector3 vector3 = Vector3.Transform(tri.vector3, view.matrix4x4);
		Vector3 vector4 = Vector3.Transform(tri.vector3_0, view.matrix4x4);
		Vector3 vector5 = Vector3.Transform(tri.vector3_1, view.matrix4x4);
		if (tri.bool_0)
		{
			smethod_3286(vector3, vector4, vector5, in view.struct317, P_3);
		}
		else
		{
			if (!view.struct317.method_1785(vector3, out var vector6) || !view.struct317.method_1785(vector4, out var vector7) || !view.struct317.method_1785(vector5, out var vector8))
			{
				return;
			}
			float num2 = 1f;
			Vector3 vector9 = default(Vector3);
			if (tri.bool_1)
			{
				num2 = smethod_3285((tri.vector3_3 != Vector3.Zero) ? tri.vector3_3 : (vector * num), in view, tri.@float);
				if (tri.vector3_4 != Vector3.Zero && num2 > 0.0001f)
				{
					float num3 = smethod_3285(tri.vector3_4, in view, tri.@float);
					float num4 = smethod_3285(tri.vector3_5, in view, tri.@float);
					float num5 = smethod_3285(tri.vector3_6, in view, tri.@float);
					if (tri.vector3_7 != Vector3.Zero)
					{
						num3 *= tri.vector3_7.X;
						num4 *= tri.vector3_7.Y;
						num5 *= tri.vector3_7.Z;
					}
					num2 = (num3 + num4 + num5) / 3f;
					vector9 = new Vector3(num3, num4, num5) / num2;
				}
			}
			Vector3 vector10 = new Vector3(vector3.Z, vector4.Z, vector5.Z);
			Struct294 item;
			if (tri.class691 != null)
			{
				item = new Struct294(vector6, vector7, vector8, new Vector4(0f, 0f, 0f, 1f - num2), tri.class691, tri.vector2, tri.vector2_0, tri.vector2_1);
				item.method_1674(vector9);
				item.method_1672(vector10);
				P_3.Add(item);
				return;
			}
			Vector4 vector11 = tri.vector4;
			item = new Struct294(vector6, vector7, vector8, new Vector4(vector11.X * num2, vector11.Y * num2, vector11.Z * num2, vector11.W));
			item.method_1674(vector9);
			item.method_1672(vector10);
			item.method_1678(tri.vector3_8 != Vector3.Zero);
			item.method_1680(tri.vector3_8);
			Struct294 poly = item;
			if (vector11.W >= 0.995f && !poly.method_1677())
			{
				P_3.Add(poly);
			}
			else
			{
				P_4.method_1791(((vector3 + vector4 + vector5) / 3f).LengthSquared(), in poly);
			}
		}
	}

	internal static float smethod_3285(Vector3 P_0, in Struct319 view, float P_2)
	{
		if (P_2 <= 0f)
		{
			P_2 = 0.46f;
		}
		float num = Vector3.Dot(P_0, view.vector3_0) / P_0.Length();
		return P_2 + (1f - P_2) * Math.Clamp(num * 0.6f + 0.4f, 0f, 1f);
	}

	internal static void smethod_3286(Vector3 P_0, Vector3 P_1, Vector3 P_2, in Struct317 proj, List<Struct294> P_4)
	{
		Span<Vector3> span = stackalloc Vector3[3] { P_0, P_1, P_2 };
		Span<Vector3> span2 = stackalloc Vector3[4];
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			Vector3 vector = span[i];
			Vector3 vector2 = span[(i + 1) % 3];
			if (vector.Z >= 0.05f)
			{
				span2[num++] = vector;
			}
			if (vector.Z >= 0.05f != vector2.Z >= 0.05f)
			{
				span2[num++] = vector + (vector2 - vector) * ((0.05f - vector.Z) / (vector2.Z - vector.Z));
			}
		}
		for (int j = 1; j + 1 < num; j++)
		{
			if (proj.method_1785(span2[0], out var vector3) && proj.method_1785(span2[j], out var vector4) && proj.method_1785(span2[j + 1], out var vector5))
			{
				Struct294 item = new Struct294(vector3, vector4, vector5, default(Vector4));
				item.method_1672(new Vector3(span2[0].Z, span2[j].Z, span2[j + 1].Z));
				item.method_1676(true);
				P_4.Add(item);
			}
		}
	}

	public static bool smethod_3287(List<Struct294> P_0, in Struct317 proj, Vector3 P_2, Vector3 P_3, Vector4 P_4, float P_5)
	{
		Vector3 vector = proj.method_1784(P_2);
		Vector3 vector2 = proj.method_1784(P_3);
		if (!proj.method_1785(vector, out var vector3) || !proj.method_1785(vector2, out var vector4))
		{
			return false;
		}
		float z = vector.Z;
		float z2 = vector2.Z;
		Vector2 vector5 = vector4 - vector3;
		float num = vector5.Length();
		vector5 = ((num > 0.001f) ? (vector5 / num) : Vector2.UnitX);
		float num2 = P_5 * 0.5f;
		Vector2 vector6 = vector5 * num2;
		Vector2 vector7 = new Vector2(0f - vector5.Y, vector5.X) * num2;
		if (P_5 < 3f)
		{
			Vector2 vector8 = vector3 - vector6 + vector7;
			Vector2 vector9 = vector3 - vector6 - vector7;
			Vector2 vector10 = vector4 + vector6 - vector7;
			Vector2 vector11 = vector4 + vector6 + vector7;
			Struct294 item = new Struct294(vector8, vector9, vector10, P_4);
			item.method_1672(new Vector3(z, z, z2));
			P_0.Add(item);
			item = new Struct294(vector8, vector10, vector11, P_4);
			item.method_1672(new Vector3(z, z2, z2));
			P_0.Add(item);
			return true;
		}
		Vector4 vector12 = P_4;
		vector12.W = MathF.Min(1f, P_4.W * 1.6f);
		Vector4 vector13 = vector12;
		if (num < num2)
		{
			Vector2 vector14 = (vector3 + vector4) * 0.5f;
			float num3 = (z + z2) * 0.5f;
			for (int i = 0; i < 10; i++)
			{
				Struct294 item = new Struct294(vector14, vector14 + array_3[i] * num2, vector14 + array_3[i + 1] * num2, vector13);
				item.method_1672(new Vector3(num3, num3, num3));
				item.method_1678(true);
				item.method_1680(new Vector3(1f, 0f, 0f));
				P_0.Add(item);
			}
			return true;
		}
		smethod_3289(P_0, vector3, vector4, vector4 + vector7, vector3 + vector7, vector13, z, z2);
		smethod_3289(P_0, vector3, vector4, vector4 - vector7, vector3 - vector7, vector13, z, z2);
		return true;
	}

	internal static Vector2[] smethod_3288(int P_0)
	{
		Vector2[] array = new Vector2[P_0 + 1];
		for (int i = 0; i <= P_0; i++)
		{
			array[i] = new Vector2(MathF.Cos((float)(i % P_0) * (MathF.PI * 2f) / (float)P_0), MathF.Sin((float)(i % P_0) * (MathF.PI * 2f) / (float)P_0));
		}
		return array;
	}

	internal static void smethod_3289(List<Struct294> P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3, Vector2 P_4, Vector4 P_5, float P_6, float P_7)
	{
		Struct294 item = new Struct294(P_1, P_2, P_3, P_5);
		item.method_1672(new Vector3(P_6, P_7, P_7));
		item.method_1678(true);
		item.method_1680(new Vector3(1f, 1f, 0f));
		P_0.Add(item);
		item = new Struct294(P_1, P_3, P_4, P_5);
		item.method_1672(new Vector3(P_6, P_7, P_6));
		item.method_1678(true);
		item.method_1680(new Vector3(1f, 0f, 0f));
		P_0.Add(item);
	}

	internal static System.Windows.Media.Color smethod_3290(Vector4 P_0)
	{
		return System.Windows.Media.Color.FromArgb((byte)Math.Clamp(P_0.W * 255f, 0f, 255f), (byte)Math.Clamp(P_0.X * 255f, 0f, 255f), (byte)Math.Clamp(P_0.Y * 255f, 0f, 255f), (byte)Math.Clamp(P_0.Z * 255f, 0f, 255f));
	}

	internal static Color4 smethod_3291(Vector4 P_0)
	{
		return new Color4(P_0.X, P_0.Y, P_0.Z, P_0.W);
	}

	internal static double smethod_3292()
	{
		(uint, uint) tuple = WindowManager.sproperty_12.method_2252();
		if (tuple.Item1 == 0)
		{
			return 1.0;
		}
		return (double)tuple.Item1 / 96.0;
	}

	internal static StreamGeometry smethod_3293(Vector2 P_0, Vector2 P_1, Vector2 P_2)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(new Point(P_0.X, P_0.Y), isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(new Point(P_1.X, P_1.Y), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(new Point(P_2.X, P_2.Y), isStroked: true, isSmoothJoin: false);
		}
		streamGeometry.Freeze();
		return streamGeometry;
	}

	internal static (Vector2 A, Vector2 B, Vector2 C) smethod_3294(in Struct294 p)
	{
		Struct320 @struct = default(Struct320);
		@struct.vector2 = (p.vector2 + p.vector2_0 + p.vector2_1) / 3f;
		return (A: smethod_3301(p.vector2, ref @struct), B: smethod_3301(p.vector2_0, ref @struct), C: smethod_3301(p.vector2_1, ref @struct));
	}

	internal static void smethod_3295(DrawingContext P_0, in Struct294 p)
	{
		if (Class691.smethod_3308(p.vector2_2, p.vector2_3, p.vector2_4, p.vector2, p.vector2_0, p.vector2_1, out var matrix3x))
		{
			var (vector, vector2, vector3) = smethod_3294(in p);
			P_0.PushClip(smethod_3293(vector, vector2, vector3));
			P_0.PushTransform(new MatrixTransform(matrix3x.M11, matrix3x.M12, matrix3x.M21, matrix3x.M22, matrix3x.M31, matrix3x.M32));
			P_0.DrawImage(p.class691.method_1799(), new System.Windows.Rect(0.0, 0.0, p.class691.method_1796(), p.class691.method_1797()));
			P_0.Pop();
			P_0.Pop();
			if (p.vector4.W > 0.004f)
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush(smethod_3290(p.vector4));
				solidColorBrush.Freeze();
				P_0.DrawGeometry(solidColorBrush, null, smethod_3293(p.vector2, p.vector2_0, p.vector2_1));
			}
		}
	}

	internal static void smethod_3296(Class678.Class679 P_0, in Struct315 f)
	{
		P_0.method_1776(StringDecryptor.Decode_1646(), f.@int);
		P_0.method_1776(StringDecryptor.Decode_1647(), Class733.smethod_3538() ? 1 : 0);
		P_0.method_1776(StringDecryptor.Decode_134(), f.float_6);
		P_0.method_1776(StringDecryptor.Decode_1146(), f.double_6);
		P_0.method_1776(StringDecryptor.Decode_1648(), f.double_7);
		P_0.method_1776(StringDecryptor.Decode_1649(), f.method_1782());
		P_0.method_1776(StringDecryptor.Decode_1650(), f.@float);
		P_0.method_1776(StringDecryptor.Decode_1651(), f.float_0);
		P_0.method_1776(StringDecryptor.Decode_1652(), f.float_1);
		P_0.method_1776(StringDecryptor.Decode_1653(), f.float_3);
		P_0.method_1776(StringDecryptor.Decode_1654(), f.float_2);
		byte[] array = ((nint_0 == IntPtr.Zero) ? null : ClientCore.smethod_160(nint_0, 8));
		P_0.method_1776(StringDecryptor.Decode_1655(), (array == null) ? double.NaN : ((double)BitConverter.ToSingle(array, 0)));
		P_0.method_1776(StringDecryptor.Decode_1656(), (array == null) ? double.NaN : ((double)BitConverter.ToSingle(array, 4)));
		float num;
		float num2;
		bool flag = StringHelper.smethod_3175(f.float_0, out num, out num2);
		P_0.method_1776(StringDecryptor.Decode_1657(), flag ? ((double)num2) : double.NaN);
		P_0.method_1776(StringDecryptor.Decode_1658(), Class678.float_0);
		Vector3 vector = new Vector3(float.NaN);
		Vector3 vector2 = new Vector3(float.NaN);
		Matrix4x4 matrix4x = default(Matrix4x4);
		bool flag2 = flag && StringHelper.smethod_3149(out vector, out matrix4x);
		P_0.method_1776(StringDecryptor.Decode_1659(), flag2 ? (Math.Atan2(matrix4x.M31, matrix4x.M33) * (180.0 / Math.PI)) : double.NaN);
		P_0.method_1776(StringDecryptor.Decode_1660(), flag2 ? (Math.Asin(Math.Clamp(0f - matrix4x.M32, -1f, 1f)) * (180.0 / Math.PI)) : double.NaN);
		P_0.method_1776(StringDecryptor.Decode_1661(), Class678.@float);
		P_0.method_1776(StringDecryptor.Decode_1662(), Class678.float_2);
		Vector3 vector3;
		Vector3 vector4;
		float num3;
		bool flag3 = Class661.smethod_3135(out vector3, out vector4, out num3);
		Vector3 vector5 = new Vector3(float.NaN);
		P_0.method_1777(StringDecryptor.Decode_849(), flag3 ? vector3 : vector5);
		P_0.method_1777(StringDecryptor.Decode_1663(), flag3 ? vector4 : vector5);
		P_0.method_1776(StringDecryptor.Decode_1664(), flag3 ? ((double)num3) : double.NaN);
		double totalSeconds = stopwatch_1.Elapsed.TotalSeconds;
		P_0.method_1776(StringDecryptor.Decode_1665(), smethod_3266(double_19));
		P_0.method_1776(StringDecryptor.Decode_1666(), ClientCore.Class104.smethod_1153() ? 1 : 0);
		P_0.method_1776(StringDecryptor.Decode_1667(), (totalSeconds - double_19) * 1000.0);
		P_0.method_1776(StringDecryptor.Decode_1668(), f.@bool ? 1 : 0);
		P_0.method_1777(StringDecryptor.Decode_1669(), f.vector3_2);
		P_0.method_1776(StringDecryptor.Decode_1670(), smethod_3302(f.vector3_1));
		P_0.method_1776(StringDecryptor.Decode_1671(), smethod_3303(f.vector3_1));
		P_0.method_1776(StringDecryptor.Decode_1672(), RenderHelper.vector2.X);
		P_0.method_1776(StringDecryptor.Decode_1673(), RenderHelper.vector2.Y);
		P_0.method_1776(StringDecryptor.Decode_1674(), float_7);
		P_0.method_1776(StringDecryptor.Decode_1675(), bool_2 ? 1 : 0);
		P_0.method_1777(StringDecryptor.Decode_1676(), new Vector3((float)f.double_3, (float)f.double_4, (float)f.double_5));
		P_0.method_1776(StringDecryptor.Decode_1677(), f.@double);
		P_0.method_1777(StringDecryptor.Decode_1678(), Class678.vector3);
		P_0.method_1777(StringDecryptor.Decode_1679(), Class678.vector3_0);
		P_0.method_1777(StringDecryptor.Decode_1432(), Class678.vector3_1);
		Vector3 vector6;
		Vector3 value;
		bool flag4 = Class678.smethod_3235(out vector6, out value);
		P_0.method_1776(StringDecryptor.Decode_1680(), flag4 ? ((double)AimCalculator.smethod_4269(smethod_3302(vector6) - smethod_3302(f.vector3_1))) : double.NaN);
		P_0.method_1776(StringDecryptor.Decode_1681(), flag4 ? ((double)(smethod_3303(vector6) - smethod_3303(f.vector3_1))) : double.NaN);
		P_0.method_1776(StringDecryptor.Decode_1682(), flag4 ? ((double)Vector3.Distance(value, f.vector3_2)) : double.NaN);
		string text = StringDecryptor.Decode_1683();
		ulong? num4 = StringHelper.smethod_3167();
		double num5;
		if (num4.HasValue)
		{
			ulong valueOrDefault = num4.GetValueOrDefault();
			num5 = (uint)valueOrDefault;
		}
		else
		{
			num5 = double.NaN;
		}
		P_0.method_1776(text, num5);
		P_0.method_1776(StringDecryptor.Decode_1684(), StringHelper.smethod_3155());
		P_0.method_1776(StringDecryptor.Decode_1142(), StringHelper.smethod_3153());
		P_0.method_1776(StringDecryptor.Decode_1685(), StringHelper.smethod_3156());
		P_0.method_1776(StringDecryptor.Decode_1686(), StringHelper.smethod_3162());
		P_0.method_1776(StringDecryptor.Decode_1687(), StringHelper.smethod_3170());
		P_0.method_1776(StringDecryptor.Decode_1688(), StringHelper.smethod_3157());
		P_0.method_1776(StringDecryptor.Decode_1689(), Class703.sproperty_9.HeadOn ? 1 : 0);
		P_0.method_1776(StringDecryptor.Decode_1690(), flag ? ((double)num) : double.NaN);
		P_0.method_1776(StringDecryptor.Decode_1691(), Class678.float_1);
		Matrix4x4 matrix4x2;
		bool flag5 = flag && StringHelper.smethod_3173(out vector2, out matrix4x2);
		P_0.method_1777(StringDecryptor.Decode_1692(), flag2 ? vector : vector5);
		P_0.method_1777(StringDecryptor.Decode_1693(), flag5 ? vector2 : vector5);
		P_0.method_1778(StringDecryptor.Decode_1694(), Class662.smethod_3144(StringHelper.smethod_3146()));
		P_0.method_1778(StringDecryptor.Decode_1695(), Class662.smethod_3144(StringHelper.smethod_3147()));
		P_0.method_1778(StringDecryptor.Decode_1696(), Class662.smethod_3144(StringHelper.smethod_3148()));
	}

	public static void smethod_3297(DirectRenderContext P_0)
	{
		list_1.Clear();
		list_1_0.Clear();
		long num = Class919.smethod_4231();
		Struct315 struct315;
		bool num2 = smethod_3269(out struct315);
		Class919.smethod_4234(StringDecryptor.Decode_1697(), num);
		if (!num2)
		{
			return;
		}
		nullable_1 = struct315;
		try
		{
			num = Class919.smethod_4231();
			if (Class608.smethod_2825() && Class608.smethod_2833(out List<Struct294> collection, out List<Struct295> collection2))
			{
				list_1.AddRange(collection);
				list_1_0.AddRange(collection2);
			}
			Class919.smethod_4234(StringDecryptor.Decode_1698(), num);
			num = Class919.smethod_4231();
			Class616.smethod_2878(in struct315, list_1);
			Class919.smethod_4234(StringDecryptor.Decode_1699(), num);
			num = Class919.smethod_4231();
			if (Class637.smethod_3003() && Class637.smethod_3017(out List<Struct294> collection3, out List<Struct295> collection4))
			{
				list_1.AddRange(collection3);
				list_1_0.AddRange(collection4);
			}
			Class919.smethod_4234(StringDecryptor.Decode_1700(), num);
			num = Class919.smethod_4231();
			if (list_1.Count > 0)
			{
				Class670.smethod_3198(in struct315, list_1);
			}
			Class919.smethod_4234(StringDecryptor.Decode_1701(), num);
			num = Class919.smethod_4231();
			if (list_1.Count > 0 || list_1_0.Count > 0)
			{
				smethod_3298(P_0, list_1, list_1_0);
			}
			Class919.smethod_4234(StringDecryptor.Decode_1702(), num);
			if (Class637.smethod_3003())
			{
				Class637.smethod_3018(P_0);
			}
			if (Class678.@bool)
			{
				Class678.bool_0 = struct315.@int == 0;
				Class678.smethod_3231(delegate(Class678.Class679 @class)
				{
					smethod_3296(@class, in struct315);
				});
				Class678.smethod_3233(P_0);
				Class678.smethod_3230();
			}
		}
		finally
		{
			nullable_1 = null;
		}
	}

	public static void smethod_3298(DirectRenderContext P_0, List<Struct294> P_1, List<Struct295> P_2)
	{
		foreach (Struct295 item in P_2)
		{
			P_0.DrawLine(item.vector2, item.vector2_0, smethod_3291(item.vector4), item.@float);
		}
		if (Class682.smethod_3238(P_1))
		{
			Class682.smethod_3241(P_0, P_1, smethod_3292());
		}
		foreach (Struct294 item2 in P_1)
		{
			Struct294 p = item2;
			if (p.method_1671().X > 0f)
			{
				continue;
			}
			Vector2[] points = new Vector2[3] { p.vector2, p.vector2_0, p.vector2_1 };
			Color4 color = smethod_3291(p.vector4);
			if (p.class691 != null)
			{
				smethod_3299(P_0, in p);
				if (p.vector4.W > 0.004f)
				{
					P_0.FillPolygon(points, color);
				}
			}
			else
			{
				P_0.FillPolygon(points, color);
				P_0.DrawPolygon(points, color, 0.45f);
			}
		}
	}

	internal static void smethod_3299(DirectRenderContext P_0, in Struct294 p)
	{
		ID2D1DeviceContext deviceContext = P_0.DeviceContext;
		ID2D1BitmapBrush iD2D1BitmapBrush = p.class691.method_1800(deviceContext);
		if (iD2D1BitmapBrush == null || !Class691.smethod_3308(p.vector2_2, p.vector2_3, p.vector2_4, p.vector2, p.vector2_0, p.vector2_1, out var transform))
		{
			return;
		}
		var (startPoint, point, point2) = smethod_3294(in p);
		using ID2D1PathGeometry iD2D1PathGeometry = deviceContext.Factory.CreatePathGeometry();
		using (ID2D1GeometrySink iD2D1GeometrySink = iD2D1PathGeometry.Open())
		{
			iD2D1GeometrySink.BeginFigure(startPoint, FigureBegin.Filled);
			iD2D1GeometrySink.AddLine(point);
			iD2D1GeometrySink.AddLine(point2);
			iD2D1GeometrySink.EndFigure(FigureEnd.Closed);
			iD2D1GeometrySink.Close();
		}
		iD2D1BitmapBrush.Transform = transform;
		deviceContext.FillGeometry(iD2D1PathGeometry, iD2D1BitmapBrush);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3300(Vector3 P_0, ref Struct321 P_1)
	{
		return P_0 - P_1.vector3 * (Vector3.Dot(P_0, P_1.vector3) / P_1.@float);
	}

	[CompilerGenerated]
	internal static Vector2 smethod_3301(Vector2 P_0, ref Struct320 P_1)
	{
		Vector2 vector = P_0 - P_1.vector2;
		float num = vector.Length();
		if (!(num < 0.001f))
		{
			return P_0 + vector / num * 0.6f;
		}
		return P_0;
	}

	[CompilerGenerated]
	internal static float smethod_3302(Vector3 P_0)
	{
		return (float)(Math.Atan2(0f - P_0.X, P_0.Z) * (180.0 / Math.PI));
	}

	[CompilerGenerated]
	internal static float smethod_3303(Vector3 P_0)
	{
		return (float)((0.0 - Math.Asin(Math.Clamp(P_0.Y, -1f, 1f))) * (180.0 / Math.PI));
	}
}
