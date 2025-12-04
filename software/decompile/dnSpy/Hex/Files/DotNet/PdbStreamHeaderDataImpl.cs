using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E1 RID: 993
	internal sealed class PdbStreamHeaderDataImpl : PdbStreamHeaderData
	{
		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000890EB File Offset: 0x000872EB
		public override StructField<PortablePdbIdData> PdbId { get; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x000890F3 File Offset: 0x000872F3
		public override StructField<TokenData> EntryPoint { get; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x000890FB File Offset: 0x000872FB
		public override StructField<UInt64FlagsData> ReferencedTypeSystemTables { get; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x00089103 File Offset: 0x00087303
		public override StructField<ArrayData<UInt32Data>> TypeSystemTableRows { get; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x0008910B File Offset: 0x0008730B
		protected override BufferField[] Fields { get; }

		// Token: 0x060021DD RID: 8669 RVA: 0x00089114 File Offset: 0x00087314
		public PdbStreamHeaderDataImpl(HexBufferSpan span, int rowsFieldCount) : base(span)
		{
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.PdbId = new StructField<PortablePdbIdData>("PdbId", new PortablePdbIdData(buffer, pos));
			this.EntryPoint = new StructField<TokenData>("EntryPoint", new TokenData(buffer, pos + 20));
			this.ReferencedTypeSystemTables = new StructField<UInt64FlagsData>("ReferencedTypeSystemTables", new UInt64FlagsData(buffer, pos + 24, TablesHeaderDataImpl.tableFlagInfos));
			this.TypeSystemTableRows = new StructField<ArrayData<UInt32Data>>("TypeSystemTableRows", ArrayData.CreateUInt32Array(buffer, pos + 32, rowsFieldCount, null));
			this.Fields = new BufferField[]
			{
				this.PdbId,
				this.EntryPoint,
				this.ReferencedTypeSystemTables,
				this.TypeSystemTableRows
			};
		}
	}
}
