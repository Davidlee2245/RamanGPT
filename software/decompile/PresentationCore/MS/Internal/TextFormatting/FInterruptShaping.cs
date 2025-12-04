using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000257 RID: 599
	// (Invoke) Token: 0x06001BB3 RID: 7091
	internal delegate LsErr FInterruptShaping(IntPtr pols, LsTFlow textFlow, Plsrun firstPlsrun, Plsrun secondPlsrun, ref int fIsInterruptOk);
}
