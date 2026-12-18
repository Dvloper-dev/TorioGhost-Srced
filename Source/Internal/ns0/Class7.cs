using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;
using ns4;

namespace ns0;

public class Class7
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class8
	{
		public static readonly Class8 class8 = new Class8();

		public static Func<string, bool> func_2;

		public static Func<string, string> func_2_0;

		public static Func<KeyValuePair<string, JsonNode>, string> func_2_1;

		public static Func<string, bool> func_2_2;

		internal bool method_50(string P_0)
		{
			return P_0.Trim().Equals(StringDecryptor.Decode_237(), StringComparison.OrdinalIgnoreCase);
		}

		internal string method_51(string P_0)
		{
			return P_0.Substring(0, P_0.IndexOf('_'));
		}

		internal string method_52(KeyValuePair<string, JsonNode> P_0)
		{
			return P_0.Key;
		}

		internal bool method_53(string P_0)
		{
			return P_0.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class9
	{
		public string @string;

		internal bool method_54(string P_0)
		{
			return !P_0.Equals(@string, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class10
	{
		public JsonObject jsonObject;

		internal bool method_55(string P_0)
		{
			return smethod_43(jsonObject[P_0]);
		}
	}

	[CompilerGenerated]
	internal sealed class Class11
	{
		public string @string;

		internal int method_56(KeyValuePair<string, JsonNode> P_0)
		{
			return (!string.Equals(P_0.Key, @string, StringComparison.OrdinalIgnoreCase)) ? 1 : 0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class12
	{
		public Class7 class7;

		public JsonObject jsonObject;

		internal void method_57(object? P_0)
		{
			class7.method_25(jsonObject);
		}
	}

	internal string @string;

	internal string CardId = StringDecryptor.Decode_42();

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		StringDecryptor.Decode_75(),
		StringDecryptor.Decode_76(),
		StringDecryptor.Decode_77(),
		StringDecryptor.Decode_78(),
		StringDecryptor.Decode_79(),
		StringDecryptor.Decode_80(),
		StringDecryptor.Decode_81(),
		StringDecryptor.Decode_82(),
		StringDecryptor.Decode_83(),
		StringDecryptor.Decode_84(),
		StringDecryptor.Decode_85(),
		StringDecryptor.Decode_86(),
		StringDecryptor.Decode_87(),
		StringDecryptor.Decode_88(),
		StringDecryptor.Decode_89(),
		StringDecryptor.Decode_90(),
		StringDecryptor.Decode_91(),
		StringDecryptor.Decode_92(),
		StringDecryptor.Decode_93(),
		StringDecryptor.Decode_94(),
		StringDecryptor.Decode_95(),
		StringDecryptor.Decode_96(),
		StringDecryptor.Decode_97(),
		StringDecryptor.Decode_98(),
		StringDecryptor.Decode_99(),
		StringDecryptor.Decode_100()
	};

	internal ConcurrentDictionary<string, string> concurrentDictionary_2 = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	internal JsonObject jsonObject;

	internal JsonObject jsonObject_0;

	internal object @object = new object();

	internal Timer? timer;

	internal volatile bool @bool;

	internal const int @int = 500;

	internal static Class7? class7;

	internal static readonly (string From, string To)[] array = new(string, string)[11]
	{
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_102()),
		(StringDecryptor.Decode_103(), StringDecryptor.Decode_104()),
		(StringDecryptor.Decode_53(), StringDecryptor.Decode_54()),
		(StringDecryptor.Decode_98(), StringDecryptor.Decode_105()),
		(StringDecryptor.Decode_106(), StringDecryptor.Decode_105()),
		(StringDecryptor.Decode_107(), StringDecryptor.Decode_100()),
		(StringDecryptor.Decode_108(), StringDecryptor.Decode_109()),
		(StringDecryptor.Decode_110(), StringDecryptor.Decode_111()),
		(StringDecryptor.Decode_112(), StringDecryptor.Decode_113()),
		(StringDecryptor.Decode_114(), StringDecryptor.Decode_115()),
		(StringDecryptor.Decode_116(), StringDecryptor.Decode_117())
	};

	internal static readonly (string Section, string From, string? To)[] array_0 = new(string, string, string)[67]
	{
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_119(), StringDecryptor.Decode_120()),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_121(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_122(), null),
		(StringDecryptor.Decode_105(), StringDecryptor.Decode_123(), null),
		(StringDecryptor.Decode_105(), StringDecryptor.Decode_124(), null),
		(StringDecryptor.Decode_105(), StringDecryptor.Decode_125(), null),
		(StringDecryptor.Decode_105(), StringDecryptor.Decode_126(), null),
		(StringDecryptor.Decode_105(), StringDecryptor.Decode_127(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_129(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_130(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_131(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_132(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_133(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_134(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_135(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_136(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_137(), null),
		(StringDecryptor.Decode_128(), StringDecryptor.Decode_138(), null),
		(StringDecryptor.Decode_139(), StringDecryptor.Decode_140(), null),
		(StringDecryptor.Decode_139(), StringDecryptor.Decode_141(), null),
		(StringDecryptor.Decode_139(), StringDecryptor.Decode_142(), null),
		(StringDecryptor.Decode_139(), StringDecryptor.Decode_143(), null),
		(StringDecryptor.Decode_139(), StringDecryptor.Decode_144(), null),
		(StringDecryptor.Decode_145(), StringDecryptor.Decode_146(), null),
		(StringDecryptor.Decode_147(), StringDecryptor.Decode_148(), null),
		(StringDecryptor.Decode_147(), StringDecryptor.Decode_149(), null),
		(StringDecryptor.Decode_147(), StringDecryptor.Decode_150(), null),
		(StringDecryptor.Decode_147(), StringDecryptor.Decode_151(), null),
		(StringDecryptor.Decode_145(), StringDecryptor.Decode_152(), null),
		(StringDecryptor.Decode_145(), StringDecryptor.Decode_153(), null),
		(StringDecryptor.Decode_145(), StringDecryptor.Decode_154(), null),
		(StringDecryptor.Decode_145(), StringDecryptor.Decode_155(), null),
		(StringDecryptor.Decode_156(), StringDecryptor.Decode_155(), null),
		(StringDecryptor.Decode_157(), StringDecryptor.Decode_155(), null),
		(StringDecryptor.Decode_158(), StringDecryptor.Decode_159(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_120(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_160(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_161(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_162(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_163(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_164(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_165(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_166(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_167(), null),
		(StringDecryptor.Decode_118(), StringDecryptor.Decode_168(), null),
		(StringDecryptor.Decode_169(), StringDecryptor.Decode_170(), null),
		(StringDecryptor.Decode_171(), StringDecryptor.Decode_172(), null),
		(StringDecryptor.Decode_171(), StringDecryptor.Decode_173(), null),
		(StringDecryptor.Decode_171(), StringDecryptor.Decode_168(), null),
		(StringDecryptor.Decode_171(), StringDecryptor.Decode_174(), null),
		(StringDecryptor.Decode_175(), StringDecryptor.Decode_176(), null),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_178(), null),
		(StringDecryptor.Decode_179(), StringDecryptor.Decode_178(), null),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_180(), null),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_181(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_183(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_184(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_185(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_186(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_187(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_188(), null),
		(StringDecryptor.Decode_182(), StringDecryptor.Decode_189(), null),
		(StringDecryptor.Decode_190(), StringDecryptor.Decode_191(), null),
		(StringDecryptor.Decode_190(), StringDecryptor.Decode_192(), null),
		(StringDecryptor.Decode_190(), StringDecryptor.Decode_193(), null),
		(StringDecryptor.Decode_190(), StringDecryptor.Decode_194(), null),
		(StringDecryptor.Decode_195(), StringDecryptor.Decode_196(), null)
	};

	internal static readonly (string FromSection, string FromKey, string ToSection, string ToKey)[] array_1 = new(string, string, string, string)[12]
	{
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_155(), StringDecryptor.Decode_102(), StringDecryptor.Decode_155()),
		(StringDecryptor.Decode_53(), StringDecryptor.Decode_197(), StringDecryptor.Decode_54(), StringDecryptor.Decode_197()),
		(StringDecryptor.Decode_53(), StringDecryptor.Decode_198(), StringDecryptor.Decode_54(), StringDecryptor.Decode_198()),
		(StringDecryptor.Decode_53(), StringDecryptor.Decode_131(), StringDecryptor.Decode_54(), StringDecryptor.Decode_131()),
		(StringDecryptor.Decode_53(), StringDecryptor.Decode_137(), StringDecryptor.Decode_54(), StringDecryptor.Decode_137()),
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_199(), StringDecryptor.Decode_102(), StringDecryptor.Decode_199()),
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_200(), StringDecryptor.Decode_102(), StringDecryptor.Decode_200()),
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_157(), StringDecryptor.Decode_102(), StringDecryptor.Decode_157()),
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_201(), StringDecryptor.Decode_102(), StringDecryptor.Decode_201()),
		(StringDecryptor.Decode_101(), StringDecryptor.Decode_202(), StringDecryptor.Decode_102(), StringDecryptor.Decode_202()),
		(StringDecryptor.Decode_103(), StringDecryptor.Decode_203(), StringDecryptor.Decode_104(), StringDecryptor.Decode_203()),
		(StringDecryptor.Decode_103(), StringDecryptor.Decode_204(), StringDecryptor.Decode_104(), StringDecryptor.Decode_204())
	};

	internal static readonly (string Section, string Key, string Old, string New)[] array_2 = new(string, string, string, string)[6]
	{
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_205(), StringDecryptor.Decode_206(), StringDecryptor.Decode_207()),
		(StringDecryptor.Decode_179(), StringDecryptor.Decode_205(), StringDecryptor.Decode_206(), StringDecryptor.Decode_207()),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_208(), StringDecryptor.Decode_209(), StringDecryptor.Decode_210()),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_200(), StringDecryptor.Decode_211(), StringDecryptor.Decode_212()),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_213(), StringDecryptor.Decode_214(), StringDecryptor.Decode_215()),
		(StringDecryptor.Decode_177(), StringDecryptor.Decode_213(), StringDecryptor.Decode_216(), StringDecryptor.Decode_215())
	};

	internal static readonly (string Section, string[] Keys)[] array_3 = new(string, string[])[3]
	{
		(StringDecryptor.Decode_217(), new string[3]
		{
			StringDecryptor.Decode_218(),
			StringDecryptor.Decode_219(),
			StringDecryptor.Decode_220()
		}),
		(StringDecryptor.Decode_221(), new string[2]
		{
			StringDecryptor.Decode_218(),
			StringDecryptor.Decode_219()
		}),
		(StringDecryptor.Decode_190(), new string[3]
		{
			StringDecryptor.Decode_218(),
			StringDecryptor.Decode_219(),
			StringDecryptor.Decode_220()
		})
	};

	internal static readonly (string Section, string[] Keys)[] array_4 = new(string, string[])[2]
	{
		(StringDecryptor.Decode_222(), new string[3]
		{
			StringDecryptor.Decode_223(),
			StringDecryptor.Decode_224(),
			StringDecryptor.Decode_225()
		}),
		(StringDecryptor.Decode_175(), new string[1] { StringDecryptor.Decode_223() })
	};

	internal static readonly string string_1 = smethod_19();

	internal static readonly JsonObject jsonObject_1 = JsonNode.Parse(string_1).AsObject();

	internal static readonly object object_0 = new object();

	internal static Dictionary<string, string> dictionary_2 = new Dictionary<string, string>();

	internal static long @long;

	[CompilerGenerated]
	internal Action<string, string>? action_2;

	[CompilerGenerated]
	internal Action<string, bool>? action_2_0;

	[CompilerGenerated]
	internal Action<string, string, object>? action_3;

	[CompilerGenerated]
	internal Action<string>? action_1;

	internal static Class7? sproperty_0 => class7;

	[SpecialName]
	public string method_8()
	{
		return @string;
	}

	[SpecialName]
	public string method_9()
	{
		return Path.GetDirectoryName(@string) ?? AppContext.BaseDirectory;
	}

	[SpecialName]
	public string method_10()
	{
		return CardId;
	}

	[SpecialName]
	public static Class7 smethod_1()
	{
		return class7 ?? (class7 = new Class7(StringDecryptor.Decode_7()));
	}

	[SpecialName]
	public static void smethod_2(Class7 P_0)
	{
		class7 = P_0;
	}

	public Class7(string P_0 = "config.json")
	{
		Class1034.smethod_4768();
		class7 = this;
		if (Path.IsPathRooted(P_0))
		{
			@string = P_0;
		}
		else
		{
			string text = Path.Combine(Environment.CurrentDirectory, P_0);
			string text2 = Path.Combine(AppContext.BaseDirectory, P_0);
			if (File.Exists(text))
			{
				@string = default!;
			}
			else if (File.Exists(text2))
			{
				@string = text2;
			}
			else
			{
				@string = default!;
			}
		}
		jsonObject = new JsonObject();
		jsonObject_0 = new JsonObject();
		method_22();
		Class1034.smethod_4770(this);
	}

	public List<string> method_11()
	{
		lock (@object)
		{
			List<string> list = new List<string>();
			if (this.jsonObject[StringDecryptor.Decode_43()] is JsonObject jsonObject)
			{
				foreach (KeyValuePair<string, JsonNode> item in jsonObject)
				{
					if (!list.Contains<string>(item.Key, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(item.Key);
					}
				}
			}
			if (list.Count == 0)
			{
				list.Add(StringDecryptor.Decode_42());
			}
			return list;
		}
	}

	public bool method_12(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = P_0.Trim();
		lock (@object)
		{
			JsonObject jsonObject = this.jsonObject[StringDecryptor.Decode_43()] as JsonObject;
			if (jsonObject == null)
			{
				jsonObject = new JsonObject();
				this.jsonObject[StringDecryptor.Decode_43()] = jsonObject;
			}
			method_21();
			if (!jsonObject.ContainsKey(text) || !(jsonObject[text] is JsonObject))
			{
				jsonObject[text] = smethod_21(smethod_20(), new JsonObject());
			}
			CardId = default!;
			this.jsonObject[StringDecryptor.Decode_44()] = default!;
			jsonObject_0 = JsonNode.Parse(jsonObject[text].ToJsonString()).AsObject();
			method_27();
		}
		return true;
	}

	public bool method_13(string P_0, bool P_1 = true)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = P_0.Trim();
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char value in invalidFileNameChars)
		{
			if (text.Contains(value))
			{
				return false;
			}
		}
		lock (@object)
		{
			JsonObject jsonObject = this.jsonObject[StringDecryptor.Decode_43()] as JsonObject;
			if (jsonObject == null)
			{
				jsonObject = new JsonObject();
				this.jsonObject[StringDecryptor.Decode_43()] = jsonObject;
			}
			if (jsonObject.ContainsKey(text))
			{
				return false;
			}
			method_21();
			JsonObject jsonObject2 = (JsonObject)(jsonObject[text] = (P_1 ? JsonNode.Parse(jsonObject_0.ToJsonString()).AsObject() : smethod_20()));
			CardId = default!;
			this.jsonObject[StringDecryptor.Decode_44()] = default!;
			jsonObject_0 = JsonNode.Parse(jsonObject2.ToJsonString()).AsObject();
			method_27();
		}
		return true;
	}

	public bool method_14(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string @string = P_0.Trim();
		lock (@object)
		{
			if (!(this.jsonObject[StringDecryptor.Decode_43()] is JsonObject jsonObject))
			{
				return false;
			}
			if (!jsonObject.ContainsKey(@string))
			{
				return false;
			}
			if (string.Equals(@string, StringDecryptor.Decode_42(), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			List<string> list = method_11();
			if (list.Count <= 1)
			{
				return false;
			}
			jsonObject.Remove(@string);
			if (string.Equals(CardId, @string, StringComparison.OrdinalIgnoreCase))
			{
				string text = (CardId = list.FirstOrDefault((string text2) => !text2.Equals(@string, StringComparison.OrdinalIgnoreCase)) ?? StringDecryptor.Decode_42());
				this.jsonObject[StringDecryptor.Decode_44()] = default!;
				if (jsonObject.ContainsKey(text) && jsonObject[text] is JsonObject jsonObject2)
				{
					jsonObject_0 = JsonNode.Parse(jsonObject2.ToJsonString()).AsObject();
				}
				else
				{
					jsonObject_0 = smethod_20();
					jsonObject[text] = JsonNode.Parse(jsonObject_0.ToJsonString()).AsObject();
				}
			}
			method_27();
			return true;
		}
	}

	public bool method_15(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = P_0.Trim();
		lock (@object)
		{
			JsonObject jsonObject = this.jsonObject[StringDecryptor.Decode_43()] as JsonObject;
			if (jsonObject == null)
			{
				jsonObject = new JsonObject();
				this.jsonObject[StringDecryptor.Decode_43()] = jsonObject;
			}
			JsonObject jsonObject2 = smethod_20();
			smethod_14(jsonObject2[StringDecryptor.Decode_45()] as JsonObject);
			jsonObject[text] = jsonObject2;
			if (string.Equals(CardId, text, StringComparison.OrdinalIgnoreCase))
			{
				concurrentDictionary_2.Clear();
				jsonObject_0 = JsonNode.Parse(jsonObject2.ToJsonString()).AsObject();
			}
			method_27();
			return true;
		}
	}

	public bool method_16()
	{
		return method_15(CardId);
	}

	public bool method_17(string P_0, string P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0) || string.IsNullOrWhiteSpace(P_1))
		{
			return false;
		}
		string text = P_0.Trim();
		lock (@object)
		{
			method_21();
			JsonObject jsonObject = null;
			if (string.Equals(CardId, text, StringComparison.OrdinalIgnoreCase))
			{
				jsonObject = jsonObject_0;
			}
			else if (this.jsonObject[StringDecryptor.Decode_43()] is JsonObject jsonObject2 && jsonObject2.ContainsKey(text))
			{
				jsonObject = jsonObject2[text] as JsonObject;
			}
			if (jsonObject == null)
			{
				return false;
			}
			try
			{
				string directoryName = Path.GetDirectoryName(P_1);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				JsonObject jsonObject3 = new JsonObject();
				foreach (KeyValuePair<string, JsonNode> item in jsonObject)
				{
					if (item.Value != null && !string.Equals(item.Key, StringDecryptor.Decode_46(), StringComparison.OrdinalIgnoreCase))
					{
						jsonObject3[item.Key] = JsonNode.Parse(item.Value.ToJsonString());
					}
				}
				smethod_16(jsonObject3);
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					WriteIndented = true
				};
				File.WriteAllText(P_1, jsonObject3.ToJsonString(options));
				return true;
			}
			catch
			{
				return false;
			}
		}
	}

	public bool method_18(string P_0, out string P_1)
	{
		P_1 = string.Empty;
		if (string.IsNullOrWhiteSpace(P_0) || !File.Exists(P_0))
		{
			return false;
		}
		try
		{
			JsonObject jsonObject = JsonNode.Parse(File.ReadAllText(P_0))?.AsObject();
			if (jsonObject == null)
			{
				return false;
			}
			string text = Path.GetFileNameWithoutExtension(P_0).Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = StringDecryptor.Decode_47();
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text = text.Replace(oldChar, '_');
			}
			JsonObject jsonObject3;
			if (jsonObject.ContainsKey(StringDecryptor.Decode_45()) || jsonObject.ContainsKey(StringDecryptor.Decode_48()))
			{
				JsonObject jsonObject2 = JsonNode.Parse(jsonObject.ToJsonString()).AsObject();
				jsonObject2.Remove(StringDecryptor.Decode_46());
				jsonObject3 = smethod_21(smethod_20(), jsonObject2);
			}
			else if (jsonObject[StringDecryptor.Decode_43()] is JsonObject { Count: >0 } jsonObject4)
			{
				string propertyName = jsonObject[StringDecryptor.Decode_44()]?.GetValue<string>() ?? jsonObject4.First().Key;
				jsonObject3 = smethod_21(smethod_20(), jsonObject4[propertyName].AsObject());
			}
			else
			{
				JsonObject jsonObject5 = JsonNode.Parse(jsonObject.ToJsonString()).AsObject();
				jsonObject5.Remove(StringDecryptor.Decode_46());
				jsonObject3 = smethod_21(smethod_20(), jsonObject5);
			}
			smethod_16(jsonObject3);
			lock (@object)
			{
				JsonObject jsonObject6 = this.jsonObject[StringDecryptor.Decode_43()] as JsonObject;
				if (jsonObject6 == null)
				{
					jsonObject6 = new JsonObject();
					this.jsonObject[StringDecryptor.Decode_43()] = jsonObject6;
				}
				string text2 = default!;
				int num = 1;
				while (jsonObject6.ContainsKey(text2))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_16());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					num++;
				}
				jsonObject6[text2] = jsonObject3;
				P_1 = text2;
				CardId = text2;
				this.jsonObject[StringDecryptor.Decode_44()] = text2;
				jsonObject_0 = JsonNode.Parse(jsonObject3.ToJsonString()).AsObject();
				method_27();
				return true;
			}
		}
		catch
		{
			return false;
		}
	}

	internal static void smethod_3(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_23(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_23(item.Value as JsonObject);
		}
	}

	internal static void smethod_4(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_26(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_26(item.Value as JsonObject);
		}
	}

	internal static void smethod_5(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_27(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_27(item.Value as JsonObject);
		}
	}

	internal static void smethod_6(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_29(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_29(item.Value as JsonObject);
		}
	}

	internal static void smethod_7(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_33(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_33(item.Value as JsonObject);
		}
	}

	internal static void smethod_8(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_35(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_35(item.Value as JsonObject);
		}
	}

	internal static void smethod_9(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_41(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_41(item.Value as JsonObject);
		}
	}

	internal static void smethod_10(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_42(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_42(item.Value as JsonObject);
		}
	}

	internal static void smethod_11(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_44(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_44(item.Value as JsonObject);
		}
	}

	internal static void smethod_12(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_46(P_0);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			smethod_46(item.Value as JsonObject);
		}
	}

	internal static void smethod_13(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		smethod_14(P_0[StringDecryptor.Decode_45()] as JsonObject);
		if (!(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		foreach (KeyValuePair<string, JsonNode> item in jsonObject)
		{
			if (item.Value is JsonObject jsonObject2)
			{
				smethod_14(jsonObject2[StringDecryptor.Decode_45()] as JsonObject);
			}
		}
	}

	internal static void smethod_14(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		if (!P_0.ContainsKey(StringDecryptor.Decode_50()))
		{
			if (P_0.ContainsKey(StringDecryptor.Decode_51()) && P_0[StringDecryptor.Decode_51()] != null)
			{
				P_0[StringDecryptor.Decode_50()] = P_0[StringDecryptor.Decode_51()].DeepClone();
			}
			else if (P_0.ContainsKey(StringDecryptor.Decode_52()) && P_0[StringDecryptor.Decode_52()] != null)
			{
				P_0[StringDecryptor.Decode_50()] = P_0[StringDecryptor.Decode_52()].DeepClone();
			}
		}
		P_0.Remove(StringDecryptor.Decode_51());
		P_0.Remove(StringDecryptor.Decode_52());
		JsonNode jsonNode = P_0[StringDecryptor.Decode_53()];
		if (jsonNode != null)
		{
			string text = P_0[StringDecryptor.Decode_54()]?.GetValue<string>();
			if (string.IsNullOrEmpty(text) || text.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
			{
				P_0[StringDecryptor.Decode_54()] = jsonNode.DeepClone();
			}
			P_0.Remove(StringDecryptor.Decode_53());
		}
		foreach (string item in (from keyValuePair in P_0
			select keyValuePair.Key into text2
			where text2.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase)
			select text2).ToList())
		{
			string propertyName = item.Substring(StringDecryptor.Decode_56().Length);
			if (hashSet_1.Contains(item))
			{
				P_0.Remove(item);
				continue;
			}
			if (!P_0.ContainsKey(propertyName) && P_0[item] != null)
			{
				P_0[propertyName] = P_0[item].DeepClone();
			}
			P_0.Remove(item);
		}
		foreach (string item2 in hashSet_1)
		{
			P_0.Remove(item2);
		}
	}

	public T method_19<T>(string P_0, string P_1, T P_2 = default(T))
	{
		lock (@object)
		{
			try
			{
				JsonNode jsonNode = jsonObject[P_0]?[P_1];
				if (jsonNode != null)
				{
					T val = jsonNode.Deserialize<T>();
					if (val != null)
					{
						return val;
					}
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1060, StringDecryptor.Decode_58());
			}
			return P_2;
		}
	}

	public void method_20(string P_0, string P_1, object P_2)
	{
		lock (@object)
		{
			JsonObject jsonObject = this.jsonObject[P_0] as JsonObject;
			if (jsonObject == null)
			{
				jsonObject = new JsonObject();
				this.jsonObject[P_0] = jsonObject;
			}
			jsonObject[P_1] = JsonNode.Parse(JsonSerializer.Serialize(P_2));
		}
		method_27();
	}

	internal static void smethod_15(JsonObject? P_0)
	{
		if (P_0 == null || !(P_0[StringDecryptor.Decode_43()] is JsonObject jsonObject))
		{
			return;
		}
		string value;
		string @string = ((P_0[StringDecryptor.Decode_44()] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out value)) ? value : StringDecryptor.Decode_0());
		List<KeyValuePair<string, JsonNode>> list = jsonObject.OrderBy<KeyValuePair<string, JsonNode>, int>((KeyValuePair<string, JsonNode> keyValuePair) => (!string.Equals(keyValuePair.Key, @string, StringComparison.OrdinalIgnoreCase)) ? 1 : 0).ToList();
		(string, string[])[] array = array_4;
		for (int num = 0; num < array.Length; num++)
		{
			var (propertyName, array2) = array[num];
			foreach (KeyValuePair<string, JsonNode> item in list)
			{
				if (!(item.Value?[StringDecryptor.Decode_59()]?[propertyName] is JsonObject jsonObject2))
				{
					continue;
				}
				string[] array3 = array2;
				foreach (string text in array3)
				{
					JsonNode jsonNode = jsonObject2[text];
					if (jsonNode != null)
					{
						JsonObject jsonObject3 = P_0[propertyName] as JsonObject;
						if (jsonObject3 == null)
						{
							jsonObject3 = (JsonObject)(P_0[propertyName] = new JsonObject());
						}
						smethod_48(jsonObject3, text, jsonNode);
					}
				}
			}
		}
		foreach (KeyValuePair<string, JsonNode> item2 in jsonObject)
		{
			smethod_16(item2.Value as JsonObject);
		}
	}

	internal static void smethod_16(JsonObject? P_0)
	{
		(string, string[])[] array = array_4;
		for (int i = 0; i < array.Length; i++)
		{
			var (propertyName, array2) = array[i];
			if (P_0?[StringDecryptor.Decode_59()]?[propertyName] is JsonObject jsonObject)
			{
				string[] array3 = array2;
				foreach (string propertyName2 in array3)
				{
					jsonObject.Remove(propertyName2);
				}
			}
		}
	}

	internal void method_21()
	{
		JsonObject jsonObject = this.jsonObject[StringDecryptor.Decode_43()] as JsonObject;
		if (jsonObject == null)
		{
			jsonObject = new JsonObject();
			this.jsonObject[StringDecryptor.Decode_43()] = jsonObject;
		}
		smethod_16(jsonObject_0);
		smethod_14(jsonObject_0[StringDecryptor.Decode_45()] as JsonObject);
		jsonObject[CardId] = JsonNode.Parse(jsonObject_0.ToJsonString()).AsObject();
		this.jsonObject[StringDecryptor.Decode_44()] = CardId;
	}

	internal void method_22()
	{
		lock (@object)
		{
			JsonObject jsonObject = null;
			if (File.Exists(@string))
			{
				for (int i = 0; i < 3 && jsonObject == null; i++)
				{
					try
					{
						jsonObject = JsonNode.Parse(File.ReadAllText(@string))?.AsObject();
					}
					catch (IOException ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1199, StringDecryptor.Decode_60());
						Thread.Sleep(150);
						continue;
					}
					catch (Exception ex2)
					{
						MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_57(), 1204, StringDecryptor.Decode_60());
					}
					break;
				}
				if (jsonObject == null)
				{
					method_23();
				}
			}
			if (jsonObject != null)
			{
				smethod_13(jsonObject);
				smethod_3(jsonObject);
				smethod_12(jsonObject);
				smethod_11(jsonObject);
				smethod_10(jsonObject);
				smethod_9(jsonObject);
				smethod_7(jsonObject);
				smethod_5(jsonObject);
				smethod_6(jsonObject);
				smethod_8(jsonObject);
				smethod_4(jsonObject);
				smethod_15(jsonObject);
				if (jsonObject[StringDecryptor.Decode_43()] is JsonObject { Count: >0 } jsonObject2)
				{
					this.jsonObject = jsonObject;
					string text = jsonObject[StringDecryptor.Decode_44()]?.GetValue<string>() ?? StringDecryptor.Decode_0();
					if (!string.IsNullOrEmpty(text) && jsonObject2.ContainsKey(text) && jsonObject2[text] is JsonObject jsonObject3)
					{
						CardId = default!;
						jsonObject_0 = smethod_21(smethod_20(), jsonObject3);
					}
					else
					{
						string propertyName = (CardId = jsonObject2.First().Key);
						jsonObject_0 = smethod_21(smethod_20(), jsonObject2[propertyName].AsObject());
					}
					smethod_14(jsonObject_0[StringDecryptor.Decode_45()] as JsonObject);
				}
				else
				{
					this.jsonObject = new JsonObject();
					JsonObject jsonObject4 = new JsonObject();
					JsonObject jsonObject5 = smethod_21(smethod_20(), jsonObject);
					smethod_14(jsonObject5[StringDecryptor.Decode_45()] as JsonObject);
					jsonObject4[StringDecryptor.Decode_42()] = jsonObject5;
					this.jsonObject[StringDecryptor.Decode_44()] = StringDecryptor.Decode_42();
					this.jsonObject[StringDecryptor.Decode_43()] = jsonObject4;
					CardId = StringDecryptor.Decode_42();
					jsonObject_0 = jsonObject5;
					method_24(jsonObject4);
					smethod_15(this.jsonObject);
					method_25(this.jsonObject);
				}
			}
			else
			{
				this.jsonObject = new JsonObject();
				JsonObject jsonObject6 = new JsonObject();
				JsonObject value = smethod_20();
				jsonObject6[StringDecryptor.Decode_42()] = value;
				this.jsonObject[StringDecryptor.Decode_44()] = StringDecryptor.Decode_42();
				this.jsonObject[StringDecryptor.Decode_43()] = jsonObject6;
				CardId = StringDecryptor.Decode_42();
				jsonObject_0 = value;
				method_24(jsonObject6);
				smethod_15(this.jsonObject);
				method_25(this.jsonObject);
			}
		}
	}

	internal void method_23()
	{
		try
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
			defaultInterpolatedStringHandler.AppendFormatted(@string);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_61());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, StringDecryptor.Decode_62());
			string destFileName = defaultInterpolatedStringHandler.ToStringAndClear();
			File.Copy(@string, destFileName, overwrite: true);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1288, StringDecryptor.Decode_63());
		}
	}

	internal void method_24(JsonObject P_0)
	{
		try
		{
			string path = method_9();
			if (!Directory.Exists(path))
			{
				return;
			}
			string[] files = Directory.GetFiles(path, StringDecryptor.Decode_64());
			foreach (string path2 in files)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
				if (fileNameWithoutExtension.Equals(StringDecryptor.Decode_65(), StringComparison.OrdinalIgnoreCase) || fileNameWithoutExtension.Equals(StringDecryptor.Decode_66(), StringComparison.OrdinalIgnoreCase) || P_0.ContainsKey(fileNameWithoutExtension))
				{
					continue;
				}
				try
				{
					JsonObject jsonObject = JsonNode.Parse(File.ReadAllText(path2))?.AsObject();
					if (jsonObject != null && (jsonObject.ContainsKey(StringDecryptor.Decode_45()) || jsonObject.ContainsKey(StringDecryptor.Decode_48())))
					{
						P_0[fileNameWithoutExtension] = smethod_21(smethod_20(), jsonObject);
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1317, StringDecryptor.Decode_67());
				}
			}
		}
		catch (Exception ex2)
		{
			MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_57(), 1322, StringDecryptor.Decode_67());
		}
	}

	internal static void smethod_17(string P_0, IEnumerable<(string Key, object? Value)> values)
	{
		lock (object_0)
		{
			JsonObject jsonObject = jsonObject_1[StringDecryptor.Decode_59()] as JsonObject;
			if (jsonObject == null)
			{
				jsonObject = (JsonObject)(jsonObject_1[StringDecryptor.Decode_59()] = new JsonObject());
			}
			JsonObject jsonObject2 = jsonObject[P_0] as JsonObject;
			if (jsonObject2 == null)
			{
				jsonObject2 = (JsonObject)(jsonObject[P_0] = new JsonObject());
			}
			foreach (var (propertyName, value) in values)
			{
				if (!jsonObject2.ContainsKey(propertyName))
				{
					jsonObject2[propertyName] = JsonSerializer.SerializeToNode(value);
				}
			}
		}
	}

	internal static JsonNode? smethod_18(string P_0, string P_1)
	{
		Class1034.smethod_4768();
		lock (object_0)
		{
			return jsonObject_1[StringDecryptor.Decode_59()]?[P_0]?[P_1]?.DeepClone();
		}
	}

	internal static string smethod_19()
	{
		using Stream stream = Class1019.smethod_4722(StringDecryptor.Decode_68());
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	internal static JsonObject smethod_20()
	{
		Class1034.smethod_4768();
		lock (object_0)
		{
			return jsonObject_1.DeepClone().AsObject();
		}
	}

	internal static JsonObject smethod_21(JsonObject P_0, JsonObject P_1)
	{
		foreach (KeyValuePair<string, JsonNode> item in P_1)
		{
			if (item.Value is JsonObject jsonObject && P_0[item.Key] is JsonObject jsonObject2)
			{
				P_0[item.Key] = smethod_21(JsonNode.Parse(jsonObject2.ToJsonString()).AsObject(), JsonNode.Parse(jsonObject.ToJsonString()).AsObject());
			}
			else if (item.Value != null)
			{
				P_0[item.Key] = JsonNode.Parse(item.Value.ToJsonString());
			}
		}
		return P_0;
	}

	internal void method_25(JsonObject P_0)
	{
		if (@bool)
		{
			return;
		}
		try
		{
			smethod_13(P_0);
			smethod_3(P_0);
			smethod_12(P_0);
			smethod_11(P_0);
			smethod_10(P_0);
			smethod_9(P_0);
			smethod_7(P_0);
			smethod_5(P_0);
			smethod_6(P_0);
			smethod_8(P_0);
			smethod_4(P_0);
			smethod_15(P_0);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true
			};
			File.WriteAllText(@string, P_0.ToJsonString(options));
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1405, StringDecryptor.Decode_69());
		}
	}

	public void method_26()
	{
		lock (@object)
		{
			@bool = true;
			timer?.Dispose();
			timer = null;
		}
	}

	internal void method_27()
	{
		lock (@object)
		{
			if (!@bool)
			{
				timer?.Dispose();
				method_21();
				JsonObject jsonObject = JsonNode.Parse(this.jsonObject.ToJsonString()).AsObject();
				timer = new Timer(delegate
				{
					method_25(jsonObject);
				}, null, 500, -1);
			}
		}
	}

	public void method_28()
	{
		lock (@object)
		{
			if (!@bool)
			{
				timer?.Dispose();
				timer = null;
				method_21();
				method_25(jsonObject);
			}
		}
	}

	public void method_29()
	{
		lock (@object)
		{
			timer?.Dispose();
			timer = null;
			method_22();
		}
	}

	internal static Dictionary<string, string> smethod_22()
	{
		long tickCount = Environment.TickCount64;
		if (@long != 0L && tickCount - @long < 5000)
		{
			return dictionary_2;
		}
		try
		{
			dictionary_2 = Class887.smethod_4178() ?? new Dictionary<string, string>();
		}
		catch
		{
			dictionary_2 = new Dictionary<string, string>();
		}
		@long = tickCount;
		return dictionary_2;
	}

	public string method_30(string P_0, string P_1 = "none")
	{
		if (concurrentDictionary_2.TryGetValue(P_0, out string value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		string text = jsonObject_0[StringDecryptor.Decode_45()]?[P_0]?.GetValue<string>();
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (hashSet_1.Contains(P_0) && smethod_22().TryGetValue(P_0, out string value2) && !string.IsNullOrEmpty(value2))
		{
			concurrentDictionary_2[P_0] = value2;
			return value2;
		}
		string text2 = jsonObject_1[StringDecryptor.Decode_45()]?[P_0]?.GetValue<string>();
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		if (smethod_22().TryGetValue(P_0, out string value3) && !string.IsNullOrEmpty(value3))
		{
			concurrentDictionary_2[P_0] = value3;
			return value3;
		}
		return P_1;
	}

	public Dictionary<string, string> method_31()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (jsonObject_0[StringDecryptor.Decode_45()] is JsonObject jsonObject)
		{
			foreach (KeyValuePair<string, JsonNode> item in jsonObject)
			{
				if (item.Value == null)
				{
					continue;
				}
				try
				{
					string value = item.Value.GetValue<string>();
					if (!string.IsNullOrEmpty(value))
					{
						dictionary[item.Key] = value;
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1514, StringDecryptor.Decode_70());
				}
			}
		}
		foreach (KeyValuePair<string, string> item2 in concurrentDictionary_2)
		{
			if (!string.IsNullOrEmpty(item2.Value))
			{
				dictionary[item2.Key] = item2.Value;
			}
		}
		return dictionary;
	}

	public void method_32(string P_0, string P_1)
	{
		if (hashSet_1.Contains(P_0))
		{
			method_33(P_0, P_1);
			return;
		}
		concurrentDictionary_2.TryRemove(P_0, out string _);
		jsonObject_0[StringDecryptor.Decode_45()][P_0] = P_1;
		method_27();
		action_2?.Invoke(P_0, P_1);
	}

	public void method_33(string P_0, string P_1)
	{
		concurrentDictionary_2[P_0] = P_1;
		action_2?.Invoke(P_0, P_1);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_34(Action<string, string>? value)
	{
		Action<string, string> action = action_2;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_35(Action<string, string>? value)
	{
		Action<string, string> action = action_2;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_36(Action<string, bool>? value)
	{
		Action<string, bool> action = action_2_0;
		Action<string, bool> action2;
		do
		{
			action2 = action;
			Action<string, bool> value2 = (Action<string, bool>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_2_0, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_37(Action<string, bool>? value)
	{
		Action<string, bool> action = action_2_0;
		Action<string, bool> action2;
		do
		{
			action2 = action;
			Action<string, bool> value2 = (Action<string, bool>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_2_0, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_38(Action<string, string, object>? value)
	{
		Action<string, string, object> action = action_3;
		Action<string, string, object> action2;
		do
		{
			action2 = action;
			Action<string, string, object> value2 = (Action<string, string, object>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_3, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_39(Action<string, string, object>? value)
	{
		Action<string, string, object> action = action_3;
		Action<string, string, object> action2;
		do
		{
			action2 = action;
			Action<string, string, object> value2 = (Action<string, string, object>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_3, value2, action2);
		}
		while ((object)action != action2);
	}

	public bool method_40(string P_0, bool P_1 = false)
	{
		try
		{
			return (jsonObject_0[StringDecryptor.Decode_48()]?[P_0])?.GetValue<bool>() ?? (jsonObject_1[StringDecryptor.Decode_48()]?[P_0])?.GetValue<bool>() ?? P_1;
		}
		catch
		{
			return P_1;
		}
	}

	public void method_41(string P_0, bool P_1)
	{
		jsonObject_0[StringDecryptor.Decode_48()][P_0] = P_1;
		method_27();
		action_2_0?.Invoke(P_0, P_1);
	}

	public T method_42<T>(string P_0, string P_1, T P_2 = default(T))
	{
		try
		{
			JsonNode jsonNode = jsonObject_0[StringDecryptor.Decode_59()]?[P_0]?[P_1];
			if (jsonNode != null)
			{
				T val = jsonNode.Deserialize<T>();
				if (val != null)
				{
					return val;
				}
			}
			JsonNode jsonNode2 = smethod_18(P_0, P_1);
			if (jsonNode2 != null)
			{
				T val2 = jsonNode2.Deserialize<T>();
				if (val2 != null)
				{
					return val2;
				}
			}
			return P_2;
		}
		catch
		{
			return P_2;
		}
	}

	public object? method_43(string P_0, string P_1, bool P_2 = false)
	{
		try
		{
			JsonNode jsonNode = jsonObject_0[StringDecryptor.Decode_59()]?[P_0]?[P_1];
			if (jsonNode == null && P_2)
			{
				jsonNode = smethod_18(P_0, P_1);
			}
			if (jsonNode is JsonValue jsonValue)
			{
				if (jsonValue.TryGetValue<bool>(out var value))
				{
					return value;
				}
				if (jsonValue.TryGetValue<double>(out var value2))
				{
					return value2;
				}
				if (jsonValue.TryGetValue<int>(out var value3))
				{
					return value3;
				}
				if (jsonValue.TryGetValue<string>(out string value4))
				{
					return value4;
				}
			}
			return jsonNode;
		}
		catch
		{
			return null;
		}
	}

	public List<string> method_44()
	{
		List<string> list = new List<string>();
		try
		{
			if (jsonObject_0[StringDecryptor.Decode_45()] is JsonObject jsonObject)
			{
				foreach (KeyValuePair<string, JsonNode> item in jsonObject)
				{
					string text = item.Value?.GetValue<string>();
					if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
					{
						list.Add(item.Key);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1631, StringDecryptor.Decode_71());
		}
		return list;
	}

	public List<string> method_45(string P_0)
	{
		List<string> list = new List<string>();
		try
		{
			if (jsonObject_0[StringDecryptor.Decode_59()]?[P_0] is JsonObject jsonObject)
			{
				foreach (KeyValuePair<string, JsonNode> item in jsonObject)
				{
					list.Add(item.Key);
				}
			}
			if (smethod_20()[StringDecryptor.Decode_59()]?[P_0] is JsonObject jsonObject2)
			{
				foreach (KeyValuePair<string, JsonNode> item2 in jsonObject2)
				{
					if (!list.Contains(item2.Key))
					{
						list.Add(item2.Key);
					}
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 1646, StringDecryptor.Decode_72());
		}
		return list;
	}

	public void method_46(string P_0, string P_1, object P_2)
	{
		JsonObject jsonObject = jsonObject_0[StringDecryptor.Decode_59()].AsObject();
		if (!jsonObject.ContainsKey(P_0))
		{
			jsonObject[P_0] = new JsonObject();
		}
		JsonNode? jsonNode = jsonObject[P_0];
		JsonNode value = ((P_2 is bool flag) ? ((JsonNode)flag) : ((P_2 is int num) ? ((JsonNode)num) : ((P_2 is long num2) ? ((JsonNode)num2) : ((P_2 is float num3) ? ((JsonNode)num3) : ((P_2 is double num4) ? ((JsonNode)num4) : ((!(P_2 is string text)) ? JsonNode.Parse(JsonSerializer.Serialize(P_2)) : ((JsonNode?)text)))))));
		jsonNode[P_1] = value;
		method_27();
		action_3?.Invoke(P_0, P_1, P_2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_47(Action<string>? value)
	{
		Action<string> action = action_1;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_48(Action<string>? value)
	{
		Action<string> action = action_1;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	public bool method_49(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = P_0.Trim().ToLowerInvariant().Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0())
			.Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0());
		lock (@object)
		{
			JsonObject jsonObject = smethod_20();
			JsonObject jsonObject2 = jsonObject[StringDecryptor.Decode_59()] as JsonObject;
			JsonObject jsonObject3 = jsonObject_0[StringDecryptor.Decode_59()] as JsonObject;
			if (jsonObject3 == null)
			{
				jsonObject3 = new JsonObject();
				jsonObject_0[StringDecryptor.Decode_59()] = jsonObject3;
			}
			string text2 = null;
			if (jsonObject2 != null)
			{
				foreach (KeyValuePair<string, JsonNode> item in jsonObject2)
				{
					if (item.Key.ToLowerInvariant().Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0()) == text)
					{
						text2 = item.Key;
						break;
					}
				}
			}
			if (text2 != null && jsonObject2[text2] != null)
			{
				string propertyName = text2;
				foreach (KeyValuePair<string, JsonNode> item2 in jsonObject3)
				{
					if (item2.Key.ToLowerInvariant().Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0()) == text)
					{
						propertyName = item2.Key;
						break;
					}
				}
				jsonObject3[propertyName] = JsonNode.Parse(jsonObject2[text2].ToJsonString());
			}
			if (jsonObject[StringDecryptor.Decode_45()] is JsonObject jsonObject4)
			{
				foreach (KeyValuePair<string, JsonNode> item3 in jsonObject4)
				{
					if (item3.Key.ToLowerInvariant().Replace(StringDecryptor.Decode_73(), StringDecryptor.Decode_0()).Replace(StringDecryptor.Decode_74(), StringDecryptor.Decode_0()) == text)
					{
						method_32(item3.Key, item3.Value?.GetValue<string>() ?? StringDecryptor.Decode_55());
					}
				}
			}
			method_27();
			action_1?.Invoke(P_0);
			return true;
		}
	}

	[CompilerGenerated]
	internal static void smethod_23(JsonObject? P_0)
	{
		if (P_0?[StringDecryptor.Decode_59()] is JsonObject jsonObject && jsonObject[StringDecryptor.Decode_145()] is JsonObject jsonObject2 && jsonObject2.ContainsKey(StringDecryptor.Decode_226()))
		{
			bool flag = smethod_24(jsonObject2[StringDecryptor.Decode_226()]);
			int num = smethod_25(jsonObject2[StringDecryptor.Decode_227()]);
			JsonObject jsonObject3 = jsonObject[StringDecryptor.Decode_228()] as JsonObject;
			if (jsonObject3 == null)
			{
				jsonObject3 = new JsonObject();
				jsonObject[StringDecryptor.Decode_228()] = jsonObject3;
			}
			jsonObject3[StringDecryptor.Decode_229()] = ((num != 1) ? 1 : 0);
			if (jsonObject2.ContainsKey(StringDecryptor.Decode_230()))
			{
				jsonObject3[StringDecryptor.Decode_230()] = smethod_24(jsonObject2[StringDecryptor.Decode_230()]);
			}
			if (jsonObject2.ContainsKey(StringDecryptor.Decode_231()))
			{
				jsonObject3[StringDecryptor.Decode_231()] = smethod_24(jsonObject2[StringDecryptor.Decode_231()]);
			}
			if (P_0[StringDecryptor.Decode_48()] is JsonObject jsonObject4 && !jsonObject4.ContainsKey(StringDecryptor.Decode_228()))
			{
				jsonObject4[StringDecryptor.Decode_228()] = flag && smethod_24(jsonObject4[StringDecryptor.Decode_145()]);
			}
			jsonObject2.Remove(StringDecryptor.Decode_226());
			jsonObject2.Remove(StringDecryptor.Decode_227());
		}
	}

	[CompilerGenerated]
	internal static bool smethod_24(JsonNode? P_0)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? false;
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	internal static int smethod_25(JsonNode? P_0)
	{
		try
		{
			return P_0?.GetValue<int>() ?? 0;
		}
		catch
		{
			return 0;
		}
	}

	[CompilerGenerated]
	internal static void smethod_26(JsonObject? P_0)
	{
		if (P_0?[StringDecryptor.Decode_59()]?[StringDecryptor.Decode_232()] is JsonObject jsonObject && jsonObject.ContainsKey(StringDecryptor.Decode_233()))
		{
			bool flag;
			try
			{
				flag = jsonObject[StringDecryptor.Decode_233()]?.GetValue<bool>() ?? true;
			}
			catch
			{
				flag = true;
			}
			if (!flag)
			{
				jsonObject[StringDecryptor.Decode_234()] = Math.Round(5.699999809265137, 2);
			}
			jsonObject.Remove(StringDecryptor.Decode_233());
		}
	}

	[CompilerGenerated]
	internal static void smethod_27(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		JsonObject jsonObject = P_0[StringDecryptor.Decode_48()] as JsonObject;
		JsonObject jsonObject2 = P_0[StringDecryptor.Decode_59()] as JsonObject;
		JsonObject jsonObject3 = jsonObject2?[StringDecryptor.Decode_145()] as JsonObject;
		JsonObject jsonObject4 = jsonObject2?[StringDecryptor.Decode_156()] as JsonObject;
		bool flag = smethod_28(jsonObject?[StringDecryptor.Decode_156()], false);
		bool flag2 = jsonObject3?.ContainsKey(StringDecryptor.Decode_235()) ?? false;
		if (flag || (!flag2 && jsonObject3 != null))
		{
			List<string> list = new List<string>();
			if (flag ? smethod_28(jsonObject?[StringDecryptor.Decode_145()], false) : smethod_28(jsonObject3?[StringDecryptor.Decode_236()], true))
			{
				list.Add(StringDecryptor.Decode_237());
			}
			if (flag || smethod_28(jsonObject3?[StringDecryptor.Decode_238()], false))
			{
				if (smethod_28(jsonObject4?[StringDecryptor.Decode_239()], true))
				{
					list.Add(StringDecryptor.Decode_239());
				}
				if (smethod_28(jsonObject4?[StringDecryptor.Decode_240()], true))
				{
					list.Add(StringDecryptor.Decode_240());
				}
				if (smethod_28(jsonObject4?[StringDecryptor.Decode_241()], true))
				{
					list.Add(StringDecryptor.Decode_242());
				}
				if (smethod_28(jsonObject4?[StringDecryptor.Decode_243()], true))
				{
					list.Add(StringDecryptor.Decode_244());
				}
				if (smethod_28(jsonObject4?[StringDecryptor.Decode_245()], true))
				{
					list.Add(StringDecryptor.Decode_245());
				}
				if (smethod_28(jsonObject4?[StringDecryptor.Decode_246()], false))
				{
					list.Add(StringDecryptor.Decode_247());
				}
			}
			if (jsonObject3 == null && jsonObject2 != null)
			{
				jsonObject3 = new JsonObject();
				jsonObject2[StringDecryptor.Decode_145()] = jsonObject3;
			}
			if (jsonObject3 != null)
			{
				jsonObject3[StringDecryptor.Decode_235()] = string.Join(StringDecryptor.Decode_248(), list);
			}
			if (flag && jsonObject != null)
			{
				jsonObject[StringDecryptor.Decode_145()] = true;
			}
		}
		jsonObject?.Remove(StringDecryptor.Decode_156());
		jsonObject3?.Remove(StringDecryptor.Decode_236());
		jsonObject3?.Remove(StringDecryptor.Decode_238());
		jsonObject2?.Remove(StringDecryptor.Decode_156());
	}

	[CompilerGenerated]
	internal static bool smethod_28(JsonNode? P_0, bool P_1)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? P_1;
		}
		catch
		{
			return P_1;
		}
	}

	[CompilerGenerated]
	internal static void smethod_29(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		JsonObject jsonObject = P_0[StringDecryptor.Decode_48()] as JsonObject;
		JsonObject jsonObject2 = P_0[StringDecryptor.Decode_59()] as JsonObject;
		JsonObject jsonObject3 = jsonObject2?[StringDecryptor.Decode_145()] as JsonObject;
		if (jsonObject3 != null && jsonObject3.ContainsKey(StringDecryptor.Decode_249()))
		{
			bool flag = smethod_30(jsonObject3[StringDecryptor.Decode_249()], false);
			if (flag)
			{
				int num = smethod_31(jsonObject3[StringDecryptor.Decode_229()], 0);
				bool flag2 = (uint)num <= 1u;
				flag = flag2;
			}
			if (flag)
			{
				jsonObject3[StringDecryptor.Decode_229()] = 2;
			}
			jsonObject3.Remove(StringDecryptor.Decode_249());
		}
		JsonObject jsonObject4 = jsonObject2?[StringDecryptor.Decode_228()] as JsonObject;
		bool flag3 = jsonObject?.ContainsKey(StringDecryptor.Decode_228()) ?? false;
		if (jsonObject4 == null && !flag3)
		{
			return;
		}
		bool flag4 = smethod_30(jsonObject?[StringDecryptor.Decode_228()], false);
		if (jsonObject3 == null && jsonObject2 != null && (jsonObject4 != null || flag4))
		{
			jsonObject3 = new JsonObject();
			jsonObject2[StringDecryptor.Decode_145()] = jsonObject3;
		}
		if (jsonObject3 != null && jsonObject4 != null)
		{
			if (flag4 || !jsonObject3.ContainsKey(StringDecryptor.Decode_230()))
			{
				jsonObject3[StringDecryptor.Decode_230()] = smethod_30(jsonObject4[StringDecryptor.Decode_230()], false);
			}
			if (flag4)
			{
				int num2 = Math.Clamp(smethod_31(jsonObject4[StringDecryptor.Decode_229()], 0), 0, 2);
				jsonObject3[StringDecryptor.Decode_229()] = 3 + num2;
				double num3 = smethod_32(jsonObject4[StringDecryptor.Decode_250()], 0.45);
				jsonObject3[StringDecryptor.Decode_201()] = num3 >= 0.01;
				jsonObject3[StringDecryptor.Decode_250()] = num3;
				if (num2 == 0)
				{
					jsonObject3[StringDecryptor.Decode_251()] = smethod_30(jsonObject4[StringDecryptor.Decode_252()], true);
				}
				if (jsonObject4.ContainsKey(StringDecryptor.Decode_253()))
				{
					jsonObject3[StringDecryptor.Decode_253()] = smethod_32(jsonObject4[StringDecryptor.Decode_253()], 1.5);
				}
				if (jsonObject4.ContainsKey(StringDecryptor.Decode_254()))
				{
					jsonObject3[StringDecryptor.Decode_254()] = smethod_30(jsonObject4[StringDecryptor.Decode_254()], false);
				}
				if (jsonObject4.ContainsKey(StringDecryptor.Decode_231()))
				{
					jsonObject3[StringDecryptor.Decode_231()] = smethod_30(jsonObject4[StringDecryptor.Decode_231()], false);
				}
			}
		}
		if (flag4 && jsonObject3 != null)
		{
			if (jsonObject4 == null)
			{
				jsonObject3[StringDecryptor.Decode_229()] = 3;
			}
			string text = jsonObject3[StringDecryptor.Decode_235()]?.GetValue<string>() ?? StringDecryptor.Decode_0();
			if (!text.Split(',').Any((string text2) => text2.Trim().Equals(StringDecryptor.Decode_237(), StringComparison.OrdinalIgnoreCase)))
			{
				jsonObject3[StringDecryptor.Decode_235()] = (string.IsNullOrWhiteSpace(text) ? StringDecryptor.Decode_237() : (StringDecryptor.Decode_255() + text));
			}
			if (jsonObject != null)
			{
				jsonObject[StringDecryptor.Decode_145()] = true;
			}
		}
		jsonObject?.Remove(StringDecryptor.Decode_228());
		jsonObject2?.Remove(StringDecryptor.Decode_228());
	}

	[CompilerGenerated]
	internal static bool smethod_30(JsonNode? P_0, bool P_1)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? P_1;
		}
		catch
		{
			return P_1;
		}
	}

	[CompilerGenerated]
	internal static int smethod_31(JsonNode? P_0, int P_1)
	{
		try
		{
			return P_0?.GetValue<int>() ?? P_1;
		}
		catch
		{
			try
			{
				return (int)(P_0?.GetValue<double>() ?? ((double)P_1));
			}
			catch
			{
				return P_1;
			}
		}
	}

	[CompilerGenerated]
	internal static double smethod_32(JsonNode? P_0, double P_1)
	{
		try
		{
			return P_0?.GetValue<double>() ?? P_1;
		}
		catch
		{
			return P_1;
		}
	}

	[CompilerGenerated]
	internal static void smethod_33(JsonObject? P_0)
	{
		if (!(P_0?[StringDecryptor.Decode_48()] is JsonObject jsonObject))
		{
			return;
		}
		(string, string)[] array = Class7.array;
		for (int i = 0; i < array.Length; i++)
		{
			var (propertyName, propertyName2) = array[i];
			if (jsonObject.ContainsKey(propertyName))
			{
				jsonObject[propertyName2] = smethod_34(jsonObject[propertyName2]) || smethod_34(jsonObject[propertyName]);
				jsonObject.Remove(propertyName);
			}
		}
	}

	[CompilerGenerated]
	internal static bool smethod_34(JsonNode? P_0)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? false;
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	internal static void smethod_35(JsonObject? P_0)
	{
		if (!(P_0?[StringDecryptor.Decode_59()] is JsonObject jsonObject))
		{
			return;
		}
		if (jsonObject[StringDecryptor.Decode_94()] is JsonObject jsonObject2)
		{
			if (jsonObject2.ContainsKey(StringDecryptor.Decode_256()) || jsonObject2.ContainsKey(StringDecryptor.Decode_257()) || jsonObject2.ContainsKey(StringDecryptor.Decode_258()))
			{
				if (!smethod_36(jsonObject2[StringDecryptor.Decode_256()], false))
				{
					string[] array = new string[2]
					{
						StringDecryptor.Decode_259(),
						StringDecryptor.Decode_260()
					};
					foreach (string text in array)
					{
						JsonNode jsonNode = jsonObject2[text + StringDecryptor.Decode_261()] ?? JsonValue.Create((text == StringDecryptor.Decode_259()) ? 13.4 : 20.0);
						jsonObject2[text + StringDecryptor.Decode_262()] = jsonNode.DeepClone();
						jsonObject2[text + StringDecryptor.Decode_263()] = jsonNode.DeepClone();
					}
				}
				jsonObject2.Remove(StringDecryptor.Decode_256());
				jsonObject2.Remove(StringDecryptor.Decode_257());
				jsonObject2.Remove(StringDecryptor.Decode_258());
			}
			smethod_37(jsonObject2, StringDecryptor.Decode_264(), StringDecryptor.Decode_265(), 1.6);
			smethod_40(jsonObject2);
		}
		if (jsonObject[StringDecryptor.Decode_190()] is JsonObject jsonObject3)
		{
			smethod_40(jsonObject3);
		}
		if (jsonObject[StringDecryptor.Decode_266()] is JsonObject jsonObject4)
		{
			smethod_40(jsonObject4);
		}
		if (jsonObject[StringDecryptor.Decode_118()] is JsonObject jsonObject5)
		{
			smethod_39(jsonObject5, StringDecryptor.Decode_267());
		}
		if (jsonObject[StringDecryptor.Decode_268()] is JsonObject jsonObject6)
		{
			smethod_38(jsonObject6, StringDecryptor.Decode_256(), StringDecryptor.Decode_269(), StringDecryptor.Decode_270(), StringDecryptor.Decode_271(), 12.0);
			smethod_39(jsonObject6, StringDecryptor.Decode_272());
			if (jsonObject6.ContainsKey(StringDecryptor.Decode_273()) || jsonObject6.ContainsKey(StringDecryptor.Decode_274()))
			{
				string text2 = jsonObject6[StringDecryptor.Decode_274()]?.ToString() ?? StringDecryptor.Decode_0();
				JsonObject jsonObject7 = jsonObject6;
				string text3;
				if (!smethod_36(jsonObject6[StringDecryptor.Decode_273()], true))
				{
					text3 = StringDecryptor.Decode_275();
				}
				else
				{
					string text4;
					if ((text2 == StringDecryptor.Decode_276() || text2 == StringDecryptor.Decode_277()) ? true : false)
					{
						text4 = StringDecryptor.Decode_278();
					}
					else
					{
						bool flag = ((text2 == StringDecryptor.Decode_279() || text2 == StringDecryptor.Decode_280()) ? true : false);
						text4 = (flag ? StringDecryptor.Decode_282() : StringDecryptor.Decode_281());
					}
					text3 = text4;
				}
				jsonObject7[StringDecryptor.Decode_283()] = text3;
				jsonObject6.Remove(StringDecryptor.Decode_273());
				jsonObject6.Remove(StringDecryptor.Decode_274());
			}
		}
		if (jsonObject[StringDecryptor.Decode_217()] is JsonObject jsonObject8)
		{
			smethod_38(jsonObject8, StringDecryptor.Decode_256(), StringDecryptor.Decode_269(), StringDecryptor.Decode_270(), StringDecryptor.Decode_271(), 13.4);
		}
		if (jsonObject[StringDecryptor.Decode_182()] is JsonObject jsonObject9)
		{
			smethod_38(jsonObject9, StringDecryptor.Decode_284(), StringDecryptor.Decode_132(), StringDecryptor.Decode_285(), StringDecryptor.Decode_286(), 150.0);
		}
		if (jsonObject[StringDecryptor.Decode_105()] is JsonObject jsonObject10)
		{
			smethod_38(jsonObject10, StringDecryptor.Decode_256(), StringDecryptor.Decode_132(), StringDecryptor.Decode_287(), StringDecryptor.Decode_288(), 150.0);
		}
		if (jsonObject[StringDecryptor.Decode_221()] is JsonObject jsonObject11)
		{
			smethod_38(jsonObject11, StringDecryptor.Decode_256(), StringDecryptor.Decode_289(), StringDecryptor.Decode_287(), StringDecryptor.Decode_288(), 0.075);
		}
		if (jsonObject[StringDecryptor.Decode_290()] is JsonObject jsonObject12)
		{
			smethod_38(jsonObject12, StringDecryptor.Decode_291(), StringDecryptor.Decode_292(), StringDecryptor.Decode_293(), StringDecryptor.Decode_294(), 0.085);
		}
		if (jsonObject[StringDecryptor.Decode_295()] is JsonObject jsonObject13)
		{
			smethod_37(jsonObject13, StringDecryptor.Decode_296(), StringDecryptor.Decode_297(), 20.0);
		}
		if (jsonObject[StringDecryptor.Decode_54()] is JsonObject jsonObject14 && jsonObject14.ContainsKey(StringDecryptor.Decode_298()))
		{
			if (jsonObject14[StringDecryptor.Decode_298()]?.ToString() != StringDecryptor.Decode_299())
			{
				jsonObject14[StringDecryptor.Decode_300()] = 730;
			}
			jsonObject14.Remove(StringDecryptor.Decode_298());
		}
		if (jsonObject[StringDecryptor.Decode_179()] is JsonObject jsonObject15 && (jsonObject15.ContainsKey(StringDecryptor.Decode_301()) || jsonObject15.ContainsKey(StringDecryptor.Decode_302())))
		{
			jsonObject15[StringDecryptor.Decode_303()] = ((!smethod_36(jsonObject15[StringDecryptor.Decode_301()], true)) ? StringDecryptor.Decode_275() : (smethod_36(jsonObject15[StringDecryptor.Decode_302()], true) ? StringDecryptor.Decode_305() : StringDecryptor.Decode_304()));
			jsonObject15.Remove(StringDecryptor.Decode_301());
			jsonObject15.Remove(StringDecryptor.Decode_302());
		}
		if (jsonObject[StringDecryptor.Decode_145()] is JsonObject jsonObject16)
		{
			smethod_37(jsonObject16, StringDecryptor.Decode_254(), StringDecryptor.Decode_306(), 1.0);
			smethod_37(jsonObject16, StringDecryptor.Decode_201(), StringDecryptor.Decode_250(), 0.35);
		}
	}

	[CompilerGenerated]
	internal static bool smethod_36(JsonNode? P_0, bool P_1)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? P_1;
		}
		catch
		{
			return P_1;
		}
	}

	[CompilerGenerated]
	internal static void smethod_37(JsonObject P_0, string P_1, string P_2, double P_3)
	{
		if (P_0.ContainsKey(P_1))
		{
			if (!smethod_36(P_0[P_1], false))
			{
				P_0[P_2] = 0.0;
			}
			else if (!P_0.ContainsKey(P_2))
			{
				P_0[P_2] = P_3;
			}
			P_0.Remove(P_1);
		}
	}

	[CompilerGenerated]
	internal static void smethod_38(JsonObject P_0, string P_1, string P_2, string P_3, string P_4, double P_5)
	{
		if (P_0.ContainsKey(P_1) || P_0.ContainsKey(P_2))
		{
			if (!smethod_36(P_0[P_1], false))
			{
				JsonNode jsonNode = P_0[P_2] ?? JsonValue.Create(P_5);
				P_0[P_3] = jsonNode.DeepClone();
				P_0[P_4] = jsonNode.DeepClone();
			}
			P_0.Remove(P_1);
			P_0.Remove(P_2);
		}
	}

	[CompilerGenerated]
	internal static void smethod_39(JsonObject P_0, string P_1)
	{
		if (P_0.ContainsKey(StringDecryptor.Decode_172()) || P_0.ContainsKey(P_1))
		{
			P_0[StringDecryptor.Decode_307()] = ((!smethod_36(P_0[StringDecryptor.Decode_172()], false)) ? StringDecryptor.Decode_275() : (smethod_36(P_0[P_1], false) ? StringDecryptor.Decode_309() : StringDecryptor.Decode_308()));
			P_0.Remove(StringDecryptor.Decode_172());
			P_0.Remove(P_1);
		}
	}

	[CompilerGenerated]
	internal static void smethod_40(JsonObject P_0)
	{
		if (P_0.ContainsKey(StringDecryptor.Decode_310()) || P_0.ContainsKey(StringDecryptor.Decode_311()))
		{
			P_0[StringDecryptor.Decode_312()] = ((!smethod_36(P_0[StringDecryptor.Decode_310()], true)) ? StringDecryptor.Decode_275() : (smethod_36(P_0[StringDecryptor.Decode_311()], false) ? StringDecryptor.Decode_281() : StringDecryptor.Decode_313()));
			P_0.Remove(StringDecryptor.Decode_310());
			P_0.Remove(StringDecryptor.Decode_311());
		}
	}

	[CompilerGenerated]
	internal static void smethod_41(JsonObject? P_0)
	{
		if (!(P_0?[StringDecryptor.Decode_59()] is JsonObject jsonObject))
		{
			return;
		}
		(string, string, string, string)[] array = array_1;
		for (int i = 0; i < array.Length; i++)
		{
			var (propertyName, propertyName2, propertyName3, propertyName4) = array[i];
			if (jsonObject[propertyName] is JsonObject jsonObject2 && jsonObject2.ContainsKey(propertyName2))
			{
				JsonObject jsonObject3 = jsonObject[propertyName3] as JsonObject;
				if (jsonObject3 == null)
				{
					jsonObject3 = (JsonObject)(jsonObject[propertyName3] = new JsonObject());
				}
				if (!jsonObject3.ContainsKey(propertyName4))
				{
					jsonObject3[propertyName4] = jsonObject2[propertyName2]?.DeepClone();
				}
				jsonObject2.Remove(propertyName2);
			}
		}
		(string, string, string)[] array2 = array_0;
		for (int i = 0; i < array2.Length; i++)
		{
			var (propertyName5, propertyName6, text) = array2[i];
			if (jsonObject[propertyName5] is JsonObject jsonObject4 && jsonObject4.ContainsKey(propertyName6))
			{
				if (text != null && !jsonObject4.ContainsKey(text))
				{
					jsonObject4[text] = jsonObject4[propertyName6]?.DeepClone();
				}
				jsonObject4.Remove(propertyName6);
			}
		}
		(string, string, string, string)[] array3 = array_2;
		for (int i = 0; i < array3.Length; i++)
		{
			var (propertyName7, propertyName8, text2, text3) = array3[i];
			if (jsonObject[propertyName7] is JsonObject jsonObject5 && jsonObject5[propertyName8] is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value) && value == text2)
			{
				jsonObject5[propertyName8] = text3;
			}
		}
		if (jsonObject[StringDecryptor.Decode_314()] is JsonObject jsonObject6 && jsonObject6.ContainsKey(StringDecryptor.Decode_238()))
		{
			bool value2 = default(bool);
			bool flag = jsonObject6[StringDecryptor.Decode_238()] is JsonValue jsonValue2 && jsonValue2.TryGetValue<bool>(out value2) && value2;
			if (!jsonObject6.ContainsKey(StringDecryptor.Decode_235()))
			{
				jsonObject6[StringDecryptor.Decode_235()] = (flag ? StringDecryptor.Decode_315() : StringDecryptor.Decode_237());
			}
			jsonObject6.Remove(StringDecryptor.Decode_238());
		}
	}

	[CompilerGenerated]
	internal static void smethod_42(JsonObject? P_0)
	{
		if (!(P_0?[StringDecryptor.Decode_59()] is JsonObject jsonObject))
		{
			return;
		}
		(string, string[])[] array = array_3;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string[]) tuple = array[i];
			string item = tuple.Item1;
			string[] item2 = tuple.Item2;
			JsonNode jsonNode = jsonObject[item];
			JsonObject jsonObject2 = jsonNode as JsonObject;
			if (jsonObject2 != null && item2.Any(jsonObject2.ContainsKey))
			{
				List<string> list = (from text in item2
					where smethod_43(jsonObject2[text])
					select text.Substring(0, text.IndexOf('_'))).ToList();
				if (list.Count > 0)
				{
					jsonObject2[StringDecryptor.Decode_127()] = true;
					jsonObject2[StringDecryptor.Decode_316()] = string.Join(StringDecryptor.Decode_248(), list);
				}
				string[] array2 = item2;
				foreach (string propertyName in array2)
				{
					jsonObject2.Remove(propertyName);
				}
			}
		}
	}

	[CompilerGenerated]
	internal static bool smethod_43(JsonNode? P_0)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? false;
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	internal static void smethod_44(JsonObject? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		JsonObject jsonObject = P_0[StringDecryptor.Decode_48()] as JsonObject;
		JsonObject jsonObject2 = P_0[StringDecryptor.Decode_59()] as JsonObject;
		JsonObject jsonObject3 = P_0[StringDecryptor.Decode_45()] as JsonObject;
		if ((jsonObject == null || !jsonObject.ContainsKey(StringDecryptor.Decode_317())) && (jsonObject2 == null || !jsonObject2.ContainsKey(StringDecryptor.Decode_317())) && (jsonObject3 == null || !jsonObject3.ContainsKey(StringDecryptor.Decode_317())))
		{
			return;
		}
		bool flag = smethod_45(jsonObject?[StringDecryptor.Decode_317()]);
		bool flag2 = smethod_45(jsonObject?[StringDecryptor.Decode_318()]);
		if (flag && !flag2 && jsonObject != null && jsonObject2 != null)
		{
			jsonObject[StringDecryptor.Decode_318()] = true;
			JsonObject jsonObject4 = jsonObject2[StringDecryptor.Decode_318()] as JsonObject;
			if (jsonObject4 == null)
			{
				jsonObject4 = new JsonObject();
				jsonObject2[StringDecryptor.Decode_318()] = jsonObject4;
			}
			jsonObject4[StringDecryptor.Decode_319()] = StringDecryptor.Decode_317();
			if (jsonObject2[StringDecryptor.Decode_317()] is JsonObject jsonObject5)
			{
				JsonNode jsonNode = jsonObject5[StringDecryptor.Decode_135()];
				if (jsonNode != null)
				{
					jsonObject4[StringDecryptor.Decode_320()] = jsonNode.DeepClone();
				}
				JsonNode jsonNode2 = jsonObject5[StringDecryptor.Decode_321()];
				if (jsonNode2 != null)
				{
					jsonObject4[StringDecryptor.Decode_321()] = jsonNode2.DeepClone();
				}
			}
		}
		JsonNode jsonNode3 = jsonObject3?[StringDecryptor.Decode_317()];
		if (jsonNode3 != null)
		{
			string text = jsonNode3.ToString();
			string text2 = jsonObject3[StringDecryptor.Decode_318()]?.ToString() ?? StringDecryptor.Decode_55();
			if (text.Length > 0 && text != StringDecryptor.Decode_55() && (text2.Length == 0 || text2 == StringDecryptor.Decode_55()))
			{
				jsonObject3[StringDecryptor.Decode_318()] = default!;
			}
			jsonObject3.Remove(StringDecryptor.Decode_317());
		}
		jsonObject?.Remove(StringDecryptor.Decode_317());
		jsonObject2?.Remove(StringDecryptor.Decode_317());
	}

	[CompilerGenerated]
	internal static bool smethod_45(JsonNode? P_0)
	{
		try
		{
			return P_0?.GetValue<bool>() ?? false;
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	internal static void smethod_46(JsonObject? P_0)
	{
		if (P_0?[StringDecryptor.Decode_59()] is JsonObject jsonObject)
		{
			smethod_47(jsonObject, StringDecryptor.Decode_113(), StringDecryptor.Decode_322(), 18.0, StringDecryptor.Decode_112());
			smethod_47(jsonObject, StringDecryptor.Decode_195(), StringDecryptor.Decode_323(), 1.0, StringDecryptor.Decode_324());
			smethod_47(jsonObject, StringDecryptor.Decode_317(), StringDecryptor.Decode_322(), 140.0, StringDecryptor.Decode_317());
		}
	}

	[CompilerGenerated]
	internal static void smethod_47(JsonObject P_0, string P_1, string P_2, double P_3, string P_4)
	{
		if (!(P_0[P_1] is JsonObject jsonObject) || !jsonObject.ContainsKey(P_2))
		{
			return;
		}
		double num;
		try
		{
			num = jsonObject[P_2].GetValue<double>();
		}
		catch
		{
			num = P_3;
		}
		jsonObject.Remove(P_2);
		if (num <= 0.0 || Math.Abs(num - P_3) < 0.001)
		{
			return;
		}
		JsonObject jsonObject2 = P_0[StringDecryptor.Decode_325()] as JsonObject;
		if (jsonObject2 == null)
		{
			jsonObject2 = new JsonObject();
			P_0[StringDecryptor.Decode_325()] = jsonObject2;
		}
		double num2 = 1.0;
		try
		{
			JsonNode jsonNode = jsonObject2[P_4 + StringDecryptor.Decode_326()];
			if (jsonNode != null)
			{
				num2 = jsonNode.GetValue<double>();
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_57(), 967, StringDecryptor.Decode_327());
		}
		jsonObject2[P_4 + StringDecryptor.Decode_326()] = Math.Round(Math.Clamp(num2 * num / P_3, 0.5, 3.0), 2);
	}

	[CompilerGenerated]
	internal static void smethod_48(JsonObject P_0, string P_1, JsonNode P_2)
	{
		if (P_2 is JsonObject jsonObject)
		{
			JsonObject jsonObject2 = P_0[P_1] as JsonObject;
			if (jsonObject2 == null)
			{
				jsonObject2 = (JsonObject)(P_0[P_1] = new JsonObject());
			}
			{
				foreach (KeyValuePair<string, JsonNode> item in jsonObject)
				{
					if (item.Value != null && !jsonObject2.ContainsKey(item.Key))
					{
						jsonObject2[item.Key] = item.Value.DeepClone();
					}
				}
				return;
			}
		}
		if (!(P_2 is JsonArray { Count: not 0 } jsonArray))
		{
			return;
		}
		JsonArray jsonArray2 = P_0[P_1] as JsonArray;
		if (jsonArray2 == null)
		{
			jsonArray2 = (JsonArray)(P_0[P_1] = new JsonArray());
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < jsonArray2.Count; i++)
		{
			string text = smethod_49(jsonArray2[i]);
			if (text != null)
			{
				dictionary[text] = i;
			}
		}
		foreach (JsonNode item2 in jsonArray)
		{
			string text2 = smethod_49(item2);
			if (text2 != null)
			{
				if (!dictionary.TryGetValue(text2, out var value))
				{
					dictionary[text2] = jsonArray2.Count;
					jsonArray2.Add(item2.DeepClone());
				}
				else if (smethod_50(jsonArray2[value]).Length == 0 && smethod_50(item2).Length > 0)
				{
					jsonArray2[value] = item2.DeepClone();
				}
			}
		}
	}

	[CompilerGenerated]
	internal static string? smethod_49(JsonNode? P_0)
	{
		if (!(P_0 is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			if (!(P_0 is JsonObject jsonObject) || !(jsonObject[StringDecryptor.Decode_328()] is JsonValue jsonValue2) || !jsonValue2.TryGetValue<string>(out string value2))
			{
				return null;
			}
			return value2;
		}
		return value;
	}

	[CompilerGenerated]
	internal static string smethod_50(JsonNode? n)
	{
		if (!(n is JsonObject jsonObject) || !(jsonObject[StringDecryptor.Decode_329()] is JsonValue jsonValue) || !jsonValue.TryGetValue<string>(out string value))
		{
			return StringDecryptor.Decode_0();
		}
		return value;
	}
}
