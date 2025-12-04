using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000261 RID: 609
	// (Invoke) Token: 0x06001BCF RID: 7119
	internal delegate LsErr DrawUnderline(IntPtr pols, Plsrun plsrun, uint ulType, ref LSPOINT ptOrigin, int ulLength, int ulThickness, LsTFlow textFlow, uint displayMode, ref LSRECT clipRect);
}
