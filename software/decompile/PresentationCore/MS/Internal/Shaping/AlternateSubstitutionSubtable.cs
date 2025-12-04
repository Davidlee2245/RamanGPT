using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000180 RID: 384
	internal struct AlternateSubstitutionSubtable
	{
		// Token: 0x06001320 RID: 4896 RVA: 0x000B90F3 File Offset: 0x000B76F3
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x000B9101 File Offset: 0x000B7701
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x000B911D File Offset: 0x000B771D
		private AlternateSubstitutionSubtable.AlternateSetTable AlternateSet(FontTable Table, int index)
		{
			return new AlternateSubstitutionSubtable.AlternateSetTable(this.offset + (int)Table.GetUShort(this.offset + 6 + index * 2));
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x000B9140 File Offset: 0x000B7740
		public bool Apply(FontTable Table, GlyphInfoList GlyphInfo, uint FeatureParam, int FirstGlyph, out int NextGlyph)
		{
			NextGlyph = FirstGlyph + 1;
			if (this.Format(Table) != 1)
			{
				return false;
			}
			int length = GlyphInfo.Length;
			int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, GlyphInfo.Glyphs[FirstGlyph]);
			if (glyphIndex == -1)
			{
				return false;
			}
			ushort num = this.AlternateSet(Table, glyphIndex).Alternate(Table, FeatureParam);
			if (num != 65535)
			{
				GlyphInfo.Glyphs[FirstGlyph] = num;
				GlyphInfo.GlyphFlags[FirstGlyph] = 23;
				return true;
			}
			return false;
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000B91C8 File Offset: 0x000B77C8
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return this.Coverage(table).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId);
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x000B91E9 File Offset: 0x000B77E9
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x000B91F2 File Offset: 0x000B77F2
		public AlternateSubstitutionSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CE3 RID: 3299
		private const int offsetFormat = 0;

		// Token: 0x04000CE4 RID: 3300
		private const int offsetCoverage = 2;

		// Token: 0x04000CE5 RID: 3301
		private const int offsetAlternateSetCount = 4;

		// Token: 0x04000CE6 RID: 3302
		private const int offsetAlternateSets = 6;

		// Token: 0x04000CE7 RID: 3303
		private const int sizeAlternateSetOffset = 2;

		// Token: 0x04000CE8 RID: 3304
		private const ushort InvalidAlternateGlyph = 65535;

		// Token: 0x04000CE9 RID: 3305
		private int offset;

		// Token: 0x020001A4 RID: 420
		private struct AlternateSetTable
		{
			// Token: 0x060013E1 RID: 5089 RVA: 0x000BBCF9 File Offset: 0x000BA2F9
			public ushort GlyphCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x060013E2 RID: 5090 RVA: 0x000BBD08 File Offset: 0x000BA308
			public ushort Alternate(FontTable Table, uint FeatureParam)
			{
				Invariant.Assert(FeatureParam > 0U);
				uint num = FeatureParam - 1U;
				if (num >= (uint)this.GlyphCount(Table))
				{
					return ushort.MaxValue;
				}
				return Table.GetUShort(this.offset + 2 + (int)((ushort)num * 2));
			}

			// Token: 0x060013E3 RID: 5091 RVA: 0x000BBD45 File Offset: 0x000BA345
			public AlternateSetTable(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000D9C RID: 3484
			private const int offsetGlyphCount = 0;

			// Token: 0x04000D9D RID: 3485
			private const int offsetGlyphs = 2;

			// Token: 0x04000D9E RID: 3486
			private const int sizeGlyph = 2;

			// Token: 0x04000D9F RID: 3487
			private int offset;
		}
	}
}
