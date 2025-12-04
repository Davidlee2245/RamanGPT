using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000023 RID: 35
	public sealed class ImageDosHeader : FileSection
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003701 File Offset: 0x00001901
		public uint NTHeadersOffset
		{
			get
			{
				return this.ntHeadersOffset;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000370C File Offset: 0x0000190C
		public ImageDosHeader(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			ushort num = reader.ReadUInt16();
			if (verify && num != 23117)
			{
				throw new BadImageFormatException("Invalid DOS signature");
			}
			reader.Position = (uint)(this.startOffset + 60U);
			this.ntHeadersOffset = reader.ReadUInt32();
			base.SetEndoffset(ref reader);
		}

		// Token: 0x04000074 RID: 116
		private readonly uint ntHeadersOffset;
	}
}
