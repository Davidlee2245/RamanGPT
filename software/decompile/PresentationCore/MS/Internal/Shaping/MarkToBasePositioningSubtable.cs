using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000185 RID: 389
	internal struct MarkToBasePositioningSubtable
	{
		// Token: 0x0600134F RID: 4943 RVA: 0x000B9E38 File Offset: 0x000B8438
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x000B9E46 File Offset: 0x000B8446
		private CoverageTable MarkCoverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x000B9E62 File Offset: 0x000B8462
		private CoverageTable BaseCoverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 4));
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000B9E7E File Offset: 0x000B847E
		private ushort ClassCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 6);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x000B9E8E File Offset: 0x000B848E
		private MarkArray Marks(FontTable Table)
		{
			return new MarkArray(this.offset + (int)Table.GetUShort(this.offset + 8));
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x000B9EAA File Offset: 0x000B84AA
		private MarkToBasePositioningSubtable.BaseArray Bases(FontTable Table)
		{
			return new MarkToBasePositioningSubtable.BaseArray(this.offset + (int)Table.GetUShort(this.offset + 10));
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x000B9EC8 File Offset: 0x000B84C8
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
			int glyphIndex = this.MarkCoverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[FirstGlyph]);
			if (glyphIndex == -1)
			{
				return false;
			}
			int nextGlyphInLookup = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, FirstGlyph - 1, 8, -1);
			if (nextGlyphInLookup < 0)
			{
				return false;
			}
			int glyphIndex2 = this.BaseCoverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[nextGlyphInLookup]);
			if (glyphIndex2 == -1)
			{
				return false;
			}
			ushort num = this.ClassCount(Table);
			MarkArray markArray = this.Marks(Table);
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
			AnchorTable staticAnchor = this.Bases(Table).BaseAnchor(Table, (ushort)glyphIndex2, num, num2);
			if (staticAnchor.IsNull())
			{
				return false;
			}
			Positioning.AlignAnchors(Font, Table, Metrics, GlyphInfo, Advances, Offsets, nextGlyphInLookup, FirstGlyph, staticAnchor, mobileAnchor, false);
			return true;
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return false;
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x000B9FFD File Offset: 0x000B85FD
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.MarkCoverage(table);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x000BA006 File Offset: 0x000B8606
		public MarkToBasePositioningSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000D0C RID: 3340
		private const int offsetFormat = 0;

		// Token: 0x04000D0D RID: 3341
		private const int offsetCoverage = 2;

		// Token: 0x04000D0E RID: 3342
		private const int offsetBaseCoverage = 4;

		// Token: 0x04000D0F RID: 3343
		private const int offsetClassCount = 6;

		// Token: 0x04000D10 RID: 3344
		private const int offsetMarkArray = 8;

		// Token: 0x04000D11 RID: 3345
		private const int offsetBaseArray = 10;

		// Token: 0x04000D12 RID: 3346
		private int offset;

		// Token: 0x02000199 RID: 409
		private struct BaseArray
		{
			// Token: 0x060013B1 RID: 5041 RVA: 0x000BB5A4 File Offset: 0x000B9BA4
			public AnchorTable BaseAnchor(FontTable Table, ushort BaseIndex, ushort MarkClassCount, ushort MarkClass)
			{
				int @ushort = (int)Table.GetUShort(this.offset + 2 + (int)((BaseIndex * MarkClassCount + MarkClass) * 2));
				if (@ushort == 0)
				{
					return new AnchorTable(Table, 0);
				}
				return new AnchorTable(Table, this.offset + @ushort);
			}

			// Token: 0x060013B2 RID: 5042 RVA: 0x000BB5E2 File Offset: 0x000B9BE2
			public BaseArray(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000D75 RID: 3445
			private const int offsetAnchorArray = 2;

			// Token: 0x04000D76 RID: 3446
			private const int sizeAnchorOffset = 2;

			// Token: 0x04000D77 RID: 3447
			private int offset;
		}
	}
}
