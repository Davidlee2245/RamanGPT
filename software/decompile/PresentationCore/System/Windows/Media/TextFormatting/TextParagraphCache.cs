using System;
using System.Collections.Generic;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200021A RID: 538
	[FriendAccessAllowed]
	internal sealed class TextParagraphCache : IDisposable
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x000D68E0 File Offset: 0x000D4EE0
		internal TextParagraphCache(FormatSettings settings, int firstCharIndex, int paragraphWidth)
		{
			Invariant.Assert(settings != null);
			this._finiteFormatWidth = settings.GetFiniteFormatWidth(paragraphWidth);
			this._fullText = FullTextState.Create(settings, firstCharIndex, this._finiteFormatWidth);
			TextFormatterContext textFormatterContext = settings.Formatter.AcquireContext(this._fullText, IntPtr.Zero);
			this._fullText.SetTabs(textFormatterContext);
			IntPtr zero = IntPtr.Zero;
			LsErr lsErr = textFormatterContext.CreateParaBreakingSession(firstCharIndex, this._finiteFormatWidth, IntPtr.Zero, ref zero, ref this._penalizedAsJustified);
			Exception callbackException = textFormatterContext.CallbackException;
			textFormatterContext.Release();
			if (lsErr != LsErr.None)
			{
				GC.SuppressFinalize(this);
				if (callbackException != null)
				{
					throw new InvalidOperationException(SR.Get("CreateParaBreakingSessionFailure", new object[]
					{
						lsErr
					}), callbackException);
				}
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("CreateParaBreakingSessionFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
			this._ploparabreak.Value = zero;
			GC.KeepAlive(textFormatterContext);
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x000D69CC File Offset: 0x000D4FCC
		~TextParagraphCache()
		{
			this.Dispose(false);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x000D69FC File Offset: 0x000D4FFC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x000D6A0B File Offset: 0x000D500B
		internal IList<TextBreakpoint> FormatBreakpoints(int firstCharIndex, TextLineBreak previousLineBreak, IntPtr breakpointRestrictionHandle, double maxLineWidth, out int bestFitIndex)
		{
			return FullTextBreakpoint.CreateMultiple(this, firstCharIndex, this.VerifyMaxLineWidth(maxLineWidth), previousLineBreak, breakpointRestrictionHandle, out bestFitIndex);
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x000D6A20 File Offset: 0x000D5020
		private void Dispose(bool disposing)
		{
			if (this._ploparabreak.Value != IntPtr.Zero)
			{
				UnsafeNativeMethods.LoDisposeParaBreakingSession(this._ploparabreak.Value, !disposing);
				this._ploparabreak.Value = IntPtr.Zero;
				GC.KeepAlive(this);
			}
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x000D6A70 File Offset: 0x000D5070
		private int VerifyMaxLineWidth(double maxLineWidth)
		{
			if (DoubleUtil.IsNaN(maxLineWidth))
			{
				throw new ArgumentOutOfRangeException("maxLineWidth", SR.Get("ParameterValueCannotBeNaN"));
			}
			if (maxLineWidth == 0.0 || double.IsPositiveInfinity(maxLineWidth))
			{
				return 1073741822;
			}
			if (maxLineWidth < 0.0 || maxLineWidth > 3579139.4066666667)
			{
				throw new ArgumentOutOfRangeException("maxLineWidth", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					3579139.4066666667
				}));
			}
			return TextFormatterImp.RealToIdeal(maxLineWidth);
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001A84 RID: 6788 RVA: 0x000D6B07 File Offset: 0x000D5107
		internal FullTextState FullText
		{
			get
			{
				return this._fullText;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x000D6B0F File Offset: 0x000D510F
		internal SecurityCriticalDataForSet<IntPtr> Ploparabreak
		{
			get
			{
				return this._ploparabreak;
			}
		}

		// Token: 0x0400100C RID: 4108
		private FullTextState _fullText;

		// Token: 0x0400100D RID: 4109
		private SecurityCriticalDataForSet<IntPtr> _ploparabreak;

		// Token: 0x0400100E RID: 4110
		private int _finiteFormatWidth;

		// Token: 0x0400100F RID: 4111
		private bool _penalizedAsJustified;
	}
}
