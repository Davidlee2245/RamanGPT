using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200015F RID: 351
	internal struct CoverageTable
	{
		// Token: 0x060011C9 RID: 4553 RVA: 0x000B49E9 File Offset: 0x000B2FE9
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x000B49F7 File Offset: 0x000B2FF7
		public ushort Format1GlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x000B4A07 File Offset: 0x000B3007
		public ushort Format1Glyph(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 2));
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x000B49F7 File Offset: 0x000B2FF7
		public ushort Format2RangeCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x000B4A1B File Offset: 0x000B301B
		public ushort Format2RangeStartGlyph(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 6));
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x000B4A2F File Offset: 0x000B302F
		public ushort Format2RangeEndGlyph(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 6) + 2);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x000B4A45 File Offset: 0x000B3045
		public ushort Format2RangeStartCoverageIndex(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 6) + 4);
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x000B4A5C File Offset: 0x000B305C
		public int GetGlyphIndex(FontTable Table, ushort glyph)
		{
			ushort num = this.Format(Table);
			if (num == 1)
			{
				ushort num2 = 0;
				ushort num3 = this.Format1GlyphCount(Table);
				while (num2 < num3)
				{
					ushort num4 = (ushort)(num2 + num3 >> 1);
					ushort num5 = this.Format1Glyph(Table, num4);
					if (glyph < num5)
					{
						num3 = num4;
					}
					else
					{
						if (glyph <= num5)
						{
							return (int)num4;
						}
						num2 = num4 + 1;
					}
				}
				return -1;
			}
			if (num != 2)
			{
				return -1;
			}
			ushort num6 = 0;
			ushort num7 = this.Format2RangeCount(Table);
			while (num6 < num7)
			{
				ushort num8 = (ushort)(num6 + num7 >> 1);
				if (glyph < this.Format2RangeStartGlyph(Table, num8))
				{
					num7 = num8;
				}
				else
				{
					if (glyph <= this.Format2RangeEndGlyph(Table, num8))
					{
						return (int)(glyph - this.Format2RangeStartGlyph(Table, num8) + this.Format2RangeStartCoverageIndex(Table, num8));
					}
					num6 = num8 + 1;
				}
			}
			return -1;
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x000B4B18 File Offset: 0x000B3118
		public bool IsAnyGlyphCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			ushort num = this.Format(table);
			if (num != 1)
			{
				if (num != 2)
				{
					return true;
				}
				ushort num2 = this.Format2RangeCount(table);
				if (num2 == 0)
				{
					return false;
				}
				ushort num3 = this.Format2RangeStartGlyph(table, 0);
				ushort num4 = this.Format2RangeEndGlyph(table, num2 - 1);
				if (maxGlyphId < num3 || minGlyphId > num4)
				{
					return false;
				}
				for (ushort num5 = 0; num5 < num2; num5 += 1)
				{
					ushort num6 = this.Format2RangeStartGlyph(table, num5);
					ushort num7 = this.Format2RangeEndGlyph(table, num5);
					for (ushort num8 = num6; num8 <= num7; num8 += 1)
					{
						if (num8 <= maxGlyphId && num8 >= minGlyphId && ((ulong)glyphBits[num8 >> 5] & (ulong)(1L << (int)(num8 % 32 & 31))) != 0UL)
						{
							return true;
						}
					}
				}
				return false;
			}
			else
			{
				ushort num9 = this.Format1GlyphCount(table);
				if (num9 == 0)
				{
					return false;
				}
				ushort num10 = this.Format1Glyph(table, 0);
				ushort num11 = this.Format1Glyph(table, num9 - 1);
				if (maxGlyphId < num10 || minGlyphId > num11)
				{
					return false;
				}
				for (ushort num12 = 0; num12 < num9; num12 += 1)
				{
					ushort num13 = this.Format1Glyph(table, num12);
					if (num13 <= maxGlyphId && num13 >= minGlyphId && ((ulong)glyphBits[num13 >> 5] & (ulong)(1L << (int)(num13 % 32 & 31))) != 0UL)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x000B4C37 File Offset: 0x000B3237
		public static CoverageTable InvalidCoverage
		{
			get
			{
				return new CoverageTable(-1);
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x000B4C3F File Offset: 0x000B323F
		public bool IsInvalid
		{
			get
			{
				return this.offset == -1;
			}
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x000B4C4A File Offset: 0x000B324A
		public CoverageTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C34 RID: 3124
		private const int offsetFormat = 0;

		// Token: 0x04000C35 RID: 3125
		private const int offsetFormat1GlyphCount = 2;

		// Token: 0x04000C36 RID: 3126
		private const int offsetFormat1GlyphArray = 4;

		// Token: 0x04000C37 RID: 3127
		private const int sizeFormat1GlyphId = 2;

		// Token: 0x04000C38 RID: 3128
		private const int offsetFormat2RangeCount = 2;

		// Token: 0x04000C39 RID: 3129
		private const int offsetFormat2RangeRecordArray = 4;

		// Token: 0x04000C3A RID: 3130
		private const int sizeFormat2RangeRecord = 6;

		// Token: 0x04000C3B RID: 3131
		private const int offsetFormat2RangeRecordStart = 0;

		// Token: 0x04000C3C RID: 3132
		private const int offsetFormat2RangeRecordEnd = 2;

		// Token: 0x04000C3D RID: 3133
		private const int offsetFormat2RangeRecordStartIndex = 4;

		// Token: 0x04000C3E RID: 3134
		private int offset;
	}
}
