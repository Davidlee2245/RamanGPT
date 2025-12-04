using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005EA RID: 1514
	internal enum MIL_SEGMENT_TYPE
	{
		// Token: 0x04002745 RID: 10053
		MilSegmentNone,
		// Token: 0x04002746 RID: 10054
		MilSegmentLine,
		// Token: 0x04002747 RID: 10055
		MilSegmentBezier,
		// Token: 0x04002748 RID: 10056
		MilSegmentQuadraticBezier,
		// Token: 0x04002749 RID: 10057
		MilSegmentArc,
		// Token: 0x0400274A RID: 10058
		MilSegmentPolyLine,
		// Token: 0x0400274B RID: 10059
		MilSegmentPolyBezier,
		// Token: 0x0400274C RID: 10060
		MilSegmentPolyQuadraticBezier,
		// Token: 0x0400274D RID: 10061
		MIL_SEGMENT_TYPE_FORCE_DWORD = -1
	}
}
