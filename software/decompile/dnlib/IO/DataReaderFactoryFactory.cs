using System;
using System.IO;

namespace dnlib.IO
{
	// Token: 0x0200003C RID: 60
	internal static class DataReaderFactoryFactory
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x00005DCC File Offset: 0x00003FCC
		static DataReaderFactoryFactory()
		{
			int platform = (int)Environment.OSVersion.Platform;
			if (platform == 4 || platform == 6 || platform == 128)
			{
				DataReaderFactoryFactory.isUnix = true;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00005DFC File Offset: 0x00003FFC
		public static DataReaderFactory Create(string fileName, bool mapAsImage)
		{
			DataReaderFactory dataReaderFactory = DataReaderFactoryFactory.CreateDataReaderFactory(fileName, mapAsImage);
			if (dataReaderFactory != null)
			{
				return dataReaderFactory;
			}
			return ByteArrayDataReaderFactory.Create(File.ReadAllBytes(fileName), fileName);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00005E22 File Offset: 0x00004022
		private static DataReaderFactory CreateDataReaderFactory(string fileName, bool mapAsImage)
		{
			if (!DataReaderFactoryFactory.isUnix)
			{
				return MemoryMappedDataReaderFactory.CreateWindows(fileName, mapAsImage);
			}
			return MemoryMappedDataReaderFactory.CreateUnix(fileName, mapAsImage);
		}

		// Token: 0x04000120 RID: 288
		private static readonly bool isUnix;
	}
}
