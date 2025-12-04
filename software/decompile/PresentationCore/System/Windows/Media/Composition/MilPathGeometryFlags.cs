using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005ED RID: 1517
	[Flags]
	internal enum MilPathGeometryFlags
	{
		// Token: 0x04002761 RID: 10081
		HasCurves = 1,
		// Token: 0x04002762 RID: 10082
		BoundsValid = 2,
		// Token: 0x04002763 RID: 10083
		HasGaps = 4,
		// Token: 0x04002764 RID: 10084
		HasHollows = 8,
		// Token: 0x04002765 RID: 10085
		IsRegionData = 16,
		// Token: 0x04002766 RID: 10086
		Mask = 31,
		// Token: 0x04002767 RID: 10087
		FORCE_DWORD = -1
	}
}
