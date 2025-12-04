using System;

namespace MS.Internal.Shaping
{
	// Token: 0x020001A3 RID: 419
	internal struct MultipleSubstitutionSequenceTable
	{
		// Token: 0x060013DE RID: 5086 RVA: 0x000BBCCE File Offset: 0x000BA2CE
		public ushort GlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x000BBCDC File Offset: 0x000BA2DC
		public ushort Glyph(FontTable Table, ushort index)
		{
			return Table.GetUShort(this.offset + 2 + (int)(index * 2));
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000BBCF0 File Offset: 0x000BA2F0
		public MultipleSubstitutionSequenceTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D98 RID: 3480
		private const int offsetGlyphCount = 0;

		// Token: 0x04000D99 RID: 3481
		private const int offsetGlyphArray = 2;

		// Token: 0x04000D9A RID: 3482
		private const int sizeGlyphId = 2;

		// Token: 0x04000D9B RID: 3483
		private int offset;
	}
}
