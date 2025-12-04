using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200017A RID: 378
	public sealed class ImportAddressTable : IChunk
	{
		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x00036003 File Offset: 0x00034203
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x0003600B File Offset: 0x0003420B
		public ImportDirectory ImportDirectory { get; set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x00036014 File Offset: 0x00034214
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0003601C File Offset: 0x0003421C
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x00036024 File Offset: 0x00034224
		// (set) Token: 0x0600140A RID: 5130 RVA: 0x0003602C File Offset: 0x0003422C
		internal bool Enable { get; set; }

		// Token: 0x0600140B RID: 5131 RVA: 0x00036035 File Offset: 0x00034235
		public ImportAddressTable(bool is64bit)
		{
			this.is64bit = is64bit;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00036044 File Offset: 0x00034244
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x00036054 File Offset: 0x00034254
		public uint GetFileLength()
		{
			if (!this.Enable)
			{
				return 0U;
			}
			if (!this.is64bit)
			{
				return 8U;
			}
			return 16U;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0003606C File Offset: 0x0003426C
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x00036074 File Offset: 0x00034274
		public void WriteTo(DataWriter writer)
		{
			if (!this.Enable)
			{
				return;
			}
			if (this.is64bit)
			{
				writer.WriteUInt64((ulong)this.ImportDirectory.CorXxxMainRVA);
				writer.WriteUInt64(0UL);
				return;
			}
			writer.WriteUInt32((uint)this.ImportDirectory.CorXxxMainRVA);
			writer.WriteInt32(0);
		}

		// Token: 0x04000627 RID: 1575
		private readonly bool is64bit;

		// Token: 0x04000628 RID: 1576
		private FileOffset offset;

		// Token: 0x04000629 RID: 1577
		private RVA rva;
	}
}
