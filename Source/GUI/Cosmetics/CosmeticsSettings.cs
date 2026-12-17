using ns18;
using ns4;

namespace TorioClient.GUI.Cosmetics;

[Class1036("cosmetics")]
internal sealed class CosmeticsSettings : Class1029
{
	public static CosmeticsSettings Instance { get; } = new CosmeticsSettings();

	[Class1043("show_on_stream", 189)]
	public bool ShowOnStream { get; set; }
}
