using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200017F RID: 383
	internal struct MultipleSubstitutionSubtable
	{
		// Token: 0x06001319 RID: 4889 RVA: 0x000B8F27 File Offset: 0x000B7527
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x000B8F35 File Offset: 0x000B7535
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x000B8F51 File Offset: 0x000B7551
		private MultipleSubstitutionSequenceTable Sequence(FontTable Table, int Index)
		{
			return new MultipleSubstitutionSequenceTable(this.offset + (int)Table.GetUShort(this.offset + 6 + Index * 2));
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x000B8F74 File Offset: 0x000B7574
		public bool Apply(IOpenTypeFont Font, FontTable Table, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
		{
			NextGlyph = FirstGlyph + 1;
			if (this.Format(Table) != 1)
			{
				return false;
			}
			int length = GlyphInfo.Length;
			ushort glyph = GlyphInfo.Glyphs[FirstGlyph];
			int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, glyph);
			if (glyphIndex == -1)
			{
				return false;
			}
			MultipleSubstitutionSequenceTable multipleSubstitutionSequenceTable = this.Sequence(Table, glyphIndex);
			ushort num = multipleSubstitutionSequenceTable.GlyphCount(Table);
			int num2 = (int)(num - 1);
			if (num == 0)
			{
				GlyphInfo.Remove(FirstGlyph, 1);
			}
			else
			{
				ushort value = GlyphInfo.FirstChars[FirstGlyph];
				ushort value2 = GlyphInfo.LigatureCounts[FirstGlyph];
				if (num2 > 0)
				{
					GlyphInfo.Insert(FirstGlyph, num2);
				}
				for (ushort num3 = 0; num3 < num; num3 += 1)
				{
					GlyphInfo.Glyphs[FirstGlyph + (int)num3] = multipleSubstitutionSequenceTable.Glyph(Table, num3);
					GlyphInfo.GlyphFlags[FirstGlyph + (int)num3] = 23;
					GlyphInfo.FirstChars[FirstGlyph + (int)num3] = value;
					GlyphInfo.LigatureCounts[FirstGlyph + (int)num3] = value2;
				}
			}
			for (int i = 0; i < CharCount; i++)
			{
				if ((int)Charmap[i] > FirstGlyph)
				{
					Charmap[i] = (ushort)((int)Charmap[i] + num2);
				}
			}
			NextGlyph = FirstGlyph + num2 + 1;
			return true;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x000B90C0 File Offset: 0x000B76C0
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return this.Coverage(table).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId);
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x000B90E1 File Offset: 0x000B76E1
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000B90EA File Offset: 0x000B76EA
		public MultipleSubstitutionSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CDD RID: 3293
		private const int offsetFormat = 0;

		// Token: 0x04000CDE RID: 3294
		private const int offsetCoverage = 2;

		// Token: 0x04000CDF RID: 3295
		private const int offsetSequenceCount = 4;

		// Token: 0x04000CE0 RID: 3296
		private const int offsetSequenceArray = 6;

		// Token: 0x04000CE1 RID: 3297
		private const int sizeSequenceOffset = 2;

		// Token: 0x04000CE2 RID: 3298
		private int offset;
	}
}
