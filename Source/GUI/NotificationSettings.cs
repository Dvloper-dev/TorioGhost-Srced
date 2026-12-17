using ns17;
using ns4;

namespace TorioClient.GUI;

[Class1036("notifications")]
internal sealed class NotificationSettings : Class1029
{
	public static NotificationSettings Instance { get; } = new NotificationSettings();

	[Class1038("rainbow", "Rainbow Mode", 332)]
	public bool Rainbow { get; set; }
}
