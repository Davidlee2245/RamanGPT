using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000253 RID: 595
	// (Invoke) Token: 0x06001BA7 RID: 7079
	internal unsafe delegate LsErr GetRunCharWidths(IntPtr pols, Plsrun plsrun, LsDevice device, char* runText, int cchRun, int maxWidth, LsTFlow textFlow, int* charWidths, ref int totalWidth, ref int cchProcessed);
}
