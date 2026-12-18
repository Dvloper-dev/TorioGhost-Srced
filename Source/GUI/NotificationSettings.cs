using ns17;
using ns4;

namespace TorioClient.GUI;

[SettingCategoryAttribute("notifications")]
internal sealed class NotificationSettings : SettingBase
{
	public static NotificationSettings Instance { get; } = new NotificationSettings();

	[SettingEnum("rainbow", "Rainbow Mode", 332)]
	public bool Rainbow { get; set; }
}
