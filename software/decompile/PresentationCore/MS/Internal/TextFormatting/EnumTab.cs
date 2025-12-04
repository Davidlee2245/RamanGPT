using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000268 RID: 616
	// (Invoke) Token: 0x06001BE7 RID: 7143
	internal unsafe delegate LsErr EnumTab(IntPtr pols, Plsrun plsrun, int cpFirst, char* pwchText, char tabLeader, LsTFlow lstFlow, int fReverseOrder, int fGeometryProvided, ref LSPOINT pptStart, ref LsHeights heights, int dupRun);
}
