using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200024E RID: 590
	// (Invoke) Token: 0x06001B9F RID: 7071
	internal unsafe delegate LsErr FetchRunRedefined(IntPtr pols, int lscpFetch, int fIsStyle, IntPtr pstyle, char* pwchTextBuffer, int cchTextBuffer, ref int fIsBufferUsed, out char* pwchText, ref int cchText, ref int fIsHidden, ref LsChp lschp, ref IntPtr lsplsrun);
}
