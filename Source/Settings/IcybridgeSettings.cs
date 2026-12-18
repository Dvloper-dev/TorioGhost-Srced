using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns17;
using ns4;

namespace ns8;

[SettingCategoryAttribute("icybridge")]
internal sealed class Class357 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class357 class357 = new Class357();

	public const int @int = 0;

	public const int int_0 = 1;

	[CompilerGenerated]
	internal string @string = StringDecryptor.Decode_308();

	[CompilerGenerated]
	internal int int_1;

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[SettingChoice("mode", "Mode", new string[] { "Camera", "Silent" }, 806, Values = new string[] { "camera", "silent" })]
	public string property_101
	{
		[CompilerGenerated]
		get
		{
			return @string;
		}
		[CompilerGenerated]
		set
		{
			@string = value;
		}
	}

	[SettingChoice("facing", "Facing", new string[] { "Forward", "Backward" }, 811)]
	public int property_102
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	[SettingEnum("auto_switch", "Auto Block Switch", 815)]
	public bool property_103
	{
		[CompilerGenerated]
		get
		{
			return @bool;
		}
		[CompilerGenerated]
		set
		{
			@bool = value;
		}
	}

	[SettingEnum("switch_back", "Switch Back", 818)]
	[SettingValues("auto_switch", new object[] { true })]
	public bool property_104
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class357 smethod_1779()
	{
		return class357;
	}
}
