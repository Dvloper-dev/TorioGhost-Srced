using System.Runtime.CompilerServices;
using ns17;
using ns4;

namespace ns10;

[SettingCategoryAttribute("teams")]
internal sealed class Class518 : SettingBase
{
	[CompilerGenerated]
	internal static readonly Class518 class518 = new Class518();

	[CompilerGenerated]
	internal bool @bool = true;

	[CompilerGenerated]
	internal bool bool_0 = true;

	[CompilerGenerated]
	internal bool bool_1 = true;

	[CompilerGenerated]
	internal bool bool_2 = true;

	[CompilerGenerated]
	internal bool bool_3 = true;

	[SettingEnum("skip_teammates", "Skip Teammates", 223)]
	public bool property_250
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

	[SettingEnum("team_colors", "Team Colors", 227)]
	public bool property_251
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

	[SettingEnum("armor_dye", "Armor Dye", 231)]
	public bool property_252
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	[SettingEnum("armor_trim", "Armor Trim", 234)]
	public bool property_253
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	[SettingEnum("name_color", "Name Color", 238)]
	public bool property_254
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class518 smethod_2332()
	{
		return class518;
	}
}
