using System;
using System.Diagnostics;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000021 RID: 33
	[DebuggerDisplay("{type}: TS:{timeDateStamp,h} V:{majorVersion,d}.{minorVersion,d} SZ:{sizeOfData} RVA:{addressOfRawData,h} FO:{pointerToRawData,h}")]
	public sealed class ImageDebugDirectory : FileSection
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000363E File Offset: 0x0000183E
		public uint Characteristics
		{
			get
			{
				return this.characteristics;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00003646 File Offset: 0x00001846
		public uint TimeDateStamp
		{
			get
			{
				return this.timeDateStamp;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000BA RID: 186 RVA: 0x0000364E File Offset: 0x0000184E
		public ushort MajorVersion
		{
			get
			{
				return this.majorVersion;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003656 File Offset: 0x00001856
		public ushort MinorVersion
		{
			get
			{
				return this.minorVersion;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000365E File Offset: 0x0000185E
		public ImageDebugType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003666 File Offset: 0x00001866
		public uint SizeOfData
		{
			get
			{
				return this.sizeOfData;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000366E File Offset: 0x0000186E
		public RVA AddressOfRawData
		{
			get
			{
				return (RVA)this.addressOfRawData;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003676 File Offset: 0x00001876
		public FileOffset PointerToRawData
		{
			get
			{
				return (FileOffset)this.pointerToRawData;
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003680 File Offset: 0x00001880
		public ImageDebugDirectory(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.characteristics = reader.ReadUInt32();
			this.timeDateStamp = reader.ReadUInt32();
			this.majorVersion = reader.ReadUInt16();
			this.minorVersion = reader.ReadUInt16();
			this.type = (ImageDebugType)reader.ReadUInt32();
			this.sizeOfData = reader.ReadUInt32();
			this.addressOfRawData = reader.ReadUInt32();
			this.pointerToRawData = reader.ReadUInt32();
			base.SetEndoffset(ref reader);
		}

		// Token: 0x04000058 RID: 88
		private readonly uint characteristics;

		// Token: 0x04000059 RID: 89
		private readonly uint timeDateStamp;

		// Token: 0x0400005A RID: 90
		private readonly ushort majorVersion;

		// Token: 0x0400005B RID: 91
		private readonly ushort minorVersion;

		// Token: 0x0400005C RID: 92
		private readonly ImageDebugType type;

		// Token: 0x0400005D RID: 93
		private readonly uint sizeOfData;

		// Token: 0x0400005E RID: 94
		private readonly uint addressOfRawData;

		// Token: 0x0400005F RID: 95
		private readonly uint pointerToRawData;
	}
}
