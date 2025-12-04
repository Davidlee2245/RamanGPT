using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000183 RID: 387
	internal struct PairPositioningSubtable
	{
		// Token: 0x06001338 RID: 4920 RVA: 0x000B9807 File Offset: 0x000B7E07
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x000B9815 File Offset: 0x000B7E15
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetOffset(this.offset + 2));
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x000B9831 File Offset: 0x000B7E31
		private ushort FirstValueFormat(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x000B9841 File Offset: 0x000B7E41
		private ushort SecondValueFormat(FontTable Table)
		{
			return Table.GetUShort(this.offset + 6);
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x000B9851 File Offset: 0x000B7E51
		private PairPositioningSubtable.PairSetTable Format1PairSet(FontTable Table, ushort Index)
		{
			Invariant.Assert(this.Format(Table) == 1);
			return new PairPositioningSubtable.PairSetTable(this.offset + (int)Table.GetUShort(this.offset + 10 + (int)(Index * 2)), this.FirstValueFormat(Table), this.SecondValueFormat(Table));
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x000B988F File Offset: 0x000B7E8F
		private ClassDefTable Format2Class1Table(FontTable Table)
		{
			Invariant.Assert(this.Format(Table) == 2);
			return new ClassDefTable(this.offset + (int)Table.GetUShort(this.offset + 8));
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x000B98BA File Offset: 0x000B7EBA
		private ClassDefTable Format2Class2Table(FontTable Table)
		{
			Invariant.Assert(this.Format(Table) == 2);
			return new ClassDefTable(this.offset + (int)Table.GetUShort(this.offset + 10));
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x000B98E6 File Offset: 0x000B7EE6
		private ushort Format2Class1Count(FontTable Table)
		{
			Invariant.Assert(this.Format(Table) == 2);
			return Table.GetUShort(this.offset + 12);
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x000B9906 File Offset: 0x000B7F06
		private ushort Format2Class2Count(FontTable Table)
		{
			Invariant.Assert(this.Format(Table) == 2);
			return Table.GetUShort(this.offset + 14);
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x000B9928 File Offset: 0x000B7F28
		private ValueRecordTable Format2FirstValueRecord(FontTable Table, ushort Class2Count, ushort Class1Index, ushort Class2Index)
		{
			Invariant.Assert(this.Format(Table) == 2);
			ushort format = this.FirstValueFormat(Table);
			ushort format2 = this.SecondValueFormat(Table);
			int num = (int)(ValueRecordTable.Size(format) + ValueRecordTable.Size(format2));
			return new ValueRecordTable(this.offset + 16 + (int)(Class1Index * Class2Count + Class2Index) * num, this.offset, format);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000B9980 File Offset: 0x000B7F80
		private ValueRecordTable Format2SecondValueRecord(FontTable Table, ushort Class2Count, ushort Class1Index, ushort Class2Index)
		{
			Invariant.Assert(this.Format(Table) == 2);
			ushort format = this.FirstValueFormat(Table);
			ushort format2 = this.SecondValueFormat(Table);
			int num = (int)ValueRecordTable.Size(format);
			int num2 = num + (int)ValueRecordTable.Size(format2);
			return new ValueRecordTable(this.offset + 16 + (int)(Class1Index * Class2Count + Class2Index) * num2 + num, this.offset, format2);
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x000B99DC File Offset: 0x000B7FDC
		public unsafe bool Apply(IOpenTypeFont Font, FontTable Table, LayoutMetrics Metrics, GlyphInfoList GlyphInfo, ushort LookupFlags, int* Advances, LayoutOffset* Offsets, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
		{
			Invariant.Assert(FirstGlyph >= 0);
			Invariant.Assert(AfterLastGlyph <= GlyphInfo.Length);
			NextGlyph = FirstGlyph + 1;
			int length = GlyphInfo.Length;
			ushort glyph = GlyphInfo.Glyphs[FirstGlyph];
			int nextGlyphInLookup = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, FirstGlyph + 1, LookupFlags, 1);
			if (nextGlyphInLookup >= AfterLastGlyph)
			{
				return false;
			}
			ushort glyph2 = GlyphInfo.Glyphs[nextGlyphInLookup];
			ushort num = this.Format(Table);
			ValueRecordTable valueRecordTable;
			ValueRecordTable valueRecordTable2;
			if (num != 1)
			{
				if (num != 2)
				{
					return false;
				}
				if (this.Coverage(Table).GetGlyphIndex(Table, glyph) == -1)
				{
					return false;
				}
				ushort @class = this.Format2Class1Table(Table).GetClass(Table, glyph);
				if (@class >= this.Format2Class1Count(Table))
				{
					return false;
				}
				ushort class2 = this.Format2Class2Table(Table).GetClass(Table, glyph2);
				if (class2 >= this.Format2Class2Count(Table))
				{
					return false;
				}
				ushort class2Count = this.Format2Class2Count(Table);
				valueRecordTable = this.Format2FirstValueRecord(Table, class2Count, @class, class2);
				valueRecordTable2 = this.Format2SecondValueRecord(Table, class2Count, @class, class2);
			}
			else
			{
				int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, glyph);
				if (glyphIndex == -1)
				{
					return false;
				}
				PairPositioningSubtable.PairSetTable pairSetTable = this.Format1PairSet(Table, (ushort)glyphIndex);
				int num2 = pairSetTable.FindPairValue(Table, glyph2);
				if (num2 == -1)
				{
					return false;
				}
				valueRecordTable = pairSetTable.FirstValueRecord(Table, (ushort)num2, this.FirstValueFormat(Table));
				valueRecordTable2 = pairSetTable.SecondValueRecord(Table, (ushort)num2, this.SecondValueFormat(Table));
			}
			valueRecordTable.AdjustPos(Table, Metrics, ref Offsets[FirstGlyph], ref Advances[FirstGlyph]);
			valueRecordTable2.AdjustPos(Table, Metrics, ref Offsets[nextGlyphInLookup], ref Advances[nextGlyphInLookup]);
			return true;
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x000B9B88 File Offset: 0x000B8188
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return this.Coverage(table).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x000B9BA9 File Offset: 0x000B81A9
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x000B9BB2 File Offset: 0x000B81B2
		public PairPositioningSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CF7 RID: 3319
		private const int offsetFormat = 0;

		// Token: 0x04000CF8 RID: 3320
		private const int offsetCoverage = 2;

		// Token: 0x04000CF9 RID: 3321
		private const int offsetValueFormat1 = 4;

		// Token: 0x04000CFA RID: 3322
		private const int offsetValueFormat2 = 6;

		// Token: 0x04000CFB RID: 3323
		private const int offsetFormat1PairSetCount = 8;

		// Token: 0x04000CFC RID: 3324
		private const int offsetFormat1PairSetArray = 10;

		// Token: 0x04000CFD RID: 3325
		private const int sizeFormat1PairSetOffset = 2;

		// Token: 0x04000CFE RID: 3326
		private const int offsetFormat2ClassDef1 = 8;

		// Token: 0x04000CFF RID: 3327
		private const int offsetFormat2ClassDef2 = 10;

		// Token: 0x04000D00 RID: 3328
		private const int offsetFormat2Class1Count = 12;

		// Token: 0x04000D01 RID: 3329
		private const int offsetFormat2Class2Count = 14;

		// Token: 0x04000D02 RID: 3330
		private const int offsetFormat2ValueRecordArray = 16;

		// Token: 0x04000D03 RID: 3331
		private int offset;

		// Token: 0x02000197 RID: 407
		private struct PairSetTable
		{
			// Token: 0x060013A8 RID: 5032 RVA: 0x000BB480 File Offset: 0x000B9A80
			public ushort PairValueCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x060013A9 RID: 5033 RVA: 0x000BB48E File Offset: 0x000B9A8E
			public ushort PairValueGlyph(FontTable Table, ushort Index)
			{
				return Table.GetUShort(this.offset + 2 + (int)(Index * this.pairValueRecordSize));
			}

			// Token: 0x060013AA RID: 5034 RVA: 0x000BB4A7 File Offset: 0x000B9AA7
			public ValueRecordTable FirstValueRecord(FontTable Table, ushort Index, ushort Format)
			{
				return new ValueRecordTable(this.offset + 2 + (int)(Index * this.pairValueRecordSize) + 2, this.offset, Format);
			}

			// Token: 0x060013AB RID: 5035 RVA: 0x000BB4C8 File Offset: 0x000B9AC8
			public ValueRecordTable SecondValueRecord(FontTable Table, ushort Index, ushort Format)
			{
				return new ValueRecordTable(this.offset + 2 + (int)(Index * this.pairValueRecordSize) + (int)this.secondValueRecordOffset, this.offset, Format);
			}

			// Token: 0x060013AC RID: 5036 RVA: 0x000BB4F0 File Offset: 0x000B9AF0
			public int FindPairValue(FontTable Table, ushort Glyph)
			{
				ushort num = this.PairValueCount(Table);
				for (ushort num2 = 0; num2 < num; num2 += 1)
				{
					if (this.PairValueGlyph(Table, num2) == Glyph)
					{
						return (int)num2;
					}
				}
				return -1;
			}

			// Token: 0x060013AD RID: 5037 RVA: 0x000BB520 File Offset: 0x000B9B20
			public PairSetTable(int Offset, ushort firstValueRecordSize, ushort secondValueRecordSize)
			{
				this.secondValueRecordOffset = 2 + ValueRecordTable.Size(firstValueRecordSize);
				this.pairValueRecordSize = this.secondValueRecordOffset + ValueRecordTable.Size(secondValueRecordSize);
				this.offset = Offset;
			}

			// Token: 0x04000D69 RID: 3433
			private const int offsetPairValueCount = 0;

			// Token: 0x04000D6A RID: 3434
			private const int offsetPairValueArray = 2;

			// Token: 0x04000D6B RID: 3435
			private const int offsetPairValueSecondGlyph = 0;

			// Token: 0x04000D6C RID: 3436
			private const int offsetPairValueValue1 = 2;

			// Token: 0x04000D6D RID: 3437
			private int offset;

			// Token: 0x04000D6E RID: 3438
			private ushort pairValueRecordSize;

			// Token: 0x04000D6F RID: 3439
			private ushort secondValueRecordOffset;
		}
	}
}
