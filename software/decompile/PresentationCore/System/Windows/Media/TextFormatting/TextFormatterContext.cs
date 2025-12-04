using System;
using System.Collections.Generic;
using System.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200021C RID: 540
	[FriendAccessAllowed]
	internal class TextFormatterContext
	{
		// Token: 0x06001A9F RID: 6815 RVA: 0x000D71E5 File Offset: 0x000D57E5
		public TextFormatterContext()
		{
			this._ploc = new SecurityCriticalDataForSet<IntPtr>(IntPtr.Zero);
			this.Init();
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x000D7204 File Offset: 0x000D5804
		private void Init()
		{
			if (this._ploc.Value == IntPtr.Zero)
			{
				LsContextInfo lsContextInfo = default(LsContextInfo);
				LscbkRedefined lscbkRedefined = default(LscbkRedefined);
				this._callbacks = new LineServicesCallbacks();
				this._callbacks.PopulateContextInfo(ref lsContextInfo, ref lscbkRedefined);
				lsContextInfo.version = 4U;
				lsContextInfo.pols = IntPtr.Zero;
				lsContextInfo.cEstimatedCharsPerLine = 100;
				lsContextInfo.fDontReleaseRuns = 1;
				lsContextInfo.cJustPriorityLim = 3;
				lsContextInfo.wchNull = '\0';
				lsContextInfo.wchUndef = '\u0001';
				lsContextInfo.wchTab = '\t';
				lsContextInfo.wchPosTab = lsContextInfo.wchUndef;
				lsContextInfo.wchEndPara1 = '\u2029';
				lsContextInfo.wchEndPara2 = lsContextInfo.wchUndef;
				lsContextInfo.wchSpace = ' ';
				lsContextInfo.wchHyphen = TextAnalyzer.CharHyphen;
				lsContextInfo.wchNonReqHyphen = '­';
				lsContextInfo.wchNonBreakHyphen = '‑';
				lsContextInfo.wchEnDash = '–';
				lsContextInfo.wchEmDash = '—';
				lsContextInfo.wchEnSpace = '\u2002';
				lsContextInfo.wchEmSpace = '\u2003';
				lsContextInfo.wchNarrowSpace = '\u2009';
				lsContextInfo.wchJoiner = '‍';
				lsContextInfo.wchNonJoiner = '‌';
				lsContextInfo.wchVisiNull = '⁐';
				lsContextInfo.wchVisiAltEndPara = '⁑';
				lsContextInfo.wchVisiEndLineInPara = '⁒';
				lsContextInfo.wchVisiEndPara = '⁓';
				lsContextInfo.wchVisiSpace = '⁔';
				lsContextInfo.wchVisiNonBreakSpace = '⁕';
				lsContextInfo.wchVisiNonBreakHyphen = '⁖';
				lsContextInfo.wchVisiNonReqHyphen = '⁗';
				lsContextInfo.wchVisiTab = '⁘';
				lsContextInfo.wchVisiPosTab = lsContextInfo.wchUndef;
				lsContextInfo.wchVisiEmSpace = '⁙';
				lsContextInfo.wchVisiEnSpace = '⁚';
				lsContextInfo.wchVisiNarrowSpace = '⁛';
				lsContextInfo.wchVisiOptBreak = '⁜';
				lsContextInfo.wchVisiNoBreak = '⁝';
				lsContextInfo.wchVisiFESpace = '⁞';
				lsContextInfo.wchFESpace = '\u3000';
				lsContextInfo.wchEscAnmRun = '\u2029';
				lsContextInfo.wchAltEndPara = lsContextInfo.wchUndef;
				lsContextInfo.wchEndLineInPara = '\u2028';
				lsContextInfo.wchSectionBreak = lsContextInfo.wchUndef;
				lsContextInfo.wchNonBreakSpace = '\u00a0';
				lsContextInfo.wchNoBreak = lsContextInfo.wchUndef;
				lsContextInfo.wchColumnBreak = lsContextInfo.wchUndef;
				lsContextInfo.wchPageBreak = lsContextInfo.wchUndef;
				lsContextInfo.wchOptBreak = lsContextInfo.wchUndef;
				lsContextInfo.wchToReplace = lsContextInfo.wchUndef;
				lsContextInfo.wchReplace = lsContextInfo.wchUndef;
				IntPtr zero = IntPtr.Zero;
				IntPtr zero2 = IntPtr.Zero;
				LsErr lsErr = UnsafeNativeMethods.LoCreateContext(ref lsContextInfo, ref lscbkRedefined, out zero);
				if (lsErr != LsErr.None)
				{
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("CreateContextFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
				if (TextFormatterContext._specialCharacters == null)
				{
					TextFormatterContext.SetSpecialCharacters(ref lsContextInfo);
				}
				this._ploc.Value = zero;
				GC.KeepAlive(lsContextInfo);
				LsDevRes lsDevRes;
				lsDevRes.dxpInch = (lsDevRes.dxrInch = 1440U);
				lsDevRes.dypInch = (lsDevRes.dyrInch = 1440U);
				this.SetDoc(true, true, ref lsDevRes);
				this.SetBreaking(BreakStrategies.BreakCJK);
			}
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x000D753D File Offset: 0x000D5B3D
		internal TextPenaltyModule GetTextPenaltyModule()
		{
			Invariant.Assert(this._ploc.Value != IntPtr.Zero);
			return new TextPenaltyModule(this._ploc);
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000D7564 File Offset: 0x000D5B64
		internal void Release()
		{
			this.CallbackException = null;
			this.Owner = null;
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x000D7574 File Offset: 0x000D5B74
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x000D7581 File Offset: 0x000D5B81
		internal object Owner
		{
			get
			{
				return this._callbacks.Owner;
			}
			set
			{
				this._callbacks.Owner = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x000D758F File Offset: 0x000D5B8F
		// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x000D759C File Offset: 0x000D5B9C
		internal Exception CallbackException
		{
			get
			{
				return this._callbacks.Exception;
			}
			set
			{
				this._callbacks.Exception = value;
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000D75AA File Offset: 0x000D5BAA
		internal void EmptyBoundingBox()
		{
			this._callbacks.EmptyBoundingBox();
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x000D75B7 File Offset: 0x000D5BB7
		internal Rect BoundingBox
		{
			get
			{
				return this._callbacks.BoundingBox;
			}
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x000D75C4 File Offset: 0x000D5BC4
		internal void ClearIndexedGlyphRuns()
		{
			this._callbacks.ClearIndexedGlyphRuns();
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x000D75D1 File Offset: 0x000D5BD1
		internal ICollection<IndexedGlyphRun> IndexedGlyphRuns
		{
			get
			{
				return this._callbacks.IndexedGlyphRuns;
			}
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000D75DE File Offset: 0x000D5BDE
		internal void Destroy()
		{
			if (this._ploc.Value != IntPtr.Zero)
			{
				UnsafeNativeMethods.LoDestroyContext(this._ploc.Value);
				this._ploc.Value = IntPtr.Zero;
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000D7618 File Offset: 0x000D5C18
		internal void SetBreaking(BreakStrategies breaking)
		{
			if (this._state == TextFormatterContext.State.Uninitialized || breaking != this._breaking)
			{
				Invariant.Assert(this._ploc.Value != IntPtr.Zero);
				LsErr lsErr = UnsafeNativeMethods.LoSetBreaking(this._ploc.Value, (int)breaking);
				if (lsErr != LsErr.None)
				{
					TextFormatterContext.ThrowExceptionFromLsError(SR.Get("SetBreakingFailure", new object[]
					{
						lsErr
					}), lsErr);
				}
				this._breaking = breaking;
			}
			this._state = TextFormatterContext.State.Initialized;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000D7694 File Offset: 0x000D5C94
		internal LsErr CreateLine(int cpFirst, int lineLength, int maxWidth, LineFlags lineFlags, IntPtr previousLineBreakRecord, out IntPtr ploline, out LsLInfo plslineInfo, out int maxDepth, out LsLineWidths lineWidths)
		{
			Invariant.Assert(this._ploc.Value != IntPtr.Zero);
			return UnsafeNativeMethods.LoCreateLine(this._ploc.Value, cpFirst, lineLength, maxWidth, (uint)lineFlags, previousLineBreakRecord, out plslineInfo, out ploline, out maxDepth, out lineWidths);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000D76DA File Offset: 0x000D5CDA
		internal LsErr CreateBreaks(int cpFirst, IntPtr previousLineBreakRecord, IntPtr ploparabreak, IntPtr ptslinevariantRestriction, ref LsBreaks lsbreaks, out int bestFitIndex)
		{
			Invariant.Assert(this._ploc.Value != IntPtr.Zero);
			return UnsafeNativeMethods.LoCreateBreaks(this._ploc.Value, cpFirst, previousLineBreakRecord, ploparabreak, ptslinevariantRestriction, ref lsbreaks, out bestFitIndex);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000D770F File Offset: 0x000D5D0F
		internal LsErr CreateParaBreakingSession(int cpFirst, int maxWidth, IntPtr previousLineBreakRecord, ref IntPtr ploparabreak, ref bool penalizedAsJustified)
		{
			Invariant.Assert(this._ploc.Value != IntPtr.Zero);
			return UnsafeNativeMethods.LoCreateParaBreakingSession(this._ploc.Value, cpFirst, maxWidth, previousLineBreakRecord, ref ploparabreak, ref penalizedAsJustified);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000D7744 File Offset: 0x000D5D44
		internal void SetDoc(bool isDisplay, bool isReferencePresentationEqual, ref LsDevRes deviceInfo)
		{
			Invariant.Assert(this._ploc.Value != IntPtr.Zero);
			LsErr lsErr = UnsafeNativeMethods.LoSetDoc(this._ploc.Value, isDisplay ? 1 : 0, isReferencePresentationEqual ? 1 : 0, ref deviceInfo);
			if (lsErr != LsErr.None)
			{
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("SetDocFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000D77B0 File Offset: 0x000D5DB0
		internal unsafe void SetTabs(int incrementalTab, LsTbd* tabStops, int tabStopCount)
		{
			Invariant.Assert(this._ploc.Value != IntPtr.Zero);
			LsErr lsErr = UnsafeNativeMethods.LoSetTabs(this._ploc.Value, incrementalTab, tabStopCount, tabStops);
			if (lsErr != LsErr.None)
			{
				TextFormatterContext.ThrowExceptionFromLsError(SR.Get("SetTabsFailure", new object[]
				{
					lsErr
				}), lsErr);
			}
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000D780D File Offset: 0x000D5E0D
		internal static void ThrowExceptionFromLsError(string message, LsErr lserr)
		{
			if (lserr == LsErr.OutOfMemory)
			{
				throw new OutOfMemoryException(message);
			}
			throw new Exception(message);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000D7821 File Offset: 0x000D5E21
		internal static bool IsSpecialCharacter(char c)
		{
			return TextFormatterContext._specialCharacters.ContainsKey(c);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000D7830 File Offset: 0x000D5E30
		private static void SetSpecialCharacters(ref LsContextInfo contextInfo)
		{
			Dictionary<char, bool> dictionary = new Dictionary<char, bool>();
			dictionary[contextInfo.wchHyphen] = true;
			dictionary[contextInfo.wchTab] = true;
			dictionary[contextInfo.wchPosTab] = true;
			dictionary[contextInfo.wchEndPara1] = true;
			dictionary[contextInfo.wchEndPara2] = true;
			dictionary[contextInfo.wchAltEndPara] = true;
			dictionary[contextInfo.wchEndLineInPara] = true;
			dictionary[contextInfo.wchColumnBreak] = true;
			dictionary[contextInfo.wchSectionBreak] = true;
			dictionary[contextInfo.wchPageBreak] = true;
			dictionary[contextInfo.wchNonBreakSpace] = true;
			dictionary[contextInfo.wchNonBreakHyphen] = true;
			dictionary[contextInfo.wchNonReqHyphen] = true;
			dictionary[contextInfo.wchEmDash] = true;
			dictionary[contextInfo.wchEnDash] = true;
			dictionary[contextInfo.wchEmSpace] = true;
			dictionary[contextInfo.wchEnSpace] = true;
			dictionary[contextInfo.wchNarrowSpace] = true;
			dictionary[contextInfo.wchOptBreak] = true;
			dictionary[contextInfo.wchNoBreak] = true;
			dictionary[contextInfo.wchFESpace] = true;
			dictionary[contextInfo.wchJoiner] = true;
			dictionary[contextInfo.wchNonJoiner] = true;
			dictionary[contextInfo.wchToReplace] = true;
			dictionary[contextInfo.wchReplace] = true;
			dictionary[contextInfo.wchVisiNull] = true;
			dictionary[contextInfo.wchVisiAltEndPara] = true;
			dictionary[contextInfo.wchVisiEndLineInPara] = true;
			dictionary[contextInfo.wchVisiEndPara] = true;
			dictionary[contextInfo.wchVisiSpace] = true;
			dictionary[contextInfo.wchVisiNonBreakSpace] = true;
			dictionary[contextInfo.wchVisiNonBreakHyphen] = true;
			dictionary[contextInfo.wchVisiNonReqHyphen] = true;
			dictionary[contextInfo.wchVisiTab] = true;
			dictionary[contextInfo.wchVisiPosTab] = true;
			dictionary[contextInfo.wchVisiEmSpace] = true;
			dictionary[contextInfo.wchVisiEnSpace] = true;
			dictionary[contextInfo.wchVisiNarrowSpace] = true;
			dictionary[contextInfo.wchVisiOptBreak] = true;
			dictionary[contextInfo.wchVisiNoBreak] = true;
			dictionary[contextInfo.wchVisiFESpace] = true;
			dictionary[contextInfo.wchEscAnmRun] = true;
			dictionary[contextInfo.wchPad] = true;
			dictionary.Remove(contextInfo.wchUndef);
			Interlocked.CompareExchange<Dictionary<char, bool>>(ref TextFormatterContext._specialCharacters, dictionary, null);
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x000D7A8C File Offset: 0x000D608C
		internal SecurityCriticalDataForSet<IntPtr> Ploc
		{
			get
			{
				return this._ploc;
			}
		}

		// Token: 0x04001017 RID: 4119
		private SecurityCriticalDataForSet<IntPtr> _ploc;

		// Token: 0x04001018 RID: 4120
		private LineServicesCallbacks _callbacks;

		// Token: 0x04001019 RID: 4121
		private TextFormatterContext.State _state;

		// Token: 0x0400101A RID: 4122
		private BreakStrategies _breaking;

		// Token: 0x0400101B RID: 4123
		private static Dictionary<char, bool> _specialCharacters;

		// Token: 0x0400101C RID: 4124
		private const uint TwipsPerInch = 1440U;

		// Token: 0x02000854 RID: 2132
		private enum State : byte
		{
			// Token: 0x04002F2E RID: 12078
			Uninitialized,
			// Token: 0x04002F2F RID: 12079
			Initialized
		}
	}
}
