using System;
using System.Diagnostics;
using System.Text;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000028 RID: 40
	[DebuggerDisplay("RVA:{virtualAddress} VS:{virtualSize} FO:{pointerToRawData} FS:{sizeOfRawData} {displayName}")]
	public sealed class ImageSectionHeader : FileSection
	{
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00003F28 File Offset: 0x00002128
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00003F30 File Offset: 0x00002130
		public byte[] Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00003F38 File Offset: 0x00002138
		public uint VirtualSize
		{
			get
			{
				return this.virtualSize;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00003F40 File Offset: 0x00002140
		public RVA VirtualAddress
		{
			get
			{
				return this.virtualAddress;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00003F48 File Offset: 0x00002148
		public uint SizeOfRawData
		{
			get
			{
				return this.sizeOfRawData;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00003F50 File Offset: 0x00002150
		public uint PointerToRawData
		{
			get
			{
				return this.pointerToRawData;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00003F58 File Offset: 0x00002158
		public uint PointerToRelocations
		{
			get
			{
				return this.pointerToRelocations;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00003F60 File Offset: 0x00002160
		public uint PointerToLinenumbers
		{
			get
			{
				return this.pointerToLinenumbers;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00003F68 File Offset: 0x00002168
		public ushort NumberOfRelocations
		{
			get
			{
				return this.numberOfRelocations;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00003F70 File Offset: 0x00002170
		public ushort NumberOfLinenumbers
		{
			get
			{
				return this.numberOfLinenumbers;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00003F78 File Offset: 0x00002178
		public uint Characteristics
		{
			get
			{
				return this.characteristics;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00003F80 File Offset: 0x00002180
		public ImageSectionHeader(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.name = reader.ReadBytes(8);
			this.virtualSize = reader.ReadUInt32();
			this.virtualAddress = (RVA)reader.ReadUInt32();
			this.sizeOfRawData = reader.ReadUInt32();
			this.pointerToRawData = reader.ReadUInt32();
			this.pointerToRelocations = reader.ReadUInt32();
			this.pointerToLinenumbers = reader.ReadUInt32();
			this.numberOfRelocations = reader.ReadUInt16();
			this.numberOfLinenumbers = reader.ReadUInt16();
			this.characteristics = reader.ReadUInt32();
			base.SetEndoffset(ref reader);
			this.displayName = ImageSectionHeader.ToString(this.name);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000402C File Offset: 0x0000222C
		private static string ToString(byte[] name)
		{
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			foreach (byte b in name)
			{
				if (b == 0)
				{
					break;
				}
				stringBuilder.Append((char)b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000BC RID: 188
		private readonly string displayName;

		// Token: 0x040000BD RID: 189
		private readonly byte[] name;

		// Token: 0x040000BE RID: 190
		private readonly uint virtualSize;

		// Token: 0x040000BF RID: 191
		private readonly RVA virtualAddress;

		// Token: 0x040000C0 RID: 192
		private readonly uint sizeOfRawData;

		// Token: 0x040000C1 RID: 193
		private readonly uint pointerToRawData;

		// Token: 0x040000C2 RID: 194
		private readonly uint pointerToRelocations;

		// Token: 0x040000C3 RID: 195
		private readonly uint pointerToLinenumbers;

		// Token: 0x040000C4 RID: 196
		private readonly ushort numberOfRelocations;

		// Token: 0x040000C5 RID: 197
		private readonly ushort numberOfLinenumbers;

		// Token: 0x040000C6 RID: 198
		private readonly uint characteristics;
	}
}
