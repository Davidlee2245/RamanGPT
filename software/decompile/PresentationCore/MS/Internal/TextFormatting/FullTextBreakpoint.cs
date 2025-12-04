using System;
using System.Collections.Generic;
using System.Windows.Media.TextFormatting;
using MS.Internal.PresentationCore;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000218 RID: 536
	internal sealed class FullTextBreakpoint : TextBreakpoint
	{
		// Token: 0x06001A58 RID: 6744 RVA: 0x000D64CC File Offset: 0x000D4ACC
		internal static IList<TextBreakpoint> CreateMultiple(TextParagraphCache paragraphCache, int firstCharIndex, int maxLineWidth, TextLineBreak previousLineBreak, IntPtr penaltyRestriction, out int bestFitIndex)
		{
			Invariant.Assert(paragraphCache != null);
			FullTextState fullText = paragraphCache.FullText;
			Invariant.Assert(fullText != null);
			FormatSettings settings = fullText.TextStore.Settings;
			Invariant.Assert(settings != null);
			settings.UpdateSettingsForCurrentLine(maxLineWidth, previousLineBreak, firstCharIndex == fullText.TextStore.CpFirst);
			Invariant.Assert(settings.Formatter != null);
			TextFormatterContext textFormatterContext = settings.Formatter.AcquireContext(fullText, IntPtr.Zero);
			IntPtr previousLineBreakRecord = IntPtr.Zero;
			if (settings.PreviousLineBreak != null)
			{
				previousLineBreakRecord = settings.PreviousLineBreak.BreakRecord.Value;
			}
			fullText.SetTabs(textFormatterContext);
			LsBreaks lsBreaks = default(LsBreaks);
			LsErr lsErr = textFormatterContext.CreateBreaks(fullText.GetBreakpointInternalCp(firstCharIndex), previousLineBreakRecord, paragraphCache.Ploparabreak.Value, penaltyRestriction, ref lsBreaks, out bestFitIndex);
			Exception callbackException = textFormatterContext.CallbackException;
			textFormatterContext.Release();
			if (lsErr != LsErr.None)
			{
				if (callbackException != null)
				{
					throw callbackException;
				}
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("CreateBreaksFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
			GC.KeepAlive(textFormatterContext);
			TextBreakpoint[] array = new TextBreakpoint[lsBreaks.cBreaks];
			for (int i = 0; i < lsBreaks.cBreaks; i++)
			{
				array[i] = new FullTextBreakpoint(fullText, firstCharIndex, maxLineWidth, ref lsBreaks, i);
			}
			return array;
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000D660C File Offset: 0x000D4C0C
		private unsafe FullTextBreakpoint(FullTextState fullText, int firstCharIndex, int maxLineWidth, ref LsBreaks lsbreaks, int breakIndex) : this()
		{
			LsLineWidths lsLineWidths = default(LsLineWidths);
			lsLineWidths.upLimLine = maxLineWidth;
			lsLineWidths.upStartMainText = fullText.TextStore.Settings.TextIndent;
			lsLineWidths.upStartMarker = lsLineWidths.upStartMainText;
			lsLineWidths.upStartTrailing = lsLineWidths.upLimLine;
			lsLineWidths.upMinStartTrailing = lsLineWidths.upStartTrailing;
			this._metrics.Compute(fullText, firstCharIndex, maxLineWidth, null, ref lsLineWidths, lsbreaks.plslinfoArray + breakIndex);
			this._ploline = new SecurityCriticalDataForSet<IntPtr>(lsbreaks.pplolineArray[(IntPtr)breakIndex * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)]);
			this._penaltyResource = new SecurityCriticalDataForSet<IntPtr>(lsbreaks.plinepenaltyArray[(IntPtr)breakIndex * (IntPtr)sizeof(IntPtr) / (IntPtr)sizeof(IntPtr)]);
			if (lsbreaks.plslinfoArray[breakIndex].fForcedBreak != 0)
			{
				this._isLineTruncated = true;
			}
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x000D66ED File Offset: 0x000D4CED
		private FullTextBreakpoint()
		{
			this._metrics = default(TextMetrics);
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x000D6704 File Offset: 0x000D4D04
		~FullTextBreakpoint()
		{
			this.Dispose(false);
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x000D6734 File Offset: 0x000D4D34
		protected override void Dispose(bool disposing)
		{
			if (this._ploline.Value != IntPtr.Zero)
			{
				UnsafeNativeMethods.LoDisposeLine(this._ploline.Value, !disposing);
				this._ploline.Value = IntPtr.Zero;
				this._penaltyResource.Value = IntPtr.Zero;
				this._isDisposed = true;
				GC.KeepAlive(this);
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000D679A File Offset: 0x000D4D9A
		public override TextLineBreak GetTextLineBreak()
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException(SR.Get("TextBreakpointHasBeenDisposed"));
			}
			return this._metrics.GetTextLineBreak(this._ploline.Value);
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x000D67CC File Offset: 0x000D4DCC
		internal override SecurityCriticalDataForSet<IntPtr> GetTextPenaltyResource()
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException(SR.Get("TextBreakpointHasBeenDisposed"));
			}
			LsErr lsErr = UnsafeNativeMethods.LoRelievePenaltyResource(this._ploline.Value);
			if (lsErr != LsErr.None)
			{
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("RelievePenaltyResourceFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
			return this._penaltyResource;
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x000D682A File Offset: 0x000D4E2A
		public override bool IsTruncated
		{
			get
			{
				return this._isLineTruncated;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001A60 RID: 6752 RVA: 0x000D6832 File Offset: 0x000D4E32
		public override int Length
		{
			get
			{
				return this._metrics.Length;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x000D683F File Offset: 0x000D4E3F
		public override int DependentLength
		{
			get
			{
				return this._metrics.DependentLength;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x000D684C File Offset: 0x000D4E4C
		public override int NewlineLength
		{
			get
			{
				return this._metrics.NewlineLength;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x000D6859 File Offset: 0x000D4E59
		public override double Start
		{
			get
			{
				return this._metrics.Start;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001A64 RID: 6756 RVA: 0x000D6866 File Offset: 0x000D4E66
		public override double Width
		{
			get
			{
				return this._metrics.Width;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x000D6873 File Offset: 0x000D4E73
		public override double WidthIncludingTrailingWhitespace
		{
			get
			{
				return this._metrics.WidthIncludingTrailingWhitespace;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x000D6880 File Offset: 0x000D4E80
		public override double Height
		{
			get
			{
				return this._metrics.Height;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x000D688D File Offset: 0x000D4E8D
		public override double TextHeight
		{
			get
			{
				return this._metrics.TextHeight;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x000D689A File Offset: 0x000D4E9A
		public override double Baseline
		{
			get
			{
				return this._metrics.Baseline;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x000D68A7 File Offset: 0x000D4EA7
		public override double TextBaseline
		{
			get
			{
				return this._metrics.TextBaseline;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x000D68B4 File Offset: 0x000D4EB4
		public override double MarkerBaseline
		{
			get
			{
				return this._metrics.MarkerBaseline;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x000D68C1 File Offset: 0x000D4EC1
		public override double MarkerHeight
		{
			get
			{
				return this._metrics.MarkerHeight;
			}
		}

		// Token: 0x04001007 RID: 4103
		private TextMetrics _metrics;

		// Token: 0x04001008 RID: 4104
		private SecurityCriticalDataForSet<IntPtr> _ploline;

		// Token: 0x04001009 RID: 4105
		private SecurityCriticalDataForSet<IntPtr> _penaltyResource;

		// Token: 0x0400100A RID: 4106
		private bool _isDisposed;

		// Token: 0x0400100B RID: 4107
		private bool _isLineTruncated;
	}
}
