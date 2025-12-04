using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000182 RID: 386
	internal struct SinglePositioningSubtable
	{
		// Token: 0x0600132F RID: 4911 RVA: 0x000B9686 File Offset: 0x000B7C86
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x000B9694 File Offset: 0x000B7C94
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetOffset(this.offset + 2));
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x000B96B0 File Offset: 0x000B7CB0
		private ushort ValueFormat(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000B96C0 File Offset: 0x000B7CC0
		private ValueRecordTable Format1ValueRecord(FontTable Table)
		{
			Invariant.Assert(this.Format(Table) == 1);
			return new ValueRecordTable(this.offset + 6, this.offset, this.ValueFormat(Table));
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x000B96EB File Offset: 0x000B7CEB
		private ValueRecordTable Format2ValueRecord(FontTable Table, ushort Index)
		{
			Invariant.Assert(this.Format(Table) == 2);
			return new ValueRecordTable(this.offset + 8 + (int)(Index * ValueRecordTable.Size(this.ValueFormat(Table))), this.offset, this.ValueFormat(Table));
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x000B9728 File Offset: 0x000B7D28
		public unsafe bool Apply(FontTable Table, LayoutMetrics Metrics, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
		{
			Invariant.Assert(FirstGlyph >= 0);
			Invariant.Assert(AfterLastGlyph <= GlyphInfo.Length);
			NextGlyph = FirstGlyph + 1;
			int length = GlyphInfo.Length;
			ushort glyph = GlyphInfo.Glyphs[FirstGlyph];
			int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, glyph);
			if (glyphIndex == -1)
			{
				return false;
			}
			ushort num = this.Format(Table);
			ValueRecordTable valueRecordTable;
			if (num != 1)
			{
				if (num != 2)
				{
					return false;
				}
				valueRecordTable = this.Format2ValueRecord(Table, (ushort)glyphIndex);
			}
			else
			{
				valueRecordTable = this.Format1ValueRecord(Table);
			}
			valueRecordTable.AdjustPos(Table, Metrics, ref Offsets[FirstGlyph], ref Advances[FirstGlyph]);
			return true;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x000B97D4 File Offset: 0x000B7DD4
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return this.Coverage(table).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId);
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x000B97F5 File Offset: 0x000B7DF5
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x000B97FE File Offset: 0x000B7DFE
		public SinglePositioningSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CF0 RID: 3312
		private const int offsetFormat = 0;

		// Token: 0x04000CF1 RID: 3313
		private const int offsetCoverage = 2;

		// Token: 0x04000CF2 RID: 3314
		private const int offsetValueFormat = 4;

		// Token: 0x04000CF3 RID: 3315
		private const int offsetFormat1Value = 6;

		// Token: 0x04000CF4 RID: 3316
		private const int offsetFormat2ValueCount = 6;

		// Token: 0x04000CF5 RID: 3317
		private const int offsetFormat2ValueArray = 8;

		// Token: 0x04000CF6 RID: 3318
		private int offset;
	}
}
