using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Resources;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Vortice.DirectWrite;

namespace TorioClient.GUI.Overlay.Direct2D;

internal static class BundledFonts
{
	public static readonly (string Display, string Family, string? File)[] All = new(string, string, string)[5]
	{
		(StringDecryptor.Decode_1369(), StringDecryptor.Decode_1369(), null),
		(StringDecryptor.Decode_2499(), StringDecryptor.Decode_2499(), StringDecryptor.Decode_1336()),
		(StringDecryptor.Decode_2500(), StringDecryptor.Decode_1338(), StringDecryptor.Decode_1339()),
		(StringDecryptor.Decode_1341(), StringDecryptor.Decode_1341(), StringDecryptor.Decode_1342()),
		(StringDecryptor.Decode_1322(), StringDecryptor.Decode_1322(), StringDecryptor.Decode_1344())
	};

	internal const string PackFolder = "pack://application:,,,/TorioClient;component/Resources/Fonts/";

	internal static readonly object _lock = new object();

	internal static nint _collectionFactory;

	internal static IDWriteFontCollection? _collection;

	internal static volatile bool _collectionFailed;

	internal static IDWriteInMemoryFontFileLoader? _loader;

	public static string[] DisplayNames => Array.ConvertAll(All, ((string Display, string Family, string File) f) => f.Display);

	public static string FamilyOf(string? display)
	{
		(string, string, string)[] all = All;
		for (int i = 0; i < all.Length; i++)
		{
			(string, string, string) tuple = all[i];
			if (string.Equals(tuple.Item1, display, StringComparison.OrdinalIgnoreCase))
			{
				return tuple.Item2;
			}
		}
		return All[0].Family;
	}

	public static FontFamily Wpf(string? display)
	{
		(string, string, string)[] all = All;
		for (int i = 0; i < all.Length; i++)
		{
			(string, string, string) tuple = all[i];
			if (string.Equals(tuple.Item1, display, StringComparison.OrdinalIgnoreCase) && tuple.Item3 != null)
			{
				return new FontFamily(new Uri(StringDecryptor.Decode_380()), StringDecryptor.Decode_1345() + tuple.Item3 + StringDecryptor.Decode_484() + tuple.Item2);
			}
		}
		return new FontFamily(All[0].Family);
	}

	public static IDWriteFontCollection? CollectionFor(IDWriteFactory factory, string family)
	{
		bool flag = false;
		(string, string, string)[] all = All;
		for (int i = 0; i < all.Length; i++)
		{
			(string, string, string) tuple = all[i];
			if (tuple.Item3 != null && string.Equals(tuple.Item2, family, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
		}
		if (!flag || _collectionFailed)
		{
			return null;
		}
		lock (_lock)
		{
			if (_collection != null && factory.NativePointer == _collectionFactory)
			{
				return _collection;
			}
			return BuildCollection(factory);
		}
	}

	internal unsafe static IDWriteFontCollection? BuildCollection(IDWriteFactory factory)
	{
		try
		{
			using IDWriteFactory5 iDWriteFactory = factory.QueryInterface<IDWriteFactory5>();
			IDWriteInMemoryFontFileLoader iDWriteInMemoryFontFileLoader = iDWriteFactory.CreateInMemoryFontFileLoader();
			factory.RegisterFontFileLoader(iDWriteInMemoryFontFileLoader);
			_loader = iDWriteInMemoryFontFileLoader;
			using IDWriteFontSetBuilder1 iDWriteFontSetBuilder = iDWriteFactory.CreateFontSetBuilder();
			(string, string, string)[] all = All;
			for (int i = 0; i < all.Length; i++)
			{
				(string, string, string) tuple = all[i];
				if (tuple.Item3 == null)
				{
					continue;
				}
				byte[] array = ReadResource(tuple.Item3);
				if (array == null || array.Length == 0)
				{
					continue;
				}
				IDWriteFontFile iDWriteFontFile;
				fixed (byte* fontData = array)
				{
					iDWriteFontFile = iDWriteInMemoryFontFileLoader.CreateInMemoryFontFileReference(factory, (nint)fontData, (uint)array.Length, null);
				}
				using (iDWriteFontFile)
				{
					iDWriteFontSetBuilder.AddFontFile(iDWriteFontFile);
				}
			}
			using IDWriteFontSet fontSet = iDWriteFontSetBuilder.CreateFontSet();
			_collection = iDWriteFactory.CreateFontCollectionFromFontSet(fontSet);
			_collectionFactory = factory.NativePointer;
			return _collection;
		}
		catch (Exception)
		{
			_collectionFailed = true;
			return null;
		}
	}

	internal static byte[]? ReadResource(string fileName)
	{
		StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(StringDecryptor.Decode_380() + fileName));
		if (resourceStream == null)
		{
			return null;
		}
		using Stream stream = resourceStream.Stream;
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}
}
