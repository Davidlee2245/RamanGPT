using System;
using System.Runtime.InteropServices;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020001AD RID: 429
	internal static class UnsafeNativeMethods
	{
		// Token: 0x06001416 RID: 5142
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoCreateContext(ref LsContextInfo contextInfo, ref LscbkRedefined lscbkRedef, out IntPtr ploc);

		// Token: 0x06001417 RID: 5143
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoDestroyContext(IntPtr ploc);

		// Token: 0x06001418 RID: 5144
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoCreateLine(IntPtr ploc, int cp, int ccpLim, int durColumn, uint dwLineFlags, IntPtr pInputBreakRec, out LsLInfo plslinfo, out IntPtr pploline, out int maxDepth, out LsLineWidths lineWidths);

		// Token: 0x06001419 RID: 5145
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoDisposeLine(IntPtr ploline, [MarshalAs(UnmanagedType.Bool)] bool finalizing);

		// Token: 0x0600141A RID: 5146
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoAcquireBreakRecord(IntPtr ploline, out IntPtr pbreakrec);

		// Token: 0x0600141B RID: 5147
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoDisposeBreakRecord(IntPtr pBreakRec, [MarshalAs(UnmanagedType.Bool)] bool finalizing);

		// Token: 0x0600141C RID: 5148
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoCloneBreakRecord(IntPtr pBreakRec, out IntPtr pBreakRecClone);

		// Token: 0x0600141D RID: 5149
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoRelievePenaltyResource(IntPtr ploline);

		// Token: 0x0600141E RID: 5150
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoSetBreaking(IntPtr ploc, int strategy);

		// Token: 0x0600141F RID: 5151
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoSetDoc(IntPtr ploc, int isDisplay, int isReferencePresentationEqual, ref LsDevRes deviceInfo);

		// Token: 0x06001420 RID: 5152
		[DllImport("PresentationNative_cor3.dll")]
		internal unsafe static extern LsErr LoSetTabs(IntPtr ploc, int durIncrementalTab, int tabCount, LsTbd* pTabs);

		// Token: 0x06001421 RID: 5153
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoDisplayLine(IntPtr ploline, ref LSPOINT pt, uint displayMode, ref LSRECT clipRect);

		// Token: 0x06001422 RID: 5154
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoEnumLine(IntPtr ploline, bool reverseOder, bool fGeometryneeded, ref LSPOINT pt);

		// Token: 0x06001423 RID: 5155
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoQueryLineCpPpoint(IntPtr ploline, int lscpQuery, int depthQueryMax, IntPtr pSubLineInfo, out int actualDepthQuery, out LsTextCell lsTextCell);

		// Token: 0x06001424 RID: 5156
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoQueryLinePointPcp(IntPtr ploline, ref LSPOINT ptQuery, int depthQueryMax, IntPtr pSubLineInfo, out int actualDepthQuery, out LsTextCell lsTextCell);

		// Token: 0x06001425 RID: 5157
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoCreateBreaks(IntPtr ploc, int cpFirst, IntPtr previousBreakRecord, IntPtr ploparabreak, IntPtr ptslinevariantRestriction, ref LsBreaks lsbreaks, out int bestFitIndex);

		// Token: 0x06001426 RID: 5158
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoCreateParaBreakingSession(IntPtr ploc, int cpParagraphFirst, int maxWidth, IntPtr previousParaBreakRecord, ref IntPtr pploparabreak, [MarshalAs(UnmanagedType.Bool)] ref bool fParagraphJustified);

		// Token: 0x06001427 RID: 5159
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoDisposeParaBreakingSession(IntPtr ploparabreak, [MarshalAs(UnmanagedType.Bool)] bool finalizing);

		// Token: 0x06001428 RID: 5160
		[DllImport("PresentationNative_cor3.dll")]
		internal unsafe static extern LsErr LocbkGetObjectHandlerInfo(IntPtr ploc, uint objectId, void* objectInfo);

		// Token: 0x06001429 RID: 5161 RVA: 0x000BCDDF File Offset: 0x000BB3DF
		internal static void LoGetEscString(ref EscStringInfo escStringInfo)
		{
			UnsafeNativeMethods.LoGetEscStringImpl(ref escStringInfo);
		}

		// Token: 0x0600142A RID: 5162
		[DllImport("PresentationNative_cor3.dll", EntryPoint = "LoGetEscString")]
		private static extern void LoGetEscStringImpl(ref EscStringInfo escStringInfo);

		// Token: 0x0600142B RID: 5163
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoAcquirePenaltyModule(IntPtr ploc, out IntPtr penaltyModuleHandle);

		// Token: 0x0600142C RID: 5164
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoDisposePenaltyModule(IntPtr penaltyModuleHandle);

		// Token: 0x0600142D RID: 5165
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern LsErr LoGetPenaltyModuleInternalHandle(IntPtr penaltyModuleHandle, out IntPtr penaltyModuleInternalHandle);

		// Token: 0x0600142E RID: 5166
		[DllImport("PresentationNative_cor3.dll")]
		internal unsafe static extern void* CreateTextAnalysisSink();

		// Token: 0x0600142F RID: 5167
		[DllImport("PresentationNative_cor3.dll")]
		internal unsafe static extern void* GetScriptAnalysisList(void* textAnalysisSink);

		// Token: 0x06001430 RID: 5168
		[DllImport("PresentationNative_cor3.dll")]
		internal unsafe static extern void* GetNumberSubstitutionList(void* textAnalysisSink);

		// Token: 0x06001431 RID: 5169
		[DllImport("PresentationNative_cor3.dll")]
		internal unsafe static extern int CreateTextAnalysisSource(char* text, uint length, char* culture, void* factory, bool isRightToLeft, char* numberCulture, bool ignoreUserOverride, uint numberSubstitutionMethod, void** ppTextAnalysisSource);
	}
}
