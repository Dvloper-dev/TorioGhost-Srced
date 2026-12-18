using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace TorioClient.GUI;

internal sealed record ModuleInfo(string Id, string Name)
{
	public string StateKey { get; set; }

	public string[] Aliases { get; set; }

	public ModuleCategory Category { get; set; }

	public string? Header { get; set; }

	public string? Description { get; set; }

	public Func<MainWindow, ModuleCard?>? Card { get; set; }

	public Func<MainWindow, TextBox?>? KeyBox { get; set; }

	public ModuleKey Key { get; set; }

	public string KeyName { get; set; }

	public string KeyLabel { get; set; }

	public bool Mouse { get; set; }

	public Func<string>? ShownKey { get; set; }

	public Func<bool>? HoldKey { get; set; }

	public Action? Press { get; set; }

	public bool KeyNotInMenu { get; set; }

	public ModuleStartup Startup { get; set; }

	public bool LoadState { get; set; }

	public bool SelfToggling { get; set; }

	public bool OwnSound { get; set; }

	public Action<MainWindow>? Apply { get; set; }

	public bool ApplyInBackground { get; set; }

	public bool ApplyFirst { get; set; }

	public Action<MainWindow>? StartupApply { get; set; }

	public Func<SettingBase>? Settings { get; set; }

	public bool InClickGui { get; set; }

	public Action<MainWindow, string>? OnSetting { get; set; }

	public Func<MainWindow, Panel?>? SettingsHost { get; set; }


	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringDecryptor.Decode_2140());
		stringBuilder.Append(StringDecryptor.Decode_1113());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(StringDecryptor.Decode_2141());
		builder.Append((object?)Id);
		builder.Append(StringDecryptor.Decode_1265());
		builder.Append((object?)Name);
		builder.Append(StringDecryptor.Decode_2142());
		builder.Append((object?)StateKey);
		builder.Append(StringDecryptor.Decode_2143());
		builder.Append(Aliases);
		builder.Append(StringDecryptor.Decode_2144());
		builder.Append(Category.ToString());
		builder.Append(StringDecryptor.Decode_2145());
		builder.Append((object?)Header);
		builder.Append(StringDecryptor.Decode_2146());
		builder.Append((object?)Description);
		builder.Append(StringDecryptor.Decode_2147());
		builder.Append(Card);
		builder.Append(StringDecryptor.Decode_2148());
		builder.Append(KeyBox);
		builder.Append(StringDecryptor.Decode_2149());
		builder.Append(Key.ToString());
		builder.Append(StringDecryptor.Decode_2150());
		builder.Append((object?)KeyName);
		builder.Append(StringDecryptor.Decode_2151());
		builder.Append((object?)KeyLabel);
		builder.Append(StringDecryptor.Decode_2152());
		builder.Append(Mouse.ToString());
		builder.Append(StringDecryptor.Decode_2153());
		builder.Append(ShownKey);
		builder.Append(StringDecryptor.Decode_2154());
		builder.Append(HoldKey);
		builder.Append(StringDecryptor.Decode_2155());
		builder.Append(Press);
		builder.Append(StringDecryptor.Decode_2156());
		builder.Append(KeyNotInMenu.ToString());
		builder.Append(StringDecryptor.Decode_2157());
		builder.Append(Startup.ToString());
		builder.Append(StringDecryptor.Decode_2158());
		builder.Append(LoadState.ToString());
		builder.Append(StringDecryptor.Decode_2159());
		builder.Append(SelfToggling.ToString());
		builder.Append(StringDecryptor.Decode_2160());
		builder.Append(OwnSound.ToString());
		builder.Append(StringDecryptor.Decode_2161());
		builder.Append(Apply);
		builder.Append(StringDecryptor.Decode_2162());
		builder.Append(ApplyInBackground.ToString());
		builder.Append(StringDecryptor.Decode_2163());
		builder.Append(ApplyFirst.ToString());
		builder.Append(StringDecryptor.Decode_2164());
		builder.Append(StartupApply);
		builder.Append(StringDecryptor.Decode_2165());
		builder.Append(Settings);
		builder.Append(StringDecryptor.Decode_2166());
		builder.Append(InClickGui.ToString());
		builder.Append(StringDecryptor.Decode_2167());
		builder.Append(OnSetting);
		builder.Append(StringDecryptor.Decode_2168());
		builder.Append(SettingsHost);
		return true;
	}
}
