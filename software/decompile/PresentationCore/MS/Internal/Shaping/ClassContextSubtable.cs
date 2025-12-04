using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000169 RID: 361
	internal struct ClassContextSubtable
	{
		// Token: 0x06001216 RID: 4630 RVA: 0x000B58E5 File Offset: 0x000B3EE5
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x000B58F3 File Offset: 0x000B3EF3
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x000B590F File Offset: 0x000B3F0F
		private ClassDefTable ClassDef(FontTable Table)
		{
			return new ClassDefTable(this.offset + (int)Table.GetUShort(this.offset + 4));
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x000B592B File Offset: 0x000B3F2B
		private ushort ClassSetCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 6);
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x000B593C File Offset: 0x000B3F3C
		private ClassContextSubtable.SubClassSet ClassSet(FontTable Table, ushort Index)
		{
			int @ushort = (int)Table.GetUShort(this.offset + 8 + (int)(Index * 2));
			if (@ushort == 0)
			{
				return new ClassContextSubtable.SubClassSet(int.MaxValue);
			}
			return new ClassContextSubtable.SubClassSet(this.offset + @ushort);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x000B5978 File Offset: 0x000B3F78
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
		{
			Invariant.Assert(this.Format(Table) == 2);
			NextGlyph = FirstGlyph + 1;
			int length = GlyphInfo.Length;
			ushort glyph = GlyphInfo.Glyphs[FirstGlyph];
			if (this.Coverage(Table).GetGlyphIndex(Table, glyph) < 0)
			{
				return false;
			}
			ClassDefTable classDef = this.ClassDef(Table);
			ushort @class = classDef.GetClass(Table, glyph);
			if (@class >= this.ClassSetCount(Table))
			{
				return false;
			}
			ClassContextSubtable.SubClassSet subClassSet = this.ClassSet(Table, @class);
			if (subClassSet.IsNull)
			{
				return false;
			}
			ushort num = subClassSet.RuleCount(Table);
			bool flag = false;
			ushort num2 = 0;
			while (!flag && num2 < num)
			{
				flag = subClassSet.Rule(Table, num2).Apply(Font, TableTag, Table, Metrics, classDef, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
				num2 += 1;
			}
			return flag;
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x000B5A50 File Offset: 0x000B4050
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x000B5A59 File Offset: 0x000B4059
		public ClassContextSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C75 RID: 3189
		private const int offsetFormat = 0;

		// Token: 0x04000C76 RID: 3190
		private const int offsetCoverage = 2;

		// Token: 0x04000C77 RID: 3191
		private const int offsetClassDef = 4;

		// Token: 0x04000C78 RID: 3192
		private const int offsetSubClassSetCount = 6;

		// Token: 0x04000C79 RID: 3193
		private const int offsetSubClassSetArray = 8;

		// Token: 0x04000C7A RID: 3194
		private const int sizeClassSetOffset = 2;

		// Token: 0x04000C7B RID: 3195
		private int offset;

		// Token: 0x0200016A RID: 362
		private class SubClassSet
		{
			// Token: 0x0600121F RID: 4639 RVA: 0x000B5A62 File Offset: 0x000B4062
			public ushort RuleCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x06001220 RID: 4640 RVA: 0x000B5A70 File Offset: 0x000B4070
			public ClassContextSubtable.SubClassRule Rule(FontTable Table, ushort Index)
			{
				return new ClassContextSubtable.SubClassRule(this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 2)));
			}

			// Token: 0x170002B5 RID: 693
			// (get) Token: 0x06001221 RID: 4641 RVA: 0x000B5A90 File Offset: 0x000B4090
			public bool IsNull
			{
				get
				{
					return this.offset == int.MaxValue;
				}
			}

			// Token: 0x06001222 RID: 4642 RVA: 0x000B5A9F File Offset: 0x000B409F
			public SubClassSet(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C7C RID: 3196
			private const int offsetRuleCount = 0;

			// Token: 0x04000C7D RID: 3197
			private const int offsetRuleArray = 2;

			// Token: 0x04000C7E RID: 3198
			private const int sizeRuleOffset = 2;

			// Token: 0x04000C7F RID: 3199
			private int offset;
		}

		// Token: 0x0200016B RID: 363
		private class SubClassRule
		{
			// Token: 0x06001223 RID: 4643 RVA: 0x000B5AAE File Offset: 0x000B40AE
			public ushort GlyphCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x06001224 RID: 4644 RVA: 0x000B5ABC File Offset: 0x000B40BC
			public ushort ClassId(FontTable Table, int Index)
			{
				return Table.GetUShort(this.offset + 4 + (Index - 1) * 2);
			}

			// Token: 0x06001225 RID: 4645 RVA: 0x000B5AD2 File Offset: 0x000B40D2
			public ushort SubstCount(FontTable Table)
			{
				return Table.GetUShort(this.offset + 2);
			}

			// Token: 0x06001226 RID: 4646 RVA: 0x000B5AE2 File Offset: 0x000B40E2
			public ContextualLookupRecords ContextualLookups(FontTable Table)
			{
				return new ContextualLookupRecords(this.offset + 4 + (int)((this.GlyphCount(Table) - 1) * 2), this.SubstCount(Table));
			}

			// Token: 0x06001227 RID: 4647 RVA: 0x000B5B04 File Offset: 0x000B4104
			public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, ClassDefTable ClassDef, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
			{
				NextGlyph = FirstGlyph + 1;
				bool flag = true;
				int num = FirstGlyph;
				int num2 = (int)this.GlyphCount(Table);
				ushort num3 = 1;
				while ((int)num3 < num2 && flag)
				{
					num = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num + 1, LookupFlags, 1);
					if (num >= AfterLastGlyph)
					{
						flag = false;
					}
					else
					{
						ushort num4 = this.ClassId(Table, (int)num3);
						flag = (ClassDef.GetClass(Table, GlyphInfo.Glyphs[num]) == num4);
					}
					num3 += 1;
				}
				if (flag)
				{
					this.ContextualLookups(Table).ApplyContextualLookups(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, num + 1, Parameter, nestingLevel, out NextGlyph);
				}
				return flag;
			}

			// Token: 0x06001228 RID: 4648 RVA: 0x000B5BA2 File Offset: 0x000B41A2
			public SubClassRule(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C80 RID: 3200
			private const int offsetGlyphCount = 0;

			// Token: 0x04000C81 RID: 3201
			private const int offsetSubstCount = 2;

			// Token: 0x04000C82 RID: 3202
			private const int offsetInputSequence = 4;

			// Token: 0x04000C83 RID: 3203
			private const int sizeCount = 2;

			// Token: 0x04000C84 RID: 3204
			private const int sizeClassId = 2;

			// Token: 0x04000C85 RID: 3205
			private int offset;
		}
	}
}
