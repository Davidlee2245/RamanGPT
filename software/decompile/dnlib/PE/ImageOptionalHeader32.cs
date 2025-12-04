using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000026 RID: 38
	public sealed class ImageOptionalHeader32 : FileSection, IImageOptionalHeader, IFileSection
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003912 File Offset: 0x00001B12
		public ushort Magic
		{
			get
			{
				return this.magic;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000391A File Offset: 0x00001B1A
		public byte MajorLinkerVersion
		{
			get
			{
				return this.majorLinkerVersion;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003922 File Offset: 0x00001B22
		public byte MinorLinkerVersion
		{
			get
			{
				return this.minorLinkerVersion;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000392A File Offset: 0x00001B2A
		public uint SizeOfCode
		{
			get
			{
				return this.sizeOfCode;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00003932 File Offset: 0x00001B32
		public uint SizeOfInitializedData
		{
			get
			{
				return this.sizeOfInitializedData;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000393A File Offset: 0x00001B3A
		public uint SizeOfUninitializedData
		{
			get
			{
				return this.sizeOfUninitializedData;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003942 File Offset: 0x00001B42
		public RVA AddressOfEntryPoint
		{
			get
			{
				return this.addressOfEntryPoint;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x0000394A File Offset: 0x00001B4A
		public RVA BaseOfCode
		{
			get
			{
				return this.baseOfCode;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00003952 File Offset: 0x00001B52
		public RVA BaseOfData
		{
			get
			{
				return this.baseOfData;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000395A File Offset: 0x00001B5A
		public ulong ImageBase
		{
			get
			{
				return (ulong)this.imageBase;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003963 File Offset: 0x00001B63
		public uint SectionAlignment
		{
			get
			{
				return this.sectionAlignment;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0000396B File Offset: 0x00001B6B
		public uint FileAlignment
		{
			get
			{
				return this.fileAlignment;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00003973 File Offset: 0x00001B73
		public ushort MajorOperatingSystemVersion
		{
			get
			{
				return this.majorOperatingSystemVersion;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000397B File Offset: 0x00001B7B
		public ushort MinorOperatingSystemVersion
		{
			get
			{
				return this.minorOperatingSystemVersion;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00003983 File Offset: 0x00001B83
		public ushort MajorImageVersion
		{
			get
			{
				return this.majorImageVersion;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000398B File Offset: 0x00001B8B
		public ushort MinorImageVersion
		{
			get
			{
				return this.minorImageVersion;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00003993 File Offset: 0x00001B93
		public ushort MajorSubsystemVersion
		{
			get
			{
				return this.majorSubsystemVersion;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000399B File Offset: 0x00001B9B
		public ushort MinorSubsystemVersion
		{
			get
			{
				return this.minorSubsystemVersion;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000039A3 File Offset: 0x00001BA3
		public uint Win32VersionValue
		{
			get
			{
				return this.win32VersionValue;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000039AB File Offset: 0x00001BAB
		public uint SizeOfImage
		{
			get
			{
				return this.sizeOfImage;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000039B3 File Offset: 0x00001BB3
		public uint SizeOfHeaders
		{
			get
			{
				return this.sizeOfHeaders;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000039BB File Offset: 0x00001BBB
		public uint CheckSum
		{
			get
			{
				return this.checkSum;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x000039C3 File Offset: 0x00001BC3
		public Subsystem Subsystem
		{
			get
			{
				return this.subsystem;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000039CB File Offset: 0x00001BCB
		public DllCharacteristics DllCharacteristics
		{
			get
			{
				return this.dllCharacteristics;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000039D3 File Offset: 0x00001BD3
		public ulong SizeOfStackReserve
		{
			get
			{
				return (ulong)this.sizeOfStackReserve;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000039DC File Offset: 0x00001BDC
		public ulong SizeOfStackCommit
		{
			get
			{
				return (ulong)this.sizeOfStackCommit;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000039E5 File Offset: 0x00001BE5
		public ulong SizeOfHeapReserve
		{
			get
			{
				return (ulong)this.sizeOfHeapReserve;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000039EE File Offset: 0x00001BEE
		public ulong SizeOfHeapCommit
		{
			get
			{
				return (ulong)this.sizeOfHeapCommit;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000039F7 File Offset: 0x00001BF7
		public uint LoaderFlags
		{
			get
			{
				return this.loaderFlags;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000039FF File Offset: 0x00001BFF
		public uint NumberOfRvaAndSizes
		{
			get
			{
				return this.numberOfRvaAndSizes;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00003A07 File Offset: 0x00001C07
		public ImageDataDirectory[] DataDirectories
		{
			get
			{
				return this.dataDirectories;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003A10 File Offset: 0x00001C10
		public ImageOptionalHeader32(ref DataReader reader, uint totalSize, bool verify)
		{
			if (totalSize < 96U)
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
			this.baseOfData = (RVA)reader.ReadUInt32();
			this.imageBase = reader.ReadUInt32();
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
			this.sizeOfStackReserve = reader.ReadUInt32();
			this.sizeOfStackCommit = reader.ReadUInt32();
			this.sizeOfHeapReserve = reader.ReadUInt32();
			this.sizeOfHeapCommit = reader.ReadUInt32();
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

		// Token: 0x0400007F RID: 127
		private readonly ushort magic;

		// Token: 0x04000080 RID: 128
		private readonly byte majorLinkerVersion;

		// Token: 0x04000081 RID: 129
		private readonly byte minorLinkerVersion;

		// Token: 0x04000082 RID: 130
		private readonly uint sizeOfCode;

		// Token: 0x04000083 RID: 131
		private readonly uint sizeOfInitializedData;

		// Token: 0x04000084 RID: 132
		private readonly uint sizeOfUninitializedData;

		// Token: 0x04000085 RID: 133
		private readonly RVA addressOfEntryPoint;

		// Token: 0x04000086 RID: 134
		private readonly RVA baseOfCode;

		// Token: 0x04000087 RID: 135
		private readonly RVA baseOfData;

		// Token: 0x04000088 RID: 136
		private readonly uint imageBase;

		// Token: 0x04000089 RID: 137
		private readonly uint sectionAlignment;

		// Token: 0x0400008A RID: 138
		private readonly uint fileAlignment;

		// Token: 0x0400008B RID: 139
		private readonly ushort majorOperatingSystemVersion;

		// Token: 0x0400008C RID: 140
		private readonly ushort minorOperatingSystemVersion;

		// Token: 0x0400008D RID: 141
		private readonly ushort majorImageVersion;

		// Token: 0x0400008E RID: 142
		private readonly ushort minorImageVersion;

		// Token: 0x0400008F RID: 143
		private readonly ushort majorSubsystemVersion;

		// Token: 0x04000090 RID: 144
		private readonly ushort minorSubsystemVersion;

		// Token: 0x04000091 RID: 145
		private readonly uint win32VersionValue;

		// Token: 0x04000092 RID: 146
		private readonly uint sizeOfImage;

		// Token: 0x04000093 RID: 147
		private readonly uint sizeOfHeaders;

		// Token: 0x04000094 RID: 148
		private readonly uint checkSum;

		// Token: 0x04000095 RID: 149
		private readonly Subsystem subsystem;

		// Token: 0x04000096 RID: 150
		private readonly DllCharacteristics dllCharacteristics;

		// Token: 0x04000097 RID: 151
		private readonly uint sizeOfStackReserve;

		// Token: 0x04000098 RID: 152
		private readonly uint sizeOfStackCommit;

		// Token: 0x04000099 RID: 153
		private readonly uint sizeOfHeapReserve;

		// Token: 0x0400009A RID: 154
		private readonly uint sizeOfHeapCommit;

		// Token: 0x0400009B RID: 155
		private readonly uint loaderFlags;

		// Token: 0x0400009C RID: 156
		private readonly uint numberOfRvaAndSizes;

		// Token: 0x0400009D RID: 157
		private readonly ImageDataDirectory[] dataDirectories = new ImageDataDirectory[16];
	}
}
