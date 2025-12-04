using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B4 RID: 948
	internal sealed class PeHeadersReader
	{
		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0007F079 File Offset: 0x0007D279
		// (set) Token: 0x06002048 RID: 8264 RVA: 0x0007F081 File Offset: 0x0007D281
		public PeDosHeaderData DosHeader { get; private set; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x0007F08A File Offset: 0x0007D28A
		// (set) Token: 0x0600204A RID: 8266 RVA: 0x0007F092 File Offset: 0x0007D292
		public PeFileHeaderData FileHeader { get; private set; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x0007F09B File Offset: 0x0007D29B
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x0007F0A3 File Offset: 0x0007D2A3
		public PeOptionalHeaderData OptionalHeader { get; private set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x0600204D RID: 8269 RVA: 0x0007F0AC File Offset: 0x0007D2AC
		// (set) Token: 0x0600204E RID: 8270 RVA: 0x0007F0B4 File Offset: 0x0007D2B4
		public PeSectionsData Sections { get; private set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x0007F0BD File Offset: 0x0007D2BD
		// (set) Token: 0x06002050 RID: 8272 RVA: 0x0007F0C5 File Offset: 0x0007D2C5
		public ImageSectionHeader[] SectionHeaders { get; private set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x0007F0CE File Offset: 0x0007D2CE
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x0007F0D6 File Offset: 0x0007D2D6
		public bool IsFileLayout { get; private set; }

		// Token: 0x06002053 RID: 8275 RVA: 0x0007F0E0 File Offset: 0x0007D2E0
		public PeHeadersReader(HexBufferFile file, Lazy<PeFileLayoutProvider, IOrderable>[] peFileLayoutProviders)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
			if (peFileLayoutProviders == null)
			{
				throw new ArgumentNullException("peFileLayoutProviders");
			}
			this.peFileLayoutProviders = peFileLayoutProviders;
			if (file.Tags.Contains(PredefinedBufferFileTags.FileLayout))
			{
				this.IsFileLayout = true;
				return;
			}
			if (file.Tags.Contains(PredefinedBufferFileTags.MemoryLayout))
			{
				this.IsFileLayout = false;
				return;
			}
			this.initFileLayout = true;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x0007F15C File Offset: 0x0007D35C
		public bool Read()
		{
			HexPosition pos = this.file.Span.Start;
			this.DosHeader = PeDosHeaderDataImpl.TryCreate(this.file, pos);
			if (this.DosHeader == null)
			{
				return false;
			}
			uint ntHeaderOffset = this.DosHeader.Lfanew.Data.ReadValue();
			pos = this.file.Span.Start + ntHeaderOffset;
			if (pos + 4 > this.file.Span.End)
			{
				return false;
			}
			if ((ushort)this.file.Buffer.ReadUInt32(pos) != 17744)
			{
				return false;
			}
			pos += 4;
			this.FileHeader = PeFileHeaderDataImpl.TryCreate(this.file, pos);
			if (this.FileHeader == null)
			{
				return false;
			}
			pos = this.FileHeader.Span.End;
			uint sizeOfOptionalHeader = (uint)this.FileHeader.SizeOfOptionalHeader.Data.ReadValue();
			this.OptionalHeader = this.CreateOptionalHeader(pos, sizeOfOptionalHeader);
			if (this.OptionalHeader == null)
			{
				return false;
			}
			pos = this.OptionalHeader.Span.Span.Start + sizeOfOptionalHeader;
			int sects = (int)this.FileHeader.NumberOfSections.Data.ReadValue();
			if (sects > 0 && this.file.Span.Contains(pos + 40 - 1))
			{
				uint firstSectionOffset = this.file.Buffer.ReadUInt32(pos + 20);
				sects = Math.Min(sects, (int)((firstSectionOffset - pos).ToUInt64() / 40UL));
			}
			this.Sections = this.CreateSections(pos, sects);
			if (this.Sections == null)
			{
				return false;
			}
			ImageSectionHeader[] headers = new ImageSectionHeader[this.Sections.FieldCount];
			for (int i = 0; i < headers.Length; i++)
			{
				PeSectionData h = this.Sections[i].Data;
				headers[i] = new ImageSectionHeader(h.VirtualSize.Data.ReadValue(), h.VirtualAddress.Data.ReadValue(), h.SizeOfRawData.Data.ReadValue(), h.PointerToRawData.Data.ReadValue());
			}
			this.SectionHeaders = headers;
			if (this.initFileLayout)
			{
				this.IsFileLayout = this.GuessIsFileLayout();
			}
			return true;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0007F3F8 File Offset: 0x0007D5F8
		private PeOptionalHeaderData CreateOptionalHeader(HexPosition position, uint size)
		{
			ushort num = this.file.Buffer.ReadUInt16(position);
			if (num == 267)
			{
				return PeOptionalHeader32DataImpl.TryCreate(this.file, position, size);
			}
			if (num != 523)
			{
				return null;
			}
			return PeOptionalHeader64DataImpl.TryCreate(this.file, position, size);
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0007F448 File Offset: 0x0007D648
		private PeSectionsData CreateSections(HexPosition position, int sects)
		{
			if (sects != 0 && (!this.file.Span.Contains(position) || !this.file.Span.Contains(position + (ulong)((long)sects * 40L - 1L))))
			{
				return null;
			}
			ArrayField<PeSectionData>[] fields = new ArrayField<PeSectionData>[sects];
			HexPosition currPos = position;
			for (int i = 0; i < fields.Length; i++)
			{
				PeSectionData data = PeSectionDataImpl.TryCreate(this.file, currPos);
				if (data == null)
				{
					return null;
				}
				ArrayField<PeSectionData> field = new ArrayField<PeSectionData>(data, (uint)i);
				fields[i] = field;
				currPos = field.Data.Span.End;
			}
			return new PeSectionsData(new HexBufferSpan(this.file.Buffer, HexSpan.FromBounds(position, currPos)), fields);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0007F50C File Offset: 0x0007D70C
		private bool GuessIsFileLayout()
		{
			Lazy<PeFileLayoutProvider, IOrderable>[] array = this.peFileLayoutProviders;
			for (int i = 0; i < array.Length; i++)
			{
				PeFileLayout kind = array[i].Value.GetLayout(this.file);
				if (kind == PeFileLayout.File)
				{
					return true;
				}
				if (kind == PeFileLayout.Memory)
				{
					return false;
				}
			}
			bool? b = this.DotNetCheckIsFileLayout();
			if (b != null)
			{
				return b.Value;
			}
			if (!this.file.IsNestedFile && this.file.Buffer.IsMemory)
			{
				HexPosition pos = this.file.Span.Start;
				while (pos < this.file.Span.End)
				{
					HexSpanInfo info = this.file.Buffer.GetSpanInfo(pos);
					if (!info.HasData)
					{
						return false;
					}
					pos = info.Span.End;
				}
			}
			return this.DefaultIsFileLayout;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0007F5F4 File Offset: 0x0007D7F4
		private bool? DotNetCheckIsFileLayout()
		{
			if (this.OptionalHeader.DataDirectory.Data.FieldCount <= 14)
			{
				return null;
			}
			uint rva = this.OptionalHeader.DataDirectory.Data[14].Data.VirtualAddress.Data.ReadValue();
			if (rva == 0U)
			{
				return null;
			}
			bool mem = this.CheckDotNet(rva, new Func<uint, HexPosition>(this.MemoryLayout_ToBufferPosition));
			bool file = this.CheckDotNet(rva, new Func<uint, HexPosition>(this.FileLayout_ToBufferPosition));
			if (mem && file)
			{
				return new bool?(this.DefaultIsFileLayout);
			}
			if (mem)
			{
				return new bool?(false);
			}
			if (file)
			{
				return new bool?(true);
			}
			return null;
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x0007F6B3 File Offset: 0x0007D8B3
		private bool DefaultIsFileLayout
		{
			get
			{
				return this.file.IsNestedFile || !this.file.Buffer.IsMemory;
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0007F6D8 File Offset: 0x0007D8D8
		private bool CheckDotNet(uint cor20Rva, Func<uint, HexPosition> rvaToPos)
		{
			HexPosition pos = rvaToPos(cor20Rva);
			if (!this.file.Span.Contains(pos) || !this.file.Span.Contains(pos + 71))
			{
				return false;
			}
			if (this.file.Buffer.ReadUInt32(pos) < 72U)
			{
				return false;
			}
			uint hdrRva = this.file.Buffer.ReadUInt32(pos + 8);
			uint hdrSize = this.file.Buffer.ReadUInt32(pos + 12);
			if (hdrSize < 32U)
			{
				return false;
			}
			pos = rvaToPos(hdrRva);
			return this.file.Span.Contains(pos) && this.file.Span.Contains(pos + (hdrSize - 1U)) && this.file.Buffer.ReadUInt32(pos) == 1112167234U;
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0007F7E0 File Offset: 0x0007D9E0
		private HexPosition MemoryLayout_ToBufferPosition(uint rva)
		{
			return this.file.Span.Start + rva;
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0007F80C File Offset: 0x0007DA0C
		private HexPosition FileLayout_ToBufferPosition(uint rva)
		{
			HexSpan fileSpan = this.file.Span;
			foreach (ImageSectionHeader sect in this.SectionHeaders)
			{
				if (rva >= sect.VirtualAddress && rva < sect.VirtualAddress + Math.Max(sect.VirtualSize, sect.SizeOfRawData))
				{
					return fileSpan.Start + (rva - sect.VirtualAddress + sect.PointerToRawData);
				}
			}
			return fileSpan.Start + rva;
		}

		// Token: 0x04000C08 RID: 3080
		private readonly HexBufferFile file;

		// Token: 0x04000C09 RID: 3081
		private readonly Lazy<PeFileLayoutProvider, IOrderable>[] peFileLayoutProviders;

		// Token: 0x04000C0A RID: 3082
		private readonly bool initFileLayout;
	}
}
