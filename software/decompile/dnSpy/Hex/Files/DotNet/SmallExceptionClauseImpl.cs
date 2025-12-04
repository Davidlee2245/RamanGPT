using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003CF RID: 975
	internal sealed class SmallExceptionClauseImpl : SmallExceptionClause
	{
		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x00087C54 File Offset: 0x00085E54
		public override StructField<UInt16FlagsData> Flags { get; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x00087C5C File Offset: 0x00085E5C
		public override StructField<UInt16Data> TryOffset { get; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x00087C64 File Offset: 0x00085E64
		public override StructField<ByteData> TryLength { get; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x00087C6C File Offset: 0x00085E6C
		public override StructField<UInt16Data> HandlerOffset { get; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x00087C74 File Offset: 0x00085E74
		public override StructField<ByteData> HandlerLength { get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x00087C7C File Offset: 0x00085E7C
		public override StructField<UInt32Data> ClassTokenOrFilterOffset { get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x00087C84 File Offset: 0x00085E84
		protected override BufferField[] Fields { get; }

		// Token: 0x0600217E RID: 8574 RVA: 0x00087C8C File Offset: 0x00085E8C
		public SmallExceptionClauseImpl(HexBuffer buffer, HexPosition pos) : base(new HexBufferSpan(buffer, pos, 12UL))
		{
			this.Flags = new StructField<UInt16FlagsData>("Flags", new UInt16FlagsData(buffer, pos, SmallExceptionClauseImpl.exceptionClauseFlagsFlagInfo));
			this.TryOffset = new StructField<UInt16Data>("TryOffset", new UInt16Data(buffer, pos + 2));
			this.TryLength = new StructField<ByteData>("TryLength", new ByteData(buffer, pos + 4));
			this.HandlerOffset = new StructField<UInt16Data>("HandlerOffset", new UInt16Data(buffer, pos + 5));
			this.HandlerLength = new StructField<ByteData>("HandlerLength", new ByteData(buffer, pos + 7));
			this.ClassTokenOrFilterOffset = SmallExceptionClauseImpl.CreateClassTokenOrFilterOffsetField(buffer, pos + 8, (uint)this.Flags.Data.ReadValue());
			this.Fields = new BufferField[]
			{
				this.Flags,
				this.TryOffset,
				this.TryLength,
				this.HandlerOffset,
				this.HandlerLength,
				this.ClassTokenOrFilterOffset
			};
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x00087DB8 File Offset: 0x00085FB8
		internal static StructField<UInt32Data> CreateClassTokenOrFilterOffsetField(HexBuffer buffer, HexPosition position, uint value)
		{
			switch (value)
			{
			case 0U:
				return new StructField<UInt32Data>("ClassToken", new TokenData(buffer, position));
			case 1U:
				return new StructField<UInt32Data>("FilterOffset", new UInt32Data(buffer, position));
			}
			return new StructField<UInt32Data>("Reserved", new UInt32Data(buffer, position));
		}

		// Token: 0x04000CD6 RID: 3286
		internal static readonly ReadOnlyCollection<FlagInfo> exceptionClauseFlagsFlagInfo = new ReadOnlyCollection<FlagInfo>(new FlagInfo[]
		{
			new FlagInfo((ulong)-1, 0UL, "EXCEPTION"),
			new FlagInfo((ulong)-1, 1UL, "FILTER"),
			new FlagInfo((ulong)-1, 2UL, "FINALLY"),
			new FlagInfo((ulong)-1, 4UL, "FAULT"),
			new FlagInfo((ulong)-1, 8UL, "DUPLICATED")
		});
	}
}
