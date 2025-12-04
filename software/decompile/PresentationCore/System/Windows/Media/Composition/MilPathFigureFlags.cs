using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005E9 RID: 1513
	[Flags]
	internal enum MilPathFigureFlags
	{
		// Token: 0x0400273D RID: 10045
		HasGaps = 1,
		// Token: 0x0400273E RID: 10046
		HasCurves = 2,
		// Token: 0x0400273F RID: 10047
		IsClosed = 4,
		// Token: 0x04002740 RID: 10048
		IsFillable = 8,
		// Token: 0x04002741 RID: 10049
		IsRectangleData = 16,
		// Token: 0x04002742 RID: 10050
		Mask = 31,
		// Token: 0x04002743 RID: 10051
		FORCE_DWORD = -1
	}
}
