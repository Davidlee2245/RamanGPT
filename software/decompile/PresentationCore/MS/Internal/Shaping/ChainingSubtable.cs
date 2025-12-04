using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000165 RID: 357
	internal struct ChainingSubtable
	{
		// Token: 0x06001201 RID: 4609 RVA: 0x000B54D3 File Offset: 0x000B3AD3
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x000B54E4 File Offset: 0x000B3AE4
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
		{
			NextGlyph = FirstGlyph + 1;
			switch (this.Format(Table))
			{
			case 1:
			{
				GlyphChainingSubtable glyphChainingSubtable = new GlyphChainingSubtable(this.offset);
				return glyphChainingSubtable.Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			case 2:
			{
				ClassChainingSubtable classChainingSubtable = new ClassChainingSubtable(this.offset);
				return classChainingSubtable.Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			case 3:
			{
				CoverageChainingSubtable coverageChainingSubtable = new CoverageChainingSubtable(Table, this.offset);
				return coverageChainingSubtable.Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			default:
				return false;
			}
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x000B55AC File Offset: 0x000B3BAC
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			switch (this.Format(table))
			{
			case 1:
			{
				GlyphChainingSubtable glyphChainingSubtable = new GlyphChainingSubtable(this.offset);
				return glyphChainingSubtable.IsLookupCovered(table, glyphBits, minGlyphId, maxGlyphId);
			}
			case 2:
			{
				ClassChainingSubtable classChainingSubtable = new ClassChainingSubtable(this.offset);
				return classChainingSubtable.IsLookupCovered(table, glyphBits, minGlyphId, maxGlyphId);
			}
			case 3:
			{
				CoverageChainingSubtable coverageChainingSubtable = new CoverageChainingSubtable(table, this.offset);
				return coverageChainingSubtable.IsLookupCovered(table, glyphBits, minGlyphId, maxGlyphId);
			}
			default:
				return true;
			}
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x000B5628 File Offset: 0x000B3C28
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			switch (this.Format(table))
			{
			case 1:
			{
				GlyphChainingSubtable glyphChainingSubtable = new GlyphChainingSubtable(this.offset);
				return glyphChainingSubtable.GetPrimaryCoverage(table);
			}
			case 2:
			{
				ClassChainingSubtable classChainingSubtable = new ClassChainingSubtable(this.offset);
				return classChainingSubtable.GetPrimaryCoverage(table);
			}
			case 3:
			{
				CoverageChainingSubtable coverageChainingSubtable = new CoverageChainingSubtable(table, this.offset);
				return coverageChainingSubtable.GetPrimaryCoverage(table);
			}
			default:
				return CoverageTable.InvalidCoverage;
			}
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x000B569B File Offset: 0x000B3C9B
		public ChainingSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C63 RID: 3171
		private const int offsetFormat = 0;

		// Token: 0x04000C64 RID: 3172
		private int offset;
	}
}
