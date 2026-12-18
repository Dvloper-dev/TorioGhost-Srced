using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace ns4;

public static class Class1019
{
	public static Stream smethod_4722(string P_0)
	{
		if (false)
		{
			_ = 1362556354;
		}
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(P_0);
		if (manifestResourceStream == null)
		{
			throw new FileNotFoundException(smethod_4723(new byte[29]
			{
				58, 237, 227, 231, 231, 224, 224, 226, 167, 250,
				236, 249, 228, 249, 255, 237, 234, 176, 255, 253,
				231, 180, 243, 249, 226, 246, 253, 160, 187
			}, 127) + P_0);
		}
		using (manifestResourceStream)
		{
			using MemoryStream memoryStream = new MemoryStream();
			manifestResourceStream.CopyTo(memoryStream);
			byte[] array = memoryStream.ToArray();
			if (array.Length >= 8 && array[0] == 69 && array[1] == 78 && array[2] == 67 && array[3] == 88)
			{
				int num = BitConverter.ToInt32(array, 4);
				byte[] array2 = new byte[array.Length - 8];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (byte)(array[8 + i] ^ ((num >> i % 4 * 8) & 0xFF) ^ (i & 0x7F));
				}
				return new MemoryStream(array2);
			}
			return new MemoryStream(array);
		}
	}

	internal static string smethod_4723(byte[] P_0, byte P_1)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			P_0[i] = (byte)(P_0[i] ^ (P_1 + i));
		}
		return Encoding.UTF8.GetString(P_0);
	}
}
