using System;
using System.IO;

namespace MS.Internal.Shaping
{
	// Token: 0x02000181 RID: 385
	internal struct LigatureSubstitutionSubtable
	{
		// Token: 0x06001327 RID: 4903 RVA: 0x000B91FB File Offset: 0x000B77FB
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x000B9209 File Offset: 0x000B7809
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x000B9225 File Offset: 0x000B7825
		private ushort LigatureSetCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x000B9235 File Offset: 0x000B7835
		private LigatureSubstitutionSubtable.LigatureSetTable LigatureSet(FontTable Table, ushort Index)
		{
			return new LigatureSubstitutionSubtable.LigatureSetTable(this.offset + (int)Table.GetUShort(this.offset + 6 + (int)(Index * 2)));
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x000B9258 File Offset: 0x000B7858
		public bool Apply(IOpenTypeFont Font, FontTable Table, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, out int NextGlyph)
		{
			Invariant.Assert(FirstGlyph >= 0);
			Invariant.Assert(AfterLastGlyph <= GlyphInfo.Length);
			NextGlyph = FirstGlyph + 1;
			if (this.Format(Table) != 1)
			{
				return false;
			}
			int length = GlyphInfo.Length;
			ushort glyph = GlyphInfo.Glyphs[FirstGlyph];
			int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, glyph);
			if (glyphIndex == -1)
			{
				return false;
			}
			ushort value = 0;
			bool flag = false;
			ushort num = 0;
			LigatureSubstitutionSubtable.LigatureSetTable ligatureSetTable = this.LigatureSet(Table, (ushort)glyphIndex);
			ushort num2 = ligatureSetTable.LigatureCount(Table);
			for (ushort num3 = 0; num3 < num2; num3 += 1)
			{
				LigatureSubstitutionSubtable.LigatureTable ligatureTable = ligatureSetTable.Ligature(Table, num3);
				num = ligatureTable.ComponentCount(Table);
				if (num == 0)
				{
					throw new FileFormatException();
				}
				int num4 = FirstGlyph;
				ushort num5;
				for (num5 = 1; num5 < num; num5 += 1)
				{
					num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 + 1, LookupFlags, 1);
					if (num4 >= AfterLastGlyph || GlyphInfo.Glyphs[num4] != ligatureTable.Component(Table, num5))
					{
						break;
					}
				}
				if (num5 == num)
				{
					flag = true;
					value = ligatureTable.LigatureGlyph(Table);
					break;
				}
			}
			if (flag)
			{
				int num6 = 0;
				int num7 = int.MaxValue;
				int num4 = FirstGlyph;
				for (ushort num8 = 0; num8 < num; num8 += 1)
				{
					Invariant.Assert(num4 < AfterLastGlyph);
					int num9 = (int)GlyphInfo.FirstChars[num4];
					int num10 = (int)GlyphInfo.LigatureCounts[num4];
					num6 += num10;
					if (num9 < num7)
					{
						num7 = num9;
					}
					num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 + 1, LookupFlags, 1);
				}
				num4 = FirstGlyph;
				int num11 = FirstGlyph;
				ushort num12 = 0;
				for (ushort num13 = 1; num13 <= num; num13 += 1)
				{
					num11 = num4;
					if (num13 < num)
					{
						num4 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num4 + 1, LookupFlags, 1);
					}
					else
					{
						num4 = GlyphInfo.Length;
					}
					for (int i = 0; i < CharCount; i++)
					{
						if ((int)Charmap[i] == num11)
						{
							Charmap[i] = (ushort)FirstGlyph;
						}
					}
					if (num12 > 0)
					{
						for (int j = num11 + 1; j < num4; j++)
						{
							GlyphInfo.Glyphs[j - (int)num12] = GlyphInfo.Glyphs[j];
							GlyphInfo.GlyphFlags[j - (int)num12] = GlyphInfo.GlyphFlags[j];
							GlyphInfo.FirstChars[j - (int)num12] = GlyphInfo.FirstChars[j];
							GlyphInfo.LigatureCounts[j - (int)num12] = GlyphInfo.LigatureCounts[j];
						}
						if (num4 - num11 > 1)
						{
							for (int k = 0; k < CharCount; k++)
							{
								ushort num14 = Charmap[k];
								if ((int)num14 > num11 && (int)num14 < num4)
								{
									int index = k;
									Charmap[index] -= num12;
								}
							}
						}
					}
					num12 += 1;
				}
				GlyphInfo.Glyphs[FirstGlyph] = value;
				GlyphInfo.GlyphFlags[FirstGlyph] = 23;
				GlyphInfo.FirstChars[FirstGlyph] = (ushort)num7;
				GlyphInfo.LigatureCounts[FirstGlyph] = (ushort)num6;
				if (num > 1)
				{
					GlyphInfo.Remove(GlyphInfo.Length - (int)num + 1, (int)(num - 1));
				}
				NextGlyph = num11 - (int)(num - 1) + 1;
			}
			return flag;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x000B95AC File Offset: 0x000B7BAC
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			if (!this.Coverage(table).IsAnyGlyphCovered(table, glyphBits, minGlyphId, maxGlyphId))
			{
				return false;
			}
			ushort num = this.LigatureSetCount(table);
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				LigatureSubstitutionSubtable.LigatureSetTable ligatureSetTable = this.LigatureSet(table, num2);
				ushort num3 = ligatureSetTable.LigatureCount(table);
				for (ushort num4 = 0; num4 < num3; num4 += 1)
				{
					LigatureSubstitutionSubtable.LigatureTable ligatureTable = ligatureSetTable.Ligature(table, num4);
					ushort num5 = ligatureTable.ComponentCount(table);
					bool flag = true;
					for (ushort num6 = 1; num6 < num5; num6 += 1)
					{
						ushort num7 = ligatureTable.Component(table, num6);
						if (num7 > maxGlyphId || num7 < minGlyphId || ((ulong)glyphBits[num7 >> 5] & (ulong)(1L << (int)(num7 % 32 & 31))) == 0UL)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x000B9674 File Offset: 0x000B7C74
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x000B967D File Offset: 0x000B7C7D
		public LigatureSubstitutionSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000CEA RID: 3306
		private const int offsetFormat = 0;

		// Token: 0x04000CEB RID: 3307
		private const int offsetCoverage = 2;

		// Token: 0x04000CEC RID: 3308
		private const int offsetLigatureSetCount = 4;

		// Token: 0x04000CED RID: 3309
		private const int offsetLigatureSetArray = 6;

		// Token: 0x04000CEE RID: 3310
		private const int sizeLigatureSet = 2;

		// Token: 0x04000CEF RID: 3311
		private int offset;

		// Token: 0x020001A1 RID: 417
		private struct LigatureSetTable
		{
			// Token: 0x060013D7 RID: 5079 RVA: 0x000BBC5A File Offset: 0x000BA25A
			public ushort LigatureCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x060013D8 RID: 5080 RVA: 0x000BBC68 File Offset: 0x000BA268
			public LigatureSubstitutionSubtable.LigatureTable Ligature(FontTable Table, ushort Index)
			{
				return new LigatureSubstitutionSubtable.LigatureTable(this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 2)));
			}

			// Token: 0x060013D9 RID: 5081 RVA: 0x000BBC88 File Offset: 0x000BA288
			public LigatureSetTable(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000D8F RID: 3471
			private const int offsetLigatureCount = 0;

			// Token: 0x04000D90 RID: 3472
			private const int offsetLigatureArray = 2;

			// Token: 0x04000D91 RID: 3473
			private const int sizeLigatureOffset = 2;

			// Token: 0x04000D92 RID: 3474
			private int offset;
		}

		// Token: 0x020001A2 RID: 418
		private struct LigatureTable
		{
			// Token: 0x060013DA RID: 5082 RVA: 0x000BBC91 File Offset: 0x000BA291
			public ushort LigatureGlyph(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x060013DB RID: 5083 RVA: 0x000BBC9F File Offset: 0x000BA29F
			public ushort ComponentCount(FontTable Table)
			{
				return Table.GetUShort(this.offset + 2);
			}

			// Token: 0x060013DC RID: 5084 RVA: 0x000BBCAF File Offset: 0x000BA2AF
			public ushort Component(FontTable Table, ushort Index)
			{
				return Table.GetUShort(this.offset + 4 + (int)((Index - 1) * 2));
			}

			// Token: 0x060013DD RID: 5085 RVA: 0x000BBCC5 File Offset: 0x000BA2C5
			public LigatureTable(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000D93 RID: 3475
			private const int offsetLigatureGlyph = 0;

			// Token: 0x04000D94 RID: 3476
			private const int offsetComponentCount = 2;

			// Token: 0x04000D95 RID: 3477
			private const int offsetComponentArray = 4;

			// Token: 0x04000D96 RID: 3478
			private const int sizeComponent = 2;

			// Token: 0x04000D97 RID: 3479
			private int offset;
		}
	}
}
