using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B3 RID: 947
	internal sealed class PeHeadersImpl : PeHeaders
	{
		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x0007ED38 File Offset: 0x0007CF38
		public override PeDosHeaderData DosHeader { get; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x0007ED40 File Offset: 0x0007CF40
		public override PeFileHeaderData FileHeader { get; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x0007ED48 File Offset: 0x0007CF48
		public override PeOptionalHeaderData OptionalHeader { get; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x0007ED50 File Offset: 0x0007CF50
		public override PeSectionsData Sections { get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x0007ED58 File Offset: 0x0007CF58
		public override bool IsFileLayout { get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x0007ED60 File Offset: 0x0007CF60
		private ImageSectionHeader[] SectionHeaders { get; }

		// Token: 0x06002042 RID: 8258 RVA: 0x0007ED68 File Offset: 0x0007CF68
		public PeHeadersImpl(PeHeadersReader reader, HexSpan fileSpan)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.DosHeader = reader.DosHeader;
			this.FileHeader = reader.FileHeader;
			this.OptionalHeader = reader.OptionalHeader;
			this.Sections = reader.Sections;
			this.IsFileLayout = reader.IsFileLayout;
			this.SectionHeaders = reader.SectionHeaders;
			this.fileSpan = fileSpan;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x0007EDD8 File Offset: 0x0007CFD8
		public override HexPosition RvaToBufferPosition(uint rva)
		{
			HexSpan fileSpan = this.fileSpan;
			if (this.IsFileLayout)
			{
				foreach (ImageSectionHeader sect in this.SectionHeaders)
				{
					if (rva >= sect.VirtualAddress && rva < sect.VirtualAddress + Math.Max(sect.VirtualSize, sect.SizeOfRawData))
					{
						return fileSpan.Start + (rva - sect.VirtualAddress + sect.PointerToRawData);
					}
				}
			}
			return fileSpan.Start + rva;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x0007EE70 File Offset: 0x0007D070
		public override uint BufferPositionToRva(HexPosition position)
		{
			HexSpan fileSpan = this.fileSpan;
			if (!fileSpan.Contains(position))
			{
				return 0U;
			}
			if (this.IsFileLayout)
			{
				ulong offset = (position - fileSpan.Start).ToUInt64();
				foreach (ImageSectionHeader sect in this.SectionHeaders)
				{
					if (offset >= (ulong)sect.PointerToRawData && offset < (ulong)(sect.PointerToRawData + sect.SizeOfRawData))
					{
						return (uint)(offset - (ulong)sect.PointerToRawData) + sect.VirtualAddress;
					}
				}
			}
			return (uint)(position - fileSpan.Start).ToUInt64();
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x0007EF1C File Offset: 0x0007D11C
		public override ulong BufferPositionToFilePosition(HexPosition position)
		{
			HexSpan fileSpan = this.fileSpan;
			if (!fileSpan.Contains(position))
			{
				return 0UL;
			}
			ulong pos = (position - fileSpan.Start).ToUInt64();
			if (!this.IsFileLayout)
			{
				foreach (ImageSectionHeader sect in this.SectionHeaders)
				{
					if (pos >= (ulong)sect.VirtualAddress && pos < (ulong)(sect.VirtualAddress + Math.Max(sect.VirtualSize, sect.SizeOfRawData)))
					{
						return pos - (ulong)sect.VirtualAddress + (ulong)sect.PointerToRawData;
					}
				}
			}
			return pos;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
		public override HexPosition FilePositionToBufferPosition(ulong position)
		{
			HexSpan fileSpan = this.fileSpan;
			if (!this.IsFileLayout)
			{
				foreach (ImageSectionHeader sect in this.SectionHeaders)
				{
					if (position >= (ulong)sect.PointerToRawData && position < (ulong)(sect.PointerToRawData + sect.SizeOfRawData))
					{
						return fileSpan.Start + position - sect.PointerToRawData + sect.VirtualAddress;
					}
				}
			}
			if (position >= fileSpan.Length)
			{
				return 0;
			}
			return fileSpan.Start + position;
		}

		// Token: 0x04000C01 RID: 3073
		private readonly HexSpan fileSpan;
	}
}
