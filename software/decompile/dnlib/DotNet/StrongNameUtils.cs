using System;
using System.IO;

namespace dnlib.DotNet
{
	// Token: 0x0200012A RID: 298
	internal static class StrongNameUtils
	{
		// Token: 0x06000FDF RID: 4063 RVA: 0x0002B137 File Offset: 0x00029337
		public static byte[] ReadBytesReverse(this BinaryReader reader, int len)
		{
			byte[] array = reader.ReadBytes(len);
			if (array.Length != len)
			{
				throw new InvalidKeyException("Can't read more bytes");
			}
			Array.Reverse(array);
			return array;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0002B158 File Offset: 0x00029358
		public static void WriteReverse(this BinaryWriter writer, byte[] data)
		{
			byte[] array = (byte[])data.Clone();
			Array.Reverse(array);
			writer.Write(array);
		}
	}
}
