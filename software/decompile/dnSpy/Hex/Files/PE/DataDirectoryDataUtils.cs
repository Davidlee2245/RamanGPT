using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003AF RID: 943
	internal static class DataDirectoryDataUtils
	{
		// Token: 0x06002015 RID: 8213 RVA: 0x0007E108 File Offset: 0x0007C308
		public static HexSpan? TryGetSpan(HexBufferFile file, DataDirectoryData data, HexPosition position)
		{
			if (!data.VirtualAddress.Data.Span.Span.Contains(position))
			{
				return null;
			}
			uint rva = data.VirtualAddress.Data.ReadValue();
			if (rva == 0U)
			{
				return null;
			}
			uint size = data.Size.Data.ReadValue();
			if (size == 0U)
			{
				return null;
			}
			PeHeaders peHeaders = file.GetHeaders<PeHeaders>();
			if (peHeaders == null)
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
	}
}
