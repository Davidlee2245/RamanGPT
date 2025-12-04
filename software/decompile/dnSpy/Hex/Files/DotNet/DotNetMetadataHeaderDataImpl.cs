using System;
using System.Collections.ObjectModel;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C3 RID: 963
	internal sealed class DotNetMetadataHeaderDataImpl : DotNetMetadataHeaderData
	{
		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x00083CCD File Offset: 0x00081ECD
		public override StructField<UInt32Data> Signature { get; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x00083CD5 File Offset: 0x00081ED5
		public override StructField<UInt16Data> MajorVersion { get; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x00083CDD File Offset: 0x00081EDD
		public override StructField<UInt16Data> MinorVersion { get; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x00083CE5 File Offset: 0x00081EE5
		public override StructField<UInt32Data> ExtraData { get; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x00083CED File Offset: 0x00081EED
		public override StructField<UInt32Data> VersionStringCount { get; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x00083CF5 File Offset: 0x00081EF5
		public override StructField<StringData> VersionString { get; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x00083CFD File Offset: 0x00081EFD
		public override StructField<ByteFlagsData> Flags { get; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x00083D05 File Offset: 0x00081F05
		public override StructField<ByteData> Pad { get; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x00083D0D File Offset: 0x00081F0D
		public override StructField<UInt16Data> StreamCount { get; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x00083D15 File Offset: 0x00081F15
		public override StructField<VariableLengthArrayData<DotNetStorageStream>> StreamHeaders { get; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x00083D1D File Offset: 0x00081F1D
		protected override BufferField[] Fields { get; }

		// Token: 0x0600210E RID: 8462 RVA: 0x00083D28 File Offset: 0x00081F28
		private DotNetMetadataHeaderDataImpl(HexBufferSpan span, int stringLength, StorageStreamHeader[] storageStreamHeaders) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.Signature = new StructField<UInt32Data>("lSignature", new UInt32Data(buffer, pos));
			this.MajorVersion = new StructField<UInt16Data>("iMajorVer", new UInt16Data(buffer, pos + 4));
			this.MinorVersion = new StructField<UInt16Data>("iMinorVer", new UInt16Data(buffer, pos + 6));
			this.ExtraData = new StructField<UInt32Data>("iExtraData", new UInt32Data(buffer, pos + 8));
			this.VersionStringCount = new StructField<UInt32Data>("iVersionString", new UInt32Data(buffer, pos + 12));
			this.VersionString = new StructField<StringData>("VersionString", new StringData(buffer, pos + 16, stringLength, Encoding.UTF8));
			pos = pos + 16 + stringLength;
			this.Flags = new StructField<ByteFlagsData>("fFlags", new ByteFlagsData(buffer, pos, DotNetMetadataHeaderDataImpl.flagsFlagInfos));
			this.Pad = new StructField<ByteData>("pad", new ByteData(buffer, pos + 1));
			this.StreamCount = new StructField<UInt16Data>("iStreams", new UInt16Data(buffer, pos + 2));
			pos += 4;
			ArrayField<DotNetStorageStream>[] fields = new ArrayField<DotNetStorageStream>[storageStreamHeaders.Length];
			for (int i = 0; i < storageStreamHeaders.Length; i++)
			{
				ArrayField<DotNetStorageStream> field = new ArrayField<DotNetStorageStream>(new DotNetStorageStreamImpl(new HexBufferSpan(buffer, storageStreamHeaders[i].Span)), (uint)i);
				fields[i] = field;
			}
			HexSpan arraySpan = (storageStreamHeaders.Length == 0) ? new HexSpan(pos, 0UL) : HexSpan.FromBounds(storageStreamHeaders[0].Span.Start, storageStreamHeaders[storageStreamHeaders.Length - 1].Span.End);
			this.StreamHeaders = new StructField<VariableLengthArrayData<DotNetStorageStream>>("Pools", new VariableLengthArrayData<DotNetStorageStream>(string.Empty, new HexBufferSpan(buffer, arraySpan), fields));
			this.Fields = new BufferField[]
			{
				this.Signature,
				this.MajorVersion,
				this.MinorVersion,
				this.ExtraData,
				this.VersionStringCount,
				this.VersionString,
				this.Flags,
				this.Pad,
				this.StreamCount,
				this.StreamHeaders
			};
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x00083FB4 File Offset: 0x000821B4
		public static DotNetMetadataHeaderData TryCreate(HexBufferFile file, HexSpan span, int stringLength, StorageStreamHeader[] storageStreamHeaders)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (!file.Span.Contains(span))
			{
				return null;
			}
			return new DotNetMetadataHeaderDataImpl(new HexBufferSpan(file.Buffer, span), stringLength, storageStreamHeaders);
		}

		// Token: 0x04000C8E RID: 3214
		private static readonly ReadOnlyCollection<FlagInfo> flagsFlagInfos = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo(1UL, "ExtraData")
		});
	}
}
