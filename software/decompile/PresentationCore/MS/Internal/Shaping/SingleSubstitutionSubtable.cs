using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200017E RID: 382
	internal struct SingleSubstitutionSubtable
	{
		// Token: 0x06001311 RID: 4881 RVA: 0x000B8DD3 File Offset: 0x000B73D3
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x000B8DE1 File Offset: 0x000B73E1
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x000B8DFD File Offset: 0x000B73FD
		private short Format1DeltaGlyphId(FontTable Table)
		{
			Invariant.Assert(this.Format(Table) == 1);
			return Table.GetShort(this.offset + 4);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x000B8E1C File Offset: 0x000B741C
		private ushort Format2SubstituteGlyphId(FontTable Table, ushort Index)
		{
			Invariant.Assert(this.Format(Table) == 2);
			return Table.GetUShort(this.offset + 6 + (int)(Index * 2));
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x000B8E40 File Offset: 0x000B7440
		public bool Apply(FontTable Table, GlyphInfoList GlyphInfo, int FirstGlyph, out int NextGlyph)
		{
			Invariant.Assert(FirstGlyph >= 0);
			NextGlyph = FirstGlyph + 1;
			ushort num = GlyphInfo.Glyphs[FirstGlyph];
			int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, num);
			if (glyphIndex == -1)
			{
				return false;
			}
			ushort num2 = this.Format(Table);
			if (num2 == 1)
			{
				GlyphInfo.Glyphs[FirstGlyph] = num + (ushort)this.Format1DeltaGlyphId(Table);
				GlyphInfo.GlyphFlags[FirstGlyph] = 23;
				NextGlyph = FirstGlyph + 1;
				return true;
			}
			if (num2 != 2)
			{
				NextGlyph = FirstGlyph + 1;
				return false;
			}
			GlyphInfo.Glyphs[FirstGlyph] = this.Format2SubstituteGlyphId(Table, (ushort)glyphIndex);
			GlyphInfo.GlyphFlags[FirstGlyph] = 23;
			NextGlyph = FirstGlyph + 1;
			return true;
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x000B8EF4 File Offset: 0x000B74F4
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return this.Coverage(table).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000B8F15 File Offset: 0x000B7515
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x000B8F1E File Offset: 0x000B751E
		public SingleSubstitutionSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CD6 RID: 3286
		private const int offsetFormat = 0;

		// Token: 0x04000CD7 RID: 3287
		private const int offsetCoverage = 2;

		// Token: 0x04000CD8 RID: 3288
		private const int offsetFormat1DeltaGlyphId = 4;

		// Token: 0x04000CD9 RID: 3289
		private const int offsetFormat2GlyphCount = 4;

		// Token: 0x04000CDA RID: 3290
		private const int offsetFormat2SubstitutehArray = 6;

		// Token: 0x04000CDB RID: 3291
		private const int sizeFormat2SubstituteSize = 2;

		// Token: 0x04000CDC RID: 3292
		private int offset;
	}
}
