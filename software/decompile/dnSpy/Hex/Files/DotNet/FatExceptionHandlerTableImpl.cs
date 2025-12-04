using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D2 RID: 978
	internal sealed class FatExceptionHandlerTableImpl : FatExceptionHandlerTable
	{
		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x0600218E RID: 8590 RVA: 0x0008818C File Offset: 0x0008638C
		public override StructField<FatSection> SectFat { get; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x00088194 File Offset: 0x00086394
		public override StructField<ArrayData<FatExceptionClause>> Clauses { get; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x0008819C File Offset: 0x0008639C
		protected override BufferField[] Fields { get; }

		// Token: 0x06002191 RID: 8593 RVA: 0x000881A4 File Offset: 0x000863A4
		public FatExceptionHandlerTableImpl(HexBufferSpan span) : base(span)
		{
			if (span.Length < 4)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			HexBuffer buffer = span.Buffer;
			HexPosition pos = span.Start.Position;
			this.SectFat = new StructField<FatSection>("SectFat", new FatSectionImpl(buffer, pos));
			HexPosition startPos = pos + 4;
			ArrayField<FatExceptionClause>[] fields = new ArrayField<FatExceptionClause>[(int)((span.End.Position - startPos).ToUInt64() / 24UL)];
			HexPosition currPos = startPos;
			for (int i = 0; i < fields.Length; i++)
			{
				ArrayField<FatExceptionClause> field = new ArrayField<FatExceptionClause>(new FatExceptionClauseImpl(buffer, currPos), (uint)i);
				fields[i] = field;
				currPos = field.Data.Span.End;
			}
			this.Clauses = new StructField<ArrayData<FatExceptionClause>>("Clauses", new ArrayData<FatExceptionClause>("Clauses", new HexBufferSpan(buffer, HexSpan.FromBounds(startPos, currPos)), fields));
			this.Fields = new BufferField[]
			{
				this.SectFat,
				this.Clauses
			};
		}
	}
}
