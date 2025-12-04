using System;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.Generic;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200021B RID: 539
	internal sealed class FullTextState
	{
		// Token: 0x06001A86 RID: 6790 RVA: 0x000D6B18 File Offset: 0x000D5118
		internal static FullTextState Create(FormatSettings settings, int cpFirst, int finiteFormatWidth)
		{
			TextStore store = new TextStore(settings, cpFirst, 0, settings.GetFormatWidth(finiteFormatWidth));
			ParaProp pap = settings.Pap;
			TextStore markerStore = null;
			if (pap.FirstLineInParagraph && pap.TextMarkerProperties != null && pap.TextMarkerProperties.TextSource != null)
			{
				markerStore = new TextStore(new FormatSettings(settings.Formatter, pap.TextMarkerProperties.TextSource, new TextRunCacheImp(), pap, null, true, settings.TextFormattingMode, settings.IsSideways), 0, -2147483647, 1073741822);
			}
			return new FullTextState(store, markerStore, settings.IsSideways);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000D6BA1 File Offset: 0x000D51A1
		private FullTextState(TextStore store, TextStore markerStore, bool isSideways)
		{
			this._isSideways = isSideways;
			this._store = store;
			this._markerStore = markerStore;
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001A88 RID: 6792 RVA: 0x000D6BBE File Offset: 0x000D51BE
		// (set) Token: 0x06001A89 RID: 6793 RVA: 0x000D6BC6 File Offset: 0x000D51C6
		internal int CpMeasured
		{
			get
			{
				return this._cpMeasured;
			}
			set
			{
				this._cpMeasured = value;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x000D6BCF File Offset: 0x000D51CF
		internal int LscpHyphenationLookAhead
		{
			get
			{
				return this._lscpHyphenationLookAhead;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x000D6BD7 File Offset: 0x000D51D7
		internal TextFormattingMode TextFormattingMode
		{
			get
			{
				return this.Formatter.TextFormattingMode;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x000D6BE4 File Offset: 0x000D51E4
		internal bool IsSideways
		{
			get
			{
				return this._isSideways;
			}
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000D6BEC File Offset: 0x000D51EC
		internal unsafe void SetTabs(TextFormatterContext context)
		{
			ParaProp pap = this._store.Pap;
			FormatSettings settings = this._store.Settings;
			int incrementalTab = TextFormatterImp.RealToIdeal(pap.DefaultIncrementalTab);
			int num = (pap.Tabs != null) ? pap.Tabs.Count : 0;
			if (this._markerStore != null)
			{
				if (pap.Tabs != null && pap.Tabs.Count > 0)
				{
					num = pap.Tabs.Count + 1;
					LsTbd[] array = new LsTbd[num];
					array[0].ur = settings.TextIndent;
					fixed (LsTbd* ptr = &array[1])
					{
						LsTbd* ptr2 = ptr;
						this.CreateLsTbds(pap, ptr2, num - 1);
						context.SetTabs(incrementalTab, ptr2 - 1, num);
					}
					return;
				}
				LsTbd lsTbd = default(LsTbd);
				lsTbd.ur = settings.TextIndent;
				context.SetTabs(incrementalTab, &lsTbd, 1);
				return;
			}
			else
			{
				if (pap.Tabs != null && pap.Tabs.Count > 0)
				{
					fixed (LsTbd* ptr = &(new LsTbd[num])[0])
					{
						LsTbd* ptr3 = ptr;
						this.CreateLsTbds(pap, ptr3, num);
						context.SetTabs(incrementalTab, ptr3, num);
					}
					return;
				}
				context.SetTabs(incrementalTab, null, 0);
				return;
			}
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000D6D18 File Offset: 0x000D5318
		private unsafe void CreateLsTbds(ParaProp pap, LsTbd* plsTbds, int lsTbdCount)
		{
			for (int i = 0; i < lsTbdCount; i++)
			{
				TextTabProperties textTabProperties = pap.Tabs[i];
				plsTbds[i].lskt = Convert.LsKTabFromTabAlignment(textTabProperties.Alignment);
				plsTbds[i].ur = TextFormatterImp.RealToIdeal(textTabProperties.Location);
				if (textTabProperties.TabLeader != 0)
				{
					plsTbds[i].wchTabLeader = (char)textTabProperties.TabLeader;
					this._statusFlags |= FullTextState.StatusFlags.KeepState;
				}
				plsTbds[i].wchCharTab = (char)textTabProperties.AligningCharacter;
			}
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000D6DBF File Offset: 0x000D53BF
		internal int GetMainTextToMarkerIdealDistance()
		{
			if (this._markerStore != null)
			{
				return Math.Min(0, TextFormatterImp.RealToIdeal(this._markerStore.Pap.TextMarkerProperties.Offset) - this._store.Settings.TextIndent);
			}
			return 0;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000D6DFC File Offset: 0x000D53FC
		internal LSRun CountText(int lscpLim, int cpFirst, out int count)
		{
			LSRun lsrun = null;
			count = 0;
			int num = lscpLim - this._store.CpFirst;
			foreach (object obj in this._store.PlsrunVector)
			{
				Span span = (Span)obj;
				if (num <= 0)
				{
					break;
				}
				Plsrun plsrun = (Plsrun)span.element;
				if (plsrun >= Plsrun.FormatAnchor)
				{
					lsrun = this._store.GetRun(plsrun);
					int length = lsrun.Length;
					if (length > 0)
					{
						if (num < span.length && length == span.length)
						{
							count += num;
							break;
						}
						count += length;
					}
				}
				num -= span.length;
			}
			count = count - cpFirst + this._store.CpFirst;
			return lsrun;
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x000D6EDC File Offset: 0x000D54DC
		internal int GetBreakpointInternalCp(int cp)
		{
			int num = cp - this._store.CpFirst;
			int num2 = this._store.CpFirst;
			int num3 = 0;
			SpanVector plsrunVector = this._store.PlsrunVector;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			LSRun run;
			do
			{
				Span span = plsrunVector[num4];
				Plsrun plsrun = (Plsrun)span.element;
				run = this._store.GetRun(plsrun);
				if (num == num3 && run.Type == Plsrun.Reverse)
				{
					break;
				}
				num5 = span.length;
				num6 = ((plsrun >= Plsrun.FormatAnchor) ? run.Length : 0);
				num2 += num5;
				num3 += num6;
			}
			while (++num4 < plsrunVector.Count && run.Type != Plsrun.ParaBreak && num >= num3);
			if (num3 == num || num5 == num6)
			{
				return num2 - num3 + num;
			}
			Invariant.Assert(num3 - num == num6);
			return num2 - num5;
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x000D6FB0 File Offset: 0x000D55B0
		internal bool FindNextHyphenBreak(int lscpCurrent, int lscchLim, bool isCurrentAtWordStart, ref int lscpHyphen, ref LsHyph lshyph)
		{
			lshyph = default(LsHyph);
			if (this._store.Pap.Hyphenator != null)
			{
				int num;
				int num2;
				LexicalChunk chunk = this.GetChunk(this._store.Pap.Hyphenator, lscpCurrent, lscchLim, isCurrentAtWordStart, out num, out num2);
				this._lscpHyphenationLookAhead = num + num2;
				if (!chunk.IsNoBreak)
				{
					int num3 = chunk.LSCPToCharacterIndex(lscpCurrent - num);
					int num4 = chunk.LSCPToCharacterIndex(lscpCurrent + lscchLim - num);
					if (lscchLim >= 0)
					{
						int nextBreak = chunk.Breaks.GetNextBreak(num3);
						if (nextBreak >= 0 && nextBreak > num3 && nextBreak <= num4)
						{
							lscpHyphen = chunk.CharacterIndexToLSCP(nextBreak - 1) + num;
							return true;
						}
					}
					else
					{
						int previousBreak = chunk.Breaks.GetPreviousBreak(num3);
						if (previousBreak >= 0 && previousBreak <= num3 && previousBreak > num4)
						{
							lscpHyphen = chunk.CharacterIndexToLSCP(previousBreak - 1) + num;
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000D708C File Offset: 0x000D568C
		private LexicalChunk GetChunk(TextLexicalService lexicalService, int lscpCurrent, int lscchLim, bool isCurrentAtWordStart, out int lscpChunk, out int lscchChunk)
		{
			int num = lscpCurrent;
			int num2 = num + lscchLim;
			int cpFirst = this._store.CpFirst;
			if (num > num2)
			{
				num = num2;
				num2 = lscpCurrent;
			}
			LexicalChunk result = default(LexicalChunk);
			CultureInfo cultureInfo;
			int num3;
			SpanVector<int> ichVector;
			char[] array = this._store.CollectRawWord(num, isCurrentAtWordStart, this._isSideways, out lscpChunk, out lscchChunk, out cultureInfo, out num3, out ichVector);
			if (array != null && num3 >= 7 && num2 < lscpChunk + lscchChunk && cultureInfo != null && lexicalService != null && lexicalService.IsCultureSupported(cultureInfo))
			{
				TextLexicalBreaks textLexicalBreaks = lexicalService.AnalyzeText(array, array.Length, cultureInfo);
				if (textLexicalBreaks != null)
				{
					result = new LexicalChunk(textLexicalBreaks, ichVector);
				}
			}
			return result;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x000D711E File Offset: 0x000D571E
		internal TextStore StoreFrom(Plsrun plsrun)
		{
			if (!TextStore.IsMarker(plsrun))
			{
				return this._store;
			}
			return this._markerStore;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000D7135 File Offset: 0x000D5735
		internal TextStore StoreFrom(int lscp)
		{
			if (lscp >= 0)
			{
				return this._store;
			}
			return this._markerStore;
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000D7148 File Offset: 0x000D5748
		// (set) Token: 0x06001A97 RID: 6807 RVA: 0x000D7155 File Offset: 0x000D5755
		internal bool VerticalAdjust
		{
			get
			{
				return (this._statusFlags & FullTextState.StatusFlags.VerticalAdjust) > FullTextState.StatusFlags.None;
			}
			set
			{
				if (value)
				{
					this._statusFlags |= FullTextState.StatusFlags.VerticalAdjust;
					return;
				}
				this._statusFlags &= ~FullTextState.StatusFlags.VerticalAdjust;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000D7178 File Offset: 0x000D5778
		// (set) Token: 0x06001A99 RID: 6809 RVA: 0x000D7185 File Offset: 0x000D5785
		internal bool ForceWrap
		{
			get
			{
				return (this._statusFlags & FullTextState.StatusFlags.ForceWrap) > FullTextState.StatusFlags.None;
			}
			set
			{
				if (value)
				{
					this._statusFlags |= FullTextState.StatusFlags.ForceWrap;
					return;
				}
				this._statusFlags &= ~FullTextState.StatusFlags.ForceWrap;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x000D71A8 File Offset: 0x000D57A8
		internal bool KeepState
		{
			get
			{
				return (this._statusFlags & FullTextState.StatusFlags.KeepState) > FullTextState.StatusFlags.None;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x000D71B6 File Offset: 0x000D57B6
		internal TextStore TextStore
		{
			get
			{
				return this._store;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x000D71BE File Offset: 0x000D57BE
		internal TextStore TextMarkerStore
		{
			get
			{
				return this._markerStore;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000D71C6 File Offset: 0x000D57C6
		internal TextFormatterImp Formatter
		{
			get
			{
				return this._store.Settings.Formatter;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x000D71D8 File Offset: 0x000D57D8
		internal int FormatWidth
		{
			get
			{
				return this._store.FormatWidth;
			}
		}

		// Token: 0x04001010 RID: 4112
		private TextStore _store;

		// Token: 0x04001011 RID: 4113
		private TextStore _markerStore;

		// Token: 0x04001012 RID: 4114
		private FullTextState.StatusFlags _statusFlags;

		// Token: 0x04001013 RID: 4115
		private int _cpMeasured;

		// Token: 0x04001014 RID: 4116
		private int _lscpHyphenationLookAhead;

		// Token: 0x04001015 RID: 4117
		private bool _isSideways;

		// Token: 0x04001016 RID: 4118
		private const int MinCchWordToHyphenate = 7;

		// Token: 0x02000239 RID: 569
		[Flags]
		private enum StatusFlags
		{
			// Token: 0x040010F8 RID: 4344
			None = 0,
			// Token: 0x040010F9 RID: 4345
			VerticalAdjust = 1,
			// Token: 0x040010FA RID: 4346
			ForceWrap = 2,
			// Token: 0x040010FB RID: 4347
			KeepState = 64
		}
	}
}
