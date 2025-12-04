using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000024 RID: 36
	public sealed class ImageFileHeader : FileSection
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003765 File Offset: 0x00001965
		public Machine Machine
		{
			get
			{
				return this.machine;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000376D File Offset: 0x0000196D
		public int NumberOfSections
		{
			get
			{
				return (int)this.numberOfSections;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00003775 File Offset: 0x00001975
		public uint TimeDateStamp
		{
			get
			{
				return this.timeDateStamp;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000377D File Offset: 0x0000197D
		public uint PointerToSymbolTable
		{
			get
			{
				return this.pointerToSymbolTable;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00003785 File Offset: 0x00001985
		public uint NumberOfSymbols
		{
			get
			{
				return this.numberOfSymbols;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000378D File Offset: 0x0000198D
		public uint SizeOfOptionalHeader
		{
			get
			{
				return (uint)this.sizeOfOptionalHeader;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003795 File Offset: 0x00001995
		public Characteristics Characteristics
		{
			get
			{
				return this.characteristics;
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000037A0 File Offset: 0x000019A0
		public ImageFileHeader(ref DataReader reader, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.machine = (Machine)reader.ReadUInt16();
			this.numberOfSections = reader.ReadUInt16();
			this.timeDateStamp = reader.ReadUInt32();
			this.pointerToSymbolTable = reader.ReadUInt32();
			this.numberOfSymbols = reader.ReadUInt32();
			this.sizeOfOptionalHeader = reader.ReadUInt16();
			this.characteristics = (Characteristics)reader.ReadUInt16();
			base.SetEndoffset(ref reader);
			if (verify && this.sizeOfOptionalHeader == 0)
			{
				throw new BadImageFormatException("Invalid SizeOfOptionalHeader");
			}
		}

		// Token: 0x04000075 RID: 117
		private readonly Machine machine;

		// Token: 0x04000076 RID: 118
		private readonly ushort numberOfSections;

		// Token: 0x04000077 RID: 119
		private readonly uint timeDateStamp;

		// Token: 0x04000078 RID: 120
		private readonly uint pointerToSymbolTable;

		// Token: 0x04000079 RID: 121
		private readonly uint numberOfSymbols;

		// Token: 0x0400007A RID: 122
		private readonly ushort sizeOfOptionalHeader;

		// Token: 0x0400007B RID: 123
		private readonly Characteristics characteristics;
	}
}
