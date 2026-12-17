using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns18;
using ns4;

namespace ns10;

[Class1036("stickyaim")]
internal sealed class Class509 : Class1029
{
	[CompilerGenerated]
	private static readonly Class509 class509 = new Class509();

	private const double @double = 0.01;

	private const double double_0 = 0.5;

	private const double double_1 = 0.001;

	[CompilerGenerated]
	private Struct444 struct444 = new Struct444(0.075, 0.075);

	[CompilerGenerated]
	private Class1053 class1053 = new Class1053(false, StringDecryptor.Decode_3615());

	[Class1045("min", "max", "Pulse", 0.01, 0.5, 190, Step = 0.001, Scale = 1000.0, Unit = " ms")]
	public Struct444 property_247
	{
		[CompilerGenerated]
		get
		{
			return struct444;
		}
		[CompilerGenerated]
		set
		{
			struct444 = @struct;
		}
	}

	[Class1048("item_check", "allowed_items", "Item Check", ItemFilterPreset.Weapons, 193)]
	public Class1053 property_248
	{
		[CompilerGenerated]
		get
		{
			return class1053;
		}
		[CompilerGenerated]
		set
		{
			class1053 = @class;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static Class509 smethod_2309()
	{
		return class509;
	}
}
