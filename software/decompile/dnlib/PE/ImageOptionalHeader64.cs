using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000027 RID: 39
	public sealed class ImageOptionalHeader64 : FileSection, IImageOptionalHeader, IFileSection
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00003C28 File Offset: 0x00001E28
		public ushort Magic
		{
			get
			{
				return this.magic;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00003C30 File Offset: 0x00001E30
		public byte MajorLinkerVersion
		{
			get
			{
				return this.majorLinkerVersion;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00003C38 File Offset: 0x00001E38
		public byte MinorLinkerVersion
		{
			get
			{
				return this.minorLinkerVersion;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00003C40 File Offset: 0x00001E40
		public uint SizeOfCode
		{
			get
			{
				return this.sizeOfCode;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00003C48 File Offset: 0x00001E48
		public uint SizeOfInitializedData
		{
			get
			{
				return this.sizeOfInitializedData;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00003C50 File Offset: 0x00001E50
		public uint SizeOfUninitializedData
		{
			get
			{
				return this.sizeOfUninitializedData;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00003C58 File Offset: 0x00001E58
		public RVA AddressOfEntryPoint
		{
			get
			{
				return this.addressOfEntryPoint;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00003C60 File Offset: 0x00001E60
		public RVA BaseOfCode
		{
			get
			{
				return this.baseOfCode;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00003C68 File Offset: 0x00001E68
		public RVA BaseOfData
		{
			get
			{
				return (RVA)0U;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003C6B File Offset: 0x00001E6B
		public ulong ImageBase
		{
			get
			{
				return this.imageBase;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00003C73 File Offset: 0x00001E73
		public uint SectionAlignment
		{
			get
			{
				return this.sectionAlignment;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00003C7B File Offset: 0x00001E7B
		public uint FileAlignment
		{
			get
			{
				return this.fileAlignment;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00003C83 File Offset: 0x00001E83
		public ushort MajorOperatingSystemVersion
		{
			get
			{
				return this.majorOperatingSystemVersion;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00003C8B File Offset: 0x00001E8B
		public ushort MinorOperatingSystemVersion
		{
			get
			{
				return this.minorOperatingSystemVersion;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00003C93 File Offset: 0x00001E93
		public ushort MajorImageVersion
		{
			get
			{
				return this.majorImageVersion;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00003C9B File Offset: 0x00001E9B
		public ushort MinorImageVersion
		{
			get
			{
				return this.minorImageVersion;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00003CA3 File Offset: 0x00001EA3
		public ushort MajorSubsystemVersion
		{
			get
			{
				return this.majorSubsystemVersion;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00003CAB File Offset: 0x00001EAB
		public ushort MinorSubsystemVersion
		{
			get
			{
				return this.minorSubsystemVersion;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00003CB3 File Offset: 0x00001EB3
		public uint Win32VersionValue
		{
			get
			{
				return this.win32VersionValue;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00003CBB File Offset: 0x00001EBB
		public uint SizeOfImage
		{
			get
			{
				return this.sizeOfImage;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public uint SizeOfHeaders
		{
			get
			{
				return this.sizeOfHeaders;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00003CCB File Offset: 0x00001ECB
		public uint CheckSum
		{
			get
			{
				return this.checkSum;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00003CD3 File Offset: 0x00001ED3
		public Subsystem Subsystem
		{
			get
			{
				return this.subsystem;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00003CDB File Offset: 0x00001EDB
		public DllCharacteristics DllCharacteristics
		{
			get
			{
				return this.dllCharacteristics;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00003CE3 File Offset: 0x00001EE3
		public ulong SizeOfStackReserve
		{
			get
			{
				return this.sizeOfStackReserve;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00003CEB File Offset: 0x00001EEB
		public ulong SizeOfStackCommit
		{
			get
			{
				return this.sizeOfStackCommit;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003CF3 File Offset: 0x00001EF3
		public ulong SizeOfHeapReserve
		{
			get
			{
				return this.sizeOfHeapReserve;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00003CFB File Offset: 0x00001EFB
		public ulong SizeOfHeapCommit
		{
			get
			{
				return this.sizeOfHeapCommit;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00003D03 File Offset: 0x00001F03
		public uint LoaderFlags
		{
			get
			{
				return this.loaderFlags;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00003D0B File Offset: 0x00001F0B
		public uint NumberOfRvaAndSizes
		{
			get
			{
				return this.numberOfRvaAndSizes;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00003D13 File Offset: 0x00001F13
		public ImageDataDirectory[] DataDirectories
		{
			get
			{
				return this.dataDirectories;
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00003D1C File Offset: 0x00001F1C
		public ImageOptionalHeader64(ref DataReader reader, uint totalSize, bool verify)
		{
			if (totalSize < 112U)
			{
				throw new BadImageFormatException("Invalid optional header size");
			}
			if (verify && (ulong)reader.Position + (ulong)totalSize > (ulong)reader.Length)
			{
				throw new BadImageFormatException("Invalid optional header size");
			}
			base.SetStartOffset(ref reader);
			this.magic = reader.ReadUInt16();
			this.majorLinkerVersion = reader.ReadByte();
			this.minorLinkerVersion = reader.ReadByte();
			this.sizeOfCode = reader.ReadUInt32();
			this.sizeOfInitializedData = reader.ReadUInt32();
			this.sizeOfUninitializedData = reader.ReadUInt32();
			this.addressOfEntryPoint = (RVA)reader.ReadUInt32();
			this.baseOfCode = (RVA)reader.ReadUInt32();
			this.imageBase = reader.ReadUInt64();
			this.sectionAlignment = reader.ReadUInt32();
			this.fileAlignment = reader.ReadUInt32();
			this.majorOperatingSystemVersion = reader.ReadUInt16();
			this.minorOperatingSystemVersion = reader.ReadUInt16();
			this.majorImageVersion = reader.ReadUInt16();
			this.minorImageVersion = reader.ReadUInt16();
			this.majorSubsystemVersion = reader.ReadUInt16();
			this.minorSubsystemVersion = reader.ReadUInt16();
			this.win32VersionValue = reader.ReadUInt32();
			this.sizeOfImage = reader.ReadUInt32();
			this.sizeOfHeaders = reader.ReadUInt32();
			this.checkSum = reader.ReadUInt32();
			this.subsystem = (Subsystem)reader.ReadUInt16();
			this.dllCharacteristics = (DllCharacteristics)reader.ReadUInt16();
			this.sizeOfStackReserve = reader.ReadUInt64();
			this.sizeOfStackCommit = reader.ReadUInt64();
			this.sizeOfHeapReserve = reader.ReadUInt64();
			this.sizeOfHeapCommit = reader.ReadUInt64();
			this.loaderFlags = reader.ReadUInt32();
			this.numberOfRvaAndSizes = reader.ReadUInt32();
			for (int i = 0; i < this.dataDirectories.Length; i++)
			{
				if (reader.Position - (uint)this.startOffset + 8U <= totalSize)
				{
					this.dataDirectories[i] = new ImageDataDirectory(ref reader, verify);
				}
				else
				{
					this.dataDirectories[i] = new ImageDataDirectory();
				}
			}
			reader.Position = (uint)(this.startOffset + totalSize);
			base.SetEndoffset(ref reader);
		}

		// Token: 0x0400009E RID: 158
		private readonly ushort magic;

		// Token: 0x0400009F RID: 159
		private readonly byte majorLinkerVersion;

		// Token: 0x040000A0 RID: 160
		private readonly byte minorLinkerVersion;

		// Token: 0x040000A1 RID: 161
		private readonly uint sizeOfCode;

		// Token: 0x040000A2 RID: 162
		private readonly uint sizeOfInitializedData;

		// Token: 0x040000A3 RID: 163
		private readonly uint sizeOfUninitializedData;

		// Token: 0x040000A4 RID: 164
		private readonly RVA addressOfEntryPoint;

		// Token: 0x040000A5 RID: 165
		private readonly RVA baseOfCode;

		// Token: 0x040000A6 RID: 166
		private readonly ulong imageBase;

		// Token: 0x040000A7 RID: 167
		private readonly uint sectionAlignment;

		// Token: 0x040000A8 RID: 168
		private readonly uint fileAlignment;

		// Token: 0x040000A9 RID: 169
		private readonly ushort majorOperatingSystemVersion;

		// Token: 0x040000AA RID: 170
		private readonly ushort minorOperatingSystemVersion;

		// Token: 0x040000AB RID: 171
		private readonly ushort majorImageVersion;

		// Token: 0x040000AC RID: 172
		private readonly ushort minorImageVersion;

		// Token: 0x040000AD RID: 173
		private readonly ushort majorSubsystemVersion;

		// Token: 0x040000AE RID: 174
		private readonly ushort minorSubsystemVersion;

		// Token: 0x040000AF RID: 175
		private readonly uint win32VersionValue;

		// Token: 0x040000B0 RID: 176
		private readonly uint sizeOfImage;

		// Token: 0x040000B1 RID: 177
		private readonly uint sizeOfHeaders;

		// Token: 0x040000B2 RID: 178
		private readonly uint checkSum;

		// Token: 0x040000B3 RID: 179
		private readonly Subsystem subsystem;

		// Token: 0x040000B4 RID: 180
		private readonly DllCharacteristics dllCharacteristics;

		// Token: 0x040000B5 RID: 181
		private readonly ulong sizeOfStackReserve;

		// Token: 0x040000B6 RID: 182
		private readonly ulong sizeOfStackCommit;

		// Token: 0x040000B7 RID: 183
		private readonly ulong sizeOfHeapReserve;

		// Token: 0x040000B8 RID: 184
		private readonly ulong sizeOfHeapCommit;

		// Token: 0x040000B9 RID: 185
		private readonly uint loaderFlags;

		// Token: 0x040000BA RID: 186
		private readonly uint numberOfRvaAndSizes;

		// Token: 0x040000BB RID: 187
		private readonly ImageDataDirectory[] dataDirectories = new ImageDataDirectory[16];
	}
}
