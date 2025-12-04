using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000186 RID: 390
	internal struct MarkToLigaturePositioningSubtable
	{
		// Token: 0x06001359 RID: 4953 RVA: 0x000BA00F File Offset: 0x000B860F
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x000BA01D File Offset: 0x000B861D
		private CoverageTable MarkCoverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x000BA039 File Offset: 0x000B8639
		private CoverageTable LigatureCoverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 4));
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x000BA055 File Offset: 0x000B8655
		private ushort ClassCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 6);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x000BA065 File Offset: 0x000B8665
		private MarkArray Marks(FontTable Table)
		{
			return new MarkArray(this.offset + (int)Table.GetUShort(this.offset + 8));
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x000BA084 File Offset: 0x000B8684
		private LigatureAttachTable Ligatures(FontTable Table, int Index, ushort ClassCount)
		{
			int num = this.offset + (int)Table.GetUShort(this.offset + 10);
			return new LigatureAttachTable(num + (int)Table.GetUShort(num + 2 + Index * 2), ClassCount);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x000BA0C0 File Offset: 0x000B86C0
		private void FindBaseLigature(int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int markGlyph, out ushort component, out int ligatureGlyph)
		{
			int num = 0;
			ligatureGlyph = -1;
			component = 0;
			bool flag = false;
			int num2 = (int)GlyphInfo.FirstChars[markGlyph];
			while (num2 >= 0 && !flag)
			{
				ushort num3 = Charmap[num2];
				if ((GlyphInfo.GlyphFlags[(int)num3] & 7) != 3)
				{
					num = num2;
					ligatureGlyph = (int)num3;
					flag = true;
				}
				num2--;
			}
			if (!flag)
			{
				return;
			}
			ushort num4 = 0;
			ushort num5 = GlyphInfo.FirstChars[ligatureGlyph];
			while ((int)num5 < CharCount && (int)num5 != num)
			{
				if ((int)Charmap[(int)num5] == ligatureGlyph)
				{
					num4 += 1;
				}
				num5 += 1;
			}
			component = num4;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x000BA158 File Offset: 0x000B8758
		public unsafe bool Apply(IOpenTypeFont Font, FontTable Table, LayoutMetrics Metrics, GlyphInfoList GlyphInfo, ushort LookupFlags, int CharCount, UshortList Charmap, int* Advances, LayoutOffset* Offsets, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
		{
			Invariant.Assert(FirstGlyph >= 0);
			Invariant.Assert(AfterLastGlyph <= GlyphInfo.Length);
			NextGlyph = FirstGlyph + 1;
			if (this.Format(Table) != 1)
			{
				return false;
			}
			int length = GlyphInfo.Length;
			if ((GlyphInfo.GlyphFlags[FirstGlyph] & 7) != 3)
			{
				return false;
			}
			int glyphIndex = this.MarkCoverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[FirstGlyph]);
			if (glyphIndex == -1)
			{
				return false;
			}
			ushort component;
			int num;
			this.FindBaseLigature(CharCount, Charmap, GlyphInfo, FirstGlyph, out component, out num);
			if (num < 0)
			{
				return false;
			}
			int glyphIndex2 = this.LigatureCoverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[num]);
			if (glyphIndex2 == -1)
			{
				return false;
			}
			ushort num2 = this.ClassCount(Table);
			MarkArray markArray = this.Marks(Table);
			ushort num3 = markArray.Class(Table, (ushort)glyphIndex);
			if (num3 >= num2)
			{
				return false;
			}
			AnchorTable staticAnchor = this.Ligatures(Table, glyphIndex2, num2).LigatureAnchor(Table, component, num3);
			if (staticAnchor.IsNull())
			{
				return false;
			}
			AnchorTable mobileAnchor = markArray.MarkAnchor(Table, (ushort)glyphIndex);
			if (mobileAnchor.IsNull())
			{
				return false;
			}
			Positioning.AlignAnchors(Font, Table, Metrics, GlyphInfo, Advances, Offsets, num, FirstGlyph, staticAnchor, mobileAnchor, false);
			return true;
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return false;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x000BA292 File Offset: 0x000B8892
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.MarkCoverage(table);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x000BA29B File Offset: 0x000B889B
		public MarkToLigaturePositioningSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D13 RID: 3347
		private const int offsetFormat = 0;

		// Token: 0x04000D14 RID: 3348
		private const int offsetMarkCoverage = 2;

		// Token: 0x04000D15 RID: 3349
		private const int offsetLigatureCoverage = 4;

		// Token: 0x04000D16 RID: 3350
		private const int offsetClassCount = 6;

		// Token: 0x04000D17 RID: 3351
		private const int offsetMarkArray = 8;

		// Token: 0x04000D18 RID: 3352
		private const int offsetLigatureArray = 10;

		// Token: 0x04000D19 RID: 3353
		private const int offsetLigatureAttachArray = 2;

		// Token: 0x04000D1A RID: 3354
		private const int sizeOffset = 2;

		// Token: 0x04000D1B RID: 3355
		private int offset;
	}
}
