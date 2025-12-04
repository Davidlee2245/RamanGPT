using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200026C RID: 620
	// (Invoke) Token: 0x06001BEF RID: 7151
	internal unsafe delegate LsErr GetCharExpansionInfoFullMixed(IntPtr pols, LsDevice device, LsTFlow textFlow, LsCharRunInfo* plscharrunInfo, LsNeighborInfo* plsneighborInfoLeft, LsNeighborInfo* plsneighborInfoRight, int maxPriorityLevel, int** pplsexpansionLeft, int** pplsexpansionRight);
}
