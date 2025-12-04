using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000025 RID: 37
	public sealed class ImageNTHeaders : FileSection
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000382B File Offset: 0x00001A2B
		public uint Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003833 File Offset: 0x00001A33
		public ImageFileHeader FileHeader
		{
			get
			{
				return this.imageFileHeader;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000383B File Offset: 0x00001A3B
		public IImageOptionalHeader OptionalHeader
		{
			get
			{
				return this.imageOptionalHeader;
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003844 File Offset: 0x00001A44
		public ImageNTHeaders(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.signature = reader.ReadUInt32();
			if (verify && (ushort)this.signature != 17744)
			{
				throw new BadImageFormatException("Invalid NT headers signature");
			}
			this.imageFileHeader = new ImageFileHeader(ref reader, verify);
			this.imageOptionalHeader = this.CreateImageOptionalHeader(ref reader, verify);
			base.SetEndoffset(ref reader);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000038A8 File Offset: 0x00001AA8
		private IImageOptionalHeader CreateImageOptionalHeader(ref DataReader reader, bool verify)
		{
			ushort num = reader.ReadUInt16();
			reader.Position -= 2U;
			IImageOptionalHeader result;
			if (num != 267)
			{
				if (num != 523)
				{
					throw new BadImageFormatException("Invalid optional header magic");
				}
				result = new ImageOptionalHeader64(ref reader, this.imageFileHeader.SizeOfOptionalHeader, verify);
			}
			else
			{
				result = new ImageOptionalHeader32(ref reader, this.imageFileHeader.SizeOfOptionalHeader, verify);
			}
			return result;
		}

		// Token: 0x0400007C RID: 124
		private readonly uint signature;

		// Token: 0x0400007D RID: 125
		private readonly ImageFileHeader imageFileHeader;

		// Token: 0x0400007E RID: 126
		private readonly IImageOptionalHeader imageOptionalHeader;
	}
}
