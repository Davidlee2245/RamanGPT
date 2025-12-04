using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003BD RID: 957
	internal sealed class DotNetCor20DataImpl : DotNetCor20Data
	{
		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00082459 File Offset: 0x00080659
		public override StructField<UInt32Data> Cb { get; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x00082461 File Offset: 0x00080661
		public override StructField<UInt16Data> MajorRuntimeVersion { get; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x00082469 File Offset: 0x00080669
		public override StructField<UInt16Data> MinorRuntimeVersion { get; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x00082471 File Offset: 0x00080671
		public override StructField<DataDirectoryData> Metadata { get; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x00082479 File Offset: 0x00080679
		public override StructField<UInt32FlagsData> Flags { get; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x00082481 File Offset: 0x00080681
		public override StructField<UInt32Data> EntryPointTokenOrRVA { get; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x00082489 File Offset: 0x00080689
		public override StructField<DataDirectoryData> Resources { get; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x00082491 File Offset: 0x00080691
		public override StructField<DataDirectoryData> StrongNameSignature { get; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x00082499 File Offset: 0x00080699
		public override StructField<DataDirectoryData> CodeManagerTable { get; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x000824A1 File Offset: 0x000806A1
		public override StructField<DataDirectoryData> VTableFixups { get; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x000824A9 File Offset: 0x000806A9
		public override StructField<DataDirectoryData> ExportAddressTableJumps { get; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x000824B1 File Offset: 0x000806B1
		public override StructField<DataDirectoryData> ManagedNativeHeader { get; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x000824B9 File Offset: 0x000806B9
		protected override BufferField[] Fields { get; }

		// Token: 0x060020DD RID: 8413 RVA: 0x000824C4 File Offset: 0x000806C4
		private DotNetCor20DataImpl(HexBufferSpan span) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Cb = new StructField<UInt32Data>("cb", new UInt32Data(buffer, pos));
			this.MajorRuntimeVersion = new StructField<UInt16Data>("MajorRuntimeVersion", new UInt16Data(buffer, pos + 4));
			this.MinorRuntimeVersion = new StructField<UInt16Data>("MinorRuntimeVersion", new UInt16Data(buffer, pos + 6));
			this.Metadata = new StructField<DataDirectoryData>("MetaData", new DataDirectoryData(buffer, pos + 8));
			this.Flags = new StructField<UInt32FlagsData>("Flags", new UInt32FlagsData(buffer, pos + 16, DotNetCor20DataImpl.flagsFlagInfos));
			this.EntryPointTokenOrRVA = new StructField<UInt32Data>("EntryPointTokenOrRVA", new UInt32Data(buffer, pos + 20));
			this.Resources = new StructField<DataDirectoryData>("Resources", new DataDirectoryData(buffer, pos + 24));
			this.StrongNameSignature = new StructField<DataDirectoryData>("StrongNameSignature", new DataDirectoryData(buffer, pos + 32));
			this.CodeManagerTable = new StructField<DataDirectoryData>("CodeManagerTable", new DataDirectoryData(buffer, pos + 40));
			this.VTableFixups = new StructField<DataDirectoryData>("VTableFixups", new DataDirectoryData(buffer, pos + 48));
			this.ExportAddressTableJumps = new StructField<DataDirectoryData>("ExportAddressTableJumps", new DataDirectoryData(buffer, pos + 56));
			this.ManagedNativeHeader = new StructField<DataDirectoryData>("ManagedNativeHeader", new DataDirectoryData(buffer, pos + 64));
			BufferField[] array = new StructField[]
			{
				this.Cb,
				this.MajorRuntimeVersion,
				this.MinorRuntimeVersion,
				this.Metadata,
				this.Flags,
				this.EntryPointTokenOrRVA,
				this.Resources,
				this.StrongNameSignature,
				this.CodeManagerTable,
				this.VTableFixups,
				this.ExportAddressTableJumps,
				this.ManagedNativeHeader
			};
			this.Fields = array;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x00082708 File Offset: 0x00080908
		public static DotNetCor20Data TryCreate(HexBufferFile file, HexPosition position)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (!file.Span.Contains(position) || !file.Span.Contains(position + 72 - 1))
			{
				return null;
			}
			return new DotNetCor20DataImpl(new HexBufferSpan(file.Buffer, new HexSpan(position, 72UL)));
		}

		// Token: 0x04000C6D RID: 3181
		private static readonly ReadOnlyCollection<FlagInfo> flagsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "ILONLY"),
			new FlagInfo(2UL, "32BITREQUIRED"),
			new FlagInfo(4UL, "IL_LIBRARY"),
			new FlagInfo(8UL, "STRONGNAMESIGNED"),
			new FlagInfo(16UL, "NATIVE_ENTRYPOINT"),
			new FlagInfo(65536UL, "TRACKDEBUGDATA"),
			new FlagInfo(131072UL, "32BITPREFERRED")
		});
	}
}
