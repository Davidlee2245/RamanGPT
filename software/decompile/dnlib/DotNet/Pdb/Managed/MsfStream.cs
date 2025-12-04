using System;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000225 RID: 549
	internal sealed class MsfStream
	{
		// Token: 0x06001B05 RID: 6917 RVA: 0x00055EA4 File Offset: 0x000540A4
		public MsfStream(DataReader[] pages, uint length)
		{
			byte[] array = new byte[length];
			int num = 0;
			foreach (DataReader dataReader in pages)
			{
				dataReader.Position = 0U;
				int num2 = Math.Min((int)dataReader.Length, (int)((ulong)length - (ulong)((long)num)));
				dataReader.ReadBytes(array, num, num2);
				num += num2;
			}
			this.Content = ByteArrayDataReaderFactory.CreateReader(array);
		}

		// Token: 0x040009F2 RID: 2546
		public DataReader Content;
	}
}
