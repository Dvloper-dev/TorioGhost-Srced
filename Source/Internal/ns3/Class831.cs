using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns15;
using ns4;

namespace ns3;

internal static class Class831
{
	internal struct Struct355 : IEquatable<Struct355>
	{
		[CompilerGenerated]
		internal float @float;

		[CompilerGenerated]
		internal float float_0;

		[CompilerGenerated]
		internal Color4 color4;

		[CompilerGenerated]
		internal string @string;

		public Struct355(float P_0, float P_1, Color4 P_2, string P_3)
		{
			@float = P_0;
			float_0 = P_1;
			color4 = P_2;
			@string = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2041()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2042(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2043()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2044(float P_0)
		{
			float_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Color4 method_2045()
		{
			return color4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2046(Color4 P_0)
		{
			color4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_2047()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2048(string P_0)
		{
			@string = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3753());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2049(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_2049(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3754());
			P_0.Append(method_2041().ToString());
			P_0.Append(StringDecryptor.Decode_3755());
			P_0.Append(method_2043().ToString());
			P_0.Append(StringDecryptor.Decode_1261());
			P_0.Append(method_2045().ToString());
			P_0.Append(StringDecryptor.Decode_1265());
			P_0.Append((object?)method_2047());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct355 P_0, Struct355 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct355 P_0, Struct355 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<float>.Default.GetHashCode(@float) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0)) * -1521134295 + EqualityComparer<Color4>.Default.GetHashCode(color4)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct355)
			{
				return Equals((Struct355)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct355 P_0)
		{
			if (EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<float>.Default.Equals(float_0, P_0.float_0) && EqualityComparer<Color4>.Default.Equals(color4, P_0.color4))
			{
				return EqualityComparer<string>.Default.Equals(@string, P_0.@string);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_2050(out float P_0, out float P_1, out Color4 P_2, out string P_3)
		{
			P_0 = method_2041();
			P_1 = method_2043();
			P_2 = method_2045();
			P_3 = method_2047();
		}
	}

	internal sealed class Class832
	{
		public nint nint;

		public Struct355 struct355;

		public List<Vector3> list_1 = new List<Vector3>();

		public Vector3 vector3;

		public Vector3 vector3_0 = Vector3.UnitY;

		public bool @bool;

		public int @int;
	}

	internal struct Struct356
	{
		public float @float;

		public float float_0;

		public float float_1;

		public float float_2;

		public float float_3;

		public Color4 color4;
	}

	internal struct Struct357
	{
		public float @float;

		public float float_0;

		public float float_1;

		public Color4 color4;

		public string @string;
	}

	internal static bool @bool;

	internal static bool bool_0 = true;

	internal static bool bool_1 = true;

	internal static bool bool_2 = true;

	internal static bool bool_3 = true;

	internal static bool bool_4 = true;

	internal static double @double = 96.0;

	internal const int @int = 200;

	internal const float @float = 1f;

	internal const long @long = 50L;

	internal const float float_0 = 0.05f;

	internal static readonly Dictionary<string, Struct355> dictionary_2 = new Dictionary<string, Struct355>(StringComparer.Ordinal)
	{
		[StringDecryptor.Decode_730()] = smethod_3887(StringDecryptor.Decode_730(), new Color4(0.75f, 0.35f, 1f), StringDecryptor.Decode_1218()),
		[StringDecryptor.Decode_729()] = smethod_3887(StringDecryptor.Decode_729(), new Color4(1f, 0.85f, 0.3f), StringDecryptor.Decode_2022()),
		[StringDecryptor.Decode_1803()] = smethod_3887(StringDecryptor.Decode_1803(), new Color4(0.3f, 0.9f, 0.85f), StringDecryptor.Decode_2023()),
		[StringDecryptor.Decode_731()] = smethod_3887(StringDecryptor.Decode_731(), new Color4(0.9f, 0.95f, 1f), StringDecryptor.Decode_1212()),
		[StringDecryptor.Decode_732()] = smethod_3887(StringDecryptor.Decode_732(), new Color4(1f, 0.95f, 0.8f), StringDecryptor.Decode_1213()),
		[StringDecryptor.Decode_922()] = smethod_3887(StringDecryptor.Decode_922(), new Color4(1f, 0.4f, 0.6f), StringDecryptor.Decode_1214()),
		[StringDecryptor.Decode_1804()] = smethod_3887(StringDecryptor.Decode_1804(), new Color4(1f, 0.4f, 0.6f), StringDecryptor.Decode_1214()),
		[StringDecryptor.Decode_1805()] = smethod_3887(StringDecryptor.Decode_1805(), new Color4(0.6f, 1f, 0.3f), StringDecryptor.Decode_1216()),
		[StringDecryptor.Decode_1813()] = smethod_3887(StringDecryptor.Decode_1813(), new Color4(0.7f, 0.85f, 1f), StringDecryptor.Decode_914()),
		[StringDecryptor.Decode_1815()] = smethod_3887(StringDecryptor.Decode_1815(), new Color4(0.85f, 0.85f, 0.85f), StringDecryptor.Decode_2024())
	};

	internal static long long_0 = -1L;

	internal static List<Class832> list_1 = new List<Class832>();

	internal static long long_1;

	internal const float float_1 = 0.4f;

	internal const int int_0 = 20;

	internal const float float_2 = 13f;

	internal const float float_3 = 9f;

	internal const float float_4 = 5f;

	internal const float float_5 = 60f;

	internal static readonly List<Struct356> list_1_0 = new List<Struct356>();

	internal static readonly List<Struct357> list_1_1 = new List<Struct357>();

	internal static readonly object @object = new object();

	internal static string @string = StringDecryptor.Decode_0();

	internal static long long_2;

	internal static readonly Dictionary<(int, int, int), (bool Solid, long Ms)> dictionary_2_0 = new Dictionary<(int, int, int), (bool, long)>();

	internal const long long_3 = 1000L;

	internal static long long_4;

	[SpecialName]
	public static bool smethod_3886()
	{
		return @bool;
	}

	internal static Struct355 smethod_3887(string P_0, Color4 P_1, string P_2)
	{
		Class1001.Struct439 @struct = Class1001.dictionary_2[P_0];
		return new Struct355(@struct.method_2501(), @struct.method_2503(), P_1, P_2);
	}

	internal static float smethod_3888(double P_0)
	{
		float num = Math.Clamp((float)((P_0 - 5.0) / 55.0), 0f, 1f);
		return 13f + -4f * num;
	}

	internal static void smethod_3889(Struct214 P_0, Class832 P_1)
	{
		Vector3 vector3_ = P_1.vector3_0;
		Vector3 vector = vector3_;
		Vector3 vector2 = Vector3.Normalize(Vector3.Cross(vector2: (MathF.Abs(vector.Y) > 0.9f) ? Vector3.UnitX : Vector3.UnitY, vector1: vector));
		Vector3 vector3 = Vector3.Cross(vector3_, vector2);
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i <= 20; i++)
		{
			float x = (float)i * (MathF.PI * 2f) / 20f;
			Vector3 vector4 = P_1.vector3 + (vector2 * MathF.Cos(x) + vector3 * MathF.Sin(x)) * 0.4f;
			float num4;
			float num5;
			bool num3 = P_0.method_1384(vector4.X, vector4.Y, vector4.Z, out num4, out num5);
			if (num3 && flag)
			{
				list_1_0.Add(new Struct356
				{
					@float = num,
					float_0 = num2,
					float_1 = num4,
					float_2 = num5,
					color4 = P_1.struct355.method_2045(),
					float_3 = 2f
				});
			}
			flag = num3;
			num = num4;
			num2 = num5;
		}
	}

	public static bool smethod_3890(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1293(), true);
			HashHelper.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			list_1 = new List<Class832>();
			lock (@object)
			{
				list_1_0.Clear();
				list_1_1.Clear();
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1293(), false);
			HashHelper.smethod_2391();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1293(), P_0);
		return true;
	}

	public static bool smethod_3891(bool P_0, bool P_1, bool P_2, bool P_3, bool P_4, double P_5, bool P_6 = true)
	{
		bool_4 = P_6;
		bool_0 = P_1;
		bool_1 = P_2;
		bool_2 = P_3;
		bool_3 = P_4;
		@double = Math.Clamp(P_5, 16.0, 256.0);
		return smethod_3890(P_0);
	}

	internal static bool smethod_3892(string P_0)
	{
		if (!(P_0 == StringDecryptor.Decode_730()))
		{
			if (P_0 == StringDecryptor.Decode_729() || P_0 == StringDecryptor.Decode_1803())
			{
				return bool_1;
			}
			return bool_2;
		}
		return bool_0;
	}

	internal static void smethod_3893()
	{
		if (!@bool)
		{
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		Struct214 valueOrDefault;
		object obj;
		if (@struct.HasValue)
		{
			valueOrDefault = @struct.GetValueOrDefault();
			long tickCount = Environment.TickCount64;
			smethod_3899(tickCount);
			Class1002.smethod_4661();
			if (tickCount - long_1 >= 50)
			{
				long_1 = tickCount;
				list_1 = smethod_3894(valueOrDefault);
			}
			if (bool_4)
			{
				(Struct355, Vector3, Vector3)? tuple = smethod_3895(valueOrDefault);
				if (tuple.HasValue)
				{
					(Struct355, Vector3, Vector3) valueOrDefault2 = tuple.GetValueOrDefault();
					obj = smethod_3896(IntPtr.Zero, valueOrDefault2.Item1, valueOrDefault2.Item2, valueOrDefault2.Item3);
					goto IL_00c7;
				}
			}
			obj = null;
			goto IL_00c7;
		}
		lock (@object)
		{
			list_1_0.Clear();
			list_1_1.Clear();
			return;
		}
		IL_00c7:
		Class832 @class = (Class832)obj;
		lock (@object)
		{
			list_1_0.Clear();
			list_1_1.Clear();
			IEnumerable<Class832> enumerable;
			if (@class != null)
			{
				enumerable = list_1.Append(@class);
			}
			else
			{
				IEnumerable<Class832> enumerable2 = list_1;
				enumerable = enumerable2;
			}
			foreach (Class832 item2 in enumerable)
			{
				if (bool_3)
				{
					bool flag = false;
					float num = 0f;
					float num2 = 0f;
					foreach (Vector3 item3 in item2.list_1)
					{
						float num4;
						float num5;
						bool num3 = valueOrDefault.method_1384(item3.X, item3.Y, item3.Z, out num4, out num5);
						if (num3 && flag)
						{
							list_1_0.Add(new Struct356
							{
								@float = num,
								float_0 = num2,
								float_1 = num4,
								float_2 = num5,
								color4 = item2.struct355.method_2045(),
								float_3 = 1f
							});
						}
						flag = num3;
						num = num4;
						num2 = num5;
					}
				}
				if (item2.@bool)
				{
					smethod_3889(valueOrDefault, item2);
				}
				if (valueOrDefault.method_1384(item2.vector3.X, item2.vector3.Y, item2.vector3.Z, out var num6, out var num7))
				{
					double num8 = valueOrDefault.method_1383(item2.vector3.X, item2.vector3.Y, item2.vector3.Z);
					string text;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					if (!item2.@bool)
					{
						text = StringDecryptor.Decode_490();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted((double)item2.@int / 20.0, StringDecryptor.Decode_1048());
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_510());
						text = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					List<Struct357> list = list_1_1;
					Struct357 item = new Struct357
					{
						@float = num6,
						float_0 = num7,
						float_1 = smethod_3888(num8),
						color4 = item2.struct355.method_2045()
					};
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item2.struct355.method_2047());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
					defaultInterpolatedStringHandler.AppendFormatted(num8, StringDecryptor.Decode_1093());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2020());
					defaultInterpolatedStringHandler.AppendFormatted(0);
					item.@string = defaultInterpolatedStringHandler.ToStringAndClear();
					list.Add(item);
				}
			}
		}
	}

	internal static List<Class832> smethod_3894(Struct214 P_0)
	{
		List<Class832> list = new List<Class832>();
		List<ClientCore.Struct28> list2 = ClientCore.smethod_196();
		Class1002.smethod_4664(list2);
		foreach (ClientCore.Struct28 item in list2)
		{
			if (dictionary_2.TryGetValue(item.method_340(), out var value) && smethod_3892(item.method_340()) && Class1002.smethod_4667(item.method_338()))
			{
				Vector3 vector = new Vector3(item.method_348(), item.method_350(), item.method_352());
				if (!(vector.Length() < 0.05f) && !(P_0.method_1383(item.method_342(), item.method_344(), item.method_346()) > @double))
				{
					list.Add(smethod_3896(item.method_338(), value, new Vector3(item.method_342(), item.method_344(), item.method_346()), vector));
				}
			}
		}
		return list;
	}

	internal static (Struct355 Kind, Vector3 Pos, Vector3 Vel)? smethod_3895(Struct214 P_0)
	{
		long tickCount = Environment.TickCount64;
		bool flag = Class879.smethod_4116(2);
		if (!flag)
		{
			long_0 = -1L;
		}
		else if (long_0 < 0)
		{
			long_0 = tickCount;
		}
		if (tickCount - long_2 > 100)
		{
			long_2 = tickCount;
			@string = Class1001.smethod_4655();
		}
		Class1001.Struct440? @struct = Class1001.smethod_4656(@string);
		if (@struct.HasValue)
		{
			Class1001.Struct440 valueOrDefault = @struct.GetValueOrDefault();
			if (dictionary_2.TryGetValue(valueOrDefault.method_2511(), out var value))
			{
				float num = valueOrDefault.method_2509();
				if (valueOrDefault.method_2513() == Class1001.Enum50.enum50)
				{
					if (Class1002.smethod_4668(valueOrDefault.method_2511()))
					{
						return null;
					}
				}
				else
				{
					if (!flag)
					{
						return null;
					}
					if (valueOrDefault.method_2513() == Class1001.Enum50.enum50_0)
					{
						float num2 = Class1001.smethod_4657(tickCount - long_0);
						if (num2 < 0.1f)
						{
							return null;
						}
						num *= num2;
					}
				}
				(float, float, float, nint)? tuple = ClientCore.smethod_690();
				(float, float)? tuple2 = ClientCore.smethod_691();
				if (!tuple.HasValue || !tuple2.HasValue)
				{
					return null;
				}
				Vector3 vector = new Vector3((float)P_0.@double, (float)P_0.double_0, (float)P_0.double_1);
				double num3 = (double)tuple2.Value.Item1 * Math.PI / 180.0;
				double num4 = (double)Math.Clamp(tuple2.Value.Item2 + valueOrDefault.method_2515(), -90f, 90f) * Math.PI / 180.0;
				Vector3 vector2 = new Vector3((float)((0.0 - Math.Sin(num3)) * Math.Cos(num4)), (float)(0.0 - Math.Sin(num4)), (float)(Math.Cos(num3) * Math.Cos(num4)));
				return (value, vector + vector2 * 0.3f, vector2 * num);
			}
		}
		return null;
	}

	internal static Class832 smethod_3896(nint P_0, Struct355 P_1, Vector3 P_2, Vector3 P_3)
	{
		Class832 @class = new Class832
		{
			nint = P_0,
			struct355 = P_1
		};
		@class.list_1.Add(P_2);
		for (int i = 1; i <= 200; i++)
		{
			int num = Math.Max(1, (int)Math.Ceiling(P_3.Length() / 0.5f));
			Vector3 vector = P_3 / num;
			bool flag = false;
			for (int j = 0; j < num; j++)
			{
				if (flag)
				{
					break;
				}
				Vector3 vector2 = P_2;
				P_2 += vector;
				flag = smethod_3898(P_2);
				if (flag)
				{
					(P_2, @class.vector3_0) = smethod_3897(vector2, P_2);
				}
			}
			@class.list_1.Add(P_2);
			@class.@int = i;
			if (flag)
			{
				@class.@bool = true;
				break;
			}
			if (P_2.Y < -128f)
			{
				break;
			}
			P_3 *= P_1.method_2043();
			P_3.Y -= P_1.method_2041();
		}
		@class.vector3 = P_2;
		return @class;
	}

	internal static (Vector3 Point, Vector3 Normal) smethod_3897(Vector3 P_0, Vector3 P_1)
	{
		Vector3 vector = P_1 - P_0;
		float num = -1f;
		int num2 = 1;
		for (int i = 0; i < 3; i++)
		{
			float num3 = i switch
			{
				1 => P_0.Y, 
				0 => P_0.X, 
				_ => P_0.Z, 
			};
			float num4 = i switch
			{
				1 => P_1.Y, 
				0 => P_1.X, 
				_ => P_1.Z, 
			};
			float num5 = num4 - num3;
			if (MathF.Floor(num3) != MathF.Floor(num4) && !(MathF.Abs(num5) < 1E-06f))
			{
				float num6 = (((num5 > 0f) ? MathF.Floor(num4) : MathF.Floor(num3)) - num3) / num5;
				if (num6 > num)
				{
					num = num6;
					num2 = i;
				}
			}
		}
		if (num < 0f)
		{
			return (Point: P_1, Normal: Vector3.UnitY);
		}
		float num7 = ((num2 switch
		{
			1 => vector.Y, 
			0 => vector.X, 
			_ => vector.Z, 
		} > 0f) ? (-1f) : 1f);
		Vector3 vector2 = num2 switch
		{
			1 => new Vector3(0f, num7, 0f), 
			0 => new Vector3(num7, 0f, 0f), 
			_ => new Vector3(0f, 0f, num7), 
		};
		return (Point: P_0 + vector * num + vector2 * 0.02f, Normal: vector2);
	}

	internal static bool smethod_3898(Vector3 P_0)
	{
		(int, int, int) key = ((int)MathF.Floor(P_0.X), (int)MathF.Floor(P_0.Y), (int)MathF.Floor(P_0.Z));
		long tickCount = Environment.TickCount64;
		if (dictionary_2_0.TryGetValue(key, out (bool, long) value) && tickCount - value.Item2 < 1000)
		{
			return value.Item1;
		}
		bool flag = !ClientCore.smethod_447(ClientCore.smethod_430(key.Item1, key.Item2, key.Item3));
		dictionary_2_0[key] = (flag, tickCount);
		return flag;
	}

	internal static void smethod_3899(long P_0)
	{
		if (P_0 - long_4 < 2000)
		{
			return;
		}
		long_4 = P_0;
		List<(int, int, int)> list = new List<(int, int, int)>();
		foreach (KeyValuePair<(int, int, int), (bool, long)> item in dictionary_2_0)
		{
			if (P_0 - item.Value.Item2 >= 1000)
			{
				list.Add(item.Key);
			}
		}
		foreach (var item2 in list)
		{
			dictionary_2_0.Remove(item2);
		}
	}

	public static void smethod_3900(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Color4 color = new Color4(0f, 0f, 0f, 0.33f);
		lock (@object)
		{
			foreach (Struct356 item3 in list_1_0)
			{
				P_0.DrawLine(item3.@float, item3.float_0, item3.float_1, item3.float_2, smethod_3902(item3.color4), item3.float_3);
			}
			foreach (Struct357 item4 in list_1_1)
			{
				float num = item4.float_1 * 0.3f;
				P_0.FillEllipse(new Vector2(item4.@float, item4.float_0), num, num, color);
				P_0.DrawEllipse(new Vector2(item4.@float, item4.float_0), num, num, smethod_3902(item4.color4), 1.5f);
				(float Width, float Height) tuple = P_0.MeasureText(item4.@string, item4.float_1);
				float item = tuple.Width;
				float item2 = tuple.Height;
				float num2 = (float)Math.Floor(item4.@float - (item + 6f) * 0.5f);
				float num3 = (float)Math.Floor(item4.float_0 - item2 - item4.float_1);
				P_0.FillRoundedRectangle(num2, num3, item + 6f, item2 + 3f, 2f, 2f, color);
				P_0.DrawText(item4.@string, num2 + 3f, num3 + 1.5f, smethod_3902(item4.color4), item4.float_1);
			}
		}
	}

	internal static void smethod_3901()
	{
		Class833 @class = Class833.smethod_3903();
		smethod_3891(NotificationState.smethod_4609(StringDecryptor.Decode_2021()), @class.property_429, @class.property_430, @class.property_431, @class.property_432, @class.property_427, @class.property_428);
	}

	[CompilerGenerated]
	internal static Color4 smethod_3902(Color4 P_0)
	{
		return new Color4(P_0.R, P_0.G, P_0.B, P_0.A * 0.55f);
	}
}
