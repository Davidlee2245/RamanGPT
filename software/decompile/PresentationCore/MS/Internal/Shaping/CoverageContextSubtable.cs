using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200016C RID: 364
	internal struct CoverageContextSubtable
	{
		// Token: 0x06001229 RID: 4649 RVA: 0x000B5BB1 File Offset: 0x000B41B1
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000B5BBF File Offset: 0x000B41BF
		private ushort GlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x000B5BCF File Offset: 0x000B41CF
		private ushort SubstCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x000B5BDF File Offset: 0x000B41DF
		private CoverageTable InputCoverage(FontTable Table, ushort index)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 6 + (int)(index * 2)));
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x000B5BFF File Offset: 0x000B41FF
		public ContextualLookupRecords ContextualLookups(FontTable Table)
		{
			return new ContextualLookupRecords(this.offset + 6 + (int)(this.GlyphCount(Table) * 2), this.SubstCount(Table));
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x000B5C20 File Offset: 0x000B4220
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
		{
			Invariant.Assert(this.Format(Table) == 3);
			NextGlyph = FirstGlyph + 1;
			bool flag = true;
			int num = (int)this.GlyphCount(Table);
			int num2 = FirstGlyph;
			ushort num3 = 0;
			while ((int)num3 < num && flag)
			{
				if (num2 >= AfterLastGlyph || this.InputCoverage(Table, num3).GetGlyphIndex(Table, GlyphInfo.Glyphs[num2]) < 0)
				{
					flag = false;
				}
				else
				{
					num2 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num2 + 1, LookupFlags, 1);
				}
				num3 += 1;
			}
			if (flag)
			{
				this.ContextualLookups(Table).ApplyContextualLookups(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, num2, Parameter, nestingLevel, out NextGlyph);
			}
			return flag;
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x000B5CC9 File Offset: 0x000B42C9
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			if (this.GlyphCount(table) > 0)
			{
				return this.InputCoverage(table, 0);
			}
			return CoverageTable.InvalidCoverage;
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000B5CE3 File Offset: 0x000B42E3
		public CoverageContextSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C86 RID: 3206
		private const int offsetFormat = 0;

		// Token: 0x04000C87 RID: 3207
		private const int offsetGlyphCount = 2;

		// Token: 0x04000C88 RID: 3208
		private const int offsetSubstCount = 4;

		// Token: 0x04000C89 RID: 3209
		private const int offsetInputCoverage = 6;

		// Token: 0x04000C8A RID: 3210
		private const int sizeOffset = 2;

		// Token: 0x04000C8B RID: 3211
		private int offset;
	}
}
