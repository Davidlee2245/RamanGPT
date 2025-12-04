using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200026D RID: 621
	// (Invoke) Token: 0x06001BF3 RID: 7155
	internal unsafe delegate LsErr GetGlyphCompressionInfoFullMixed(IntPtr pols, LsDevice device, LsTFlow textFlow, LsGlyphRunInfo* plsglyphrunInfo, LsNeighborInfo* plsneighborInfoLeft, LsNeighborInfo* plsneighborInfoRight, int maxPriorityLevel, int** pplscompressionLeft, int** pplscompressionRight);
}
