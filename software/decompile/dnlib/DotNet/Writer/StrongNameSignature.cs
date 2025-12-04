using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B2 RID: 434
	public sealed class StrongNameSignature : IReuseChunk, IChunk
	{
		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x00049F05 File Offset: 0x00048105
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x00049F0D File Offset: 0x0004810D
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x00049F15 File Offset: 0x00048115
		public StrongNameSignature(int size)
		{
			this.size = size;
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00049F24 File Offset: 0x00048124
		bool IReuseChunk.CanReuse(RVA origRva, uint origSize)
		{
			return this.size <= (int)origSize;
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00049F32 File Offset: 0x00048132
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00049F42 File Offset: 0x00048142
		public uint GetFileLength()
		{
			return (uint)this.size;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00049F4A File Offset: 0x0004814A
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00049F52 File Offset: 0x00048152
		public void WriteTo(DataWriter writer)
		{
			writer.WriteZeroes(this.size);
		}

		// Token: 0x04000818 RID: 2072
		private FileOffset offset;

		// Token: 0x04000819 RID: 2073
		private RVA rva;

		// Token: 0x0400081A RID: 2074
		private int size;
	}
}
