using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200016D RID: 365
	internal struct ContextSubtable
	{
		// Token: 0x06001232 RID: 4658 RVA: 0x000B5CEC File Offset: 0x000B42EC
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000B5CFC File Offset: 0x000B42FC
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
		{
			switch (this.Format(Table))
			{
			case 1:
			{
				GlyphContextSubtable glyphContextSubtable = new GlyphContextSubtable(this.offset);
				return glyphContextSubtable.Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			case 2:
			{
				ClassContextSubtable classContextSubtable = new ClassContextSubtable(this.offset);
				return classContextSubtable.Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			case 3:
			{
				CoverageContextSubtable coverageContextSubtable = new CoverageContextSubtable(this.offset);
				return coverageContextSubtable.Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			default:
				NextGlyph = FirstGlyph + 1;
				return false;
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000B5DC4 File Offset: 0x000B43C4
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			switch (this.Format(table))
			{
			case 1:
			{
				GlyphContextSubtable glyphContextSubtable = new GlyphContextSubtable(this.offset);
				return glyphContextSubtable.IsLookupCovered(table, glyphBits, minGlyphId, maxGlyphId);
			}
			case 2:
			{
				ClassContextSubtable classContextSubtable = new ClassContextSubtable(this.offset);
				return classContextSubtable.IsLookupCovered(table, glyphBits, minGlyphId, maxGlyphId);
			}
			case 3:
			{
				CoverageContextSubtable coverageContextSubtable = new CoverageContextSubtable(this.offset);
				return coverageContextSubtable.IsLookupCovered(table, glyphBits, minGlyphId, maxGlyphId);
			}
			default:
				return true;
			}
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000B5E40 File Offset: 0x000B4440
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			switch (this.Format(table))
			{
			case 1:
			{
				GlyphContextSubtable glyphContextSubtable = new GlyphContextSubtable(this.offset);
				return glyphContextSubtable.GetPrimaryCoverage(table);
			}
			case 2:
			{
				ClassContextSubtable classContextSubtable = new ClassContextSubtable(this.offset);
				return classContextSubtable.GetPrimaryCoverage(table);
			}
			case 3:
			{
				CoverageContextSubtable coverageContextSubtable = new CoverageContextSubtable(this.offset);
				return coverageContextSubtable.GetPrimaryCoverage(table);
			}
			default:
				return CoverageTable.InvalidCoverage;
			}
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x000B5EB2 File Offset: 0x000B44B2
		public ContextSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C8C RID: 3212
		private const int offsetFormat = 0;

		// Token: 0x04000C8D RID: 3213
		private int offset;
	}
}
