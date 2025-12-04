using System;
using System.Text;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200017B RID: 379
	public sealed class ImportDirectory : IChunk
	{
		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x000360C5 File Offset: 0x000342C5
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x000360CD File Offset: 0x000342CD
		public ImportAddressTable ImportAddressTable { get; set; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x000360D6 File Offset: 0x000342D6
		public RVA CorXxxMainRVA
		{
			get
			{
				return this.corXxxMainRVA;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x000360DE File Offset: 0x000342DE
		public RVA IatCorXxxMainRVA
		{
			get
			{
				return this.ImportAddressTable.RVA;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x000360EB File Offset: 0x000342EB
		// (set) Token: 0x06001415 RID: 5141 RVA: 0x000360F3 File Offset: 0x000342F3
		public bool IsExeFile
		{
			get
			{
				return this.isExeFile;
			}
			set
			{
				this.isExeFile = value;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x000360FC File Offset: 0x000342FC
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001417 RID: 5143 RVA: 0x00036104 File Offset: 0x00034304
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x0003610C File Offset: 0x0003430C
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x00036114 File Offset: 0x00034314
		internal bool Enable { get; set; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x0003611D File Offset: 0x0003431D
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x0003612E File Offset: 0x0003432E
		public string DllToImport
		{
			get
			{
				return this.dllToImport ?? "mscoree.dll";
			}
			set
			{
				this.dllToImport = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x00036137 File Offset: 0x00034337
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x00036156 File Offset: 0x00034356
		public string EntryPointName
		{
			get
			{
				string result;
				if ((result = this.entryPointName) == null)
				{
					if (!this.IsExeFile)
					{
						return "_CorDllMain";
					}
					result = "_CorExeMain";
				}
				return result;
			}
			set
			{
				this.entryPointName = value;
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0003615F File Offset: 0x0003435F
		public ImportDirectory(bool is64bit)
		{
			this.is64bit = is64bit;
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00036170 File Offset: 0x00034370
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
			this.length = 40U;
			this.importLookupTableRVA = rva + this.length;
			this.length += (this.is64bit ? 16U : 8U);
			this.stringsPadding = (int)(rva.AlignUp(16U) - rva);
			this.length += (uint)this.stringsPadding;
			this.corXxxMainRVA = rva + this.length;
			this.length += (uint)(2 + this.EntryPointName.Length + 1);
			this.dllToImportRVA = rva + this.length;
			this.length += (uint)(this.DllToImport.Length + 1);
			this.length += 1U;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0003623E File Offset: 0x0003443E
		public uint GetFileLength()
		{
			if (!this.Enable)
			{
				return 0U;
			}
			return this.length;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00036250 File Offset: 0x00034450
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00036258 File Offset: 0x00034458
		public void WriteTo(DataWriter writer)
		{
			if (!this.Enable)
			{
				return;
			}
			writer.WriteUInt32((uint)this.importLookupTableRVA);
			writer.WriteInt32(0);
			writer.WriteInt32(0);
			writer.WriteUInt32((uint)this.dllToImportRVA);
			writer.WriteUInt32((uint)this.ImportAddressTable.RVA);
			writer.WriteUInt64(0UL);
			writer.WriteUInt64(0UL);
			writer.WriteInt32(0);
			if (this.is64bit)
			{
				writer.WriteUInt64((ulong)this.corXxxMainRVA);
				writer.WriteUInt64(0UL);
			}
			else
			{
				writer.WriteUInt32((uint)this.corXxxMainRVA);
				writer.WriteInt32(0);
			}
			writer.WriteZeroes(this.stringsPadding);
			writer.WriteUInt16(0);
			writer.WriteBytes(Encoding.UTF8.GetBytes(this.EntryPointName + "\0"));
			writer.WriteBytes(Encoding.UTF8.GetBytes(this.DllToImport + "\0"));
			writer.WriteByte(0);
		}

		// Token: 0x0400062C RID: 1580
		private readonly bool is64bit;

		// Token: 0x0400062D RID: 1581
		private FileOffset offset;

		// Token: 0x0400062E RID: 1582
		private RVA rva;

		// Token: 0x0400062F RID: 1583
		private bool isExeFile;

		// Token: 0x04000630 RID: 1584
		private uint length;

		// Token: 0x04000631 RID: 1585
		private RVA importLookupTableRVA;

		// Token: 0x04000632 RID: 1586
		private RVA corXxxMainRVA;

		// Token: 0x04000633 RID: 1587
		private RVA dllToImportRVA;

		// Token: 0x04000634 RID: 1588
		private int stringsPadding;

		// Token: 0x04000635 RID: 1589
		private string dllToImport;

		// Token: 0x04000636 RID: 1590
		private string entryPointName;

		// Token: 0x04000639 RID: 1593
		private const uint STRINGS_ALIGNMENT = 16U;
	}
}
