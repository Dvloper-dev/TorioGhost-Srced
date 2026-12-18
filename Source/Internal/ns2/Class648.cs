using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns2;

internal static class Class648
{
	internal struct Struct300 : IEquatable<Struct300>
	{
		[CompilerGenerated]
		internal double @double;

		[CompilerGenerated]
		internal float @float;

		[CompilerGenerated]
		internal float float_0;

		[CompilerGenerated]
		internal bool @bool;

		[CompilerGenerated]
		internal float float_1;

		[CompilerGenerated]
		internal float float_2;

		[CompilerGenerated]
		internal float float_3;

		[CompilerGenerated]
		internal float float_4;

		[CompilerGenerated]
		internal float float_5;

		[CompilerGenerated]
		internal Vector3 vector3;

		[CompilerGenerated]
		internal float float_6;

		public Struct300(double P_0, float P_1, float P_2, bool P_3, float P_4, float P_5, float P_6, float P_7, float P_8, Vector3 P_9, float P_10)
		{
			@double = P_0;
			@float = P_1;
			float_0 = P_2;
			@bool = P_3;
			float_1 = P_4;
			float_2 = P_5;
			float_3 = P_6;
			float_4 = P_7;
			float_5 = P_8;
			vector3 = P_9;
			float_6 = P_10;
		}

		[SpecialName]
		[CompilerGenerated]
		public double method_1689()
		{
			return @double;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1690(double P_0)
		{
			@double = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1691()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1692(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1693()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1694(float P_0)
		{
			float_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1695()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1696(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1697()
		{
			return float_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1698(float P_0)
		{
			float_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1699()
		{
			return float_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1700(float P_0)
		{
			float_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1701()
		{
			return float_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1702(float P_0)
		{
			float_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1703()
		{
			return float_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1704(float P_0)
		{
			float_4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1705()
		{
			return float_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1706(float P_0)
		{
			float_5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Vector3 method_1707()
		{
			return vector3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1708(Vector3 P_0)
		{
			vector3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1709()
		{
			return float_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1710(float P_0)
		{
			float_6 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3687());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1711(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1711(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3688());
			P_0.Append(method_1689().ToString());
			P_0.Append(StringDecryptor.Decode_3689());
			P_0.Append(method_1691().ToString());
			P_0.Append(StringDecryptor.Decode_3690());
			P_0.Append(method_1693().ToString());
			P_0.Append(StringDecryptor.Decode_3691());
			P_0.Append(method_1695().ToString());
			P_0.Append(StringDecryptor.Decode_3692());
			P_0.Append(method_1697().ToString());
			P_0.Append(StringDecryptor.Decode_3693());
			P_0.Append(method_1699().ToString());
			P_0.Append(StringDecryptor.Decode_3694());
			P_0.Append(method_1701().ToString());
			P_0.Append(StringDecryptor.Decode_3695());
			P_0.Append(method_1703().ToString());
			P_0.Append(StringDecryptor.Decode_3696());
			P_0.Append(method_1705().ToString());
			P_0.Append(StringDecryptor.Decode_3697());
			P_0.Append(method_1707().ToString());
			P_0.Append(StringDecryptor.Decode_3698());
			P_0.Append(method_1709().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct300 P_0, Struct300 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct300 P_0, Struct300 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((((((EqualityComparer<double>.Default.GetHashCode(@double) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(@float)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_1)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_2)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_3)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_4)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_5)) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(vector3)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_6);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct300)
			{
				return Equals((Struct300)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct300 P_0)
		{
			if (EqualityComparer<double>.Default.Equals(@double, P_0.@double) && EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<float>.Default.Equals(float_0, P_0.float_0) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool) && EqualityComparer<float>.Default.Equals(float_1, P_0.float_1) && EqualityComparer<float>.Default.Equals(float_2, P_0.float_2) && EqualityComparer<float>.Default.Equals(float_3, P_0.float_3) && EqualityComparer<float>.Default.Equals(float_4, P_0.float_4) && EqualityComparer<float>.Default.Equals(float_5, P_0.float_5) && EqualityComparer<Vector3>.Default.Equals(vector3, P_0.vector3))
			{
				return EqualityComparer<float>.Default.Equals(float_6, P_0.float_6);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1712(out double P_0, out float P_1, out float P_2, out bool P_3, out float P_4, out float P_5, out float P_6, out float P_7, out float P_8, out Vector3 P_9, out float P_10)
		{
			P_0 = method_1689();
			P_1 = method_1691();
			P_2 = method_1693();
			P_3 = method_1695();
			P_4 = method_1697();
			P_5 = method_1699();
			P_6 = method_1701();
			P_7 = method_1703();
			P_8 = method_1705();
			P_9 = method_1707();
			P_10 = method_1709();
		}
	}

	[CompilerGenerated]
	internal sealed class Class649
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		internal void method_1713()
		{
			try
			{
				smethod_3075(vector3, vector3_0);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3699(), 204, StringDecryptor.Decode_3700());
			}
			finally
			{
				Volatile.Write(ref @int, 0);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class650
	{
		public float @float;

		public float float_0;

		public float float_1;

		internal void method_1714()
		{
			try
			{
				strongBox_1 = new StrongBox<float?>(smethod_3090(@float, float_0, float_1));
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3699(), 215, StringDecryptor.Decode_3701());
			}
			finally
			{
				Volatile.Write(ref int_0, 0);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct301
	{
		public HashSet<(int X, int Y, int Z)> hashSet_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct302
	{
		public float @float;

		public float float_0;
	}

	[CompilerGenerated]
	internal sealed class Class651
	{
		public Struct300 struct300;

		internal void method_1715()
		{
			try
			{
				List<Struct316> list;
				lock (object_0)
				{
					list = list_1_0;
					list_1_0 = null;
				}
				if (list == null)
				{
					list = new List<Struct316>(list_1?.Count ?? 12000);
				}
				list.Clear();
				MathHelper.smethod_2924(struct300.method_1707());
				MathHelper.smethod_2959(struct300.method_1709());
				MathHelper.smethod_2926(list, struct300.method_1689(), struct300.method_1691(), struct300.method_1693(), struct300.method_1695(), struct300.method_1697(), struct300.method_1699(), struct300.method_1701(), struct300.method_1703(), struct300.method_1705(), class628);
				lock (object_0)
				{
					list_1_0 = list_1;
					list_1 = list;
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3699(), 541, StringDecryptor.Decode_3702());
			}
			finally
			{
				Volatile.Write(ref int_1, 0);
			}
		}
	}

	internal const float @float = 1.5f;

	internal const float float_0 = 0.95f;

	internal const float float_1 = 0.75f;

	internal const float float_2 = 0.75f;

	internal const float float_3 = 0.35f;

	internal const float float_4 = 7f;

	internal const float float_5 = 6f;

	internal const float float_6 = 3.6666667f;

	internal const float float_7 = 4.6f;

	internal const float float_8 = 5.4f;

	internal const double @double = 1.5;

	internal const double double_0 = 0.1;

	internal static Vector3 vector3;

	internal static Vector2 vector2 = new Vector2(0f, 1f);

	internal static Vector2 vector2_0 = new Vector2(0f, 1f);

	internal static Vector3 vector3_0;

	internal const float float_9 = 10f;

	internal const float float_10 = 18f;

	internal const double double_1 = 1.2;

	internal const float float_11 = 30f;

	internal const float float_12 = 2.5f;

	internal static bool @bool;

	internal static bool bool_0;

	internal static double double_2;

	internal static double double_3 = -1.0;

	internal static float float_13;

	internal static float float_14;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static double double_4 = -1.0;

	internal static double double_5;

	internal static double double_6;

	internal static float float_15;

	internal static float float_16;

	internal static float float_17;

	internal static float float_18;

	internal static float? nullable_1;

	internal static volatile bool bool_3;

	internal const float float_19 = 0.22f;

	internal const float float_20 = 0.7f;

	internal const float float_21 = 1.05f;

	internal const float float_22 = 2.5f;

	internal const double double_7 = 1.5;

	internal static double double_8;

	internal static double double_9 = -1.0;

	internal static volatile Dictionary<(int X, int Y, int Z), float> dictionary_2 = new Dictionary<(int, int, int), float>();

	internal static int @int;

	internal static int int_0;

	internal static volatile StrongBox<float?>? strongBox_1;

	internal static readonly object @object = new object();

	internal const float float_23 = 22f;

	internal const float float_24 = 0.4f;

	internal const float float_25 = 0.6f;

	internal const float float_26 = 4f;

	internal const float float_27 = 0.2f;

	internal const float float_28 = 0.85f;

	internal static bool bool_4;

	internal static float float_29;

	internal static float float_30;

	internal static float float_31;

	internal static float float_32;

	internal static Vector3 vector3_1;

	internal static Vector3 vector3_2;

	internal static volatile List<Struct316>? list_1;

	internal static List<Struct316>? list_1_0;

	internal static readonly object object_0 = new object();

	internal static int int_1;

	internal static readonly MathHelper.Class628 class628 = new MathHelper.Class628();

	internal const float float_33 = 0.6f;

	internal const float float_34 = 2.5f;

	internal const float float_35 = 0.25f;

	internal const float float_36 = 0.05f;

	internal static float float_37 = 0.6f;

	internal const double double_10 = 0.35;

	internal const double double_11 = 8.0;

	internal static double double_12 = double.NegativeInfinity;

	internal const double double_13 = 0.75;

	public static void smethod_3070()
	{
		bool_1 = false;
		double_4 = -1.0;
		bool_4 = false;
		float_32 = 0f;
		Class670.smethod_3210(null);
	}

	public static void smethod_3071(in RenderHelper.Struct318 place, double P_1)
	{
		float num = ((double_4 < 0.0) ? 0f : ((float)Math.Clamp(P_1 - double_4, 0.0, 0.1)));
		double_4 = P_1;
		Vector3 vector = place.vector3;
		float num2 = (Class588.smethod_2689(StringDecryptor.Decode_1407()) ? (-1f) : 1f);
		Vector2 vector2 = new Vector2(vector.X - Class648.vector3.X, vector.Z - Class648.vector3.Z);
		bool flag = !bool_1 || vector2.Length() > 12f || MathF.Abs(Class648.vector3.Y - vector.Y) > 4f;
		if (flag)
		{
			vector2_0 = new Vector2(place.vector3_1.X, place.vector3_1.Z);
			vector3_0 = vector;
		}
		Vector2 vector3 = new Vector2(vector.X - vector3_0.X, vector.Z - vector3_0.Z);
		vector3_0 = vector;
		float num3 = vector3.Length();
		if (num > 0f && num3 > 0.5f * num && num3 < 2f)
		{
			Vector2 value = Vector2.Lerp(vector2_0, vector3 / num3, 1f - MathF.Exp((0f - num) * 4f));
			if (value.LengthSquared() > 1E-06f)
			{
				vector2_0 = Vector2.Normalize(value);
			}
		}
		Vector3 vector4 = new Vector3(vector2_0.X, 0f, vector2_0.Y);
		Vector3 vector5 = new Vector3(0f - vector4.Z, 0f, vector4.X);
		if (P_1 >= double_8 || flag)
		{
			double_8 = P_1 + 0.1;
			smethod_3072(bool_1 ? Class648.vector3 : vector, vector);
		}
		Vector3 vector6 = smethod_3084(vector, vector4, vector5, num2);
		if (flag)
		{
			Class648.vector3 = vector6;
			Class648.vector2 = vector2_0;
			nullable_1 = null;
			strongBox_1 = null;
			bool_4 = false;
			float_32 = 0f;
			bool_1 = true;
			double_5 = P_1;
		}
		Vector2 vector7 = new Vector2(vector6.X - Class648.vector3.X, vector6.Z - Class648.vector3.Z);
		float num4 = vector7.Length();
		if (num4 > 0.35f)
		{
			bool_2 = true;
		}
		else if (num4 < 0.08f)
		{
			bool_2 = false;
		}
		float num5 = 0f;
		if (bool_4)
		{
			num5 = smethod_3083(num);
			double_5 = P_1;
		}
		else if (bool_2 && num4 > 0.0001f && num > 0f && smethod_3082(vector7 / num4))
		{
			double_5 = P_1;
		}
		else if (bool_2 && num4 > 0.0001f && num > 0f)
		{
			float num6 = Math.Clamp(num4 * 2.5f, 1f, 7f);
			num5 = MathF.Min(num4, num6 * num);
			Vector2 value2 = vector7 / num4;
			num5 = smethod_3079(value2.X * num5, value2.Y * num5);
			float amount = 1f - MathF.Exp((0f - num) * 10f);
			Vector2 value3 = Vector2.Lerp(Class648.vector2, value2, amount);
			if (value3.LengthSquared() > 1E-06f)
			{
				Class648.vector2 = Vector2.Normalize(value3);
			}
			double_5 = P_1;
		}
		Vector2 vector8 = new Vector2(Class648.vector3.X - vector.X, Class648.vector3.Z - vector.Z);
		float num7 = vector8.Length();
		if (num7 < 0.75f && !bool_4)
		{
			Vector2 vector9 = ((num7 > 0.0001f) ? (vector8 / num7) : (new Vector2(vector5.X, vector5.Z) * num2));
			float num8 = vector.X + vector9.X * 0.75f;
			float num9 = vector.Z + vector9.Y * 0.75f;
			if (smethod_3077(num8, num9, Class648.vector3.Y) || !smethod_3077(Class648.vector3.X, Class648.vector3.Z, Class648.vector3.Y))
			{
				Class648.vector3.X = num8;
				Class648.vector3.Z = num9;
			}
		}
		if (bool_2 && !bool_4 && num4 > 2.5f && num > 0f && num5 < 0.3f * num)
		{
			if (double_9 < 0.0)
			{
				double_9 = P_1;
			}
			else if (P_1 - double_9 > 1.5)
			{
				Class648.vector3 = vector6;
				nullable_1 = null;
				float_32 = 0f;
				double_9 = -1.0;
			}
		}
		else
		{
			double_9 = -1.0;
		}
		float num10 = ((num > 0f) ? (num5 / num) : 0f);
		float_17 += (num10 - float_17) * ((num > 0f) ? (1f - MathF.Exp((0f - num) * 6f)) : 0f);
		float num11 = Math.Clamp((float_17 - 4.6f) / 0.8000002f, 0f, 1f);
		float_18 += (num11 - float_18) * ((num > 0f) ? (1f - MathF.Exp((0f - num) * 5f)) : 0f);
		if (!bool_4)
		{
			float_15 += num5 * (6f + -2.3333333f * float_18);
		}
		float num12 = ((num > 0f && num5 / num > 0.3f) ? 1f : 0f);
		float_16 += (num12 - float_16) * (1f - MathF.Exp((0f - num) * 8f));
		if (!bool_4)
		{
			StrongBox<float?> strongBox = strongBox_1;
			if (strongBox != null)
			{
				nullable_1 = strongBox.Value;
				strongBox_1 = null;
			}
			if (P_1 >= double_6)
			{
				double_6 = P_1 + 0.1;
				smethod_3073(Class648.vector3.X, Class648.vector3.Z, vector.Y);
			}
			float num13 = nullable_1 ?? vector.Y;
			if (num13 > Class648.vector3.Y + 1.5f)
			{
				Class648.vector3.Y = num13;
				float_32 = 0f;
			}
			else if (num13 < Class648.vector3.Y - 0.25f || float_32 < 0f)
			{
				float_32 -= 22f * num;
				Class648.vector3.Y += float_32 * num;
				if (Class648.vector3.Y <= num13)
				{
					Class648.vector3.Y = num13;
					float_32 = 0f;
				}
			}
			else
			{
				Class648.vector3.Y += (num13 - Class648.vector3.Y) * ((num > 0f) ? (1f - MathF.Exp((0f - num) * 12f)) : 1f);
			}
		}
		Class670.smethod_3210(Class648.vector3);
		Class678.vector3_1 = Class648.vector3;
	}

	internal static void smethod_3072(Vector3 P_0, Vector3 P_1)
	{
		if (Interlocked.CompareExchange(ref @int, 1, 0) != 0)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				smethod_3075(P_0, P_1);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3699(), 204, StringDecryptor.Decode_3700());
			}
			finally
			{
				Volatile.Write(ref @int, 0);
			}
		});
	}

	internal static void smethod_3073(float P_0, float P_1, float P_2)
	{
		if (Interlocked.CompareExchange(ref int_0, 1, 0) != 0)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				strongBox_1 = new StrongBox<float?>(smethod_3090(P_0, P_1, P_2));
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3699(), 215, StringDecryptor.Decode_3701());
			}
			finally
			{
				Volatile.Write(ref int_0, 0);
			}
		});
	}

	internal static void smethod_3074()
	{
		if (bool_3)
		{
			return;
		}
		lock (@object)
		{
			if (!bool_3)
			{
				ClientCore.smethod_453();
				bool_3 = true;
			}
		}
	}

	internal static void smethod_3075(Vector3 P_0, Vector3 P_1)
	{
		smethod_3074();
		Struct301 @struct = default(Struct301);
		@struct.hashSet_1 = new HashSet<(int, int, int)>();
		smethod_3091(P_0, 2, ref @struct);
		smethod_3091(P_1, 2, ref @struct);
		Dictionary<(int X, int Y, int Z), (string? Name, ulong Ptr)> dictionary = ClientCore.smethod_434(@struct.hashSet_1);
		Dictionary<(int, int, int), float> dictionary2 = new Dictionary<(int, int, int), float>(dictionary.Count);
		foreach (var (key, tuple3) in dictionary)
		{
			if (tuple3.Item1 != null)
			{
				dictionary2[key] = Class670.smethod_3214(tuple3.Item1, tuple3.Item2);
			}
		}
		dictionary_2 = dictionary2;
	}

	internal static float? smethod_3076(int P_0, int P_1, int P_2)
	{
		if (!dictionary_2.TryGetValue((P_0, P_1, P_2), out var value) || !(value > 0f))
		{
			return null;
		}
		return (float)P_1 + value;
	}

	internal static bool smethod_3077(float P_0, float P_1, float P_2)
	{
		int num = (int)MathF.Floor(P_0 - 0.22f);
		int num2 = (int)MathF.Floor(P_0 + 0.22f);
		int num3 = (int)MathF.Floor(P_1 - 0.22f);
		int num4 = (int)MathF.Floor(P_1 + 0.22f);
		for (int i = default!; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				if (!smethod_3078(i, j, P_2))
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static bool smethod_3078(int P_0, int P_1, float P_2)
	{
		int num = (int)MathF.Floor(P_2 + 0.05f);
		int num2 = (int)MathF.Floor(P_2 + 0.7f);
		float num3 = 0f;
		bool flag = false;
		for (int i = default!; i <= num2; i++)
		{
			if (flag)
			{
				break;
			}
			float? num4 = smethod_3076(P_0, i, P_1);
			if (num4.HasValue)
			{
				float valueOrDefault = num4.GetValueOrDefault();
				if (valueOrDefault > P_2 + 0.05f)
				{
					flag = true;
					num3 = valueOrDefault;
				}
			}
		}
		if (!flag)
		{
			return true;
		}
		if (num3 > P_2 + 1.05f)
		{
			return false;
		}
		for (int j = (int)MathF.Floor(num3 + 0.01f); j <= (int)MathF.Floor(num3 + 0.7f); j++)
		{
			float? num4 = smethod_3076(P_0, j, P_1);
			if (num4.HasValue)
			{
				float valueOrDefault2 = num4.GetValueOrDefault();
				if (valueOrDefault2 > num3 + 0.01f)
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static float smethod_3079(float P_0, float P_1)
	{
		float y = vector3.Y;
		if (!smethod_3077(vector3.X, vector3.Z, y))
		{
			vector3.X += P_0;
			vector3.Z += P_1;
			return MathF.Sqrt(P_0 * P_0 + P_1 * P_1);
		}
		float num = 0f;
		float num2 = 0f;
		if (smethod_3077(vector3.X + P_0, vector3.Z, y))
		{
			vector3.X += P_0;
			num = P_0;
		}
		if (smethod_3077(vector3.X, vector3.Z + P_1, y))
		{
			vector3.Z += P_1;
			num2 = P_1;
		}
		return MathF.Sqrt(num * num + num2 * num2);
	}

	[SpecialName]
	internal static float smethod_3080()
	{
		if (!bool_4)
		{
			if (!(float_32 < -1.5f))
			{
				return -1f;
			}
			return 0.7f;
		}
		return float_29 / float_30;
	}

	internal static float? smethod_3081(float P_0, float P_1, float P_2)
	{
		int num = (int)MathF.Floor(P_0);
		int num2 = (int)MathF.Floor(P_1);
		for (int num3 = (int)MathF.Floor(P_2 + 1.05f - 0.01f); num3 >= (int)MathF.Floor(P_2) - 4; num3--)
		{
			float? num4 = smethod_3076(num, num3, num2);
			if (num4.HasValue)
			{
				float valueOrDefault = num4.GetValueOrDefault();
				if (!(valueOrDefault <= P_2 + 1.05f))
				{
					return null;
				}
				return valueOrDefault;
			}
		}
		return null;
	}

	internal static bool smethod_3082(Vector2 P_0)
	{
		float y = vector3.Y;
		for (float num = 0.05f; num <= 0.47f; num += 0.05f)
		{
			float? num2 = smethod_3081(vector3.X + P_0.X * num, vector3.Z + P_0.Y * num, y);
			if (num2.HasValue)
			{
				float valueOrDefault = num2.GetValueOrDefault();
				float num3 = valueOrDefault - y;
				if (MathF.Abs(num3) < 0.4f)
				{
					continue;
				}
				bool flag = num3 > 0f;
				if (!flag && (num > 0.15f || 0f - num3 < 0.6f || 0f - num3 > 4f))
				{
					return false;
				}
				float num4 = num + 0.22f + (flag ? 0.12f : 0.15f);
				float num5 = vector3.X + P_0.X * num4;
				float num6 = vector3.Z + P_0.Y * num4;
				num2 = smethod_3081(num5, num6, flag ? y : valueOrDefault);
				if (num2.HasValue)
				{
					float valueOrDefault2 = num2.GetValueOrDefault();
					if (!(MathF.Abs(valueOrDefault2 - valueOrDefault) > 0.05f) && smethod_3077(num5, num6, valueOrDefault))
					{
						vector3_1 = vector3;
						vector3_2 = new Vector3(num5, valueOrDefault, num6);
						float_31 = (flag ? 0.3f : 0.15f);
						float_30 = (flag ? (0.42f + 0.1f * num3) : (0.36f + 0.06f * MathF.Min(0f - num3, 3f)));
						float_29 = 0f;
						float_32 = 0f;
						bool_4 = true;
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	internal static float smethod_3083(float P_0)
	{
		Vector2 value = new Vector2(vector3.X, vector3.Z);
		float_29 = MathF.Min(float_29 + P_0, float_30);
		float num = Math.Clamp((float_29 / float_30 - 0.2f) / 0.65000004f, 0f, 1f);
		Vector3 vector = Vector3.Lerp(vector3_1, vector3_2, num);
		vector3.X = vector.X;
		vector3.Z = vector.Z;
		float num2 = vector3_2.Y - vector3_1.Y;
		float num3 = ((num2 > 0f) ? (vector3_1.Y + num2 * MathF.Sin(num * MathF.PI * 0.5f)) : (vector3_1.Y + num2 * num * num));
		vector3.Y = num3 + float_31 * 4f * num * (1f - num);
		Vector2 value2 = new Vector2(vector3_2.X - vector3_1.X, vector3_2.Z - vector3_1.Z);
		if (value2.LengthSquared() > 1E-06f)
		{
			vector2 = Vector2.Normalize(value2);
		}
		if (float_29 >= float_30)
		{
			vector3 = vector3_2;
			bool_4 = false;
			nullable_1 = vector3_2.Y;
			double_6 = 0.0;
		}
		return Vector2.Distance(value, new Vector2(vector3.X, vector3.Z));
	}

	internal static Vector3 smethod_3084(Vector3 P_0, Vector3 P_1, Vector3 P_2, float P_3)
	{
		Span<Vector3> span = stackalloc Vector3[5]
		{
			P_0 + P_2 * (0.95f * P_3) - P_1 * 0.75f,
			P_0 - P_2 * (0.95f * P_3) - P_1 * 0.75f,
			P_0 - P_1 * 1f,
			P_0 + P_2 * (0.95f * P_3),
			P_0 - P_2 * (0.95f * P_3)
		};
		for (int i = 0; i < span.Length; i++)
		{
			Vector3 result = span[i];
			if (smethod_3077(result.X, result.Z, P_0.Y))
			{
				return result;
			}
		}
		return P_0;
	}

	public static void smethod_3085(List<Struct316> P_0, in RenderHelper.Struct318 place, Vector3 P_2, Vector3 P_3, bool P_4, double P_5)
	{
		if (!bool_1)
		{
			return;
		}
		float num = ((double_3 < 0.0) ? 0f : ((float)Math.Clamp(P_5 - double_3, 0.0, 0.1)));
		double_3 = P_5;
		Vector3 vector = Class648.vector3 - place.vector3;
		Vector3 vector2 = new Vector3(Vector3.Dot(vector, place.vector3_0), vector.Y, Vector3.Dot(vector, place.vector3_1));
		float num2 = 0f;
		if (@bool && !bool_2 && num > 0f)
		{
			Vector3 vector3 = P_2 - vector2;
			Vector2 value = new Vector2(place.vector3_0.X * vector3.X + place.vector3_1.X * vector3.Z, place.vector3_0.Z * vector3.X + place.vector3_1.Z * vector3.Z);
			if (value.LengthSquared() > 0.0001f)
			{
				value = Vector2.Normalize(value);
				float y = Class648.vector2.X * value.Y - Class648.vector2.Y * value.X;
				float x = Vector2.Dot(Class648.vector2, value);
				float x2 = MathF.Atan2(y, x);
				float num3 = MathF.PI / 6f;
				if (MathF.Abs(x2) > num3)
				{
					float x3 = (float)MathF.Sign(x2) * MathF.Min(2.5f * num, MathF.Abs(x2) - num3);
					float num4 = MathF.Cos(x3);
					float num5 = MathF.Sin(x3);
					Class648.vector2 = Vector2.Normalize(new Vector2(Class648.vector2.X * num4 - Class648.vector2.Y * num5, Class648.vector2.X * num5 + Class648.vector2.Y * num4));
					float_15 += MathF.Abs(x3) * 2.5f;
					num2 = 0.5f;
				}
			}
		}
		Vector3 vector4 = new Vector3(Class648.vector2.X, 0f, Class648.vector2.Y);
		Struct302 @struct = default(Struct302);
		@struct.float_0 = Vector3.Dot(vector4, place.vector3_0);
		@struct.@float = Vector3.Dot(vector4, place.vector3_1);
		float num6 = MathF.Sqrt(@struct.float_0 * @struct.float_0 + @struct.@float * @struct.@float);
		if (num6 < 1E-05f)
		{
			@struct.float_0 = 0f;
			@struct.@float = 1f;
		}
		else
		{
			@struct.float_0 /= num6;
			@struct.@float /= num6;
		}
		float num7 = smethod_3080();
		float radians = 0f;
		if (num7 >= 0f)
		{
			float num8 = Math.Clamp((num7 - 0.12f) / 0.78f, 0f, 1f);
			radians = ((bool_4 && vector3_2.Y < vector3_1.Y) ? (MathF.Sin(num8 * MathF.PI) * 0.35f) : ((0f - MathF.Sin(num8 * MathF.PI * 2f)) * 0.35f));
		}
		Matrix4x4 matrix4x = Matrix4x4.CreateTranslation(0f, -0.2f, 0f) * Matrix4x4.CreateRotationX(radians) * Matrix4x4.CreateTranslation(0f, 0.2f, 0f) * Matrix4x4.CreateScale(1.5f) * new Matrix4x4(@struct.@float, 0f, 0f - @struct.float_0, 0f, 0f, 1f, 0f, 0f, @struct.float_0, 0f, @struct.@float, 0f, vector2.X, vector2.Y, vector2.Z, 1f);
		bool flag = !bool_2 && !bool_4 && P_5 - double_5 > 1.5;
		Vector3 vector5 = (flag ? new Vector3(0f, 0.3f, 0.07f) : new Vector3(0f, 0.34f, 0.16f)) * 1.5f;
		Vector3 vector6 = vector2 + new Vector3(vector5.X * @struct.@float + vector5.Z * @struct.float_0, vector5.Y, (0f - vector5.X) * @struct.float_0 + vector5.Z * @struct.@float);
		Vector3 vector7 = vector6 - P_2;
		float num9 = vector7.Length();
		if (!P_4)
		{
			@bool = false;
		}
		else if (num9 > 0.3f && num9 < 16f && P_3.LengthSquared() > 1E-06f)
		{
			float num10 = MathF.Acos(Math.Clamp(Vector3.Dot(vector7 / num9, Vector3.Normalize(P_3)), -1f, 1f)) * (180f / MathF.PI);
			float num11 = (@bool ? 18f : 10f);
			if (num10 < num11)
			{
				if (!@bool)
				{
					bool_0 = true;
				}
				@bool = true;
				double_2 = P_5 + 1.2;
			}
			else if (P_5 > double_2)
			{
				@bool = false;
			}
		}
		else if (P_5 > double_2)
		{
			@bool = false;
		}
		if (!@bool)
		{
			bool_0 = false;
		}
		else if (bool_0 && flag)
		{
			bool_0 = false;
			smethod_3088(P_5);
		}
		float num12 = 0f;
		float num13 = 0f;
		if (@bool)
		{
			Vector3 vector8 = smethod_3092(P_2 - vector6, ref @struct);
			float x4 = MathF.Sqrt(vector8.X * vector8.X + vector8.Z * vector8.Z);
			num12 = Math.Clamp(MathF.Atan2(vector8.X, vector8.Z) * (180f / MathF.PI), -80f, 80f);
			num13 = Math.Clamp(MathF.Atan2(vector8.Y, x4) * (180f / MathF.PI), -25f, 50f);
		}
		else if (flag)
		{
			Vector3 vector9 = smethod_3092(-vector2, ref @struct);
			num12 = Math.Clamp(MathF.Atan2(vector9.X, vector9.Z) * (180f / MathF.PI), -45f, 45f);
		}
		float num14 = ((num > 0f) ? (1f - MathF.Exp((0f - num) * (@bool ? 7f : 4f))) : 1f);
		float_13 += (num12 - float_13) * num14;
		float_14 += (num13 - float_14) * num14;
		_ = P_0.Count;
		float num15 = smethod_3087((vector2 - P_2).Length());
		smethod_3086(new Struct300(P_5, float_15, MathF.Max(float_16, flag ? 0f : num2), flag, float_13, float_18, float_14, smethod_3089(P_5), num7, smethod_3092(P_2 - vector2, ref @struct) / 1.5f, num15));
		lock (object_0)
		{
			List<Struct316> list = list_1;
			if (list != null)
			{
				MathHelper.smethod_2942(P_0, list, matrix4x);
			}
		}
	}

	internal static void smethod_3086(Struct300 P_0)
	{
		if (Interlocked.CompareExchange(ref int_1, 1, 0) != 0)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				List<Struct316> list;
				lock (object_0)
				{
					list = list_1_0;
					list_1_0 = null;
				}
				if (list == null)
				{
					list = new List<Struct316>(list_1?.Count ?? 12000);
				}
				list.Clear();
				MathHelper.smethod_2924(P_0.method_1707());
				MathHelper.smethod_2959(P_0.method_1709());
				MathHelper.smethod_2926(list, P_0.method_1689(), P_0.method_1691(), P_0.method_1693(), P_0.method_1695(), P_0.method_1697(), P_0.method_1699(), P_0.method_1701(), P_0.method_1703(), P_0.method_1705(), class628);
				lock (object_0)
				{
					list_1_0 = list_1;
					list_1 = list;
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3699(), 541, StringDecryptor.Decode_3702());
			}
			finally
			{
				Volatile.Write(ref int_1, 0);
			}
		});
	}

	internal static float smethod_3087(float P_0)
	{
		float num = 0.6f * Math.Clamp(2.5f / MathF.Max(P_0, 0.01f), 0.25f, 1f);
		if (MathF.Abs(num - float_37) > 0.05f)
		{
			float_37 = MathF.Max(0.05f, MathF.Round(num / 0.05f) * 0.05f);
		}
		return float_37;
	}

	internal static void smethod_3088(double P_0)
	{
		if (!(P_0 - double_12 < 8.0) && !(Random.Shared.NextDouble() >= 0.35))
		{
			double_12 = P_0;
			Class946.smethod_4526();
		}
	}

	internal static float smethod_3089(double P_0)
	{
		double num = (P_0 - double_12) / 0.75;
		if (num < 0.0 || num >= 1.0)
		{
			return 0f;
		}
		double val = ((num < 0.3) ? (Math.Sin(num / 0.3 * Math.PI) * 0.45) : Math.Sin((num - 0.3) / 0.7 * Math.PI));
		return (float)Math.Max(0.0, val);
	}

	internal static float? smethod_3090(float P_0, float P_1, float P_2)
	{
		smethod_3074();
		int item = (int)MathF.Floor(P_0);
		int item2 = (int)MathF.Floor(P_1);
		int num = (int)MathF.Floor(P_2 + 1.2f);
		List<(int, int, int)> list = new List<(int, int, int)>();
		for (int num2 = default!; num2 >= num - 5; num2--)
		{
			list.Add((item, num2, item2));
		}
		Dictionary<(int, int, int), (string, ulong)> dictionary = ClientCore.smethod_434(list);
		foreach (var item3 in list)
		{
			(string, ulong) tuple = dictionary[item3];
			if (tuple.Item1 == null)
			{
				return null;
			}
			float num3 = Class670.smethod_3214(tuple.Item1, tuple.Item2);
			if (num3 > 0f)
			{
				return (float)item3.Item2 + num3;
			}
		}
		return null;
	}

	[CompilerGenerated]
	internal static void smethod_3091(Vector3 P_0, int P_1, ref Struct301 P_2)
	{
		int num = (int)MathF.Floor(P_0.X);
		int num2 = (int)MathF.Floor(P_0.Y);
		int num3 = (int)MathF.Floor(P_0.Z);
		for (int i = num - P_1; i <= num + P_1; i++)
		{
			for (int j = num3 - P_1; j <= num3 + P_1; j++)
			{
				for (int k = num2 - 4; k <= num2 + 2; k++)
				{
					P_2.hashSet_1.Add((i, k, j));
				}
			}
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3092(Vector3 P_0, ref Struct302 P_1)
	{
		return new Vector3(P_0.X * P_1.@float - P_0.Z * P_1.float_0, P_0.Y, P_0.X * P_1.float_0 + P_0.Z * P_1.@float);
	}
}
