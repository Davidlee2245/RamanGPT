using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B6 RID: 950
	internal sealed class PeHexFileStructureInfoProvider : HexFileStructureInfoProvider
	{
		// Token: 0x0600205F RID: 8287 RVA: 0x0007F8B0 File Offset: 0x0007DAB0
		public override HexSpan? GetFieldReferenceSpan(HexBufferFile file, ComplexData structure, HexPosition position)
		{
			PeOptionalHeaderData optHdr = structure as PeOptionalHeaderData;
			if (optHdr != null)
			{
				return this.GetFieldReferenceSpan(file, optHdr, position);
			}
			PeSectionsData sections = structure as PeSectionsData;
			if (sections != null)
			{
				return this.GetFieldReferenceSpan(file, sections, position);
			}
			return null;
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0007F8F0 File Offset: 0x0007DAF0
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, PeOptionalHeaderData optHdr, HexPosition position)
		{
			if (optHdr.DataDirectory.Data.Span.Contains(position))
			{
				DataDirectoryData data = (DataDirectoryData)optHdr.DataDirectory.Data.GetFieldByPosition(position).Data;
				return DataDirectoryDataUtils.TryGetSpan(file, data, position);
			}
			return null;
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0007F948 File Offset: 0x0007DB48
		private HexSpan? GetFieldReferenceSpan(HexBufferFile file, PeSectionsData sections, HexPosition position)
		{
			BufferField fieldByPosition = sections.GetFieldByPosition(position);
			PeSectionData data = (PeSectionData)((fieldByPosition != null) ? fieldByPosition.Data : null);
			if (data == null)
			{
				return null;
			}
			HexSpan? hexSpan;
			HexSpan? span = hexSpan = PeHexFileStructureInfoProvider.TryGetRvaSpan(file, position, data.VirtualAddress.Data, data.VirtualSize.Data);
			if (hexSpan != null)
			{
				return span;
			}
			span = (hexSpan = PeHexFileStructureInfoProvider.TryGetFileSpan(file, position, data.PointerToRawData.Data, data.SizeOfRawData.Data));
			if (hexSpan != null)
			{
				return span;
			}
			return null;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x0007F9DC File Offset: 0x0007DBDC
		private static HexSpan? TryGetRvaSpan(HexBufferFile file, HexPosition position, RvaData rvaData, UInt32Data sizeData)
		{
			if (!rvaData.Span.Span.Contains(position))
			{
				return null;
			}
			PeHeaders peHeaders = file.GetHeaders<PeHeaders>();
			if (peHeaders == null)
			{
				return null;
			}
			uint rva = rvaData.ReadValue();
			if (rva == 0U)
			{
				return null;
			}
			uint size = sizeData.ReadValue();
			if (size == 0U)
			{
				return null;
			}
			HexPosition pos = peHeaders.RvaToBufferPosition(rva);
			if (pos + size > file.Span.End)
			{
				return new HexSpan?(new HexSpan(pos, 0UL));
			}
			return new HexSpan?(new HexSpan(pos, (ulong)size));
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0007FA94 File Offset: 0x0007DC94
		private static HexSpan? TryGetFileSpan(HexBufferFile file, HexPosition position, FileOffsetData offsetData, UInt32Data sizeData)
		{
			if (!offsetData.Span.Span.Contains(position))
			{
				return null;
			}
			PeHeaders peHeaders = file.GetHeaders<PeHeaders>();
			if (peHeaders == null)
			{
				return null;
			}
			uint offset = offsetData.ReadValue();
			if (offset == 0U)
			{
				return null;
			}
			uint size = sizeData.ReadValue();
			if (size == 0U)
			{
				return null;
			}
			HexPosition pos = peHeaders.FilePositionToBufferPosition((ulong)offset);
			if (pos + size > file.Span.End)
			{
				return new HexSpan?(new HexSpan(pos, 0UL));
			}
			return new HexSpan?(new HexSpan(pos, (ulong)size));
		}
	}
}
