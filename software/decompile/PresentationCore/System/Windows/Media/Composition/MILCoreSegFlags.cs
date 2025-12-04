using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005EC RID: 1516
	[Flags]
	internal enum MILCoreSegFlags
	{
		// Token: 0x04002758 RID: 10072
		SegTypeLine = 1,
		// Token: 0x04002759 RID: 10073
		SegTypeBezier = 2,
		// Token: 0x0400275A RID: 10074
		SegTypeMask = 3,
		// Token: 0x0400275B RID: 10075
		SegIsAGap = 4,
		// Token: 0x0400275C RID: 10076
		SegSmoothJoin = 8,
		// Token: 0x0400275D RID: 10077
		SegClosed = 16,
		// Token: 0x0400275E RID: 10078
		SegIsCurved = 32,
		// Token: 0x0400275F RID: 10079
		FORCE_DWORD = -1
	}
}
