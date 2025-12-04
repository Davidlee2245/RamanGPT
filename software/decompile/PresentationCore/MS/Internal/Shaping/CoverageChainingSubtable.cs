using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000164 RID: 356
	internal struct CoverageChainingSubtable
	{
		// Token: 0x060011F5 RID: 4597 RVA: 0x000B513D File Offset: 0x000B373D
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x000B514B File Offset: 0x000B374B
		public ushort BacktrackGlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x000B515B File Offset: 0x000B375B
		public CoverageTable BacktrackCoverage(FontTable Table, ushort Index)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2 + 2 + (int)(Index * 2)));
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x000B517D File Offset: 0x000B377D
		public ushort InputGlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + this.offsetInputGlyphCount);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x000B5192 File Offset: 0x000B3792
		public CoverageTable InputCoverage(FontTable Table, ushort Index)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + this.offsetInputGlyphCount + 2 + (int)(Index * 2)));
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000B51B9 File Offset: 0x000B37B9
		public ushort LookaheadGlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + this.offsetLookaheadGlyphCount);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x000B51CE File Offset: 0x000B37CE
		public CoverageTable LookaheadCoverage(FontTable Table, ushort Index)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + this.offsetLookaheadGlyphCount + 2 + (int)(Index * 2)));
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000B51F8 File Offset: 0x000B37F8
		public ContextualLookupRecords ContextualLookups(FontTable Table)
		{
			int num = this.offset + this.offsetLookaheadGlyphCount + 2 + (int)(this.LookaheadGlyphCount(Table) * 2);
			return new ContextualLookupRecords(num + 2, Table.GetUShort(num));
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000B5230 File Offset: 0x000B3830
		public CoverageChainingSubtable(FontTable Table, int Offset)
		{
			this.offset = Offset;
			this.offsetInputGlyphCount = (int)(4 + Table.GetUShort(this.offset + 2) * 2);
			this.offsetLookaheadGlyphCount = this.offsetInputGlyphCount + 2 + (int)(Table.GetUShort(this.offset + this.offsetInputGlyphCount) * 2);
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x000B5280 File Offset: 0x000B3880
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
		{
			Invariant.Assert(this.Format(Table) == 3);
			NextGlyph = FirstGlyph + 1;
			int length = GlyphInfo.Length;
			ushort num = this.BacktrackGlyphCount(Table);
			ushort num2 = this.InputGlyphCount(Table);
			ushort num3 = this.LookaheadGlyphCount(Table);
			if (FirstGlyph < (int)num || FirstGlyph + (int)num2 > AfterLastGlyph)
			{
				return false;
			}
			bool flag = true;
			int num4 = FirstGlyph;
			ushort num5 = 0;
			while (num5 < num && flag)
			{
				num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 - 1, LookupFlags, -1);
				if (num4 < 0 || this.BacktrackCoverage(Table, num5).GetGlyphIndex(Table, GlyphInfo.Glyphs[num4]) < 0)
				{
					flag = false;
				}
				num5 += 1;
			}
			if (!flag)
			{
				return false;
			}
			num4 = FirstGlyph;
			ushort num6 = 0;
			while (num6 < num2 && flag)
			{
				if (num4 >= AfterLastGlyph || this.InputCoverage(Table, num6).GetGlyphIndex(Table, GlyphInfo.Glyphs[num4]) < 0)
				{
					flag = false;
				}
				else
				{
					num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 + 1, LookupFlags, 1);
				}
				num6 += 1;
			}
			if (!flag)
			{
				return false;
			}
			int afterLastGlyph = num4;
			ushort num7 = 0;
			while (num7 < num3 && flag)
			{
				if (num4 >= GlyphInfo.Length || this.LookaheadCoverage(Table, num7).GetGlyphIndex(Table, GlyphInfo.Glyphs[num4]) < 0)
				{
					flag = false;
				}
				else
				{
					num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 + 1, LookupFlags, 1);
				}
				num7 += 1;
			}
			if (flag)
			{
				this.ContextualLookups(Table).ApplyContextualLookups(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, afterLastGlyph, Parameter, nestingLevel, out NextGlyph);
			}
			return flag;
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000B5414 File Offset: 0x000B3A14
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			ushort num = this.BacktrackGlyphCount(table);
			ushort num2 = this.InputGlyphCount(table);
			ushort num3 = this.LookaheadGlyphCount(table);
			for (ushort num4 = 0; num4 < num; num4 += 1)
			{
				if (!this.BacktrackCoverage(table, num4).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId))
				{
					return false;
				}
			}
			for (ushort num5 = 0; num5 < num2; num5 += 1)
			{
				if (!this.InputCoverage(table, num5).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId))
				{
					return false;
				}
			}
			for (ushort num6 = 0; num6 < num3; num6 += 1)
			{
				if (!this.LookaheadCoverage(table, num6).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x000B54B9 File Offset: 0x000B3AB9
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			if (this.InputGlyphCount(table) > 0)
			{
				return this.InputCoverage(table, 0);
			}
			return CoverageTable.InvalidCoverage;
		}

		// Token: 0x04000C5B RID: 3163
		private const int offsetFormat = 0;

		// Token: 0x04000C5C RID: 3164
		private const int offsetBacktrackGlyphCount = 2;

		// Token: 0x04000C5D RID: 3165
		private const int offsetBacktrackCoverageArray = 4;

		// Token: 0x04000C5E RID: 3166
		private const int sizeGlyphCount = 2;

		// Token: 0x04000C5F RID: 3167
		private const int sizeCoverageOffset = 2;

		// Token: 0x04000C60 RID: 3168
		private int offset;

		// Token: 0x04000C61 RID: 3169
		private int offsetInputGlyphCount;

		// Token: 0x04000C62 RID: 3170
		private int offsetLookaheadGlyphCount;
	}
}
