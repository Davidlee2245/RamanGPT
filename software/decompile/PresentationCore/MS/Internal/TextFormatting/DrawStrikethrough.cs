using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000262 RID: 610
	// (Invoke) Token: 0x06001BD3 RID: 7123
	internal delegate LsErr DrawStrikethrough(IntPtr pols, Plsrun plsrun, uint stType, ref LSPOINT ptOrigin, int stLength, int stThickness, LsTFlow textFlow, uint displayMode, ref LSRECT clipRect);
}
