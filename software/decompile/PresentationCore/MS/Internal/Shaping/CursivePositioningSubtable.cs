using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000184 RID: 388
	internal struct CursivePositioningSubtable
	{
		// Token: 0x06001347 RID: 4935 RVA: 0x000B9BBB File Offset: 0x000B81BB
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x000B9BC9 File Offset: 0x000B81C9
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x000B9BE8 File Offset: 0x000B81E8
		private AnchorTable EntryAnchor(FontTable Table, int Index)
		{
			int @ushort = (int)Table.GetUShort(this.offset + 6 + 4 * Index);
			if (@ushort == 0)
			{
				return new AnchorTable(Table, 0);
			}
			return new AnchorTable(Table, this.offset + @ushort);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x000B9C24 File Offset: 0x000B8224
		private AnchorTable ExitAnchor(FontTable Table, int Index)
		{
			int @ushort = (int)Table.GetUShort(this.offset + 6 + 4 * Index + 2);
			if (@ushort == 0)
			{
				return new AnchorTable(Table, 0);
			}
			return new AnchorTable(Table, this.offset + @ushort);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x000B9C60 File Offset: 0x000B8260
		public unsafe bool Apply(IOpenTypeFont Font, FontTable Table, LayoutMetrics Metrics, GlyphInfoList GlyphInfo, ushort LookupFlags, int* Advances, LayoutOffset* Offsets, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
		{
			Invariant.Assert(FirstGlyph >= 0);
			Invariant.Assert(AfterLastGlyph <= GlyphInfo.Length);
			NextGlyph = FirstGlyph + 1;
			if (this.Format(Table) != 1)
			{
				return false;
			}
			bool flag = (LookupFlags & 1) > 0;
			ushort num = 64;
			int nextGlyphInLookup = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, FirstGlyph, LookupFlags, 1);
			if (flag)
			{
				UshortList ushortList = GlyphInfo.GlyphFlags;
				int index = nextGlyphInLookup;
				ushortList[index] &= ~num;
			}
			if (nextGlyphInLookup >= AfterLastGlyph)
			{
				return false;
			}
			int nextGlyphInLookup2 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, FirstGlyph - 1, LookupFlags, -1);
			if (nextGlyphInLookup2 < 0)
			{
				return false;
			}
			CoverageTable coverageTable = this.Coverage(Table);
			int glyphIndex = coverageTable.GetGlyphIndex(Table, GlyphInfo.Glyphs[nextGlyphInLookup]);
			if (glyphIndex == -1)
			{
				return false;
			}
			int glyphIndex2 = coverageTable.GetGlyphIndex(Table, GlyphInfo.Glyphs[nextGlyphInLookup2]);
			if (glyphIndex2 == -1)
			{
				return false;
			}
			AnchorTable staticAnchor = this.ExitAnchor(Table, glyphIndex2);
			if (staticAnchor.IsNull())
			{
				return false;
			}
			AnchorTable mobileAnchor = this.EntryAnchor(Table, glyphIndex);
			if (mobileAnchor.IsNull())
			{
				return false;
			}
			Positioning.AlignAnchors(Font, Table, Metrics, GlyphInfo, Advances, Offsets, nextGlyphInLookup2, nextGlyphInLookup, staticAnchor, mobileAnchor, true);
			if (flag)
			{
				UshortList glyphFlags = GlyphInfo.GlyphFlags;
				int i;
				for (i = nextGlyphInLookup; i > nextGlyphInLookup2; i--)
				{
					UshortList ushortList = glyphFlags;
					int index = i;
					ushortList[index] |= num;
				}
				int dy = Offsets[nextGlyphInLookup].dy;
				i = nextGlyphInLookup;
				while ((glyphFlags[i] & num) != 0)
				{
					Offsets[i].dy -= dy;
					i--;
				}
				Invariant.Assert(nextGlyphInLookup >= 0);
				Offsets[i].dy -= dy;
			}
			return true;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x000B9E26 File Offset: 0x000B8426
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000B9E2F File Offset: 0x000B842F
		public CursivePositioningSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D04 RID: 3332
		private const ushort offsetFormat = 0;

		// Token: 0x04000D05 RID: 3333
		private const ushort offsetCoverage = 2;

		// Token: 0x04000D06 RID: 3334
		private const ushort offsetEntryExitCount = 4;

		// Token: 0x04000D07 RID: 3335
		private const ushort offsetEntryExitArray = 6;

		// Token: 0x04000D08 RID: 3336
		private const ushort sizeEntryExitRecord = 4;

		// Token: 0x04000D09 RID: 3337
		private const ushort offsetEntryAnchor = 0;

		// Token: 0x04000D0A RID: 3338
		private const ushort offsetExitAnchor = 2;

		// Token: 0x04000D0B RID: 3339
		private int offset;
	}
}
