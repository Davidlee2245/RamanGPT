using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000160 RID: 352
	internal struct ClassChainingSubtable
	{
		// Token: 0x060011D5 RID: 4565 RVA: 0x000B4C53 File Offset: 0x000B3253
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x000B4C61 File Offset: 0x000B3261
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x000B4C7D File Offset: 0x000B327D
		private ClassDefTable BacktrackClassDef(FontTable Table)
		{
			return new ClassDefTable(this.offset + (int)Table.GetUShort(this.offset + 4));
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000B4C99 File Offset: 0x000B3299
		private ClassDefTable InputClassDef(FontTable Table)
		{
			return new ClassDefTable(this.offset + (int)Table.GetUShort(this.offset + 6));
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x000B4CB5 File Offset: 0x000B32B5
		private ClassDefTable LookaheadClassDef(FontTable Table)
		{
			return new ClassDefTable(this.offset + (int)Table.GetUShort(this.offset + 8));
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x000B4CD1 File Offset: 0x000B32D1
		private ushort ClassSetCount(FontTable Table)
		{
			return Table.GetUShort(this.offset + 10);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x000B4CE4 File Offset: 0x000B32E4
		private ClassChainingSubtable.SubClassSet ClassSet(FontTable Table, ushort Index)
		{
			int @ushort = (int)Table.GetUShort(this.offset + 12 + (int)(Index * 2));
			if (@ushort == 0)
			{
				return new ClassChainingSubtable.SubClassSet(int.MaxValue);
			}
			return new ClassChainingSubtable.SubClassSet(this.offset + @ushort);
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000B4D20 File Offset: 0x000B3320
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
			ClassDefTable inputClassDef = this.InputClassDef(Table);
			ClassDefTable backtrackClassDef = this.BacktrackClassDef(Table);
			ClassDefTable lookaheadClassDef = this.LookaheadClassDef(Table);
			ushort @class = inputClassDef.GetClass(Table, glyph);
			if (@class >= this.ClassSetCount(Table))
			{
				return false;
			}
			ClassChainingSubtable.SubClassSet subClassSet = this.ClassSet(Table, @class);
			if (subClassSet.IsNull)
			{
				return false;
			}
			ushort num = subClassSet.RuleCount(Table);
			bool flag = false;
			ushort num2 = 0;
			while (!flag && num2 < num)
			{
				flag = subClassSet.Rule(Table, num2).Apply(Font, TableTag, Table, Metrics, inputClassDef, backtrackClassDef, lookaheadClassDef, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
				num2 += 1;
			}
			return flag;
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x000B4E0F File Offset: 0x000B340F
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x000B4E18 File Offset: 0x000B3418
		public ClassChainingSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C3F RID: 3135
		private const int offsetFormat = 0;

		// Token: 0x04000C40 RID: 3136
		private const int offsetCoverage = 2;

		// Token: 0x04000C41 RID: 3137
		private const int offsetBacktrackClassDef = 4;

		// Token: 0x04000C42 RID: 3138
		private const int offsetInputClassDef = 6;

		// Token: 0x04000C43 RID: 3139
		private const int offsetLookaheadClassDef = 8;

		// Token: 0x04000C44 RID: 3140
		private const int offsetSubClassSetCount = 10;

		// Token: 0x04000C45 RID: 3141
		private const int offsetSubClassSetArray = 12;

		// Token: 0x04000C46 RID: 3142
		private const int sizeClassSetOffset = 2;

		// Token: 0x04000C47 RID: 3143
		private int offset;

		// Token: 0x02000161 RID: 353
		private class SubClassSet
		{
			// Token: 0x060011E0 RID: 4576 RVA: 0x000B4E21 File Offset: 0x000B3421
			public ushort RuleCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x060011E1 RID: 4577 RVA: 0x000B4E2F File Offset: 0x000B342F
			public ClassChainingSubtable.SubClassRule Rule(FontTable Table, ushort Index)
			{
				return new ClassChainingSubtable.SubClassRule(this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 2)));
			}

			// Token: 0x170002B2 RID: 690
			// (get) Token: 0x060011E2 RID: 4578 RVA: 0x000B4E4F File Offset: 0x000B344F
			public bool IsNull
			{
				get
				{
					return this.offset == int.MaxValue;
				}
			}

			// Token: 0x060011E3 RID: 4579 RVA: 0x000B4E5E File Offset: 0x000B345E
			public SubClassSet(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C48 RID: 3144
			private const int offsetRuleCount = 0;

			// Token: 0x04000C49 RID: 3145
			private const int offsetRuleArray = 2;

			// Token: 0x04000C4A RID: 3146
			private const int sizeRuleOffset = 2;

			// Token: 0x04000C4B RID: 3147
			private int offset;
		}

		// Token: 0x02000162 RID: 354
		private class SubClassRule
		{
			// Token: 0x060011E4 RID: 4580 RVA: 0x000B4858 File Offset: 0x000B2E58
			public static ushort GlyphCount(FontTable Table, int Offset)
			{
				return Table.GetUShort(Offset);
			}

			// Token: 0x060011E5 RID: 4581 RVA: 0x000B4858 File Offset: 0x000B2E58
			public static ushort ClassId(FontTable Table, int Offset)
			{
				return Table.GetUShort(Offset);
			}

			// Token: 0x060011E6 RID: 4582 RVA: 0x000B4861 File Offset: 0x000B2E61
			public ContextualLookupRecords ContextualLookups(FontTable Table, int CurrentOffset)
			{
				return new ContextualLookupRecords(CurrentOffset + 2, Table.GetUShort(CurrentOffset));
			}

			// Token: 0x060011E7 RID: 4583 RVA: 0x000B4E70 File Offset: 0x000B3470
			public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, ClassDefTable inputClassDef, ClassDefTable backtrackClassDef, ClassDefTable lookaheadClassDef, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
			{
				bool flag = true;
				NextGlyph = FirstGlyph + 1;
				int num = this.offset;
				int num2 = (int)ClassChainingSubtable.SubClassRule.GlyphCount(Table, num);
				num += 2;
				int num3 = FirstGlyph;
				ushort num4 = 0;
				while ((int)num4 < num2 && flag)
				{
					num3 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num3 - 1, LookupFlags, -1);
					if (num3 < 0)
					{
						flag = false;
					}
					else
					{
						ushort num5 = ClassChainingSubtable.SubClassRule.ClassId(Table, num);
						num += 2;
						flag = (backtrackClassDef.GetClass(Table, GlyphInfo.Glyphs[num3]) == num5);
					}
					num4 += 1;
				}
				if (!flag)
				{
					return false;
				}
				int num6 = (int)ClassChainingSubtable.SubClassRule.GlyphCount(Table, num);
				num += 2;
				num3 = FirstGlyph;
				ushort num7 = 1;
				while ((int)num7 < num6 && flag)
				{
					num3 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num3 + 1, LookupFlags, 1);
					if (num3 >= AfterLastGlyph)
					{
						flag = false;
					}
					else
					{
						ushort num8 = ClassChainingSubtable.SubClassRule.ClassId(Table, num);
						num += 2;
						flag = (inputClassDef.GetClass(Table, GlyphInfo.Glyphs[num3]) == num8);
					}
					num7 += 1;
				}
				if (!flag)
				{
					return false;
				}
				int afterLastGlyph = num3 + 1;
				int num9 = (int)ClassChainingSubtable.SubClassRule.GlyphCount(Table, num);
				num += 2;
				ushort num10 = 0;
				while ((int)num10 < num9 && flag)
				{
					num3 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num3 + 1, LookupFlags, 1);
					if (num3 >= GlyphInfo.Length)
					{
						flag = false;
					}
					else
					{
						ushort num11 = ClassChainingSubtable.SubClassRule.ClassId(Table, num);
						num += 2;
						flag = (lookaheadClassDef.GetClass(Table, GlyphInfo.Glyphs[num3]) == num11);
					}
					num10 += 1;
				}
				if (flag)
				{
					this.ContextualLookups(Table, num).ApplyContextualLookups(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, afterLastGlyph, Parameter, nestingLevel, out NextGlyph);
				}
				return flag;
			}

			// Token: 0x060011E8 RID: 4584 RVA: 0x000B4FFA File Offset: 0x000B35FA
			public SubClassRule(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C4C RID: 3148
			private const int sizeCount = 2;

			// Token: 0x04000C4D RID: 3149
			private const int sizeClassId = 2;

			// Token: 0x04000C4E RID: 3150
			private int offset;
		}
	}
}
