using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000187 RID: 391
	internal struct MarkToMarkPositioningSubtable
	{
		// Token: 0x06001364 RID: 4964 RVA: 0x000BA2A4 File Offset: 0x000B88A4
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x000BA2B2 File Offset: 0x000B88B2
		private CoverageTable Mark1Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x000BA2CE File Offset: 0x000B88CE
		private CoverageTable Mark2Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 4));
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x000BA2EA File Offset: 0x000B88EA
		private ushort Mark1ClassCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 6);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x000BA2FA File Offset: 0x000B88FA
		private MarkArray Mark1Array(FontTable Table)
		{
			return new MarkArray(this.offset + (int)Table.GetUShort(this.offset + 8));
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x000BA316 File Offset: 0x000B8916
		private MarkToMarkPositioningSubtable.Mark2Array Marks2(FontTable Table)
		{
			return new MarkToMarkPositioningSubtable.Mark2Array(this.offset + (int)Table.GetUShort(this.offset + 10));
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x000BA334 File Offset: 0x000B8934
		public unsafe bool Apply(IOpenTypeFont Font, FontTable Table, LayoutMetrics Metrics, GlyphInfoList GlyphInfo, ushort LookupFlags, int* Advances, LayoutOffset* Offsets, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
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
			int glyphIndex = this.Mark1Coverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[FirstGlyph]);
			if (glyphIndex == -1)
			{
				return false;
			}
			int nextGlyphInLookup = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, FirstGlyph - 1, LookupFlags & 65280, -1);
			if (nextGlyphInLookup < 0)
			{
				return false;
			}
			int glyphIndex2 = this.Mark2Coverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[nextGlyphInLookup]);
			if (glyphIndex2 == -1)
			{
				return false;
			}
			ushort num = this.Mark1ClassCount(Table);
			MarkArray markArray = this.Mark1Array(Table);
			ushort num2 = markArray.Class(Table, (ushort)glyphIndex);
			if (num2 >= num)
			{
				return false;
			}
			AnchorTable mobileAnchor = markArray.MarkAnchor(Table, (ushort)glyphIndex);
			if (mobileAnchor.IsNull())
			{
				return false;
			}
			AnchorTable staticAnchor = this.Marks2(Table).Anchor(Table, (ushort)glyphIndex2, num, num2);
			if (staticAnchor.IsNull())
			{
				return false;
			}
			Positioning.AlignAnchors(Font, Table, Metrics, GlyphInfo, Advances, Offsets, nextGlyphInLookup, FirstGlyph, staticAnchor, mobileAnchor, false);
			return true;
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return false;
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x000BA471 File Offset: 0x000B8A71
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Mark1Coverage(table);
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x000BA47A File Offset: 0x000B8A7A
		public MarkToMarkPositioningSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D1C RID: 3356
		private const int offsetFormat = 0;

		// Token: 0x04000D1D RID: 3357
		private const int offsetCoverage = 2;

		// Token: 0x04000D1E RID: 3358
		private const int offsetMark2Coverage = 4;

		// Token: 0x04000D1F RID: 3359
		private const int offsetClassCount = 6;

		// Token: 0x04000D20 RID: 3360
		private const int offsetMark1Array = 8;

		// Token: 0x04000D21 RID: 3361
		private const int offsetMark2Array = 10;

		// Token: 0x04000D22 RID: 3362
		private int offset;

		// Token: 0x0200019A RID: 410
		private struct Mark2Array
		{
			// Token: 0x060013B3 RID: 5043 RVA: 0x000BB5EC File Offset: 0x000B9BEC
			public AnchorTable Anchor(FontTable Table, ushort Mark2Index, ushort Mark1ClassCount, ushort Mark1Class)
			{
				int @ushort = (int)Table.GetUShort(this.offset + 2 + (int)((Mark2Index * Mark1ClassCount + Mark1Class) * 2));
				if (@ushort == 0)
				{
					return new AnchorTable(Table, 0);
				}
				return new AnchorTable(Table, this.offset + @ushort);
			}

			// Token: 0x060013B4 RID: 5044 RVA: 0x000BB62A File Offset: 0x000B9C2A
			public Mark2Array(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000D78 RID: 3448
			private const int offsetCount = 0;

			// Token: 0x04000D79 RID: 3449
			private const int offsetAnchors = 2;

			// Token: 0x04000D7A RID: 3450
			private const int sizeAnchorOffset = 2;

			// Token: 0x04000D7B RID: 3451
			private int offset;
		}
	}
}
