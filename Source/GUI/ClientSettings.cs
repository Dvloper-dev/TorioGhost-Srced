using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns18;
using ns4;

namespace TorioClient.GUI;

[Class1036("gui_settings")]
internal sealed class ClientSettings : Class1029
{
	public static ClientSettings Instance { get; } = new ClientSettings();

	[Class1043("accent", 13)]
	public string Accent { get; set; } = StringDecryptor.Decode_851();

	[Class1043("mode", 14)]
	public string Mode { get; set; } = StringDecryptor.Decode_852();

	[Class1043("glass_mode", 15)]
	public bool GlassMode { get; set; }

	[Class1043("animated_gradient", 16)]
	public bool AnimatedGradient { get; set; }

	[Class1043("gui_sound", 17)]
	public bool GuiSound { get; set; }

	[Class1043("language", 19)]
	public string Language { get; set; } = StringDecryptor.Decode_0();

	[Class1043("allow_shared_keybinds", 21)]
	public bool AllowSharedKeybinds { get; set; }

	[Class1043("external_overlay_gui", 24)]
	public bool ExternalOverlayGui { get; set; }

	[Class1043("overlay_dropdown_clickgui", 25)]
	public bool OverlayDropdownClickGui { get; set; }

	[Class1043("overlay_in_game", 27)]
	public bool OverlayInGame { get; set; }

	[Class1043("overlay_scale", 28, Min = 0.25, Max = 4.0)]
	public double OverlayScale { get; set; } = 1.0;

	[Class1043("overlay_block_game_input", 29)]
	public bool OverlayBlockGameInput { get; set; } = true;

	[Class1043("overlay_background", 31)]
	public string OverlayBackground { get; set; } = StringDecryptor.Decode_0();

	[Class1043("overlay_blur_enabled", 32)]
	public bool OverlayBlurEnabled { get; set; } = true;
}
