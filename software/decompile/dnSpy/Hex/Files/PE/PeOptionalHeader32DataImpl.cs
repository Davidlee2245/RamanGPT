using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003B7 RID: 951
	internal sealed class PeOptionalHeader32DataImpl : PeOptionalHeader32Data
	{
		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x0007FB54 File Offset: 0x0007DD54
		public override StructField<UInt16Data> Magic { get; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002066 RID: 8294 RVA: 0x0007FB5C File Offset: 0x0007DD5C
		public override StructField<ByteData> MajorLinkerVersion { get; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x0007FB64 File Offset: 0x0007DD64
		public override StructField<ByteData> MinorLinkerVersion { get; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x0007FB6C File Offset: 0x0007DD6C
		public override StructField<UInt32Data> SizeOfCode { get; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x0007FB74 File Offset: 0x0007DD74
		public override StructField<UInt32Data> SizeOfInitializedData { get; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x0600206A RID: 8298 RVA: 0x0007FB7C File Offset: 0x0007DD7C
		public override StructField<UInt32Data> SizeOfUninitializedData { get; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600206B RID: 8299 RVA: 0x0007FB84 File Offset: 0x0007DD84
		public override StructField<RvaData> AddressOfEntryPoint { get; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x0007FB8C File Offset: 0x0007DD8C
		public override StructField<RvaData> BaseOfCode { get; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x0600206D RID: 8301 RVA: 0x0007FB94 File Offset: 0x0007DD94
		public override StructField<RvaData> BaseOfData { get; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x0007FB9C File Offset: 0x0007DD9C
		public override StructField<UInt32Data> ImageBase { get; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x0007FBA4 File Offset: 0x0007DDA4
		public override StructField<UInt32Data> SectionAlignment { get; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x0007FBAC File Offset: 0x0007DDAC
		public override StructField<UInt32Data> FileAlignment { get; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002071 RID: 8305 RVA: 0x0007FBB4 File Offset: 0x0007DDB4
		public override StructField<UInt16Data> MajorOperatingSystemVersion { get; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x0007FBBC File Offset: 0x0007DDBC
		public override StructField<UInt16Data> MinorOperatingSystemVersion { get; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002073 RID: 8307 RVA: 0x0007FBC4 File Offset: 0x0007DDC4
		public override StructField<UInt16Data> MajorImageVersion { get; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x0007FBCC File Offset: 0x0007DDCC
		public override StructField<UInt16Data> MinorImageVersion { get; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002075 RID: 8309 RVA: 0x0007FBD4 File Offset: 0x0007DDD4
		public override StructField<UInt16Data> MajorSubsystemVersion { get; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002076 RID: 8310 RVA: 0x0007FBDC File Offset: 0x0007DDDC
		public override StructField<UInt16Data> MinorSubsystemVersion { get; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002077 RID: 8311 RVA: 0x0007FBE4 File Offset: 0x0007DDE4
		public override StructField<UInt32Data> Win32VersionValue { get; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x0007FBEC File Offset: 0x0007DDEC
		public override StructField<UInt32Data> SizeOfImage { get; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x0007FBF4 File Offset: 0x0007DDF4
		public override StructField<UInt32Data> SizeOfHeaders { get; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x0007FBFC File Offset: 0x0007DDFC
		public override StructField<UInt32Data> CheckSum { get; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600207B RID: 8315 RVA: 0x0007FC04 File Offset: 0x0007DE04
		public override StructField<UInt16EnumData> Subsystem { get; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x0007FC0C File Offset: 0x0007DE0C
		public override StructField<UInt16FlagsData> DllCharacteristics { get; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x0600207D RID: 8317 RVA: 0x0007FC14 File Offset: 0x0007DE14
		public override StructField<UInt32Data> SizeOfStackReserve { get; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x0600207E RID: 8318 RVA: 0x0007FC1C File Offset: 0x0007DE1C
		public override StructField<UInt32Data> SizeOfStackCommit { get; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x0600207F RID: 8319 RVA: 0x0007FC24 File Offset: 0x0007DE24
		public override StructField<UInt32Data> SizeOfHeapReserve { get; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x0007FC2C File Offset: 0x0007DE2C
		public override StructField<UInt32Data> SizeOfHeapCommit { get; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x0007FC34 File Offset: 0x0007DE34
		public override StructField<UInt32Data> LoaderFlags { get; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x0007FC3C File Offset: 0x0007DE3C
		public override StructField<UInt32Data> NumberOfRvaAndSizes { get; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x0007FC44 File Offset: 0x0007DE44
		public override StructField<ArrayData<DataDirectoryData>> DataDirectory { get; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x0007FC4C File Offset: 0x0007DE4C
		protected override BufferField[] Fields { get; }

		// Token: 0x06002085 RID: 8325 RVA: 0x0007FC54 File Offset: 0x0007DE54
		private PeOptionalHeader32DataImpl(HexBufferSpan span) : base(span)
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
			this.BaseOfData = new StructField<RvaData>("BaseOfData", new RvaData(buffer, pos + 24));
			this.ImageBase = new StructField<UInt32Data>("ImageBase", new UInt32Data(buffer, pos + 28));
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
			this.SizeOfStackReserve = new StructField<UInt32Data>("SizeOfStackReserve", new UInt32Data(buffer, pos + 72));
			this.SizeOfStackCommit = new StructField<UInt32Data>("SizeOfStackCommit", new UInt32Data(buffer, pos + 76));
			this.SizeOfHeapReserve = new StructField<UInt32Data>("SizeOfHeapReserve", new UInt32Data(buffer, pos + 80));
			this.SizeOfHeapCommit = new StructField<UInt32Data>("SizeOfHeapCommit", new UInt32Data(buffer, pos + 84));
			this.LoaderFlags = new StructField<UInt32Data>("LoaderFlags", new UInt32Data(buffer, pos + 88));
			this.NumberOfRvaAndSizes = new StructField<UInt32Data>("NumberOfRvaAndSizes", new UInt32Data(buffer, pos + 92));
			this.DataDirectory = new StructField<ArrayData<DataDirectoryData>>("DataDirectory", PeOptionalHeader32DataImpl.CreateDataDirectoryArray(buffer, pos + 96, span.End));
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
				this.BaseOfData,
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

		// Token: 0x06002086 RID: 8326 RVA: 0x00080200 File Offset: 0x0007E400
		public static PeOptionalHeader32Data TryCreate(HexBufferFile file, HexPosition position, uint size)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (size < 96U)
			{
				return null;
			}
			size = Math.Min(224U, size & 4294967288U);
			if (!file.Span.Contains(position) || !file.Span.Contains(position + size - 1))
			{
				return null;
			}
			return new PeOptionalHeader32DataImpl(new HexBufferSpan(file.Buffer, new HexSpan(position, (ulong)size)));
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x00080284 File Offset: 0x0007E484
		internal static ArrayData<DataDirectoryData> CreateDataDirectoryArray(HexBuffer buffer, HexPosition position, HexPosition end)
		{
			ArrayField<DataDirectoryData>[] fields = new ArrayField<DataDirectoryData>[(int)Math.Min((end - position).ToUInt64() / 8UL, 16UL)];
			HexPosition currPos = position;
			for (int i = 0; i < fields.Length; i++)
			{
				ArrayField<DataDirectoryData> field = new ArrayField<DataDirectoryData>(new DataDirectoryData(new HexBufferSpan(buffer, new HexSpan(currPos, 8UL))), (uint)i);
				fields[i] = field;
				currPos = field.Data.Span.End;
			}
			return new ArrayData<DataDirectoryData>(string.Empty, new HexBufferSpan(buffer, HexSpan.FromBounds(position, currPos)), fields);
		}

		// Token: 0x04000C2B RID: 3115
		internal static readonly ReadOnlyCollection<EnumFieldInfo> subsystemEnumFieldInfos = new ReadOnlyCollection<EnumFieldInfo>(new EnumFieldInfo[]
		{
			new EnumFieldInfo(0UL, "UNKNOWN"),
			new EnumFieldInfo(1UL, "NATIVE"),
			new EnumFieldInfo(2UL, "WINDOWS_GUI"),
			new EnumFieldInfo(3UL, "WINDOWS_CUI"),
			new EnumFieldInfo(5UL, "OS2_CUI"),
			new EnumFieldInfo(7UL, "POSIX_CUI"),
			new EnumFieldInfo(8UL, "NATIVE_WINDOWS"),
			new EnumFieldInfo(9UL, "WINDOWS_CE_GUI"),
			new EnumFieldInfo(10UL, "EFI_APPLICATION"),
			new EnumFieldInfo(11UL, "EFI_BOOT_SERVICE_DRIVER"),
			new EnumFieldInfo(12UL, "EFI_RUNTIME_DRIVER"),
			new EnumFieldInfo(13UL, "EFI_ROM"),
			new EnumFieldInfo(14UL, "XBOX"),
			new EnumFieldInfo(16UL, "WINDOWS_BOOT_APPLICATION"),
			new EnumFieldInfo(17UL, "XBOX_CODE_CATALOG")
		});

		// Token: 0x04000C2C RID: 3116
		internal static readonly ReadOnlyCollection<FlagInfo> dllCharacteristicsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "RESERVED0"),
			new FlagInfo(2UL, "RESERVED1"),
			new FlagInfo(4UL, "RESERVED2"),
			new FlagInfo(8UL, "RESERVED3"),
			new FlagInfo(16UL, "RESERVED4"),
			new FlagInfo(32UL, "HIGH_ENTROPY_VA"),
			new FlagInfo(64UL, "DYNAMIC_BASE"),
			new FlagInfo(128UL, "FORCE_INTEGRITY"),
			new FlagInfo(256UL, "NX_COMPAT"),
			new FlagInfo(512UL, "NO_ISOLATION"),
			new FlagInfo(1024UL, "NO_SEH"),
			new FlagInfo(2048UL, "NO_BIND"),
			new FlagInfo(4096UL, "APPCONTAINER"),
			new FlagInfo(8192UL, "WDM_DRIVER"),
			new FlagInfo(16384UL, "GUARD_CF"),
			new FlagInfo(32768UL, "TERMINAL_SERVER_AWARE")
		});
	}
}
