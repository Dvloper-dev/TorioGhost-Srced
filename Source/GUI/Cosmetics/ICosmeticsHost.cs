using System.Windows;
using ns0;

namespace TorioClient.GUI.Cosmetics;

public interface ICosmeticsHost
{
	Class7 Config { get; }

	FrameworkElement StyleSource { get; }

	bool IsModuleOn(string module);

	void SetModuleOn(string module, bool on);

	void ModuleSettingsChanged(string module);
}
