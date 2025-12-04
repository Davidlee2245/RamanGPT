using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000166 RID: 358
	internal struct GlyphContextSubtable
	{
		// Token: 0x06001206 RID: 4614 RVA: 0x000B56A4 File Offset: 0x000B3CA4
		public ushort Format(FontTable Table)
		{
			return Table.GetUShort(this.offset);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x000B56B2 File Offset: 0x000B3CB2
		private CoverageTable Coverage(FontTable Table)
		{
			return new CoverageTable(this.offset + (int)Table.GetUShort(this.offset + 2));
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x000B56CE File Offset: 0x000B3CCE
		private GlyphContextSubtable.SubRuleSet RuleSet(FontTable Table, int Index)
		{
			return new GlyphContextSubtable.SubRuleSet(this.offset + (int)Table.GetUShort(this.offset + 6 + Index * 2));
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x000B56F0 File Offset: 0x000B3CF0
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
			GlyphContextSubtable.SubRuleSet subRuleSet = this.RuleSet(Table, glyphIndex);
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

		// Token: 0x0600120A RID: 4618 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsLookupCovered(FontTable table, uint[] glyphBits, ushort minGlyphId, ushort maxGlyphId)
		{
			return true;
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000B579D File Offset: 0x000B3D9D
		public CoverageTable GetPrimaryCoverage(FontTable table)
		{
			return this.Coverage(table);
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000B57A6 File Offset: 0x000B3DA6
		public GlyphContextSubtable(int Offset)
		{
			this.offset = Offset;
		}

		// Token: 0x04000C65 RID: 3173
		private const int offsetFormat = 0;

		// Token: 0x04000C66 RID: 3174
		private const int offsetCoverage = 2;

		// Token: 0x04000C67 RID: 3175
		private const int offsetSubRuleSetCount = 4;

		// Token: 0x04000C68 RID: 3176
		private const int offsetSubRuleSetArray = 6;

		// Token: 0x04000C69 RID: 3177
		private const int sizeRuleSetOffset = 2;

		// Token: 0x04000C6A RID: 3178
		private int offset;

		// Token: 0x02000167 RID: 359
		private class SubRuleSet
		{
			// Token: 0x0600120D RID: 4621 RVA: 0x000B57AF File Offset: 0x000B3DAF
			public ushort RuleCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x0600120E RID: 4622 RVA: 0x000B57BD File Offset: 0x000B3DBD
			public GlyphContextSubtable.SubRule Rule(FontTable Table, ushort Index)
			{
				return new GlyphContextSubtable.SubRule(this.offset + (int)Table.GetUShort(this.offset + 2 + (int)(Index * 2)));
			}

			// Token: 0x0600120F RID: 4623 RVA: 0x000B57DD File Offset: 0x000B3DDD
			public SubRuleSet(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C6B RID: 3179
			private const int offsetRuleCount = 0;

			// Token: 0x04000C6C RID: 3180
			private const int offsetRuleArray = 2;

			// Token: 0x04000C6D RID: 3181
			private const int sizeRuleOffset = 2;

			// Token: 0x04000C6E RID: 3182
			private int offset;
		}

		// Token: 0x02000168 RID: 360
		private class SubRule
		{
			// Token: 0x06001210 RID: 4624 RVA: 0x000B57EC File Offset: 0x000B3DEC
			public ushort GlyphCount(FontTable Table)
			{
				return Table.GetUShort(this.offset);
			}

			// Token: 0x06001211 RID: 4625 RVA: 0x000B57FA File Offset: 0x000B3DFA
			public ushort SubstCount(FontTable Table)
			{
				return Table.GetUShort(this.offset + 2);
			}

			// Token: 0x06001212 RID: 4626 RVA: 0x000B580A File Offset: 0x000B3E0A
			public ushort GlyphId(FontTable Table, int Index)
			{
				return Table.GetUShort(this.offset + 4 + (Index - 1) * 2);
			}

			// Token: 0x06001213 RID: 4627 RVA: 0x000B5820 File Offset: 0x000B3E20
			public ContextualLookupRecords ContextualLookups(FontTable Table)
			{
				return new ContextualLookupRecords(this.offset + 4 + (int)((this.GlyphCount(Table) - 1) * 2), this.SubstCount(Table));
			}

			// Token: 0x06001214 RID: 4628 RVA: 0x000B5844 File Offset: 0x000B3E44
			public unsafe bool Apply(IOpenTypeFont Font, OpenTypeTags TableTag, FontTable Table, LayoutMetrics Metrics, int CharCount, UshortList Charmap, GlyphInfoList GlyphInfo, int* Advances, LayoutOffset* Offsets, ushort LookupFlags, int FirstGlyph, int AfterLastGlyph, uint Parameter, int nestingLevel, out int NextGlyph)
			{
				bool flag = true;
				NextGlyph = FirstGlyph + 1;
				int num = (int)this.GlyphCount(Table);
				int num2 = FirstGlyph;
				ushort num3 = 1;
				while ((int)num3 < num && flag)
				{
					num2 = LayoutEngine.GetNextGlyphInLookup(Font, GlyphInfo, num2 + 1, LookupFlags, 1);
					flag = (num2 < AfterLastGlyph && this.GlyphId(Table, (int)num3) == GlyphInfo.Glyphs[num2]);
					num3 += 1;
				}
				if (flag)
				{
					this.ContextualLookups(Table).ApplyContextualLookups(Font, TableTag, Table, Metrics, CharCount, Charmap, GlyphInfo, Advances, Offsets, LookupFlags, FirstGlyph, num2 + 1, Parameter, nestingLevel, out NextGlyph);
				}
				return flag;
			}

			// Token: 0x06001215 RID: 4629 RVA: 0x000B58D6 File Offset: 0x000B3ED6
			public SubRule(int Offset)
			{
				this.offset = Offset;
			}

			// Token: 0x04000C6F RID: 3183
			private const int offsetGlyphCount = 0;

			// Token: 0x04000C70 RID: 3184
			private const int offsetSubstCount = 2;

			// Token: 0x04000C71 RID: 3185
			private const int offsetInput = 4;

			// Token: 0x04000C72 RID: 3186
			private const int sizeCount = 2;

			// Token: 0x04000C73 RID: 3187
			private const int sizeGlyphId = 2;

			// Token: 0x04000C74 RID: 3188
			private int offset;
		}
	}
}
