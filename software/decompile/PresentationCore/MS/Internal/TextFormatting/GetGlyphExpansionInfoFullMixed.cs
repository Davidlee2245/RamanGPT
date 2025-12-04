using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200026F RID: 623
	// (Invoke) Token: 0x06001BF7 RID: 7159
	internal unsafe delegate LsErr GetGlyphExpansionInfoFullMixed(IntPtr pols, LsDevice device, LsTFlow textFlow, LsGlyphRunInfo* plsglyphrunInfo, LsNeighborInfo* plsneighborInfoLeft, LsNeighborInfo* plsneighborInfoRight, int maxPriorityLevel, int** pplsexpansionLeft, int** pplsexpansionRight, LsExpType* plsexptype, int* pduMinInk);
}
