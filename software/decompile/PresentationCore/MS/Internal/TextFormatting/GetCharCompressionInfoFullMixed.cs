using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000269 RID: 617
	// (Invoke) Token: 0x06001BEB RID: 7147
	internal unsafe delegate LsErr GetCharCompressionInfoFullMixed(IntPtr pols, LsDevice device, LsTFlow textFlow, LsCharRunInfo* plscharrunInfo, LsNeighborInfo* plsneighborInfoLeft, LsNeighborInfo* plsneighborInfoRight, int maxPriorityLevel, int** pplscompressionLeft, int** pplscompressionRight);
}
