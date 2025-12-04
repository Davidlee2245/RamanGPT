using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200026F RID: 623
	public sealed class PdbStream : HeapStream
	{
		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001E47 RID: 7751 RVA: 0x0005D81A File Offset: 0x0005BA1A
		// (set) Token: 0x06001E48 RID: 7752 RVA: 0x0005D822 File Offset: 0x0005BA22
		public byte[] Id { get; private set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x0005D82B File Offset: 0x0005BA2B
		// (set) Token: 0x06001E4A RID: 7754 RVA: 0x0005D833 File Offset: 0x0005BA33
		public MDToken EntryPoint { get; private set; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x0005D83C File Offset: 0x0005BA3C
		// (set) Token: 0x06001E4C RID: 7756 RVA: 0x0005D844 File Offset: 0x0005BA44
		public ulong ReferencedTypeSystemTables { get; private set; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001E4D RID: 7757 RVA: 0x0005D84D File Offset: 0x0005BA4D
		// (set) Token: 0x06001E4E RID: 7758 RVA: 0x0005D855 File Offset: 0x0005BA55
		public uint[] TypeSystemTableRows { get; private set; }

		// Token: 0x06001E4F RID: 7759 RVA: 0x0005D860 File Offset: 0x0005BA60
		public PdbStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
			DataReader dataReader = base.CreateReader();
			this.Id = dataReader.ReadBytes(20);
			this.EntryPoint = new MDToken(dataReader.ReadUInt32());
			ulong num = dataReader.ReadUInt64();
			this.ReferencedTypeSystemTables = num;
			uint[] array = new uint[64];
			int i = 0;
			while (i < array.Length)
			{
				if (((uint)num & 1U) != 0U)
				{
					array[i] = dataReader.ReadUInt32();
				}
				i++;
				num >>= 1;
			}
			this.TypeSystemTableRows = array;
		}
	}
}
