using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D1 RID: 977
	internal sealed class SmallExceptionHandlerTableImpl : SmallExceptionHandlerTable
	{
		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x00088016 File Offset: 0x00086216
		public override StructField<SmallSection> SectSmall { get; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x0008801E File Offset: 0x0008621E
		public override StructField<UInt16Data> Reserved { get; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x00088026 File Offset: 0x00086226
		public override StructField<ArrayData<SmallExceptionClause>> Clauses { get; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0008802E File Offset: 0x0008622E
		protected override BufferField[] Fields { get; }

		// Token: 0x0600218D RID: 8589 RVA: 0x00088038 File Offset: 0x00086238
		public SmallExceptionHandlerTableImpl(HexBufferSpan span) : base(span)
		{
			if (span.Length < 4)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.SectSmall = new StructField<SmallSection>("SectSmall", new SmallSectionImpl(buffer, pos));
			this.Reserved = new StructField<UInt16Data>("Reserved", new UInt16Data(buffer, pos + 2));
			HexPosition startPos = pos + 4;
			ArrayField<SmallExceptionClause>[] fields = new ArrayField<SmallExceptionClause>[(int)((span.End.Position - startPos).ToUInt64() / 12UL)];
			HexPosition currPos = startPos;
			for (int i = 0; i < fields.Length; i++)
			{
				ArrayField<SmallExceptionClause> field = new ArrayField<SmallExceptionClause>(new SmallExceptionClauseImpl(buffer, currPos), (uint)i);
				fields[i] = field;
				currPos = field.Data.Span.End;
			}
			this.Clauses = new StructField<ArrayData<SmallExceptionClause>>("Clauses", new ArrayData<SmallExceptionClause>("Clauses", new HexBufferSpan(buffer, HexSpan.FromBounds(startPos, currPos)), fields));
			this.Fields = new BufferField[]
			{
				this.SectSmall,
				this.Reserved,
				this.Clauses
			};
		}
	}
}
