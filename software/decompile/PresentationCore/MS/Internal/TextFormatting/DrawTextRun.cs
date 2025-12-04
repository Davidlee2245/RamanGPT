using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000255 RID: 597
	// (Invoke) Token: 0x06001BAF RID: 7087
	internal unsafe delegate LsErr DrawTextRun(IntPtr pols, Plsrun plsrun, ref LSPOINT ptText, char* runText, int* charWidths, int cchText, LsTFlow textFlow, uint displayMode, ref LSPOINT ptRun, ref LsHeights lsHeights, int dupRun, ref LSRECT clipRect);
}
