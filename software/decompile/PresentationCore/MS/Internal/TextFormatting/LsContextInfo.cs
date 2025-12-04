using System;
using System.Runtime.InteropServices;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200027F RID: 639
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct LsContextInfo
	{
		// Token: 0x040011EA RID: 4586
		public uint version;

		// Token: 0x040011EB RID: 4587
		public int cInstalledHandlers;

		// Token: 0x040011EC RID: 4588
		public IntPtr plsimethods;

		// Token: 0x040011ED RID: 4589
		public int cEstimatedCharsPerLine;

		// Token: 0x040011EE RID: 4590
		public int cJustPriorityLim;

		// Token: 0x040011EF RID: 4591
		public char wchUndef;

		// Token: 0x040011F0 RID: 4592
		public char wchNull;

		// Token: 0x040011F1 RID: 4593
		public char wchSpace;

		// Token: 0x040011F2 RID: 4594
		public char wchHyphen;

		// Token: 0x040011F3 RID: 4595
		public char wchTab;

		// Token: 0x040011F4 RID: 4596
		public char wchPosTab;

		// Token: 0x040011F5 RID: 4597
		public char wchEndPara1;

		// Token: 0x040011F6 RID: 4598
		public char wchEndPara2;

		// Token: 0x040011F7 RID: 4599
		public char wchAltEndPara;

		// Token: 0x040011F8 RID: 4600
		public char wchEndLineInPara;

		// Token: 0x040011F9 RID: 4601
		public char wchColumnBreak;

		// Token: 0x040011FA RID: 4602
		public char wchSectionBreak;

		// Token: 0x040011FB RID: 4603
		public char wchPageBreak;

		// Token: 0x040011FC RID: 4604
		public char wchNonBreakSpace;

		// Token: 0x040011FD RID: 4605
		public char wchNonBreakHyphen;

		// Token: 0x040011FE RID: 4606
		public char wchNonReqHyphen;

		// Token: 0x040011FF RID: 4607
		public char wchEmDash;

		// Token: 0x04001200 RID: 4608
		public char wchEnDash;

		// Token: 0x04001201 RID: 4609
		public char wchEmSpace;

		// Token: 0x04001202 RID: 4610
		public char wchEnSpace;

		// Token: 0x04001203 RID: 4611
		public char wchNarrowSpace;

		// Token: 0x04001204 RID: 4612
		public char wchOptBreak;

		// Token: 0x04001205 RID: 4613
		public char wchNoBreak;

		// Token: 0x04001206 RID: 4614
		public char wchFESpace;

		// Token: 0x04001207 RID: 4615
		public char wchJoiner;

		// Token: 0x04001208 RID: 4616
		public char wchNonJoiner;

		// Token: 0x04001209 RID: 4617
		public char wchToReplace;

		// Token: 0x0400120A RID: 4618
		public char wchReplace;

		// Token: 0x0400120B RID: 4619
		public char wchVisiNull;

		// Token: 0x0400120C RID: 4620
		public char wchVisiAltEndPara;

		// Token: 0x0400120D RID: 4621
		public char wchVisiEndLineInPara;

		// Token: 0x0400120E RID: 4622
		public char wchVisiEndPara;

		// Token: 0x0400120F RID: 4623
		public char wchVisiSpace;

		// Token: 0x04001210 RID: 4624
		public char wchVisiNonBreakSpace;

		// Token: 0x04001211 RID: 4625
		public char wchVisiNonBreakHyphen;

		// Token: 0x04001212 RID: 4626
		public char wchVisiNonReqHyphen;

		// Token: 0x04001213 RID: 4627
		public char wchVisiTab;

		// Token: 0x04001214 RID: 4628
		public char wchVisiPosTab;

		// Token: 0x04001215 RID: 4629
		public char wchVisiEmSpace;

		// Token: 0x04001216 RID: 4630
		public char wchVisiEnSpace;

		// Token: 0x04001217 RID: 4631
		public char wchVisiNarrowSpace;

		// Token: 0x04001218 RID: 4632
		public char wchVisiOptBreak;

		// Token: 0x04001219 RID: 4633
		public char wchVisiNoBreak;

		// Token: 0x0400121A RID: 4634
		public char wchVisiFESpace;

		// Token: 0x0400121B RID: 4635
		public char wchEscAnmRun;

		// Token: 0x0400121C RID: 4636
		public char wchPad;

		// Token: 0x0400121D RID: 4637
		public IntPtr pols;

		// Token: 0x0400121E RID: 4638
		public IntPtr pfnNewPtr;

		// Token: 0x0400121F RID: 4639
		public IntPtr pfnDisposePtr;

		// Token: 0x04001220 RID: 4640
		public IntPtr pfnReallocPtr;

		// Token: 0x04001221 RID: 4641
		public IntPtr pfnFetchRun;

		// Token: 0x04001222 RID: 4642
		public GetAutoNumberInfo pfnGetAutoNumberInfo;

		// Token: 0x04001223 RID: 4643
		public IntPtr pfnGetNumericSeparators;

		// Token: 0x04001224 RID: 4644
		public IntPtr pfnCheckForDigit;

		// Token: 0x04001225 RID: 4645
		public FetchPap pfnFetchPap;

		// Token: 0x04001226 RID: 4646
		public FetchLineProps pfnFetchLineProps;

		// Token: 0x04001227 RID: 4647
		public IntPtr pfnFetchTabs;

		// Token: 0x04001228 RID: 4648
		public IntPtr pfnReleaseTabsBuffer;

		// Token: 0x04001229 RID: 4649
		public IntPtr pfnGetBreakThroughTab;

		// Token: 0x0400122A RID: 4650
		public IntPtr pfnGetPosTabProps;

		// Token: 0x0400122B RID: 4651
		public IntPtr pfnFGetLastLineJustification;

		// Token: 0x0400122C RID: 4652
		public IntPtr pfnCheckParaBoundaries;

		// Token: 0x0400122D RID: 4653
		public GetRunCharWidths pfnGetRunCharWidths;

		// Token: 0x0400122E RID: 4654
		public IntPtr pfnCheckRunKernability;

		// Token: 0x0400122F RID: 4655
		public IntPtr pfnGetRunCharKerning;

		// Token: 0x04001230 RID: 4656
		public GetRunTextMetrics pfnGetRunTextMetrics;

		// Token: 0x04001231 RID: 4657
		public GetRunUnderlineInfo pfnGetRunUnderlineInfo;

		// Token: 0x04001232 RID: 4658
		public GetRunStrikethroughInfo pfnGetRunStrikethroughInfo;

		// Token: 0x04001233 RID: 4659
		public IntPtr pfnGetBorderInfo;

		// Token: 0x04001234 RID: 4660
		public IntPtr pfnReleaseRun;

		// Token: 0x04001235 RID: 4661
		public IntPtr pfnReleaseRunBuffer;

		// Token: 0x04001236 RID: 4662
		public Hyphenate pfnHyphenate;

		// Token: 0x04001237 RID: 4663
		public GetPrevHyphenOpp pfnGetPrevHyphenOpp;

		// Token: 0x04001238 RID: 4664
		public GetNextHyphenOpp pfnGetNextHyphenOpp;

		// Token: 0x04001239 RID: 4665
		public IntPtr pfnGetHyphenInfo;

		// Token: 0x0400123A RID: 4666
		public DrawUnderline pfnDrawUnderline;

		// Token: 0x0400123B RID: 4667
		public DrawStrikethrough pfnDrawStrikethrough;

		// Token: 0x0400123C RID: 4668
		public IntPtr pfnDrawBorder;

		// Token: 0x0400123D RID: 4669
		public IntPtr pfnFInterruptUnderline;

		// Token: 0x0400123E RID: 4670
		public IntPtr pfnFInterruptShade;

		// Token: 0x0400123F RID: 4671
		public IntPtr pfnFInterruptBorder;

		// Token: 0x04001240 RID: 4672
		public IntPtr pfnShadeRectangle;

		// Token: 0x04001241 RID: 4673
		public DrawTextRun pfnDrawTextRun;

		// Token: 0x04001242 RID: 4674
		public IntPtr pfnDrawSplatLine;

		// Token: 0x04001243 RID: 4675
		public FInterruptShaping pfnFInterruptShaping;

		// Token: 0x04001244 RID: 4676
		public IntPtr pfnGetGlyphs;

		// Token: 0x04001245 RID: 4677
		public GetGlyphPositions pfnGetGlyphPositions;

		// Token: 0x04001246 RID: 4678
		public DrawGlyphs pfnDrawGlyphs;

		// Token: 0x04001247 RID: 4679
		public IntPtr pfnReleaseGlyphBuffers;

		// Token: 0x04001248 RID: 4680
		public IntPtr pfnGetGlyphExpansionInfo;

		// Token: 0x04001249 RID: 4681
		public IntPtr pfnGetGlyphExpansionInkInfo;

		// Token: 0x0400124A RID: 4682
		public IntPtr pfnGetGlyphRunInk;

		// Token: 0x0400124B RID: 4683
		public IntPtr pfnGetEms;

		// Token: 0x0400124C RID: 4684
		public IntPtr pfnPunctStartLine;

		// Token: 0x0400124D RID: 4685
		public IntPtr pfnModWidthOnRun;

		// Token: 0x0400124E RID: 4686
		public IntPtr pfnModWidthSpace;

		// Token: 0x0400124F RID: 4687
		public IntPtr pfnCompOnRun;

		// Token: 0x04001250 RID: 4688
		public IntPtr pfnCompWidthSpace;

		// Token: 0x04001251 RID: 4689
		public IntPtr pfnExpOnRun;

		// Token: 0x04001252 RID: 4690
		public IntPtr pfnExpWidthSpace;

		// Token: 0x04001253 RID: 4691
		public IntPtr pfnGetModWidthClasses;

		// Token: 0x04001254 RID: 4692
		public IntPtr pfnGetBreakingClasses;

		// Token: 0x04001255 RID: 4693
		public IntPtr pfnFTruncateBefore;

		// Token: 0x04001256 RID: 4694
		public IntPtr pfnCanBreakBeforeChar;

		// Token: 0x04001257 RID: 4695
		public IntPtr pfnCanBreakAfterChar;

		// Token: 0x04001258 RID: 4696
		public IntPtr pfnFHangingPunct;

		// Token: 0x04001259 RID: 4697
		public IntPtr pfnGetSnapGrid;

		// Token: 0x0400125A RID: 4698
		public IntPtr pfnDrawEffects;

		// Token: 0x0400125B RID: 4699
		public IntPtr pfnFCancelHangingPunct;

		// Token: 0x0400125C RID: 4700
		public IntPtr pfnModifyCompAtLastChar;

		// Token: 0x0400125D RID: 4701
		public GetDurMaxExpandRagged pfnGetDurMaxExpandRagged;

		// Token: 0x0400125E RID: 4702
		public GetCharExpansionInfoFullMixed pfnGetCharExpansionInfoFullMixed;

		// Token: 0x0400125F RID: 4703
		public GetGlyphExpansionInfoFullMixed pfnGetGlyphExpansionInfoFullMixed;

		// Token: 0x04001260 RID: 4704
		public GetCharCompressionInfoFullMixed pfnGetCharCompressionInfoFullMixed;

		// Token: 0x04001261 RID: 4705
		public GetGlyphCompressionInfoFullMixed pfnGetGlyphCompressionInfoFullMixed;

		// Token: 0x04001262 RID: 4706
		public IntPtr pfnGetCharAlignmentStartLine;

		// Token: 0x04001263 RID: 4707
		public IntPtr pfnGetCharAlignmentEndLine;

		// Token: 0x04001264 RID: 4708
		public IntPtr pfnGetGlyphAlignmentStartLine;

		// Token: 0x04001265 RID: 4709
		public IntPtr pfnGetGlyphAlignmentEndLine;

		// Token: 0x04001266 RID: 4710
		public IntPtr pfnGetPriorityForGoodTypography;

		// Token: 0x04001267 RID: 4711
		public EnumText pfnEnumText;

		// Token: 0x04001268 RID: 4712
		public EnumTab pfnEnumTab;

		// Token: 0x04001269 RID: 4713
		public IntPtr pfnEnumPen;

		// Token: 0x0400126A RID: 4714
		public GetObjectHandlerInfo pfnGetObjectHandlerInfo;

		// Token: 0x0400126B RID: 4715
		public IntPtr pfnAssertFailedPtr;

		// Token: 0x0400126C RID: 4716
		public int fDontReleaseRuns;
	}
}
