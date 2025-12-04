using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B2 RID: 946
	internal sealed class PeFileHeaderDataImpl : PeFileHeaderData
	{
		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06002031 RID: 8241 RVA: 0x0007E6CC File Offset: 0x0007C8CC
		public override StructField<UInt16EnumData> Machine { get; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x0007E6D4 File Offset: 0x0007C8D4
		public override StructField<UInt16Data> NumberOfSections { get; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x0007E6DC File Offset: 0x0007C8DC
		public override StructField<UnixTime32Data> TimeDateStamp { get; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x0007E6E4 File Offset: 0x0007C8E4
		public override StructField<FileOffsetData> PointerToSymbolTable { get; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002035 RID: 8245 RVA: 0x0007E6EC File Offset: 0x0007C8EC
		public override StructField<UInt32Data> NumberOfSymbols { get; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0007E6F4 File Offset: 0x0007C8F4
		public override StructField<UInt16Data> SizeOfOptionalHeader { get; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x0007E6FC File Offset: 0x0007C8FC
		public override StructField<UInt16FlagsData> Characteristics { get; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06002038 RID: 8248 RVA: 0x0007E704 File Offset: 0x0007C904
		protected override BufferField[] Fields { get; }

		// Token: 0x06002039 RID: 8249 RVA: 0x0007E70C File Offset: 0x0007C90C
		private PeFileHeaderDataImpl(HexBufferSpan span) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Machine = new StructField<UInt16EnumData>("Machine", new UInt16EnumData(buffer, pos, PeFileHeaderDataImpl.machineEnumFieldInfos));
			this.NumberOfSections = new StructField<UInt16Data>("NumberOfSections", new UInt16Data(buffer, pos + 2));
			this.TimeDateStamp = new StructField<UnixTime32Data>("TimeDateStamp", new UnixTime32Data(buffer, pos + 4));
			this.PointerToSymbolTable = new StructField<FileOffsetData>("PointerToSymbolTable", new FileOffsetData(buffer, pos + 8));
			this.NumberOfSymbols = new StructField<UInt32Data>("NumberOfSymbols", new UInt32Data(buffer, pos + 12));
			this.SizeOfOptionalHeader = new StructField<UInt16Data>("SizeOfOptionalHeader", new UInt16Data(buffer, pos + 16));
			this.Characteristics = new StructField<UInt16FlagsData>("Characteristics", new UInt16FlagsData(buffer, pos + 18, PeFileHeaderDataImpl.characteristicsFlagInfos));
			BufferField[] array = new StructField[]
			{
				this.Machine,
				this.NumberOfSections,
				this.TimeDateStamp,
				this.PointerToSymbolTable,
				this.NumberOfSymbols,
				this.SizeOfOptionalHeader,
				this.Characteristics
			};
			this.Fields = array;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x0007E878 File Offset: 0x0007CA78
		public static PeFileHeaderData TryCreate(HexBufferFile file, HexPosition position)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (!file.Span.Contains(position) || !file.Span.Contains(position + 20 - 1))
			{
				return null;
			}
			return new PeFileHeaderDataImpl(new HexBufferSpan(file.Buffer, new HexSpan(position, 20UL)));
		}

		// Token: 0x04000BF9 RID: 3065
		private static readonly ReadOnlyCollection<EnumFieldInfo> machineEnumFieldInfos = new ReadOnlyCollection<EnumFieldInfo>(new EnumFieldInfo[]
		{
			new EnumFieldInfo(332UL, "I386"),
			new EnumFieldInfo(34404UL, "AMD64"),
			new EnumFieldInfo(512UL, "IA64"),
			new EnumFieldInfo(452UL, "ARMNT"),
			new EnumFieldInfo(43620UL, "ARM64"),
			new EnumFieldInfo(0UL, "UNKNOWN"),
			new EnumFieldInfo(354UL, "R3000"),
			new EnumFieldInfo(358UL, "R4000"),
			new EnumFieldInfo(360UL, "R10000"),
			new EnumFieldInfo(361UL, "WCEMIPSV2"),
			new EnumFieldInfo(388UL, "ALPHA"),
			new EnumFieldInfo(418UL, "SH3"),
			new EnumFieldInfo(419UL, "SH3DSP"),
			new EnumFieldInfo(420UL, "SH3E"),
			new EnumFieldInfo(422UL, "SH4"),
			new EnumFieldInfo(424UL, "SH5"),
			new EnumFieldInfo(448UL, "ARM"),
			new EnumFieldInfo(450UL, "THUMB"),
			new EnumFieldInfo(467UL, "AM33"),
			new EnumFieldInfo(496UL, "POWERPC"),
			new EnumFieldInfo(497UL, "POWERPCFP"),
			new EnumFieldInfo(614UL, "MIPS16"),
			new EnumFieldInfo(644UL, "ALPHA64"),
			new EnumFieldInfo(870UL, "MIPSFPU"),
			new EnumFieldInfo(1126UL, "MIPSFPU16"),
			new EnumFieldInfo(1312UL, "TRICORE"),
			new EnumFieldInfo(3311UL, "CEF"),
			new EnumFieldInfo(3772UL, "EBC"),
			new EnumFieldInfo(36929UL, "M32R"),
			new EnumFieldInfo(49390UL, "CEE")
		});

		// Token: 0x04000BFA RID: 3066
		private static readonly ReadOnlyCollection<FlagInfo> characteristicsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "RELOCS_STRIPPED"),
			new FlagInfo(2UL, "EXECUTABLE_IMAGE"),
			new FlagInfo(4UL, "LINE_NUMS_STRIPPED"),
			new FlagInfo(8UL, "LOCAL_SYMS_STRIPPED"),
			new FlagInfo(16UL, "AGGRESIVE_WS_TRIM"),
			new FlagInfo(32UL, "LARGE_ADDRESS_AWARE"),
			new FlagInfo(64UL, "RESERVED"),
			new FlagInfo(128UL, "BYTES_REVERSED_LO"),
			new FlagInfo(256UL, "32BIT_MACHINE"),
			new FlagInfo(512UL, "DEBUG_STRIPPED"),
			new FlagInfo(1024UL, "REMOVABLE_RUN_FROM_SWAP"),
			new FlagInfo(2048UL, "NET_RUN_FROM_SWAP"),
			new FlagInfo(4096UL, "SYSTEM"),
			new FlagInfo(8192UL, "DLL"),
			new FlagInfo(16384UL, "UP_SYSTEM_ONLY"),
			new FlagInfo(32768UL, "BYTES_REVERSED_HI")
		});
	}
}
