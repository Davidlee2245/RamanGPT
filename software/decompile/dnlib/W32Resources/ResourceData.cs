using System;
using dnlib.IO;

namespace dnlib.W32Resources
{
	// Token: 0x02000006 RID: 6
	public sealed class ResourceData : ResourceDirectoryEntry
	{
		// Token: 0x06000005 RID: 5 RVA: 0x0000206A File Offset: 0x0000026A
		public DataReader CreateReader()
		{
			return this.dataReaderFactory.CreateReader(this.resourceStartOffset, this.resourceLength);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002083 File Offset: 0x00000283
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000208B File Offset: 0x0000028B
		public uint CodePage
		{
			get
			{
				return this.codePage;
			}
			set
			{
				this.codePage = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002094 File Offset: 0x00000294
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000209C File Offset: 0x0000029C
		public uint Reserved
		{
			get
			{
				return this.reserved;
			}
			set
			{
				this.reserved = value;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020A5 File Offset: 0x000002A5
		public ResourceData(ResourceName name) : this(name, ByteArrayDataReaderFactory.Create(Array2.Empty<byte>(), null), 0U, 0U)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020BB File Offset: 0x000002BB
		public ResourceData(ResourceName name, DataReaderFactory dataReaderFactory, uint offset, uint length) : this(name, dataReaderFactory, offset, length, 0U, 0U)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020CA File Offset: 0x000002CA
		public ResourceData(ResourceName name, DataReaderFactory dataReaderFactory, uint offset, uint length, uint codePage, uint reserved) : base(name)
		{
			if (dataReaderFactory == null)
			{
				throw new ArgumentNullException("dataReaderFactory");
			}
			this.dataReaderFactory = dataReaderFactory;
			this.resourceStartOffset = offset;
			this.resourceLength = length;
			this.codePage = codePage;
			this.reserved = reserved;
		}

		// Token: 0x04000001 RID: 1
		private readonly DataReaderFactory dataReaderFactory;

		// Token: 0x04000002 RID: 2
		private readonly uint resourceStartOffset;

		// Token: 0x04000003 RID: 3
		private readonly uint resourceLength;

		// Token: 0x04000004 RID: 4
		private uint codePage;

		// Token: 0x04000005 RID: 5
		private uint reserved;
	}
}
