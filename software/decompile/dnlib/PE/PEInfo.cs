using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000032 RID: 50
	internal sealed class PEInfo
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000483D File Offset: 0x00002A3D
		public ImageDosHeader ImageDosHeader
		{
			get
			{
				return this.imageDosHeader;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00004845 File Offset: 0x00002A45
		public ImageNTHeaders ImageNTHeaders
		{
			get
			{
				return this.imageNTHeaders;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000484D File Offset: 0x00002A4D
		public ImageSectionHeader[] ImageSectionHeaders
		{
			get
			{
				return this.imageSectionHeaders;
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004858 File Offset: 0x00002A58
		public PEInfo(ref DataReader reader, bool verify)
		{
			reader.Position = 0U;
			this.imageDosHeader = new ImageDosHeader(ref reader, verify);
			if (verify && this.imageDosHeader.NTHeadersOffset == 0U)
			{
				throw new BadImageFormatException("Invalid NT headers offset");
			}
			reader.Position = this.imageDosHeader.NTHeadersOffset;
			this.imageNTHeaders = new ImageNTHeaders(ref reader, verify);
			reader.Position = (uint)(this.imageNTHeaders.OptionalHeader.StartOffset + this.imageNTHeaders.FileHeader.SizeOfOptionalHeader);
			int num = this.imageNTHeaders.FileHeader.NumberOfSections;
			if (num > 0)
			{
				DataReader dataReader = reader;
				dataReader.Position += 20U;
				uint num2 = dataReader.ReadUInt32();
				num = Math.Min(num, (int)((num2 - reader.Position) / 40U));
			}
			this.imageSectionHeaders = new ImageSectionHeader[num];
			for (int i = 0; i < this.imageSectionHeaders.Length; i++)
			{
				this.imageSectionHeaders[i] = new ImageSectionHeader(ref reader, verify);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004954 File Offset: 0x00002B54
		public ImageSectionHeader ToImageSectionHeader(FileOffset offset)
		{
			foreach (ImageSectionHeader imageSectionHeader in this.imageSectionHeaders)
			{
				if ((ulong)offset >= (ulong)imageSectionHeader.PointerToRawData && (ulong)offset < (ulong)(imageSectionHeader.PointerToRawData + imageSectionHeader.SizeOfRawData))
				{
					return imageSectionHeader;
				}
			}
			return null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000499C File Offset: 0x00002B9C
		public ImageSectionHeader ToImageSectionHeader(RVA rva)
		{
			foreach (ImageSectionHeader imageSectionHeader in this.imageSectionHeaders)
			{
				if (rva >= imageSectionHeader.VirtualAddress && rva < imageSectionHeader.VirtualAddress + Math.Max(imageSectionHeader.VirtualSize, imageSectionHeader.SizeOfRawData))
				{
					return imageSectionHeader;
				}
			}
			return null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000049EC File Offset: 0x00002BEC
		public RVA ToRVA(FileOffset offset)
		{
			ImageSectionHeader imageSectionHeader = this.ToImageSectionHeader(offset);
			if (imageSectionHeader != null)
			{
				return (RVA)(offset - imageSectionHeader.PointerToRawData + (uint)imageSectionHeader.VirtualAddress);
			}
			return (RVA)offset;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00004A18 File Offset: 0x00002C18
		public FileOffset ToFileOffset(RVA rva)
		{
			ImageSectionHeader imageSectionHeader = this.ToImageSectionHeader(rva);
			if (imageSectionHeader != null)
			{
				return (FileOffset)(rva - (uint)imageSectionHeader.VirtualAddress + imageSectionHeader.PointerToRawData);
			}
			return (FileOffset)rva;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00004A41 File Offset: 0x00002C41
		private static ulong AlignUp(ulong val, uint alignment)
		{
			return val + (ulong)alignment - 1UL & ~(ulong)(alignment - 1U);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00004A50 File Offset: 0x00002C50
		public uint GetImageSize()
		{
			IImageOptionalHeader optionalHeader = this.ImageNTHeaders.OptionalHeader;
			uint sectionAlignment = optionalHeader.SectionAlignment;
			ulong num = PEInfo.AlignUp((ulong)optionalHeader.SizeOfHeaders, sectionAlignment);
			foreach (ImageSectionHeader imageSectionHeader in this.imageSectionHeaders)
			{
				ulong num2 = PEInfo.AlignUp((ulong)imageSectionHeader.VirtualAddress + (ulong)Math.Max(imageSectionHeader.VirtualSize, imageSectionHeader.SizeOfRawData), sectionAlignment);
				if (num2 > num)
				{
					num = num2;
				}
			}
			return (uint)Math.Min(num, (ulong)-1);
		}

		// Token: 0x04000102 RID: 258
		private readonly ImageDosHeader imageDosHeader;

		// Token: 0x04000103 RID: 259
		private readonly ImageNTHeaders imageNTHeaders;

		// Token: 0x04000104 RID: 260
		private readonly ImageSectionHeader[] imageSectionHeaders;
	}
}
