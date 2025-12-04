using System;
using System.Collections.ObjectModel;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B9 RID: 953
	internal sealed class PeSectionDataImpl : PeSectionData
	{
		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x00080CCC File Offset: 0x0007EECC
		public override StructField<StringData> SectionName { get; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x00080CD4 File Offset: 0x0007EED4
		public override StructField<UInt32Data> VirtualSize { get; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x00080CDC File Offset: 0x0007EEDC
		public override StructField<RvaData> VirtualAddress { get; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00080CE4 File Offset: 0x0007EEE4
		public override StructField<UInt32Data> SizeOfRawData { get; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x00080CEC File Offset: 0x0007EEEC
		public override StructField<FileOffsetData> PointerToRawData { get; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00080CF4 File Offset: 0x0007EEF4
		public override StructField<FileOffsetData> PointerToRelocations { get; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x00080CFC File Offset: 0x0007EEFC
		public override StructField<FileOffsetData> PointerToLinenumbers { get; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x00080D04 File Offset: 0x0007EF04
		public override StructField<UInt16Data> NumberOfRelocations { get; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x00080D0C File Offset: 0x0007EF0C
		public override StructField<UInt16Data> NumberOfLinenumbers { get; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x00080D14 File Offset: 0x0007EF14
		public override StructField<UInt32FlagsData> Characteristics { get; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x00080D1C File Offset: 0x0007EF1C
		protected override BufferField[] Fields { get; }

		// Token: 0x060020B5 RID: 8373 RVA: 0x00080D24 File Offset: 0x0007EF24
		private PeSectionDataImpl(HexBufferSpan span) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.SectionName = new StructField<StringData>("Name", new StringData(buffer, pos, 8, Encoding.ASCII));
			this.VirtualSize = new StructField<UInt32Data>("VirtualSize", new UInt32Data(buffer, pos + 8));
			this.VirtualAddress = new StructField<RvaData>("VirtualAddress", new RvaData(buffer, pos + 12));
			this.SizeOfRawData = new StructField<UInt32Data>("SizeOfRawData", new UInt32Data(buffer, pos + 16));
			this.PointerToRawData = new StructField<FileOffsetData>("PointerToRawData", new FileOffsetData(buffer, pos + 20));
			this.PointerToRelocations = new StructField<FileOffsetData>("PointerToRelocations", new FileOffsetData(buffer, pos + 24));
			this.PointerToLinenumbers = new StructField<FileOffsetData>("PointerToLinenumbers", new FileOffsetData(buffer, pos + 28));
			this.NumberOfRelocations = new StructField<UInt16Data>("NumberOfRelocations", new UInt16Data(buffer, pos + 32));
			this.NumberOfLinenumbers = new StructField<UInt16Data>("NumberOfLinenumbers", new UInt16Data(buffer, pos + 34));
			this.Characteristics = new StructField<UInt32FlagsData>("Characteristics", new UInt32FlagsData(buffer, pos + 36, PeSectionDataImpl.characteristicsFlagInfos));
			this.Fields = new BufferField[]
			{
				this.SectionName,
				this.VirtualSize,
				this.VirtualAddress,
				this.SizeOfRawData,
				this.PointerToRawData,
				this.PointerToRelocations,
				this.PointerToLinenumbers,
				this.NumberOfRelocations,
				this.NumberOfLinenumbers,
				this.Characteristics
			};
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00080F14 File Offset: 0x0007F114
		public static PeSectionData TryCreate(HexBufferFile file, HexPosition position)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (!file.Span.Contains(position) || !file.Span.Contains(position + 40 - 1))
			{
				return null;
			}
			return new PeSectionDataImpl(new HexBufferSpan(file.Buffer, new HexSpan(position, 40UL)));
		}

		// Token: 0x04000C57 RID: 3159
		private static readonly ReadOnlyCollection<FlagInfo> characteristicsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(8UL, "TYPE_NO_PAD"),
			new FlagInfo(32UL, "CNT_CODE"),
			new FlagInfo(64UL, "CNT_INITIALIZED_DATA"),
			new FlagInfo(128UL, "CNT_UNINITIALIZED_DATA"),
			new FlagInfo(256UL, "LNK_OTHER"),
			new FlagInfo(512UL, "LNK_INFO"),
			new FlagInfo(2048UL, "LNK_REMOVE"),
			new FlagInfo(4096UL, "LNK_COMDAT"),
			new FlagInfo(16384UL, "NO_DEFER_SPEC_EXC"),
			new FlagInfo(32768UL, "GPREL"),
			new FlagInfo(131072UL, "MEM_PURGEABLE"),
			new FlagInfo(262144UL, "MEM_LOCKED"),
			new FlagInfo(524288UL, "MEM_PRELOAD"),
			FlagInfo.CreateEnumName(15728640UL, "ALIGNMENT"),
			new FlagInfo(15728640UL, 1048576UL, "ALIGN_1BYTES"),
			new FlagInfo(15728640UL, 2097152UL, "ALIGN_2BYTES"),
			new FlagInfo(15728640UL, 3145728UL, "ALIGN_4BYTES"),
			new FlagInfo(15728640UL, 4194304UL, "ALIGN_8BYTES"),
			new FlagInfo(15728640UL, 5242880UL, "ALIGN_16BYTES"),
			new FlagInfo(15728640UL, 6291456UL, "ALIGN_32BYTES"),
			new FlagInfo(15728640UL, 7340032UL, "ALIGN_64BYTES"),
			new FlagInfo(15728640UL, 8388608UL, "ALIGN_128BYTES"),
			new FlagInfo(15728640UL, 9437184UL, "ALIGN_256BYTES"),
			new FlagInfo(15728640UL, 10485760UL, "ALIGN_512BYTES"),
			new FlagInfo(15728640UL, 11534336UL, "ALIGN_1024BYTES"),
			new FlagInfo(15728640UL, 12582912UL, "ALIGN_2048BYTES"),
			new FlagInfo(15728640UL, 13631488UL, "ALIGN_4096BYTES"),
			new FlagInfo(15728640UL, 14680064UL, "ALIGN_8192BYTES"),
			new FlagInfo(16777216UL, "LNK_NRELOC_OVFL"),
			new FlagInfo(33554432UL, "MEM_DISCARDABLE"),
			new FlagInfo(67108864UL, "MEM_NOT_CACHED"),
			new FlagInfo(134217728UL, "MEM_NOT_PAGED"),
			new FlagInfo(268435456UL, "MEM_SHARED"),
			new FlagInfo(536870912UL, "MEM_EXECUTE"),
			new FlagInfo(1073741824UL, "MEM_READ"),
			new FlagInfo((ulong)int.MinValue, "MEM_WRITE")
		});
	}
}
