using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B8 RID: 952
	internal sealed class PeOptionalHeader64DataImpl : PeOptionalHeader64Data
	{
		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002089 RID: 8329 RVA: 0x000805D0 File Offset: 0x0007E7D0
		public override StructField<UInt16Data> Magic { get; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x000805D8 File Offset: 0x0007E7D8
		public override StructField<ByteData> MajorLinkerVersion { get; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x000805E0 File Offset: 0x0007E7E0
		public override StructField<ByteData> MinorLinkerVersion { get; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x000805E8 File Offset: 0x0007E7E8
		public override StructField<UInt32Data> SizeOfCode { get; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x000805F0 File Offset: 0x0007E7F0
		public override StructField<UInt32Data> SizeOfInitializedData { get; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x000805F8 File Offset: 0x0007E7F8
		public override StructField<UInt32Data> SizeOfUninitializedData { get; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x0600208F RID: 8335 RVA: 0x00080600 File Offset: 0x0007E800
		public override StructField<RvaData> AddressOfEntryPoint { get; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x00080608 File Offset: 0x0007E808
		public override StructField<RvaData> BaseOfCode { get; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002091 RID: 8337 RVA: 0x00080610 File Offset: 0x0007E810
		public override StructField<UInt64Data> ImageBase { get; }

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x00080618 File Offset: 0x0007E818
		public override StructField<UInt32Data> SectionAlignment { get; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002093 RID: 8339 RVA: 0x00080620 File Offset: 0x0007E820
		public override StructField<UInt32Data> FileAlignment { get; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x00080628 File Offset: 0x0007E828
		public override StructField<UInt16Data> MajorOperatingSystemVersion { get; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x00080630 File Offset: 0x0007E830
		public override StructField<UInt16Data> MinorOperatingSystemVersion { get; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x00080638 File Offset: 0x0007E838
		public override StructField<UInt16Data> MajorImageVersion { get; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x00080640 File Offset: 0x0007E840
		public override StructField<UInt16Data> MinorImageVersion { get; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x00080648 File Offset: 0x0007E848
		public override StructField<UInt16Data> MajorSubsystemVersion { get; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x00080650 File Offset: 0x0007E850
		public override StructField<UInt16Data> MinorSubsystemVersion { get; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x00080658 File Offset: 0x0007E858
		public override StructField<UInt32Data> Win32VersionValue { get; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x00080660 File Offset: 0x0007E860
		public override StructField<UInt32Data> SizeOfImage { get; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x00080668 File Offset: 0x0007E868
		public override StructField<UInt32Data> SizeOfHeaders { get; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x00080670 File Offset: 0x0007E870
		public override StructField<UInt32Data> CheckSum { get; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x00080678 File Offset: 0x0007E878
		public override StructField<UInt16EnumData> Subsystem { get; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x00080680 File Offset: 0x0007E880
		public override StructField<UInt16FlagsData> DllCharacteristics { get; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x00080688 File Offset: 0x0007E888
		public override StructField<UInt64Data> SizeOfStackReserve { get; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x00080690 File Offset: 0x0007E890
		public override StructField<UInt64Data> SizeOfStackCommit { get; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x00080698 File Offset: 0x0007E898
		public override StructField<UInt64Data> SizeOfHeapReserve { get; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x000806A0 File Offset: 0x0007E8A0
		public override StructField<UInt64Data> SizeOfHeapCommit { get; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000806A8 File Offset: 0x0007E8A8
		public override StructField<UInt32Data> LoaderFlags { get; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x000806B0 File Offset: 0x0007E8B0
		public override StructField<UInt32Data> NumberOfRvaAndSizes { get; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000806B8 File Offset: 0x0007E8B8
		public override StructField<ArrayData<DataDirectoryData>> DataDirectory { get; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x000806C0 File Offset: 0x0007E8C0
		protected override BufferField[] Fields { get; }

		// Token: 0x060020A8 RID: 8360 RVA: 0x000806C8 File Offset: 0x0007E8C8
		private PeOptionalHeader64DataImpl(HexBufferSpan span) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Magic = new StructField<UInt16Data>("Magic", new UInt16Data(buffer, pos));
			this.MajorLinkerVersion = new StructField<ByteData>("MajorLinkerVersion", new ByteData(buffer, pos + 2));
			this.MinorLinkerVersion = new StructField<ByteData>("MinorLinkerVersion", new ByteData(buffer, pos + 3));
			this.SizeOfCode = new StructField<UInt32Data>("SizeOfCode", new UInt32Data(buffer, pos + 4));
			this.SizeOfInitializedData = new StructField<UInt32Data>("SizeOfInitializedData", new UInt32Data(buffer, pos + 8));
			this.SizeOfUninitializedData = new StructField<UInt32Data>("SizeOfUninitializedData", new UInt32Data(buffer, pos + 12));
			this.AddressOfEntryPoint = new StructField<RvaData>("AddressOfEntryPoint", new RvaData(buffer, pos + 16));
			this.BaseOfCode = new StructField<RvaData>("BaseOfCode", new RvaData(buffer, pos + 20));
			this.ImageBase = new StructField<UInt64Data>("ImageBase", new UInt64Data(buffer, pos + 24));
			this.SectionAlignment = new StructField<UInt32Data>("SectionAlignment", new UInt32Data(buffer, pos + 32));
			this.FileAlignment = new StructField<UInt32Data>("FileAlignment", new UInt32Data(buffer, pos + 36));
			this.MajorOperatingSystemVersion = new StructField<UInt16Data>("MajorOperatingSystemVersion", new UInt16Data(buffer, pos + 40));
			this.MinorOperatingSystemVersion = new StructField<UInt16Data>("MinorOperatingSystemVersion", new UInt16Data(buffer, pos + 42));
			this.MajorImageVersion = new StructField<UInt16Data>("MajorImageVersion", new UInt16Data(buffer, pos + 44));
			this.MinorImageVersion = new StructField<UInt16Data>("MinorImageVersion", new UInt16Data(buffer, pos + 46));
			this.MajorSubsystemVersion = new StructField<UInt16Data>("MajorSubsystemVersion", new UInt16Data(buffer, pos + 48));
			this.MinorSubsystemVersion = new StructField<UInt16Data>("MinorSubsystemVersion", new UInt16Data(buffer, pos + 50));
			this.Win32VersionValue = new StructField<UInt32Data>("Win32VersionValue", new UInt32Data(buffer, pos + 52));
			this.SizeOfImage = new StructField<UInt32Data>("SizeOfImage", new UInt32Data(buffer, pos + 56));
			this.SizeOfHeaders = new StructField<UInt32Data>("SizeOfHeaders", new UInt32Data(buffer, pos + 60));
			this.CheckSum = new StructField<UInt32Data>("CheckSum", new UInt32Data(buffer, pos + 64));
			this.Subsystem = new StructField<UInt16EnumData>("Subsystem", new UInt16EnumData(buffer, pos + 68, PeOptionalHeader32DataImpl.subsystemEnumFieldInfos));
			this.DllCharacteristics = new StructField<UInt16FlagsData>("DllCharacteristics", new UInt16FlagsData(buffer, pos + 70, PeOptionalHeader32DataImpl.dllCharacteristicsFlagInfos));
			this.SizeOfStackReserve = new StructField<UInt64Data>("SizeOfStackReserve", new UInt64Data(buffer, pos + 72));
			this.SizeOfStackCommit = new StructField<UInt64Data>("SizeOfStackCommit", new UInt64Data(buffer, pos + 80));
			this.SizeOfHeapReserve = new StructField<UInt64Data>("SizeOfHeapReserve", new UInt64Data(buffer, pos + 88));
			this.SizeOfHeapCommit = new StructField<UInt64Data>("SizeOfHeapCommit", new UInt64Data(buffer, pos + 96));
			this.LoaderFlags = new StructField<UInt32Data>("LoaderFlags", new UInt32Data(buffer, pos + 104));
			this.NumberOfRvaAndSizes = new StructField<UInt32Data>("NumberOfRvaAndSizes", new UInt32Data(buffer, pos + 108));
			this.DataDirectory = new StructField<ArrayData<DataDirectoryData>>("DataDirectory", PeOptionalHeader32DataImpl.CreateDataDirectoryArray(buffer, pos + 112, span.End));
			BufferField[] array = new StructField[]
			{
				this.Magic,
				this.MajorLinkerVersion,
				this.MinorLinkerVersion,
				this.SizeOfCode,
				this.SizeOfInitializedData,
				this.SizeOfUninitializedData,
				this.AddressOfEntryPoint,
				this.BaseOfCode,
				this.ImageBase,
				this.SectionAlignment,
				this.FileAlignment,
				this.MajorOperatingSystemVersion,
				this.MinorOperatingSystemVersion,
				this.MajorImageVersion,
				this.MinorImageVersion,
				this.MajorSubsystemVersion,
				this.MinorSubsystemVersion,
				this.Win32VersionValue,
				this.SizeOfImage,
				this.SizeOfHeaders,
				this.CheckSum,
				this.Subsystem,
				this.DllCharacteristics,
				this.SizeOfStackReserve,
				this.SizeOfStackCommit,
				this.SizeOfHeapReserve,
				this.SizeOfHeapCommit,
				this.LoaderFlags,
				this.NumberOfRvaAndSizes,
				this.DataDirectory
			};
			this.Fields = array;
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x00080C48 File Offset: 0x0007EE48
		public static PeOptionalHeader64Data TryCreate(HexBufferFile file, HexPosition position, uint size)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (size < 112U)
			{
				return null;
			}
			size = Math.Min(240U, size & 4294967288U);
			if (!file.Span.Contains(position) || !file.Span.Contains(position + size - 1))
			{
				return null;
			}
			return new PeOptionalHeader64DataImpl(new HexBufferSpan(file.Buffer, new HexSpan(position, (ulong)size)));
		}
	}
}
