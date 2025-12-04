using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D0 RID: 976
	internal sealed class FatExceptionClauseImpl : FatExceptionClause
	{
		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x00087EAE File Offset: 0x000860AE
		public override StructField<UInt32FlagsData> Flags { get; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x00087EB6 File Offset: 0x000860B6
		public override StructField<UInt32Data> TryOffset { get; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x00087EBE File Offset: 0x000860BE
		public override StructField<UInt32Data> TryLength { get; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x00087EC6 File Offset: 0x000860C6
		public override StructField<UInt32Data> HandlerOffset { get; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x00087ECE File Offset: 0x000860CE
		public override StructField<UInt32Data> HandlerLength { get; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x00087ED6 File Offset: 0x000860D6
		public override StructField<UInt32Data> ClassTokenOrFilterOffset { get; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x00087EDE File Offset: 0x000860DE
		protected override BufferField[] Fields { get; }

		// Token: 0x06002188 RID: 8584 RVA: 0x00087EE8 File Offset: 0x000860E8
		public FatExceptionClauseImpl(HexBuffer buffer, HexPosition pos) : base(new HexBufferSpan(buffer, pos, 24UL))
		{
			this.Flags = new StructField<UInt32FlagsData>("Flags", new UInt32FlagsData(buffer, pos, SmallExceptionClauseImpl.exceptionClauseFlagsFlagInfo));
			this.TryOffset = new StructField<UInt32Data>("TryOffset", new UInt32Data(buffer, pos + 4));
			this.TryLength = new StructField<UInt32Data>("TryLength", new UInt32Data(buffer, pos + 8));
			this.HandlerOffset = new StructField<UInt32Data>("HandlerOffset", new UInt32Data(buffer, pos + 12));
			this.HandlerLength = new StructField<UInt32Data>("HandlerLength", new UInt32Data(buffer, pos + 16));
			this.ClassTokenOrFilterOffset = SmallExceptionClauseImpl.CreateClassTokenOrFilterOffsetField(buffer, pos + 20, this.Flags.Data.ReadValue());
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
	}
}
