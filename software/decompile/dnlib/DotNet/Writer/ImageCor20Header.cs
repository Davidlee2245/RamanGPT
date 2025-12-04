using System;
using dnlib.DotNet.MD;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000179 RID: 377
	public sealed class ImageCor20Header : IChunk
	{
		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00035EA2 File Offset: 0x000340A2
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x00035EAA File Offset: 0x000340AA
		public Metadata Metadata { get; set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x00035EB3 File Offset: 0x000340B3
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x00035EBB File Offset: 0x000340BB
		public NetResources NetResources { get; set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x00035EC4 File Offset: 0x000340C4
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x00035ECC File Offset: 0x000340CC
		public StrongNameSignature StrongNameSignature { get; set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x00035ED5 File Offset: 0x000340D5
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x00035EDD File Offset: 0x000340DD
		internal IChunk VtableFixups { get; set; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x00035EE6 File Offset: 0x000340E6
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x00035EEE File Offset: 0x000340EE
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00035EF6 File Offset: 0x000340F6
		public ImageCor20Header(Cor20HeaderOptions options)
		{
			this.options = options;
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x00035F05 File Offset: 0x00034105
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00035F15 File Offset: 0x00034115
		public uint GetFileLength()
		{
			return 72U;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00035F19 File Offset: 0x00034119
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00035F24 File Offset: 0x00034124
		public void WriteTo(DataWriter writer)
		{
			writer.WriteInt32(72);
			writer.WriteUInt16(this.options.MajorRuntimeVersion ?? 2);
			writer.WriteUInt16(this.options.MinorRuntimeVersion ?? 5);
			writer.WriteDataDirectory(this.Metadata);
			writer.WriteUInt32((uint)(this.options.Flags ?? ComImageFlags.ILOnly));
			writer.WriteUInt32(this.options.EntryPoint.GetValueOrDefault());
			writer.WriteDataDirectory(this.NetResources);
			writer.WriteDataDirectory(this.StrongNameSignature);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(this.VtableFixups);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(null);
		}

		// Token: 0x04000620 RID: 1568
		private FileOffset offset;

		// Token: 0x04000621 RID: 1569
		private RVA rva;

		// Token: 0x04000622 RID: 1570
		private Cor20HeaderOptions options;
	}
}
