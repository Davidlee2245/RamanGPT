using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200016E RID: 366
	internal struct ReverseChainingSubtable
	{
		// Token: 0x06001237 RID: 4663 RVA: 0x000B5EBB File Offset: 0x000B44BB
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x000B5EC9 File Offset: 0x000B44C9
		private CoverageTable InputCoverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000B5EE5 File Offset: 0x000B44E5
		private CoverageTable Coverage(FontTable Table, int Offset)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(Offset));
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000B5EFA File Offset: 0x000B44FA
		private ushort GlyphCount(FontTable Table, int Offset)
		{
			return Table.GetUShort(Offset);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x000B4858 File Offset: 0x000B2E58
		private static ushort Glyph(FontTable Table, int Offset)
		{
			return Table.GetUShort(Offset);
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x000B5F04 File Offset: 0x000B4504
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, out int NextGlyph)
		{
			NextGlyph = AfterLastGlyph - 1;
			if (this.Format(Table) != 1)
			{
				return false;
			}
			bool flag = true;
			int num = AfterLastGlyph - 1;
			int glyphIndex = this.InputCoverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[num]);
			if (glyphIndex < 0)
			{
				return false;
			}
			int num2 = this.offset + 4;
			ushort num3 = this.GlyphCount(Table, num2);
			num2 += 2;
			int num4 = num;
			ushort num5 = 0;
			while (num5 < num3 && flag)
			{
				num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 - 1, LookupFlags, -1);
				if (num4 < 0)
				{
					flag = false;
				}
				else
				{
					flag = (this.Coverage(Table, num2).GetGlyphIndex(Table, GlyphInfo.Glyphs[num4]) >= 0);
					num2 += 2;
				}
				num5 += 1;
			}
			ushort num6 = this.GlyphCount(Table, num2);
			num2 += 2;
			num4 = num;
			ushort num7 = 0;
			while (num7 < num6 && flag)
			{
				num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 + 1, LookupFlags, 1);
				if (num4 >= GlyphInfo.Length)
				{
					flag = false;
				}
				else
				{
					flag = (this.Coverage(Table, num2).GetGlyphIndex(Table, GlyphInfo.Glyphs[num4]) >= 0);
					num2 += 2;
				}
				num7 += 1;
			}
			if (flag)
			{
				num2 += 2 + 2 * glyphIndex;
				GlyphInfo.Glyphs[num] = ReverseChainingSubtable.Glyph(Table, num2);
				GlyphInfo.GlyphFlags[num] = 23;
			}
			return flag;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x000B606C File Offset: 0x000B466C
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.InputCoverage(table);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x000B6075 File Offset: 0x000B4675
		public ReverseChainingSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C8E RID: 3214
		private const int offsetFormat = 0;

		// Token: 0x04000C8F RID: 3215
		private const int offsetCoverage = 2;

		// Token: 0x04000C90 RID: 3216
		private const int offsetBacktrackGlyphCount = 4;

		// Token: 0x04000C91 RID: 3217
		private const int sizeCount = 2;

		// Token: 0x04000C92 RID: 3218
		private const int sizeOffset = 2;

		// Token: 0x04000C93 RID: 3219
		private const int sizeGlyphId = 2;

		// Token: 0x04000C94 RID: 3220
		private int offset;
	}
}
