using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A1 RID: 417
	public sealed class NetResources : IReuseChunk, IChunk
	{
		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00044681 File Offset: 0x00042881
		internal bool IsEmpty
		{
			get
			{
				return this.resources.Count == 0;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x00044691 File Offset: 0x00042891
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00044699 File Offset: 0x00042899
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x000446A1 File Offset: 0x000428A1
		public uint NextOffset
		{
			get
			{
				return Utils.AlignUp(this.length, this.alignment);
			}
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x000446B4 File Offset: 0x000428B4
		public NetResources(uint alignment)
		{
			this.alignment = alignment;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x000446D0 File Offset: 0x000428D0
		public DataReaderChunk Add(DataReader reader)
		{
			if (this.setOffsetCalled)
			{
				throw new InvalidOperationException("SetOffset() has already been called");
			}
			this.length = this.NextOffset + 4U + reader.Length;
			DataReaderChunk dataReaderChunk = new DataReaderChunk(ref reader);
			this.resources.Add(dataReaderChunk);
			return dataReaderChunk;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0004471B File Offset: 0x0004291B
		bool IReuseChunk.CanReuse(RVA origRva, uint origSize)
		{
			return this.length <= origSize;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0004472C File Offset: 0x0004292C
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.setOffsetCalled = true;
			this.offset = offset;
			this.rva = rva;
			foreach (DataReaderChunk dataReaderChunk in this.resources)
			{
				offset = offset.AlignUp(this.alignment);
				rva = rva.AlignUp(this.alignment);
				dataReaderChunk.SetOffset(offset + 4U, rva + 4U);
				uint num = 4U + dataReaderChunk.GetFileLength();
				offset += num;
				rva += num;
			}
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000447C8 File Offset: 0x000429C8
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000447D0 File Offset: 0x000429D0
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000447D8 File Offset: 0x000429D8
		public void WriteTo(DataWriter writer)
		{
			RVA rva = this.rva;
			foreach (DataReaderChunk dataReaderChunk in this.resources)
			{
				int num = (int)(rva.AlignUp(this.alignment) - rva);
				writer.WriteZeroes(num);
				rva += (uint)num;
				writer.WriteUInt32(dataReaderChunk.GetFileLength());
				dataReaderChunk.VerifyWriteTo(writer);
				rva += 4U + dataReaderChunk.GetFileLength();
			}
		}

		// Token: 0x04000787 RID: 1927
		private readonly List<DataReaderChunk> resources = new List<DataReaderChunk>();

		// Token: 0x04000788 RID: 1928
		private readonly uint alignment;

		// Token: 0x04000789 RID: 1929
		private uint length;

		// Token: 0x0400078A RID: 1930
		private bool setOffsetCalled;

		// Token: 0x0400078B RID: 1931
		private FileOffset offset;

		// Token: 0x0400078C RID: 1932
		private RVA rva;
	}
}
