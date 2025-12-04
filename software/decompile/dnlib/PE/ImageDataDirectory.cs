using System;
using System.Diagnostics;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000020 RID: 32
	[DebuggerDisplay("{virtualAddress} {dataSize}")]
	public sealed class ImageDataDirectory : FileSection
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000035F8 File Offset: 0x000017F8
		public RVA VirtualAddress
		{
			get
			{
				return this.virtualAddress;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003600 File Offset: 0x00001800
		public uint Size
		{
			get
			{
				return this.dataSize;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003608 File Offset: 0x00001808
		public ImageDataDirectory()
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003610 File Offset: 0x00001810
		public ImageDataDirectory(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.virtualAddress = (RVA)reader.ReadUInt32();
			this.dataSize = reader.ReadUInt32();
			base.SetEndoffset(ref reader);
		}

		// Token: 0x04000056 RID: 86
		private readonly RVA virtualAddress;

		// Token: 0x04000057 RID: 87
		private readonly uint dataSize;
	}
}
