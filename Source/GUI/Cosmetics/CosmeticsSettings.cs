using ns18;
using ns4;

namespace TorioClient.GUI.Cosmetics;

[SettingCategoryAttribute("cosmetics")]
internal sealed class CosmeticsSettings : SettingBase
{
	public static CosmeticsSettings Instance { get; } = new CosmeticsSettings();

	[SettingOptions("show_on_stream", 189)]
	public bool ShowOnStream { get; set; }
}
