using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000163 RID: 355
	internal struct ClassDefTable
	{
		// Token: 0x060011E9 RID: 4585 RVA: 0x000B5009 File Offset: 0x000B3609
		private ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000B5017 File Offset: 0x000B3617
		private ushort Format1StartGlyph(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000B5027 File Offset: 0x000B3627
		private ushort Format1GlyphCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 4);
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x000B5037 File Offset: 0x000B3637
		private ushort Format1ClassValue(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 6 + (int)(Index * 2));
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x000B5017 File Offset: 0x000B3617
		private ushort Format2RangeCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 2);
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000B504B File Offset: 0x000B364B
		private ushort Format2RangeStartGlyph(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 6));
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x000B505F File Offset: 0x000B365F
		private ushort Format2RangeEndGlyph(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 6) + 2);
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x000B5075 File Offset: 0x000B3675
		private ushort Format2RangeClassValue(FontTable Table, ushort Index)
		{
			return Table.GetUShort(this.offset + 4 + (int)(Index * 6) + 4);
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x000B508C File Offset: 0x000B368C
		public ushort GetClass(FontTable Table, ushort glyph)
		{
			ushort num = this.Format(Table);
			if (num != 1)
			{
				if (num != 2)
				{
					return 0;
				}
				ushort num2 = 0;
				ushort num3 = this.Format2RangeCount(Table);
				while (num2 < num3)
				{
					ushort num4 = (ushort)(num2 + num3 >> 1);
					if (glyph < this.Format2RangeStartGlyph(Table, num4))
					{
						num3 = num4;
					}
					else
					{
						if (glyph <= this.Format2RangeEndGlyph(Table, num4))
						{
							return this.Format2RangeClassValue(Table, num4);
						}
						num2 = num4 + 1;
					}
				}
				return 0;
			}
			else
			{
				ushort num5 = this.Format1StartGlyph(Table);
				ushort num6 = this.Format1GlyphCount(Table);
				if (glyph >= num5 && glyph - num5 < num6)
				{
					return this.Format1ClassValue(Table, glyph - num5);
				}
				return 0;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x000B5121 File Offset: 0x000B3721
		public static ClassDefTable InvalidClassDef
		{
			get
			{
				return new ClassDefTable(-1);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000B5129 File Offset: 0x000B3729
		public bool IsInvalid
		{
			get
			{
				return this.offset == -1;
			}
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x000B5134 File Offset: 0x000B3734
		public ClassDefTable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C4F RID: 3151
		private const int offsetFormat = 0;

		// Token: 0x04000C50 RID: 3152
		private const int offsetFormat1StartGlyph = 2;

		// Token: 0x04000C51 RID: 3153
		private const int offsetFormat1GlyphCount = 4;

		// Token: 0x04000C52 RID: 3154
		private const int offsetFormat1ClassValueArray = 6;

		// Token: 0x04000C53 RID: 3155
		private const int sizeFormat1ClassValue = 2;

		// Token: 0x04000C54 RID: 3156
		private const int offsetFormat2RangeCount = 2;

		// Token: 0x04000C55 RID: 3157
		private const int offsetFormat2RangeRecordArray = 4;

		// Token: 0x04000C56 RID: 3158
		private const int sizeFormat2RangeRecord = 6;

		// Token: 0x04000C57 RID: 3159
		private const int offsetFormat2RangeRecordStart = 0;

		// Token: 0x04000C58 RID: 3160
		private const int offsetFormat2RangeRecordEnd = 2;

		// Token: 0x04000C59 RID: 3161
		private const int offsetFormat2RangeRecordClass = 4;

		// Token: 0x04000C5A RID: 3162
		private int offset;
	}
}
