using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000174 RID: 372
	public abstract class HeapBase : IHeap, IChunk
	{
		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00035DCC File Offset: 0x00033FCC
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x00035DD4 File Offset: 0x00033FD4
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060013DD RID: 5085
		public abstract string Name { get; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x00035DDC File Offset: 0x00033FDC
		public bool IsEmpty
		{
			get
			{
				return this.GetRawLength() <= 1U;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00035DEA File Offset: 0x00033FEA
		public bool IsBig
		{
			get
			{
				return this.GetFileLength() > 65535U;
			}
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00035DF9 File Offset: 0x00033FF9
		public void SetReadOnly()
		{
			this.isReadOnly = true;
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00035E02 File Offset: 0x00034002
		public virtual void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x00035E12 File Offset: 0x00034012
		public uint GetFileLength()
		{
			return Utils.AlignUp(this.GetRawLength(), 4U);
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x00035E20 File Offset: 0x00034020
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060013E4 RID: 5092
		public abstract uint GetRawLength();

		// Token: 0x060013E5 RID: 5093 RVA: 0x00035E28 File Offset: 0x00034028
		public void WriteTo(DataWriter writer)
		{
			this.WriteToImpl(writer);
			writer.WriteZeroes((int)(Utils.AlignUp(this.GetRawLength(), 4U) - this.GetRawLength()));
		}

		// Token: 0x060013E6 RID: 5094
		protected abstract void WriteToImpl(DataWriter writer);

		// Token: 0x060013E7 RID: 5095 RVA: 0x00035E4A File Offset: 0x0003404A
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04000616 RID: 1558
		internal const uint ALIGNMENT = 4U;

		// Token: 0x04000617 RID: 1559
		private FileOffset offset;

		// Token: 0x04000618 RID: 1560
		private RVA rva;

		// Token: 0x04000619 RID: 1561
		protected bool isReadOnly;
	}
}
