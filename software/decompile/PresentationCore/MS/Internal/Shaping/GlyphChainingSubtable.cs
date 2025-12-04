using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200015C RID: 348
	internal struct GlyphChainingSubtable
	{
		// Token: 0x060011BA RID: 4538 RVA: 0x000B4712 File Offset: 0x000B2D12
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x000B4720 File Offset: 0x000B2D20
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000B473C File Offset: 0x000B2D3C
		private GlyphChainingSubtable.SubRuleSet RuleSet(FontTable Table, int Index)
		{
			return new GlyphChainingSubtable.SubRuleSet(this.offset + (int)Table.GetUShort(this.offset + 6 + Index * 2));
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x000B475C File Offset: 0x000B2D5C
		public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
		{
			Invariant.Assert(this.Format(Table) == 1);
			NextGlyph = FirstGlyph + 1;
			int length = GlyphInfo.Length;
			ushort glyph = GlyphInfo.Glyphs[FirstGlyph];
			int glyphIndex = this.Coverage(Table).GetGlyphIndex(Table, glyph);
			if (glyphIndex < 0)
			{
				return false;
			}
			GlyphChainingSubtable.SubRuleSet subRuleSet = this.RuleSet(Table, glyphIndex);
			ushort num = subRuleSet.RuleCount(Table);
			bool flag = false;
			ushort num2 = 0;
			while (!flag && num2 < num)
			{
				flag = subRuleSet.Rule(Table, num2).Apply(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, AfterLastGlyph, Parameter, nestingLevel, out NextGlyph);
				num2 += 1;
			}
			return flag;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x000B4809 File Offset: 0x000B2E09
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000B4812 File Offset: 0x000B2E12
		public GlyphChainingSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C27 RID: 3111
		private const int offsetFormat = 0;

		// Token: 0x04000C28 RID: 3112
		private const int offsetCoverage = 2;

		// Token: 0x04000C29 RID: 3113
		private const int offsetSubRuleSetCount = 4;

		// Token: 0x04000C2A RID: 3114
		private const int offsetSubRuleSetArray = 6;

		// Token: 0x04000C2B RID: 3115
		private const int sizeRuleSetOffset = 2;

		// Token: 0x04000C2C RID: 3116
		private int offset;

		// Token: 0x0200015D RID: 349
		private class SubRuleSet
		{
			// Token: 0x060011C1 RID: 4545 RVA: 0x000B481B File Offset: 0x000B2E1B
			public ushort RuleCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x060011C2 RID: 4546 RVA: 0x000B4829 File Offset: 0x000B2E29
			public GlyphChainingSubtable.SubRule Rule(FontTable Table, ushort Index)
			{
				return new GlyphChainingSubtable.SubRule(this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 2)));
			}

			// Token: 0x060011C3 RID: 4547 RVA: 0x000B4849 File Offset: 0x000B2E49
			public SubRuleSet(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C2D RID: 3117
			private const int offsetRuleCount = 0;

			// Token: 0x04000C2E RID: 3118
			private const int offsetRuleArray = 2;

			// Token: 0x04000C2F RID: 3119
			private const int sizeRuleOffset = 2;

			// Token: 0x04000C30 RID: 3120
			private int offset;
		}

		// Token: 0x0200015E RID: 350
		private class SubRule
		{
			// Token: 0x060011C4 RID: 4548 RVA: 0x000B4858 File Offset: 0x000B2E58
			public static ushort GlyphCount(FontTable Table, int Offset)
			{
				return Table.GetUShort(Offset);
			}

			// Token: 0x060011C5 RID: 4549 RVA: 0x000B4858 File Offset: 0x000B2E58
			public static ushort GlyphId(FontTable Table, int Offset)
			{
				return Table.GetUShort(Offset);
			}

			// Token: 0x060011C6 RID: 4550 RVA: 0x000B4861 File Offset: 0x000B2E61
			public ContextualLookupRecords ContextualLookups(FontTable Table, int CurrentOffset)
			{
				return new ContextualLookupRecords(CurrentOffset + 2, Table.GetUShort(CurrentOffset));
			}

			// Token: 0x060011C7 RID: 4551 RVA: 0x000B4874 File Offset: 0x000B2E74
			public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
			{
				bool flag = true;
				NextGlyph = FirstGlyph + 1;
				int num = this.offset;
				int num2 = (int)GlyphChainingSubtable.SubRule.GlyphCount(Table, num);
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
						flag = (GlyphChainingSubtable.SubRule.GlyphId(Table, num) == GlyphInfo.Glyphs[num3]);
						num += 2;
					}
					num4 += 1;
				}
				if (!flag)
				{
					return false;
				}
				int num5 = (int)GlyphChainingSubtable.SubRule.GlyphCount(Table, num);
				num += 2;
				num3 = FirstGlyph;
				ushort num6 = 1;
				while ((int)num6 < num5 && flag)
				{
					num3 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num3 + 1, LookupFlags, 1);
					if (num3 >= AfterLastGlyph)
					{
						flag = false;
					}
					else
					{
						flag = (GlyphChainingSubtable.SubRule.GlyphId(Table, num) == GlyphInfo.Glyphs[num3]);
						num += 2;
					}
					num6 += 1;
				}
				if (!flag)
				{
					return false;
				}
				int afterLastGlyph = num3 + 1;
				int num7 = (int)GlyphChainingSubtable.SubRule.GlyphCount(Table, num);
				num += 2;
				ushort num8 = 0;
				while ((int)num8 < num7 && flag)
				{
					num3 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num3 + 1, LookupFlags, 1);
					if (num3 >= GlyphInfo.Length)
					{
						flag = false;
					}
					else
					{
						flag = (GlyphChainingSubtable.SubRule.GlyphId(Table, num) == GlyphInfo.Glyphs[num3]);
						num += 2;
					}
					num8 += 1;
				}
				if (flag)
				{
					this.ContextualLookups(Table, num).ApplyContextualLookups(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, afterLastGlyph, Parameter, nestingLevel, out NextGlyph);
				}
				return flag;
			}

			// Token: 0x060011C8 RID: 4552 RVA: 0x000B49DA File Offset: 0x000B2FDA
			public SubRule(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C31 RID: 3121
			private const int sizeCount = 2;

			// Token: 0x04000C32 RID: 3122
			private const int sizeGlyphId = 2;

			// Token: 0x04000C33 RID: 3123
			private int offset;
		}
	}
}
