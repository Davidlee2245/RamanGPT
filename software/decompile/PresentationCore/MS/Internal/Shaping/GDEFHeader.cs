using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000189 RID: 393
	internal struct GDEFHeader
	{
		// Token: 0x06001372 RID: 4978 RVA: 0x000BA4BF File Offset: 0x000B8ABF
		public ClassDefTable GetGlyphClassDef(FontTable Table)
		{
			Invariant.Assert(Table.IsPresent);
			return new ClassDefTable(this.offset + (int)Table.GetOffset(this.offset + 4));
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x000BA4E6 File Offset: 0x000B8AE6
		public ClassDefTable GetMarkAttachClassDef(FontTable Table)
		{
			Invariant.Assert(Table.IsPresent);
			return new ClassDefTable(this.offset + (int)Table.GetOffset(this.offset + 10));
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000BA50E File Offset: 0x000B8B0E
		public GDEFHeader(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D27 RID: 3367
		private const int offsetGlyphClassDef = 4;

		// Token: 0x04000D28 RID: 3368
		private const int offsetGlyphAttachList = 6;

		// Token: 0x04000D29 RID: 3369
		private const int offsetLigaCaretList = 8;

		// Token: 0x04000D2A RID: 3370
		private const int offsetMarkAttachClassDef = 10;

		// Token: 0x04000D2B RID: 3371
		private int offset;
	}
}
