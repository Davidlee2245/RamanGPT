using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000271 RID: 625
	// (Invoke) Token: 0x06001BFF RID: 7167
	internal delegate LsErr InlineFormat(IntPtr pols, Plsrun plsrun, int lscpInline, int currentPosition, int rightMargin, ref ObjDim pobjDim, out int fFirstRealOnLine, out int fPenPositionUsed, out LsBrkCond breakBefore, out LsBrkCond breakAfter);
}
